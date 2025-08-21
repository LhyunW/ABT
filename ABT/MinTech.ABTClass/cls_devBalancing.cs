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
    class cls_devBalancing
    {
        private bool isBalancedOn = false;
        public bool isBalancing
        {
            get { return isBalancedOn;  }
            set { isBalancedOn = value; }
        }

        public enum ResisType { R20 = 0, R40, R60 };
        private ABT.BALANCING_RESISTER_TYPE balancingResis = ABT.BALANCING_RESISTER_TYPE.R20;
        public ABT.BALANCING_RESISTER_TYPE BalancingResis
        {
            get { return balancingResis; }
            set { balancingResis = value; }
        }

        // ----------------------------------------
        // Balancing 실시하면 해당 위치 1로 변경됨
        // 나중에 확장할것. (현재는 8채널이 전부임)
        // ----------------------------------------
        public byte[] BalancingList = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
        public float[] BalancingVolt = new float[8] { 0, 0, 0, 0, 0, 0, 0, 0 };

        public void ResetBalancingList()
        {
            for (int i = 0; i < BalancingList.Length; i++) BalancingList[i] = 0;
        }
        public void SetBalancingMode(int Cell, bool OnOff)
        {
            if (Cell < 1 || Cell > 8) return;
            BalancingList[Cell-1] = OnOff ? (byte)0x01 : (byte)0x00; 
        }
        public void SetBalancingVolt(int Cell, float Value)
        {
            if (Cell < 1 || Cell > 8) return;
            BalancingVolt[Cell - 1] = Value;
        }

        // ------------------------------------------------------
        // 
        // ------------------------------------------------------
        //public delegate void ReadPacketEventHandler(string strdata);
        //public ReadPacketEventHandler OnReadData = null;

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

        // --
        static byte[] table_crc_hi = new byte[] 
        {
        0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
        0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
        0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
        0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40,
        0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
        0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0, 0x80, 0x41,
        0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
        0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
        0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
        0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40,
        0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
        0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40,
        0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
        0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40,
        0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
        0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40,
        0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
        0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
        0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
        0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
        0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
        0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40,
        0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
        0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
        0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
        0x80, 0x41, 0x00, 0xC1, 0x81, 0x40
        };

        /* Table of CRC values for low-order byte */
        static byte[] table_crc_lo = new byte[] 
        {
        0x00, 0xC0, 0xC1, 0x01, 0xC3, 0x03, 0x02, 0xC2, 0xC6, 0x06,
        0x07, 0xC7, 0x05, 0xC5, 0xC4, 0x04, 0xCC, 0x0C, 0x0D, 0xCD,
        0x0F, 0xCF, 0xCE, 0x0E, 0x0A, 0xCA, 0xCB, 0x0B, 0xC9, 0x09,
        0x08, 0xC8, 0xD8, 0x18, 0x19, 0xD9, 0x1B, 0xDB, 0xDA, 0x1A,
        0x1E, 0xDE, 0xDF, 0x1F, 0xDD, 0x1D, 0x1C, 0xDC, 0x14, 0xD4,
        0xD5, 0x15, 0xD7, 0x17, 0x16, 0xD6, 0xD2, 0x12, 0x13, 0xD3,
        0x11, 0xD1, 0xD0, 0x10, 0xF0, 0x30, 0x31, 0xF1, 0x33, 0xF3,
        0xF2, 0x32, 0x36, 0xF6, 0xF7, 0x37, 0xF5, 0x35, 0x34, 0xF4,
        0x3C, 0xFC, 0xFD, 0x3D, 0xFF, 0x3F, 0x3E, 0xFE, 0xFA, 0x3A,
        0x3B, 0xFB, 0x39, 0xF9, 0xF8, 0x38, 0x28, 0xE8, 0xE9, 0x29,
        0xEB, 0x2B, 0x2A, 0xEA, 0xEE, 0x2E, 0x2F, 0xEF, 0x2D, 0xED,
        0xEC, 0x2C, 0xE4, 0x24, 0x25, 0xE5, 0x27, 0xE7, 0xE6, 0x26,
        0x22, 0xE2, 0xE3, 0x23, 0xE1, 0x21, 0x20, 0xE0, 0xA0, 0x60,
        0x61, 0xA1, 0x63, 0xA3, 0xA2, 0x62, 0x66, 0xA6, 0xA7, 0x67,
        0xA5, 0x65, 0x64, 0xA4, 0x6C, 0xAC, 0xAD, 0x6D, 0xAF, 0x6F,
        0x6E, 0xAE, 0xAA, 0x6A, 0x6B, 0xAB, 0x69, 0xA9, 0xA8, 0x68,
        0x78, 0xB8, 0xB9, 0x79, 0xBB, 0x7B, 0x7A, 0xBA, 0xBE, 0x7E,
        0x7F, 0xBF, 0x7D, 0xBD, 0xBC, 0x7C, 0xB4, 0x74, 0x75, 0xB5,
        0x77, 0xB7, 0xB6, 0x76, 0x72, 0xB2, 0xB3, 0x73, 0xB1, 0x71,
        0x70, 0xB0, 0x50, 0x90, 0x91, 0x51, 0x93, 0x53, 0x52, 0x92,
        0x96, 0x56, 0x57, 0x97, 0x55, 0x95, 0x94, 0x54, 0x9C, 0x5C,
        0x5D, 0x9D, 0x5F, 0x9F, 0x9E, 0x5E, 0x5A, 0x9A, 0x9B, 0x5B,
        0x99, 0x59, 0x58, 0x98, 0x88, 0x48, 0x49, 0x89, 0x4B, 0x8B,
        0x8A, 0x4A, 0x4E, 0x8E, 0x8F, 0x4F, 0x8D, 0x4D, 0x4C, 0x8C,
        0x44, 0x84, 0x85, 0x45, 0x87, 0x47, 0x46, 0x86, 0x82, 0x42,
        0x43, 0x83, 0x41, 0x81, 0x80, 0x40
        };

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


        // -------------------------------------
        // 배터와이는 동일 Serial 포트에 
        // 모듈이 1부터 6번까지 6개이며
        // 모듈당 8개씩 전압 할당됨.
        // -------------------------------------

        ABT.Mainframe m_frmMain = null;

        public cls_devBalancing(ABT.Mainframe mFrm)
        {
            m_frmMain = mFrm;

            //m_frmMain.OnTick100ms += TimerEvent100;
            //m_frmMain.OnTick10ms += TimerEvent10;

            m_ReadDelegate = new ReadDelegateHandler(ReadSerial);

            isBalancing = false;
            //t001.Reset();
        }

        // ------------------------------------
        // 
        // ------------------------------------
        ~cls_devBalancing()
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

        public ushort getcrc(byte[] buff, int length)
        {
            byte crc_hi = 0xff; /* high CRC byte initialized */
            byte crc_lo = 0xff; /* low CRC byte initialized */
            int crc;

            for (int i = 0; i < length; i++)
            {
                crc = (int)(crc_hi ^ buff[i]); /* calculate the CRC  */
                crc_hi = (byte)(crc_lo ^ table_crc_hi[crc]);
                crc_lo = table_crc_lo[crc];
            }
            return (ushort)((ushort)crc_hi << 8 | crc_lo);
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
            if (isBalancedOn)
            {
                SendBalancingOffCmd();
                isBalancedOn = false;
            }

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
        // Send Write Request
        // -------------------------------------------------------
        public void SendBalancingOffCmd()
        {
            try
            {
                int ipos = 0;

                // -----------------------------
                // Balancing Off
                // -----------------------------
                txbuff[ipos++] = 0x11;  // Field Name
                txbuff[ipos++] = 0x10;  // Function code

                txbuff[ipos++] = 0x00;  // start addr
                txbuff[ipos++] = 0x06;

                txbuff[ipos++] = 0x00;  // 갯수
                txbuff[ipos++] = 0x02;  // Address별로 2개임

                txbuff[ipos++] = 0x04;  // 갯수*2

                txbuff[ipos++] = 0x00;
                txbuff[ipos++] = 0x00;
                txbuff[ipos++] = 0x00;
                txbuff[ipos++] = 0x00;

                ushort mcrc = getcrc(txbuff, ipos);
                txbuff[ipos++] = (byte)((mcrc >> 8) & 0xff); // crc - hbyte
                txbuff[ipos++] = (byte)(mcrc & 0xff); // crc - lbyte
                
                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);

                string msg = BitConverter.ToString(sndata).Replace("-", " ");

                WriteLog("  >> Balancing Off, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] ");
            }
            catch //(Exception ex)
            {
            }
        }

        // --------------------------------------
        // chidx : Cell index 1~8
        // --------------------------------------
        public void SendWriteCmd(int chidx, bool OnOff)
        {
            try
            {
                int ipos = 0;


                // -----------------------------
                // Balancing Off
                // -----------------------------
                txbuff[ipos++] = 0x11;  // Field Name
                txbuff[ipos++] = 0x10;  // Function code

                txbuff[ipos++] = 0x00;  // start addr

                if (chidx > 6 || (chidx == 6 && balancingResis != ABT.BALANCING_RESISTER_TYPE.R20))
                {
                    txbuff[ipos++] = 0x07;
                }
                else
                {
                    txbuff[ipos++] = 0x06;
                }
                

                txbuff[ipos++] = 0x00;  // 갯수
                txbuff[ipos++] = 0x01;  // 24개

                txbuff[ipos++] = 0x02;  // 갯수*2

                if (OnOff)
                {
                    switch (chidx)
                    {
                        case 1:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x01; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x02; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x04; break;
                            }
                            break;

                        case 2:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x08; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x10; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x20; break;
                            }
                            break;

                        case 3:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x40; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x80; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: txbuff[ipos++] = 0x01; txbuff[ipos++] = 0x00; break;
                            }
                            break;

                        case 4:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: txbuff[ipos++] = 0x02; txbuff[ipos++] = 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: txbuff[ipos++] = 0x04; txbuff[ipos++] = 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: txbuff[ipos++] = 0x08; txbuff[ipos++] = 0x00; break;
                            }
                            break;

                        case 5:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: txbuff[ipos++] = 0x10; txbuff[ipos++] = 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: txbuff[ipos++] = 0x20; txbuff[ipos++] = 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: txbuff[ipos++] = 0x40; txbuff[ipos++] = 0x00; break;
                            }
                            break;

                        case 6:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: txbuff[ipos++] = 0x80; txbuff[ipos++] = 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x01; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x02; break;
                            }
                            break;

                        case 7:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x04; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x08; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x10; break;
                            }
                            break;

                        case 8:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x20; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x40; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: txbuff[ipos++] = 0x00; txbuff[ipos++] = 0x80; break;
                            }
                            break;
                    }
                }
                else
                {
                    txbuff[ipos++] = 0x00;  // 
                    txbuff[ipos++] = 0x00;  // 
                }
                ushort mcrc = getcrc(txbuff, ipos);
                txbuff[ipos++] = (byte)((mcrc >> 8) & 0xff); // crc - hbyte
                txbuff[ipos++] = (byte)(mcrc & 0xff); // crc - lbyte

                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);

                string msg = BitConverter.ToString(sndata).Replace("-", " ");
                //WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
            }
            catch (Exception ex) //(Exception ex)
            {
            }
        }

        // ---------------------------------------------
        //
        // ---------------------------------------------
        public void SendWriteCmdArray()
        {
            try
            {
                int ipos = 0;


                // -----------------------------
                // Balancing Off
                // -----------------------------
                txbuff[ipos++] = 0x11;  // Field Name
                txbuff[ipos++] = 0x10;  // Function code

                txbuff[ipos++] = 0x00;  // start addr
                txbuff[ipos++] = 0x06;

                txbuff[ipos++] = 0x00;  // 갯수
                txbuff[ipos++] = 0x02;  // Address별로 2개임

                txbuff[ipos++] = 0x04;  // 갯수*2

                byte[] tmp = GetBalancingArray();
                for (int i = 0; i < 4; i++)
                {
                    txbuff[ipos++] = tmp[i];
                }
               
                ushort mcrc = getcrc(txbuff, ipos);
                txbuff[ipos++] = (byte)((mcrc >> 8) & 0xff); // crc - hbyte
                txbuff[ipos++] = (byte)(mcrc & 0xff); // crc - lbyte

                byte[] sndata = new byte[ipos];
                Buffer.BlockCopy(txbuff, 0, sndata, 0, ipos);
                m_Serial.Write(sndata, 0, sndata.Length);

                string msg = BitConverter.ToString(sndata).Replace("-", " ");                                
                WriteLog("  >> T, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
                WriteLog("  --- >> Balancing Resister = " + BalancingResis.ToString());
                for (int i = 0; i < BalancingList.Length; i++)
                {
                    if (BalancingList[i] == 1)
                    {
                        WriteLog("  --- >> Balancing AUX #" + (i + 1).ToString() + ", " + BalancingVolt[i].ToString("F3") + "V");
                    }
                }
                WriteLog(" ");

            }
            catch (Exception ex) //(Exception ex)
            {
            }
        }

        // ---------------------------------------------
        //
        // ---------------------------------------------
        public byte[] GetBalancingArray()
        {
            byte[] balist = new byte[4] { 0, 0, 0, 0 };
            for (int i = 0; i < 8; i++)
            {
                if (BalancingList[i] == 0x01)
                {
                    switch (i + 1)
                    {
                        case 1:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: balist[0] |= 0x00; balist[1] |= 0x01; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: balist[0] |= 0x00; balist[1] |= 0x02; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: balist[0] |= 0x00; balist[1] |= 0x04; break;
                            }
                            break;

                        case 2:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: balist[0] |= 0x00; balist[1] |= 0x08; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: balist[0] |= 0x00; balist[1] |= 0x10; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: balist[0] |= 0x00; balist[1] |= 0x20; break;
                            }
                            break;

                        case 3:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: balist[0] |= 0x00; balist[1] |= 0x40; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: balist[0] |= 0x00; balist[1] |= 0x80; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: balist[0] |= 0x01; balist[1] |= 0x00; break;
                            }
                            break;

                        case 4:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: balist[0] |= 0x02; balist[1] |= 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: balist[0] |= 0x04; balist[1] |= 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: balist[0] |= 0x08; balist[1] |= 0x00; break;
                            }
                            break;

                        case 5:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: balist[0] |= 0x10; balist[1] |= 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: balist[0] |= 0x20; balist[1] |= 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: balist[0] |= 0x40; balist[1] |= 0x00; break;
                            }
                            break;

                        case 6:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: balist[0] |= 0x80; balist[1] |= 0x00; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: balist[2] |= 0x00; balist[3] |= 0x01; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: balist[2] |= 0x00; balist[3] |= 0x02; break;
                            }
                            break;

                        case 7:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: balist[2] |= 0x00; balist[3] |= 0x04; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: balist[2] |= 0x00; balist[3] |= 0x08; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: balist[2] |= 0x00; balist[3] |= 0x10; break;
                            }
                            break;

                        case 8:
                            switch (balancingResis)
                            {
                                case ABT.BALANCING_RESISTER_TYPE.R20: balist[2] |= 0x00; balist[3] |= 0x20; break;
                                case ABT.BALANCING_RESISTER_TYPE.R40: balist[2] |= 0x00; balist[3] |= 0x40; break;
                                case ABT.BALANCING_RESISTER_TYPE.R60: balist[2] |= 0x00; balist[3] |= 0x80; break;
                            }
                            break;
                    }
                }                
            }
        
            return balist;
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
                        if (rxbuff[0] == 0x11)
                        {
                            byte[] rxstr = new byte[i];

                            Buffer.BlockCopy(rxbuff, 0, rxstr, 0, i);
                            rxcount = 0;

                            //string msg = Encoding.ASCII.GetString(rxstr);
                            //WriteLog("  << R, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "], " + msg);

                            //OnReadData?.Invoke(msg);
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

        // ---------------------------------------------
        //
        // ---------------------------------------------

        // ---------------------------------------------
        // ex) SetTimerBy10ms(10, 10)  // 10 ms
        // ---------------------------------------------
        //public void SetTimerBy10ms(int nid, int intv)
        //{
        //    //intv = (int)(intv / 10); // 100ms --> 1 tick
        //    //if (intv < 1) intv = 1;

        //    //switch (nid)
        //    //{
        //    //    case 10: t010 = new mtTimerVar(true, intv, 0); break;
        //    //}
        //}

        // ---------------------------------------------
        //
        // ---------------------------------------------
        //public void SetTimer(int nid, int intv)
        //{
        //    intv = (int)((double)intv / 100.0); // 100ms --> 1 tick
        //    if (intv < 1) intv = 1;

        //    switch (nid)
        //    {
        //        case 1: t001 = new mtTimerVar(true, intv, 0); break;
        //    }
        //}

        // ----------------------------------------
        //
        // ----------------------------------------
        //public void KillTimer(int nid)
        //{
        //    switch (nid)
        //    {
        //        case 1: t001.Reset(); break;   // 100ms Timer
        //        //case 10: t010.Reset(); break;  // 10ms Timer
        //    }
        //}

        // ---------------------------------------------
        //
        // ---------------------------------------------
        //public void TimerEvent10()
        //{
        //    // 10ms timer
        //    //if (t010.enable)
        //    //{
        //    //    t010.tick++;
        //    //    if (t010.tick >= t010.limit)
        //    //    {
        //    //        t010.tick = 0;
        //}

        // ---------------------------------------------
        //
        // ---------------------------------------------
        //public void TimerEvent100()
        //{
        //    // 100ms Timer
        //    //if (t001.enable)
        //    //{
        //    //    t001.tick++;
        //    //    if (t001.tick >= t001.limit)
        //    //    {
        //    //        t001.tick = 0;

        //    //    }

        //    //    SendWriteCmdArray();


        //    //}
        //}

         //------------------------------------------------
         
         //------------------------------------------------
        public void OpenLog()
        {
            string fldpath = m_logpath + "\\Balancing\\" + DateTime.Now.ToString("yyyy_MM_dd");
            try
            {
                DirectoryInfo di = new DirectoryInfo(fldpath);
                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }

            fldpath = fldpath + "\\CellBalancer_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".log";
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
    }
}
