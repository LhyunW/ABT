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
using System.Diagnostics;
using System.Runtime.InteropServices;
using Multimedia;

using ThreadTimer = System.Threading.Timer;

namespace MinTech.ABTClass
{
    /// <summary>
    /// Communication Check Event 생성 인자 Class
    /// </summary>
    public class CommArg : EventArgs
    {
        public bool COMM_STATUS;    // Server Connection Status

        /// <summary>
        /// Event Arg 생성
        /// </summary>
        /// <param name="n_COMM_STATUS">Server Connected Flag</param>
        public CommArg(bool n_COMM_STATUS)
        {
            this.COMM_STATUS = n_COMM_STATUS;
        }
    }

    public delegate void EventDelegate(object sender, CommArg ConnCheck);

    class cls_devCyclerABT
    {
        // -----------------------------------------------------------------------
        // Case 0 : While whole process
        //          - Get Ch Info : 10ms
        //          - 1초 동안 Cycler가 응답 안하면, 스텝 중지 / 사용자 응답 받을것.
        // Case 1 : Normal Case
        //      (1) REST
        //          - Case 0 동일
        //      (2) Charge & Discharge
        //          - Setting 하며 순시값(98%) 적용
        //          - 100ms 이내 응답 올 경우 
        //            c1) 설정값의 95% 이상 도달 : 해당값 사용
        //            c3) 100ms를 넘어가면 수신 패킷 사용
        //          - 100ms 넘어서 응답 올 경우
        //            c0) 수신 패킷 사용
        //          - 응답없음. (??)
        // -----------------------------------------------------------------------
        // Case 2 : Pattern
        //          - Setting 하며 순시값 적용
        //          - 100ms 이내 응답 올 경우 
        //            c1) 설정값의 95% 이상 도달 : 해당값 사용
        //            c3) 100ms를 넘어가면 
        //                >> 현재 설정시간이 100ms 일경우 다음으로.
        //                >> 현재 설정시간이 100ms 보다 크면, 95% 도달시까지 대기 후 도달하면 해당값 사용
        //          - 100ms 넘어서 응답 올 경우
        //                >> 현재 설정시간이 100ms 일경우 다음으로.
        //                >> 다음 설정시간이 100ms 일경우 패스 (설정한것처럼 동작, Response 기다리지 말고 그 다음 순서로 진행)
        //                >> 다음 설정시간이 100ms 보다 크면, 다음 설정시간-100ms으로 설정 (로그에는 정상적으로 설정한것처럼 동작, 즉 Delayed Setting)
        //                >> 현재 설정시간이 100ms 보다 크면, 95% 도달시까지 대기 후 도달하면 해당값 사용
        // -------------------------------------------------------
        // ** 설정에 대한 응답은 200ms을 넘겨서는 안됨.
        // -------------------------------------------------------
        public enum SemiStepType {  NA = 0, CHARGE = 1, DISCHARGE = -1};
        public enum CuTOFFStatus {  NONE = 0, TIME = 0x000001, VOLTAGE = 0x000002, CURRENT = 0x000004, CAPACITY = 0x000008, DOD = 0x000010, WATTHOUR = 0x000020,
                                    POWER = 0x000040, CVTime = 0x000080, CC_MODE = 0x000100, CP_MODE = 0x000200, CR_MODE = 0x000400, CV_MODE = 0x000800,
                                    CCCV_MODE = 0x001000, CPCV_CP = 0x002000, CPCV_CV = 0x004000, dtVOLTAGE = 0x008000, TEMERATURE = 0x010000 };
        public enum ResponseCheckingStatus {  DO_NOT = 0, WAIT_RES, RES_OK, RES_FAIL };
        //public enum CoMMAndSTatus { NOT_SENT = 0, SENT_BUT_NO_RESPONSE_YET, GET_RESPONSE, TIMEOUT100ms, DELAYED100ms, TIMEOUT2Sec };
        //public struct hMili_Checking
        //{
        //    public bool isPatternMode;          // Pattern(UDDS) 모드인가?

        //    public byte LastSent;               // 보낸 Command의 Serial Number
        //    //public byte CurrReached;            // 0 : Standby, 1 : Time-Check(CV Mode), 2: Reached
        //    public CoMMAndSTatus GetRespons;    // 명령 보내기 전에는 0, Response 받았으면 2, 받기전에는 1

        //    public short hMili_Counter;           // 100ms 응답 체크용
        //    //public short oSec_Counter;            // 1초 응답 체크용

        //    public float SetIValue;             // 설정값 (전류로 환산한 값)
        //    public float SetIValueAdjust;       // 설정값 * 0.98f (전류로 환산한 값)
        //    public byte mTimer;
        //    public void Reset()
        //    {
        //        isPatternMode = false;
                
        //        LastSent = 1;   // 2씩 증가하기 때문에 차별화 위해 홀수로 초기화
        //        //CurrReached = 0;
        //        GetRespons = CoMMAndSTatus.NOT_SENT;
        //        hMili_Counter = 0;
        //        //oSec_Counter = 0;

        //        SetIValue = 0;
        //        SetIValueAdjust = 0;
        //        mTimer = 0;
        //    }
        //}

        //public hMili_Checking[] m_hmilcheck = null;


        private float hMilFactor = 0.998f;
        public float hMiliSecondFactor
        {
            get { return hMilFactor; }
            set { hMilFactor = value; }
        }

        public byte startdelay = 0;

        // ------------------------------
        // ghbaik2
        // ------------------------------
        public enum ABTPACKETYPE { IDLE, REST, STANDBY, CC, CV, CCCV, CP, CR, READ };
        public enum ABTProTocolType { NOT_DEFINED = 0, ParamSettingResponse_0x3001, ReadInformation_0x3012, ReadDCModule_0x3011, ReadDCChParam_0x3014, GetChConfig_0x3018, ReadVerInfo_0x3020 };
        public enum CheckCutOffFlag { DONOT_Check = 0, Check };
        //public enum MDLCMDStatus {  STANDBY = 0, CV = 1, CC = 2, CP = 3, CR = 4, STANDBY_2nd = 5, CCCV = 6, ALARM = 15 };

        // ------------------------------
        // ghbaik2
        // ------------------------------
        private bool m_GetModuleInfoEnabled = false;
        public bool GetModuleInfo
        {
            get { return m_GetModuleInfoEnabled; }
            set { m_GetModuleInfoEnabled = value; }
        }

        public struct ModuleInfoByChannelConfig
        {
            public Int16 ModuleCount;  // base 1
            public Int16[] ModuleList;
            public Int32[] ModuleCommStatus;  // 0-online, 1-offline
            public Int16[] ModuleStatus;  // 0Standby, 1:CV, 2:CC, 3:CP, 4:CR, 5:Standby, 6:CCCV, 15:Warning(Alarm)
            public double[] BUSVoltage;

            public double[] Charge_Discharge_Voltage;
            public double[] Charge_Discharge_Current;
            public double[] BatteryVoltage;
            public UInt64[] ModuleWarning;

            public void Reset(Int16 modulecount)
            {
                ModuleCount = modulecount;  

                ModuleList = new Int16[modulecount];
                ModuleCommStatus = new Int32[modulecount];  // 0-online, 1-offline
                ModuleStatus = new Int16[modulecount];  // 0Standby, 1:CV, 2:CC, 3:CP, 4:CR, 5:Standby, 6:CCCV, 15:Warning(Alarm)
                BUSVoltage = new double[modulecount];
                Charge_Discharge_Voltage = new double[modulecount];
                Charge_Discharge_Current = new double[modulecount];
                BatteryVoltage = new double[modulecount];
                ModuleWarning = new UInt64[modulecount];

                for (int i = 0; i < modulecount; i++)
                {
                    ModuleList[i] = 0;
                    ModuleCommStatus[i] = 0;
                    ModuleStatus[i] = 0;
                    BUSVoltage[i] = 0;
                    Charge_Discharge_Voltage[i] = 0;
                    Charge_Discharge_Current[i] = 0;
                    BatteryVoltage[i] = 0;
                    ModuleWarning[i] = 0;
                }
                
            }
        }
        public Int16[,] m_ModuleList = null;  // 모든 채널의 module list를 합쳐 놓은 목록
        public Int16[] m_ModuleInfoList = null;

        public int[] m_ChCurStatus = null;  // CC, CV, CP, CR, CCCV 일때 설정상태와 채널별 상태 비교 위해
        public int[] m_ChStatusSetOn = null; // 모드 진입 후 일정 시간 경과 후 비교 위해


        // ------------------------------
        // ghbaik2
        // ------------------------------
        //public double[] cumm_Q; // = 0;  // 누적용량, 충방전 명령, REST 명령 내릴때만 초기화

        // ------------------------------
        // ghbaik
        // ------------------------------
        //public double[] m_volthigh;
        //public double[] m_currhigh;


        // --------------------------
        //
        // --------------------------
        //ThreadTimer m_ThreadTimer = null;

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
        //public event EventDelegate EConnCheck;
        System.Threading.ThreadStart threadDelegate = null;

        // --------------------------
        //
        // --------------------------
        //public int dummycount = 0;
        public const byte cst_MaxChannelCount = 128;


        // --------------------------
        //
        // --------------------------
        //public delegate void RaiseEWriteLogEventandler(int mCh, float value);
        public delegate void RaiseEWriteLogEventandler(int mCh, bool makeup);
        public RaiseEWriteLogEventandler OnWriteRegLog = null;

        // --------------------------
        //
        // --------------------------
        public delegate void RaiseAlarmEventHandler(int ch);
        public RaiseAlarmEventHandler OnAlarm = null;

        // ------------------------------------------------------
        // Step End Event
        // ------------------------------------------------------
        public delegate void RaiseStepEndEventHandler(int ch, ABT.eNUM_CutOFF_Type cotype, double cumm_Q, double cumm_W, bool CPCV);
        public RaiseStepEndEventHandler OnStepEnd = null;

        // ------------------------------------------------------
        // Connect Error (Communication Error) Event
        // ------------------------------------------------------
        public delegate void RaiseComErrorEventHandler();
        public RaiseComErrorEventHandler OnCommunicationError = null;

        // ------------------------------------------------------
        // Connect Error (Communication Error) Restore Event
        // ------------------------------------------------------
        public delegate void RaiseChamberReadyEventHandler(int ch);
        public RaiseChamberReadyEventHandler OnChamberReady = null;

        // ------------------------------------------------------
        // Connect Event
        // ------------------------------------------------------
        public delegate void RaiseConnectEventHandler(int boardindex);
        public RaiseConnectEventHandler OnConnected = null;

        // ------------------------------------------------------
        // Disonnect Event
        // ------------------------------------------------------
        public delegate void RaiseDisonnectEventHandler(int boardindex);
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
        private int m_BoardIndex;
        //[Category("MinTech Attributes")]
        //public int BoardNo
        //{
        //    get { return m_BoardIndex; }
        //    //set { m_BoardIndex = value; }
        //}

        private string strTCPip = "192.168.1.40";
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

        public ModuleInfoByChannelConfig[] m_ModuleInfo = null;  // Ch 갯수만큼

        // ------------------------------------------------------
        // Communication
        // ------------------------------------------------------
        private AutoResetEvent m_ReceiveEvent;
        private Thread m_ReadThread;
        private delegate void ReadDelegateHandler();
        private ReadDelegateHandler m_ReadDelegate;

        public bool TCPStop = false;

        //public Socket socket;
        public TcpClient tcpcli = null; // new TcpClient();
        NetworkStream nstream = null;
        //StreamReader streamRd = null;
        //StreamWriter streamWr = null;


        public byte[] rxbuff = new byte[2048];
        public byte[] rxData = new byte[2048];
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
        //private mtTimerVar t002_SendRequest = new mtTimerVar(false, 1, 0);
        private mtTimerVar t003_1sec = new mtTimerVar(false, 1, 0);

        //private Multimedia.Timer Timer100ms = new Multimedia.Timer();


        // ------------------------------------------------------
        // public
        // ------------------------------------------------------        
        //public int ChIndex_activated = 0;       // 현재 선택된 Ch Index (base 0)

        public enum STEP_STATUS { STANDBY = -1, START = 0, FINISHING, MATCH_UP,  WHATEVER };
        public struct struCyclerStatus
        {
            public bool m_ChamberWarming;
            public STEP_STATUS m_STepStatus;
            //public cls_stepInfo.enumStepType m_prev_steptype;
            //public cls_stepInfo.enumStepMode m_prev_stepmode;

            public cls_stepInfo.struStep m_step;

            //public bool isonline;
            
            public bool isPaused;

            public byte AlarmSet;
            public int AlarmCode;  // refer ABT.MainFrame.TypeOfSafetyViolation
            public int StatusCode;
            public string StatusCodeString;

            // ------------------------------------------------------
            
            // ------------------------------------------------------
            public DateTime StartTime;
            public DateTime StepTime;  // Pause후 Resume하면 초기화. (실제 시간 구하기 위함)
            public DateTime EndTime;
            
            public DateTime OGTime;
            public TimeSpan OGTime_Step;  // Ongoing
            public TimeSpan OGTime_Step_4log;
            public TimeSpan OGTime_Step_Final;


            public bool isCVModeStarted;
            public DateTime CV_Starttime;

            // ghbaik
            public double CurStep_Q;
            public double CurStep_E;
            public double CurStep_dV;

            // ghbaik
            public double Current_V;
            public double Current_I;
            public double Current_T;
            public double Current_P;

            public double Current_Q;
            public double CurrentCha_Q;
            public double CurrentDisch_Q;
            public double Current_E;
            public double CurrentCha_E;
            public double CurrentDischa_E;

            public int avg_count;
            public double Avg_V;
            public double Avg_I;

            public double StartVolt;

            public void Reset()
            {
                m_ChamberWarming = false;
                m_STepStatus = STEP_STATUS.STANDBY;
                //m_prev_steptype = cls_stepInfo.enumStepType.STANDBY;
                //m_prev_stepmode = cls_stepInfo.enumStepMode.STANDBY;

                isPaused = false;

                AlarmCode = 0;
                StatusCode = 0;
                StatusCodeString = "0(OK)"; // 0;
                //isonline = false;
                AlarmSet =0;

                m_step = new cls_stepInfo.struStep();
                m_step.Reset();

                StartTime = DateTime.Now;
                StepTime = DateTime.Now;
                EndTime = DateTime.Now;                
                OGTime = DateTime.Now;
                OGTime_Step = new TimeSpan(0, 0, 0, 0, 0);
                OGTime_Step_4log = new TimeSpan(0, 0, 0, 0, 0);
                OGTime_Step_Final = new TimeSpan(0, 0, 0, 0, 0);

                isCVModeStarted = false;
                CV_Starttime = new DateTime(2010, 1, 1);
                //CV_Endtime = new DateTime(2010, 1, 1);

                CurStep_Q = 0;
                CurStep_E = 0;
                CurStep_dV = 0;

                Current_V = 0;
                Current_I = 0;
                Current_T = 999.99; // -50;
                Current_P = 0;

                Current_Q = 0;
                CurrentCha_Q = 0;
                CurrentDisch_Q = 0;
                Current_E = 0;
                CurrentCha_E = 0;
                CurrentDischa_E = 0;

                avg_count = 0;
                Avg_V = 0;
                Avg_I = 0;

                StartVolt = 0;
            }
            public void ResetSemi()
            {
                //isPaused = false;
                m_ChamberWarming = false;
                AlarmCode = 0;
                StatusCode = 0;
                StatusCodeString = "0(OK)"; // 0;
                //isonline = false;

                m_step = new cls_stepInfo.struStep();
                m_step.Reset();

                StartTime = DateTime.Now;
                EndTime = DateTime.Now;
                StepTime = DateTime.Now;
                OGTime_Step_4log = new TimeSpan(0, 0, 0, 0, 0);
                OGTime = DateTime.Now;
                OGTime_Step = new TimeSpan(0, 0, 0, 0, 0);

                isCVModeStarted = false;
                CV_Starttime = new DateTime(2010, 1, 1);
                //CV_Endtime = new DateTime(2010, 1, 1);

                CurStep_Q = 0;
                CurStep_E = 0;
                CurStep_dV = 0;

                Current_Q = 0;
                CurrentCha_Q = 0;
                CurrentDisch_Q = 0;
                Current_E = 0;
                CurrentCha_E = 0;
                CurrentDischa_E = 0;

                avg_count = 0;
                Avg_V = 0;
                Avg_I = 0;

            }
            public void ResetInStep()
            {
                isCVModeStarted = false;
                CV_Starttime = new DateTime(2010, 1, 1);
                //CV_Endtime = new DateTime(2010, 1, 1);

                CurStep_Q = 0;
                CurStep_E = 0;
                CurStep_dV = 0;
            }

            // -----------------------
            // type = 1 Voltage
            // type = 2 Current
            // -----------------------
            public double AvgFilter(byte type, double x)
            {
                double pre_average, average, alpha;

                // 샘플 수 +1 (+1 the number of sample)
                //avg_count += 1;
                if (type == 1) pre_average = Avg_V;
                else pre_average = Avg_I;

                // 평균 필터의 alpha 값 (alpha of average filter)
                alpha = (avg_count - 1) / (avg_count + 0.0);

                // 평균 필터의 재귀식 (recursive expression of average filter)
                average = alpha * pre_average + (1 - alpha) * x;

                // 평균 필터의 이전 상태값 업데이트 (update previous state value of average filter)
                pre_average = average;

                return average;
            }
        }

        //private byte[] ABTLastPackets = null;

        // ------------------------------------
        // 해당 통신보드의 Ch 갯수만큼
        // ------------------------------------
        public struCyclerStatus[] m_ChStatusList = null;

        // -
        //
        // -
        public float[] forCurrentMatchUp = new float[1];

        // ------------------------------------------------------
        // private
        // ------------------------------------------------------
        private string m_logpath = "";
        public string datalog_path
        {
            get { return m_logpath; }
            set { m_logpath = value; }
        }

        // -------------
        // ghccc
        // -------------
        private StreamWriter w_logstream = null;
        public  StreamWriter[] logRTCyclerinfo = null; // new StreamWriter[1];
        public string[] RTlogPath = null;


        //private List<byte[]> ABTPackets = new List<byte[]>();
        //private int m_ABT_respcount = 0;

        private byte[] m_ABT_chkstartdelay = null;
        private byte[] m_ABTResCheckingStatus = null;
        //private byte[] m_ABTstabledCounter = null;

        private byte m_ABTtotalPackets = 0;
        private byte m_ABTcurrentPacket = 0;
        

        private static byte ABTSerialNo = 0;    // ABT Serial No

        private ABT.Mainframe m_frmMain = null;

        // -----------------------
        //
        // -----------------------
        public int GetChInBoard(int ch)
        {
            int rch = ch - m_ChStartidx;
            if (rch < 0) rch = 0;
            return (rch);
        }


        //public bool RetryConnect = false;

