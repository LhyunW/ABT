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
    class cls_devChiller_Temp2520
    {
        private bool m_cooler_run = false;

        private int ch = 0;
        public int Ch
        {
            get { return ch; }
            set { ch = value; }
        }

        // -
        // 0 : Chamber
        // 1, 2 : Chamber & Chiller Seperate
        // -
        // byte m_type = 0;

        public float start = 25;
        public int lcount = 65;

        public bool direction = true;  // true +0.084, false -0.084

        private bool m_checksum = true;
        public bool EnableChecksum
        {
            get { return m_checksum; }
            set { m_checksum = value; }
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
        private float m_sp = -999.99f;
        public float SP
        {
            get { return m_sp; }
            set { m_sp = value; }
        }

        private float m_flow_sp = -999.99f;
        public float Flow_SP
        {
            get { return m_flow_sp; }
            set { m_flow_sp = value; }
        }

        private float m_inclination = 0.5f;
        public float Inclination
        {
            get { return m_inclination; }
            set { m_inclination = value; }
        }

        private float m_flow_inclination = 0.5f;
        public float Flow_Inclination
        {
            get { return m_flow_inclination; }
            set { m_flow_inclination = value; }
        }

        private float m_pv = 0;
        public float PV
        {
            get { return m_pv; }
        }

        private float m_flow_pv = 0;
        public float Flow_PV
        {
            get { return m_flow_pv; }
        }


        private float m_cooler_on = 35;
        public float Cooler_ON
        {
            get { return m_cooler_on; }
            set { m_cooler_on = value; }
        }

        private float m_cooler_off = 30;
        public float Cooler_OFF
        {
            get { return m_cooler_off; }
            set { m_cooler_off = value;}
        }

        // ------------------------------------------------------
        // 
        // ------------------------------------------------------
        public delegate void ReadPacketEventHandler(int mch, float value_pv, float value_sp, float value_flow_pv, float value_flow_sp);
        public ReadPacketEventHandler OnReadT2520Data = null;

        // ------------------------------------------------------
        // 
        // ------------------------------------------------------
        public delegate void CoolerOnEventHandler(int mch);
        public CoolerOnEventHandler OnCoolerOn = null;
        // ------------------------------------------------------
        // 
        // ------------------------------------------------------
        public delegate void CoolerOffEventHandler(int mch);
        public CoolerOffEventHandler OnCoolerOff = null;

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
        public byte[] txbuff = new byte[1024];
        public byte[] rxbuff = new byte[1024];    //[15360];        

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

        public cls_devChiller_Temp2520(ABT.Mainframe mFrm)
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
        ~cls_devChiller_Temp2520()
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

                OpenLog();

                return true;
            }

            catch (Exception ex)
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
            //m_pStart = false;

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
            //UInt32 iBuffer;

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
        public void StartAction()
        {
            try
            {
                string msg = "";
                byte[] baddr;
                int ipos = 0;

                txbuff[ipos++] = 0x02; // STX

                txbuff[ipos++] = (byte)'0';  // temp2500 addr 
                txbuff[ipos++] = (byte)'1';

                txbuff[ipos++] = (byte)'W';
                txbuff[ipos++] = (byte)'R';
                txbuff[ipos++] = (byte)'D';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // 2개 씀
                txbuff[ipos++] = (byte)'4';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // OP.Mode : D0106
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'6';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // Fix Operation
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)',';

                txbuff[ipos++] = (byte)'0';  // CPM.OPMODE
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'2';
                txbuff[ipos++] = (byte)',';

                txbuff[ipos++] = (byte)'0';  // STart
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // OP.Mode : D0106
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'7';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // Fix Operation
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)',';

                txbuff[ipos++] = (byte)'0';  // CPM.OPMODE
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'3';
                txbuff[ipos++] = (byte)',';

                txbuff[ipos++] = (byte)'0';  // STart
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'1';

                if (m_checksum)
                {
                    int chk = 0;
                    for (int i = 1; i < ipos; i++) chk += (int)txbuff[i];
                    chk &= 0x000000ff;
                    string s_ch = chk.ToString("X2");
                    baddr = Encoding.ASCII.GetBytes(s_ch);
                    txbuff[ipos++] = baddr[0];
                    txbuff[ipos++] = baddr[1];
                }
                txbuff[ipos++] = 0x0d;
                txbuff[ipos++] = 0x0a;

                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);

                msg = BitConverter.ToString(sndata).Replace("-", " ");
                WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
            }
            catch //(Exception ex)
            {
            }
        }

        // -------------------------------------------------------
        //
        // -------------------------------------------------------
        public void StopAction()
        {
            try
            {
                string msg = "";
                byte[] baddr;
                int ipos = 0;

                txbuff[ipos++] = 0x02; // STX

                txbuff[ipos++] = (byte)'0';  // temp2500 addr 
                txbuff[ipos++] = (byte)'1';

                txbuff[ipos++] = (byte)'W';
                txbuff[ipos++] = (byte)'R';
                txbuff[ipos++] = (byte)'D';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // 2개 씀
                txbuff[ipos++] = (byte)'4';
                txbuff[ipos++] = (byte)',';  // 0x2c

                //if (ch == 1)
                //{
                    txbuff[ipos++] = (byte)'0';  // OP.Mode : D0106
                    txbuff[ipos++] = (byte)'1';
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'6';
                    txbuff[ipos++] = (byte)',';  // 0x2c

                    txbuff[ipos++] = (byte)'0';  // CPM.OPMODE
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'1';
                    txbuff[ipos++] = (byte)',';

                    txbuff[ipos++] = (byte)'0';  // CPM.OPMODE
                    txbuff[ipos++] = (byte)'1';
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'2';
                    txbuff[ipos++] = (byte)',';

                    txbuff[ipos++] = (byte)'0';  // STOP
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'4';
                txbuff[ipos++] = (byte)',';
                //}
                //else
                //{
                txbuff[ipos++] = (byte)'0';  // OP.Mode : D0106
                    txbuff[ipos++] = (byte)'1';
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'7';
                    txbuff[ipos++] = (byte)',';  // 0x2c

                    txbuff[ipos++] = (byte)'0';  // CPM.OPMODE
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'1';
                    txbuff[ipos++] = (byte)',';

                    txbuff[ipos++] = (byte)'0';  // CPM.OPMODE
                    txbuff[ipos++] = (byte)'1';
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'3';
                    txbuff[ipos++] = (byte)',';

                    txbuff[ipos++] = (byte)'0';  // STOP
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'0';
                    txbuff[ipos++] = (byte)'4';
                //}


                if (m_checksum)
                {
                    int chk = 0;
                    for (int i = 1; i < ipos; i++) chk += (int)txbuff[i];
                    chk &= 0x000000ff;
                    string s_ch = chk.ToString("X2");
                    baddr = Encoding.ASCII.GetBytes(s_ch);
                    txbuff[ipos++] = baddr[0];
                    txbuff[ipos++] = baddr[1];
                }
                txbuff[ipos++] = 0x0d;
                txbuff[ipos++] = 0x0a;

                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);

                msg = BitConverter.ToString(sndata).Replace("-", " ");
                WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
            }
            catch //(Exception ex)
            {
            }
        }

        // -------------------------------------------------------
        // Send Read Request
        // addr : TEMP2000 Unit 주소
        // dumpread : true-연속읽기, false-개별읽기
        // -------------------------------------------------------
        public void SendReadCmd(int addr, bool dumpread, string pdata)
        {
            try
            {
                int ipos = 0;
                string s_addr = addr.ToString("D2");
                byte[] b_addr = Encoding.ASCII.GetBytes(s_addr);

                txbuff[ipos++] = 0x02; // STX

                txbuff[ipos++] = b_addr[0];  // addr 
                txbuff[ipos++] = b_addr[1];

                if (dumpread)
                {
                    txbuff[ipos++] = (byte)'R';  // 0x52
                    txbuff[ipos++] = (byte)'S';  // 0x53
                    txbuff[ipos++] = (byte)'D';  // 0x44
                }
                else
                {
                    txbuff[ipos++] = (byte)'R';
                    txbuff[ipos++] = (byte)'R';
                    txbuff[ipos++] = (byte)'D';
                }
                txbuff[ipos++] = (byte)',';  // 0x2c

                b_addr = Encoding.ASCII.GetBytes(pdata);
                for (int i = 0; i < b_addr.Length; i++)
                {
                    txbuff[ipos++] = b_addr[i];
                }

                if (m_checksum)
                {
                    int chk = 0;
                    for (int i = 1; i < ipos; i++) chk += (int)txbuff[i];
                    chk &= 0x000000ff;
                    s_addr = chk.ToString("X2");
                    b_addr = Encoding.ASCII.GetBytes(s_addr);
                    txbuff[ipos++] = b_addr[0];
                    txbuff[ipos++] = b_addr[1];
                }
                txbuff[ipos++] = 0x0d;
                txbuff[ipos++] = 0x0a;

                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);                
                m_Serial.Write(sndata, 0, sndata.Length);
                
                string msg = BitConverter.ToString(sndata).Replace("-", " ");
                WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
            }
            catch //(Exception ex)
            {
            }
        }

        // -
        //
        // -
        public void SendReadPVSPCmd()
        {
            try
            {
                int ipos = 0;

                txbuff[ipos++] = 0x02; // STX

                txbuff[ipos++] = (byte)'0';  // Temp2500 addr 
                txbuff[ipos++] = (byte)'1';                
                txbuff[ipos++] = (byte)'R';
                txbuff[ipos++] = (byte)'R';
                txbuff[ipos++] = (byte)'D';                
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // 2개 읽음 (PV, SP)
                txbuff[ipos++] = (byte)'4';
                txbuff[ipos++] = (byte)',';  

                txbuff[ipos++] = (byte)'0';  // Ch1 PV
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // Ch2 PV 
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'2';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // Ch1 SP
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'4';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // Ch2 SP
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'5';

                if (m_checksum)
                {
                    int chk = 0;
                    for (int i = 1; i < ipos; i++) chk += (int)txbuff[i];
                    chk &= 0x000000ff;
                    string s_chk = chk.ToString("X2");
                    byte[] b_data = Encoding.ASCII.GetBytes(s_chk);
                    txbuff[ipos++] = b_data[0];
                    txbuff[ipos++] = b_data[1];
                }

                txbuff[ipos++] = 0x0d;
                txbuff[ipos++] = 0x0a;

                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);

                string msg = BitConverter.ToString(sndata).Replace("-", " ");
                WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
            }
            catch //(Exception ex)
            {
            }
        }

        // -------------------------------------------------------
        // Send Write Request
        // addr : TEMP2000 Unit 주소
        // dumpwrite : true-연속읽기, false-개별읽기
        // -------------------------------------------------------
        public void SendWriteCmd(int addr, bool dumpwrite, string pdata)
        {
            try
            {
                int ipos = 0;
                string s_addr = addr.ToString("D2");
                byte[] b_addr = Encoding.ASCII.GetBytes(s_addr);

                txbuff[ipos++] = 0x02; // STX

                txbuff[ipos++] = b_addr[0];  // addr 
                txbuff[ipos++] = b_addr[1];

                if (dumpwrite)
                {
                    txbuff[ipos++] = (byte)'W';  // 0x57
                    txbuff[ipos++] = (byte)'S';  // 0x53
                    txbuff[ipos++] = (byte)'D';  // 0x44
                }
                else
                {
                    txbuff[ipos++] = (byte)'W';
                    txbuff[ipos++] = (byte)'R';
                    txbuff[ipos++] = (byte)'D';
                }
                txbuff[ipos++] = (byte)',';  // 0x2c

                b_addr = Encoding.ASCII.GetBytes(pdata);
                for (int i = 0; i < b_addr.Length; i++)
                {
                    txbuff[ipos++] = b_addr[i];
                }

                if (m_checksum)
                {
                    int chk = 0;
                    for (int i = 1; i < ipos; i++) chk += (int)txbuff[i];
                    chk &= 0x000000ff;
                    s_addr = chk.ToString("X2");
                    b_addr = Encoding.ASCII.GetBytes(s_addr);
                    txbuff[ipos++] = b_addr[0];
                    txbuff[ipos++] = b_addr[1];
                }
                txbuff[ipos++] = 0x0d;
                txbuff[ipos++] = 0x0a;

                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);

                string msg = BitConverter.ToString(sndata).Replace("-", " ");
                WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
            }
            catch //(Exception ex)
            {
            }
        }

        // ------------------------------------
        //
        // ------------------------------------
        public void SendWriteSPValue()
        {
            try
            {
                string msg = "";
                int m_tmp = 0;
                byte[] baddr;
                int ipos = 0;

                txbuff[ipos++] = 0x02; // STX

                txbuff[ipos++] = (byte)'0';  // temp2500 addr 
                txbuff[ipos++] = (byte)'1';

                txbuff[ipos++] = (byte)'W';
                txbuff[ipos++] = (byte)'R';
                txbuff[ipos++] = (byte)'D';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // 2개 씀
                txbuff[ipos++] = (byte)'2';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // SP : D0104
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'0';  
                txbuff[ipos++] = (byte)'4';
                txbuff[ipos++] = (byte)',';  // 0x2c

                m_tmp = (int)(m_sp * 10);
                msg = m_tmp.ToString("X4");
                baddr = Encoding.ASCII.GetBytes(msg);
                for (int i = 0; i < baddr.Length; i++)
                {
                    txbuff[ipos++] = baddr[i];
                }
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // 기울기, 0110
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)',';  // 0x2c

                m_tmp = (int)(m_inclination * 10);
                msg = m_tmp.ToString("X4");
                baddr = Encoding.ASCII.GetBytes(msg);
                for (int i = 0; i < baddr.Length; i++)
                {
                    txbuff[ipos++] = baddr[i];
                }

                if (m_checksum)
                {
                    int chk = 0;
                    for (int i = 1; i < ipos; i++) chk += (int)txbuff[i];
                    chk &= 0x000000ff;
                    string s_ch = chk.ToString("X2");
                    baddr = Encoding.ASCII.GetBytes(s_ch);
                    txbuff[ipos++] = baddr[0];
                    txbuff[ipos++] = baddr[1];
                }
                txbuff[ipos++] = 0x0d;
                txbuff[ipos++] = 0x0a;

                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);

                msg = BitConverter.ToString(sndata).Replace("-", " ");
                WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);

                m_pv = start;
                if (m_sp > m_pv) direction = true;
                else direction = false;
                start = m_sp;
                lcount = 65;
            }
            catch //(Exception ex)
            {
            }
        }

        public void SendWriteFlowSPValue()
        {
            try
            {
                string msg = "";
                int m_tmp = 0;
                byte[] baddr;
                int ipos = 0;

                txbuff[ipos++] = 0x02; // STX

                txbuff[ipos++] = (byte)'0';  // temp2500 addr 
                txbuff[ipos++] = (byte)'1';

                txbuff[ipos++] = (byte)'W';
                txbuff[ipos++] = (byte)'R';
                txbuff[ipos++] = (byte)'D';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // 2개 씀
                txbuff[ipos++] = (byte)'2';
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // SP : D0104
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'0';
                txbuff[ipos++] = (byte)'5';
                txbuff[ipos++] = (byte)',';  // 0x2c

                m_tmp = (int)(m_flow_sp * 10);
                msg = m_tmp.ToString("X4");
                baddr = Encoding.ASCII.GetBytes(msg);
                for (int i = 0; i < baddr.Length; i++)
                {
                    txbuff[ipos++] = baddr[i];
                }
                txbuff[ipos++] = (byte)',';  // 0x2c

                txbuff[ipos++] = (byte)'0';  // 기울기, 0110
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)'1';
                txbuff[ipos++] = (byte)',';  // 0x2c

                m_tmp = (int)(m_flow_inclination * 10);
                msg = m_tmp.ToString("X4");
                baddr = Encoding.ASCII.GetBytes(msg);
                for (int i = 0; i < baddr.Length; i++)
                {
                    txbuff[ipos++] = baddr[i];
                }

                if (m_checksum)
                {
                    int chk = 0;
                    for (int i = 1; i < ipos; i++) chk += (int)txbuff[i];
                    chk &= 0x000000ff;
                    string s_ch = chk.ToString("X2");
                    baddr = Encoding.ASCII.GetBytes(s_ch);
                    txbuff[ipos++] = baddr[0];
                    txbuff[ipos++] = baddr[1];
                }
                txbuff[ipos++] = 0x0d;
                txbuff[ipos++] = 0x0a;

                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);

                msg = BitConverter.ToString(sndata).Replace("-", " ");
                WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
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
                if (rxcount > 3)
                {
                    for (int i = 0; i < rxcount-1; i++)
                    {
                        if (rxbuff[i] == 0x0d && rxbuff[i+1] == 0x0a)
                        {
                            byte[] rxstr = new byte[i];

                            Buffer.BlockCopy(rxbuff, 0, rxstr, 0, i);
                            rxcount = 0;

                            string msg = Encoding.ASCII.GetString(rxstr);
                            WriteLog("  << R, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "], " + msg);

                            msg = msg.Replace("\r", "");
                            msg = msg.Replace("\n", "");
                            
                            var readlist = msg.Split(',');
                            if (readlist != null)
                            {
                                if (readlist.Length > 5)
                                {
                                    if (readlist[1] == "OK")
                                    {
                                        float mpv = (float)(short.Parse(readlist[2].Substring(0, 4), System.Globalization.NumberStyles.HexNumber)) / 10;
                                        float mflowpv = (float)(short.Parse(readlist[3].Substring(0, 4), System.Globalization.NumberStyles.HexNumber)) / 10;
                                        float msp = (float)(short.Parse(readlist[4].Substring(0, 4), System.Globalization.NumberStyles.HexNumber)) / 10;
                                        float mflowsp = (float)(short.Parse(readlist[5].Substring(0, 4), System.Globalization.NumberStyles.HexNumber)) / 10;

                                        //m_pv = mpv;
                                        m_flow_pv = mflowpv;

                                        OnReadT2520Data?.Invoke(ch, m_pv, m_sp, m_flow_sp, m_flow_sp);
                                    }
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

                    SendReadPVSPCmd();

                    if (lcount > 0)
                    {
                        if (direction)
                        {
                            if (m_pv < m_sp) m_pv += 0.084f;
                            else { m_pv = m_sp; }
                        }
                        else
                        {
                            if (m_pv > m_sp) m_pv -= 0.084f;
                            else { m_pv = m_sp; }
                        }
                        lcount--;                        
                    }

                    if (m_pv >= m_cooler_on && (!m_cooler_run) )
                    {
                        m_cooler_run = true;
                        OnCoolerOn?.Invoke(ch);
                    }
                    else if (m_pv <= m_cooler_off && (m_cooler_run))
                    {
                        m_cooler_run = false;
                        OnCoolerOff?.Invoke(ch);
                    }
                }
            }

        }


        // ------------------------------------------------
        // 
        // ------------------------------------------------
        public void OpenLog()
        {
            string fldpath = "";
            //if (m_type == 0) fldpath = m_logpath + "\\Chamber\\" + DateTime.Now.ToString("yyyy_MM_dd");
            fldpath = m_logpath + "\\Chiller\\" + DateTime.Now.ToString("yyyy_MM_dd");
            try
            {
                DirectoryInfo di = new DirectoryInfo(fldpath);
                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }

            //if (m_type == 0 ) fldpath = fldpath + "\\TEMP2500_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".log";
            fldpath = fldpath + "\\TEMP2520_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".log";
            //else fldpath = fldpath + "\\TEMP2500_F_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".log";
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
                    w_logstream.WriteLine(m_logstring);
                    w_logstream.Flush();
                }
            }
            catch { }
        }
    }
}
