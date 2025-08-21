using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.IO.Ports;
using System.Threading;

namespace MinTech.ABTClass
{
    class cls_devAUX_M7019
    {
        // ------------------------------------------------------
        // 
        // ------------------------------------------------------
        public delegate void ReadPacketEventHandler(int ModuleId, string strRead);
        public ReadPacketEventHandler OnReadAUXM7019Data = null;

        // ------------------------------------------------------
        // 
        // ------------------------------------------------------
        private SerialPort m_Serial = new SerialPort();
        private Thread m_ReadThread;

        private delegate void ReadDelegateHandler();
        private ReadDelegateHandler m_ReadDelegate;

        // -------------
        //
        // -------------
        private string m_SerialPort = "COM1";
        public string SerialPort
        {
            get { return m_SerialPort; }
            set { m_SerialPort = value; }
        }
        private int m_Baudrate = 115200;
        public int BaudRate
        {
            get { return m_Baudrate; }
            set { m_Baudrate = value; }
        }

        // ------------------------------------------------------
        // 연결된 모듈의 갯수 (통신 단위)
        // 통신 포트당 몇개의 모듈이 연결되어 있는지...
        // ------------------------------------------------------
        private int m_ModuleCount = 1;
        public int ModuleCount
        {
            get { return m_ModuleCount; }
            set { m_ModuleCount = value; }
        }

