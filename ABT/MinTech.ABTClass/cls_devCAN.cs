using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.IO.Ports;
using System.Threading;

using Peak.Can.Basic;
using TPCANHandle = System.UInt16;
using TPCANBitrateFD = System.String;
using TPCANTimestampFD = System.UInt64;

namespace MinTech.ABTClass
{
    class cls_devCAN
    {
        private int ch = 0;
        public int Ch
        {
            get { return ch; }
            set { ch = value; }
        }

        private ABT.MDBC_Info m_cc_control;
        public ABT.MDBC_Info CC_COntrol
        {
            get { return m_cc_control; }
            set { m_cc_control = value; }
        }

        private ABT.MDBC_Info m_cp_control;
        public ABT.MDBC_Info CP_COntrol
        {
            get { return m_cp_control; }
            set { m_cp_control = value; }
        }

        // ------------------------------------------------------
        // log
        // ------------------------------------------------------
        private string m_logpath = "";
        public string datalog_path
        {
            get { return m_logpath; }
            set { m_logpath = value; }
        }
        private StreamWriter w_logstream = null;

        // ------------------------------------------------------
        // 
        // ------------------------------------------------------
        public bool isConnected = false;

        // ------------------------------------------------------
        // BMS Control Value 
        // type : 1  = CC, 2 = CP
        // ------------------------------------------------------
        public delegate void RaiseGotControlValueEventHandler(int ch, float value, byte type);
        public RaiseGotControlValueEventHandler OnGotValue = null;

        // aakk6
        #region CAN Related

        public enum PCANReturnCode { PCAN_OK, PCAN_ERROR, PCAN_CAUTION };
        public bool PCANStop = false;

        public class MessageStatus
        {
            private TPCANMsgFD m_Msg;
            private TPCANTimestampFD m_TimeStamp;
            private TPCANTimestampFD m_oldTimeStamp;
            private int m_iIndex;
            private int m_Count;
            private bool m_bShowPeriod;
            private bool m_bWasChanged;

            public MessageStatus(TPCANMsgFD canMsg, TPCANTimestampFD canTimestamp, int listIndex)
            {
                m_Msg = canMsg;
                m_TimeStamp = canTimestamp;
                m_oldTimeStamp = canTimestamp;
                m_iIndex = listIndex;
                m_Count = 1;
                m_bShowPeriod = true;
                m_bWasChanged = false;
            }

            public void Update(TPCANMsgFD canMsg, TPCANTimestampFD canTimestamp)
            {
                m_Msg = canMsg;
                m_oldTimeStamp = m_TimeStamp;
                m_TimeStamp = canTimestamp;
                m_bWasChanged = true;
                m_Count += 1;
            }

            public TPCANMsgFD CANMsg
            {
                get { return m_Msg; }
            }

            public TPCANTimestampFD Timestamp
            {
                get { return m_TimeStamp; }
            }

            public int Position
            {
                get { return m_iIndex; }
            }

            public string TypeString
            {
                get { return GetMsgTypeString(); }
            }

            public string IdString
            {
                get { return GetIdString(); }
            }

            public string DataString
            {
                get { return GetDataString(); }
            }

            public int Count
            {
                get { return m_Count; }
            }

            public bool ShowingPeriod
            {
                get { return m_bShowPeriod; }
                set
                {
                    if (m_bShowPeriod ^ value)
                    {
                        m_bShowPeriod = value;
                        m_bWasChanged = true;
                    }
                }
            }

            public bool MarkedAsUpdated
            {
                get { return m_bWasChanged; }
                set { m_bWasChanged = value; }
            }

            public string TimeString
            {
                get { return GetTimeString(); }
            }

            private string GetTimeString()
            {
                double fTime;

                fTime = (m_TimeStamp / 1000.0);
                if (m_bShowPeriod)
                    fTime -= (m_oldTimeStamp / 1000.0);
                return fTime.ToString("F1");
            }

            private string GetDataString()
            {
                string strTemp;

                strTemp = "";

                if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_RTR) == TPCANMessageType.PCAN_MESSAGE_RTR)
                    return "Remote Request";
                else
                    for (int i = 0; i < GetLengthFromDLC(m_Msg.DLC, (m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_FD) == 0); i++)
                        strTemp += string.Format("{0:X2} ", m_Msg.DATA[i]);

                return strTemp;
            }

