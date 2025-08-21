using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MinTech.ABTClass
{
    class cls_devInsulationTester
    {
        private float it_value = 0;
        public float InsulationR_Value
        {
            get { return it_value; }
        }

        // -----------------------------------------------------
        // Insulation Tester Scanning Type
        // 0 : Insulation Tester Only
        // 1 : + & - scan with Relay
        // -----------------------------------------------------
        public enum InsulTest_SCAN_TYPE { IT_Only = 0, WithRelay };
        private InsulTest_SCAN_TYPE mInsulTestType = InsulTest_SCAN_TYPE.WithRelay;
        public InsulTest_SCAN_TYPE IT_ScanType
        {
            get { return mInsulTestType; }
            set { mInsulTestType = value; }
        }

        // -----------------------------------------------------
        // Communication Port for Insulation Tester
        // -----------------------------------------------------
        private string m_it_strcomport = "COM1";
        public string mcz_it_comport_number
        {
            get { return m_it_strcomport; }
            set { m_it_strcomport = value; }
        }
        // -----------------------------------------------------
        // Communication speed  for Insulation Tester
        // -----------------------------------------------------
        private int m_it_intbaudrate = 115200;
        public int mcz_it_baudrate
        {
            get { return m_it_intbaudrate; }
            set { m_it_intbaudrate = value; }
        }

        // -----------------------------------------------------
        // Communication Port for Insulation Tester
        // -----------------------------------------------------
        private string m_rl_strcomport = "COM1";
        public string mcz_relay_comport_number
        {
            get { return m_rl_strcomport; }
            set { m_rl_strcomport = value; }
        }
        // -----------------------------------------------------
        // Communication speed  for Insulation Tester
        // -----------------------------------------------------
        private int m_rl_intbaudrate = 9600;
        public int mcz_relay_baudrate
        {
            get { return m_rl_intbaudrate; }
            set { m_rl_intbaudrate = value; }
        }


        // ----------------------
        //
        // ----------------------
        public enum SERIALSTATUS { NOT_CONNECTED, CONNECTED, OK, ERROR };
        private const ushort R_OK = 0;
        private const ushort R_ERR = 1;


        // ----------------------------------------------------------
        // 
        // ----------------------------------------------------------
        int ch = 0;  // 실제 번호는 1부터임.
        public int IT_Ch_No
        {
            get { return ch; }
            set { ch = value; }
        }

        // -----------------------------------------
        //
        // -----------------------------------------
        private int mInsulRelayStep = 0;      // 0-ready AND ch2 off, 1-ch1 on, 2-ch1 measure, 3-ch1 off, 4-ch3 on,  5-ch2 measure, 6-ch2 off
        private int mInsulTesterSTep = 0;     // 0-ready, 1-Set, 2-measure
        //private int mInsulTestTick = 10;
        //private bool STOPInsul = false;

        // -----------------------------------------
        //
        // -----------------------------------------
        public enum INSULATIONTESTERSTATUS { IDLE, START, TESTING, DONE };
        public INSULATIONTESTERSTATUS mInsulTestStatus = INSULATIONTESTERSTATUS.IDLE;

        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        private int test_voltage = 500;
        public int TestVoltage
        {
            get { return test_voltage; }
            set { test_voltage = value; }
        }
        private int test_time = 60;
        public int TestTime
        {
            get { return test_time; }
            set { test_time = value; }
        }

        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        ABT.Mainframe m_frmMain;
        public SerialPort m_it_serial = new SerialPort();  // insulation tester
        public SerialPort m_rl_serial = new SerialPort();  // +- swap relay

        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        private string m_logpath = "";
        public string datalog_path
        {
            get { return m_logpath; }
            set { m_logpath = value; }
        }
        private StreamWriter w_logstream = null;

        public List<byte[]> m_it_rxbuff = new List<byte[]>();
        public List<byte[]> m_rl_rxbuff = new List<byte[]>();
        public int m_it_listcount = 0;
        public int m_rl_listcount = 0;

        public string str_relaystatus = "";
        //public bool m_rxdone = false;

        // ------------------------------------
        // Received buffer
        // ------------------------------------
        public const int RX_BUFF_SIZE = 1048; //4096 8192;
        public int rxcount_it = 0;
        public int rxcount_rl = 0;
        private byte[] rxbuff_it = new byte[RX_BUFF_SIZE]; 
        private byte[] rxbuff_rl = new byte[RX_BUFF_SIZE]; 

        public byte[] msgbyte_it = new byte[1];
        public byte[] msgbyte_rl = new byte[1];

        // ------------------------------------
        // 
        // ------------------------------------
        public string strComError;
        public bool isRelayConnected = false;
        public bool isConnected = false;

        // ------------------------------------------------
        //ghbaik
        // ------------------------------------------------
        DateTime starttime = DateTime.Now;
        public DateTime STime = DateTime.Now;
        public DateTime ETime = DateTime.Now;
        public DateTime GapTime = DateTime.Now;
        public TimeSpan ProcessTime = new TimeSpan(0, 0, 1);

        private struct mtTimerVar
        {
            public bool enable;
            public int limit;      // 1-100ms
            public int tick;       // 1-100ms

            public mtTimerVar(bool pEnable, int plimit, int pTick)
            {
                enable = pEnable;
                limit = plimit;
                tick = pTick;
            }
            public void Reset()
            {
                enable = false;
                limit = 1;
                tick = 0;
            }
        };

        private mtTimerVar t001 = new mtTimerVar(false, 1, 0);  // 1sec
                                                                //private mtTimerVar t002 = new mtTimerVar(false, 1, 0);  // 1sec

        // ------------------------------------------------------
        // Step End Event
        // ------------------------------------------------------
        public delegate void RaiseStepEndEventHandler(int ch);  
        public RaiseStepEndEventHandler OnStepEnd = null;

        // ------------------------------------------------------
        // Packet Receive Event
        // ------------------------------------------------------
        public enum PACKetType { INSULationTEster = 0, RelayForSwitching };

        public delegate void RaiseReceivedPacketEventHandler(PACKetType ptype);
        public RaiseReceivedPacketEventHandler OnPacketReceived = null;

        // ------------------------------------------------------
        // Connect Event
        // ------------------------------------------------------
        public delegate void RaiseConnectEventHandler(int ch); // ABT.Mainframe.DeViceTyPe m_dvtype
        public RaiseConnectEventHandler OnConnected_it = null;
        public RaiseConnectEventHandler OnConnected_rl = null;

        // ------------------------------------------------------
        // Disonnect Event
        // ------------------------------------------------------
        public delegate void RaiseDisonnectEventHandler(int ch);  // ABT.Mainframe.DeViceTyPe m_dvtype
        public RaiseDisonnectEventHandler OnIsNotConnected_it = null;
        public RaiseDisonnectEventHandler OnIsNotConnected_rl = null;

        // ------------------------------------------------------
        // Read data packet
        // ------------------------------------------------------
        public delegate void ReadPacketEventHandler(int ch);
        public ReadPacketEventHandler OnReadITData = null;

        public cls_devMBT.ACIAMeasureResultData MeasureData = new cls_devMBT.ACIAMeasureResultData();

        // ------------------------------------------------------
        // Constructor, Distructor
        // ------------------------------------------------------
        public cls_devInsulationTester(int mch, ABT.Mainframe mfrm)
        {
            m_frmMain = mfrm;
            ch = mch;

            OnPacketReceived += ReceivedPacketData;

            starttime = DateTime.Now;

            MeasureData.Reset();

            mfrm.OnTick100ms += TimerEvent100;
            mfrm.OnTick10ms += TimerEvent10;

        }
        public cls_devInsulationTester(int mch, ABT.Mainframe mfrm, string lpath)
        {
            m_frmMain = mfrm;
            ch = mch;

            m_logpath = lpath;

            OnPacketReceived += ReceivedPacketData;

            starttime = DateTime.Now;

            MeasureData.Reset();

            mfrm.OnTick100ms += TimerEvent100;
            mfrm.OnTick10ms += TimerEvent10;

        }
        ~cls_devInsulationTester()
        {
            if (this.m_it_serial.IsOpen)
            {
                ClosePort_it();
            }
            if (this.m_rl_serial.IsOpen)
            {
                ClosePort_rl();
            }
        }

        // -------------------------------------------------------
        // open communication port
        // -------------------------------------------------------
        public bool StartSerial_it()
        {
            if (mInsulTestType == InsulTest_SCAN_TYPE.WithRelay && !isRelayConnected)
            {
                return false;
            }

            try
            {
                isConnected = false;
                if (m_it_strcomport == "")
                {
                    //MessageBox.Show("통신포트가 설정되지 않았습니다.");
                    return false;
                }

                //ClosePort();
                if (this.m_it_serial.IsOpen)
                {
                    try
                    {
                        this.m_it_serial.Close();
                    }
                    catch { }
                }

                rxcount_it = 0;

                // ---------------------------------------------------------
                // Set comport
                // ---------------------------------------------------------
                this.m_it_serial.ReadBufferSize = 2048;
                this.m_it_serial.WriteBufferSize = 2048;
                this.m_it_serial.BaudRate = m_it_intbaudrate;
                this.m_it_serial.DataBits = 8;
                this.m_it_serial.StopBits = StopBits.One;

                this.m_it_serial.Parity = Parity.None;

                this.m_it_serial.Handshake = Handshake.None;
                this.m_it_serial.PortName = m_it_strcomport;        // COM1, COM2,...
                this.m_it_serial.RtsEnable = true; // false;
                this.m_it_serial.DtrEnable = true; // false;

                this.m_it_serial.Open();
                if (!this.m_it_serial.IsOpen) return false;

                this.m_it_serial.DataReceived += new SerialDataReceivedEventHandler(it_EventDataReceived);
                this.m_it_serial.ErrorReceived += new SerialErrorReceivedEventHandler(it_EventErrorReceived);

                // buffer clear
                int rsize = m_it_serial.BytesToRead;
                m_it_serial.Read(rxbuff_it, rxcount_it, rsize);
                rxcount_it = 0;

                isConnected = true;

                return true;
            }

            catch
            {
                //MessageBox.Show("Comport Error : " + ex.Message);
                //return false;
            }
            return false;
        }
        public bool StartSerial_rl()
        {
            if (mInsulTestType != InsulTest_SCAN_TYPE.WithRelay)
            {
                isRelayConnected = true;
                return true;
            }

            try
            {
                isRelayConnected = false;
                if (m_rl_strcomport == "")
                {
                    return false;
                }

                if (this.m_rl_serial.IsOpen)
                {
                    try
                    {
                        this.m_rl_serial.Close();
                    }
                    catch { }
                }

                rxcount_rl = 0;

                // ---------------------------------------------------------
                // Set comport
                // ---------------------------------------------------------
                this.m_rl_serial.ReadBufferSize = 2048;
                this.m_rl_serial.WriteBufferSize = 2048;
                this.m_rl_serial.BaudRate = m_rl_intbaudrate;
                this.m_rl_serial.DataBits = 8;
                this.m_rl_serial.StopBits = StopBits.One;

                this.m_rl_serial.Parity = Parity.None;

                this.m_rl_serial.Handshake = Handshake.None;
                this.m_rl_serial.PortName = m_it_strcomport;        // COM1, COM2,...
                this.m_rl_serial.RtsEnable = true; // false;
                this.m_rl_serial.DtrEnable = true; // false;

                this.m_rl_serial.Open();
                if (!this.m_rl_serial.IsOpen) return false;

                this.m_rl_serial.DataReceived += new SerialDataReceivedEventHandler(rl_EventDataReceived);
                this.m_rl_serial.ErrorReceived += new SerialErrorReceivedEventHandler(rl_EventErrorReceived); 

                // buffer clear
                int rsize = m_rl_serial.BytesToRead;
                m_it_serial.Read(rxbuff_rl, rxcount_rl, rsize);
                rxcount_rl = 0;

                isRelayConnected = true;

                return true;
            }

            catch
            {
                //MessageBox.Show("Comport Error : " + ex.Message);
                //return false;
            }
            return false;
        }

        // -------------------------------------------------------
        // close com port
        // -------------------------------------------------------
        public void StopSerial()
        {

            ClosePort_it();
            ClosePort_rl();

            try
            {
                this.m_it_serial.DataReceived -= it_EventDataReceived;
                this.m_it_serial.ErrorReceived -= it_EventErrorReceived;
            }
            catch { }
            isConnected = false;

            try
            {
                if (mInsulTestType == InsulTest_SCAN_TYPE.WithRelay)
                {
                    this.m_rl_serial.DataReceived -= rl_EventDataReceived;
                    this.m_rl_serial.ErrorReceived -= rl_EventErrorReceived;
                }
            }
            catch { }
            isRelayConnected = false;

        }

        // -------------------------------------------------------
        // close com port
        // -------------------------------------------------------
        public async void ClosePort_it()
        {
            try
            {
                if (m_it_serial.IsOpen)
                {
                    await Task.Run(() => m_it_serial.DiscardInBuffer());
                    await Task.Run(() => m_it_serial.DiscardOutBuffer());
                    await Task.Run(() => m_it_serial.Close());
                }
            }
            catch //(Exception ex)
            {
                //MessageShow.Box(ex.ToString());
            }
        }
        public async void ClosePort_rl()
        {
            try
            {
                if (m_rl_serial.IsOpen)
                {
                    await Task.Run(() => m_rl_serial.DiscardInBuffer());
                    await Task.Run(() => m_rl_serial.DiscardOutBuffer());
                    await Task.Run(() => m_rl_serial.Close());
                }
            }
            catch //(Exception ex)
            {
                //MessageShow.Box(ex.ToString());
            }
        }

        // -------------------------------------------------------
        // close com port
        // -------------------------------------------------------
        public void ClosePortForced()
        {
            //this.SerialStop = true;

            ClosePort_it();
            ClosePort_rl();

            try
            {
                this.m_it_serial.DataReceived -= it_EventDataReceived;
                this.m_it_serial.ErrorReceived -= it_EventErrorReceived;
            }
            catch { }

            try
            {
                this.m_rl_serial.DataReceived -= rl_EventDataReceived;
                this.m_rl_serial.ErrorReceived -= rl_EventErrorReceived;
            }
            catch { }

            isConnected = false;
            isRelayConnected = false;
        }

        // -------------------------------------------------------
        // Output data to comport
        // -------------------------------------------------------
        public void SerialWrite_it(byte[] data)
        {
            try
            {
                //m_rxdone = false;
                strComError = "";

                if (!m_it_serial.IsOpen) return;
                m_it_serial.Write(data, 0, data.Length);

            }
            catch //(Exception ex)
            {
            }
        }
        public void SerialWrite_rl(byte[] data)
        {
            try
            {
                strComError = "";

                if (!m_rl_serial.IsOpen) return;
                m_rl_serial.Write(data, 0, data.Length);

            }
            catch //(Exception ex)
            {
            }
        }

        // ------------------------------------
        // 
        // ------------------------------------
        void it_EventDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!m_it_serial.IsOpen) return;

            int rsize = 0; // m_Serial.BytesToRead;

            try
            {
                if (m_it_serial.BytesToRead > 0)
                {
                    //rsize = serport.BytesToRead;

                    if (!m_it_serial.IsOpen) return;
                    m_it_serial.Read(rxbuff_it, rxcount_it, rsize = m_it_serial.BytesToRead);
                    rxcount_it += rsize;

                    if (rxcount_it > rxbuff_it.Length) { rxcount_it = rxbuff_it.Length; }

                    if (!m_it_serial.IsOpen) return;

                }
            }
            catch //(Exception ex)
            { }

            if (rxcount_it > 2)
            {
                if (!m_it_serial.IsOpen) return;

                bool packetfound = false;
                for (int i = 0; i < (rxcount_it - 1); i++)
                {
                    if (rxbuff_it[i] == 0x0d && rxbuff_it[i + 1] == 0x0a)  // "ST,"
                    {
                        packetfound = true;
                        break;
                    }
                }

                if (packetfound)
                {
                    msgbyte_it = new byte[rxcount_it];

                    Buffer.BlockCopy(rxbuff_it, 0, msgbyte_it, 0, rxcount_it);
                    rxcount_it = 0;

                    OnPacketReceived?.Invoke(PACKetType.INSULationTEster);                    
                }
            }
        }

        // ------------------------------------
        // 
        // ------------------------------------
        void it_EventErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            SerialError err = e.EventType;
            switch (err)
            {
                case SerialError.Frame: strComError = "[Serial Error] Hardware framing Error"; break;
                case SerialError.Overrun: strComError = "[Serial Error] Characters buffer over run"; break;
                case SerialError.RXOver: strComError = "[Serial Error] Input buffer overrun"; break;
                case SerialError.RXParity: strComError = "[Serial Error] Parity Error"; break;
                case SerialError.TXFull: strComError = "[Serial Error] Write buffer was fulled"; break;
                default: break;
            }
        }

        // ------------------------------------
        // 
        // ------------------------------------
        void rl_EventDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!m_rl_serial.IsOpen) return;

            
        }


        // ------------------------------------
        // 
        // ------------------------------------
        void rl_EventErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            SerialError err = e.EventType;
            switch (err)
            {
                case SerialError.Frame: strComError = "[Serial Error] Hardware framing Error"; break;
                case SerialError.Overrun: strComError = "[Serial Error] Characters buffer over run"; break;
                case SerialError.RXOver: strComError = "[Serial Error] Input buffer overrun"; break;
                case SerialError.RXParity: strComError = "[Serial Error] Parity Error"; break;
                case SerialError.TXFull: strComError = "[Serial Error] Write buffer was fulled"; break;
                default: break;
            }
        }


        // ------------------------------------------------------------------------
        // LOG
        // ------------------------------------------------------------------------
        // ------------------------------------------------
        // 
        // ------------------------------------------------
        private void OpenLog()
        {
            
            string _m_lpath = m_logpath + "\\Ch" + (ch + 1).ToString() + "_InsulationTester_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".ins";
            w_logstream = new StreamWriter(_m_lpath, true, System.Text.Encoding.UTF8);
        }

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        private void CloseLog()
        {
            if (w_logstream != null)
            {
                try
                {
                    w_logstream.Close();
                    w_logstream = null;
                }
                catch { }
            }
        }

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        //private void WriteLog(string m_logstring)
        //{
        //    if (w_logstream == null) { OpenLog(); }
        //    if (w_logstream != null)
        //    {
        //        w_logstream.WriteLine(m_logstring);
        //        w_logstream.Flush();
        //    }
        //}

        // ----------------------------------
        //
        // ----------------------------------
        public void ReceivedPacketData(PACKetType pTyPe)
        {
            if (pTyPe == PACKetType.INSULationTEster)
            {
                // Insulation Tester
                // --------------------
                // 
                // --------------------
                if (msgbyte_it.Length > 2)
                {
                    string insresult = Encoding.ASCII.GetString(msgbyte_it);
                    if (insresult != null)
                    {
                        if (mInsulTesterSTep == 2)
                        {
                            if (insresult.Length > 5)
                            {
                                if (mInsulTestType != InsulTest_SCAN_TYPE.WithRelay)
                                {
                                    t001.Reset();
                                    //t002.Reset();
                                    mInsulTesterSTep = 0;
                                }

                                float fres = 0.0f;
                                try
                                {
                                    insresult = insresult.Replace("\r", "");
                                    insresult = insresult.Replace("\n", "");
                                    float.TryParse(insresult, out fres);
                                }
                                catch
                                {

                                }
                                it_value = fres;

                                // aaaa,
                                if (mInsulRelayStep == 2) mInsulRelayStep = 3;
                                if (mInsulRelayStep == 5) mInsulRelayStep = 6;
                                mInsulTestStatus = INSULATIONTESTERSTATUS.DONE;


                                if (mInsulTestType != InsulTest_SCAN_TYPE.WithRelay)
                                {
                                    if (mInsulRelayStep == 3) OnStepEnd?.Invoke(ch);
                                }
                                else
                                {
                                    if (mInsulRelayStep == 6) OnStepEnd?.Invoke(ch);
                                }

                            }
                        }

                        if (mInsulTesterSTep == 1)
                        {
                            if (insresult.Substring(0, 3) == "0\r\n")
                            {
                                mInsulTesterSTep = 2;
                            }
                        }
                    }
                }

            }
            else
            {
                // Switching Relay
                str_relaystatus = "";
                if (msgbyte_rl.Length > 1)
                {
                    str_relaystatus = Encoding.ASCII.GetString(msgbyte_rl);
                }
                rxcount_rl = 0;
            }
        }


        // --------------------------------------------
        //  Relay
        // --------------------------------------------
        public void SetRelaySwitch(int ch, byte relay_no, byte onoff)
        {
            if (m_rl_serial == null) return;
            if (relay_no == 0) return;
            if (relay_no > 3) return;
            if (onoff > 1) return;

            byte[] ctrelay = new byte[7] { (byte)'R', (byte)'Y', 0x20, 0x30, 0x20, 0x30, 0x0d };
            if (relay_no == 3)
            {
                ctrelay[3] = (byte)'A';
            }
            else
            {
                ctrelay[3] += relay_no;
            }
            ctrelay[5] += onoff;


            SerialWrite_rl(ctrelay);
        }
        public void GetRelaySwitch(int ch)
        {
            if (m_rl_serial == null) return;

            byte[] ctrelay = new byte[3] { (byte)'R', (byte)'Y', 0x0d };
            SerialWrite_rl(ctrelay);
        }

        //private static DateTime DiagDelay(int MS)
        //{
        //    DateTime ThisMoment = DateTime.Now;
        //    TimeSpan duration = new TimeSpan(0, 0, 0, 0, MS);
        //    DateTime AfterWards = ThisMoment.Add(duration);

        //    while (AfterWards >= ThisMoment)
        //    {
        //        System.Windows.Forms.Application.DoEvents();
        //        ThisMoment = DateTime.Now;
        //    }
        //    return DateTime.Now;
        //}

        // --------------------------------------------
        // 
        // --------------------------------------------

        // ------------------------
        // Timer
        // ------------------------
        public void TimerEvent10()
        {

        }

        public void TimerEvent100()
        {
            // 100ms Timer
            if (t001.enable)
            {
                t001.tick++;
                if (t001.tick >= t001.limit)
                {
                    t001.tick = 0;

                    // --------------------
                    // 
                    // --------------------
                    if (mInsulTestType != InsulTest_SCAN_TYPE.WithRelay)
                    {
                        // -----------------------------------
                        // Original code is here
                        // -----------------------------------
                        SendCommandInsulationTester();
                        if (mInsulTesterSTep == 0)
                        {
                            mInsulTesterSTep = 1;
                            mInsulTestStatus = INSULATIONTESTERSTATUS.START;

                            SetTimer(1, 1000); // mInsulTestTick);
                            //KillTimer(2);
                        }
                        else
                        {
                            mInsulTestStatus = INSULATIONTESTERSTATUS.TESTING;
                            SetTimer(1, 1000);
                            //SetTimer(2, 1000);
                        }
                    }
                    else
                    {
                        // -----------------------------------
                        // Relay code is here
                        // -----------------------------------
                        switch (mInsulRelayStep)
                        {
                            case 0:
                                // Ready & ALl channel (cH1(+), cH2(-)) OFF 
                                SetRelaySwitch(ch, 3, 0);
                                SetTimer(1, 1000);
                                mInsulRelayStep = 1;
                                break;

                            case 1:
                                // Ready & Ch1 ON 
                                SetRelaySwitch(ch, 1, 1);
                                mInsulTesterSTep = 0;
                                SetTimer(1, 1000);
                                mInsulRelayStep = 2;
                                break;

                            case 2:
                                // ---------------------------------------
                                // ch1 Measure
                                // ---------------------------------------
                                SendCommandInsulationTester();
                                if (mInsulTesterSTep == 0)
                                {
                                    mInsulTesterSTep = 1;
                                    mInsulTestStatus = INSULATIONTESTERSTATUS.START;

                                    SetTimer(1, 1000); //SetTimer(1, mInsulTestTick);
                                    //KillTimer(2);
                                }
                                else
                                {
                                    mInsulTestStatus = INSULATIONTESTERSTATUS.TESTING;
                                    SetTimer(1, 1000);
                                    //SetTimer(2, 1000);
                                    //mInsulRelayStep = 3;
                                }
                                break;

                            case 3:
                                // Ch1 OFF
                                SetRelaySwitch(ch, 1, 0);
                                t001.Reset();  // p6p
                                //t002.Reset();  // p6p
                                break;


                            // p6p
                            case 4:
                                // Ready & ALl channel (CH1 & Ch2) OFF 
                                SetRelaySwitch(ch, 3, 0);
                                SetTimer(1, 1000);
                                mInsulRelayStep = 5;
                                break;


                            case 5: // p6p
                                // Ch2 ON
                                SetRelaySwitch(ch, 2, 1);
                                mInsulTesterSTep = 0;
                                SetTimer(1, 1000);
                                mInsulRelayStep = 6;
                                break;

                            case 6: // p6p
                                // ---------------------------------------
                                // ch2 Measure
                                // ---------------------------------------
                                SendCommandInsulationTester();
                                if (mInsulTesterSTep == 0)
                                {
                                    mInsulTesterSTep = 1;
                                    mInsulTestStatus = INSULATIONTESTERSTATUS.START;

                                    SetTimer(1, 1000);
                                    //KillTimer(2);
                                }
                                else
                                {
                                    mInsulTestStatus = INSULATIONTESTERSTATUS.TESTING;
                                    SetTimer(1, 1000);
                                    //SetTimer(2, 1000);
                                }

                                break;

                            case 7: // p6p
                                // Ch1 & Ch2 -off
                                SetRelaySwitch(ch, 3, 0);
                                t001.Reset();
                                //t002.Reset();
                                mInsulRelayStep = 0;
                                break;

                            default:
                                mInsulRelayStep = 0;

                                //STOPInsul = true; 
                                t001.Reset();
                                //t002.Reset();
                                break;

                        }
                    }
                }
            }

            
        }

        // ----------------------------------------
        //
        // ----------------------------------------
        public void SetTimer(int nid, int intv)
        {
            intv = (int)((double)intv / 100.0); // 100ms --> 1 tick
            if (intv < 1) intv = 1;

            switch (nid)
            {
                case 1: t001 = new mtTimerVar(true, intv, 0); break;
                //case 2: t002 = new mtTimerVar(true, intv, 0); break;
            }
        }

        // ----------------------------------------
        //
        // ----------------------------------------
        public void KillTimer(int nid)
        {
            switch (nid)
            {
                case 1: t001.Reset(); break;
                //case 2: t002.Reset(); break;
            }
        }

        // -----------------------------------------------------------------------------------
        // Insulation Tester
        // -----------------------------------------------------------------------------------
        //private System.Threading.Thread measThread = null;

        public void MBC500_MeasureInsulationTester(int plus_OR_minus)
        {
            mInsulTesterSTep = 0; 

            if (plus_OR_minus == 0) mInsulRelayStep = 0; 
            else mInsulRelayStep = 4; 

            //STOPInsul = false; 
            SetTimer(1, 1000);  // SetTimer(1, 200);
        }

        public void STartInsulationTester()
        {
            int delayTime = 1;
            int voltage = test_voltage; 
            int timer = test_time;

            float tpd = timer;

            string inst = String.Format("*RST; :VOLTage " + voltage.ToString() + "; :TIMer " + tpd.ToString("F3") + "; :DELay " + delayTime.ToString() + ";", voltage, timer + delayTime, delayTime);

            // mInsulTestTick = (int)(tpd + delayTime + 1) * 1000;


            inst = String.Format("{0} :COMParator:LIMit OFF,OFF;", inst);
            inst += " :MOHM:RANGe AUTO;";
            inst += " :STARt;\r\n";
            byte[] str = Encoding.ASCII.GetBytes(inst);
            SerialWrite_it(str);
        }

        public void SendCommandInsulationTester()
        {
            if (m_it_serial == null)
            {
                return;
            }

            switch (mInsulTesterSTep)
            {
                case 0:
                    it_value = 0;
                    STartInsulationTester();
                    break;
                case 1:
                    SerialWrite_it(Encoding.ASCII.GetBytes(":STATe?\r\n"));
                    break;
                case 2:
                    SerialWrite_it(Encoding.ASCII.GetBytes(":MEASure?\r\n"));
                    break;
            }
        }

    }
}
