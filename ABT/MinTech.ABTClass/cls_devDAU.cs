using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;

using System.IO;
using System.Windows.Forms;
using System.Threading;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.ComponentModel;

using System.Threading.Tasks;

using System.Runtime.InteropServices;
using Multimedia;

using ThreadTimer = System.Threading.Timer;

namespace MinTech.ABTClass
{


    class cls_devDAU
    {

        public enum E_ERROR : int
        {
            DATALENGTH = -1,   //데이터 길이 오류
            CHECKSUM = -2,   //체크섬 오류
            OPCODE = -3,   //OP 코드 오류
            FIND_STX = -4,   //STX 찾기 실패 - C# 변환하면서 추가해놓은것
            REMAIN = -5,   //데이터 수신 완료 안됨
        }

        public enum E_CHAR : byte
        {
            STX = 0x02,
            ETX = 0x03,

            ID_PC = 0xFF,

            ID_AI_V1 = 0x01,
            ID_AI_V2 = 0x02,
            ID_AI_V3 = 0x03,
            ID_AI_V4 = 0x04,
            ID_AI_V5 = 0x05,
            ID_AI_V6 = 0x06,
            ID_AI_V7 = 0x07,
            ID_AI_V8 = 0x08,
            ID_AI_V9 = 0x09,
            ID_AI_V10 = 0x0A,
            ID_AI_V11 = 0x0B,
            ID_AI_V12 = 0x0C,

            ID_AI_T1 = 0x11,
            ID_AI_T2 = 0x12,
            ID_AI_T3 = 0x13,
            ID_AI_T4 = 0x14,
        }
        public enum E_CHAR32 : uint
        {
            //## PC - 파라미터 설정, 업그레이드등 설정 ID        
            EXTEND_COMMON_MASK = 0x1700A000,
            EXTEND_COMMON = 0x17FFFFFF,  //공통 사용 아이디
        }
        public enum E_OP : byte
        {
            //#############################
            NONE = 0x00,

            //#############################
            AIV_EVENT_REQ = 0x10,
            AIV_EVENT_DATA = 0x11,
            AIV_EVENT_DATA_RES = 0x12,
            AIV_EVENT_CLEAR = 0x13,
            //--
            REALTIME_DATA = 0x20,

            //#############################                            
            PARAMETER_READ = 0xA0,
            PARAMETER_WRITE = 0xA1,
            TABLE_READ = 0xA2,
            TABLE_WRITE = 0xA3,
            AIV_VIRTUAL_TRIGGER = 0xA4,

            //############################# 업그레이드(아래 OP코드 절대 수정하면 안됨)
            UPDATE_START = 0xF0,
            UPDATE_START_RES = 0xF1,
            UPDATE_DATA = 0xF2,
            UPDATE_DATA_RES = 0xF3,
            UPDATE_END = 0xF4,
            UPDATE_END_RES = 0xF5,

            //############################# 기본 사용 (아래 OP코드 절대 수정하면 안됨)
            PING = 0xFA, //PING 요청, 응답
            VERSION = 0xFB, //버전정보 요청, 응답
            RESTART = 0xFD, //재시작 요청, 응답
        }

        

        // --------------------------
        //
        // --------------------------
        ThreadTimer m_ThreadTimer = null;

        private int m_iCommStartDelay = 1000;
        /// <summary>
        /// Communication Interval Time(ms) : Get, Set
        /// </summary>
        public int CommStartDelayTime
        {
            get { return m_iCommStartDelay; }
            set { m_iCommStartDelay = value; }
        }

        private int m_iCommCheckTime = 100;
        /// <summary>
        /// Communication Interval Time(ms) : Get, Set
        /// </summary>
        public int CommCheckTime
        {
            get { return m_iCommCheckTime; }
            set { m_iCommCheckTime = value; }
        }

        // -----------------
        // Callback
        // -----------------
        public event EventDelegate EConnCheck;
        
        // --------------------------
        //
        // --------------------------
        public int dummycount = 0;
        public const byte cst_MaxChannelCount = 128;