        // ------------------------------------------------------
        // Constructor, Distructor
        // ------------------------------------------------------        
        public cls_devCyclerABT(ABT.Mainframe mfrm, int bdNo, int myloggingintv)
        {
            m_frmMain = mfrm;
            m_BoardIndex = bdNo;  // base 0

            m_ReadDelegate = new ReadDelegateHandler(ReadSocket);
            m_ReceiveEvent = new System.Threading.AutoResetEvent(false);

            mfrm.OnTick100ms += TimerEvent100;
            mfrm.OnTick10ms += TimerEvent10;

            // SetTimer100ms(3, 1000);
            SetTimer100ms(3, myloggingintv);

        }
        ~cls_devCyclerABT()
        {
            DisCoNnect();
            CloseLog();
        }

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        private void SetTimer(int nid, int intv)
        {
            intv = (int)((double)intv / 10);  // 10ms --> 1 tick
            if (intv < 1) intv = 1;            // default : 10ms

            switch (nid)
            {                
                case 1: t001_ReadStatus = new mtTimerVar(true, intv, 0); break;
                //case 2: t002_SendRequest = new mtTimerVar(true, intv, 0); break;
                //case 3: t003_1sec = new mtTimerVar(true, intv, 0); break;
            }
        }
        private void SetTimer100ms(int nid, int intv)
        {
            intv = (int)((double)intv / 100);  // 10ms --> 1 tick
            if (intv < 1) intv = 1;            // default : 10ms

            switch (nid)
            {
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
                //case 2: t002_SendRequest.Reset(); break;
                case 3: t003_1sec.Reset(); break;
            }
        }

        // ----------------------------------------
        //
        // ----------------------------------------
        private void TimerEvent10()
        {
            if (t001_ReadStatus.enable)
            {
                t001_ReadStatus.tick++;
                if (t001_ReadStatus.tick >= t001_ReadStatus.limit)
                {
                    t001_ReadStatus.tick = 0;

                    // --------------------------------------------------------
                    // 3초이상 응답 없어도 (동기화 안 맞아도), 패킷 하나 날릴것.
                    // --------------------------------------------------------
                    if (isConnected && tcpcli.Connected)
                    {
                        if (startdelay < 100) startdelay++;
                        else
                        {
                            //ReadInformationAllDataABT();
                            //if (isConnected)
                            //{
                            MakeABTReadPacket();
                            //}
                            //m_ABT_respcount++;

                            //for (int i = 0; i < m_ChannelCount; i++)
                            //{
                            //    try
                            //    {
                            //        if (m_hmilcheck[i].GetRespons == CoMMAndSTatus.TIMEOUT100ms)
                            //        {
                            //            if (m_hmilcheck[i].hMili_Counter < 100) m_hmilcheck[i].hMili_Counter++;
                            //            else
                            //            {
                            //                m_hmilcheck[i].hMili_Counter = 0;
                            //                m_hmilcheck[i].GetRespons = CoMMAndSTatus.NOT_SENT;
                            //            }
                            //        }
                            //        else 
                            //        if (m_hmilcheck[i].GetRespons == CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET)
                            //        {
                            //            if (m_hmilcheck[i].hMili_Counter < 100) m_hmilcheck[i].hMili_Counter++;
                            //            else
                            //            {
                            //                m_hmilcheck[i].hMili_Counter = 0;
                            //            }
                            //        }
                                    
                            //        //m_hmilcheck[i].oSec_Counter++;
                            //    }
                            //    catch
                            //    {

                            //    }
                            //}
                        }
                    }
                }
            }
        }
        private void TimerEvent100()
        {
            //if (m_ABTstabledCounter != null)
            //{
            //    for (int i = 0; i < m_ChannelCount; i++)
            //    {
            //        try { if (m_ABTstabledCounter[i] > 0 && m_ABTstabledCounter[i] < 50) m_ABTstabledCounter[i]++; }  // 5초 MAX
            //        catch { m_ABTstabledCounter[i] = 0; }
            //    }
            //}

            if (t003_1sec.enable)
            {
                t003_1sec.tick++;
                if (t003_1sec.tick >= t003_1sec.limit)
                {
                    t003_1sec.tick = 0;
                    if (m_ChStatusList != null)
                    {
                        // ---------------------------------------------------
                        // 연결상태에서 Day가 바뀌면, 로그파일을 다시 생성한다.
                        // ---------------------------------------------------
                        //if (DateTime.Now.Hour == 0 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0)
                        //{
                        //    for (int i = 0; i < m_ChannelCount; i++)
                        //    {
                        //        ReOpenRTLog(i);
                        //    }
                        //}

                        //for (int i = 0; i < m_ChannelCount; i++)
                        //{
                        //        WriteRTLog(i, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ", "
                        //                        + m_ChStatusList[i].Current_V.ToString("F3") + ", "
                        //                        + m_ChStatusList[i].Current_I.ToString("F3") + ", "
                        //                        + m_ChStatusList[i].Current_Q.ToString("F3") + ", "
                        //                        + m_ChStatusList[i].Current_E.ToString("F3") + ", "
                        //                        + m_ChStatusList[i].Current_P.ToString("F3")
                        //                   );
                        //}
                    }
                }
            }


            //if (!t001_ReadStatus.enable) return;
            //if (isConnected)
            //{
                //for (int i = 0; i < m_ChannelCount; i++)
                //{
                //    try
                //    {

                //        if (m_ABTstabled[i] > 0 && m_ABTstabled[i] < 20) m_ABTstabled[i]++;
                //    }
                //    catch { m_ABTstabled[i] = 0; }
                //}
            //}
        }