            private string GetIdString()
            {
                // We format the ID of the message and show it
                //
                if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_EXTENDED) == TPCANMessageType.PCAN_MESSAGE_EXTENDED)
                    return string.Format("{0:X8}h", m_Msg.ID);
                else
                    return string.Format("{0:X3}h", m_Msg.ID);
            }

            private string GetMsgTypeString()
            {
                string strTemp;

                if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_STATUS) == TPCANMessageType.PCAN_MESSAGE_STATUS)
                    return "STATUS";

                if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_ERRFRAME) == TPCANMessageType.PCAN_MESSAGE_ERRFRAME)
                    return "ERROR";

                if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_EXTENDED) == TPCANMessageType.PCAN_MESSAGE_EXTENDED)
                    strTemp = "EXT";
                else
                    strTemp = "STD";

                if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_RTR) == TPCANMessageType.PCAN_MESSAGE_RTR)
                    strTemp += "/RTR";
                else
                    if ((int)m_Msg.MSGTYPE > (int)TPCANMessageType.PCAN_MESSAGE_EXTENDED)
                {
                    strTemp += " [ ";
                    if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_FD) == TPCANMessageType.PCAN_MESSAGE_FD)
                        strTemp += " FD";
                    if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_BRS) == TPCANMessageType.PCAN_MESSAGE_BRS)
                        strTemp += " BRS";
                    if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_ESI) == TPCANMessageType.PCAN_MESSAGE_ESI)
                        strTemp += " ESI";
                    strTemp += " ]";
                }

                return strTemp;
            }
        }

        private delegate void ReadDelegateHandler();

        /// <summary>
        /// Saves the desired connection mode
        /// </summary>
        private bool m_IsFD = false;
        /// <summary>
        /// Saves the handle of a PCAN hardware
        /// </summary>
        private TPCANHandle m_PcanHandle;
        /// <summary>
        /// Saves the baudrate register for a conenction
        /// </summary>
        //private TPCANBaudrate m_Baudrate;
        /// <summary>
        /// Saves the type of a non-plug-and-play hardware
        /// </summary>
        //private TPCANType m_HwType;
        /// <summary>
        /// Stores the status of received messages for its display
        /// </summary>
        private System.Collections.ArrayList m_LastMsgsList;
        /// <summary>
        /// Read Delegate for calling the function "ReadMessages"
        /// </summary>
        private ReadDelegateHandler m_ReadDelegate;
        /// <summary>
        /// Receive-Event
        /// </summary>
        private System.Threading.AutoResetEvent m_ReceiveEvent;
        /// <summary>
        /// Thread for message reading (using events)
        /// </summary>
        private System.Threading.Thread m_ReadThread;
        /// <summary>
        /// Handles of the current available PCAN-Hardware
        /// </summary>
        private TPCANHandle[] m_HandlesArray;

        /// <summary>
        /// Convert a CAN DLC value into the actual data length of the CAN/CAN-FD frame.
        /// </summary>
        /// <param name="dlc">A value between 0 and 15 (CAN and FD DLC range)</param>
        /// <param name="isSTD">A value indicating if the msg is a standard CAN (FD Flag not checked)</param>
        /// <returns>The length represented by the DLC</returns>
        public static int GetLengthFromDLC(int dlc, bool isSTD)
        {
            if (dlc <= 8)
                return dlc;

            if (isSTD)
                return 8;

            switch (dlc)
            {
                case 9: return 12;
                case 10: return 16;
                case 11: return 20;
                case 12: return 24;
                case 13: return 32;
                case 14: return 48;
                case 15: return 64;
                default: return dlc;
            }
        }
        #endregion
        // ------



        //private struct mtTimerVar
        //{
        //    public bool enable;
        //    public int limit;      // 1-100ms
        //    public int tick;       // 1-100ms

        //    public mtTimerVar(bool pEnable, int plimit, int pTick)
        //    {
        //        enable = pEnable;
        //        limit = plimit;
        //        tick = pTick;
        //    }
        //    public void Reset()
        //    {
        //        enable = false;
        //        limit = 1;
        //        tick = 0;
        //    }
        //};

        //private mtTimerVar t001 = new mtTimerVar(false, 1, 0);  
        //private mtTimerVar t010 = new mtTimerVar(false, 1, 0);  

        // -------------------------------------
        // 배터와이는 동일 Serial 포트에 
        // 모듈이 1부터 6번까지 6개이며
        // 모듈당 8개씩 전압 할당됨.
        // -------------------------------------

        ABT.Mainframe m_frmMain = null;

        public cls_devCAN(ABT.Mainframe mFrm)
        {
            InitComponents();

            isConnected = false;

            m_frmMain = mFrm;

            m_cc_control = new ABT.MDBC_Info();
            m_cp_control = new ABT.MDBC_Info();
            m_cc_control.Reset();
            m_cp_control.Reset();

            //m_frmMain.OnTick100ms += TimerEvent100;
            //m_frmMain.OnTick10ms += TimerEvent10;

        }

        // ------------------------------------
        // 
        // ------------------------------------
        ~cls_devCAN()
        {
            if (isConnected) StopPCANComm();
        }

        // -------------------
        //
        // -------------------
        private void InitComponents()
        {
            m_LastMsgsList = new System.Collections.ArrayList();
            // Creates the delegate used for message reading
            //
            m_ReadDelegate = new ReadDelegateHandler(ReadMessages);
            // Creates the event used for signalize incomming messages 
            //
            m_ReceiveEvent = new System.Threading.AutoResetEvent(false);
            // Creates an array with all possible PCAN-Channels
            //
            m_HandlesArray = new TPCANHandle[]
            {
                PCANBasic.PCAN_ISABUS1,
                PCANBasic.PCAN_ISABUS2,
                PCANBasic.PCAN_ISABUS3,
                PCANBasic.PCAN_ISABUS4,
                PCANBasic.PCAN_ISABUS5,
                PCANBasic.PCAN_ISABUS6,
                PCANBasic.PCAN_ISABUS7,
                PCANBasic.PCAN_ISABUS8,
                PCANBasic.PCAN_DNGBUS1,
                PCANBasic.PCAN_PCIBUS1,
                PCANBasic.PCAN_PCIBUS2,
                PCANBasic.PCAN_PCIBUS3,
                PCANBasic.PCAN_PCIBUS4,
                PCANBasic.PCAN_PCIBUS5,
                PCANBasic.PCAN_PCIBUS6,
                PCANBasic.PCAN_PCIBUS7,
                PCANBasic.PCAN_PCIBUS8,
                PCANBasic.PCAN_PCIBUS9,
                PCANBasic.PCAN_PCIBUS10,
                PCANBasic.PCAN_PCIBUS11,
                PCANBasic.PCAN_PCIBUS12,
                PCANBasic.PCAN_PCIBUS13,
                PCANBasic.PCAN_PCIBUS14,
                PCANBasic.PCAN_PCIBUS15,
                PCANBasic.PCAN_PCIBUS16,
                PCANBasic.PCAN_USBBUS1,
                PCANBasic.PCAN_USBBUS2,
                PCANBasic.PCAN_USBBUS3,
                PCANBasic.PCAN_USBBUS4,
                PCANBasic.PCAN_USBBUS5,
                PCANBasic.PCAN_USBBUS6,
                PCANBasic.PCAN_USBBUS7,
                PCANBasic.PCAN_USBBUS8,
                PCANBasic.PCAN_USBBUS9,
                PCANBasic.PCAN_USBBUS10,
                PCANBasic.PCAN_USBBUS11,
                PCANBasic.PCAN_USBBUS12,
                PCANBasic.PCAN_USBBUS13,
                PCANBasic.PCAN_USBBUS14,
                PCANBasic.PCAN_USBBUS15,
                PCANBasic.PCAN_USBBUS16,
                PCANBasic.PCAN_PCCBUS1,
                PCANBasic.PCAN_PCCBUS2,
                PCANBasic.PCAN_LANBUS1,
                PCANBasic.PCAN_LANBUS2,
                PCANBasic.PCAN_LANBUS3,
                PCANBasic.PCAN_LANBUS4,
                PCANBasic.PCAN_LANBUS5,
                PCANBasic.PCAN_LANBUS6,
                PCANBasic.PCAN_LANBUS7,
                PCANBasic.PCAN_LANBUS8,
                PCANBasic.PCAN_LANBUS9,
                PCANBasic.PCAN_LANBUS10,
                PCANBasic.PCAN_LANBUS11,
                PCANBasic.PCAN_LANBUS12,
                PCANBasic.PCAN_LANBUS13,
                PCANBasic.PCAN_LANBUS14,
                PCANBasic.PCAN_LANBUS15,
                PCANBasic.PCAN_LANBUS16,
            };
        }


        #region CAN Related, aakk6
        /// <summary>
        /// Initialization of PCAN-Basic components
        /// </summary>
        private void InitializeBasicComponents()
        {
            // Creates the list for received messages
            //
            m_LastMsgsList = new System.Collections.ArrayList();
            // Creates the delegate used for message reading
            //
            m_ReadDelegate = new ReadDelegateHandler(ReadMessages);
            // Creates the event used for signalize incomming messages 
            //
            m_ReceiveEvent = new System.Threading.AutoResetEvent(false);
            // Creates an array with all possible PCAN-Channels
            //
            m_HandlesArray = new TPCANHandle[]
            {
                PCANBasic.PCAN_ISABUS1,
                PCANBasic.PCAN_ISABUS2,
                PCANBasic.PCAN_ISABUS3,
                PCANBasic.PCAN_ISABUS4,
                PCANBasic.PCAN_ISABUS5,
                PCANBasic.PCAN_ISABUS6,
                PCANBasic.PCAN_ISABUS7,
                PCANBasic.PCAN_ISABUS8,
                PCANBasic.PCAN_DNGBUS1,
                PCANBasic.PCAN_PCIBUS1,
                PCANBasic.PCAN_PCIBUS2,
                PCANBasic.PCAN_PCIBUS3,
                PCANBasic.PCAN_PCIBUS4,
                PCANBasic.PCAN_PCIBUS5,
                PCANBasic.PCAN_PCIBUS6,
                PCANBasic.PCAN_PCIBUS7,
                PCANBasic.PCAN_PCIBUS8,
                PCANBasic.PCAN_PCIBUS9,
                PCANBasic.PCAN_PCIBUS10,
                PCANBasic.PCAN_PCIBUS11,
                PCANBasic.PCAN_PCIBUS12,
                PCANBasic.PCAN_PCIBUS13,
                PCANBasic.PCAN_PCIBUS14,
                PCANBasic.PCAN_PCIBUS15,
                PCANBasic.PCAN_PCIBUS16,
                PCANBasic.PCAN_USBBUS1,
                PCANBasic.PCAN_USBBUS2,
                PCANBasic.PCAN_USBBUS3,
                PCANBasic.PCAN_USBBUS4,
                PCANBasic.PCAN_USBBUS5,
                PCANBasic.PCAN_USBBUS6,
                PCANBasic.PCAN_USBBUS7,
                PCANBasic.PCAN_USBBUS8,
                PCANBasic.PCAN_USBBUS9,
                PCANBasic.PCAN_USBBUS10,
                PCANBasic.PCAN_USBBUS11,
                PCANBasic.PCAN_USBBUS12,
                PCANBasic.PCAN_USBBUS13,
                PCANBasic.PCAN_USBBUS14,
                PCANBasic.PCAN_USBBUS15,
                PCANBasic.PCAN_USBBUS16,
                PCANBasic.PCAN_PCCBUS1,
                PCANBasic.PCAN_PCCBUS2,
                PCANBasic.PCAN_LANBUS1,
                PCANBasic.PCAN_LANBUS2,
                PCANBasic.PCAN_LANBUS3,
                PCANBasic.PCAN_LANBUS4,
                PCANBasic.PCAN_LANBUS5,
                PCANBasic.PCAN_LANBUS6,
                PCANBasic.PCAN_LANBUS7,
                PCANBasic.PCAN_LANBUS8,
                PCANBasic.PCAN_LANBUS9,
                PCANBasic.PCAN_LANBUS10,
                PCANBasic.PCAN_LANBUS11,
                PCANBasic.PCAN_LANBUS12,
                PCANBasic.PCAN_LANBUS13,
                PCANBasic.PCAN_LANBUS14,
                PCANBasic.PCAN_LANBUS15,
                PCANBasic.PCAN_LANBUS16,
            };

            // Fills and configures the Data of several comboBox components
            //
            //FillComboBoxData();

            // Prepares the PCAN-Basic's debug-Log file
            //
            //ConfigureLogFile();
        }

        private void SetConnectionStatus(bool bConnected)
        {

            if (bConnected)
            {
                System.Threading.ThreadStart threadDelegate = new System.Threading.ThreadStart(this.CANReadThreadFunc);
                m_ReadThread = new System.Threading.Thread(threadDelegate);
                m_ReadThread.IsBackground = true;
                m_ReadThread.Start();
            }
        }

        private void InsertMsgEntry(TPCANMsgFD newMsg, TPCANTimestampFD timeStamp)
        {
            MessageStatus msgStsCurrentMsg;
            //ListViewItem lviCurrentItem;

            lock (m_LastMsgsList.SyncRoot)
            {
                // We add this status in the last message list
                //
                msgStsCurrentMsg = new MessageStatus(newMsg, timeStamp, 1);
                m_LastMsgsList.Add(msgStsCurrentMsg);
            }
        }

        /// <summary>
        /// Processes a received message, in order to show it in the Message-ListView
        /// </summary>
        /// <param name="theMsg">The received PCAN-Basic message</param>
        /// <returns>True if the message must be created, false if it must be modified</returns>
        private void ProcessMessage(TPCANMsgFD theMsg, TPCANTimestampFD itsTimeStamp)
        {
            // We search if a message (Same ID and Type) is 
            // already received or if this is a new message
            //
            lock (m_LastMsgsList.SyncRoot)
            {
                foreach (MessageStatus msg in m_LastMsgsList)
                {
                    if ((msg.CANMsg.ID == theMsg.ID) && (msg.CANMsg.MSGTYPE == theMsg.MSGTYPE))
                    {
                        // Modify the message and exit
                        //
                        msg.Update(theMsg, itsTimeStamp);

                        AnalysisPAckets(theMsg);
                        return;
                    }
                }
                // Message not found. It will created
                //
                InsertMsgEntry(theMsg, itsTimeStamp);

            }
        }

        /// <summary>
        /// Processes a received message, in order to show it in the Message-ListView
        /// </summary>
        /// <param name="theMsg">The received PCAN-Basic message</param>
        /// <returns>True if the message must be created, false if it must be modified</returns>
        private void ProcessMessage(TPCANMsg theMsg, TPCANTimestamp itsTimeStamp)
        {
            TPCANMsgFD newMsg;
            TPCANTimestampFD newTimestamp;

            newMsg = new TPCANMsgFD();
            newMsg.DATA = new byte[64];
            newMsg.ID = theMsg.ID;
            newMsg.DLC = theMsg.LEN;
            for (int i = 0; i < ((theMsg.LEN > 8) ? 8 : theMsg.LEN); i++)
                newMsg.DATA[i] = theMsg.DATA[i];
            newMsg.MSGTYPE = theMsg.MSGTYPE;

            newTimestamp = Convert.ToUInt64(itsTimeStamp.micros + 1000 * itsTimeStamp.millis + 0x100000000 * 1000 * itsTimeStamp.millis_overflow);
            ProcessMessage(newMsg, newTimestamp);
        }

        /// <summary>
        /// Thread-Function used for reading PCAN-Basic messages
        /// </summary>
        private void CANReadThreadFunc()
        {
            UInt32 iBuffer;
            TPCANStatus stsResult;

            iBuffer = Convert.ToUInt32(m_ReceiveEvent.SafeWaitHandle.DangerousGetHandle().ToInt32());
            // Sets the handle of the Receive-Event.
            //
            stsResult = PCANBasic.SetValue(m_PcanHandle, TPCANParameter.PCAN_RECEIVE_EVENT, ref iBuffer, sizeof(UInt32));

            if (stsResult != TPCANStatus.PCAN_ERROR_OK)
            {
                //MessageBox.Show(GetFormatedError(stsResult), "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // While this mode is selected
            //while (rdbEvent.Checked)
            while (true)
            {
                // Waiting for Receive-Event
                // 
                if (m_ReceiveEvent.WaitOne(50))
                {
                    // Process Receive-Event using .NET Invoke function
                    // in order to interact with Winforms UI (calling the 
                    // function ReadMessages)
                    // 
                    //m_ReadDelegate.Invoke();
                    try
                    {
                        m_ReadDelegate.Invoke();
                        //this.Invoke(m_ReadDelegate);
                    }
                    catch { }
                }
            }
        }

        /// <summary>
        /// Function for reading messages on FD devices
        /// </summary>
        /// <returns>A TPCANStatus error code</returns>
        private TPCANStatus ReadMessageFD()
        {
            TPCANMsgFD CANMsg;
            TPCANTimestampFD CANTimeStamp;
            TPCANStatus stsResult;

            // We execute the "Read" function of the PCANBasic                
            //
            stsResult = PCANBasic.ReadFD(m_PcanHandle, out CANMsg, out CANTimeStamp);
            if (stsResult != TPCANStatus.PCAN_ERROR_QRCVEMPTY)
                // We process the received message
                //
                ProcessMessage(CANMsg, CANTimeStamp);

            return stsResult;
        }

        /// <summary>
        /// Function for reading CAN messages on normal CAN devices
        /// </summary>
        /// <returns>A TPCANStatus error code</returns>
        private TPCANStatus ReadMessage()
        {
            TPCANMsg CANMsg;
            TPCANTimestamp CANTimeStamp;
            TPCANStatus stsResult;

            // We execute the "Read" function of the PCANBasic                
            //
            stsResult = PCANBasic.Read(m_PcanHandle, out CANMsg, out CANTimeStamp);
            if (stsResult != TPCANStatus.PCAN_ERROR_QRCVEMPTY)
                // We process the received message
                //
                ProcessMessage(CANMsg, CANTimeStamp);

            return stsResult;
        }

        /// <summary>
        /// Function for reading PCAN-Basic messages
        /// </summary>
        private void ReadMessages()
        {
            TPCANStatus stsResult;

            // We read at least one time the queue looking for messages.
            // If a message is found, we look again trying to find more.
            // If the queue is empty or an error occurr, we get out from
            // the dowhile statement.
            //			
            do
            {
                stsResult = m_IsFD ? ReadMessageFD() : ReadMessage();
                if (stsResult == TPCANStatus.PCAN_ERROR_ILLOPERATION)
                    break;
                //if (stsResult == TPCANStatus.PCAN_ERROR_INITIALIZE)
                //{
                //    // aakk33
                //    PCANBasic.Initialize(m_PcanHandle, TPCANBaudrate.PCAN_BAUD_500K, m_HwType, 0, 0);
                //}
            } while ((!PCANStop) && (!Convert.ToBoolean(stsResult & TPCANStatus.PCAN_ERROR_QRCVEMPTY)));
            //while (btnRelease.Enabled && (!Convert.ToBoolean(stsResult & TPCANStatus.PCAN_ERROR_QRCVEMPTY)));

            //int m4 = 0;
        }

        //public PCANReturnCode StartPCANComm(TPCANBaudrate setCANbrate)
        //{
        //    TPCANStatus stsResult;

        //    // Connects a selected PCAN-Basic channel
        //    //
        //    //if (m_IsFD)
        //    //    stsResult = PCANBasic.InitializeFD(
        //    //        m_PcanHandle,
        //    //        txtBitrate.Text);
        //    //else


        //    if (m_PcanHandle < 0x51)
        //    {
        //        return (PCANReturnCode.PCAN_ERROR);  // p6p
        //    }

        //    stsResult = PCANBasic.Initialize(
        //        m_PcanHandle,
        //        m_Baudrate,
        //        m_HwType,
        //        Convert.ToUInt32("0100", 16),
        //        Convert.ToUInt16("3"));

        //    m_IsFD = false;

        //    if (stsResult != TPCANStatus.PCAN_ERROR_OK)
        //    {
        //        //if (stsResult != TPCANStatus.PCAN_ERROR_CAUTION)
        //        //{
        //        //    //MessageBox.Show(GetFormatedError(stsResult));
        //        //}
        //        //else
        //        //{
        //        //    //IncludeTextMessage("******************************************************");
        //        //    //IncludeTextMessage("The bitrate being used is different than the given one");
        //        //    //IncludeTextMessage("******************************************************");
        //        //    stsResult = TPCANStatus.PCAN_ERROR_OK;
        //        //}
        //        return (PCANReturnCode.PCAN_ERROR);  // p6p
        //    }
        //    else
        //    {
        //        // Prepares the PCAN-Basic's PCAN-Trace file
        //        //
        //        //ConfigureTraceFile();

        //        // Sets the connection status of the main-form
        //        //
        //        SetConnectionStatus(stsResult == TPCANStatus.PCAN_ERROR_OK);
        //    }

        //    // p6p
        //    UInt16 ipos = (UInt16)(m_PcanHandle - (UInt16)0x51);

        //    return (PCANReturnCode.PCAN_OK);
        //}

        // canfd
        public PCANReturnCode StartPCANCommFD()
        {
            TPCANStatus stsResult;

            // Connects a selected PCAN-Basic channel
            //
            //if (m_IsFD)
            //    stsResult = PCANBasic.InitializeFD(
            //        m_PcanHandle,
            //        txtBitrate.Text);
            //else

            //ch1_clockFrequency.Items.Add("20M");
            //ch1_clockFrequency.Items.Add("24M");
            //ch1_clockFrequency.Items.Add("30M");
            //ch1_clockFrequency.Items.Add("40M");
            //ch1_clockFrequency.Items.Add("60M");
            //ch1_clockFrequency.Items.Add("80M");

            //ch1_canBaudRate.Items.Add("1M");
            //ch1_canBaudRate.Items.Add("800K");
            //ch1_canBaudRate.Items.Add("500K");
            //ch1_canBaudRate.Items.Add("250K");
            //ch1_canBaudRate.Items.Add("125K");
            //ch1_canBaudRate.Items.Add("100K");
            //ch1_canBaudRate.Items.Add("95K");
            //ch1_canBaudRate.Items.Add("83K");
            //ch1_canBaudRate.Items.Add("50K");
            //ch1_canBaudRate.Items.Add("47K");
            //ch1_canBaudRate.Items.Add("33K");
            //ch1_canBaudRate.Items.Add("20K");
            //ch1_canBaudRate.Items.Add("10K");
            //ch1_canBaudRate.Items.Add("5K");

            //ch1_choiceDev.Items.Add("CH1(0xFFh)");
            //ch1_choiceDev.Items.Add("CH2(0x1Fh)");
            //ch1_choiceDev.Items.Add("CH3(0x2Fh)");
            //ch1_choiceDev.Items.Add("CH4(0x3Fh)");


            //CAN FD 통신 연결 시 세부값들 지정
            //switch (ch1_clockFrequency.SelectedIndex)
            //{
            //    case 0:
            //        bitrateFD += "f_clock=20000000";
            //        switch (ch1_canBaudRate.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",nom_brp=5,nom_tseg1=2,nom_tseg2=1,nom_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",nom_brp=5,nom_tseg1=5,nom_tseg2=1,nom_sjw=1"; break;
            //            case 2:
            //                bitrateFD += ",nom_brp=5,nom_tseg1=12,nom_tseg2=3,nom_sjw=1"; break;
            //        }
            //        switch (ch1_dataBus.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",data_brp=2,data_tseg1=3,data_tseg2=1,data_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",data_brp=1,data_tseg1=2,data_tseg2=2,data_sjw=1"; break;
            //        }
            //        break;
            //    case 1:
            //        bitrateFD += "f_clock=24000000";
            //        switch (ch1_canBaudRate.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",nom_brp=3,nom_tseg1=5,nom_tseg2=2,nom_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",nom_brp=3,nom_tseg1=7,nom_tseg2=2,nom_sjw=1"; break;
            //            case 2:
            //                bitrateFD += ",nom_brp=3,nom_tseg1=13,nom_tseg2=2,nom_sjw=1"; break;
            //            case 3:
            //                bitrateFD += ",nom_brp=6,nom_tseg1=13,nom_tseg2=2,nom_sjw=1"; break;
            //            case 4:
            //                bitrateFD += ",nom_brp=12,nom_tseg1=13,nom_tseg2=2,nom_sjw=1"; break;
            //            case 5:
            //                bitrateFD += ",nom_brp=12,nom_tseg1=16,nom_tseg2=3,nom_sjw=2"; break;
            //            case 6:
            //                bitrateFD += ",nom_brp=12,nom_tseg1=15,nom_tseg2=5,nom_sjw=4"; break;
            //            case 7:
            //                bitrateFD += ",nom_brp=18,nom_tseg1=12,nom_tseg2=3,nom_sjw=3"; break;
            //            case 8:
            //                bitrateFD += ",nom_brp=24,nom_tseg1=16,nom_tseg2=3,nom_sjw=2"; break;
            //            case 9:
            //                bitrateFD += ",nom_brp=63,nom_tseg1=5,nom_tseg2=2,nom_sjw=1"; break;
            //            case 10:
            //                bitrateFD += ",nom_brp=36,nom_tseg1=16,nom_tseg2=3,nom_sjw=3"; break;
            //            case 11:
            //                bitrateFD += ",nom_brp=60,nom_tseg1=16,nom_tseg2=3,nom_sjw=2"; break;
            //            case 12:
            //                bitrateFD += ",nom_brp=120,nom_tseg1=16,nom_tseg2=3,nom_sjw=2"; break;
            //            case 13:
            //                bitrateFD += ",nom_brp=192,nom_tseg1=16,nom_tseg2=8,nom_sjw=2"; break;
            //        }
            //        switch (ch1_dataBus.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",data_brp=2,data_tseg1=4,data_tseg2=1,data_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",data_brp=1,data_tseg1=1,data_tseg2=2,data_sjw=1"; break;
            //        }
            //        break;
            //    case 2:
            //        bitrateFD += "f_clock=30000000";
            //        switch (ch1_canBaudRate.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",nom_brp=6,nom_tseg1=3,nom_tseg2=1,nom_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",nom_brp=12,nom_tseg1=3,nom_tseg2=1,nom_sjw=1"; break;
            //            case 2:
            //                bitrateFD += ",nom_brp=12,nom_tseg1=7,nom_tseg2=2,nom_sjw=1"; break;
            //        }
            //        switch (ch1_dataBus.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",data_brp=3,data_tseg1=3,data_tseg2=1,data_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",data_brp=1,data_tseg1=2,data_tseg2=2,data_sjw=1"; break;
            //        }
            //        break;
            //    case 3:
            //        bitrateFD += "f_clock=40000000";
            //        switch (ch1_canBaudRate.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",nom_brp=5,nom_tseg1=5,nom_tseg2=2,nom_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",nom_brp=5,nom_tseg1=11,nom_tseg2=4,nom_sjw=1"; break;
            //            case 2:
            //                bitrateFD += ",nom_brp=10,nom_tseg1=11,nom_tseg2=4,nom_sjw=1"; break;
            //        }
            //        switch (ch1_dataBus.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",data_brp=4,data_tseg1=3,data_tseg2=1,data_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",data_brp=1,data_tseg1=7,data_tseg2=2,data_sjw=1"; break;
            //            case 2:
            //                bitrateFD += ",data_brp=1,data_tseg1=2,data_tseg2=2,data_sjw=1"; break;
            //            case 3:
            //                bitrateFD += ",data_brp=1,data_tseg1=1,data_tseg2=2,data_sjw=1"; break;
            //        }
            //        break;
            //    case 4:
            //        bitrateFD += "f_clock=60000000";
            //        switch (ch1_canBaudRate.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",nom_brp=5,nom_tseg1=8,nom_tseg2=3,nom_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",nom_brp=12,nom_tseg1=7,nom_tseg2=2,nom_sjw=1"; break;
            //            case 2:
            //                bitrateFD += ",nom_brp=24,nom_tseg1=7,nom_tseg2=2,nom_sjw=1"; break;
            //        }
            //        switch (ch1_dataBus.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",data_brp=3,data_tseg1=7,data_tseg2=2,data_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",data_brp=3,data_tseg1=3,data_tseg2=1,data_sjw=1"; break;
            //            case 2:
            //                bitrateFD += ",data_brp=2,data_tseg1=3,data_tseg2=1,data_sjw=1"; break;
            //            case 3:
            //                bitrateFD += ",data_brp=1,data_tseg1=3,data_tseg2=2,data_sjw=1"; break;
            //            case 4:
            //                bitrateFD += ",data_brp=1,data_tseg1=2,data_tseg2=2,data_sjw=1"; break;
            //        }
            //        break;
            //    case 5:
            //        bitrateFD += "f_clock=80000000";
            //        switch (ch1_canBaudRate.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",nom_brp=10,nom_tseg1=5,nom_tseg2=2,nom_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",nom_brp=10,nom_tseg1=12,nom_tseg2=3,nom_sjw=1"; break;
            //            case 2:
            //                bitrateFD += ",nom_brp=20,nom_tseg1=12,nom_tseg2=3,nom_sjw=1"; break;
            //        }
            //        switch (ch1_dataBus.SelectedIndex)
            //        {
            //            case 0:
            //                bitrateFD += ",data_brp=4,data_tseg1=7,data_tseg2=2,data_sjw=1"; break;
            //            case 1:
            //                bitrateFD += ",data_brp=2,data_tseg1=7,data_tseg2=2,data_sjw=1"; break;
            //            case 2:
            //                bitrateFD += ",data_brp=1,data_tseg1=7,data_tseg2=2,data_sjw=1"; break;
            //            case 3:
            //                bitrateFD += ",data_brp=1,data_tseg1=5,data_tseg2=2,data_sjw=1"; break;
            //        }
            //        break;
            //}


            //stsResult = PCANBasic.InitializeFD(
            //    m_PcanHandle,
            //    m_Baudrate,
            //    m_HwType,
            //    Convert.ToUInt32("0100", 16),
            //    Convert.ToUInt16("3"));

            // IONIQ5
            //string bitrateFD = "f_clock_mhz=80";
            //bitrateFD += ",nom_brp=10,nom_tseg1=12,nom_tseg2=3,nom_sjw=1";
            //bitrateFD += ",data_brp=4,data_tseg1=7,data_tseg2=2,data_sjw=1";

            // PCANView
            string bitrateFD = "f_clock_mhz=20, nom_brp=5, nom_tseg1=2, nom_tseg2=1, nom_sjw=1, data_brp=2, data_tseg1=3, data_tseg2=1, data_sjw=1";

            //bitrateFD += ",nom_brp=10,nom_tseg1=5,nom_tseg2=2,nom_sjw=1";
            //bitrateFD += ",data_brp=4,data_tseg1=7,data_tseg2=2,data_sjw=1";

            //bitrateFD += ",nom_brp=10,nom_tseg1=5,nom_tseg2=2,nom_sjw=1";
            //bitrateFD += ",nom_brp=10,nom_tseg1=5,nom_tseg2=2,nom_sjw=1";
            //bitrateFD += ",nom_brp=10,nom_tseg1=5,nom_tseg2=2,nom_sjw=1";

            //bitrateFD += ",nom_brp=10,nom_tseg1=12,nom_tseg2=3,nom_sjw=1";
            //bitrateFD += ",nom_brp=10,nom_tseg1=12,nom_tseg2=3,nom_sjw=1";
            //bitrateFD += ",nom_brp=10,nom_tseg1=12,nom_tseg2=3,nom_sjw=1";
            //bitrateFD += ",nom_brp=10,nom_tseg1=12,nom_tseg2=3,nom_sjw=1";

            //bitrateFD += ",nom_brp=20,nom_tseg1=12,nom_tseg2=3,nom_sjw=1";
            //bitrateFD += ",nom_brp=20,nom_tseg1=12,nom_tseg2=3,nom_sjw=1";
            //bitrateFD += ",nom_brp=20,nom_tseg1=12,nom_tseg2=3,nom_sjw=1";
            //bitrateFD += ",nom_brp=20,nom_tseg1=12,nom_tseg2=3,nom_sjw=1";

            //bitrateFD += ",data_brp=4,data_tseg1=7,data_tseg2=2,data_sjw=1";
            //bitrateFD += ",data_brp=2,data_tseg1=7,data_tseg2=2,data_sjw=1";
            //bitrateFD += ",data_brp=1,data_tseg1=7,data_tseg2=2,data_sjw=1";
            //bitrateFD += ",data_brp=1,data_tseg1=5,data_tseg2=2,data_sjw=1";

            m_PcanHandle = PCANBasic.PCAN_USBBUS1;
            stsResult = PCANBasic.InitializeFD(
                m_PcanHandle,
                bitrateFD);

            m_IsFD = true;
            isConnected = false;
            if (stsResult != TPCANStatus.PCAN_ERROR_OK)
            {
                //if (stsResult != TPCANStatus.PCAN_ERROR_CAUTION)
                //{
                //    //MessageBox.Show(GetFormatedError(stsResult));
                //    _isConnected = false;
                //}
                //else
                //{
                //    //IncludeTextMessage("******************************************************");
                //    //IncludeTextMessage("The bitrate being used is different than the given one");
                //    //IncludeTextMessage("******************************************************");
                //    stsResult = TPCANStatus.PCAN_ERROR_OK;
                //    _isConnected = true;
                //}
                

                
                return (PCANReturnCode.PCAN_ERROR);  // p6p
            }
            else
            {
                //_isConnected = true;
                //// Prepares the PCAN-Basic's PCAN-Trace file
                ////
                ////ConfigureTraceFile();

                //// Sets the connection status of the main-form
                ////
                OpenLog();
                isConnected = true;
                //SetConnectionStatus();
                SetConnectionStatus(stsResult == TPCANStatus.PCAN_ERROR_OK);
            }

            // p6p
            UInt16 ipos = (UInt16)(m_PcanHandle - (UInt16)0x51);


            return (PCANReturnCode.PCAN_OK);

        }

        public void StopPCANComm()
        {

            PCANStop = true;
            PCANBasic.Uninitialize(m_PcanHandle);
            if (m_ReadThread != null)
            {
                m_ReadThread.Abort();
                m_ReadThread.Join();
                m_ReadThread = null;
            }

            SetConnectionStatus(false);
            isConnected = false;
            // p6p
            UInt16 ipos = (UInt16)(m_PcanHandle - (UInt16)0x51);

            CloseLog();

        }


        public void Write(UInt16 canid, byte[] data)
        {
            TPCANMsg CANMsg;

            // We create a TPCANMsg message structure 
            //
            CANMsg = new TPCANMsg();
            CANMsg.DATA = new byte[data.Length];

            // We configurate the Message.  The ID,
            // Length of the Data, Message Type
            // and the data
            //
            CANMsg.ID = canid;
            CANMsg.LEN = (byte)data.Length;
            CANMsg.MSGTYPE = TPCANMessageType.PCAN_MESSAGE_STANDARD;

            for (int i = 0; i < data.Length; i++) CANMsg.DATA[i] = data[i];
            PCANBasic.Write(m_PcanHandle, ref CANMsg);
        }

        public DateTime WriteFD(UInt16 id, byte dlc, byte[] data)
        {
            TPCANMsgFD CANMsg;

            // We create a TPCANMsg message structure 
            //
            CANMsg = new TPCANMsgFD();
            CANMsg.DATA = new byte[64];
            data.CopyTo(CANMsg.DATA, 0);

            // We configurate the Message.  The ID,
            // Length of the Data, Message Type
            // and the data
            //
            CANMsg.ID = id;
            CANMsg.MSGTYPE = TPCANMessageType.PCAN_MESSAGE_STANDARD;
            CANMsg.DLC = dlc;

            CANMsg.MSGTYPE |= TPCANMessageType.PCAN_MESSAGE_FD;
            CANMsg.MSGTYPE |= TPCANMessageType.PCAN_MESSAGE_BRS;

            //CANMsg.MSGTYPE = (chbExtended.Checked) ? TPCANMessageType.PCAN_MESSAGE_EXTENDED : TPCANMessageType.PCAN_MESSAGE_STANDARD;
            //CANMsg.MSGTYPE |= (chbFD.Checked) ? TPCANMessageType.PCAN_MESSAGE_FD : TPCANMessageType.PCAN_MESSAGE_STANDARD;
            //CANMsg.MSGTYPE |= (chbBRS.Checked) ? TPCANMessageType.PCAN_MESSAGE_BRS : TPCANMessageType.PCAN_MESSAGE_STANDARD;

            PCANBasic.WriteFD(m_PcanHandle, ref CANMsg);
            return DateTime.Now;
        }

        //public void WriteStartCommand()
        //{
        //    TPCANMsg CANMsg;

        //    // We create a TPCANMsg message structure 
        //    //
        //    CANMsg = new TPCANMsg();
        //    CANMsg.DATA = new byte[8];

        //    // We configurate the Message.  The ID,
        //    // Length of the Data, Message Type
        //    // and the data
        //    //
        //    CANMsg.ID = 0x0443;
        //    CANMsg.LEN = 2;
        //    CANMsg.MSGTYPE = TPCANMessageType.PCAN_MESSAGE_STANDARD;

        //    CANMsg.DATA[0] = 0x01;
        //    CANMsg.DATA[1] = 0x41;

        //    PCANBasic.Write(m_PcanHandle, ref CANMsg);

        //}

        //public void WriteConnect()
        //{
        //    UInt16 id = 0x7E4;
        //    byte[] write = { 0x02, 0x10, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00 };
        //    var time = WriteFD(id, 8, write);
        //}

        //public void WritePraOn()
        //{
        //    UInt16 id = 0x7E4;
        //    byte[] write = { 0x04, 0x2F, 0xF0, 0x33, 0x03, 0x00, 0x00, 0x00 };
        //    var time = WriteFD(id, 8, write);
        //}

        //public void WritePraOff()
        //{
        //    UInt16 id = 0x7E4;
        //    byte[] write = { 0x04, 0x2F, 0xF0, 0x33, 0x00, 0x00, 0x00, 0x00 };
        //    var time = WriteFD(id, 8, write);
        //}
        #endregion

        // -------------------
        // ex) SetTimerBy10ms(10, 10)  // 10 ms
        // -------------------
        //public void SetTimerBy10ms(int nid, int intv)
        //{
        //    intv = (int)(intv / 10); // 100ms --> 1 tick
        //    if (intv < 1) intv = 1;

        //    switch (nid)
        //    {
        //        case 10: t010 = new mtTimerVar(true, intv, 0); break;
        //    }
        //}

        //public void SetTimer(int nid, int intv)
        //{
        //    intv = (int)((double)intv / 100.0); // 100ms --> 1 tick
        //    if (intv < 1) intv = 1;

        //    switch (nid)
        //    {
        //        case 1: t001 = new mtTimerVar(true, intv, 0); break;
        //    }
        //}

        //// ----------------------------------------
        ////
        //// ----------------------------------------
        //public void KillTimer(int nid)
        //{
        //    switch (nid)
        //    {
        //        case 1: t001.Reset(); break;   // 100ms Timer
        //        case 10: t010.Reset(); break;  // 10ms Timer
        //    }
        //}

        //public void TimerEvent10()
        //{
        //    // 10ms timer
        //    //if (t010.enable)
        //    //{
        //    //    t010.tick++;
        //    //    if (t010.tick >= t010.limit)
        //    //    {
        //    //        t010.tick = 0;

        //    //        // --------------------------------------
        //    //        // 
        //    //        // --------------------------------------                    
        //    //    }
        //    //}
        //}

        //public void TimerEvent100()
        //{
        //    // 100ms Timer
        //    if (t001.enable)
        //    {
        //        t001.tick++;
        //        if (t001.tick >= t001.limit)
        //        {
        //            t001.tick = 0;

        //        }

                
        //    }
        //}


        // ------------------------------------------------
        // 
        // ------------------------------------------------
        public void OpenLog()
        {
            string fldpath = m_logpath + "\\CAN\\" + DateTime.Now.ToString("yyyy_MM_dd");
            try
            {
                DirectoryInfo di = new DirectoryInfo(fldpath);
                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }

            fldpath = fldpath + "\\CAN_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".log";
            w_logstream = new StreamWriter(fldpath, true, System.Text.Encoding.UTF8);

            WriteLog("Created at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            WriteLog("-------------------------------------------------");
        }

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        public void CloseLog()
        {
            if (w_logstream != null)
            {
                w_logstream.Close();
                w_logstream = null;
            }
        }

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        private void WriteLog(string m_logstring)
        {
            try
            {
                if (w_logstream != null)
                {
                    w_logstream.WriteLine(m_logstring);
                    w_logstream.Flush();
                }
            }
            catch { }
        }

        // -------------
        //
        // -------------
        public int GetBitsValuebyPos(byte[] m_data, int m_start, int m_len)
        {
            int m_ret = 0;
            int bitcount = 0;
            int[] bitvalues = new int[] { 1, 2, 4, 8, 16, 32, 64, 128 };
            int b_data;

            if (m_start < 0 || m_start > 63) return (-1);
            if (m_len < 1 || m_len > 64) return (-1);
            if ((m_start + m_len) > 64) return (-1);
            if (m_data.Length < 8) return (-1);

            int start_bte = m_start / 8;
            int start_pos = m_start % 8;
            int m_mul = 1;

            for (int i = start_bte; bitcount < m_len; i++)
            {
                b_data = (int)m_data[i];
                for (int m = start_pos; m < 8; m++)
                {
                    if ((b_data & bitvalues[m]) != 0x00)
                    {
                        m_ret += m_mul;
                    }

                    m_mul *= 2;
                    bitcount++;
                    if (bitcount >= m_len) break;
                }

                start_pos = 0;
            }
            return (m_ret);
        }

        public void AnalysisPAckets(TPCANMsgFD theMessg)
        {
            UInt32 addr = theMessg.ID & 0xffffffff;
            float fvalue = 0;

            // -
            // CC Control
            // -
            if ((m_cc_control.Signal_Addr & 0xffffffff) == addr)
            {
                string msg = BitConverter.ToString(theMessg.DATA).Replace("-", " ");
               
                fvalue = GetBitsValuebyPos(theMessg.DATA, m_cc_control.Signal_Offset, m_cc_control.Signal_Size) * m_cc_control.Signal_Factor;
                WriteLog("  >> R, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + theMessg.ID.ToString("X8") + ", " + msg + 
                         ", " + fvalue.ToString("F2") +"(A)");
                if (fvalue > 0.01f)
                {
                    OnGotValue?.Invoke(ch, fvalue, 1);
                    //m_frmMain.GotBMSControlValues(ch, fvalue, 1);
                }
            }

            // -
            // CP Control
            // -
            if ((m_cp_control.Signal_Addr & 0xffffffff) == addr)
            {
                string msg = BitConverter.ToString(theMessg.DATA).Replace("-", " ");
                WriteLog("  >> R, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + theMessg.ID.ToString("X8") + ", " + msg +
                         ", " + fvalue.ToString("F2") + "(W)");

                fvalue = GetBitsValuebyPos(theMessg.DATA, m_cc_control.Signal_Offset, m_cc_control.Signal_Size) * m_cp_control.Signal_Factor;
                if (fvalue > 0.01f)
                {
                    OnGotValue?.Invoke(ch, fvalue, 2);
                    //m_frmMain.GotBMSControlValues(ch, fvalue, 2);
                }
            }
        }
    }
}