        // ------------------------------------------------------
        // 1 ~ m_ModuleCount
        // 만약 m_ModuleCount = 0 이면, m_ModuleId = 0
        // ------------------------------------------------------
        private int m_ModuleId = 1;
        public int ModduleIdWillbeRead
        {
            get { return m_ModuleId; }
            set { m_ModuleId = value; }
        }
        public int LastReadModuleID
        {
            get { return m_ModuleId; }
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
        //private bool m_pStart = false;


        // ------------------------------------
        // Received buffer
        // ------------------------------------
        public int rxcount = 0;
        public byte[] rxbuff = new byte[2048];    //[15360];        

        // ------------------------------------
        // 
        // ------------------------------------
        public bool SerialStop = false;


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

        private mtTimerVar t001 = new mtTimerVar(false, 1, 0);  
        private mtTimerVar t010 = new mtTimerVar(false, 1, 0);  

        // -------------------------------------
        // 배터와이는 동일 Serial 포트에 
        // 모듈이 1부터 6번까지 6개이며
        // 모듈당 8개씩 전압 할당됨.
        // -------------------------------------

        ABT.Mainframe m_frmMain = null;

        public cls_devAUX_M7019(ABT.Mainframe mFrm)
        {
            m_frmMain = mFrm;

            m_frmMain.OnTick100ms += TimerEvent100;
            m_frmMain.OnTick10ms += TimerEvent10;

            m_ReadDelegate = new ReadDelegateHandler(ReadSerial);
        }

        // ------------------------------------
        // 
        // ------------------------------------
        ~cls_devAUX_M7019()
        {
            if (this.m_Serial.IsOpen)
            {
                this.m_Serial.Close();
            }
        }

        // ------------------------------------
        // 
        // ------------------------------------
        public void SetCancel()
        {
            this.SerialStop = true;
        }

        // ------------------------------------
        // 
        // ------------------------------------
        public void ClearCancel()
        {
            this.SerialStop = false;
        }

        // -------------------------------------------------------
        // open communication port
        // -------------------------------------------------------
        public bool StartSerial() //OpenPort()
        {
            try
            {
                isConnected = false;
                if (m_SerialPort == "")
                {
                    //MessageBox.Show("통신포트가 설정되지 않았습니다.");
                    return false;
                }

                if (this.m_Serial.IsOpen)
                {
                    this.m_Serial.Close();
                }

                rxcount = 0;
                //m_pStart = false;

                // ---------------------------------------------------------
                // Set comport
                // ---------------------------------------------------------
                this.m_Serial.ReadBufferSize = 2048;
                this.m_Serial.WriteBufferSize = 2048;
                this.m_Serial.BaudRate = m_Baudrate;
                this.m_Serial.DataBits = 8;
                this.m_Serial.StopBits = StopBits.One;

                this.m_Serial.Parity = Parity.None;

                this.m_Serial.Handshake = Handshake.None;
                this.m_Serial.PortName = m_SerialPort;        // COM1, COM2,...
                this.m_Serial.RtsEnable = true; // false;
                this.m_Serial.DtrEnable = true; // false;

                this.m_Serial.Open();
                if (!this.m_Serial.IsOpen) return false;

                this.m_Serial.DataReceived += new SerialDataReceivedEventHandler(EventDataReceived);
                this.m_Serial.ErrorReceived += new SerialErrorReceivedEventHandler(EventErrorReceived);

                this.SerialStop = false;

                System.Threading.ThreadStart threadDelegate = new System.Threading.ThreadStart(this.SerialReadThreadFunc);
                m_ReadThread = new System.Threading.Thread(threadDelegate);
                m_ReadThread.IsBackground = true;
                m_ReadThread.Start();

                isConnected = true;

                //SetTimerBy10ms(10, 50);  // 50ms x 6 = 300ms                
                SetTimer(10, 300);

                OpenLog();

                return true;
            }

            catch // (Exception ex)
            {
                //MessageBox.Show("Comport Error : " + ex.Message);
                return false;
            }
            //return false;
        }

        // -------------------------------------------------------
        // close com port
        // -------------------------------------------------------
        public void StopSerial()
        {
            //this.m_CancelWork = false;
            this.SerialStop = true;
            try
            {
                if (this.m_Serial.IsOpen) { this.m_Serial.Close(); }
            }
            catch { }

            if (m_ReadThread != null)
            {
                m_ReadThread.Abort();
                m_ReadThread.Join();
                m_ReadThread = null;
            }

            isConnected = false;
            //m_pStart = false;

            CloseLog();

        }


        // -------------------------------------------------------
        // close com port
        // -------------------------------------------------------
        public void ClosePortForced()
        {
            this.SerialStop = true;
            try
            {
                if (this.m_Serial.IsOpen) { this.m_Serial.Close(); }
            }
            catch { }

            isConnected = false;

            CloseLog();
        }

        // ------------------------------------
        // 
        // ------------------------------------
        private void SerialReadThreadFunc()
        {
            //UInt32 iBuffer;

            if (!this.m_Serial.IsOpen) return;
            while (!SerialStop)
            {
                m_ReadDelegate.Invoke();
            }
        }



        // -------------------------------------------------------
        // Output data to comport
        // mModuleId : base 1 ~ 
        // -------------------------------------------------------
        public void SerialCmdWrite(int mModuleId)
        {
            try
            {
                byte[] sndata = new byte[4] { (byte)'#', 0x30, 0x31, 0x0d };
                sndata[2] = (byte)(0x30 + mModuleId);
                m_Serial.Write(sndata, 0, sndata.Length);
                m_ModuleId = mModuleId;

                string msg = BitConverter.ToString(sndata).Replace("-", " ");
                WriteLog("[TX : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
            }
            catch //(Exception ex)
            {
            }
        }


        // -------------------------------------------------------
        // Output data to comport
        // -------------------------------------------------------
        public void SerialWrite(byte[] data)
        {
            try
            {
                m_Serial.Write(data, 0, data.Length);
                //string msg = BitConverter.ToString(data).Replace("-", " ");                
            }
            catch //(Exception ex)
            {
            }
        }


        // -------------------------------------------------------
        // Input data from comport [Thread]
        // Current only for AV Cycler
        // -------------------------------------------------------
        private void ReadSerial()
        {
            //bool bfound = false;

            // ----------------------------------------------------
            //    0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15
            // ----------------------------------------------------
            //   AA 55 08 C0 00 CC EA BB AA 55 08 C0 00 CC EA BB
            // ----------------------------------------------------
            do
            {
                //bfound = false;
                if (rxcount > 2)
                {
                    for (int i = 0; i < rxcount; i++)
                    {
                        if (rxbuff[i] == 0x0d)
                        {
                            byte[] rxstr = new byte[i];

                            Buffer.BlockCopy(rxbuff, 0, rxstr, 0, i);
                            rxcount = 0;

                            string msg = Encoding.ASCII.GetString(rxstr);
                            WriteLog("[RX : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "], MdlId=" + m_ModuleId.ToString() + "," + msg);

                            OnReadAUXM7019Data?.Invoke(m_ModuleId, msg);
                            m_ModuleId = (m_ModuleId < m_ModuleCount) ? m_ModuleId + 1 : 1;
                            break;
                        }

                    }

                }
                Thread.Sleep(1);
            } while (!SerialStop);
        }

        // ------------------------------------
        // 
        // ------------------------------------
        void EventDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!m_Serial.IsOpen) return;
            int rsize = 0; // m_Serial.BytesToRead;

            try
            {
                if (m_Serial.BytesToRead > 0)
                {
                    rsize = m_Serial.BytesToRead;
                    m_Serial.Read(rxbuff, rxcount, rsize);
                    rxcount += rsize;

                    if (rxcount > rxbuff.Length) { rxcount = rxbuff.Length; }
                }
            }
            catch { }
        }