        // ------------------------------------------------
        // 
        // ------------------------------------------------
        public void OpenLog()
        {
            if (w_logstream != null)
            {
                w_logstream.Close();
                w_logstream = null;
            }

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
            fldpath = fldpath + "\\cyclerABT_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_Board" + (m_BoardIndex+1).ToString("D2") + ".log";
            w_logstream = new StreamWriter(fldpath, true, System.Text.Encoding.UTF8);

            WriteLog("Created at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            WriteLog("IP Address = " + strTCPIP);
            WriteLog("IP Port = 10004"); // + strTCPport.ToString());
            WriteLog("Channel Count = " + m_ChannelCount.ToString());
            WriteLog("Channel Start Index = " + m_ChStartidx.ToString());
            WriteLog("-------------------------------------------------");

            //for (int i = 0; i < m_ChannelCount; i++)
            //{
            //    OpenRTLog(i);
            //}
        }

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        public void CloseLog()
        {
            try
            {
                if (w_logstream != null)
                {
                    w_logstream.Close();
                    w_logstream = null;
                }
            }
            catch { }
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

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        //public void OpenRTLog(int bzch)
        //{
        //    string fldpath = Application.StartupPath + "\\log\\Cycler\\" + DateTime.Now.ToString("yyyy_MM_dd") + "\\CH" + (m_ChStartidx +  bzch + 1).ToString("D2");
        //    try
        //    {
        //        DirectoryInfo di = new DirectoryInfo(fldpath);
        //        if (di.Exists == false)
        //        {
        //            di.Create();
        //        }
        //    }
        //    catch { }
        //    RTlogPath[bzch] = fldpath;

        //    // ghbaik :  cvs --> cyc
        //    fldpath = fldpath +"\\Ch" + (m_ChStartidx + bzch + 1).ToString("D2") + "_cyclerVIlog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".clog";
        //    logRTCyclerinfo[bzch] = new StreamWriter(fldpath, true, System.Text.Encoding.UTF8);

        //    string mtitle = "Timestamp, Voltage(V), Current(A), Capacity(Ah), Energy(Wh), Power(W), Memo";

        //    WriteRTLog(bzch, mtitle);
        //}

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        //public void ReOpenRTLog(int bzch)
        //{
        //    if (RTlogPath == null) { return; }

        //    string fldpath = "";
        //    if (RTlogPath[bzch].Length > 1)
        //    {
        //        fldpath = RTlogPath[bzch];
        //    }
        //    else
        //    {
        //        fldpath = Application.StartupPath + "\\log\\Cycler\\" + DateTime.Now.ToString("yyyy_MM_dd") + "\\CH" + (m_ChStartidx + bzch + 1).ToString("D2");
        //    }
            
        //    try
        //    {
        //        DirectoryInfo di = new DirectoryInfo(fldpath);
        //        if (di.Exists == false)
        //        {
        //            di.Create();
        //        }
        //    }
        //    catch { }

        //    CloseRTLog(bzch);

        //    // ghbaik :  cvs --> cyc
        //    fldpath = fldpath + "\\Ch" + (m_ChStartidx + bzch + 1).ToString("D2") + "_cyclerVIlog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".clog";
        //    logRTCyclerinfo[bzch] = new StreamWriter(fldpath, true, System.Text.Encoding.UTF8);
        //    string mtitle = "Timestamp, Voltage(V), Current(A), Capacity(Ah), Energy(Wh), Power(W), Memo";
        //    WriteRTLog(bzch, mtitle);
        //}

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        //public void CloseRTLog(int bzch)
        //{
        //    try
        //    {
        //        if (logRTCyclerinfo[bzch] != null)
        //        {
        //            logRTCyclerinfo[bzch].Close();
        //            logRTCyclerinfo[bzch] = null;
        //        }
        //    }
        //    catch { }
        //}

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        //private void WriteRTLog(int bzch, string m_logstring)
        //{
        //    try
        //    {
        //        if (logRTCyclerinfo[bzch] != null)
        //        {
        //            logRTCyclerinfo[bzch].WriteLine(m_logstring);
        //            logRTCyclerinfo[bzch].Flush();
        //        }
        //    }
        //    catch { }
        //}

        //public void WriteCyclerLogWithEvent(int bzch, string eventMsg)
        //{
        //    try
        //    {
        //        WriteRTLog(bzch, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ", "
        //                            + m_ChStatusList[bzch].Current_V.ToString("F3") + ", "
        //                            + m_ChStatusList[bzch].Current_I.ToString("F3") + ", "
        //                            + m_ChStatusList[bzch].Current_Q.ToString("F3") + ", "
        //                            + m_ChStatusList[bzch].Current_E.ToString("F3") + ", "
        //                            + m_ChStatusList[bzch].Current_P.ToString("F3") + ", "
        //                            + eventMsg);
        //    }
        //    catch { }
        //}


        // --------------------------------------------------------------------------------
        // Communication
        // --------------------------------------------------------------------------------
        #region Communication
        public async Task<bool> PingMs(int ms)
        {
            try
            {
                WriteLog("Ping Send, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                var ping = new Ping();
                PingReply reply = await ping.SendPingAsync(strTCPip, ms);
                if (reply.Status == System.Net.NetworkInformation.IPStatus.Success)
                {
                    WriteLog("Ping OK, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    return true;
                }
                else
                {
                    WriteLog("Ping NG, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    return false;
                }
            }
            catch (PingException ex)
            {
                WriteLog("Ping Err, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") +", " + ex.Message);
                Debug.WriteLine("Mcls_devCyclerABT.cs[PingMS::848] - " + ex.Message);
            }
            return false;
        }        

        /// <summary>
        /// 통신 Check Thread Timer Function
        /// </summary>
        /// <param name="n_Status">Timer의 상태 값 인자</param>
        //private void Comm_Check(object n_Status)
        //{
        //    // SPC Server가 다중 연결이 안된다고 하여...
        //    // 접속 해지 확인 방식 변경... ( 현재 PC의 TCP 접속 리스트를 받아와 연결 정보 비교...)
        //    //if(!ConnectTest(m_sIpAddr, m_iPortNo))
        //    if (!isSocketConnected())
        //    {
        //        try
        //        {
        //            //만약 FDC 서버와 통신이 끊기면 Event 발생을 할 수도... 그냥 만들어 놓음
        //            EConnCheck(this, new CommArg(false));
        //        }
        //        catch { }
        //    }
        //    else
        //    {
        //        try
        //        {
        //            if (!isAlived)
        //            {
        //                EConnCheck(this, new CommArg(true));
        //            }
        //        }
        //        catch { }
        //    }
        //}

        /// <summary>
        /// Server 접속이 정상적으로 잘 유지되고 있는지 확인
        ///  - TCP Client의 경우 물리직, 혹은 강제로 Server가 종료되면 감지 못함
        ///  - 현재 PC의 TCP 연결 정보를 가져와 생성한 TCPClient와 비교, 해당 리스트에 없다면 연결 해지로 봄
        /// </summary>
        /// <returns>연결 여부 반환</returns>
        public bool isSocketConnected()
        {
            IPGlobalProperties n_IpProperties = IPGlobalProperties.GetIPGlobalProperties();
            TcpConnectionInformation[] n_TcpConnections = null;

            try
            {
                if (tcpcli == null) return false;
                n_TcpConnections = n_IpProperties.GetActiveTcpConnections().Where(x => x.RemoteEndPoint.Equals(tcpcli.Client.RemoteEndPoint)).ToArray();
            }
            catch (Exception ex) {
                System.Diagnostics.Debug.WriteLine("isSocketConnected:" + ex.Message);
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

                if (tcpcli == null)
                {
                    tcpcli = new TcpClient();
                }
                else
                {
                    try
                    {
                        tcpcli.Close();
                    }
                    catch { }
                }
                tcpcli = new TcpClient();

                tcpcli.ReceiveBufferSize = 2048;
                tcpcli.Connect(n_RemoteEndPoint);

                if (tcpcli.Connected)
                {
                    nstream = tcpcli.GetStream();
                    nstream.ReadTimeout = -1;

                    n_bRetVal = true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Mcls_devCyclerABT.cs[StartTCP::1034] - " + ex.Message);

                //tcpcli = new TcpClient();
            }
            return n_bRetVal;            
        }
        //public bool StartTCP()
        //{
        //    bool n_bRetVal = false;

        //    isConnected = false;
        //    isAlived = false;
        //    try
        //    {
        //        int iPort = 10004;

        //        IPAddress n_IpAddr = IPAddress.Parse(strTCPip);
        //        IPEndPoint n_RemoteEndPoint = new IPEndPoint(n_IpAddr, iPort);

        //        //tcpcli = new TcpClient();
        //        if (tcpcli == null) { tcpcli = new TcpClient(); }

        //        tcpcli.ReceiveBufferSize = 2048;
        //        tcpcli.Connect(n_RemoteEndPoint);

        //        if (tcpcli.Connected)
        //        {
        //            nstream = tcpcli.GetStream();
        //            nstream.ReadTimeout = -1;

        //            n_bRetVal = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine(strTCPip + " : StartTCP : " + ex.Message);
        //    }

        //    if (n_bRetVal)
        //    {
        //        if (isSocketConnected())
        //        {
        //            ABTSerialNo = 0;

        //            if (m_ReadThread != null)
        //            {
        //                m_ReadThread.Abort();
        //                m_ReadThread.Join();
        //                m_ReadThread = null;
        //            }

        //            System.Threading.ThreadStart threadDelegate = new System.Threading.ThreadStart(this.TCPReadThreadFunc);
        //            m_ReadThread = new System.Threading.Thread(threadDelegate);
        //            m_ReadThread.IsBackground = true;
        //            m_ReadThread.Start();

        //            isConnected = true;
        //            isAlived = true;
        //            startdelay = 0;

        //            WriteLog("Re-Conn, " + DateTime.Now.ToString("yyyy-MM-dd hh-mm-ss.fff"));

        //            //OnConnected?.Invoke(m_BoardIndex);
        //        }
        //    }
        //    return n_bRetVal;
        //}
        // --------------------------------------------
        // 
        // --------------------------------------------
        public void StopTCP()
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
                if (isConnected && (nstream != null))
                {
                    nstream.Write(txPkt, 0, txPkt.Length);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("SendData:" + ex.Message);
                bret = false;

                
            }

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

            byte[] msgbyte;

            //do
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
                catch (Exception ex)
                {
                    Debug.WriteLine(strTCPip + " : " + "Read Socket :" + ex.Message);
                    WriteLog("Read Socket, " + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss.fff") + ", CommErr [1.Cycler ON/OFF, 2.Network Err, 3. End Comm, 4.ETC.]"); // + ", " + ex.Message);
                    

                    rlen = 0;
                    RxDone = false;
                    //RetryConnect = true;


                    //OnNetworkError?.Invoke(m_BoardIndex);
                }

                if (rlen > 21)
                {
                    //byte[] msgbyte = new byte[rlen];
                    //Buffer.BlockCopy(rxbuff, 0, msgbyte, 0, rlen);


                    int ipos = 0;
                    bool stx_found = false;

                    //for (int i = 0; i < (rlen - 10); i++)
                    for (int i = 0; i < (rxbuff.Length - 10); i++)
                    {
                        //if ((msgbyte[i] == 0xef) && (msgbyte[i + 1] == 0xef) && (msgbyte[i + 2] == 0xef) && (msgbyte[i + 3] == 0xef) &&
                        //     (msgbyte[i + 4] == 0xef) && (msgbyte[i + 5] == 0xef) && (msgbyte[i + 6] == 0xef) && (msgbyte[i + 7] == 0xef))
                        if ((rxbuff[i] == 0xef) && (rxbuff[i + 1] == 0xef) && (rxbuff[i + 2] == 0xef) && (rxbuff[i + 3] == 0xef) &&
                             (rxbuff[i + 4] == 0xef) && (rxbuff[i + 5] == 0xef) && (rxbuff[i + 6] == 0xef) && (rxbuff[i + 7] == 0xef))
                        {
                            stx_found = true;
                            plen = (int)rxbuff[i + 8] + (int)rxbuff[i + 9] * 256 + 10;
                            ipos = i;

                            msgbyte = new byte[rlen];
                            //Buffer.BlockCopy(rxbuff, 0, msgbyte, 0, rlen);
                            break;
                        }
                    }

                    if (stx_found)
                    // if (stx_found && plen > 12 && rxlen >= plen)
                    {
                        try
                        {
                            //if (m_hmilcheck[0].GetRespons == CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET)
                            //{
                            //    Debug.WriteLine("ReadTotal = " + rxbuff.Length);
                            //}

                            if ((rxbuff[ipos + plen - 2] == 0xee) && (rxbuff[ipos + plen - 1] == 0xee))
                            {
                                Buffer.BlockCopy(rxbuff, ipos, rxData, 0, plen);
                                Buffer.BlockCopy(rxbuff, plen, rxbuff, 0, (rxbuff.Length - plen));
                                for (int izero = plen; izero < plen+4; izero++)
                                {
                                    rxbuff[izero] = 0x00;
                                }
                                rxlen = plen;
                                RxDone = true;
                            }

                            
                        }
                        catch // ( Exception ce)
                        {
                            //;
                        }
                    }
                }

                if (RxDone)
                {

                    ReceiveSocABTData();
                }
                else rxlen = 0;

                //Thread.Sleep(50);
                //Thread.Sleep(1);

            } //while (!TCPStop);
        }
        #endregion


        //public async Task<bool> CONnect(int ChCount)
        //public async Task<bool> CONnect()
        //public async void CONnect()
        public void CONnect()
        {
            #region

            isConnected = false;
            //int iPort = 10004;

            m_ChStatusList = new struCyclerStatus[m_ChannelCount];            
            m_ABTResCheckingStatus = new byte[m_ChannelCount];
            //m_ABTstabledCounter = new byte[m_ChannelCount];
            m_ABT_chkstartdelay = new byte[m_ChannelCount];
            logRTCyclerinfo = new StreamWriter[m_ChannelCount];

            RTlogPath = new string[m_ChannelCount];
            
            m_ModuleInfo = new ModuleInfoByChannelConfig[m_ChannelCount];
            //m_hmilcheck = new hMili_Checking[m_ChannelCount];

            //m_volthigh = new double[m_ChannelCount];
            //m_currhigh = new double[m_ChannelCount];

            // ---
            //
            // ---
            m_ChCurStatus = new int[m_ChannelCount];
            m_ChStatusSetOn = new int[m_ChannelCount];

            forCurrentMatchUp = new float[m_ChannelCount];

            for (int i = 0; i < m_ChannelCount; i++)
            {
                m_ChStatusList[i].Reset();
                //m_hmilcheck[i].Reset();

                m_ABT_chkstartdelay[i] = 0;
                m_ABTResCheckingStatus[i] = 0;
                //m_ABTstabledCounter[i] = 0;

                //cumm_Q[i] = 0;  // ghbaik

                // ghbaik2
                m_ChCurStatus[i] = 0; // ABTPACKETYPE.STANDBY;                
                m_ChStatusSetOn[i] = 0;

                m_ModuleInfo[i].Reset(1);

                //m_volthigh[i] = 5;
                //m_currhigh[i] = 100;

                logRTCyclerinfo[i] = null;
                RTlogPath[i] = "";

                forCurrentMatchUp[i] = 0;
            }


            StartABT(10);

            isConnected = false;

            if (StartTCP(strTCPip, strTCPport))
            {
                bool isConNected = isSocketConnected();
                if (isConNected)
                {
                    if (threadDelegate == null)
                    {
                        System.Threading.ThreadStart threadDelegate = new System.Threading.ThreadStart(this.TCPReadThreadFunc);
                        m_ReadThread = new System.Threading.Thread(threadDelegate);
                        m_ReadThread.IsBackground = true;
                        // m_ReadThread.Start();
                    }
                    if (!m_ReadThread.IsAlive)
                    {
                        m_ReadThread.Start();
                    }


                    ABTSerialNo = 0;

                    isConnected = true;
                    isAlived = true;
                    startdelay = 0;

                    // ---------------------------------------
                    // Version Info Request
                    // ---------------------------------------
                    MakeABTDeviceInfoPacket(cls_devCyclerABT.ABTProTocolType.ReadVerInfo_0x3020, 0, null);

                    // ---------------------------------------
                    // Module Allocation Information Request
                    // ---------------------------------------
                    MakeABTDeviceInfoPacket(cls_devCyclerABT.ABTProTocolType.GetChConfig_0x3018, 0, null);

                    // ----------------------------------
                    // Initialize Cycler Channels
                    // ----------------------------------
                    for (int i = 0; i < m_ChannelCount; i++)
                    {
                        MakeWritePacketOnlyABT(ABTPACKETYPE.STANDBY, i + 1, 0, 0, false, CheckCutOffFlag.DONOT_Check);
                    }

                    OnConnected?.Invoke(m_BoardIndex);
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
                if (m_ChStatusList != null)
                {
                    for (int i = 0; i < m_ChStatusList.Length; i++)
                    {
                        StopABT(i, true);
                    }
                }

                TCPStop = true;
                StopTCP();

                //if (m_ThreadTimer != null)
                //{
                //    m_ThreadTimer.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);
                //}

                #endregion
            }
            CloseLog();
            OnDisconnected?.Invoke(m_BoardIndex);

            return true;
        }

        public void StartABT(int interval)
        {
            SetTimer(1, interval);  // Communication Timer interval
            //SetTimer(2, 100);
            //SetTimer(3, 500);  // Check Connection 

            //m_ABT_respcount = 0;
        }
        public void StopABT(int ch, bool boolkillTimer)
        {
            KillTimer(1);

            try  // 쓰레드가 먼저 종료되버리면 에러나니까..
            {
                // byte[] restpkt = MakeWritePacketABT(ABTPACKETYPE.REST, ch + 1, 0, 0, 0, 0, 0, 0);
                MakeWritePacketOnlyABT(ABTPACKETYPE.REST, ch + 1, 0, 0, false, CheckCutOffFlag.DONOT_Check);
                //byte[] restpkt = MakeWritePacketOnlyABT(ABTPACKETYPE.REST, ch + 1, 0, 0);
                //SendABTData(restpkt);  // p8p

                    
            }
            catch //(Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
            //}
        }

        // P8P
        //public void ClearAlarmABT(int ch)
        //{
        //    try  // 쓰레드가 먼저 종료되버리면 에러나니까..
        //    {

        //        MakeABTClearAlarmPacket(ch + 1);
        //        //byte[] restpkt = MakeABTClearAlarmPacket(ch + 1);
        //        ////ABTPackets.Add(restpkt);
        //        //if (ABTPackets.Count > 0)
        //        //{
        //        //    ABTPackets.Insert(0, restpkt);
        //        //}
        //        //else
        //        //{
        //        //    ABTPackets.Add(restpkt);
        //        //}
        //    }
        //    catch { }
        //}

        // ---------------------------------------------------
        // ABT Cycler
        //   pkType :
        //   0 - Rest (Stand By, Stop WOrk)
        //   1 - CC
        //   2 - CV
        //   3 - CCCV
        //   7 - Read Information
        // ---------------------------------------------------
        // public byte[] MakeABTReadPacket()
        
        public void MakeABTReadPacket()
        {
            byte[] ABTtx = new byte[1024];
            int ipos = 0;

            // -------------------------------------
            // Header 
            // -------------------------------------
            for (int i = 0; i < 8; i++)
            {
                ABTtx[ipos++] = 0xef;
            }
            ABTtx[ipos++] = 0x00;   // size - proceed later
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x00;   // reserved - fixed by 0
            ABTtx[ipos++] = ABTSerialNo;
            ABTSerialNo += 2;

            ABTtx[ipos++] = 0x01;   // Total Packet No
            ABTtx[ipos++] = 0x01;   // Current Packet No


            // ABTPACKETYPE.READ:   // Read info
            ABTtx[ipos++] = 0x12;   // CMD Mode
            ABTtx[ipos++] = 0x30;

            ABTtx[ipos++] = (byte)m_ChannelCount;  // # of channels
            ABTtx[ipos++] = 0x00;

            try
            {
                for (byte i = 1; i <= m_ChannelCount; i++)
                {
                    ABTtx[ipos++] = i;  // channel number list
                    ABTtx[ipos++] = 0x00;
                }
            }
            catch { }

            ABTtx[ipos++] = 0xee;   // Tail
            ABTtx[ipos++] = 0xee;

            ABTtx[8] = (byte)(ipos - 10);  // size

            byte[] retbyte = new byte[ipos];
            Buffer.BlockCopy(ABTtx, 0, retbyte, 0, ipos);


            //string msg = BitConverter.ToString(retbyte).Replace("-", " ");
            //string msgStatus = "  >> T, 0x3012 - ReadInfo,";
            //WriteLog(msgStatus + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", " + msg);

            SendABTData(retbyte);
            //return (retbyte);
        }

        public void SetPauseTime(int ch)
        {
            try
            {
                if (m_ChStatusList == null) return;
                if (m_ChStatusList.Count() < ch) return;

                TimeSpan ts = DateTime.Now - m_ChStatusList[ch].StartTime;
                m_ChStatusList[ch].OGTime_Step = m_ChStatusList[ch].OGTime_Step.Add(ts);
                m_ChStatusList[ch].isPaused = true;

            }
            catch { }
        }

        public void SetResumeTime(int ch)
        {
            try
            {
                if (m_ChStatusList == null) return;
                if (m_ChStatusList.Count() < ch) return;

                m_ChStatusList[ch].StepTime = DateTime.Now;
                m_ChStatusList[ch].isPaused = false;
            }
            catch { }
        }

        public void SetStartTime(int ch)
        {
            try
            {
                if (m_ChStatusList == null) return;
                if (m_ChStatusList.Count() < ch) return;

                m_ChStatusList[ch].StartTime = DateTime.Now;
                m_ChStatusList[ch].StepTime = DateTime.Now;
                m_ChStatusList[ch].OGTime_Step_4log = new TimeSpan(0, 0, 0, 0, 0);
                m_ChStatusList[ch].OGTime_Step_Final = new TimeSpan(0, 0, 0, 0, 0);
                m_ChStatusList[ch].OGTime_Step = new TimeSpan(0, 0, 0, 0, 0);

                m_ChStatusList[ch].StartVolt = m_ChStatusList[ch].Current_V;
            }
            catch { }
        }        

        // ---------------------------------------------------
        // channel_base : 1 ~ n
        // ---------------------
        // public byte[] MakeSafetyPacketABT(int ch_base1, double Vmin, double Vmax, double Imin, double Imax)
        public void MakeSafetyPacketABT(int ch_base1, double Vmin, double Vmax, double Imin, double Imax)
        {
            byte[] ABTtx = new byte[255];
            EightByte ebyte = new EightByte();
            int ipos = 0;

            string msgvalue = "";
            string msgStatus = "";



            // -------------------------------------
            // 값 조정
            // -------------------------------------
            Vmin /= 1000.0;
            Vmax /= 1000.0;
            Imin /= 1000.0;
            Imax /= 1000.0;

            msgvalue = "Safety Setting " + 
                       ", Vmin=" + Vmin.ToString("F3") + ", " + " Vmax=" + Vmax.ToString("F3") + ", " +
                       ", Imin=" + Imin.ToString("F3") + ", " + " Imax=" + Imax.ToString("F3");


            // -------------------------------------
            // Header 
            // -------------------------------------
            for (int i = 0; i < 8; i++)
            {
                ABTtx[ipos++] = 0xef;
            }
            ABTtx[ipos++] = 0x00;   // size - proceed later
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x00;   // reserved - fixed by 0
            ABTtx[ipos++] = ABTSerialNo;
            ABTSerialNo += 2;

            ABTtx[ipos++] = 0x01;   // Total Packet No
            ABTtx[ipos++] = 0x01;   // Current Packet No

            #region 
            msgStatus = "  >> T, 0x3001 - Safety,";

            ABTtx[ipos++] = 0x01;   // CMD Mode
            ABTtx[ipos++] = 0x30;

            ABTtx[ipos++] = 0x01; // ABTChCount; // p7p,  0x01;   // # of channels
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = (byte)(ch_base1);   // channel no
            ABTtx[ipos++] = 0x00;
            
            ABTtx[ipos++] = 0x07;   // # of parameters
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x01;   // Set V upper
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = Vmax;
            ABTtx[ipos++] = ebyte.b1;
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0x02;   // Set V lower
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = Vmin;
            ABTtx[ipos++] = ebyte.b1;
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0x03;   // Set I upper
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = Imax;
            ABTtx[ipos++] = ebyte.b1;
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0x04;   // Set I lower
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = Imin; // Imax * (-1.0);
            ABTtx[ipos++] = ebyte.b1;
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0x11;   // Work Mode
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = 2.0;
            ABTtx[ipos++] = ebyte.b1;   // CC
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0x12;   // Set Value
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = 0;
            ABTtx[ipos++] = ebyte.b1;   // CC
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;


            ABTtx[ipos++] = 0x10;   // Start
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = 1.0;
            ABTtx[ipos++] = ebyte.b1;
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0xee;   // Tail
            ABTtx[ipos++] = 0xee;

            ABTtx[8] = (byte)(ipos - 10);  // size
            #endregion
            // m_ABTstatus[ch_base1 - 1] = true;
            m_ABTResCheckingStatus[ch_base1 - 1] = 0;

            byte[] retbyte = new byte[ipos];
            Buffer.BlockCopy(ABTtx, 0, retbyte, 0, ipos);

            


            string msg = BitConverter.ToString(retbyte).Replace("-", " ");
            //WriteLog("<Command>");
            WriteLog("");
            WriteLog(msgvalue);
            WriteLog(msgStatus + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", " + msg);
            //WriteLog("</Command>");
            //WriteLog("---------------------------------------------");
            SendABTData(retbyte);
            // return (retbyte);
        }

        public void MakeWriteCCPacketOnlyABT(int ch_base1, double FirValue,  bool isPatternMode, CheckCutOffFlag CheckCutOff)
        {
            byte[] ABTtx = new byte[255];
            EightByte ebyte = new EightByte();
            int ipos = 0;

            float SetFValue = 0;

            string msgvalue = "";
            string msgStatus = "";


            // -------------------------------------
            // 값 조정
            // -------------------------------------
            #region 
            msgvalue = "Value Only, Type= CC, Ch=" + ch_base1.ToString() + ", COVal1=" + FirValue.ToString("F3");

            //m_hmilcheck[ch_base1 - 1].isPatternMode = isPatternMode;
            //m_hmilcheck[ch_base1 - 1].LastSent = ABTSerialNo;

            // -------------------------------------
            // Header 
            // -------------------------------------
            for (int i = 0; i < 8; i++)
            {
                ABTtx[ipos++] = 0xef;
            }
            ABTtx[ipos++] = 0x00;   // size - proceed later
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x00;   // reserved - fixed by 0
            ABTtx[ipos++] = ABTSerialNo;
            ABTSerialNo += 2;

            ABTtx[ipos++] = 0x01;   // Total Packet No
            ABTtx[ipos++] = 0x01;   // Current Packet No

            m_ABTResCheckingStatus[ch_base1 - 1] = (CheckCutOff == CheckCutOffFlag.Check) ? (byte)1 : (byte)0;  //true;


            msgStatus = "  >> T, 0x3001 - CC"; // + m_hmilcheck[ch_base1 - 1].GetRespons.ToString();

            ABTtx[ipos++] = 0x01;   // CMD Mode
            ABTtx[ipos++] = 0x30;

            ABTtx[ipos++] = 0x01; // ABTChCount; // p7p,  0x01;   // # of channels
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = (byte)(ch_base1);   // channel no
            ABTtx[ipos++] = 0x00;


            ABTtx[ipos++] = 0x03;   // # of parameters
            ABTtx[ipos++] = 0x00;


            ABTtx[ipos++] = 0x11;   // Work Mode
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = 2.0;
            ABTtx[ipos++] = ebyte.b1;   // CC
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0x12;   // Set Value
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = FirValue;
            ABTtx[ipos++] = ebyte.b1;   // CC
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0x10;   // Start
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = 1.0;
            ABTtx[ipos++] = ebyte.b1;
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0xee;   // Tail
            ABTtx[ipos++] = 0xee;

            ABTtx[8] = (byte)(ipos - 10);  // size
            #endregion

            //m_hmilcheck[ch_base1 - 1].mTimer = 0;
            if (Math.Abs(FirValue) > 0.001)
            {
                SetFValue = (float)FirValue;

                //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
                //{
                //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET;
                //}
            }
            //else
            //{
            //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.NOT_SENT;
            //}

            byte[] retbyte = new byte[ipos];
            Buffer.BlockCopy(ABTtx, 0, retbyte, 0, ipos);


            //msgvalue = msgvalue + ", " + m_hmilcheck[ch_base1 - 1].GetRespons.ToString();
            //m_hmilcheck[ch_base1 - 1].hMili_Counter = 0;
            //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
            //{
            //    msgvalue = msgvalue + ", " + "Normal State";
            //}
            //else
            //{
            //    msgvalue = msgvalue + ", " + "Time Adj.";
            //}
            //WriteLog("");
            //WriteLog(msgvalue);

            //try
            //{
            //    msgvalue = "  >> V=" + m_ChStatusList[ch_base1 - 1].Current_V.ToString("F3") + ", I=" + m_ChStatusList[ch_base1 - 1].Current_I.ToString("F3");
            //    WriteLog(msgvalue);
            //}
            //catch { }


            //if (!isPatternMode)
            //{
            //    string msg = BitConverter.ToString(retbyte).Replace("-", " ");
                WriteLog(msgStatus + ", " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") );
            //}
            //else
            //{
            //    WriteLog(msgStatus + ", " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //}
            //if (SetFValue != 0)
                //if (m_hmilcheck[ch_base1 - 1].GetRespons == CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET && SetFValue != 0)
                //{
                //    m_hmilcheck[ch_base1 - 1].SetIValue = SetFValue;
                //    m_hmilcheck[ch_base1 - 1].SetIValueAdjust = SetFValue * hMilFactor;
                //m_ChStatusList[ch_base1 - 1].Current_I = m_hmilcheck[ch_base1 - 1].SetIValueAdjust;

                forCurrentMatchUp[ch_base1 - 1] = SetFValue;

            //}
            //else
            //{
            //    m_hmilcheck[ch_base1 - 1].SetIValue = 0;
            //    m_hmilcheck[ch_base1 - 1].SetIValueAdjust = 0;

            //    forCurrentMatchUp[ch_base1 - 1] = 0;
            //}

            //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
            //{
                SendABTData(retbyte);
            //}

        }

        public void MakeWriteCPPacketOnlyABT(int ch_base1, double FirValue, bool isPatternMode, CheckCutOffFlag CheckCutOff)
        {
            byte[] ABTtx = new byte[255];
            EightByte ebyte = new EightByte();
            int ipos = 0;

            float SetFValue = 0;

            string msgvalue = "";
            string msgStatus = "";


            // -------------------------------------
            // 값 조정
            // -------------------------------------

            msgvalue = "Value Only, Type=CP, Ch=" + ch_base1.ToString() + ", COVal1=" + FirValue.ToString("F3");

            //m_hmilcheck[ch_base1 - 1].isPatternMode = isPatternMode;
            //m_hmilcheck[ch_base1 - 1].LastSent = ABTSerialNo;

            // -------------------------------------
            // Header 
            // -------------------------------------
            #region
            for (int i = 0; i < 8; i++)
            {
                ABTtx[ipos++] = 0xef;
            }
            ABTtx[ipos++] = 0x00;   // size - proceed later
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x00;   // reserved - fixed by 0
            ABTtx[ipos++] = ABTSerialNo;
            ABTSerialNo += 2;

            ABTtx[ipos++] = 0x01;   // Total Packet No
            ABTtx[ipos++] = 0x01;   // Current Packet No

            m_ABTResCheckingStatus[ch_base1 - 1] = (CheckCutOff == CheckCutOffFlag.Check) ? (byte)1 : (byte)0;  //true;


            msgStatus = "  >> T, 0x3001 - CP"; // + m_hmilcheck[ch_base1 - 1].GetRespons.ToString();

            ABTtx[ipos++] = 0x01;   // CMD Mode
            ABTtx[ipos++] = 0x30;

            ABTtx[ipos++] = 0x01; // ABTChCount; // p7p,  0x01;   // # of channels
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = (byte)(ch_base1);   // channel no
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x03;   // # of parameters
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x11;   // Work Mode
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = 3.0;
            ABTtx[ipos++] = ebyte.b1;   // CP
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0x12;   // Set Value
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = FirValue;
            ABTtx[ipos++] = ebyte.b1;   // CP
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;


            ABTtx[ipos++] = 0x10;   // Start
            ABTtx[ipos++] = 0x00;
            ebyte.dbldata = 1.0;
            ABTtx[ipos++] = ebyte.b1;
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0xee;   // Tail
            ABTtx[ipos++] = 0xee;

            ABTtx[8] = (byte)(ipos - 10);  // size
            #endregion

            // I = P/V
            SetFValue = 0;
            if (m_ChStatusList[ch_base1 - 1].Current_V > 0)
            {
                SetFValue = (float) (FirValue / m_ChStatusList[ch_base1 - 1].Current_V);
                forCurrentMatchUp[ch_base1 - 1] = SetFValue;
            }

            //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
            //{
            //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET;
            //}
                    

            byte[] retbyte = new byte[ipos];
            Buffer.BlockCopy(ABTtx, 0, retbyte, 0, ipos);

        

            //msgvalue = msgvalue + ", " + m_hmilcheck[ch_base1 - 1].GetRespons.ToString();
            //m_hmilcheck[ch_base1 - 1].hMili_Counter = 0;
            //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
            //{
            //    msgvalue = msgvalue + ", " + "Normal State";
            //}
            //else
            //{
            //    msgvalue = msgvalue + ", " + "Time Adj.";
            //}
            //WriteLog("");
            //WriteLog(msgvalue);

            //try
            //{
            //    msgvalue = "  >> V=" + m_ChStatusList[ch_base1 - 1].Current_V.ToString("F3") + ", I=" + m_ChStatusList[ch_base1 - 1].Current_I.ToString("F3");
            //    WriteLog(msgvalue);
            //}
            //catch { }

            //m_hmilcheck[ch_base1 - 1].mTimer = 0;
            //if (!isPatternMode)
            //{
            //    string msg = BitConverter.ToString(retbyte).Replace("-", " ");
                WriteLog(msgStatus + ", " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") );
            //}
            //else
            //{
            //    WriteLog(msgStatus + ", " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //}

            //if (m_hmilcheck[ch_base1 - 1].GetRespons == CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET && SetFValue != 0)
            //{
                //m_hmilcheck[ch_base1 - 1].SetIValue = SetFValue;
                //m_hmilcheck[ch_base1 - 1].SetIValueAdjust = SetFValue * hMilFactor;
                //m_ChStatusList[ch_base1 - 1].Current_I = m_hmilcheck[ch_base1 - 1].SetIValueAdjust;
            //}
            //else
            //{
            //    m_hmilcheck[ch_base1 - 1].SetIValue = 0;
            //    m_hmilcheck[ch_base1 - 1].SetIValueAdjust = 0;
            //}


            //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
            //{
                SendABTData(retbyte);
            //}

        }

        public void MakeWritePacketOnlyABT(ABTPACKETYPE pkType, int ch_base1, double FirValue, double senValue, bool isPatternMode, CheckCutOffFlag CheckCutOff)
        {
            byte[] ABTtx = new byte[255];
            EightByte ebyte = new EightByte();
            int ipos = 0;

            float SetFValue = 0;

            string msgvalue = "";
            string msgStatus = "";


            // -------------------------------------
            // 값 조정
            // -------------------------------------
            //FirValue /= 1000.0;
            //senValue /= 1000.0;
            //try
            //{
                msgvalue = "Value Only, Type=" + pkType.ToString() + ", Ch=" + ch_base1.ToString() + ", COVal1=" + FirValue.ToString("F3") + ", COVal2=" + senValue.ToString("F3");

            //m_hmilcheck[ch_base1 - 1].isPatternMode = isPatternMode;
            //m_hmilcheck[ch_base1 - 1].LastSent = ABTSerialNo;

            // -------------------------------------
            // Header 
            // -------------------------------------
            for (int i = 0; i < 8; i++)
            {
                ABTtx[ipos++] = 0xef;
            }
            ABTtx[ipos++] = 0x00;   // size - proceed later
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x00;   // reserved - fixed by 0
            ABTtx[ipos++] = ABTSerialNo;
            ABTSerialNo += 2;

            ABTtx[ipos++] = 0x01;   // Total Packet No
            ABTtx[ipos++] = 0x01;   // Current Packet No

            m_ABTResCheckingStatus[ch_base1 - 1] = (CheckCutOff == CheckCutOffFlag.Check) ?  (byte)1 : (byte)0;  //true;
            switch (pkType)
            {
                case ABTPACKETYPE.CC: // CC
                    #region 
                    msgStatus = "  >> T, 0x3001 - CC"; //+ m_hmilcheck[ch_base1 - 1].GetRespons.ToString();

                    ABTtx[ipos++] = 0x01;   // CMD Mode
                    ABTtx[ipos++] = 0x30;

                    ABTtx[ipos++] = 0x01; // ABTChCount; // p7p,  0x01;   // # of channels
                    ABTtx[ipos++] = 0x00;

                    ABTtx[ipos++] = (byte)(ch_base1);   // channel no
                    ABTtx[ipos++] = 0x00;


                    ABTtx[ipos++] = 0x03;   // # of parameters
                    ABTtx[ipos++] = 0x00;


                    ABTtx[ipos++] = 0x11;   // Work Mode
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = 2.0;
                    ABTtx[ipos++] = ebyte.b1;   // CC
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x12;   // Set Value
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = FirValue;
                    ABTtx[ipos++] = ebyte.b1;   // CC
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x10;   // Start
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = 1.0;
                    ABTtx[ipos++] = ebyte.b1;
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0xee;   // Tail
                    ABTtx[ipos++] = 0xee;

                    ABTtx[8] = (byte)(ipos - 10);  // size
                    #endregion

                    if (Math.Abs(FirValue) > 0.001)
                    {
                        SetFValue = (float)FirValue;

                        //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
                        //{
                        //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET;
                        //}
                    }
                    //else
                    //{
                    //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.NOT_SENT;
                    //}

                    break;

                case ABTPACKETYPE.CP: // CP
                    #region 
                    msgStatus = "  >> T, 0x3001 - CP"; //+ m_hmilcheck[ch_base1 - 1].GetRespons.ToString();

                    ABTtx[ipos++] = 0x01;   // CMD Mode
                    ABTtx[ipos++] = 0x30;

                    ABTtx[ipos++] = 0x01; // ABTChCount; // p7p,  0x01;   // # of channels
                    ABTtx[ipos++] = 0x00;

                    ABTtx[ipos++] = (byte)(ch_base1);   // channel no
                    ABTtx[ipos++] = 0x00;

                    ABTtx[ipos++] = 0x03;   // # of parameters
                    ABTtx[ipos++] = 0x00;

                    ABTtx[ipos++] = 0x11;   // Work Mode
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = 3.0;
                    ABTtx[ipos++] = ebyte.b1;   // CP
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x12;   // Set Value
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = FirValue;
                    ABTtx[ipos++] = ebyte.b1;   // CP
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;


                    ABTtx[ipos++] = 0x10;   // Start
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = 1.0;
                    ABTtx[ipos++] = ebyte.b1;
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0xee;   // Tail
                    ABTtx[ipos++] = 0xee;

                    ABTtx[8] = (byte)(ipos - 10);  // size
                    #endregion

                    // I = P/V
                    SetFValue = 0;
                        if (m_ChStatusList[ch_base1 - 1].Current_V > 0)
                    {
                        SetFValue = (float)(FirValue / m_ChStatusList[ch_base1 - 1].Current_V);
                    }

                    //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
                    //{
                    //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET;
                    //}
                    break;

                case ABTPACKETYPE.CR: // CR
                    #region 
                    msgStatus = "  >> T, 0x3001 - CR"; //+ m_hmilcheck[ch_base1 - 1].GetRespons.ToString();

                    ABTtx[ipos++] = 0x01;   // CMD Mode
                    ABTtx[ipos++] = 0x30;

                    ABTtx[ipos++] = 0x01; // ABTChCount; // p7p,  0x01;   // # of channels
                    ABTtx[ipos++] = 0x00;

                    ABTtx[ipos++] = (byte)(ch_base1);   // channel no
                    ABTtx[ipos++] = 0x00;


                    ABTtx[ipos++] = 0x03;   // # of parameters
                    ABTtx[ipos++] = 0x00;


                    ABTtx[ipos++] = 0x11;   // Work Mode
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = 4.0;
                    ABTtx[ipos++] = ebyte.b1;   // CR
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x12;   // Set Value
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = FirValue;
                    ABTtx[ipos++] = ebyte.b1;   // CR
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x10;   // Start
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = 1.0;
                    ABTtx[ipos++] = ebyte.b1;
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0xee;   // Tail
                    ABTtx[ipos++] = 0xee;

                    ABTtx[8] = (byte)(ipos - 10);  // size
                    #endregion

                    // V/R = I
                    SetFValue = 0;
                    if (FirValue > 0)
                    {
                        SetFValue = (float)(m_ChStatusList[ch_base1 - 1].Current_V / (float)(FirValue));
                    }

                    //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
                    //{
                    //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET;
                    //}
                    break;

                case ABTPACKETYPE.CV: // CV                   
                    #region 
                    msgStatus = "  >> T, 0x3001 - CV"; //+ m_hmilcheck[ch_base1 - 1].GetRespons.ToString();

                    ABTtx[ipos++] = 0x01;   // CMD Mode
                    ABTtx[ipos++] = 0x30;

                    ABTtx[ipos++] = 0x01; // ABTChCount;  //p7p,  0x01;   // # of channels
                    ABTtx[ipos++] = 0x00;

                    ABTtx[ipos++] = (byte)ch_base1;   // channel no
                    ABTtx[ipos++] = 0x00;


                    ABTtx[ipos++] = 0x03;   // # of parameters
                    ABTtx[ipos++] = 0x00;


                    ABTtx[ipos++] = 0x11;   // Work Mode
                    ABTtx[ipos++] = 0x00;

                    ebyte.dbldata = 1.0;
                    ABTtx[ipos++] = ebyte.b1;   // CV
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x12;   // Set Value
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = FirValue;
                    ABTtx[ipos++] = ebyte.b1;   // CCCV
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    //ABTtx[ipos++] = 0x14;   // Limiting Value
                    //ABTtx[ipos++] = 0x00;
                    //ebyte.dbldata = senValue;
                    //ABTtx[ipos++] = ebyte.b1;
                    //ABTtx[ipos++] = ebyte.b2;
                    //ABTtx[ipos++] = ebyte.b3;
                    //ABTtx[ipos++] = ebyte.b4;
                    //ABTtx[ipos++] = ebyte.b5;
                    //ABTtx[ipos++] = ebyte.b6;
                    //ABTtx[ipos++] = ebyte.b7;
                    //ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x10;   // Start
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = 1.0;
                    ABTtx[ipos++] = ebyte.b1;
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0xee;   // Tail
                    ABTtx[ipos++] = 0xee;

                    ABTtx[8] = (byte)(ipos - 10);  // size
                    #endregion

                    SetFValue = 0;

                    //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
                    //{
                    //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET;
                    //}
                    break;

                case ABTPACKETYPE.CCCV: // CCCV
                    #region 
                    msgStatus = "  >> T, 0x3001 - CCCV"; //+ m_hmilcheck[ch_base1 - 1].GetRespons.ToString();

                    ABTtx[ipos++] = 0x01;   // CMD Mode
                    ABTtx[ipos++] = 0x30;

                    ABTtx[ipos++] = 0x01; // ABTChCount;  //p7p,  0x01;   // # of channels
                    ABTtx[ipos++] = 0x00;

                    ABTtx[ipos++] = (byte)ch_base1;   // channel no
                    ABTtx[ipos++] = 0x00;


                    ABTtx[ipos++] = 0x04;   // # of parameters
                    ABTtx[ipos++] = 0x00;


                    ABTtx[ipos++] = 0x11;   // Work Mode
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = 6.0;
                    ABTtx[ipos++] = ebyte.b1;   // CCCV
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x12;   // Set Value
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = FirValue;
                    ABTtx[ipos++] = ebyte.b1;   // CCCV
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x14;   // Limiting Value
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = senValue;
                    ABTtx[ipos++] = ebyte.b1;
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x10;   // Start
                    ABTtx[ipos++] = 0x00;
                    ebyte.dbldata = 1.0;
                    ABTtx[ipos++] = ebyte.b1;
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0xee;   // Tail
                    ABTtx[ipos++] = 0xee;

                    ABTtx[8] = (byte)(ipos - 10);  // size
                    #endregion

                    SetFValue = (float)senValue;

                    //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
                    //{
                    //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET;
                    //}
                    break;

                //case ABTPACKETYPE.READ: // Read info
                //    #region 
                //    msgStatus = "  >> T, 0x3001 - Read,";

                //    ABTtx[ipos++] = 0x12;   // CMD Mode
                //    ABTtx[ipos++] = 0x30;

                //    ABTtx[ipos++] = 0x01; // ABTChCount; //p7p,  0x01;   // # of channels
                //    ABTtx[ipos++] = 0x00;

                //    ABTtx[ipos++] = (byte)ch_base1;  // channel no
                //    ABTtx[ipos++] = 0x00;

                //    ABTtx[ipos++] = 0xee;   // Tail
                //    ABTtx[ipos++] = 0xee;

                //    ABTtx[8] = (byte)(ipos - 10);  // size
                //    #endregion

                //    m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.NOT_SENT;
                //    m_ABTstatus[ch_base1 - 1] = false;

                //    break;

                default: // rest, stand by
                    #region 
                    msgStatus = "  >> T, 0x3001 - StandBy"; //+ m_hmilcheck[ch_base1 - 1].GetRespons.ToString();

                    ABTtx[ipos++] = 0x01;   // CMD Mode
                    ABTtx[ipos++] = 0x30;

                    ABTtx[ipos++] = 0x01; // ABTChCount;  // p7p,  0x01;   // # of channels
                    ABTtx[ipos++] = 0x00;

                    ABTtx[ipos++] = (byte)ch_base1;   // 1st channel no
                    ABTtx[ipos++] = 0x00;

                    ABTtx[ipos++] = 0x02;   // # of parameters
                    ABTtx[ipos++] = 0x00;
                    ABTtx[ipos++] = 0x11;   // Work Mode
                    ABTtx[ipos++] = 0x00;

                    ebyte.dbldata = 0.0;
                    ABTtx[ipos++] = ebyte.b1;   // 0 - Stand by
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0x10;   // start
                    ABTtx[ipos++] = 0x00;

                    ebyte.dbldata = 1.0;
                    ABTtx[ipos++] = ebyte.b1;
                    ABTtx[ipos++] = ebyte.b2;
                    ABTtx[ipos++] = ebyte.b3;
                    ABTtx[ipos++] = ebyte.b4;
                    ABTtx[ipos++] = ebyte.b5;
                    ABTtx[ipos++] = ebyte.b6;
                    ABTtx[ipos++] = ebyte.b7;
                    ABTtx[ipos++] = ebyte.b8;

                    ABTtx[ipos++] = 0xee;   // Tail
                    ABTtx[ipos++] = 0xee;

                    ABTtx[8] = (byte)(ipos - 10);  // size
                    #endregion

                   // m_hmilcheck[ch_base1 - 1].GetRespons = CoMMAndSTatus.NOT_SENT;

                    SetFValue = 0;
                    break;
            }

            //m_hmilcheck[ch_base1 - 1].mTimer = 0;
            byte[] retbyte = new byte[ipos];
            Buffer.BlockCopy(ABTtx, 0, retbyte, 0, ipos);

            //try
            //{
            //    m_ChStatusList[ch_base1 - 1].ResetInStep();
            //    //m_ChStatusList[ch_base1 - 1].StartTime = DateTime.Now;
            //}
            //catch { }



            //WriteLog("<Command>");


            //WriteLog("</Command>");
            //WriteLog("---------------------------------------------");

            //msgvalue = msgvalue +  ", " +  m_hmilcheck[ch_base1 - 1].GetRespons.ToString();
            //m_hmilcheck[ch_base1 - 1].hMili_Counter = 0;
            //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
            //{
            //    msgvalue = msgvalue + ", " + "Normal State";
            //}
            //else
            //{
            //    msgvalue = msgvalue + ", " + "Time Adj.";
            //}
            //WriteLog("");
            //WriteLog(msgvalue);

            //try
            //{
            //    msgvalue = "  >> V=" + m_ChStatusList[ch_base1 - 1].Current_V.ToString("F3") + ", I=" + m_ChStatusList[ch_base1 - 1].Current_I.ToString("F3");
            //    WriteLog(msgvalue);
            //}
            //catch { }


            //if (!isPatternMode)
            //{
            //    string msg = BitConverter.ToString(retbyte).Replace("-", " ");
                WriteLog(msgStatus + ", " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") );
            //}
            //else
            //{
            //    WriteLog(msgStatus + ", " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //}

            //if (m_hmilcheck[ch_base1 - 1].GetRespons == CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET && SetFValue != 0)
            //{
            //    m_hmilcheck[ch_base1 - 1].SetIValue = SetFValue;
            //    m_hmilcheck[ch_base1 - 1].SetIValueAdjust = (float)(SetFValue * hMilFactor);
                //m_ChStatusList[ch_base1 - 1].Current_I = m_hmilcheck[ch_base1 - 1].SetIValueAdjust;
                forCurrentMatchUp[ch_base1 - 1] = SetFValue;
            //}
            //else
            //{
            //    m_hmilcheck[ch_base1 - 1].SetIValue = 0;
            //    m_hmilcheck[ch_base1 - 1].SetIValueAdjust = 0;

            //    forCurrentMatchUp[ch_base1 - 1] = 0;
            //}


            //if (m_hmilcheck[ch_base1 - 1].GetRespons != CoMMAndSTatus.TIMEOUT100ms)
            //{
                SendABTData(retbyte);
            //}
            //}
            //catch (Exception ex)
            //{

            //}
        }

        public void MakeABTDeviceInfoPacket(ABTProTocolType prType, Int16 chval, Int16[] chlist)
        {
            TwoByte tbyte = new TwoByte();
            byte[] ABTtx = new byte[1024];
            int ipos = 0;
            string msgStatus = "";

            // -------------------------------------
            // Header 
            // -------------------------------------
            for (int i = 0; i < 8; i++)
            {
                ABTtx[ipos++] = 0xef;
            }
            ABTtx[ipos++] = 0x00;   // size - proceed later
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x00;   // reserved - fixed by 0
            ABTtx[ipos++] = ABTSerialNo;
            ABTSerialNo += 2;

            ABTtx[ipos++] = 0x01;   // Total Packet No
            ABTtx[ipos++] = 0x01;   // Current Packet No

            switch (prType)
            {
                case ABTProTocolType.ReadDCModule_0x3011:
                    #region
                    msgStatus = "[TX - Read DC Module 0x3011 : ";

                    ABTtx[ipos++] = 0x11;
                    ABTtx[ipos++] = 0x30;
                    tbyte.s16data = (short)chlist.Length; // chval;
                    ABTtx[ipos++] = tbyte.b1;
                    ABTtx[ipos++] = tbyte.b2;
                    try
                    {
                        for (Int16 i = 0; i < chlist.Length; i++)
                        {
                            tbyte.s16data = chlist[i];
                            ABTtx[ipos++] = tbyte.b1;
                            ABTtx[ipos++] = tbyte.b2;
                        }
                    }
                    catch { }
                    #endregion
                    break;

                case ABTProTocolType.ReadDCChParam_0x3014:
                    #region
                    msgStatus = "[TX - Read DC Channel Parameters 0x3014 : ";

                    ABTtx[ipos++] = 0x14;
                    ABTtx[ipos++] = 0x30;
                    tbyte.s16data = (short)chlist.Length; // chval;
                    ABTtx[ipos++] = tbyte.b1;
                    ABTtx[ipos++] = tbyte.b2;
                    try
                    {
                        for (Int16 i = 0; i < chlist.Length; i++)
                        {
                            tbyte.s16data = chlist[i];
                            ABTtx[ipos++] = tbyte.b1;
                            ABTtx[ipos++] = tbyte.b2;
                        }
                    }
                    catch { }
                    #endregion
                    break;

                case ABTProTocolType.GetChConfig_0x3018:
                    msgStatus = "[TX - Get DC Channel Config 0x3018 : ";
                    ABTtx[ipos++] = 0x18;
                    ABTtx[ipos++] = 0x30;
                    break;

                case ABTProTocolType.ReadVerInfo_0x3020:
                    msgStatus = "[TX - Read Version Information 0x3020 : ";
                    ABTtx[ipos++] = 0x20;
                    ABTtx[ipos++] = 0x30;
                    break;

                default:
                    msgStatus = "[TX - Illegal Dev. Cmd (" + prType.ToString(); 
                    WriteLog(msgStatus);
                    //return null;
                    return;
                    
            }
            
            // ------------------------------------------
            //
            // ------------------------------------------
            ABTtx[ipos++] = 0xee;   // Tail
            ABTtx[ipos++] = 0xee;

            ABTtx[8] = (byte)(ipos - 10);  // size

            byte[] retbyte = new byte[ipos];
            Buffer.BlockCopy(ABTtx, 0, retbyte, 0, ipos);


            string msg = BitConverter.ToString(retbyte).Replace("-", " ");            
            WriteLog(msgStatus + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + msg);
            SendABTData(retbyte);
            //return (retbyte);
        }


        // --------------------------------------------------------------------------------
        // TX Command : Rest
        // --------------------------------------------------------------------------------
        public void Write_Standby_PacketABT(int bzch, bool onoff)
        {
            try  // 쓰레드가 먼저 종료되버리면 에러나니까..
            {
                if (onoff)
                {
                    MakeWritePacketOnlyABT(ABTPACKETYPE.REST, bzch + 1, 0, 0, false, CheckCutOffFlag.Check);
                    //m_ABTstabledCounter[ch] = 1;
                    m_ABTResCheckingStatus[bzch] = 1;
                }
                else
                {
                    MakeWritePacketOnlyABT(ABTPACKETYPE.REST, bzch + 1, 0, 0, false, CheckCutOffFlag.DONOT_Check);
                    //m_ABTstabledCounter[ch] = 0;
                    m_ABTResCheckingStatus[bzch] = 0;
                }
            }
            catch { }
        }

        // 
        public void ForceToStandByABT(int bzch)
        {
            try  // 쓰레드가 먼저 종료되버리면 에러나니까..
            {
                MakeWritePacketOnlyABT(ABTPACKETYPE.REST, bzch + 1, 0, 0, false, CheckCutOffFlag.DONOT_Check);

                //m_ABTstabledCounter[ch] = 0;
                m_ABTResCheckingStatus[bzch] = 0;
            }
            catch { }
        }
         
        public void Write_Safety_PacketABT(int bzch, double vmin, double vmax, double imin, double imax)
        {
            // -------------------------------------
            // Reset Channeldata
            // -------------------------------------
            m_ChStatusList[bzch].ResetSemi();

            // -------------------------------------
            //Send Safety Packet
            // -------------------------------------
            if (isConnected)
            {
                MakeSafetyPacketABT(bzch + 1, vmin, vmax, imin, imax);

                //m_ABTstabledCounter[ch] = 0;
                m_ABTResCheckingStatus[bzch] = 0;
            }
        }

        public void Write_Rest_PacketABT_byCC0A(int bzch)
        {
            if (isConnected)
            {
                MakeWritePacketOnlyABT(ABTPACKETYPE.CC, bzch + 1, 0, 0, false, CheckCutOffFlag.Check);

                //m_ABTstabledCounter[ch] = 1;
                m_ABTResCheckingStatus[bzch] = 1; // ghbaik
            }
        }

        
        // --------------------------------------------------------------------------------
        // TX Command : CCCV
        // --------------------------------------------------------------------------------
        // public void Write_CCCV_PacketABT(int ch, double FirValue, double senValue, double Vmin, double Vmax, double Imin, double Imax)
        public void Write_CCCV_PacketABT(int bzch, double FirValue, double senValue)
        {
            if (isConnected)
            {
                MakeWritePacketOnlyABT(ABTPACKETYPE.CCCV, bzch + 1, FirValue, senValue, false, CheckCutOffFlag.Check);

                m_ABTResCheckingStatus[bzch] = 1;
                //m_ABTstabledCounter[ch] = 1;
            }
        }

        // --------------------------------------------------------------------------------
        // TX Command : CV
        // --------------------------------------------------------------------------------
        //public void Write_CV_PacketABT(int ch, double FirValue, double senValue, double Vmin, double Vmax, double Imin, double Imax)
        public void Write_CV_PacketABT(int bzch, double FirValue)
        {
            if (isConnected)
            {
                MakeWritePacketOnlyABT(ABTPACKETYPE.CV, bzch + 1, FirValue, 0, false, CheckCutOffFlag.Check);

                m_ABTResCheckingStatus[bzch] = 1;
                //m_ABTstabledCounter[ch] = 1;
            }
        }

        // --------------------------------------------------------------------------------
        // TX Command : CC
        // --------------------------------------------------------------------------------
        // public void Write_CC_PacketABT(int ch, double FirValue, double senValue, double Vmin, double Vmax, double Imin, double Imax)
        public void Write_CC_Event(int bzch, double firvalue, bool ispattern)
        {
            if (isConnected)
            {
                MakeWriteCCPacketOnlyABT(bzch + 1, firvalue, ispattern, CheckCutOffFlag.Check);
                m_ABTResCheckingStatus[bzch] = 1;
            }
        }

        public void Write_CC_PacketABT(int bzch, double FirValue, double senValue, bool isPatternMode)
        {
            if (isConnected)
            {
                // byte[] reqpkt = MakeWritePacketABT(ABTPACKETYPE.CC, ch+1, FirValue, senValue, Vmin, Vmax, Imin, Imax);

                MakeWritePacketOnlyABT(ABTPACKETYPE.CC, bzch + 1, FirValue, senValue, isPatternMode, CheckCutOffFlag.Check);

                m_ABTResCheckingStatus[bzch] = 1;
                //m_ABTstabledCounter[ch] = 1;
            }
        }

        // --------------------------------------------------------------------------------
        // TX Command : CP
        // --------------------------------------------------------------------------------
        //public void Write_CP_PacketABT(int ch, double FirValue, double senValue, double Vmin, double Vmax, double Imin, double Imax)
        public void Write_CP_Event(int bzch, double firvalue, bool ispattern)
        {
            if (isConnected)
            {
                MakeWriteCPPacketOnlyABT(bzch + 1, firvalue, ispattern, CheckCutOffFlag.Check);
                m_ABTResCheckingStatus[bzch] = 1;
            }
        }


        public void Write_CP_PacketABT(int bzch, double FirValue, double senValue, bool isPatternMode)
        {
            if (isConnected)
            {
                MakeWritePacketOnlyABT(ABTPACKETYPE.CP, bzch + 1, FirValue, senValue, isPatternMode, CheckCutOffFlag.Check);

                m_ABTResCheckingStatus[bzch] = 1;
                //m_ABTstabledCounter[ch] = 1;
            }
        }

        // --------------------------------------------------------------------------------
        // TX Command : CR
        // --------------------------------------------------------------------------------
        // public void Write_CR_PacketABT(int ch, double FirValue, double senValue, double Vmin, double Vmax, double Imin, double Imax)
        public void Write_CR_PacketABT(int bzch, double FirValue, double senValue, bool isPatternMode)
        {
            if (isConnected)
            {
                // byte[] reqpkt = MakeWritePacketABT(ABTPACKETYPE.CR, ch + 1, FirValue, senValue, Vmin, Vmax, Imin, Imax);
                MakeWritePacketOnlyABT(ABTPACKETYPE.CR, bzch + 1, FirValue, senValue, isPatternMode, CheckCutOffFlag.Check);
                //byte[] reqpkt = MakeWritePacketOnlyABT(ABTPACKETYPE.CR, ch + 1, FirValue, senValue);
                //if (ABTPackets.Count > 0)
                //{
                //    ABTPackets.Insert(0, reqpkt);
                //}
                //else
                //{
                //    ABTPackets.Add(reqpkt);
                //}
                

                m_ABTResCheckingStatus[bzch] = 1;
                //m_ABTstabledCounter[ch] = 1;
            }
        }


        // --------------------------------------------------------------------------------
        // ABT Clear Alarm
        // --------------------------------------------------------------------------------
        public byte[] MakeABTClearAlarmPacket(int bzch)
        {
            byte[] ABTtx = new byte[255];
            EightByte ebyte = new EightByte();
            int ipos = 0;

            // -------------------------------------
            // Header 
            // -------------------------------------
            for (int i = 0; i < 8; i++)
            {
                ABTtx[ipos++] = 0xef;
            }
            ABTtx[ipos++] = 0x00;   // size - proceed later
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x00;   // reserved - fixed by 0
            ABTtx[ipos++] = ABTSerialNo;
            ABTSerialNo += 2;

            ABTtx[ipos++] = 0x01;   // Total Packet No
            ABTtx[ipos++] = 0x01;   // Current Packet No

            #region 
            ABTtx[ipos++] = 0x01;   // CMD Mode
            ABTtx[ipos++] = 0x30;

            ABTtx[ipos++] = 0x01; // ABTChCount;  // p7p,  0x01;   // # of channels
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = (byte)bzch;   // 1st channel no
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x01;   // # of parameters
            ABTtx[ipos++] = 0x00;
            ABTtx[ipos++] = 0x13;   // Work Mode
            ABTtx[ipos++] = 0x00;

            ebyte.dbldata = 1.0;
            ABTtx[ipos++] = ebyte.b1;   // 0 - Alarm Clear
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0xee;   // Tail
            ABTtx[ipos++] = 0xee;

            ABTtx[8] = (byte)(ipos - 10);  // size
            #endregion

            byte[] retbyte = new byte[ipos];
            Buffer.BlockCopy(ABTtx, 0, retbyte, 0, ipos);
            return (retbyte);
        }


        // --------------------------------------------------------------------------------
        // ABT Time Adjust
        // --------------------------------------------------------------------------------
        public double UnixTimeNow()
        {
            var timeSpan = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            double value = timeSpan.TotalMilliseconds; 
            return (value);
        }

        public void MakeABTSetTimePacket()
        {
            byte[] ABTtx = new byte[255];
            EightByte ebyte = new EightByte();
            int ipos = 0;

            // -------------------------------------
            // Header 
            // -------------------------------------
            for (int i = 0; i < 8; i++)
            {
                ABTtx[ipos++] = 0xef;
            }
            ABTtx[ipos++] = 0x00;   // size - proceed later
            ABTtx[ipos++] = 0x00;

            ABTtx[ipos++] = 0x00;   // reserved - fixed by 0
            ABTtx[ipos++] = 0x00; // ABTSerialNo;
            //ABTSerialNo += 2;

            ABTtx[ipos++] = 0x01;   // Total Packet No
            ABTtx[ipos++] = 0x01;   // Current Packet No

            #region 
            ABTtx[ipos++] = 0x01;   // CMD Mode
            ABTtx[ipos++] = 0x00;


            ebyte.dbldata = UnixTimeNow();  // get mili
            ABTtx[ipos++] = ebyte.b1;   // 0 - Alarm Clear
            ABTtx[ipos++] = ebyte.b2;
            ABTtx[ipos++] = ebyte.b3;
            ABTtx[ipos++] = ebyte.b4;
            ABTtx[ipos++] = ebyte.b5;
            ABTtx[ipos++] = ebyte.b6;
            ABTtx[ipos++] = ebyte.b7;
            ABTtx[ipos++] = ebyte.b8;

            ABTtx[ipos++] = 0xee;   // Tail
            ABTtx[ipos++] = 0xee;

            ABTtx[8] = (byte)(ipos - 10);  // size
            #endregion

            byte[] retbyte = new byte[ipos];
            Buffer.BlockCopy(ABTtx, 0, retbyte, 0, ipos);

            string msg = BitConverter.ToString(retbyte).Replace("-", " ");
            WriteLog("");
            WriteLog("  >> TimeAdjust, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", " + ebyte.dbldata.ToString("F1")+ ", " + msg);

            try
            {
                byte[] bytes = new byte[1024];

                IPAddress n_IpAddr = IPAddress.Parse(strTCPIP);
                IPEndPoint rep = new IPEndPoint(n_IpAddr, 10001);
                Socket sender = new Socket(n_IpAddr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                sender.Connect(rep);
                int sbytes = sender.Send(retbyte);
                int rbytes = sender.Receive(bytes);
                sender.Shutdown(SocketShutdown.Both);
                sender.Close();

            }
            catch (Exception ex) { }
        }


        // --------------------------------------------------------------------------------
        //
        // --------------------------------------------------------------------------------
        public void SendABTData(byte[] Data)
        {
            bool bret = true;
            // p9p
            try
            {
                if (isConnected)
                {
                    bret = SendData(Data);

                    if (!bret)
                    {
                        Debug.WriteLine("SendData Error");
                    }

                }
            }
            catch { }
        }

        // --------------------------------------------------------------------------------
        // p7p, Read Information All channel
        // --------------------------------------------------------------------------------
        //public void ReadInformationAllDataABT()
        //{
        //    if (isConnected)
        //    {

        //        MakeABTReadPacket();
        //        // byte[] reqpkt = MakeABTReadPacket();              
        //        // ABTPackets.Add(reqpkt); 
        //    }
        //}

        // --------------------------------------------------------------------------------
        // Read Information
        // --------------------------------------------------------------------------------
        //public void RequestInformationDataABT(int ch)
        //{
        //    if (isConnected)
        //    {
        //        byte[] reqpkt = MakeWritePacketABT(ABTPACKETYPE.READ, ch + 1, 0, 0, 0, 0, 0, 0);
        //        ABTPackets.Add(reqpkt);
        //    }
        //}


        // ---------------------------------------------------
        //
        // ---------------------------------------------------
        public enum DFTYPE
        {
            SECOND,
            MILISEC
        };

        //public int DiffTime(DateTime time1, DateTime time2, DFTYPE dftype)
        public double DiffTime(DateTime time1, DateTime time2, DFTYPE dftype)
        {
            TimeSpan span = time2 - time1;
            double ms = span.TotalMilliseconds;

            if (dftype == DFTYPE.SECOND)
            {
                ms = span.TotalSeconds;
            }
            return ms;
        }

        // --------------------------------------------------------------------------------
        //
        // --------------------------------------------------------------------------------        
        public string GetErrorMessage(Int64 Warn64)
        {
            string msg = "";            
            UInt32 Stat32 = 0;

            if (Warn64 == -1) return "No Connection";

            Stat32 = (UInt32)(Warn64 & 0x00000000ffffffff);
            if (Stat32 == 0) return "0(OK)";

            msg = Stat32.ToString("X");

            if ((Stat32 & 0x00000001) != 0)      { msg = msg + "(Cap over volt)"; }
            else if ((Stat32 & 0x00000002) != 0) { msg = msg + "(Cap under volt)"; }
            else if ((Stat32 & 0x00000004) != 0) { msg = msg + "(Batt relay fail)"; }
            else if ((Stat32 & 0x00000008) != 0) { msg = msg + "(Batt over volt)"; }
            else if ((Stat32 & 0x00000010) != 0) { msg = msg + "(Batt under volt)"; }
            else if ((Stat32 & 0x00000020) != 0) { msg = msg + "(Batt Over curr)"; }
            else if ((Stat32 & 0x00000040) != 0) { msg = msg + "(Batt no access)"; }
            else if ((Stat32 & 0x00000080) != 0) { msg = msg + "(Mdl over heating)"; }

            else if ((Stat32 & 0x00000100) != 0) { msg = msg + "(BUS start fail)"; }
            else if ((Stat32 & 0x00000200) != 0) { msg = msg + "(Mdl comm fail)"; }
            else if ((Stat32 & 0x00000400) != 0) { msg = msg + "(Adj machine fail)"; }
            else if ((Stat32 & 0x00000800) != 0) { msg = msg + "(Aux power fail)"; }
            else if ((Stat32 & 0x00001000) != 0) { msg = msg + "(Fan fault)"; }
            else if ((Stat32 & 0x00002000) != 0) { msg = msg + "(S-Circuit fault BUS relay)"; }
            else if ((Stat32 & 0x00004000) != 0) { msg = msg + "(O-Circuit fault BUS relay)"; }
            else if ((Stat32 & 0x00008000) != 0) { msg = msg + "(S-Circuit fault Batt relay)"; }

            else if ((Stat32 & 0x00010000) != 0) { msg = msg + "(Sys comm fail)"; }
            else if ((Stat32 & 0x00020000) != 0) { msg = msg + "(Start fail)"; }
            else if ((Stat32 & 0x00040000) != 0) { msg = msg + "(Mdl init fail)"; }
            else if ((Stat32 & 0x00080000) != 0) { msg = msg + "(Emergency shutdown)"; }
            else if ((Stat32 & 0x00100000) != 0) { msg = msg + "(Mdl config err)"; }
            else if ((Stat32 & 0x00200000) != 0) { msg = msg + "(Cap over curr)"; }
            else if ((Stat32 & 0x00400000) != 0) { msg = msg + "(Reverse curr connection)"; }
            else if ((Stat32 & 0x00800000) != 0) { msg = msg + "(Curr line open)"; }

            else if ((Stat32 & 0x01000000) != 0) { msg = msg + "(Mdl 3-phase curr unbalance)"; }
            else if ((Stat32 & 0x02000000) != 0) { msg = msg + "(UDM work mode config fail)"; }
            else if ((Stat32 & 0x04000000) != 0) { msg = msg + "(Reverse volt connection)"; }
            else if ((Stat32 & 0x08000000) != 0) { msg = msg + "(Input port over volt)"; }
            else if ((Stat32 & 0x10000000) != 0) { msg = msg + "(Input port under volt)"; }
            else if ((Stat32 & 0x20000000) != 0) { msg = msg + "(Channel abnormity)"; }
            else if ((Stat32 & 0x40000000) != 0) { msg = msg + "(ID dial code err)"; }
            else if ((Stat32 & 0x80000000) != 0) { msg = msg + "(Transformer over temp)"; }
            else { msg = "0(OK)"; }

            if (msg == "")
            {
                msg = "0(OK)";
            }
            return msg;
        }


        // ---------------------
        // perc : 1~100
        // ---------------------
        private bool CMP_Values(double v1, double v2, double Perc)
        {
            bool cmpres = false;
            double min, max, p1val, p2val;

            if (Perc < 1) Perc = 1;
            if (Perc > 100) Perc = 100;

            if (v1 >= v2) { p1val = v1; p2val = v2; }
            else { p1val = v2; p2val = v1; }

            min = p1val * (Perc / 100);
            max = p1val + (p1val - min);
            if (min <= p2val && p2val <= max) cmpres = true;

            return (cmpres);
        }


        // ---
        //
        // --
        public void ClearStatusFlag(int chidx)
        {
            m_ABTResCheckingStatus[chidx] = 0;
            //m_ABTstabledCounter[chidx] = 0;  // ghbaik
        }

        // ------------------------------------
        // bid : board id
        // chnum : ch no in board
        // ------------------------------------
        public bool GetChannelConnectivity(int chnum)
        {
            bool bret = false;
            if (chnum >= 0)
            {
                //int bzch = GetChInBoard(chnum);
                if (isConnected)
                {
                    if (m_ChStatusList[chnum].Current_V >  0.1)
                    {
                        bret = true;
                    }
                }
            }
            return bret;
        }

        // --------------------------------------------------------------------------------
        //
        // --------------------------------------------------------------------------------        
        public void ReceiveSocABTData()
        {
            //int len;
            int ch = 1;

            int ch_count = 1;
            int chStatus; // p8p
            int szcount = 0;

            ABTProTocolType rcv_mode = ABTProTocolType.NOT_DEFINED;
            double rcvVoltage, rcvCurrent, rcvPower, RefCurrent, RefVoltage, RefPowerCPCV, RefValue = 0;
            double CutoffCurrent = 0, CutOffPower = 0,  CutoffVoltageUP = 0, CutoffVoltageLO = 0, CutoffAh = 0, CutoffWh = 0, CutoffdV = 0;            
            double CutoffDODAh = 0; // ghbaik

            TwoByte tbe = new TwoByte();
            FourByte fbt = new FourByte();
            EightByte eby = new EightByte();

            DateTime CurrentTime;
            TimeSpan TS = new TimeSpan(0, 0, 0, 0, 0);

            CuTOFFStatus CO_Status = CuTOFFStatus.NONE;
            byte Time_CutOff = 0;
            byte No_Current = 0;

            int base_addr = 22;
            int stcode = 0;
            byte rvSerial = 0;

            if (RxDone != true) return;
            if (rxlen < 22) return;

            byte[] Data = new byte[rxlen];

            // Buffer.BlockCopy(rxbuff, 0, Data, 0, Data.Length);
            Buffer.BlockCopy(rxData, 0, Data, 0, Data.Length);
            
            // p9p
            RxDone = false;
            rxlen = 0;


            


            m_ABTtotalPackets = Data[12];       // Total Packets number
            m_ABTcurrentPacket = Data[13];      // Current Packet number

            szcount = (int)Data[8] + (int)Data[9] * 256;
            if ((Data[0] == 0xef) && (Data[1] == 0xef) && (Data[2] == 0xef) && (Data[3] == 0xef) && (Data[4] == 0xef) && (Data[5] == 0xef) && (Data[6] == 0xef) && (Data[7] == 0xef) && (szcount == (Data.Length - 10)))
            {
                rcv_mode = ABTProTocolType.NOT_DEFINED;

                if (Data[14] == 0x01 && Data[15] == 0x30) rcv_mode = ABTProTocolType.ParamSettingResponse_0x3001;   // Response - ACK/NACK (Parameter Setting)
                if (Data[14] == 0x12 && Data[15] == 0x30) rcv_mode = ABTProTocolType.ReadInformation_0x3012;  // Read information

                if (Data[14] == 0x11 && Data[15] == 0x30) rcv_mode = ABTProTocolType.ReadDCModule_0x3011;  // Read DC Module
                if (Data[14] == 0x14 && Data[15] == 0x30) rcv_mode = ABTProTocolType.ReadDCChParam_0x3014;  // Read DC Channel Parameter
                if (Data[14] == 0x18 && Data[15] == 0x30) rcv_mode = ABTProTocolType.GetChConfig_0x3018;  // Get Channel Configuration
                if (Data[14] == 0x20 && Data[15] == 0x30) rcv_mode = ABTProTocolType.ReadVerInfo_0x3020;  // Read Version Information

                // --------------------
                //
                // --------------------
                string msg = "";

                string rmsg = BitConverter.ToString(Data).Replace("-", " ");
                // WriteLog("  >> R, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", " + rmsg);


                if (rcv_mode == ABTProTocolType.NOT_DEFINED) return;

                //m_ABT_respcount = 0;
                switch (rcv_mode)
                {
                    case ABTProTocolType.ReadInformation_0x3012:
                        #region Read DC Channel Information

                        rvSerial = Data[11];

                        tbe.b1 = Data[20]; tbe.b2 = Data[21];
                        ch_count = (int)tbe.s16data;

                        base_addr = 22;
                        stcode = 0;

                        // -------------------
                        // ghbaik
                        // -------------------
                        fbt.b1 = Data[16]; fbt.b2 = Data[17]; fbt.b3 = Data[18]; fbt.b4 = Data[19];
                        stcode = fbt.s32data;

                        // --------------------------------------------------
                        // #############################################################
                        // 통신으로 읽은 채널 갯수만큼 돌릴것
                        // #############################################################
                        // ---------------------------------------------------
                        ABT.eNUM_CutOFF_Type cotype = ABT.eNUM_CutOFF_Type.NONE;

                        SemiStepType stepType = SemiStepType.NA; // 0 : None, 1:Charge, 2:discharge

                        //bool ck_NoCurrent = false;
                        bool CheckCutOff = false;                        
                        //int onoffline = 0;

                        for (int iloop = 0; iloop < ch_count; iloop++)
                        {
                            tbe.b1 = Data[base_addr]; tbe.b2 = Data[base_addr + 1];

                            ch = (int)Data[base_addr] - 1;
                            if (ch < 0) ch = 0;

                            // -------------------
                            // ghbaik
                            // -------------------
                            //fbt.b1 = Data[base_addr + 2]; fbt.b2 = Data[base_addr + 3]; fbt.b3 = Data[base_addr + 4]; fbt.b4 = Data[base_addr + 5];
                            //onoffline = fbt.s32data;
                            //if (onoffline == 1) m_ChStatusList[iloop].isonline = false;
                            //else m_ChStatusList[iloop].isonline = true;

                            // --------------------------------
                            // p8p
                            // --------------------------------
                            tbe.b1 = Data[base_addr + 6]; tbe.b2 = Data[base_addr + 7];
                            chStatus = (int)Data[base_addr + 6];

                            
                            eby.b1 = Data[base_addr + 8]; eby.b2 = Data[base_addr + 9]; eby.b3 = Data[base_addr + 10]; eby.b4 = Data[base_addr + 11];
                            eby.b5 = Data[base_addr + 12]; eby.b6 = Data[base_addr + 13]; eby.b7 = Data[base_addr + 14]; eby.b8 = Data[base_addr + 15];
                            rcvVoltage = eby.dbldata; //* 0.02;

                            eby.b1 = Data[base_addr + 16]; eby.b2 = Data[base_addr + 17]; eby.b3 = Data[base_addr + 18]; eby.b4 = Data[base_addr + 19];
                            eby.b5 = Data[base_addr + 20]; eby.b6 = Data[base_addr + 21]; eby.b7 = Data[base_addr + 22]; eby.b8 = Data[base_addr + 23];
                            rcvCurrent = eby.dbldata; // * 0.02;
                            // --------------------------------------------------------------
                            // 
                            // --------------------------------------------------------------
                            if (Math.Abs(rcvCurrent) < 0.01) rcvCurrent = 0;

                            // --------------------------------------------------------------
                            // ghbaik
                            // --------------------------------------------------------------
                            //m_hmilcheck[iloop].oSec_Counter = 0;  // 1Sec응답 체크 Flag 초기화

                            // --------------
                            // Current 처리
                            // --------------
                            m_ChStatusList[iloop].Current_V = rcvVoltage;
                            if (m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Rest || m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.OCV)
                            {
                                if (Math.Abs(rcvCurrent) < 0.09) rcvCurrent = 0;
                            }
                            //if (m_hmilcheck[iloop].GetRespons == CoMMAndSTatus.NOT_SENT || m_hmilcheck[iloop].GetRespons == CoMMAndSTatus.GET_RESPONSE)
                            //{
                            m_ChStatusList[iloop].Current_I = rcvCurrent;
                            //


                            // --------------------------------------------------------------
                            // 평균값 계산
                            // ---------------------------------------------------------------
                            m_ChStatusList[iloop].avg_count++;
                            m_ChStatusList[iloop].Avg_V = m_ChStatusList[iloop].AvgFilter(1, rcvVoltage);
                            m_ChStatusList[iloop].Avg_I = m_ChStatusList[iloop].AvgFilter(2, Math.Abs(rcvCurrent));


                            // --------------------------------------------------------------
                            //
                            // ---------------------------------------------------------------
                            CurrentTime = DateTime.Now;
                            double tgap = DiffTime(m_ChStatusList[iloop].EndTime, CurrentTime, DFTYPE.MILISEC);
                            m_ChStatusList[iloop].Current_Q += Math.Abs(rcvCurrent * (tgap / 1000.0) / 3600.0);                            
                            m_ChStatusList[iloop].Current_E += Math.Abs(rcvVoltage * rcvCurrent * (tgap / 1000.0) / 3600.0);  // p3p

                            // ----------------------
                            // ghbaik
                            // ----------------------
                            m_ChStatusList[iloop].CurStep_Q += Math.Abs(rcvCurrent * (tgap / 1000.0) / 3600.0);
                            m_ChStatusList[iloop].CurStep_E += Math.Abs(rcvVoltage * rcvCurrent * (tgap / 1000.0) / 3600.0);  // p3p

                            // ----------------------
                            // Step내의 용량
                            // ----------------------
                            rcvPower = (rcvVoltage * rcvCurrent);
                            m_ChStatusList[iloop].Current_P = rcvPower; 


                            // ghbaik
                            if (m_ChStatusList[iloop].m_step.steptype ==  cls_stepInfo.enumStepType.Charge) // || m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.UDDS_CHARGE)
                            {
                                m_ChStatusList[iloop].CurrentCha_Q += Math.Abs((rcvCurrent * (tgap / 1000.0) / 3600.0));
                                m_ChStatusList[iloop].CurrentCha_E += Math.Abs(rcvVoltage * rcvCurrent * (tgap / 1000.0) / 3600.0);  // p3p
                            }
                            if (m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Discharge) // || m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.UDDS_DISCHARGE)
                            {
                                m_ChStatusList[iloop].CurrentDisch_Q += Math.Abs(rcvCurrent * (tgap / 1000.0) / 3600.0);
                                m_ChStatusList[iloop].CurrentDischa_E += Math.Abs(rcvVoltage * rcvCurrent * (tgap / 1000.0) / 3600.0);  // p3p
                            }

                            //if (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.REST ||
                            //    m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.OCV )
                            //{
                            //    m_ChStatusList[iloop].Current_Q = 0;
                            //    m_ChStatusList[iloop].CurStep_E = 0;
                            //    m_ChStatusList[iloop].CurrentCha_Q = 0;
                            //    m_ChStatusList[iloop].CurrentCha_E = 0;
                            //    m_ChStatusList[iloop].CurrentDisch_Q = 0;
                            //    m_ChStatusList[iloop].CurrentDischa_E = 0;
                            //}
                            m_ChStatusList[iloop].EndTime = CurrentTime;

                            // ----------------------------------------------------
                            // 알람 발생하면, 0x3011 모듈정보 읽어 알람코드 확인한다.
                            // m_ModuleInfoList[] array 구성하면 1sec timer에서 
                            // 자동으로 읽어 확인한다. (t003_1sec 참조)
                            // ----------------------------------------------------                            
                            if (chStatus > 6)
                            {
                                Debug.WriteLine("ResCode = " + chStatus.ToString());
                            }

                            // -
                            //
                            // -
                            if (rcvCurrent != 0 && forCurrentMatchUp[iloop] != 0)
                            {
                                double dratioo = Math.Abs(forCurrentMatchUp[iloop] / rcvCurrent);
                                if (dratioo > 1)
                                {
                                    dratioo = Math.Abs(rcvCurrent / forCurrentMatchUp[iloop]);
                                }
                                if (dratioo > 0.98)
                                {
                                    bool makeup = false;
                                    if (m_ChStatusList[iloop].m_STepStatus == STEP_STATUS.MATCH_UP)
                                    {
                                        m_ChStatusList[iloop].m_STepStatus = STEP_STATUS.WHATEVER;
                                        makeup = true;
                                    }

                                    forCurrentMatchUp[iloop] = 0;
                                    OnWriteRegLog?.Invoke(ChannelStartIndex + iloop, makeup);
                                }
                            }


                            // -
                            //
                            // -
                            if (chStatus == (int)(ABT.e_CyclerChStatusType.ALARM))
                            {
                                
                                if (m_ChStatusList[iloop].AlarmSet == 0)
                                {
                                    // m_ChStatusList[iloop].AlarmSet = 1;                              
                                    try
                                    {
                                        if (m_ModuleList != null)
                                        {
                                            if (m_ModuleList.GetLength(0) > iloop)
                                            {
                                                m_ModuleInfoList = new Int16[m_ModuleList.GetLength(1)];
                                                for (int m2loop = 0; m2loop < m_ModuleInfoList.Length; m2loop++)
                                                {
                                                    m_ModuleInfoList[m2loop] = m_ModuleList[iloop, m2loop];
                                                }

                                                MakeABTDeviceInfoPacket(cls_devCyclerABT.ABTProTocolType.ReadDCModule_0x3011, 0, m_ModuleInfoList);
                                            }
                                        }
                                    }
                                    catch { }

                                    m_ChStatusList[iloop].AlarmCode |= (int)ABT.Mainframe.TypeOfSafetyViolation.ETC;
                                    OnAlarm?.Invoke(ChannelStartIndex + iloop);
                                }
                            }
                            else
                            {
                                // -------------------------------------------------------------
                                // ghbaik
                                // -------------------------------------------------------------
                                // 패턴일때는 종료조건을 다른곳에서 결정한다.
                                // -------------------------------------------------------------                                
                                // m_ChStatusList[iloop].AlarmSet = 0;
                                m_ChStatusList[iloop].AlarmCode &= ~((int)ABT.Mainframe.TypeOfSafetyViolation.ETC);

                                //----------------------------------------------------------------
                                //Chamber Temperature
                                //----------------------------------------------------------------
                                if (m_ChStatusList[iloop].m_step.steptype > cls_stepInfo.enumStepType.STANDBY && 
                                    m_ChStatusList[iloop].m_step.steptype < cls_stepInfo.enumStepType.WORK_END && m_ChStatusList[iloop].m_step.Chamber_Enable)
                                {
                                    if (m_ChStatusList[iloop].m_step.Chamber_MaintainUse)
                                    {
                                        if ((Math.Abs(m_ChStatusList[iloop].m_step.Chamber_SP - m_frmMain.mPV_Limit) < 0.1) ||  // m_ChStatusList[iloop].m_step.Chamber_PV) < 0.1) ||
                                            (m_ChStatusList[iloop].OGTime_Step.Minutes >= 240))
                                        {
                                            // -
                                            // 이곳 재방문 금지

                                            m_ChStatusList[iloop].m_step.Chamber_Enable = false;
                                            m_ChStatusList[iloop].m_step.Chamber_MaintainUse = false;

                                            m_ChStatusList[iloop].m_ChamberWarming = false;                                            
                                            OnChamberReady?.Invoke(ChannelStartIndex + iloop);                                            
                                        }
                                    }
                                }

                                if ((m_ChStatusList[iloop].isPaused == false) &&
                                    (m_ChStatusList[iloop].m_step.steptype > cls_stepInfo.enumStepType.CYCLE_END) && 
                                    (m_ChStatusList[iloop].m_step.steptype < cls_stepInfo.enumStepType.WORK_END))
                                {
                                    CutoffVoltageUP = m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_V_Upper; // / 1000.0f;
                                    CutoffVoltageLO = m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_V_Lower; // / 1000.0f;

                                    if (CutoffVoltageUP < 0) CutoffVoltageUP = 0;  // ghbaik
                                    if (CutoffVoltageLO < 0) CutoffVoltageLO = 0;  // ghbaik

                                    CutoffCurrent = (double)m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_I; // / 1000.0f;
                                    CutOffPower = (double)m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_P; // / 1000.0f;
                                    CutoffAh = (double)m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Q; // / 1000.0f;
                                    CutoffWh = (double)m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_E; // / 1000.0f;
                                    CutoffdV = (double)m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_dV; // / 1000.0f;

                                    // ghbaik
                                    CutoffDODAh = (double)m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_E_Value; // CutOff_Percent_Q; // / 1000.0f;

                                    RefVoltage = (double)m_ChStatusList[iloop].m_step.operaCondition.fltVolt; // / 1000.0f;
                                    RefCurrent = (double)m_ChStatusList[iloop].m_step.operaCondition.fltCurrent; // / 1000.0f;

                                    RefPowerCPCV = RefCurrent;  // CPCV
                                    RefValue = (double)m_ChStatusList[iloop].m_step.operaCondition.fltValue; // RefVoltage;  // CP, CR

                                    //Debug.WriteLine("VUP=" + CutoffVoltageUP.ToString("F3") + ", VLO=" + CutoffVoltageLO.ToString("F3") +
                                    //    ", CutOff_C=" + CutoffCurrent.ToString("F3") + ", CutoffDODAh=" + CutoffDODAh.ToString("F3") +
                                    //    ", RefV=" + RefVoltage.ToString("F3") + ", RefC=" + RefCurrent.ToString("F3") + ", RefValue=" + RefValue.ToString("F3") + 
                                    //    ", RcvV=" + rcvPower.ToString("F3") + ", RcvC=" + rcvCurrent.ToString("F3") + ", CurQ=" + m_ChStatusList[iloop].CurStep_Q.ToString("F3")) ;

                                    if (m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Discharge)
                                    {
                                        // Discharge일 경우 -1을 곱해 처리한다.
                                        if (RefCurrent > 0) { RefCurrent *= (-1.0); }

                                        // for CP, CR, CPCV
                                        if (RefValue > 0) { RefValue *= (-1.0); }

                                        // for CP, CR, CPCV
                                        if (RefPowerCPCV > 0) { RefPowerCPCV *= (-1.0); }

                                        // 방전시에는 CutOff Current도 -로 체크
                                        if (CutoffCurrent > 0) CutoffCurrent *= (-1.0);
                                    }


                                    // ------------------------------------------------------
                                    // CC/CV 모드에서 Cut-Off 전류를 설정하지 않았을 경우
                                    // 0까지 내려가지 않도록.. 
                                    // Sign(부호) 가져감????? 확인할것.
                                    // ------------------------------------------------------                                  
                                    if (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CCCV && CutoffCurrent == 0)
                                    {
                                        CutoffCurrent = RefCurrent * 0.05;
                                    }

                                    if (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CP && CutoffCurrent == 0)
                                    {
                                        // I = P/V
                                        CutoffCurrent = (RefPowerCPCV / RefVoltage) * 0.05;
                                    }


                                    #region SAFETY
                                    // -------------------------------
                                    // 채널별 Safety 체크
                                    // -------------------------------
                                    stepType = SemiStepType.NA; // 0 : None, 1:Charge, 2:discharge
                                    CheckCutOff = false;
                                    if (m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Charge || m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Discharge ||
                                        m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Pattern ||
                                        m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Rest || m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.OCV)
                                    {
                                        CheckCutOff = true;

                                        if (m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Charge)
                                        {
                                            stepType = SemiStepType.CHARGE;
                                        }
                                        else if (m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Discharge)
                                        {
                                            stepType = SemiStepType.DISCHARGE;
                                        }
                                    }
                                    #endregion

                                    

                                    double m_runsteptime = 0, m_cutofftime = 0;
                                    CurrentTime = DateTime.Now;
                                    // --------------------------------------------------------------------
                                    // Cut-off 조건 검사
                                    // --------------------------------------------------------------------
                                    #region Cut-Off Checking
                                    if (CheckCutOff && (m_ABTResCheckingStatus[iloop] == 1))
                                    {
                                        CO_Status = CuTOFFStatus.NONE;  // CutOff 조건에 따른 로그 및 분기를 위해 사용.
                                        Time_CutOff = 0;  // 타임 Cut-Off 아닌 스텝들 2초 대기 위해
                                        No_Current = 0;

                                        // ----------------------------------------------------------------
                                        // Time
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time_Enabled)
                                        {
                                            //m_runsteptime = DiffTime(m_ChStatusList[iloop].StepTime, CurrentTime, DFTYPE.MILISEC);  // + m_ChStatusList[iloop].OGTime_Step.TotalMilliseconds ;
                                            m_runsteptime = m_ChStatusList[iloop].OGTime_Step.TotalMilliseconds;
                                            m_cutofftime = (double)m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time - 10;  // msec

                                            //if ((m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time != 0) && 
                                            //    (DiffTime(m_ChStatusList[iloop].m_step.starttime, CurrentTime, DFTYPE.MILISEC) >= (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time - 10)))
                                            if ((m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time != 0) && (m_runsteptime >= m_cutofftime))
                                            {
                                                CO_Status |= CuTOFFStatus.TIME;
                                                Time_CutOff = 1;
                                            }
                                        }
                                        else
                                        {
                                            // -----------------------
                                            // 3초 대기
                                            // -----------------------
                                            // if (DiffTime(m_ChStatusList[iloop].m_step.starttime, CurrentTime, DFTYPE.MILISEC) >= 1990)
                                            if (DiffTime(m_ChStatusList[iloop].StepTime, CurrentTime, DFTYPE.MILISEC) >= 1990)
                                            {
                                                Time_CutOff = 1;
                                            }
                                        }


                                        // -
                                        // COMPLETE 스텝은 몸은 다음 스텝에 걸쳐 있으나, 정보는 이전스텝의 정보를 사용해야 하므로
                                        // -
                                        //if (Time_CutOff == 1)
                                        //{
                                        //    if (m_ChStatusList[iloop].m_prev_steptype == cls_stepInfo.enumStepType.STANDBY)
                                        //    {
                                        //        m_ChStatusList[iloop].m_prev_steptype = m_ChStatusList[iloop].m_step.steptype;
                                        //        m_ChStatusList[iloop].m_prev_stepmode = m_ChStatusList[iloop].m_step.stepmode;
                                        //    }
                                        //}


                                        // ----------------------------------------------------------------
                                        // Voltage
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_V_Enabled)
                                        {
                                            if (((CutoffVoltageUP != 0) && (rcvVoltage >= CutoffVoltageUP)) || 
                                                ((CutoffVoltageLO != 0) && (rcvVoltage <= CutoffVoltageLO)))
                                            {
                                                CO_Status |= CuTOFFStatus.VOLTAGE;
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // Current
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_I_Enabled)
                                        {
                                            if ( (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CC) ||
                                                 (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CP) ||
                                                 (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CR))
                                            {
                                                if (((stepType == SemiStepType.CHARGE) && (rcvCurrent <= CutoffCurrent)) ||     // + current
                                                    ((stepType == SemiStepType.DISCHARGE) && (rcvCurrent >= CutoffCurrent)) )   // - current
                                                {
                                                    CO_Status |= CuTOFFStatus.CURRENT;
                                                }
                                            }
                                            else                                            
                                            if ((m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CV) ||
                                                (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CCCV))
                                            {
                                                if (((stepType == SemiStepType.CHARGE) && (rcvCurrent > 0) && (rcvCurrent <= CutoffCurrent)) ||     // + current (ex, 30 --> 3A)
                                                    ((stepType == SemiStepType.DISCHARGE) && (rcvCurrent < 0) && (rcvCurrent >= CutoffCurrent)))    // - current (ex, -30 --> -3A)
                                                //  if (rcvCurrent <= CutoffCurrent)     // + current (ex, 30 --> 3A)
                                                {
                                                    CO_Status |= CuTOFFStatus.CURRENT;
                                                }
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // dtVoltage
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_dV_Enabled)
                                        {
                                            if ((CutoffdV != 0) && (Math.Abs(m_ChStatusList[iloop].Current_V - m_ChStatusList[iloop].StartVolt) >= CutoffdV))
                                            {
                                                CO_Status |= CuTOFFStatus.dtVOLTAGE;
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // DOD
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Percent_Q_Enabled)
                                        {
                                            if ((CutoffDODAh != 0) && (Math.Abs(m_ChStatusList[iloop].CurStep_Q) >= CutoffDODAh))
                                            {
                                                CO_Status |= CuTOFFStatus.DOD;
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // Power
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_P_Enabled)
                                        {
                                            if ((CutOffPower != 0) && (Math.Abs(m_ChStatusList[iloop].Current_P) >= CutOffPower))
                                            {
                                                CO_Status |= CuTOFFStatus.POWER;
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // Capacity
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Q_Enabled)
                                        {
                                            if ((CutoffAh != 0) && (Math.Abs(m_ChStatusList[iloop].CurStep_Q) >= CutoffAh))
                                            {
                                                CO_Status |= CuTOFFStatus.CAPACITY;
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // Watthour
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_E_Enabled)
                                        {
                                            if ((CutoffWh != 0) && (Math.Abs(m_ChStatusList[iloop].CurStep_E) >= CutoffWh))
                                            {
                                                CO_Status |= CuTOFFStatus.WATTHOUR;
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // CV Time
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_CV_Time_Enabled)
                                        {
                                            if (m_ChStatusList[iloop].isCVModeStarted)
                                            {
                                                if ((m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_CV_Time != 0) &&
                                                    (DiffTime(m_ChStatusList[iloop].CV_Starttime, CurrentTime, DFTYPE.MILISEC) >= (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_CV_Time - 10)))
                                                {
                                                    CO_Status |= CuTOFFStatus.CVTime;
                                                }
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // CPCV_CP
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CP)
                                        {
                                            if ((RefPowerCPCV != 0) && (RefValue != 0) &&
                                               (((stepType == SemiStepType.CHARGE)    && (rcvVoltage >= (RefVoltage * 0.97)))   || 
                                                ((stepType == SemiStepType.DISCHARGE) && (rcvVoltage <= (RefVoltage * 1.03)))))
                                            {
                                                CO_Status |= CuTOFFStatus.CPCV_CP;                                                
                                            }
                                        }


                                        // ----------------------------------------------------------------
                                        // CPCV_CV
                                        // ----------------------------------------------------------------
                                        if (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CV)
                                        {
                                            if ((RefPowerCPCV != 0) && (RefValue != 0) &&
                                               (((stepType == SemiStepType.CHARGE) && (rcvCurrent <= CutoffCurrent)) ||
                                                ((stepType == SemiStepType.DISCHARGE) && (rcvCurrent >= CutoffCurrent))) )
                                            {
                                                CO_Status |= CuTOFFStatus.CPCV_CV;
                                            }
                                        }

                                        

                                        // ----------------------------------------------------------------
                                        // NO Current Checking
                                        // ----------------------------------------------------------------
                                        No_Current = 0;
                                        if (stepType != SemiStepType.NA)
                                        {
                                            if (rcvCurrent == 0)
                                            {
                                                No_Current = 1;
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // CV Time
                                        // ----------------------------------------------------------------
                                        if (!m_ChStatusList[iloop].isCVModeStarted) 
                                        {
                                            if ((m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CV)  ||
                                                (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CCCV) ||
                                                (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CP) ||
                                                (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CV) )
                                            {
                                                if (CMP_Values(RefVoltage, rcvVoltage, 99.9))
                                                {
                                                    m_ChStatusList[iloop].isCVModeStarted = true;
                                                    m_ChStatusList[iloop].CV_Starttime = DateTime.Now;
                                                }
                                            }
                                        }

                                        // ----------------------------------------------------------------
                                        // Cut-Off Checking
                                        // ----------------------------------------------------------------
                                        if ((Time_CutOff == 1) && ((CO_Status > CuTOFFStatus.NONE) || No_Current == 1))
                                        // if ( ((Time_CutOff == 1) && ((CO_Status > CuTOFFStatus.NONE) || No_Current == 1)) || ((CO_Status & CuTOFFStatus.VOLTAGE) == CuTOFFStatus.VOLTAGE) )
                                        {
                                            bool isCPCV = false;
                                            cotype = ABT.eNUM_CutOFF_Type.NONE;

                                            if (m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Pattern)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.TIME;
                                                WriteLog("  >> PTN :: Ct_V_UP_UDDS," + CutoffVoltageUP.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                            }

                                            if ((CO_Status & CuTOFFStatus.TIME) == CuTOFFStatus.TIME)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.TIME;
                                                WriteLog("  >> Cut Time," + m_runsteptime.ToString() + ", " + m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time);
                                            }

                                            if ((CO_Status & CuTOFFStatus.CVTime) == CuTOFFStatus.CVTime)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.TIME;
                                                WriteLog("  >> Cut Time," + DiffTime(m_ChStatusList[iloop].CV_Starttime, CurrentTime, DFTYPE.MILISEC).ToString() + ", " + m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_CV_Time);
                                            }

                                            if ((CO_Status & CuTOFFStatus.VOLTAGE) == CuTOFFStatus.VOLTAGE)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.VOLTAGE;
                                                WriteLog("  >> Ct_V_UP_UDDS," + CutoffVoltageUP.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                                WriteLog("  >> Ct_V_LO_UDDS," + CutoffVoltageLO.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                            }

                                            if ((CO_Status & CuTOFFStatus.CURRENT) == CuTOFFStatus.CURRENT)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.CURRENT;
                                                WriteLog("  >> [CV] Cut_C," + CutoffCurrent.ToString("F3") + ", Rf_V, " + RefVoltage.ToString("F3") + ", Rv_C" + rcvCurrent.ToString("F3"));
                                            }

                                            if ((CO_Status & CuTOFFStatus.CPCV_CP) == CuTOFFStatus.CPCV_CP)
                                            {
                                                isCPCV = true;
                                                m_ChStatusList[iloop].m_step.stepmode = cls_stepInfo.enumStepMode.CPCV_CV;

                                                WriteLog("  >> [CP_CPCV] Ct_V_UP_UDDS," + CutoffVoltageUP.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                                WriteLog("  >> [CP_CPCV] Ct_V_LO_UDDS," + CutoffVoltageLO.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                            }

                                            if ((CO_Status & CuTOFFStatus.CPCV_CV) == CuTOFFStatus.CPCV_CV)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.CURRENT;
                                                WriteLog("  >> Cut_C," + CutoffCurrent.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3") + ", Rv_C" + rcvCurrent.ToString("F3"));
                                            }


                                            if((CO_Status & CuTOFFStatus.CAPACITY) == CuTOFFStatus.CAPACITY)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.CAPACITY;
                                                WriteLog("  >> Cut Q," + (Math.Abs(m_ChStatusList[iloop].CurStep_Q).ToString("F3") + ", " + CutoffAh.ToString("F3")));
                                            }

                                            if ((CO_Status & CuTOFFStatus.WATTHOUR) == CuTOFFStatus.WATTHOUR)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.ENERGY;
                                                WriteLog("  >> Cut E," + (Math.Abs(m_ChStatusList[iloop].CurStep_E).ToString("F3") + ", " + CutoffWh.ToString("F3")));
                                            }

                                            if ((CO_Status & CuTOFFStatus.dtVOLTAGE) == CuTOFFStatus.dtVOLTAGE)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.deltaVoltage;
                                                WriteLog("  >> Cut dV," + (Math.Abs(m_ChStatusList[iloop].Current_V - m_ChStatusList[iloop].StartVolt).ToString("F3") + ", " + CutoffdV.ToString("F3")));
                                            }

                                            if ((CO_Status & CuTOFFStatus.POWER) == CuTOFFStatus.POWER)
                                            {
                                                cotype = ABT.eNUM_CutOFF_Type.POWER;
                                                WriteLog("  >> Cut W," + (Math.Abs(m_ChStatusList[iloop].Current_P).ToString("F3") + ", " + CutOffPower.ToString("F3")));
                                            }

                                            WriteLog("  >> CurQ," + m_ChStatusList[iloop].CurStep_Q.ToString("F3") + ", CurE," + m_ChStatusList[iloop].CurStep_E.ToString("F3"));
                                            WriteLog("  St End, #" + (iloop).ToString() + ", " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", " + cotype.ToString());

                                            m_ABTResCheckingStatus[iloop] = 0;

                                            // ---------------------------------
                                            // Step End Event
                                            // ---------------------------------
                                            OnStepEnd?.Invoke(ChannelStartIndex + iloop, cotype, m_ChStatusList[iloop].CurStep_Q, m_ChStatusList[iloop].CurStep_E, isCPCV);
                                        }
                                    }

                                    #region Cutoff checking code backup
                                    //if ( CheckCutOff && m_ABTstatus[iloop] && (m_ABTstabled[iloop] > 8) &&
                                    //( (
                                    //    (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time != 0) && 
                                    //    ((DiffTime(m_ChStatusList[iloop].m_step.starttime, CurrentTime, DFTYPE.MILISEC)) >= (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time-10))
                                    //    ) ||  // Time

                                    //    (
                                    //    ((CutoffVoltageUP != 0) && (RefCurrent >= 0) && (rcvVoltage >= CutoffVoltageUP)) ||
                                    //    ((CutoffVoltageLO != 0) && (RefCurrent <= 0) && (rcvVoltage <= CutoffVoltageLO))
                                    //    ) ||  // V

                                    //    //(
                                    //    //((RefCurrent > 0) && (rcvCurrent >= RefCurrent)) ||
                                    //    //((RefCurrent < 0) && (rcvCurrent <= RefCurrent)) 
                                    //    //) ||  // I

                                    //    (
                                    //    (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CV) && (RefVoltage != 0) && CMP_Values(RefVoltage, rcvVoltage, 95) &&  
                                    //    (((CutoffCurrent > 0) && (rcvCurrent <= CutoffCurrent)) || ((CutoffCurrent < 0) && (rcvCurrent >= CutoffCurrent)) )  
                                    //    ) ||  // CV

                                    //    (
                                    //    (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CCCV) && (RefCurrent != 0) && (rcvCurrent != 0) && (((RefCurrent > 0) && (rcvCurrent <= CutoffCurrent)) || ((RefCurrent < 0) && (rcvCurrent >= CutoffCurrent)) )
                                    //    ) ||  // CCCV

                                    //    (
                                    //        (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CP) && 
                                    //        (RefPowerCPCV != 0) && (RefValue != 0) && 
                                    //        ( ((stepType == SemiStepType.CHARGE) && (rcvVoltage >= RefVoltage)) || ((stepType == SemiStepType.DISCHARGE) && (rcvVoltage <= RefVoltage)) )
                                    //    ) ||  // CPCV_CP

                                    //    (
                                    //    (m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CV) && 
                                    //    (RefPowerCPCV != 0) && (rcvCurrent != 0) && (((RefPowerCPCV > 0) && (rcvCurrent <= CutoffCurrent)) || ((RefPowerCPCV < 0) && (rcvCurrent >= CutoffCurrent)))
                                    //    ) ||  // CPCV_CV

                                    //    ((CutoffAh != 0) && (Math.Abs(m_ChStatusList[iloop].CurStep_Q) >= CutoffAh)) || // Ah
                                    //    ((CutoffWh != 0) && (Math.Abs(m_ChStatusList[iloop].CurStep_E) >= CutoffWh)) || // Wh
                                    //    ((CutoffDODAh != 0) && (Math.Abs(m_ChStatusList[iloop].CurStep_Q) >= CutoffDODAh)) ||  // DOD
                                    //    ((CutoffdV != 0) && (Math.Abs(m_ChStatusList[iloop].Current_V - m_ChStatusList[iloop].StartVolt) >= CutoffdV))  // dV
                                    //) )                                    
                                    //{
                                    //    // -----------------------------------------------------------------------
                                    //    // CUT OFF Condition is TRUE
                                    //    // -----------------------------------------------------------------------
                                    //    // Rest OR Standby
                                    //    // #######################################################################
                                    //    // Cycler외에 다른 장비의 Step 또는 중지, 또는 Cycle End 시에 Rest로 돌릴것.
                                    //    // #######################################################################
                                    //    // Step End
                                    //    // -----------------------------------------------------------------------

                                    //    bool isCPCV = false;
                                    //    if (m_ChStatusList[iloop].m_step.steptype == cls_stepInfo.enumStepType.Pattern)
                                    //    {
                                    //        WriteLog("  >> PTN :: Ct_V_UP_UDDS," + CutoffVoltageUP.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                    //    }

                                    //    if ( ((CutoffVoltageUP != 0) && (RefCurrent >= 0) && (rcvVoltage >= CutoffVoltageUP)) || 
                                    //         ((CutoffVoltageLO != 0) && (RefCurrent <= 0) && (rcvVoltage <= CutoffVoltageLO))  )
                                    //    {                                            
                                    //        cotype = ABT.eNUM_CutOFF_Type.VOLTAGE;
                                    //        WriteLog("  >> Ct_V_UP_UDDS," + CutoffVoltageUP.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                    //        WriteLog("  >> Ct_V_LO_UDDS," + CutoffVoltageLO.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                    //    }

                                    //    //WriteLog("St End, #" + (iloop).ToString());
                                    //    if ( (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time != 0) && 
                                    //         (DiffTime(m_ChStatusList[iloop].m_step.starttime, CurrentTime, DFTYPE.MILISEC) >= (m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time-10)) )
                                    //    {
                                    //        cotype = ABT.eNUM_CutOFF_Type.TIME;
                                    //        WriteLog("  >> Cut Time," + DiffTime(m_ChStatusList[iloop].StartTime, CurrentTime, DFTYPE.MILISEC).ToString() + ", " + m_ChStatusList[iloop].m_step.cutoffCondition.CutOff_Time);
                                    //    }


                                    //    //if ( ((RefCurrent > 0) && (rcvCurrent >= RefCurrent)) ||
                                    //    //     ((RefCurrent < 0) && (rcvCurrent <= RefCurrent)) )
                                    //    //{
                                    //    //    cotype = ABT.eNUM_CutOFF_Type.CURRENT;
                                    //    //    WriteLog("  >> Cut_C," + CutoffCurrent.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3") + ", Rv_C" + rcvCurrent.ToString("F3"));
                                    //    //}

                                    //    if ((m_ChStatusList[iloop].m_step.stepmode != cls_stepInfo.enumStepMode.CV) && (m_ChStatusList[iloop].m_step.stepmode != cls_stepInfo.enumStepMode.CCCV) && (CutoffVoltageUP != 0) && (RefCurrent > 0) && (rcvVoltage >= CutoffVoltageUP) )
                                    //    {
                                    //        cotype = ABT.eNUM_CutOFF_Type.VOLTAGE;
                                    //        WriteLog("  >> Cut_V_UP," + CutoffVoltageUP.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                    //    }
                                    //    if ((m_ChStatusList[iloop].m_step.stepmode != cls_stepInfo.enumStepMode.CV) && (m_ChStatusList[iloop].m_step.stepmode != cls_stepInfo.enumStepMode.CCCV) && (CutoffVoltageLO != 0) && (RefCurrent > 0) && (rcvVoltage >= CutoffVoltageLO))
                                    //    {
                                    //        cotype = ABT.eNUM_CutOFF_Type.VOLTAGE;
                                    //        WriteLog("  >> Cut_V_LO," + CutoffVoltageLO.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                    //    }

                                    //    // ---------------------
                                    //    //
                                    //    // ---------------------
                                    //    if ((m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CP) &&
                                    //        (RefPowerCPCV != 0) && (RefValue != 0) && (((rcvCurrent > 0) && (rcvVoltage >= RefVoltage)) || ((rcvCurrent < 0) && (rcvVoltage <= RefVoltage))) )
                                    //    {
                                    //        isCPCV = true;
                                    //        cotype = ABT.eNUM_CutOFF_Type.VOLTAGE;
                                    //        WriteLog("  >> [CPCV] Ct_V_UP_UDDS," + CutoffVoltageUP.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                    //        WriteLog("  >> [CPCV] Ct_V_LO_UDDS," + CutoffVoltageLO.ToString("F3") + ", Rv_V, " + rcvVoltage.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3"));
                                    //    }
                                    //    if ((m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CV) && 
                                    //        (CutoffCurrent != 0) && (((RefCurrent > 0) && (rcvCurrent <= CutoffCurrent)) || ((RefCurrent < 0) && (rcvCurrent >= CutoffCurrent))))
                                    //    {
                                    //        cotype = ABT.eNUM_CutOFF_Type.CURRENT;
                                    //        WriteLog("  >> Cut_C," + CutoffCurrent.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3") + ", Rv_C" + rcvCurrent.ToString("F3"));
                                    //    }
                                    //    // ---------------------
                                    //    //
                                    //    // ---------------------
                                    //    if ((m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CV) && 
                                    //        (RefVoltage != 0) && CMP_Values(RefVoltage, rcvVoltage, 95) &&
                                    //        (((CutoffCurrent > 0) && (rcvCurrent <= CutoffCurrent)) || ((CutoffCurrent < 0) && (rcvCurrent >= CutoffCurrent))))
                                    //    {
                                    //        cotype = ABT.eNUM_CutOFF_Type.CURRENT;
                                    //        WriteLog("  >> [CV] Cut_C," + CutoffCurrent.ToString("F3") + ", Rf_V, " + RefVoltage.ToString("F3") + ", Rv_C" + rcvCurrent.ToString("F3"));
                                    //    }

                                    //    if ((m_ChStatusList[iloop].m_step.stepmode == cls_stepInfo.enumStepMode.CCCV) && 
                                    //       (RefCurrent != 0) && 
                                    //       (((RefCurrent > 0) && (rcvCurrent != 0) && (rcvCurrent <= CutoffCurrent)) || ((RefCurrent < 0) && (rcvCurrent >= CutoffCurrent))))
                                    //    {
                                    //        cotype = ABT.eNUM_CutOFF_Type.VOLTAGE;
                                    //        WriteLog("  >> [XXCV] Cut_C," + CutoffCurrent.ToString("F3") + ", Rf_C, " + RefCurrent.ToString("F3") + ", Rv_C" + rcvCurrent.ToString("F3"));
                                    //    }

                                    //    if ((CutoffAh != 0) && (Math.Abs(m_ChStatusList[iloop].CurStep_Q) >= CutoffAh))
                                    //    {
                                    //        cotype = ABT.eNUM_CutOFF_Type.CAPACITY;
                                    //        WriteLog("  >> Cut Q," + (Math.Abs(m_ChStatusList[iloop].CurStep_Q).ToString("F3") + ", " + CutoffAh.ToString("F3")));
                                    //    }

                                    //    if ((CutoffWh != 0) && (Math.Abs(m_ChStatusList[iloop].CurStep_E) >= CutoffWh))
                                    //    {
                                    //        cotype = ABT.eNUM_CutOFF_Type.ENERGY;
                                    //        WriteLog("  >> Cut E," + (Math.Abs(m_ChStatusList[iloop].CurStep_E).ToString("F3") + ", " + CutoffWh.ToString("F3")));
                                    //    }

                                    //    if ((CutoffdV != 0) && (Math.Abs(m_ChStatusList[iloop].Current_V - m_ChStatusList[iloop].StartVolt) >= CutoffdV))
                                    //    {
                                    //        cotype = ABT.eNUM_CutOFF_Type.deltaVoltage;
                                    //        WriteLog("  >> Cut dV," + (Math.Abs(m_ChStatusList[iloop].Current_V - m_ChStatusList[iloop].StartVolt).ToString("F3") + ", " + CutoffdV.ToString("F3")));
                                    //    }
                                    //    WriteLog("  >> CurQ," + m_ChStatusList[iloop].CurStep_Q.ToString("F3") + ", CurE," + m_ChStatusList[iloop].CurStep_E.ToString("F3"));
                                    //    WriteLog("  St End, #" + (iloop).ToString() + ", " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", " + cotype.ToString());

                                    //    m_ABTResCheckingStatus[iloop] = 0;
                                    //    //m_ABTstabledCounter[iloop] = 0;  // ghbaik


                                    //    // ---------------------------------
                                    //    // Step End Event
                                    //    // ---------------------------------
                                    //    OnStepEnd?.Invoke(ChannelStartIndex + iloop, cotype, m_ChStatusList[iloop].CurStep_Q, m_ChStatusList[iloop].CurStep_E, isCPCV); 

                                    //}
                                    #endregion
                                    #endregion
                                }
                            }

                            base_addr = base_addr + 80;   // base_addr = base_addr + 2 + 4 + 2 + (9 * 8);
                        }

                        #endregion
                        break;

                    case ABTProTocolType.ParamSettingResponse_0x3001:
                        #region Parameter Setting Response
                        //if (m_hmilcheck == null) break;

                        //rvSerial = Data[11];
                        //for (int iloop = 0; iloop < m_hmilcheck.Length; iloop++)
                        //{
                        //    if (m_hmilcheck[iloop].LastSent == rvSerial)
                        //    {
                        //        WriteLog("  >> R, " + m_hmilcheck[iloop].hMili_Counter.ToString() + ", " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", " + rmsg);

                        //        if (m_hmilcheck[iloop].GetRespons == CoMMAndSTatus.TIMEOUT100ms)
                        //        {
                        //            if (m_hmilcheck[iloop].hMili_Counter > 7)
                        //            {
                        //                m_hmilcheck[iloop].GetRespons = CoMMAndSTatus.NOT_SENT;

                        //            }
                        //        }
                        //        else if (m_hmilcheck[iloop].GetRespons == CoMMAndSTatus.SENT_BUT_NO_RESPONSE_YET)
                        //        {
                        //            if (m_hmilcheck[iloop].hMili_Counter < 10) // 100ms 
                        //            {
                        //                m_hmilcheck[iloop].GetRespons = CoMMAndSTatus.GET_RESPONSE;
                        //            }
                        //            else
                        //            {
                        //                m_hmilcheck[iloop].GetRespons = CoMMAndSTatus.TIMEOUT100ms;
                        //            }
                        //        }

                        //        m_hmilcheck[iloop].LastSent = 0x01;
                        //        m_hmilcheck[iloop].hMili_Counter = 0;
                        //    }
                        //}


                        // --------------------------------------------------------------
                        //
                        // ---------------------------------------------------------------
                        #endregion
                        break;

                    case ABTProTocolType.ReadDCModule_0x3011:
                        #region Read DC Module Information
                        fbt.u32data = 0;
                        fbt.b1 = Data[16]; fbt.b2 = Data[17]; fbt.b3 = Data[18]; fbt.b4 = Data[19];
                        stcode = fbt.s32data;

                        base_addr = 20;

                        Int16 ModuleCount = 1;
                        Int16 ModuleNum = 0;

                        Int16 ChIndex = -1;
                        Int16 ModuleIndex = -1;

                        // -----------------------------
                        // 1 Module Count
                        // -----------------------------
                        tbe.b1 = Data[base_addr++]; tbe.b2 = Data[base_addr++];
                        ModuleCount = tbe.s16data;

                        WriteLog("R, 0x3011 - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + ModuleCount.ToString());

                        rmsg = BitConverter.ToString(Data).Replace("-", " ");
                        WriteLog("  >> R, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", " + rmsg);

                        if (m_ModuleInfo != null)
                        {
                            for (Int16 i = 0; i < ModuleCount; i++)
                            {
                                // -----------------------------
                                // 2 Module Number
                                // -----------------------------
                                tbe.b1 = Data[base_addr++]; tbe.b2 = Data[base_addr++];
                                ModuleNum = tbe.s16data;

                                WriteLog("  >> MdlNUm, " + ModuleNum.ToString());

                                ChIndex = -1;
                                ModuleIndex = -1;
                                try
                                {
                                    for (Int16 i1_loop = 0; i1_loop < m_ChannelCount; i1_loop++)
                                    {
                                        if (m_ModuleInfo[i1_loop].ModuleList != null)
                                        {
                                            for (Int16 i2_loop = 0; i2_loop < m_ModuleInfo[i1_loop].ModuleList.Length; i2_loop++)
                                            {
                                                if (m_ModuleInfo[i1_loop].ModuleList[i2_loop] == ModuleNum)
                                                {
                                                    ChIndex = i1_loop;
                                                    ModuleIndex = i2_loop;
                                                    break;
                                                }
                                            }
                                        }

                                        if (ChIndex  >= 0) break;
                                    }

                                    if (ChIndex >= 0)
                                    {
                                        // -----------------------------
                                        // 3 Communication Status (0-online, 1-offline)
                                        // -----------------------------
                                        fbt.b1 = Data[base_addr++]; fbt.b2 = Data[base_addr++]; fbt.b3 = Data[base_addr++]; fbt.b4 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].ModuleCommStatus[ModuleIndex] = fbt.s32data;
                                        WriteLog("  >>>> 03MdlCommSt, " + fbt.s32data.ToString());


                                        // -----------------------------
                                        // 4 Module Status (0/5 Standby, 1 CV, 2 CC, 3 CP, 4 CR, 6 CCCV, 15 Warning)
                                        // -----------------------------
                                        tbe.b1 = Data[base_addr++]; tbe.b2 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].ModuleStatus[ModuleIndex] = tbe.s16data;
                                        WriteLog("  >>>> 04MdlSt, " + tbe.s16data.ToString());

                                        // -----------------------------
                                        //
                                        // -----------------------------
                                        base_addr += 8; // 5 Voltage Version
                                        base_addr += 8; // 6 Current Version
                                        base_addr += 8; // 7 CPLD Version
                                        base_addr += 8; // 8 DSP Version
                                        base_addr += 8; // 9 MODULE Temperature
                                        // -----------------------------
                                        // 10 Bus Voltage
                                        // -----------------------------
                                        eby.b1 = Data[base_addr++]; eby.b2 = Data[base_addr++]; eby.b3 = Data[base_addr++]; eby.b4 = Data[base_addr++];
                                        eby.b5 = Data[base_addr++]; eby.b6 = Data[base_addr++]; eby.b7 = Data[base_addr++]; eby.b8 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].BUSVoltage[ModuleIndex] = eby.dbldata;
                                        WriteLog("  >>>> 10BusVolt, " + eby.dbldata.ToString("F3"));

                                        // -----------------------------
                                        // 11 Charge_Discharge_Voltage
                                        // -----------------------------
                                        eby.b1 = Data[base_addr++]; eby.b2 = Data[base_addr++]; eby.b3 = Data[base_addr++]; eby.b4 = Data[base_addr++];
                                        eby.b5 = Data[base_addr++]; eby.b6 = Data[base_addr++]; eby.b7 = Data[base_addr++]; eby.b8 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].Charge_Discharge_Voltage[ModuleIndex] = eby.dbldata;
                                        WriteLog("  >>>> 11CharDisVolt, " + eby.dbldata.ToString("F3"));

                                        // -----------------------------
                                        // 12 Charge_Discharge_Current
                                        // -----------------------------
                                        eby.b1 = Data[base_addr++]; eby.b2 = Data[base_addr++]; eby.b3 = Data[base_addr++]; eby.b4 = Data[base_addr++];
                                        eby.b5 = Data[base_addr++]; eby.b6 = Data[base_addr++]; eby.b7 = Data[base_addr++]; eby.b8 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].Charge_Discharge_Current[ModuleIndex] = eby.dbldata;
                                        WriteLog("  >>>> 12CharDisCurr, " + eby.dbldata.ToString("F3"));

                                        // -----------------------------
                                        // 13 BatteryVoltage
                                        // -----------------------------
                                        eby.b1 = Data[base_addr++]; eby.b2 = Data[base_addr++]; eby.b3 = Data[base_addr++]; eby.b4 = Data[base_addr++];
                                        eby.b5 = Data[base_addr++]; eby.b6 = Data[base_addr++]; eby.b7 = Data[base_addr++]; eby.b8 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].BatteryVoltage[ModuleIndex] = eby.dbldata;
                                        WriteLog("  >>>> 13BattVolt, " + eby.dbldata.ToString("F3"));

                                        // -----------------------------
                                        // 14 Capacitor Voltage
                                        // -----------------------------
                                        eby.b1 = Data[base_addr++]; eby.b2 = Data[base_addr++]; eby.b3 = Data[base_addr++]; eby.b4 = Data[base_addr++];
                                        eby.b5 = Data[base_addr++]; eby.b6 = Data[base_addr++]; eby.b7 = Data[base_addr++]; eby.b8 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].BatteryVoltage[ModuleIndex] = eby.dbldata;
                                        WriteLog("  >>>> 14CapVolt, " + eby.dbldata.ToString("F3"));

                                        // -----------------------------
                                        // 15 A Phase Indicator Current
                                        // -----------------------------
                                        eby.b1 = Data[base_addr++]; eby.b2 = Data[base_addr++]; eby.b3 = Data[base_addr++]; eby.b4 = Data[base_addr++];
                                        eby.b5 = Data[base_addr++]; eby.b6 = Data[base_addr++]; eby.b7 = Data[base_addr++]; eby.b8 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].BatteryVoltage[ModuleIndex] = eby.dbldata;
                                        WriteLog("  >>>> 15A_IndiCurr, " + eby.dbldata.ToString("F3"));

                                        // -----------------------------
                                        // 16 B Phase Indicator Current
                                        // -----------------------------
                                        eby.b1 = Data[base_addr++]; eby.b2 = Data[base_addr++]; eby.b3 = Data[base_addr++]; eby.b4 = Data[base_addr++];
                                        eby.b5 = Data[base_addr++]; eby.b6 = Data[base_addr++]; eby.b7 = Data[base_addr++]; eby.b8 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].BatteryVoltage[ModuleIndex] = eby.dbldata;
                                        WriteLog("  >>>> 16B_IndiCurr, " + eby.dbldata.ToString("F3"));

                                        // -----------------------------
                                        // 17 C Phase Indicator Current
                                        // -----------------------------
                                        eby.b1 = Data[base_addr++]; eby.b2 = Data[base_addr++]; eby.b3 = Data[base_addr++]; eby.b4 = Data[base_addr++];
                                        eby.b5 = Data[base_addr++]; eby.b6 = Data[base_addr++]; eby.b7 = Data[base_addr++]; eby.b8 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].BatteryVoltage[ModuleIndex] = eby.dbldata;
                                        WriteLog("  >>>> 17C_IndiCurr, " + eby.dbldata.ToString("F3"));


                                        base_addr += 8; // 18 Debugging Numerical 1
                                        base_addr += 8; // 19 Debugging Numerical 2
                                        base_addr += 8; // 20 Debugging Numerical 3
                                        base_addr += 8; // 21 Debugging Numerical 4

                                        // -----------------------------
                                        // 22 Module Warning
                                        // -----------------------------
                                        eby.b1 = Data[base_addr++]; eby.b2 = Data[base_addr++]; eby.b3 = Data[base_addr++]; eby.b4 = Data[base_addr++];
                                        eby.b5 = Data[base_addr++]; eby.b6 = Data[base_addr++]; eby.b7 = Data[base_addr++]; eby.b8 = Data[base_addr++];
                                        m_ModuleInfo[ChIndex].ModuleWarning[ModuleIndex] = eby.u64data;
                                        WriteLog("  >>>> 22MdlWarn, 0x" + eby.u64data.ToString("X16"));

                                        fbt.b1 = eby.b1; fbt.b2 = eby.b2; fbt.b3 = eby.b3; fbt.b4 = eby.b4;
                                        m_ChStatusList[ChIndex].StatusCode = fbt.s32data;
                                        //m_ChStatusList[ChIndex].StatusCodeString = GetErrorMessage(eby.s64data);

                                        // -----------------------------
                                        //
                                        // -----------------------------
                                        base_addr += 8; // 23 Dummy
                                    }
                                }
                                catch { }
                            }
                        }

                        WriteLog("R, 0x3011 - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " END");
                        #endregion
                        break;

                    case ABTProTocolType.ReadDCChParam_0x3014:
                        #region Read DC Channel Parameter
                        // 마지막 Setting된 파라미터들 값 읽는 곳일듯.
                        #endregion
                        break;

                    case ABTProTocolType.GetChConfig_0x3018:
                        #region Get Channel Configuration
                        //m_ModuleInfo = null;
                        int mdlType = 0;
                        Int16 ChCount = 0;
                        Int16 MdlNum = 0;
                        Int16 MdlIndex = 0;

                        //int mdlsum = 0;
                        string msg2 = "";

                        // ---------------------
                        // Type
                        // ---------------------
                        base_addr = 14 + 2 + 4;
                        fbt.b1 = Data[base_addr++]; fbt.b2 = Data[base_addr++]; fbt.b3 = Data[base_addr++]; fbt.b4 = Data[base_addr++];
                        mdlType = fbt.s32data;

                        // ---------------------
                        // Channel NUmber
                        // ---------------------
                        tbe.b1 = Data[base_addr++]; tbe.b2 = Data[base_addr++];
                        ChCount = tbe.s16data;  // base 0? 1? 

                        WriteLog("R, 0x3018 - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + ChCount.ToString());

                        if (ChCount > m_ChannelCount) ChCount = (Int16)m_ChannelCount;
                        try
                        {
                            for (int i = 0; i < ChCount; i++)
                            {
                                tbe.b1 = Data[base_addr++]; tbe.b2 = Data[base_addr++];
                                MdlNum = tbe.s16data;

                                //mdlsum += MdlNum;

                                m_ModuleInfo[i].Reset(MdlNum);
                                for (int m = 0; m < MdlNum; m++)
                                {
                                    tbe.b1 = Data[base_addr++]; tbe.b2 = Data[base_addr++];
                                    MdlIndex = tbe.s16data;

                                    m_ModuleInfo[i].ModuleList[m] = MdlIndex;
                                }
                            }

                            m_ModuleList = new Int16[ChCount, MdlNum];
                            //int m_idx = 0;
                            for (int i = 0; i < ChCount; i++)
                            {
                                msg2 = "";                                
                                for (int m = 0; m < m_ModuleInfo[i].ModuleList.Length; m++)
                                {
                                    // m_ModuleList[m_idx++] = m_ModuleInfo[i].ModuleList[m];
                                    m_ModuleList[i, m] = m_ModuleInfo[i].ModuleList[m];
                                    // WriteLog("  >>>> R, " + m_ModuleInfo[i].ModuleList[m].ToString());
                                    msg2 = msg2 + ", " + m_ModuleList[i, m].ToString();
                                }
                                WriteLog("  >> R, ChNum - " + (i + 1).ToString() + msg2);
                            }
                        }
                        catch { }
                        WriteLog("R, 0x3018 - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " END");

                        #endregion
                        break;

                    case ABTProTocolType.ReadVerInfo_0x3020:
                        #region  Read Version Information
                        byte[] byte_rvalue = new byte[50];
                        msg = "";
                        //string msg = "";

                        base_addr = 14 + 2 + 4;  // Header(14) + CMD code(2) + Return code(4)
                        WriteLog("R, 0x3020 - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " START");
                        try
                        {                            
                            // ----------------------------------
                            // DCDCversion
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> DCDCversion," + msg);

                            // ----------------------------------
                            // DCACversion
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> DCACversion," + msg);

                            // ----------------------------------
                            // ULversion
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> ULversion," + msg);

                            // ----------------------------------
                            // BGversion
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> BGversion," + msg);

                            // ----------------------------------
                            // TCversion
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> TCversion ," + msg);

                            // ----------------------------------
                            // AUXversion
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> AUXversion," + msg);

                            // ----------------------------------
                            // BMSversion
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> BMSversion," + msg);

                            // ----------------------------------
                            // NETversion
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> NETversion," + msg);

                            // ----------------------------------
                            // SUM of version
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> SUM of version," + msg);

                            // ----------------------------------
                            // Machine code
                            // ----------------------------------
                            for (int i = 0; i < 50; i++) byte_rvalue[i] = Data[base_addr++];
                            msg = Encoding.ASCII.GetString(byte_rvalue);
                            msg = msg.Replace(" ", "");
                            WriteLog("  >> Machine code," + msg);

                            
                        }
                        catch{ }
                        WriteLog("R, 0x3020 - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " END");
                        #endregion
                        break;
                }
            }
        }
    }
}
