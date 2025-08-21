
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
    class cls_devPowerSupply_PT
    {
        private int ch = 0;
        public int Ch
        {
            get { return ch; }
            set { ch = value; }
        }

        

        private bool m_enable = false;
        public bool EnableFlag
        {
            get { return m_enable; }
            set { m_enable = value; }
        }
        
        // -----------------------
        //
        // -----------------------
        private float sp_m_volt = 12;
        public float SP_Voltage
        {
            get { return sp_m_volt; }
            set { sp_m_volt = value; }
        }

        // -----------------------
        //
        // -----------------------
        private float pv_m_volt= 12;
        public float PV_Voltage
        {
            get { return pv_m_volt; }
        }


        public enum CMD_TYPE { SET_SP_VOLTAGE = 0, REQ_SP_VOLT,  SET_OUTPUT_ON, SET_OUTPUT_OFF, REQ_PV_VOLTAGE, ELSE };
        private CMD_TYPE m_lastcmd = CMD_TYPE.ELSE;
        
        // ------------------------------------------------------
        // 
        // ------------------------------------------------------
        public delegate void ReadPacketEventHandler(int mch, float value_pv);
        public ReadPacketEventHandler OnReadPS_PVData = null;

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
        private int m_Baudrate = 9600;
        public int BaudRate
        {
            get { return m_Baudrate; }
            set { m_Baudrate = value; }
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

        // ------------------------------------
        // Received buffer
        // ------------------------------------
        public int rxcount = 0;
        public byte[] txbuff = new byte[512];
        public byte[] rxbuff = new byte[512];    //[15360];        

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

        public cls_devPowerSupply_PT(ABT.Mainframe mFrm)
        {
            m_frmMain = mFrm;
            
            isConnected = false;

            m_frmMain.OnTick100ms += TimerEvent100;
            m_frmMain.OnTick10ms += TimerEvent10;

            m_ReadDelegate = new ReadDelegateHandler(ReadSerial);
        }

        // ------------------------------------
        // 
        // ------------------------------------
        ~cls_devPowerSupply_PT()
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
            ReqAction(CMD_TYPE.SET_OUTPUT_OFF, 0);

            KillTimer(1);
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

            CloseLog();

        }


        // -------------------------------------------------------
        // close com port
        // -------------------------------------------------------
        public void ClosePortForced()
        {
            this.SerialStop = true;
            KillTimer(1);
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
            if (!this.m_Serial.IsOpen) return;
            while (!SerialStop)
            {
                m_ReadDelegate.Invoke();
            }
        }


        // -------------------------------------------------------
        //
        // -------------------------------------------------------
        public void SetReadTimer()
        {
            if (isConnected)
            {
                SetTimer(1, 1000);
            }
        }

        // -------------------------------------------------------
        //
        // -------------------------------------------------------
        public void ReqAction(CMD_TYPE type, int value)
        {
            int ipos = 0;
            try
            {
                switch (type)
                {
                    case CMD_TYPE.SET_OUTPUT_ON:
                        txbuff[ipos++] = (byte)'O';
                        txbuff[ipos++] = (byte)'U';
                        txbuff[ipos++] = (byte)'T';
                        txbuff[ipos++] = (byte)'P';
                        txbuff[ipos++] = (byte)' ';
                        txbuff[ipos++] = (byte)'O';
                        txbuff[ipos++] = (byte)'N';
                        txbuff[ipos++] = 0x0a;
                        break;

                    case CMD_TYPE.SET_OUTPUT_OFF:
                        txbuff[ipos++] = (byte)'O';
                        txbuff[ipos++] = (byte)'U';
                        txbuff[ipos++] = (byte)'T';
                        txbuff[ipos++] = (byte)'P';
                        txbuff[ipos++] = (byte)' ';
                        txbuff[ipos++] = (byte)'O';
                        txbuff[ipos++] = (byte)'F';
                        txbuff[ipos++] = (byte)'F';
                        txbuff[ipos++] = 0x0a;
                        break;

                    case CMD_TYPE.SET_SP_VOLTAGE:
                        string vstr = value.ToString("D2");
                        char[] b = vstr.ToCharArray();

                        SetTimer(1, 1000);

                        txbuff[ipos++] = (byte)'V';
                        txbuff[ipos++] = (byte)'O';
                        txbuff[ipos++] = (byte)'L';
                        txbuff[ipos++] = (byte)'T';
                        txbuff[ipos++] = (byte)' ';
                        txbuff[ipos++] = (byte)b[0];
                        txbuff[ipos++] = (byte)b[1];
                        txbuff[ipos++] = 0x0a;
                        break;

                    case CMD_TYPE.REQ_SP_VOLT:
                        txbuff[ipos++] = (byte)'V';
                        txbuff[ipos++] = (byte)'O';
                        txbuff[ipos++] = (byte)'L';
                        txbuff[ipos++] = (byte)'T';
                        txbuff[ipos++] = (byte)'?';
                        txbuff[ipos++] = 0x0a;
                        break;

                    case CMD_TYPE.REQ_PV_VOLTAGE:
                        txbuff[ipos++] = (byte)'M';
                        txbuff[ipos++] = (byte)'E';
                        txbuff[ipos++] = (byte)'A';
                        txbuff[ipos++] = (byte)'S';
                        txbuff[ipos++] = (byte)':';
                        txbuff[ipos++] = (byte)'V';
                        txbuff[ipos++] = (byte)'O';
                        txbuff[ipos++] = (byte)'L';
                        txbuff[ipos++] = (byte)'T';
                        txbuff[ipos++] = (byte)'?';
                        txbuff[ipos++] = 0x0a;
                        break;
                }

                byte[] sndata = new byte[ipos];

                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);
                
                string msg = BitConverter.ToString(sndata).Replace("-", " ");
                WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
            }
            catch (Exception ex)//(Exception ex)
            {
            }
        }


        public void SetSPValue(int value)
        {
            sp_m_volt = value;
            ReqAction(CMD_TYPE.SET_OUTPUT_ON, 0);
            Thread.Sleep(100);
            ReqAction(CMD_TYPE.SET_SP_VOLTAGE, value);
        }

        

        // -------------------------------------------------------
        // Output data to comport
        // -------------------------------------------------------
        public void SerialWrite(byte[] data)
        {
            try
            {
                m_Serial.Write(data, 0, data.Length);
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

            do
            {
                //bfound = false;
                if (rxcount > 0)
                {
                    for (int i = 0; i < rxcount; i++)
                    {
                        if (rxbuff[i] == 0x0a)
                        {
                            byte[] rxstr = new byte[i];

                            Buffer.BlockCopy(rxbuff, 0, rxstr, 0, i);
                            rxcount = 0;

                            string msg = Encoding.ASCII.GetString(rxstr);
                            // WriteLog("  << R, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "], " + msg);

                            msg = msg.Replace("\r", "");
                            msg = msg.Replace("\n", "");
                            if (msg != "OK")
                            {
                                float mpv = 0;
                                if (float.TryParse(msg, out mpv))
                                {
                                    if (sp_m_volt == mpv)
                                    {
                                        WriteLog("  << R, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "], " + msg +
                                                         ", SP = " + sp_m_volt.ToString("F3") + ", PV = " + mpv.ToString("F2"));
                                        pv_m_volt = mpv;
                                    }
                                    //OnReadPS_PVData?.Invoke(ch, mpv);
                                }
                            }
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
            //if (t010.enable)
            //{
            //    t010.tick++;
            //    if (t010.tick >= t010.limit)
            //    {
            //        t010.tick = 0;

            //        // --------------------------------------
            //        // 
            //        // --------------------------------------                    
            //    }
            //}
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
                    // ---------------------
                    if (isConnected)
                    {
                        //m_lastcmd = CMD_TYPE.REQ_PV_VOLTAGE;
                        ReqAction(CMD_TYPE.REQ_PV_VOLTAGE, 0);
                        //m_lastcmd = CMD_TYPE.ELSE;
                    }
                }

                
            }
        }


        // ------------------------------------------------
        // 
        // ------------------------------------------------
        public void OpenLog()
        {
            string fldpath = m_logpath + "\\PowerSupply\\" + DateTime.Now.ToString("yyyy_MM_dd");

            try
            {
                DirectoryInfo di = new DirectoryInfo(fldpath);
                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }

            fldpath = fldpath + "\\PTSeries_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".log";            
            w_logstream = new StreamWriter(fldpath, true, System.Text.Encoding.UTF8);

            WriteLog("Created at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            WriteLog("SerialPort = " + SerialPort);
            WriteLog("BaudRate = " + BaudRate.ToString());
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
                    if (isConnected)
                    {
                        w_logstream.WriteLine(m_logstring);
                        w_logstream.Flush();
                    }
                }
            }
            catch { }
        }
    }
}