        // ------------------------------------
        // 
        // ------------------------------------
        void EventErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            SerialError err = e.EventType;
            //switch (err)
            //{
            //    case SerialError.Frame: strComError = "[Serial Error] Hardware framing Error"; break;
            //    case SerialError.Overrun: strComError = "[Serial Error] Characters buffer over run"; break;
            //    case SerialError.RXOver: strComError = "[Serial Error] Input buffer overrun"; break;
            //    case SerialError.RXParity: strComError = "[Serial Error] Parity Error"; break;
            //    case SerialError.TXFull: strComError = "[Serial Error] Write buffer was fulled"; break;
            //    default: break;
            //}
        }

        // -------------------
        // ex) SetTimerBy10ms(10, 10)  // 10 ms
        // -------------------
        public void SetTimerBy10ms(int nid, int intv)
        {
            intv = (int)(intv / 10); // 100ms --> 1 tick
            if (intv < 1) intv = 1;

            switch (nid)
            {
                case 10: t010 = new mtTimerVar(true, intv, 0); break;
            }
        }

        public void SetTimer(int nid, int intv)
        {
            intv = (int)((double)intv / 100.0); // 100ms --> 1 tick
            if (intv < 1) intv = 1;

            switch (nid)
            {
                case 1: t001 = new mtTimerVar(true, intv, 0); break;
                case 10: t010 = new mtTimerVar(true, intv, 0); break;
            }
        }

        // ----------------------------------------
        //
        // ----------------------------------------
        public void KillTimer(int nid)
        {
            switch (nid)
            {
                case 1: t001.Reset(); break;   // 100ms Timer
                case 10: t010.Reset(); break;  // 10ms Timer
            }
        }

        public void TimerEvent10()
        {
            // 10ms timer
            if (t010.enable)
            {
                t010.tick++;
                if (t010.tick >= t010.limit)
                {
                    t010.tick = 0;

                    // --------------------------------------
                    // 
                    // --------------------------------------
                    if (isConnected)
                    {
                        SerialCmdWrite(m_ModuleId);
                    }
                }


            }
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

                    // --------------------------------------
                    // 마지막 주파수 받고 4초동안 END 못받으면
                    // --------------------------------------
                    if (isConnected)
                    {
                        SerialCmdWrite(m_ModuleId);
                    }
                }

                
            }
        }


        // ------------------------------------------------
        // 
        // ------------------------------------------------
        public void OpenLog()
        {
            string fldpath = m_logpath + "\\Aux7019ABT\\" + DateTime.Now.ToString("yyyy_MM_dd");
            try
            {
                DirectoryInfo di = new DirectoryInfo(fldpath);
                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }

            fldpath = fldpath + "\\Aux7019ABT_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".aux";
            w_logstream = new StreamWriter(fldpath, true, System.Text.Encoding.UTF8);

            WriteLog("Created at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            WriteLog("SerialPort = " + SerialPort);
            WriteLog("BaudRate = " + BaudRate.ToString());
            WriteLog("Module Count = " + ModuleCount.ToString());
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
    }
}