        // ------------------------------------------------------
        // Step End Event
        // ------------------------------------------------------
        public delegate void RaiseStepEndEventHandler(int ch, ABT.eNUM_CutOFF_Type cotype);
        public RaiseStepEndEventHandler OnStepEnd = null;

        // ------------------------------------------------------
        // Connect Error (Communication Error) Event
        // ------------------------------------------------------
        public delegate void RaiseComErrorEventHandler();
        public RaiseComErrorEventHandler OnCommunicationError = null;

        // ------------------------------------------------------
        // Connect Error (Communication Error) Restore Event
        // ------------------------------------------------------
        public delegate void RaiseComOKEventHandler();
        public RaiseComOKEventHandler OnCommunicationOK = null;

        // ------------------------------------------------------
        // Connect Event
        // ------------------------------------------------------
        public delegate void RaiseConnectEventHandler();
        public RaiseConnectEventHandler OnConnected = null;

        // ------------------------------------------------------
        // Disonnect Event
        // ------------------------------------------------------
        public delegate void RaiseDisonnectEventHandler();
        public RaiseDisonnectEventHandler OnDisconnected = null;

        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        #region UNION
        [StructLayout(LayoutKind.Explicit)]
        public struct TwoByte
        {

            [FieldOffset(0)]
            public Int16 s16data;
            [FieldOffset(0)]
            public UInt16 u16data;
            [FieldOffset(0)]
            public byte b1;
            [FieldOffset(1)]
            public byte b2;

            public void Reset()
            {
                u16data = 0;
            }
        };

        [StructLayout(LayoutKind.Explicit)]
        public struct FourByte
        {
            [FieldOffset(0)]
            public Int32 s32data;
            [FieldOffset(0)]
            public UInt32 u32data;
            [FieldOffset(0)]
            public float fdata;

            [FieldOffset(0)]
            public byte b1;
            [FieldOffset(1)]
            public byte b2;
            [FieldOffset(2)]
            public byte b3;
            [FieldOffset(3)]
            public byte b4;

            public void Reset()
            {
                u32data = 0;
            }
        };

        [StructLayout(LayoutKind.Explicit)]
        public struct EightByte
        {

            [FieldOffset(0)]
            public long s64data;
            [FieldOffset(0)]
            public ulong u64data;
            [FieldOffset(0)]
            public double dbldata;

            [FieldOffset(0)]
            public byte b1;
            [FieldOffset(1)]
            public byte b2;
            [FieldOffset(2)]
            public byte b3;
            [FieldOffset(3)]
            public byte b4;
            [FieldOffset(4)]
            public byte b5;
            [FieldOffset(5)]
            public byte b6;
            [FieldOffset(6)]
            public byte b7;
            [FieldOffset(7)]
            public byte b8;

            public void Reset()
            {
                u64data = 0;
            }
        };
        #endregion

        // ------------------------------------------------------
        // Properties
        // ------------------------------------------------------
        private string strTCPip = "192.168.200.195";
        [Category("MinTech Attributes")]
        public string strTCPIP
        {
            get { return strTCPip; }
            set
            {
                strTCPip = value;
            }
        }

        private int strTCPport = 10004;
        [Category("MinTech Attributes")]
        public int strTCPPort
        {
            get { return strTCPport; }
            set
            {
                strTCPport = value;
            }
        }

        private int m_ChannelCount;
        [Category("MinTech Attributes")]
        public int ChannelCount
        {
            get { return m_ChannelCount; }
            set { m_ChannelCount = value;  }
        }

        private int m_ChStartidx;  // base 0
        [Category("MinTech Attributes")]
        public int ChannelStartIndex
        {
            get { return m_ChStartidx; }
            set { m_ChStartidx = value; }
        }

        // ------------------------------------------------------
        // Communication
        // ------------------------------------------------------
        private AutoResetEvent m_ReceiveEvent;
        private Thread m_ReadThread;
        private delegate void ReadDelegateHandler();
        private ReadDelegateHandler m_ReadDelegate;

        public bool TCPStop = false;

        //public Socket socket;
        public TcpClient tcpcli = new TcpClient();
        NetworkStream nstream = null;
        //StreamReader streamRd = null;
        //StreamWriter streamWr = null;


        public byte[] rxbuff = new byte[2048];
        public int rxlen = 0;
        public bool RxDone = false;

        public byte[] txbuff = new byte[2048];
        public int txlen = 0;

        public bool isConnected = false;  // socket
        public bool isAlived = false;     // network

        // ------------------------------------------------------
        // Timer structure
        // ------------------------------------------------------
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
        private mtTimerVar t001_ReadStatus  = new mtTimerVar(false, 1, 0);
        private mtTimerVar t002_SendRequest = new mtTimerVar(false, 1, 0);
        private mtTimerVar t003_1sec = new mtTimerVar(false, 1, 0);

        private Multimedia.Timer Timer100ms = new Multimedia.Timer();


        // ------------------------------------------------------
        // public
        // ------------------------------------------------------

        // ------------------------------------------------------
        // private
        // ------------------------------------------------------
        private string m_logpath = "";
        public string datalog_path
        {
            get { return m_logpath; }
            set { m_logpath = value; }
        }

        private StreamWriter w_logstream = null;

        private ABT.Mainframe m_frmMain = null;

        // ------------------------------------------------------
        // Constructor, Distructor
        // ------------------------------------------------------
        //public cls_devCyclerABT(ABT.Mainframe mfrm)
        //{
        //    m_frmMain = mfrm;

        //    m_ReadDelegate = new ReadDelegateHandler(ReadSocket);
        //    m_ReceiveEvent = new System.Threading.AutoResetEvent(false);

        //    Timer100ms.Mode = TimerMode.Periodic;
        //    Timer100ms.Period = 50;  // p8p
        //    Timer100ms.Resolution = 10;
        //    Timer100ms.SynchronizingObject = m_frmMain; //m_frmMain.m_frmDiag2nd;
        //    Timer100ms.Tick += new EventHandler(TimerEvent100);
        //    Timer100ms.Start();
        //}
        public cls_devDAU(ABT.Mainframe mfrm)
        {
            m_frmMain = mfrm;

            m_ReadDelegate = new ReadDelegateHandler(ReadSocket);
            m_ReceiveEvent = new System.Threading.AutoResetEvent(false);

            
        }
        ~cls_devDAU()
        {
            DisCoNnect();
            CloseLog();
        }

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        private void SetTimer(int nid, int intv)
        {
            intv = (int)((double)intv / 100);  // 100ms --> 1 tick
            if (intv < 1) intv = 1;            // default : 100ms

            switch (nid)
            {                
                case 1: t001_ReadStatus = new mtTimerVar(true, intv, 0); break;
                case 2: t002_SendRequest = new mtTimerVar(true, intv, 0); break;
                case 3: t003_1sec = new mtTimerVar(true, intv, 0); break;
            }
        }

        // ----------------------------------------
        //
        // ----------------------------------------
        private void KillTimer(int nid)
        {
            switch (nid)
            {
                case 1: t001_ReadStatus.Reset(); break;
                case 2: t002_SendRequest.Reset(); break;
                case 3: t003_1sec.Reset(); break;
            }
        }

        // ----------------------------------------
        //
        // ----------------------------------------
        private void TimerEvent100(object source, EventArgs e)
        {
            // -----------------------------
            // 
            // -----------------------------
            if (t003_1sec.enable)
            {
                t003_1sec.tick++;
                if (t003_1sec.tick >= t003_1sec.limit)
                {
                    t003_1sec.tick = 0;

                }
            }



            // -----------------------------
            // 
            // -----------------------------
            if (t001_ReadStatus.enable)
            {
                t001_ReadStatus.tick++;
                if (t001_ReadStatus.tick >= t001_ReadStatus.limit)
                {
                    t001_ReadStatus.tick = 0;

                }
            }
            // -----------------------------
            // ABT
            // -----------------------------
            if (t002_SendRequest.enable)
            {
                t002_SendRequest.tick++;
                if (t002_SendRequest.tick >= t002_SendRequest.limit)
                {
                    t002_SendRequest.tick = 0;

                }
            }
            

        }

        

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        public void OpenLog()
        {
            string fldpath = m_logpath + "\\cyclerABT\\" + DateTime.Now.ToString("yyyy_MM_dd");
            try
            {
                DirectoryInfo di = new DirectoryInfo(fldpath);
                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }

            // ghbaik :  cvs --> cyc
            fldpath = fldpath + "\\dau_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".csv"; // + "_Board" + m_BoardIndex.ToString("D2") + ".cyc";
            w_logstream = new StreamWriter(fldpath, true, System.Text.Encoding.UTF8);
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
            //if (w_logstream == null) { OpenLog(); }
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

        // --------------------------------------------------------------------------------
        // Communication
        // --------------------------------------------------------------------------------
        #region Communication
        // --------------------------------------------
        // 
        // --------------------------------------------
        //private bool ServerAlive(string hsname, int ipaddr)
        //private async void ServerAlive(string hsname, int ipaddr)
        //private async Task<bool> ServerAlive(string hsname, int ipaddr)
        //{
        //    try
        //    {
        //        var ping = new System.Net.NetworkInformation.Ping();
        //        //var reply = ping.Send(hsname, ipaddr);

        //        //var reply = ping.Send(hsname, 100);     // 300ms
        //        //var reply = await Task.Run(() => ping.Send(hsname, 100));
        //        var reply = await Task.Run(() => ping.Send(hsname, 30));  // ghbaik
        //        if (reply.Status == System.Net.NetworkInformation.IPStatus.Success)
        //        {
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch
        //    {
        //    }
        //    return false;
        //}


        // ------------------------------------------------
        // 
        // ------------------------------------------------
        //public async void CheckConnection()
        ////public void CheckConnection()
        //{
        //    //isConnected = true;
        //    try
        //    {
        //        if (!(await ServerAlive(strTCPip, 10004)))
        //        //if (!(ServerAlive(strTCPip, 10004)))
        //        {
        //            isConnected = false;
        //        }
        //        else
        //        {
        //            isConnected = true;
        //        }
        //    }
        //    catch { isConnected = false; }
        //}

        // -----------------------------------------
        //
        // -----------------------------------------
        //public void CheckNetworkConnection()
        //{
        //    if (tcpcli.Client.Connected)
        //    {
        //        //Do a ping test to see if the server is reachable
        //        //try
        //        //{
        //        //    Ping pingTest = new Ping();
        //        //    PingReply reply = pingTest.Send(strTCPIP);
        //        //    if (reply.Status != IPStatus.Success) isAlived = false;
        //        //}
        //        //catch (PingException) { isAlived = false; }

        //        //See if the tcp state is ok
        //        if (tcpcli.Client.Poll(5000, SelectMode.SelectRead) && (tcpcli.Client.Available == 0))
        //        {
        //            isAlived = false;
        //        }
        //    }
        //    else
        //    { isAlived = false; }
        //}

        /// <summary>
        /// 통신 Check Thread Timer Function
        /// </summary>
        /// <param name="n_Status">Timer의 상태 값 인자</param>
        private void Comm_Check(object n_Status)
        {
            // SPC Server가 다중 연결이 안된다고 하여...
            // 접속 해지 확인 방식 변경... ( 현재 PC의 TCP 접속 리스트를 받아와 연결 정보 비교...)
            //if(!ConnectTest(m_sIpAddr, m_iPortNo))
            if (!isSocketConnected())
            {
                try
                {
                    //만약 FDC 서버와 통신이 끊기면 Event 발생을 할 수도... 그냥 만들어 놓음
                    EConnCheck(this, new CommArg(false));
                }
                catch { }
            }
            else
            {
                try
                {
                    if (!isAlived)
                    {
                        EConnCheck(this, new CommArg(true));
                    }
                }
                catch { }
            }
        }

        /// <summary>
        /// Server 접속이 정상적으로 잘 유지되고 있는지 확인
        ///  - TCP Client의 경우 물리직, 혹은 강제로 Server가 종료되면 감지 못함
        ///  - 현재 PC의 TCP 연결 정보를 가져와 생성한 TCPClient와 비교, 해당 리스트에 없다면 연결 해지로 봄
        /// </summary>
        /// <returns>연결 여부 반환</returns>
        private bool isSocketConnected()
        {
            IPGlobalProperties n_IpProperties = IPGlobalProperties.GetIPGlobalProperties();
            TcpConnectionInformation[] n_TcpConnections = null;

            try {
                n_TcpConnections = n_IpProperties.GetActiveTcpConnections().Where(x => x.RemoteEndPoint.Equals(tcpcli.Client.RemoteEndPoint)).ToArray();
            }
            catch {
                // Exception 처리 -> Exception이 발생하면 연결이 해제 된것으로 간주...
                return false;
            }

            if (n_TcpConnections != null && n_TcpConnections.Length > 0)
            {
                TcpState n_StateOfConnection = n_TcpConnections.First().State;

                if (n_StateOfConnection == TcpState.Established) {
                    // ---------------------------
                    //Connected ~~
                    // ---------------------------
                    return true;
                }
                else {
                    // ---------------------------
                    //Disconnected ~~
                    // ---------------------------
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// Server 접속이 정상적으로 잘 유지되고 있는지 확인
        ///  - TCP Client의 경우 물리직, 혹은 강제로 Server가 종료되면 감지 못함
        ///  - Server의 해당 Port로 접속이 가능하게 열려 있는지 확인
        ///  - 방식은 Socket열어 정상적으로 열리는지 확인
        ///  - 현재는 사용 안함
        /// </summary>
        /// <param name="ip">Server Address</param>
        /// <param name="port">Server Port No</param>
        /// <returns>연결 여부 반환</returns>
        private static bool isNetworkAlive(string n_sIPAddr, int n_iPortNo)
        {
            bool n_bIsConnected = false;
            Socket n_Socket = null;
            try {
                n_Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp );
                n_Socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.DontLinger, false );

                IAsyncResult ret = n_Socket.BeginConnect(n_sIPAddr, n_iPortNo, null, null);
                n_bIsConnected = ret.AsyncWaitHandle.WaitOne(100, true);
            }
            catch { }
            finally {
                if (n_Socket != null) { n_Socket.Close(); }
            }
            return n_bIsConnected;
        }


        // --------------------------------------------
        // 
        // --------------------------------------------
        private bool StartTCP(string IPAddr, int PortNumber)
        {
            bool n_bRetVal = false;
            try
            {
                int iPort = 10004;

                //tcpcli = new TcpClient(strTCPIP, iPort);
                //nstream = tcpcli.GetStream();
                //nstream.ReadTimeout = -1;

                IPAddress n_IpAddr = IPAddress.Parse(strTCPIP);
                IPEndPoint n_RemoteEndPoint = new IPEndPoint(n_IpAddr, iPort);

                if (tcpcli == null) { tcpcli = new TcpClient(); }

                tcpcli.ReceiveBufferSize = 2048;
                tcpcli.Connect(n_RemoteEndPoint);
                
                if (tcpcli.Connected)
                {
                    nstream = tcpcli.GetStream();
                    nstream.ReadTimeout = -1;

                    n_bRetVal = true;
                }
            }
            catch { }
            return n_bRetVal;            
        }

        // --------------------------------------------
        // 
        // --------------------------------------------
        private void StopTCP()
        {
            TCPStop = true;

            if (tcpcli.Connected)
            {
                tcpcli.Close();
                if (nstream != null) nstream.Close();

            }

            if (m_ReadThread != null)
            {
                m_ReadThread.Abort();
                m_ReadThread.Join();
                m_ReadThread = null;
            }

            isConnected = false;
        }
        // --------------------------------------------
        // 
        // --------------------------------------------
        private void TCPReadThreadFunc()
        {
            //if (!socket.Connected)
            if (!tcpcli.Connected)
            {
                return;
            }

            // While this mode is selected
            while (!TCPStop)
            {
                m_ReadDelegate.Invoke();
            }
        }

        // --------------------------------------------
        // 
        // --------------------------------------------
        private bool SendData(byte[] txPkt)
        {
            // p8p
            bool bret = true;

            try
            {
                //socket.Send(txPkt);
                if (nstream != null)
                {
                    nstream.Write(txPkt, 0, txPkt.Length);

                    string msg = BitConverter.ToString(txPkt).Replace("-", " ");
                    WriteLog("[TX : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
                }
            }
            catch
            { bret = false; }

            return bret;
        }

        // --------------------------------------------
        // 
        // --------------------------------------------
        private void ReadSocket()
        {
            RxDone = false;

            int rlen = 0;
            int plen = 0;

            do
            {
                
                try
                {
                    if (isAlived && isConnected)
                    {
                        if (nstream != null)
                        {
                            rlen = nstream.Read(rxbuff, 0, rxbuff.Length);
                        }
                        else rlen = 0;
                    }
                    else
                    {
                        rlen = 0;
                    }

                }
                catch //(Exception ex)
                {
                    rlen = 0;
                    //WriteLog("[RX : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] Read Error");

                }
               

                if (rlen > 4)
                {
                    byte[] mbytes = new byte[rlen];
                    Buffer.BlockCopy(rxbuff, 0, mbytes, 0, rlen);

                    int slen = (int)mbytes[1] + (int)mbytes[2] * 256;
                    byte stx = (byte)mbytes[0];
                    UInt16 crc = GetCRC(mbytes, 1, rlen - 3);
                    byte[] bcrc = new byte[2];
                    bcrc[1] = (byte)(crc & 0x00ff);
                    bcrc[0] = (byte)((crc & 0xff00) >> 8);
                    if (stx == (byte)E_CHAR.STX && bcrc[0] == mbytes[rlen-2] && bcrc[1] == mbytes[rlen-1])
                    {
                        Buffer.BlockCopy(mbytes, 0, rxbuff, 0, rlen);
                        rxlen = plen;
                        RxDone = true;
                    }
                }


                if (RxDone)
                {
                    ReceiveSocABTData();
                }
                else rxlen = 0;

                Thread.Sleep(1);

            } while (!TCPStop);
        }
        #endregion


        public async void CONnect()
        {
            #region

            isConnected = false;
            int iPort = 10004;

            if (!isNetworkAlive(strTCPip, iPort))
            {
                isAlived = false;
                return; 
            }

            isConnected = false;
            if ((await Task.Run(() => StartTCP(strTCPip, strTCPport))))
            {

                if (isSocketConnected())
                {
                    isConnected = true;
                    isAlived = true;


                    if (m_ThreadTimer == null)
                    {
                        m_ThreadTimer = new ThreadTimer(Comm_Check, null, m_iCommStartDelay, m_iCommCheckTime);
                    }
                    else
                    {
                        m_ThreadTimer.Change(m_iCommStartDelay, m_iCommCheckTime);
                    }

                    System.Threading.ThreadStart threadDelegate = new System.Threading.ThreadStart(this.TCPReadThreadFunc);
                    m_ReadThread = new System.Threading.Thread(threadDelegate);
                    m_ReadThread.IsBackground = true;
                    m_ReadThread.Start();


                    OnConnected?.Invoke();
                }
            }
            #endregion
            return;
        }

        // --------------------------------------------
        // 
        // --------------------------------------------
        public bool DisCoNnect()
        {

            if (isConnected)
            {
                #region ABT Cycler

                #endregion
            }
            CloseLog();
            OnDisconnected?.Invoke();

            return true;
        }

        

        // --------------------------------------------------------------------------------
        //
        // --------------------------------------------------------------------------------
        public void ReceiveSocABTData()
        {


            // p9p
            RxDone = false;
            rxlen = 0;

            
        }

        #region 
        public int MakePacket(byte _opcode, byte[] _data)
        {
            if (_data == null) return 0;
            if (_data.Length < 1) return 0;

            txbuff[0] = (byte) E_CHAR.STX;
            txbuff[1] = (byte)((_data.Length + 5) % 256);
            txbuff[2] = (byte)((_data.Length + 5) / 256);
            txbuff[3] = _opcode;

            Array.Copy(_data, 0, txbuff, 4, _data.Length);

            txlen = _data.Length + 6;

            UInt16 crc = GetCRC(txbuff, 1, txlen - 3);   //1 = STX를빼고, -3 = STX(1) + CRC(2)
            txbuff[txlen - 2] = (byte)(crc & 0x00ff);
            txbuff[txlen - 1] = (byte)((crc & 0xff00) >> 8);

            return txlen;
        }

        public int Validation()
        {
            if (rxlen < 0) return 0;
            if (rxbuff[0] != (byte)E_CHAR.STX) return 0;

            UInt16 crc = GetCRC(rxbuff, 1, rxlen - 3);   //1 = STX를빼고, -3 = STX(1) + CRC(2)
            byte[] bcrc = new byte[2];
            bcrc[1] = (byte)(crc & 0x00ff);
            bcrc[0] = (byte)((crc & 0xff00) >> 8);
            if (bcrc[0] != rxbuff[rxlen - 2] || bcrc[1] != rxbuff[rxlen - 1]) return 0;

            return rxlen;
        }

        
        static UInt16[] TABLE_POLYNOMIAL = new UInt16[256]
    {
              0x0000 ,0xC0C1 ,0xC181 ,0x0140 ,0xC301 ,0x03C0 ,0x0280 ,0xC241   //000 ~ 007
	         ,0xC601 ,0x06C0 ,0x0780 ,0xC741 ,0x0500 ,0xC5C1 ,0xC481 ,0x0440   //008 ~ 015
	         ,0xCC01 ,0x0CC0 ,0x0D80 ,0xCD41 ,0x0F00 ,0xCFC1 ,0xCE81 ,0x0E40   //016 ~ 023
	         ,0x0A00 ,0xCAC1 ,0xCB81 ,0x0B40 ,0xC901 ,0x09C0 ,0x0880 ,0xC841   //024 ~ 031
	         ,0xD801 ,0x18C0 ,0x1980 ,0xD941 ,0x1B00 ,0xDBC1 ,0xDA81 ,0x1A40   //032 ~ 039
	         ,0x1E00 ,0xDEC1 ,0xDF81 ,0x1F40 ,0xDD01 ,0x1DC0 ,0x1C80 ,0xDC41   //040 ~ 047
	         ,0x1400 ,0xD4C1 ,0xD581 ,0x1540 ,0xD701 ,0x17C0 ,0x1680 ,0xD641   //048 ~ 055
	         ,0xD201 ,0x12C0 ,0x1380 ,0xD341 ,0x1100 ,0xD1C1 ,0xD081 ,0x1040   //056 ~ 063
	         ,0xF001 ,0x30C0 ,0x3180 ,0xF141 ,0x3300 ,0xF3C1 ,0xF281 ,0x3240   //064 ~ 071
	         ,0x3600 ,0xF6C1 ,0xF781 ,0x3740 ,0xF501 ,0x35C0 ,0x3480 ,0xF441   //072 ~ 079
	         ,0x3C00 ,0xFCC1 ,0xFD81 ,0x3D40 ,0xFF01 ,0x3FC0 ,0x3E80 ,0xFE41   //080 ~ 087
	         ,0xFA01 ,0x3AC0 ,0x3B80 ,0xFB41 ,0x3900 ,0xF9C1 ,0xF881 ,0x3840   //088 ~ 095
	         ,0x2800 ,0xE8C1 ,0xE981 ,0x2940 ,0xEB01 ,0x2BC0 ,0x2A80 ,0xEA41   //096 ~ 103
	         ,0xEE01 ,0x2EC0 ,0x2F80 ,0xEF41 ,0x2D00 ,0xEDC1 ,0xEC81 ,0x2C40   //104 ~ 111
	         ,0xE401 ,0x24C0 ,0x2580 ,0xE541 ,0x2700 ,0xE7C1 ,0xE681 ,0x2640   //112 ~ 119
	         ,0x2200 ,0xE2C1 ,0xE381 ,0x2340 ,0xE101 ,0x21C0 ,0x2080 ,0xE041   //120 ~ 127
	         ,0xA001 ,0x60C0 ,0x6180 ,0xA141 ,0x6300 ,0xA3C1 ,0xA281 ,0x6240   //128 ~ 135
	         ,0x6600 ,0xA6C1 ,0xA781 ,0x6740 ,0xA501 ,0x65C0 ,0x6480 ,0xA441   //136 ~ 143
	         ,0x6C00 ,0xACC1 ,0xAD81 ,0x6D40 ,0xAF01 ,0x6FC0 ,0x6E80 ,0xAE41   //144 ~ 151
	         ,0xAA01 ,0x6AC0 ,0x6B80 ,0xAB41 ,0x6900 ,0xA9C1 ,0xA881 ,0x6840   //152 ~ 159
	         ,0x7800 ,0xB8C1 ,0xB981 ,0x7940 ,0xBB01 ,0x7BC0 ,0x7A80 ,0xBA41   //160 ~ 167
	         ,0xBE01 ,0x7EC0 ,0x7F80 ,0xBF41 ,0x7D00 ,0xBDC1 ,0xBC81 ,0x7C40   //168 ~ 175
	         ,0xB401 ,0x74C0 ,0x7580 ,0xB541 ,0x7700 ,0xB7C1 ,0xB681 ,0x7640   //176 ~ 183
	         ,0x7200 ,0xB2C1 ,0xB381 ,0x7340 ,0xB101 ,0x71C0 ,0x7080 ,0xB041   //184 ~ 191
	         ,0x5000 ,0x90C1 ,0x9181 ,0x5140 ,0x9301 ,0x53C0 ,0x5280 ,0x9241   //192 ~ 199
	         ,0x9601 ,0x56C0 ,0x5780 ,0x9741 ,0x5500 ,0x95C1 ,0x9481 ,0x5440   //200 ~ 207
	         ,0x9C01 ,0x5CC0 ,0x5D80 ,0x9D41 ,0x5F00 ,0x9FC1 ,0x9E81 ,0x5E40   //208 ~ 215
	         ,0x5A00 ,0x9AC1 ,0x9B81 ,0x5B40 ,0x9901 ,0x59C0 ,0x5880 ,0x9841   //216 ~ 223
	         ,0x8801 ,0x48C0 ,0x4980 ,0x8941 ,0x4B00 ,0x8BC1 ,0x8A81 ,0x4A40   //224 ~ 231
	         ,0x4E00 ,0x8EC1 ,0x8F81 ,0x4F40 ,0x8D01 ,0x4DC0 ,0x4C80 ,0x8C41   //232 ~ 239
	         ,0x4400 ,0x84C1 ,0x8581 ,0x4540 ,0x8701 ,0x47C0 ,0x4680 ,0x8641   //240 ~ 247
	         ,0x8201 ,0x42C0 ,0x4380 ,0x8341 ,0x4100 ,0x81C1 ,0x8081 ,0x4040
    };

        public UInt16 GetCRC(byte[] _buffer, int _start_idx, int _length)
            {
            UInt16 crc = 0xFFFF;

            for (int ii = _start_idx; ii < _start_idx + _length; ++ii)
            {
                crc = (UInt16)(TABLE_POLYNOMIAL[(crc ^ _buffer[ii]) & 0xFF] ^ (crc >> 8));
            }

            return crc;
        }
        #endregion


    }
}
