using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.IO;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;

using MinTech.ABTClass;     // ghbaik
using Multimedia;           // ghbaik

using System.Data;
using Peak.Can.Basic;

namespace ABT
{
    public partial class Mainframe : Form
    {
        public enum MessageCodeList
        {
            StandBy = 0, Pause, Wait, Charge, Discharge, Rest, Ocv, Pattern, MBT, MFZ, Step_Complete, Complete,
            OVP, UVP, OCP, UCP, OTP, UTP, OQP, OEP, Stop_byUser,
            CommErr_Cycler, CommErr_AUX, CommErr_CAN, CommErr_MBT, CommErr_MFZ, CommErr_Chamber, CommErr_Chiller,
            CutOff_by_Time, CutOff_by_V, CutOff_by_C, CutOff_by_T,
            CutOff_by_Q, CutOff_by_E, CutOff_by_P, CutOff_CVTime, CutOff_dV,
            CutOff_by_AuxV, CutOff_by_AuxT, CutOff_CAN, CutOff_EIS, Pattern_Complete
        };

        private byte[] balancingActivated;
        private double AUX_V_avg;
        private double AUX_V_min;
        private double AUX_V_max;

        private byte[] logopt = new byte[1];

        bool[] m_ChamberReact = new bool[1];

        private int cyclog_intv = 1000; // x 1000ms

        public float mPV_Limit = 0;

        // frmRecipe n_frmRecipe = null;
        bool tos_activation = true;  // TOS 연계 여부 (LGES 전용)
        bool tos_iswritting = false;

        bool m_TimeAdjust_4_Ujin = false;

        // ------------------------------------
        // OVP --> Over Voltage Protection
        // ------------------------------------
        public enum TypeOfSafetyViolation { NONE = 0, OverVolt = 1, UnderVolt = 2, OverTemp = 4, UnderTemp = 8, OverCurr = 16, UnderCurr = 32, OverQ = 64, UnderQ = 128, Q_OverFlow = 256, COMMErr = 512, ETC = 1024 };


        //+ Add by LBG - 230330 : 언어 정의 위치 변경 (clsDefine Class로 이동)
        //public enum LanguageType { KOREAN = 0, ENGLISH = 1, CHINESE = 2 };
        //-
        private LanguageType m_SysLanguage = LanguageType.KOREAN;
        public LanguageType SystemLanguage
        {
            get { return m_SysLanguage; }
            set { m_SysLanguage = value; }
        }

        public float hmilfactor = 0.98f;  // 100ms 설정때 초기 설정값의 몇퍼센트로 설정?

        // -----
        //
        // -----
        public bool m_isMBTKONA = false;

        // -----
        //
        // -----
        public bool DUPExecution = false;

        // -----
        // AUX
        // -----
        int m_AUX_ChCnt = 2;
        public int AUX_Ch_Count

        {
            get { return m_AUX_ChCnt; }
            set
            {
                m_AUX_ChCnt = value;
                ChStartNo = new int[value];
            }
        }
        int[] ChStartNo = new int[4] { 0, 0, 0, 0 };

        // -------------------------
        //
        // -------------------------
        public int[] m_AuxEndStepNumber;

        // -------------------
        // ghbaik
        // 선택된 채널 Index 배열
        // -------------------
        public int[] m_SelCh4Schedule;

        // ----------------------------
        //
        // ----------------------------
        public int[] m_error = new int[1] { 0 };


        // ghbaik
        //public int[] m_totloop_count = new int[1] { 1 };
        //public int[] m_curloop_number = new int[1] { 0 };

        // ghbaik
        public string[] work_names = new string[1];
        public string[] sche_names = new string[1];

        //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
        //public struct LOG_OPT_SET
        //{
        //    public bool Chk_Work;
        //    public bool Chk_File;
        //    public bool Chk_Time;

        //    public string Log_File;

        //    public void Init_Set()
        //    {
        //        Chk_Work = false;
        //        Chk_File = false;
        //        Chk_Time = false;

        //        Log_File = string.Empty;
        //    }
        //}

        //public bool[] m_Log_Opt_Chk_Work = new bool[1];
        //public bool[] m_Log_Opt_Chk_File = new bool[1];
        //public bool[] m_Log_Opt_Chk_Time = new bool[1];
        public string[] m_Log_Opt_File = new string[1];
        //-

        //+ Add by LBG : 작업 시작 시 Recipe 파일 복사를 위해 해당 파일 경로 미리 저장
        public string[] Recipe_Files = new string[1];

        // ghbaik
        public byte[] typelistacir = new byte[1];  // 0 : Not used, 1 : MBT, 2 : MCZ

        // ghbaik
        public enum ACIR_TYPE { MBT = 0, MCZ = 1 };

        // --------------------------
        // ghbaik
        // ---------------------
        // true : Testing, false:idling
        // --------------------------
        public bool[] IsOnTesting = new bool[1];
        public byte[] IsNoVoltAmp = null;
        public byte[] IsActivateEnding = new byte[1];

        // -----------------------------------
        // 1 sec log
        // -----------------------------------
        //public StreamWriter templog;
        //public StreamWriter[] logTOS = new StreamWriter[1]; 
        public StreamWriter[] logReg = new StreamWriter[1];
        public int[] logCond = null;
        public int[] logBuff = null;
        public StreamWriter[] logStepRes = new StreamWriter[1];
        public StreamWriter[] logCycler = new StreamWriter[1];
        public StreamWriter[] logCyclerRes = new StreamWriter[1];
        public StreamWriter[] logRTCyclerinfo = new StreamWriter[1];

        FileStream[] cfile = null;
        string[] logCyclerPath = null;

        // --------------------------
        // ghbaik
        // --------------------------
        private const int OK = 0;
        private const int NG = -1;
        private const int DISABLED = -1;

        public clsAppSetting m_clsAppSet;
        clsSystem_Setting m_clsSys_Set;
        clsSystem_Link m_clsSys_Link;

        public ucBoard_Status m_ucBoard_Status;
        public ucChannel_Status m_ucChannel_Status;

        List<cls_devCyclerABT> m_ucCycler_ABT_List = null;
        List<cls_stepInfo> m_ucStepInfo_List = null;
        List<cls_devMBT> m_ucMbT_List = null;
        // ----------
        // ghbaik
        // ----------
        List<cls_devMCZ> m_ucMcz_List = null;
        List<cls_devInsulationTester> m_ucIT_List = null;
        List<cls_devDAQDMM> m_ucDAQ_List = null;
        List<cls_devMBI> m_ucCAN_List = null;
        List<cls_udds> m_ucUDDS_List = null;

        cls_devChamber_Temp2500 m_ucChamber;
        cls_devChiller_Temp2520 m_ucChiller;

        cls_devBalancing m_ucBalancer;
        cls_devCAN m_ucCANSigCtrl;
        cls_devPowerSupply_PT m_ucPowerSupply_PT;
        
        public bool m_BalancingEnable = false;
        public bool m_powersupply = false;

        // -----------------------
        // AUX
        // -----------------------
        public enum AUX_TYPE { NONE = -1, MT_DAU = 0, M_7017 };
        public AUX_TYPE m_auxType = AUX_TYPE.NONE;
        public bool m_AUXEnableMain = false;

        List<cls_devAUX_M7019> m_ucAUX7019_List = null;
        public double[] m_AUXValue = new double[1];  // [#AUX]
        public int m_unitpermodule = 1;

        public int m_voltcount = 0;   // m_AUXValue 배열에서 전압의 시작 위치
        public int m_tempcount = 0;   // m_AUXValue 배열에서 온도의 시작 위치
        public int m_voltpos = 0;   // m_AUXValue 배열에서 전압의 시작 위치
        public int m_temppos = 0;   // m_AUXValue 배열에서 온도의 시작 위치


        // ------------
        // Chamber 추가할것.
        // ------------

        // ----------------------------------------------
        // Ch별로 몇번째 보드에 있는지...
        // ----------------------------------------------
        public int[] Board_Ch_Mapping = new int[1];

        //int m_Cur_BD_idx = -1;       // 현재 선택된 보드 보드 번호 : base 0, -1(미설정)
        //int m_Cur_Ch_idx_in_BD = -1; // 보드내 채널 index : base 0
        //int m_Cur_Max_Ch_in_BD = 0;  // 보드내 MAX 채널 갯수

        //int m_iCur_CH_NO = -1;       // 현재 선택된 채널 번호 : base 0, -1(미설정)
        int m_Tot_Ch_Count = 0;      // 총 채널 갯수 

        // ----------------------------------------------
        // Ch별로 몇번째 보드에 있는지...
        // ----------------------------------------------
        // public bool[] Is_On_Testin = new bool[1];

        // ----------------------------------------------
        // for Repeat
        // ----------------------------------------------
        public const int CST_CyclingSize = 100;  // ghbaik, 10 --> 50
        public short[,,] cycling = new short[1, CST_CyclingSize, 3];  // Cycle Start index, end index, Count
        public short[] cycling_start = new short[1];
        public short[] cycling_end = new short[1];
        public short[] cycling_loopcount = new short[1];

        public int[] m_currentStep = new int[1];
        public short[] m_timelimit = new short[1];
        public short[] m_timelimitSUB = new short[1];

        //Display_Channel_Status m_dispChStatus = new Display_Channel_Status();
        //Display_CH_Data m_dispChData = new Display_CH_Data();

        // --------------------------
        // ghbaik
        // --------------------------
        public Channel_Info m_CurChStatusInfo = new Channel_Info();

        frmGraph_RT_Cycler m_Graph_RT_Cycler;
        frmGraph_RT_ACIA m_Graph_RT_ACIA;

        /// <summary>
        /// 선택된 채널 번호
        /// base 0 ~
        /// </summary>
        int m_iCur_CH_NO = 0;

        public int Cur_CH_NO
        {
            set
            {
                m_iCur_CH_NO = value;
            }
        }

        /// <summary>
        /// LBG : 실시간 그래프 화면 표시 여부 확인(Cycler)
        /// </summary>
        bool m_bGraph_RT_Cycler = false;

        /// <summary>
        /// LBG : 실시간 그래프 화면 표시 여부 확인(ACIA)
        /// </summary>
        bool m_bGraph_RT_ACIA = false;

        public bool IS_Graph_RT_Cycler
        {
            get
            {
                return m_bGraph_RT_Cycler;
            }
            set
            {
                m_bGraph_RT_Cycler = value;
            }
        }

        public bool IS_Graph_RT_ACIA
        {
            get
            {
                return m_bGraph_RT_ACIA;
            }
            set
            {
                m_bGraph_RT_ACIA = value;
            }
        }

        /// <summary>
        /// 선택한 채널의 진행 스케줄을 표시하는 Form
        /// </summary>
        frmRecipe_View m_frmRecipeView;

        /// <summary>
        /// 진행 스케줄 표시 화면 표시 여부 확인
        /// </summary>
        bool m_bCurSchedule_View = false;

        public bool IS_Recipe_View
        {
            get
            {
                return m_bCurSchedule_View;
            }
            set
            {
                m_bCurSchedule_View = value;
            }
        }

        public string Get_StartPath
        {
            get
            {
                return Application.StartupPath;
            }
        }

        // ----------------------------------------
        // gbaik #1
        // ----------------------------------------
        public enum DeViceTyPe
        {
            cycler_ABT, cycler_PNE, cycler_AV, cycler_HANA, cycler_PHENIXON,
            discharge_MinTech, discharge_MaroOn,
            acia_MBT, acia_MXZ,
            InsulationTester_Hioki,
            BI_Praj, BMS_KonaNiro, BMS_MinTech,
            DAQDMM_KeySight,
            DAU_Mintech,
            NotDesignedYet
        };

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

        private mtTimerVar t001_10ms = new mtTimerVar(false, 1, 0);
        private mtTimerVar t002_1000ms = new mtTimerVar(false, 1, 0);
        private mtTimerVar t003_100ms = new mtTimerVar(false, 1, 0);
        private mtTimerVar t004_100ms = new mtTimerVar(false, 1, 0);
        private mtTimerVar t005_30sec = new mtTimerVar(false, 1, 0);

        private Multimedia.Timer Timer10ms = new Multimedia.Timer();
        private Multimedia.Timer Timer100ms = new Multimedia.Timer();

        frmSplash m_splash = new frmSplash();


        // --------------
        //
        // --------------
        public delegate void Raise10msTickEventHandler();  // , ABT.Mainframe.DeViceTyPe m_dvtype
        public Raise10msTickEventHandler OnTick10ms = null;

        public delegate void Raise100msTickEventHandler();  // , ABT.Mainframe.DeViceTyPe m_dvtype
        public Raise100msTickEventHandler OnTick100ms = null;


        // ------------------------------------------
        // to here, ghbaik
        // ------------------------------------------

        //+ Add by LBG : Mainframe 현재 위치에서의 Center Point 가져오기
        public Point MainForm_Center
        {
            get
            {
                int n_iMain_X = this.Location.X;
                int n_iMain_Y = this.Location.Y;

                int n_iMainWidth = this.Width;
                int n_iMainHeight = this.Height;

                Point n_Ret_Pos = new Point();

                n_Ret_Pos.X = n_iMain_X + (n_iMainWidth / 2);
                n_Ret_Pos.Y = n_iMain_Y + (n_iMainHeight / 2);

                return n_Ret_Pos;
            }
        }
        //-

        public Mainframe()
        {
            InitializeComponent();

            

            #region create folder
            string[] sDirPath = new string[]
            {
                "\\log",
                "\\System",
                "\\Pattern",
                "\\mdbc",
                "\\log\\Cycler",
                "\\log\\Data",
                "\\device",
                "\\Data"
            };

            string sNewPath;
            DirectoryInfo di;
            try
            {
                for (int i = 0; i < sDirPath.Length; i++)
                {
                    sNewPath = Application.StartupPath + sDirPath[i];
                    di = new DirectoryInfo(sNewPath);
                    if (di.Exists == false)
                    {
                        di.Create();
                    }
                }
            }
            catch { }
            #endregion

            m_clsAppSet     = new clsAppSetting(this);
            m_clsSys_Set    = new clsSystem_Setting(Application.StartupPath);
            m_clsSys_Link   = new clsSystem_Link(Application.StartupPath, m_clsSys_Set);

            this.m_SysLanguage = m_clsAppSet.APP_LANGUAGE;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(this, this, this.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
            //clsLang_Conv(this, this, Get_StartPath + "\\Language\\Define_Language.xml");

            // --------------------
            // ghbaik
            // --------------------
            Timer10ms.Mode = TimerMode.Periodic;
            Timer10ms.Period = 10;
            Timer10ms.Resolution = 10;
            Timer10ms.SynchronizingObject = this;
            Timer10ms.Tick += new EventHandler(TimerEvent10);
            Timer10ms.Start();

            // --------------------
            // ghbaik
            // --------------------
            Timer100ms.Mode = TimerMode.Periodic;
            Timer100ms.Period = 100;
            Timer100ms.Resolution = 10;
            Timer100ms.SynchronizingObject = this;
            Timer100ms.Tick += new EventHandler(TimerEvent100);
            Timer100ms.Start();


            SetTimer10msTimer(1, 10);  // 10ms

            SetTimer(2, 1000);  // 1 sec
            SetTimer(5, 30000);  // 30 sec, for TOS


            // -------------------------------
            // ghbaik
            // -------------------------------
            Screen[] screens = Screen.AllScreens;
            if (screens.Length > 1)
            {
                Screen scrn = null;
                for (int i = 0; i < screens.Length; i++)
                {
                    string n_sDevice_Name = screens[i].DeviceName;
                    n_sDevice_Name = n_sDevice_Name.Substring(n_sDevice_Name.LastIndexOf('\\'));

                    if (n_sDevice_Name.Equals("\\DISPLAY1"))
                    {
                        scrn = screens[i];
                        break;
                    }
                }

                if (scrn == null)
                {
                    scrn = screens[0];
                }
                //m_splash.OnSplashEnd += DelayedFormLoadingTask;

                m_splash.TopMost = true;
                m_splash.Show();

                int scrx = scrn.Bounds.Width / 2 - m_splash.Width / 2;
                int scry = scrn.Bounds.Height / 2 - m_splash.Height / 2;
                //m_splash.Location = new System.Drawing.Point(scrn.Bounds.Left, 0);
                m_splash.Location = new System.Drawing.Point(scrx, scry);
            }
            else
            {
                //m_splash.OnSplashEnd += DelayedFormLoadingTask;

                m_splash.TopMost = true;
                m_splash.Show();
            }

            // ------------------------------
            //
            // ------------------------------
            #region AUX
            cls_IniUtil inifile = new cls_IniUtil(Application.StartupPath + "\\ABTProV2.ini");
            string straux = inifile.GetIniValue("AUX_SETTING", "ENABLE", "FALSE");
            m_AUXEnableMain = false;
            m_ucAUX7019_List = null;

            if (straux.ToUpper() == "TRUE")
            {
                m_AUXEnableMain = true;
                straux = inifile.GetIniValue("AUX_SETTING", "DEVICE_TYPE ", "DAU");
                if (straux == "M_7017")
                {
                    m_auxType = AUX_TYPE.M_7017;

                    // ------------------------------------
                    // M_7017 : M-7017 Series
                    // ------------------------------------
                    m_ucAUX7019_List = new List<cls_devAUX_M7019>();

                    // ---------------------------------------
                    // 1번 Device 6개 모듈, 48개 전압 예제
                    //[AUX_DEVICE_1]
                    //COM_PORT = COM18
                    //BAUDRATE = 115200
                    //#DEVICE = 6
                    //#AUX = 48 
                    //#VOLT = 48
                    //#TEMP = 0
                    // ---------------------------------------
                    string strCPrt = inifile.GetIniValue("AUX_DEVICE", "COM_PORT", "COM0");
                    string strBDrt = inifile.GetIniValue("AUX_DEVICE", "BAUDRATE", "115200");
                    int ibdrate = 115200;
                    int.TryParse(strBDrt, out ibdrate);

                    string strMDCn = inifile.GetIniValue("AUX_DEVICE", "#DEVICE", "1");  // Module Count - Serial 포트당 
                    int mdcn = 1;
                    int.TryParse(strMDCn, out mdcn);
                    if (mdcn < 0 || mdcn > 255) mdcn = 1;

                    string strAuxcn = inifile.GetIniValue("AUX_DEVICE", "#AUX", "1");  // COMPort에 할당된 AUX 갯수
                    int auxcn = 1;
                    int.TryParse(strAuxcn, out auxcn);
                    if (auxcn < 0 || auxcn > 255) auxcn = 1;


                    m_voltcount = 0;
                    m_tempcount = 0;
                    string strVolt = inifile.GetIniValue("AUX_DEVICE", "#VOLT", "0");  // COMPort에 할당된 AUX 갯수
                    if (!int.TryParse(strVolt, out m_voltcount))
                    {
                        m_voltcount = 0;
                    }
                    string strTemp = inifile.GetIniValue("AUX_DEVICE", "#TEMP", "0");  // COMPort에 할당된 AUX 갯수
                    if (!int.TryParse(strTemp, out m_tempcount))
                    {
                        m_tempcount = 0;
                    }

                    if (m_voltcount > auxcn) m_voltcount = auxcn;
                    if (m_tempcount > auxcn) m_tempcount = auxcn;

                    if ((m_voltcount + m_tempcount) > auxcn)
                    {
                        m_tempcount = auxcn - m_voltcount;
                    }

                    m_voltpos = 0;
                    m_temppos = m_voltcount;

                    int idxvalue = 0;
                    string vch1 = inifile.GetIniValue("AUX_DEVICE", "#VCH1_Index", "0");
                    if (!int.TryParse(vch1, out idxvalue)) { idxvalue = 0; }
                    ChStartNo[0] = idxvalue;

                    string vch2 = inifile.GetIniValue("AUX_DEVICE", "#VCH2_Index", "0");
                    if (!int.TryParse(vch2, out idxvalue)) { idxvalue = 0; }
                    ChStartNo[1] = idxvalue;

                    string tch1 = inifile.GetIniValue("AUX_DEVICE", "#TCH1_Index", "0");
                    if (!int.TryParse(tch1, out idxvalue)) { idxvalue = 0; }
                    ChStartNo[2] = idxvalue;

                    string tch2 = inifile.GetIniValue("AUX_DEVICE", "#TCH2_Index", "0");
                    if (!int.TryParse(tch2, out idxvalue)) { idxvalue = 0; }
                    ChStartNo[3] = idxvalue;

                    // ------------------------------------
                    //
                    // ------------------------------------
                    m_AUXValue = new double[auxcn];
                    m_unitpermodule = auxcn / mdcn;  // 모듈당 AUX 갯수

                    for (int k = 0; k < auxcn; k++)
                    {
                        m_AUXValue[k] = 0;
                    }


                    if (strCPrt != "COM0" && mdcn > 0)
                    {
                        cls_devAUX_M7019 inst_aux = new cls_devAUX_M7019(this);
                        inst_aux.SerialPort = strCPrt;
                        inst_aux.ModuleCount = mdcn;
                        inst_aux.BaudRate = ibdrate;
                        inst_aux.ModduleIdWillbeRead = 1;

                        inst_aux.datalog_path = Application.StartupPath + "\\device";

                        inst_aux.OnReadAUXM7019Data += ReadPacketAUXM7019;

                        m_ucAUX7019_List.Add(inst_aux);
                    }

                    // SetTimer10msTimer(3, 700);  // 600 msec
                }
                else
                {
                    m_auxType = AUX_TYPE.MT_DAU;

                    // ------------------------------------
                    // DAU
                    // ------------------------------------
                }
            }
            #endregion

            // ------------------------------
            //
            // ------------------------------
            #region MBT
            string strMBT = inifile.GetIniValue("MBT_SETTING", "KONA_EFFECT", "FALSE");  // KONA팩 EIS 측정시 10Hz --> 9Hz로 자동 변환
            m_isMBTKONA = false;
            bool.TryParse(strMBT, out m_isMBTKONA);
            #endregion

            // ------------------------------
            //
            // ------------------------------
            #region Balancing
            string bal = inifile.GetIniValue("BALANCING_SETTING", "ENABLE", "FALSE");
            m_BalancingEnable = false;
            bool.TryParse(bal, out m_BalancingEnable);

            if (m_BalancingEnable)
            {                
                bal = inifile.GetIniValue("BALANCING_SETTING", "COM_PORT", "COM5");
                m_ucBalancer = new cls_devBalancing(this);
                m_ucBalancer.datalog_path = Application.StartupPath + "\\device";
                m_ucBalancer.SerialPort = bal;

                bal = inifile.GetIniValue("BALANCING_SETTING", "BAUDRATE", "115200");
                int ibdrate = 115200;
                int.TryParse(bal, out ibdrate);
                m_ucBalancer.BaudRate = ibdrate;

                m_BalancingEnable = m_ucBalancer.StartSerial();
            }
            #endregion

            #region Power Supply
            bal = inifile.GetIniValue("POWER_SUPPLY", "ENABLE", "FALSE");
            m_powersupply = false;
            bool.TryParse(bal, out m_powersupply);

            if (m_powersupply)
            {
                bal = inifile.GetIniValue("POWER_SUPPLY", "COM_PORT", "COM5");
                m_ucPowerSupply_PT = new cls_devPowerSupply_PT(this);
                m_ucPowerSupply_PT.datalog_path = Application.StartupPath + "\\device";
                m_ucPowerSupply_PT.SerialPort = bal;

                bal = inifile.GetIniValue("POWER_SUPPLY", "BAUDRATE", "115200");
                int ibdrate = 115200;
                int.TryParse(bal, out ibdrate);
                m_ucPowerSupply_PT.BaudRate = ibdrate;

                m_powersupply = m_ucPowerSupply_PT.StartSerial();
            }
            #endregion


            // ------------------------------
            //
            // ------------------------------
            #region Factor for Pattern
            string strFct = inifile.GetIniValue("100MS_SETTING", "BASIC_FACTOR", "99.8");  // 98 --> 0.98
            float  itmp = 99.8f;
            float.TryParse(strFct, out itmp);
            if (itmp < 99 || itmp > 100) itmp = 99;
            hmilfactor = itmp / 100;
            #endregion

            

            // ------------------------------
            //
            // ------------------------------
            #region lOGGING iNTERVAL
            strFct = inifile.GetIniValue("LOGGING", "CYCLER_LOG", "1000");
            if (!int.TryParse(strFct, out cyclog_intv))
            {
                cyclog_intv = 1000;
            }
            // cycler log는 시간으로
            cyclog_intv /= 100;
            cyclog_intv *= 100;
            if (cyclog_intv < 100) cyclog_intv = 100;
            // 100ms 단위로 맞춤
            
            // system log는 ACIR제외, Step에 맞추어 cycler데이터 제공
            //strFct = inifile.GetIniValue("LOGGING", "SYSTEM_LOG", "1000");
            //if (!int.TryParse(strFct, out syslog_intv))
            //{
            //    syslog_intv = 1000;
            //}
            //syslog_intv /= 10;  // 100ms --> 10개의 구간으로 처리 (1초=100개) (인터럽트가 10ms 단위)
            //syslog_intv_buff = syslog_intv;
            #endregion

            // ------------------------------
            //
            // ------------------------------
            #region 우진산전용 시간맞추기 (연결될때마다 시간을 PC 시간으로)
            string strtimeset = inifile.GetIniValue("TIME_SETTING", "AUTO_SET", "FALSE");  // 98 --> 0.98
            m_TimeAdjust_4_Ujin = false;
            bool.TryParse(strtimeset, out m_TimeAdjust_4_Ujin);
            #endregion
        }

        private void Mainframe_Load(object sender, EventArgs e)
        {
            //+ Add by LBG - 230330 : 언어 변경 관련 함수 호출
            //clsLang_Conv n_clsLang_Conv = new clsLang_Conv(this, this, Get_StartPath + "\\Define_Language.xml");
            //-

            //+ Add By LBG - 22.11.18 : Main Menu Visiable Check
            MainMenu_Visiable_Set();
            //-

            int ch_count = m_clsSys_Link.m_Link_Info.Count;

            m_ucBoard_Status = new ucBoard_Status(m_clsSys_Set.m_Sys_BD.Count, this);
            m_ucBoard_Status.Dock = DockStyle.Fill;

            pn_Status_Board.Controls.Add(m_ucBoard_Status);

            m_ucChannel_Status = new ucChannel_Status(this, ch_count);

            // ghbaik
            //m_ucChannel_Status.OnRenewChInformation += ReNewChDispInformation;


            //+ Add By LBG - 22.11.18 : 채널 상태에서 Popup Menu에서 버튼 눌렀을 경우 Event
            m_ucChannel_Status.OnPopupMenu_Event += CH_Status_Popup_Event;

            //-
            // ghbaik
            m_ucChannel_Status.Dock = DockStyle.Fill;
            pn_Status_Channel.Controls.Add(m_ucChannel_Status);

            // ghbaik
            IsOnTesting = new bool[ch_count];
            IsActivateEnding = new byte[ch_count];

            // ghbaik
            m_CurChStatusInfo.Reset();

            //logTOS = new StreamWriter[ch_count];
            logReg = new StreamWriter[ch_count];
            logCond = new int[ch_count];
            logBuff = new int[ch_count];
            logStepRes = new StreamWriter[ch_count];
            logCycler = new StreamWriter[ch_count];
            logCyclerRes = new StreamWriter[ch_count];
            logRTCyclerinfo = new StreamWriter[ch_count];

            logCyclerPath = new string[ch_count];
            cfile = new FileStream[ch_count];

            balancingActivated = new byte[ch_count];
            logopt = new byte[ch_count];
            //m_eStepType = new cls_stepInfo.enumStepType[ch_count];
            //m_eStepMode = new cls_stepInfo.enumStepMode[ch_count];

            m_ChamberReact = new bool[ch_count];

            for (int i = 0; i < ch_count; i++)
            {
                IsOnTesting[i] = false;
                IsActivateEnding[i] = 0;

                //logTOS[i] = null; 
                logReg[i] = null;
                logStepRes[i] = null;
                logCycler[i] = null;
                logCyclerRes[i] = null;
                logRTCyclerinfo[i] = null;

                logCond[i] = 0;
                logBuff[i] = 0;

                logCyclerPath[i] = "";
                cfile[i] = null;

                balancingActivated[i] = 0;
                logopt[i] = 0;

                //m_eStepType[i] = cls_stepInfo.enumStepType.STANDBY;
                //m_eStepMode[i] = cls_stepInfo.enumStepMode.STANDBY;
                m_ChamberReact[i] = false;

            }

            // -----------------
            // BMS
            // -----------------
            m_ucCANSigCtrl = new cls_devCAN(this);
            m_ucCANSigCtrl.datalog_path = Application.StartupPath + "\\device";
            m_ucCANSigCtrl.OnGotValue += GotBMSControlValues;


            cls_IniUtil inifile = new cls_IniUtil(Application.StartupPath + "\\ABTProV2.ini");
            // --------------------
            // Chamber
            // --------------------
            #region 
            string strCh = inifile.GetIniValue("CHAMBER_SETTING", "MODEL", "TEMP2500");
            int m_tmp = 0;
            bool b_tmp = false;
            m_ucChamber = new cls_devChamber_Temp2500(this, 0);
            m_ucChamber.OnReadT2500Data += GotChamberTemp;

            strCh = inifile.GetIniValue("CHAMBER_SETTING", "COM_PORT", "COM5");
            m_ucChamber.SerialPort = strCh;
            strCh = inifile.GetIniValue("CHAMBER_SETTING", "BAUDRATE", "115200");
            m_tmp = 115200;
            int.TryParse(strCh, out m_tmp);
            m_ucChamber.BaudRate = m_tmp;

            b_tmp = true;
            strCh = inifile.GetIniValue("CHAMBER_SETTING", "CHECKSUM", "TRUE");
            bool.TryParse(strCh, out b_tmp);
            m_ucChamber.EnableChecksum = b_tmp;

            b_tmp = false;
            strCh = inifile.GetIniValue("CHAMBER_SETTING", "ENABLE", "FALSE");
            bool.TryParse(strCh, out b_tmp);
            m_ucChamber.EnableFlag = b_tmp;

            m_ucChamber.datalog_path = Application.StartupPath + "\\device";
            #endregion

            // --------------------
            // Chiller
            // --------------------
            strCh = inifile.GetIniValue("CHILLER_SETTING", "MODEL", "TEMP2520");
            m_ucChiller = new cls_devChiller_Temp2520(this);
            m_ucChiller.OnReadT2520Data += GotChillerValue;
            m_ucChiller.OnCoolerOn += ChillerCoolerON;
            m_ucChiller.OnCoolerOff += ChillerCoolerOff;


            strCh = inifile.GetIniValue("CHILLER_SETTING", "COM_PORT", "COM5");
            m_ucChiller.SerialPort = strCh;
            strCh = inifile.GetIniValue("CHILLER_SETTING", "BAUDRATE", "115200");
            m_tmp = 115200;
            int.TryParse(strCh, out m_tmp);
            m_ucChiller.BaudRate = m_tmp;

            b_tmp = true;
            strCh = inifile.GetIniValue("CHILLER_SETTING", "CHECKSUM", "TRUE");
            bool.TryParse(strCh, out b_tmp);
            m_ucChiller.EnableChecksum = b_tmp;

            b_tmp = false;
            strCh = inifile.GetIniValue("CHILLER_SETTING", "ENABLE", "FALSE");
            bool.TryParse(strCh, out b_tmp);
            m_ucChiller.EnableFlag = b_tmp;

            m_ucChiller.datalog_path = Application.StartupPath + "\\device";
            // ----
            //
            // ----
            pn_ChannelDetail.AutoScrollPosition = new Point(0, 0);

            ReNewBoardInformation();

            // --------------------------------------------------
            // for support repeat loop
            // ------------------
            // Cycle Start index, end index, Count
            // --------------------------------------------------
            cycling = new short[ch_count, CST_CyclingSize, 3];

            m_currentStep = new int[ch_count];
            m_timelimit = new short[ch_count];
            m_timelimitSUB = new short[ch_count];

            // -------------------------
            // Add Stepinfo & Device List
            // -------------------------
            m_ucStepInfo_List = new List<cls_stepInfo>();
            m_ucMbT_List = new List<cls_devMBT>();
            m_ucMcz_List = new List<cls_devMCZ>();
            m_ucIT_List = new List<cls_devInsulationTester>();
            m_ucDAQ_List = new List<cls_devDAQDMM>();
            m_ucCAN_List = new List<cls_devMBI>();
            m_ucUDDS_List = new List<cls_udds>(); // ghbaik

            
            // ---------------
            // ghbaik
            // ---------------
            work_names = new string[ch_count];
            sche_names = new string[ch_count];
            Recipe_Files = new string[ch_count];
            m_AuxEndStepNumber = new int[ch_count];

            //m_Log_Opt_Chk_Work = new bool[ch_count];
            //m_Log_Opt_Chk_File = new bool[ch_count];
            //m_Log_Opt_Chk_Time = new bool[ch_count];
            m_Log_Opt_File = new string[ch_count];

            for (int i = 0; i < ch_count; i++)
            {
                cls_stepInfo n_stinfo = new cls_stepInfo(this, i);
                m_ucStepInfo_List.Add(n_stinfo);

                work_names[i] = "";
                sche_names[i] = "";
                Recipe_Files[i] = "";

                //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
                //m_Log_Opt_Chk_Work[i] = false;
                //m_Log_Opt_Chk_File[i] = false;
                //m_Log_Opt_Chk_Time[i] = false;
                m_Log_Opt_File[i] = "";
                //-

                cls_devMBT n_stmbt = new cls_devMBT(i, this);
                cls_devMCZ n_stmcz = new cls_devMCZ(i, this);

                // -----------------------
                // MBT
                // -----------------------
                n_stmbt.OnConnected += Connected_MBT;
                n_stmbt.OnIsNotConnected += IsNotConnected_MBT;
                n_stmbt.OnStepEnd += StepEnd_MBT;
                n_stmbt.OnReadMBTData += WriteBasicLogwithNyquist;
                n_stmbt.OnReadTemperature += GetMBTTemperature;
                m_ucMbT_List.Add(n_stmbt);

                // -------------------------
                // MCZ
                // -------------------------
                n_stmcz.OnConnected += Connected_MCZ;
                n_stmcz.OnIsNotConnected += IsNotConnected_MCZ;
                n_stmcz.OnStepEnd += StepEnd_MCZ;
                n_stmcz.OnReadMCZData += WriteBasicLogwithNyquist;
                m_ucMcz_List.Add(n_stmcz);

                // ---------------------------
                // UDDS
                // ---------------------------
                cls_udds n_stPatrn = new cls_udds(i, this);
                n_stPatrn.datalog_path = Application.StartupPath + "\\log\\Pattern";
                n_stPatrn.OnStepEnd += StepEnd_UDDS;
                n_stPatrn.OnRenewChPatternInfo += ReNewChInfo4Pattern;  // ghbaik
                m_ucUDDS_List.Add(n_stPatrn);


                for (int i2 = 0; i2 < CST_CyclingSize; i2++)
                {
                    cycling[i, i2, 0] = -1;
                    cycling[i, i2, 1] = -1;
                    cycling[i, i2, 2] = 1;
                }
                m_currentStep[i] = -1;
                m_timelimit[i] = -1;
                m_timelimitSUB[i] = -1;

                m_AuxEndStepNumber[i] = 0;
            }

            // -------------------------------------------
            // Check AUX Connection
            // -------------------------------------------
            if (m_clsAppSet.Enable_Set.Enable_AUX)
            {
                if (m_ucAUX7019_List != null && m_auxType == AUX_TYPE.M_7017)
                {
                    if (m_ucAUX7019_List.Count > 0)
                    {
                        for (int i = 0; i < m_ucAUX7019_List.Count; i++)
                        {
                            if (!m_ucAUX7019_List[i].isConnected) { m_ucAUX7019_List[i].StartSerial(); }
                        }

                        SetTimer10msTimer(3, 700);  // 600 msec
                    }
                }
            }
        }

        private void MainMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem n_MenuItem = (ToolStripMenuItem)sender;

            switch (n_MenuItem.Tag)
            {
                #region Menu : File
                //+ Menu : File
                case Def_Menu.File_Board:
                    break;
                case Def_Menu.File_Captuer:
                    break;
                case Def_Menu.File_Quit:
                    this.Close();
                    break;
                //-
                #endregion

                #region Menu : Edit
                //+ Menu : Edit
                case Def_Menu.Edit_Sel:
                    break;
                case Def_Menu.Edit_Copy:
                    break;
                //-
                #endregion

                #region Menu : Controls
                //+ Menu : Controls
                case Def_Menu.Control_Start:
                    Start_Schedule();
                    break;
                case Def_Menu.Control_Stop:
                    Schedule_Stop();
                    break;
                case Def_Menu.Control_Reserve:
                    break;
                case Def_Menu.Control_Pause_Pause:
                    break;
                case Def_Menu.Control_Pause_StepC:
                    break;
                case Def_Menu.Control_Pause_CycC:
                    break;
                case Def_Menu.Control_Pause_IoopC:
                    break;
                case Def_Menu.Control_Pause_ETC:
                    break;
                case Def_Menu.Control_Pause_Cancel:
                    break;
                case Def_Menu.Control_Resume:
                    break;
                case Def_Menu.Control_Next:
                    Next_Step();
                    break;
                case Def_Menu.Control_Move:
                    break;
                case Def_Menu.Control_Reset:
                    break;
                case Def_Menu.Control_Schedule:
                    bt_CH_Work_Schedule_Click(null, null);
                    break;
                case Def_Menu.Control_Graph_Cycler:
                    bt_CH_Graph_RT_Cycler_Click(null, null);
                    break;
                case Def_Menu.Control_Graph_ACIA:
                    bt_CH_Graph_RT_ACIA_Click(null, null);
                    break;
                //-
                #endregion

                #region Menu : Setting
                //+ Menu - Setting
                case Def_Menu.Set_Sys:
                    frmSetting_View();
                    break;
                case Def_Menu.Set_SysLink:
                    frmSetting_Link_View();
                    break;
                case Def_Menu.Set_UserOpt:
                    break;
                case Def_Menu.Set_ChCode:
                    break;
                case Def_Menu.Set_Parallel:
                    break;
                case Def_Menu.Set_AUX:
                    frmAUX_Set_View();
                    break;
                //-
                #endregion

                #region Menu : Schedule
                //+ Menu - Schedule
                case Def_Menu.Sche_Manager:
                    frmRecipe_View();
                    break;
                case Def_Menu.Sche_Data:
                    break;
                case Def_Menu.Sche_LosData:
                    break;
                case Def_Menu.Sche_Network:
                    break;
                //-
                #endregion

                #region Menu : View
                //+ Menu - View
                case Def_Menu.View_Data:
                    break;
                case Def_Menu.View_Schedule:
                    break;
                case Def_Menu.View_Work:
                    break;
                case Def_Menu.View_System:
                    break;
                case Def_Menu.View_Device:
                    break;
                case Def_Menu.View_Reserve:
                    break;
                case Def_Menu.View_Connection:
                    break;
                //-
                #endregion

                #region Menu : Language
                //+ Menu - Language
                case Def_Menu.Lang_Kor:
                    //+ Add by LBG - 230330 : 언어 변경 관련 함수 호출
                    m_SysLanguage = LanguageType.KOREAN;
                    {
                        clsLang_Conv n_clsLang_Conv = new clsLang_Conv(this, this, this.Get_StartPath + "\\Language\\Define_Language.xml");
                    }

                    m_ucBoard_Status.Set_Language();
                    m_ucChannel_Status.Set_Language();

                    m_clsAppSet.APP_LANGUAGE = m_SysLanguage;
                    m_clsAppSet.Save_App_Setting();
                    //-
                    break;
                case Def_Menu.Lang_Eng:
                    m_SysLanguage = LanguageType.ENGLISH;
                    {
                        clsLang_Conv n_clsLang_Conv = new clsLang_Conv(this, this, this.Get_StartPath + "\\Language\\Define_Language.xml");
                    }

                    m_ucBoard_Status.Set_Language();
                    m_ucChannel_Status.Set_Language();

                    m_clsAppSet.APP_LANGUAGE = m_SysLanguage;
                    m_clsAppSet.Save_App_Setting();
                    break;
                //-
                #endregion

                #region Menu : Help
                //+ Menu - Help
                case Def_Menu.Help_Folder:
                    System.Diagnostics.Process.Start(Application.StartupPath);
                    break;
                case Def_Menu.Help_About:
                    Show_About();
                    break;
                    //-
                    #endregion
            }
        }

        private void frmSetting_View()
        {
            //+ Revision by LBG - 230410 : frmSystem_Setting 창이 활성화 되어 있을 경우 앞으로 가져오기 추가
            //frmSystem_Setting n_frmSys_Set = new frmSystem_Setting(m_clsSys_Set, this);
            //n_frmSys_Set.WindowState = FormWindowState.Normal;
            //n_frmSys_Set.StartPosition = FormStartPosition.CenterParent;

            ////n_frmSys_Set.OnBoardInfoUpdated += ReNewBoardInformation;

            //n_frmSys_Set.ShowDialog();
            Form n_Form = Application.OpenForms["frmSystem_Setting"];

            if (n_Form == null)
            {
                frmSystem_Setting n_frmSys_Set = new frmSystem_Setting(m_clsSys_Set, this);
                n_frmSys_Set.WindowState = FormWindowState.Normal;
                n_frmSys_Set.StartPosition = FormStartPosition.CenterParent;

                //n_frmSys_Set.OnBoardInfoUpdated += ReNewBoardInformation;

                n_frmSys_Set.ShowDialog();
            }
            else
            {
                if (n_Form.WindowState == FormWindowState.Minimized)
                {
                    n_Form.WindowState = FormWindowState.Maximized;
                }
                n_Form.Activate();
            }
            //-
        }

        private void frmSetting_Link_View()
        {
            //+ Revision by LBG - 230410 : frmSystem_Link 창이 활성화 되어 있을 경우 앞으로 가져오기 추가
            //frmSystem_Link n_frmSys_Link = new frmSystem_Link(m_clsSys_Link, m_clsSys_Set);
            //n_frmSys_Link.WindowState = FormWindowState.Normal;
            //n_frmSys_Link.StartPosition = FormStartPosition.CenterParent;

            //n_frmSys_Link.ShowDialog();
            Form n_Form = Application.OpenForms["frmSystem_Link"];

            if (n_Form == null)
            {
                frmSystem_Link n_frmSys_Link = new frmSystem_Link(m_clsSys_Link, m_clsSys_Set, this);
                n_frmSys_Link.WindowState = FormWindowState.Normal;
                n_frmSys_Link.StartPosition = FormStartPosition.CenterParent;

                n_frmSys_Link.ShowDialog();
            }
            else
            {
                if (n_Form.WindowState == FormWindowState.Minimized)
                {
                    n_Form.WindowState = FormWindowState.Maximized;
                }
                n_Form.Activate();
            }
            //-
        }

        private void frmAUX_Set_View()
        {
            //+ Revision by LBG - 230410 : frmAUX_Set 창이 활성화 되어 있을 경우 앞으로 가져오기 추가
            //frmAUX_Set n_frmAUX_Set = new frmAUX_Set(this);
            //n_frmAUX_Set.WindowState = FormWindowState.Normal;
            //n_frmAUX_Set.StartPosition = FormStartPosition.CenterParent;

            //n_frmAUX_Set.ShowDialog();
            Form n_Form = Application.OpenForms["frmAUX_Set"];

            if (n_Form == null)
            {
                frmAUX_Set n_frmAUX_Set = new frmAUX_Set(this);
                n_frmAUX_Set.WindowState = FormWindowState.Normal;
                n_frmAUX_Set.StartPosition = FormStartPosition.CenterParent;

                n_frmAUX_Set.ShowDialog();
            }
            else
            {
                if (n_Form.WindowState == FormWindowState.Minimized)
                {
                    n_Form.WindowState = FormWindowState.Maximized;
                }
                n_Form.Activate();
            }
            //-
        }

        private void frmRecipe_View()
        {
            //+ Revision by LBG - 230410 : frmRecipe 창이 활성화 되어 있을 경우 앞으로 가져오기 추가
            //frmRecipe n_frmRecipe = new frmRecipe(this);
            //n_frmRecipe.StartPosition = FormStartPosition.CenterParent;
            //n_frmRecipe.Show();
            Form n_Form = Application.OpenForms["frmRecipe"];

            if (n_Form == null)
            {
                frmRecipe n_frmRecipe = new frmRecipe(this);
                n_frmRecipe.StartPosition = FormStartPosition.CenterParent;
                n_frmRecipe.Show();
            }
            else
            {
                if(n_Form.WindowState == FormWindowState.Minimized)
                {
                    n_Form.WindowState = FormWindowState.Maximized;
                }
                n_Form.Activate();
            }
            //-
        }

        private void Start_Schedule()
        {
            // 만약 실행중이면,,,, 무시되어야 한다.
            if (m_SelCh4Schedule == null) return;
            if (IsOnTesting[m_iCur_CH_NO])
            {
                return;
            }

            if (m_iCur_CH_NO >= 0)
            {
                //frmInput_Text n_frmInput_Text = new frmInput_Text("작업 이름을 입력하세요.");
                frmInput_Text n_frmInput_Text = null;
                string dfltWrkname = DateTime.Now.ToString("yyyyMMdd_HHmm");

                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    n_frmInput_Text = new frmInput_Text("작업 이름을 입력하세요.", this, dfltWrkname);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    n_frmInput_Text = new frmInput_Text("Please enter a work name.", this, dfltWrkname);
                }
                //-
                n_frmInput_Text.StartPosition = FormStartPosition.CenterParent;

                if (n_frmInput_Text.ShowDialog() == DialogResult.OK)
                {
                    frmRecipe_List n_frmRecipe_List = new frmRecipe_List(this);
                    n_frmRecipe_List.StartPosition = FormStartPosition.CenterParent;

                    n_frmRecipe_List.WORK_NAME = n_frmInput_Text.INPUT_TEXT;

                    if (n_frmRecipe_List.ShowDialog() == DialogResult.OK)
                    {
                        string n_sRecipe_Path = n_frmRecipe_List.RECIPE_PATH;

                        if (n_sRecipe_Path.Length > 0)
                        {
                            System.Text.RegularExpressions.Regex rgx = new System.Text.RegularExpressions.Regex("[^a-zA-Z0-9가-힣_]");
                            string fName = "";
                            int selch = 0;
                            for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                            {
                                selch = m_SelCh4Schedule[i];
                                if (!IsOnTesting[selch])
                                {
                                    work_names[selch] = n_frmRecipe_List.WORK_NAME.Trim();
                                    sche_names[selch] = Path.GetFileNameWithoutExtension(n_sRecipe_Path);
                                    Recipe_Files[selch] = n_sRecipe_Path;

                                    //+ Add by LBG -230308 : 작업 로그명 설정 기능 추가
                                    //SelectedStepInfoFile(m_SelCh4Schedule[i], n_sRecipe_Path, work_names[m_SelCh4Schedule[i]]);
                                    fName = "";
                                    if (n_frmRecipe_List.LOG_OPT_USE_WorkNm) fName += ("_" + work_names[selch]);
                                    if (n_frmRecipe_List.LOG_OPT_USE_Schedule) fName += ("_" + sche_names[selch]);
                                    if (n_frmRecipe_List.LOG_OPT_USE_UserInput && n_frmRecipe_List.LOG_OPT_USER_INPUT.Trim().Length > 0) fName += ("_" + n_frmRecipe_List.LOG_OPT_USER_INPUT);
                                    if (n_frmRecipe_List.LOG_OPT_USE_Time) fName += ("_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                                    m_Log_Opt_File[selch] = rgx.Replace(fName, "");

                                    SelectedStepInfoFile(selch, n_sRecipe_Path, work_names[selch]); //, m_Log_Opt_File[i]);
                                                                                                    //-
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("작업하실 채널을 먼저 선택하여 주십시오.", "작업 시작", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the channel you want to work on first.", "Start Work", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void Next_Step()
        {
            if (m_SelCh4Schedule == null)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("작업하실 채널을 먼저 선택하여 주십시오.", "다음 작업", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the channel you want to work on first.", "Next Step", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                return;
            }

            if (m_iCur_CH_NO >= 0)
            {
                for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                {
                    EndCurrentStep(m_iCur_CH_NO, eNUM_CutOFF_Type.NONE);
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("작업하실 채널을 먼저 선택하여 주십시오.", "다음 Step", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the channel you want to work on first.", "Next Step", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }


        }

        private void Schedule_Stop()
        {
            if (m_SelCh4Schedule == null)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("작업하실 채널을 먼저 선택하여 주십시오.", "작업 종료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the channel you want to work on first.", "Stop Work", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                return;
            }

            if (m_iCur_CH_NO >= 0)
            {
                for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                {
                    EndTest2ndStep(m_SelCh4Schedule[i], true);
                    // EndTest(m_SelCh4Schedule[i]);
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("작업하실 채널을 먼저 선택하여 주십시오.", "작업 종료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the channel you want to work on first.", "Stop Work", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
            //EndTest(m_iCur_CH_NO);
        }

        private void Show_About()
        {
            frmAbout n_frmAbout = new frmAbout(this);
            Set_Parent_Center_Location(n_frmAbout);
        }

        private void Set_Parent_Center_Location(Form n_SetForm)
        {
            Form n_Form = Application.OpenForms[n_SetForm.Name];

            Point n_MainCenter = MainForm_Center;

            if (n_Form != null)
            {
                n_Form.Location = new Point(n_MainCenter.X - (n_Form.Width / 2), n_MainCenter.Y - (n_Form.Height / 2));
                n_Form.Activate();
            }
            else
            {
                n_SetForm.StartPosition = FormStartPosition.Manual;
                n_SetForm.Location = new Point(n_MainCenter.X - (n_SetForm.Width / 2), n_MainCenter.Y - (n_SetForm.Height / 2));

                n_SetForm.Show();
            }
        }

        private void Mainframe_Shown(object sender, EventArgs e)
        {
            pn_ChannelDetail.AutoScrollPosition = new Point(0, 0);
        }


        // ------------------------------------------------
        // ghbaik
        // ------------------------------------------------
        private void SetTimer(int nid, int intv)
        {
            intv = (int)((double)intv / 100);  // 100ms --> 1 tick
            if (intv < 1) intv = 1;            // default : 100ms

            switch (nid)
            {
                case 2: t002_1000ms = new mtTimerVar(true, intv, 0); break;
                case 5: t005_30sec = new mtTimerVar(true, intv, 0); break;
            }
        }
        private void SetTimer10msTimer(int nid, int intv)
        {
            intv = (int)(intv / 10);
            if (intv < 0) intv = 1;

            switch (nid)
            {
                case 1: t001_10ms = new mtTimerVar(true, intv, 0); break;
                case 3: t003_100ms = new mtTimerVar(true, intv, 0); break;
                case 4: t004_100ms = new mtTimerVar(true, intv, 0); break;
            }
        }

        // ----------------------------------------
        // ghbaik
        // ----------------------------------------
        private void KillTimer(int nid)
        {
            switch (nid)
            {
                case 1: t001_10ms.Reset(); break;
                case 2: t002_1000ms.Reset(); break;
                case 3: t003_100ms.Reset(); break;
                case 4: t004_100ms.Reset(); break;
            }
        }

        // ----------------------------------------
        // ghbaik
        // ----------------------------------------
        //private async Task<bool> Connect_ABT(cls_devCyclerABT m_paraABT, int chcount)
        //private async void Connect_ABT(cls_devCyclerABT m_paraABT, int chcount)
        //private void Connect_ABT(cls_devCyclerABT m_paraABT)
        //{
        //    m_paraABT.CONnect();
        //}

        // --------------------------------------------
        // option :
        //        0 : NO Adding
        //        1 : interval
        //        2 : Eventually (이전 기록과의 차이)
        //        3 : 이전기록과의 차이를 기본시간으로 고정
        // --------------------------------------------
        public void AddTickStepAndTotalTime(int ch, byte option)
        {
            int boardid = Board_Ch_Mapping[ch];
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);
            int CurrentNo = 0;
            int intv = 1000;
            TimeSpan ts1 = new TimeSpan();
            TimeSpan ts2 = new TimeSpan();

            cls_devCyclerABT.struCyclerStatus cyInfo = new cls_devCyclerABT.struCyclerStatus();
            cls_stepInfo CurStInfo = new cls_stepInfo(this);

            cyInfo = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch];
            CurStInfo = m_ucStepInfo_List[ch];

            CurrentNo = CurStInfo.m_currentStepNo;
            intv = CurStInfo.m_steplist[CurrentNo].wIntv.wCond_Time;

            if (option == 0)
            {
                ts1 = cyInfo.OGTime_Step;
            }
            else if (option == 1)
            {
                ts1 = cyInfo.OGTime_Step.Add(new TimeSpan(0, 0, 0, 0, intv));
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime = DateTime.Now;
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime_Step = ts1;
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime_Step_Final = ts1;
            }
            else if (option == 2)
            {
                ts1 = DateTime.Now - cyInfo.OGTime;
                ts1 = cyInfo.OGTime_Step.Add(ts1);
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime_Step_Final = ts1;
            }
            else if (option == 3)
            {
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime_Step = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime_Step_Final;
                ts1 = cyInfo.OGTime_Step;
            }

            //m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime = DateTime.Now;
            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime_Step_4log = ts1;

            // --------------------
            // Total
            // --------------------
            if (option == 0)
            {
                ts2 = CurStInfo.OGTime_Total;
            }
            else if (option == 1)
            {
                ts2 = CurStInfo.OGTime_Total.Add(new TimeSpan(0, 0, 0, 0, intv));
                m_ucStepInfo_List[ch].TestReStartTime = DateTime.Now;
                m_ucStepInfo_List[ch].OGTime_Total = ts2;
                m_ucStepInfo_List[ch].OGTime_Total_Final = ts2;
            }
            else if (option == 2)
            {
                ts2 = DateTime.Now - CurStInfo.TestReStartTime;
                ts2 = CurStInfo.OGTime_Total.Add(ts2);
                m_ucStepInfo_List[ch].OGTime_Total_Final = ts2;
            }
            else if (option == 3)
            {
                m_ucStepInfo_List[ch].OGTime_Total = m_ucStepInfo_List[ch].OGTime_Total_Final;
                ts2 = CurStInfo.OGTime_Total;            
            }
                
            m_ucStepInfo_List[ch].OGTime_Total_4log = ts2;
        }

        // ---------------------------------------
        // ghbaik
        // ---------------------------------------
        private void TimerEvent10(object source, EventArgs e)
        {
            OnTick10ms?.Invoke();

            Stopwatch swatch = new System.Diagnostics.Stopwatch();
            swatch.Start();

            // -----------------------------
            // 
            // -----------------------------
            if (t001_10ms.enable)
            {
                t001_10ms.tick++;
                if (t001_10ms.tick >= t001_10ms.limit)
                {
                    t001_10ms.tick = 0;

                    // -----------------------------------
                    // code is here
                    // -----------------------------------
                    if (IsOnTesting != null && logCond != null)
                    {
                        if (IsOnTesting.Length > 0)
                        {
                            for (int i = 0; i < IsOnTesting.Length; i++)
                            {
                                if (IsOnTesting[i])
                                {
                                    try
                                    {
                                        if (m_ucStepInfo_List[i].isTempPaused)
                                        {
                                            // --------------------------------------------
                                            // 일시정지 상태에서는 data logging 하지 않는다. 
                                            // --------------------------------------------
                                            logBuff[i] = logCond[i];
                                        }
                                        else
                                        {
                                            if (logBuff[i] > 1) { logBuff[i]--; }
                                            else
                                            {
                                                AddTickStepAndTotalTime(i, logopt[i]);
                                                WriteBasicLog(i, "");                                              
                                                //WriteCyclerLog(i);
                                                if (logopt[i] == 0) logopt[i] = 1;

                                                logBuff[i] = logCond[i];
                                            }
                                        }
                                    }
                                    catch { }

                                }
                            }
                        }
                    }
                    // ------------------------------------------------
                    // 1.  Realtime Status values
                    // ------------------------------------------------
                }
            }

            // --------------------------------------
            // 1. Check Safety Condition
            // 2. Check AUX Safety/CutOff Condition
            // 3. Check DAU Safety/CutOff Condition
            // 4. Check BMS Safety/CutOff Condition
            // --------------------------------------
            if (t003_100ms.enable)
            {
                t003_100ms.tick++;
                if (t003_100ms.tick >= t003_100ms.limit)
                {
                    t003_100ms.tick = 0;

                    // -----------------------------------
                    // code is here
                    // -----------------------------------
                    if (IsOnTesting != null)
                    {
                        // -------------------------------------------
                        // AUX Checking
                        // -------------------------------------------
                        if (m_clsAppSet.Enable_Set.Enable_AUX)
                        {
                            cls_stepInfo mcurStInfo = new cls_stepInfo(this);

                            AUX_Volt_Recipe mAxVrecp = new AUX_Volt_Recipe();
                            AUX_Temp_Recipe mAxTrecp = new AUX_Temp_Recipe();

                            //int mstidx = 0;    // StepIndex
                            float value = 0;  // Measured
                            float valueL = 0;  // Lower
                            float valueH = 0;  // Higher
                            int midx = 0;

                            bool isNotTestinginAnyCh = true;

                            for (int mCh = 0; mCh < IsOnTesting.Length; mCh++)
                            {
                                if (IsOnTesting[mCh])
                                {
                                    isNotTestinginAnyCh = false;
                                    // -------------------------------
                                    // M_7017 Type AUX
                                    // -------------------------------
                                    try
                                    {
                                        if (m_ucAUX7019_List != null && m_AUXValue != null && m_auxType == AUX_TYPE.M_7017)
                                        {
                                            bool boolStepEnd = false;
                                            mcurStInfo = m_ucStepInfo_List[mCh];
                                            if (mcurStInfo.m_steplist[mcurStInfo.m_currentStepNo].lstAUXVolt != null)
                                            {
                                                Display_AUX_Data dpAux = new Display_AUX_Data();
                                                List<Display_AUX_Data> lstAux = new List<Display_AUX_Data>();

                                                if (mcurStInfo.m_steplist[mcurStInfo.m_currentStepNo].lstAUXVolt.Count() > 0)
                                                {
                                                    dpAux.AUX_Name = " AUX Max. V";
                                                    dpAux.AUX_Lower = "-";
                                                    dpAux.AUX_Upper = "-";
                                                    dpAux.AUX_Value = AUX_V_max.ToString("F4") + "V";
                                                    lstAux.Add(dpAux);

                                                    dpAux.AUX_Name = " AUX Min. V";
                                                    dpAux.AUX_Lower = "-";
                                                    dpAux.AUX_Upper = "-";
                                                    dpAux.AUX_Value = AUX_V_min.ToString("F4") + "V";
                                                    lstAux.Add(dpAux);

                                                    dpAux.AUX_Name = " AUX Avg. V";
                                                    dpAux.AUX_Lower = "-";
                                                    dpAux.AUX_Upper = "-";
                                                    dpAux.AUX_Value = AUX_V_avg.ToString("F4") + "V";
                                                    lstAux.Add(dpAux);
                                                }
                                                string chstr = "";
                                                for (int iaux = 0; iaux < m_AUXValue.Length; iaux++)
                                                {
                                                    if (iaux < m_voltcount)
                                                    {
                                                        for (int m = 0; m < m_AUX_ChCnt; m++)
                                                        {
                                                            // V : index 0,1    T:index 2,3
                                                            if (ChStartNo[m] > 0)
                                                            {
                                                                if (ChStartNo[m] > 0)
                                                                {
                                                                    if (iaux < ChStartNo[m]) { chstr = "Ch" + (m + 1).ToString(); break; }
                                                                }
                                                            }
                                                        }

                                                        dpAux.AUX_Name = chstr + " AUX Volt " + (iaux + 1).ToString("D2");
                                                        dpAux.AUX_Lower = " -";
                                                        dpAux.AUX_Upper = " -";
                                                        dpAux.AUX_Value = m_AUXValue[iaux].ToString("F4") + "V";
                                                    }
                                                    else
                                                    {
                                                        for (int m = 0; m < m_AUX_ChCnt; m++)
                                                        {
                                                            // V : index 0,1    T:index 2,3
                                                            if (ChStartNo[m + 2] > 0)
                                                            {
                                                                if (ChStartNo[m + 2] > 0)
                                                                {
                                                                    if (iaux < ChStartNo[m + 2]) { chstr = "Ch" + (m + 1).ToString(); break; }
                                                                }
                                                            }
                                                        }

                                                        dpAux.AUX_Name = chstr + " AUX Temp " + (iaux - m_voltcount + 1).ToString("D2");
                                                        dpAux.AUX_Lower = " -";
                                                        dpAux.AUX_Upper = " -";
                                                        dpAux.AUX_Value = m_AUXValue[iaux].ToString("F3") + "℃";
                                                    }
                                                    lstAux.Add(dpAux);
                                                }
                                                m_ucChannel_Status.Disp_AUX_Val = lstAux;

                                                #region 원래는 맞는 코드이나, 밸런싱 때문에 막아놓음.
                                                //for (int arcp = 0; arcp < mcurStInfo.m_steplist[mcurStInfo.m_currentStepNo].lstAUXVolt.Count(); arcp++)
                                                //{
                                                //    mAxVrecp = mcurStInfo.m_steplist[mcurStInfo.m_currentStepNo].lstAUXVolt[arcp];

                                                //    dpAux.AUX_Name = mAxVrecp.AUX_V_Recipe_Name;
                                                //    dpAux.AUX_Lower = mAxVrecp.AUX_V_Recipe_Lower.ToString("F4") + "V";
                                                //    dpAux.AUX_Upper = mAxVrecp.AUX_V_Recipe_Upper.ToString("F4") + "V";
                                                //    dpAux.AUX_Value = m_AUXValue[midx].ToString("F4") + "V";
                                                //    lstAux.Add(dpAux);

                                                //    #region Check AUX Cut-Off condition 
                                                //    if (mAxVrecp.AUX_V_Recipe_Use)
                                                //    {
                                                //        midx = mAxVrecp.AUX_V_Recipe_Idx;  // base 0
                                                //        value = -2000;   // 초기값으로 말도 않되는 값 부여해서 값이 계측되는지 확인
                                                //        if (midx <= m_AUXValue.Length)
                                                //        {
                                                //            value = (float)m_AUXValue[midx];
                                                //        }

                                                //        valueL = mAxVrecp.AUX_V_Recipe_Lower;
                                                //        valueH = mAxVrecp.AUX_V_Recipe_Upper;

                                                //        if ((value > -100.0f) && (value <= valueL  || value >= valueH))
                                                //        {
                                                //            // ------------------------------
                                                //            // CutOff 조건 만족
                                                //            // ------------------------------
                                                //            m_AuxEndStepNumber[mCh] = mAxVrecp.AUX_V_Recipe_Step_Index;
                                                //            EndCurrentStep(mCh, eNUM_CutOFF_Type.AUX_VOLTAGE);
                                                //            boolStepEnd = true;
                                                //            break;
                                                //        }
                                                //    }
                                                //    #endregion
                                                //}

                                                //m_ucChannel_Status.Disp_AUX_Val = lstAux;
                                                #endregion
                                                #region

                                                #endregion
                                            }

                                            if (!boolStepEnd)
                                            {
                                                if (mcurStInfo.m_steplist[mcurStInfo.m_currentStepNo].lstAUXTemp != null)
                                                {
                                                    Display_AUX_Data dpAux = new Display_AUX_Data();
                                                    List<Display_AUX_Data> lstAux = new List<Display_AUX_Data>();

                                                    for (int arcp = 0; arcp < mcurStInfo.m_steplist[mcurStInfo.m_currentStepNo].lstAUXTemp.Count(); arcp++)
                                                    {
                                                        mAxTrecp = mcurStInfo.m_steplist[mcurStInfo.m_currentStepNo].lstAUXTemp[arcp];

                                                        dpAux.AUX_Name = mAxTrecp.AUX_T_Recipe_Name;
                                                        dpAux.AUX_Lower = mAxTrecp.AUX_T_Recipe_Lower.ToString("F2") + "℃";
                                                        dpAux.AUX_Upper = mAxTrecp.AUX_T_Recipe_Upper.ToString("F2") + "℃";
                                                        dpAux.AUX_Value = m_AUXValue[midx].ToString("F3") + "℃";
                                                        lstAux.Add(dpAux);

                                                        #region Check AUX Cut-Off condition 
                                                        if (mAxTrecp.AUX_T_Recipe_Use)
                                                        {
                                                            midx = mAxTrecp.AUX_T_Recipe_Idx;  // base 0
                                                            value = -2000;   // 초기값으로 말도 않되는 값 부여해서 값이 계측되는지 확인
                                                            if (midx <= m_AUXValue.Length)
                                                            {
                                                                value = (float)m_AUXValue[midx];
                                                            }

                                                            valueL = mAxTrecp.AUX_T_Recipe_Lower;
                                                            valueH = mAxTrecp.AUX_T_Recipe_Upper;

                                                            if ((value > -100.0f) && (value < 100.0f) && (value <= valueL || value >= valueH))
                                                            {
                                                                // ------------------------------
                                                                // CutOff 조건 만족
                                                                // ------------------------------
                                                                m_AuxEndStepNumber[mCh] = mAxTrecp.AUX_T_Recipe_Step_Index;
                                                                EndCurrentStep(mCh, eNUM_CutOFF_Type.TEMPERATURE);
                                                                break;
                                                            }
                                                        }
                                                        #endregion
                                                    }

                                                    m_ucChannel_Status.Disp_AUX_Val = lstAux;
                                                    #region

                                                    #endregion
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Debug.WriteLine("Mainframe[TimerEvent10::1190] - " + ex.Message);
                                    }

                                    // -------------------------------
                                    // DAU Type AUX
                                    // -------------------------------
                                }
                            }

                            // -----------------------------------
                            // Test Ch이 없을때 AUX 표시
                            // -----------------------------------
                            //if (isNotTestinginAnyCh)
                            {
                                // -------------------------------
                                // M_7017 Type AUX
                                // -------------------------------
                                try
                                {
                                    string chstr = "";
                                    if (m_ucAUX7019_List != null && m_AUXValue != null && m_auxType == AUX_TYPE.M_7017)
                                    {
                                        Display_AUX_Data dpAux = new Display_AUX_Data();
                                        List<Display_AUX_Data> lstAux = new List<Display_AUX_Data>();

                                        if (m_voltcount > 0)
                                        {
                                            dpAux.AUX_Name = " AUX Max. V";
                                            dpAux.AUX_Lower = "-";
                                            dpAux.AUX_Upper = "-";
                                            dpAux.AUX_Value = AUX_V_max.ToString("F4") + "V";
                                            lstAux.Add(dpAux);

                                            dpAux.AUX_Name = " AUX Min. V";
                                            dpAux.AUX_Lower = "-";
                                            dpAux.AUX_Upper = "-";
                                            dpAux.AUX_Value = AUX_V_min.ToString("F4") + "V";
                                            lstAux.Add(dpAux);

                                            dpAux.AUX_Name = " AUX Avg. V";
                                            dpAux.AUX_Lower = "-";
                                            dpAux.AUX_Upper = "-";
                                            dpAux.AUX_Value = AUX_V_avg.ToString("F4") + "V";
                                            lstAux.Add(dpAux);
                                        }

                                        for (int iaux = 0; iaux < m_AUXValue.Length; iaux++)
                                        {
                                            if (iaux < m_voltcount)
                                            {
                                                for (int m = 0; m < m_AUX_ChCnt; m++)
                                                {
                                                    // V : index 0,1    T:index 2,3
                                                    if (ChStartNo[m] > 0)
                                                    {
                                                        if (ChStartNo[m] > 0)
                                                        {
                                                            if (iaux < ChStartNo[m]) { chstr = "Ch" + (m + 1).ToString(); break; }
                                                        }
                                                    }
                                                }

                                                dpAux.AUX_Name = chstr + " AUX Volt " + (iaux + 1).ToString("D2");
                                                dpAux.AUX_Lower = " -";
                                                dpAux.AUX_Upper = " -";
                                                dpAux.AUX_Value = m_AUXValue[iaux].ToString("F4") + "V";
                                            }
                                            else
                                            {
                                                for (int m = 0; m < m_AUX_ChCnt; m++)
                                                {
                                                    // V : index 0,1    T:index 2,3
                                                    if (ChStartNo[m+2] > 0)
                                                    {
                                                        if (ChStartNo[m+2] > 0)
                                                        {
                                                            if (iaux < ChStartNo[m+2]) { chstr = "Ch" + (m + 1).ToString(); break; }
                                                        }
                                                    }
                                                }

                                                dpAux.AUX_Name = chstr + " AUX Temp " + (iaux - m_voltcount + 1).ToString("D2");
                                                dpAux.AUX_Lower = " -";
                                                dpAux.AUX_Upper = " -";
                                                dpAux.AUX_Value = m_AUXValue[iaux].ToString("F3") + "℃";
                                            }
                                            lstAux.Add(dpAux);
                                        }
                                        m_ucChannel_Status.Disp_AUX_Val = lstAux;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Debug.WriteLine("Mainframe[TimerEvent10::1239] - " + ex.Message);
                                }
                            }
                        }
                    }
                }
            }

            // ----------------------------
            // Safety Check
            // ----------------------------
            if (t004_100ms.enable)
            {
                t004_100ms.tick++;
                if (t004_100ms.tick >= t004_100ms.limit)
                {
                    t004_100ms.tick = 0;

                    // -----------------------------------
                    // code is here
                    // -----------------------------------
                    if (IsOnTesting != null)
                    {
                        // -------------------------------------------
                        // Check STep running condition
                        // -------------------------------------------
                        if (IsOnTesting.Length > 0)
                        {
                            for (int mch = 0; mch < IsOnTesting.Length; mch++)
                            {
                                if (IsOnTesting[mch])
                                {
                                    CheckSafetyCondition(mch);
                                }
                                else
                                {
                                    int boardid = Board_Ch_Mapping[mch];  // ghbaik
                                    int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(mch);  // ghbaik2
                                    if (m_ucCycler_ABT_List[boardid].m_ChStatusList != null)
                                    {
                                        if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmCode != 0)
                                        {
                                            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmCode = 0;
                                            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].StatusCodeString = "0(OK)";

                                            Display_Channel_Status m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(mch);
                                            m_dispChStatus.ch_s_Exist_Alarm = false;
                                            m_ucChannel_Status.Set_Disp_CH_Status(mch, m_dispChStatus);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (swatch.IsRunning)
            {
                swatch.Stop();
                if (swatch.ElapsedMilliseconds > 10)
                {
                    Debug.WriteLine("Timer  10ms Elasped : " + swatch.ElapsedMilliseconds.ToString() + " msec");
                }
            }

        }

        private async void TimerEvent100(object source, EventArgs e)
        {
            bool bPing = false;

            OnTick100ms?.Invoke();

            // -----------------------------
            // 
            // -----------------------------
            //Stopwatch swatch = new System.Diagnostics.Stopwatch();
            //swatch.Start();

            try
            {
                // -------------------------------------
                // 1 sec scheduler
                // -------------------------------------
                if (t002_1000ms.enable)
                {
                    t002_1000ms.tick++;
                    if (t002_1000ms.tick >= t002_1000ms.limit)
                    {
                        t002_1000ms.tick = 0;

                        // -----------------------------------
                        // code is here
                        // -----------------------------------

                        // ------------------------------------------------
                        // 1. Check cycler connection 
                        // ------------------------------------------------
                        int bdcount = m_ucBoard_Status.GetBoardCount();
                        Display_Board_Status bdstatus;

                        // ------------------------------------------------
                        // Build/Modify Board & Channel List
                        // ------------------------------------------------
                        // When Loading form
                        //bool PingisReady = false;
                        // ------------------------------------------------
                        // 3. Display Board Status
                        // ------------------------------------------------                        
                        for (int i = 0; i < bdcount; i++)
                        {                            
                            bdstatus = m_ucBoard_Status.GetBoardStatus(i);

                            // 10초에 한번씩 재연결 시도?
                            //if (m_ucCycler_ABT_List[i].dummycount > 10) m_ucCycler_ABT_List[i].dummycount = 0;

                            m_ucCycler_ABT_List[i].strTCPIP = m_clsSys_Set.m_Sys_BD[i].BD_IP;
                            m_ucCycler_ABT_List[i].strTCPPort = m_clsSys_Set.m_Sys_BD[i].BD_TCP_Port;


                            //PingisReady = false;
                            bPing = m_ucCycler_ABT_List[i].isSocketConnected();
                            if (!bPing && DUPExecution)
                            {
                                for (int i2 = 0; i2 < m_ucCycler_ABT_List[i].ChannelCount; i2++)
                                {
                                    if (IsOnTesting.Length > (m_ucCycler_ABT_List[i].ChannelStartIndex + i2))
                                    {
                                        if (IsOnTesting[m_ucCycler_ABT_List[i].ChannelStartIndex + i2])
                                        {
                                            IsOnTesting[m_ucCycler_ABT_List[i].ChannelStartIndex + i2] = false;
                                            EndTest(m_ucCycler_ABT_List[i].ChannelStartIndex + i2);
                                        }
                                    }
                                }

                                m_ucCycler_ABT_List[i].isAlived = false;
                                m_ucCycler_ABT_List[i].isConnected = false;

                                // ----------------------
                                // Cycler info. Display
                                // ----------------------
                                bdstatus.bd_s_No = i + 1;
                                bdstatus.bd_s_Conected = false;
                                bdstatus.bd_s_CH_Cnt = m_clsSys_Set.m_Sys_BD[i].BD_CH_Cnt; //GHBAIK
                                                                                           //bdstatus.bd_s_CH_Cnt = 0;
                                bdstatus.bd_s_IP_Addr = m_ucCycler_ABT_List[i].strTCPIP;
                                bdstatus.bd_s_CH_Work_Cnt = 0;
                                bdstatus.bd_s_CH_Wait_Cnt = bdstatus.bd_s_CH_Cnt;
                                m_ucBoard_Status.Set_Disp_BD_Status(i, bdstatus);


                                // ----------------------
                                // Check network is alive
                                // ----------------------
                                if (await m_ucCycler_ABT_List[i].PingMs(3))
                                {
                                    m_ucCycler_ABT_List[i].CONnect();

                                    if (m_TimeAdjust_4_Ujin) m_ucCycler_ABT_List[i].MakeABTSetTimePacket();

                                    // Safety Checking
                                    SetTimer10msTimer(4, 500);  // 500 msec
                                }

                            }
                            else
                            {

                                if (!bdstatus.bd_s_Conected)
                                {
                                    if (await m_ucCycler_ABT_List[i].PingMs(3))
                                    {
                                        m_ucCycler_ABT_List[i].CONnect();

                                        if (m_TimeAdjust_4_Ujin) m_ucCycler_ABT_List[i].MakeABTSetTimePacket();

                                        // Safety Checking
                                        SetTimer10msTimer(4, 500);  // 500 msec
                                    }
                                }
                                

                                // ----------------------
                                // Cycler info. Display
                                // ----------------------
                                bdstatus.bd_s_No = i + 1;
                                bdstatus.bd_s_Conected = m_ucCycler_ABT_List[i].isConnected;
                                bdstatus.bd_s_CH_Cnt = m_clsSys_Set.m_Sys_BD[i].BD_CH_Cnt; //GHBAIK
                                                                                           //bdstatus.bd_s_CH_Cnt = 0;
                                bdstatus.bd_s_IP_Addr = m_ucCycler_ABT_List[i].strTCPIP;


                                // ---------------------------------
                                // WOrking Channel & Waiting Channel
                                // ---------------------------------
                                //int interch = 0;  // ghbaik2

                                bdstatus.bd_s_CH_Work_Cnt = 0;
                                for (int m = 0; m < m_clsSys_Set.m_Sys_BD[i].BD_CH_Cnt; m++)
                                {
                                    // 전압이 1V보다 크다면 배터리가 연결되어 있는것으로 판단.
                                    if (m_ucCycler_ABT_List[i].m_ChStatusList != null)
                                    {
                                        if (m_ucCycler_ABT_List[i].m_ChStatusList[m].Current_V > 1.0)
                                        {
                                            // 동작 채널수
                                            //bdstatus.bd_s_CH_Cnt++;

                                            if (m_ucCycler_ABT_List[i].m_ChStatusList[m].m_step.steptype != cls_stepInfo.enumStepType.STANDBY &&
                                                m_ucCycler_ABT_List[i].m_ChStatusList[m].m_step.steptype != cls_stepInfo.enumStepType.WORK_END)
                                            {
                                                // 사용 채널수
                                                bdstatus.bd_s_CH_Work_Cnt++;
                                            }
                                        }
                                    }
                                }
                                //interch += m_clsSys_Set.m_Sys_BD[i].BD_CH_Cnt;
                                // -----------------------------------
                                bdstatus.bd_s_CH_Wait_Cnt = bdstatus.bd_s_CH_Cnt - bdstatus.bd_s_CH_Work_Cnt;

                                m_ucBoard_Status.Set_Disp_BD_Status(i, bdstatus);
                            }

                        }

                        // ------------------------------------------------
                        // 4. Mapping Boards to Channels
                        // ------------------------------------------------
                        int ch_c_idx = 0;

                        // ------------------------------------------------
                        // 5. Display Channel Status 
                        // ------------------------------------------------
                        int idx_chTotal = 0;
                        int mch = 0;
                        Display_Channel_Status m_dispChStatus = new Display_Channel_Status();
                        for (int i = 0; i < bdcount; i++)
                        {
                            for (int m = 0; m < m_clsSys_Set.m_Sys_BD[i].BD_CH_Cnt; m++)
                            {
                                mch = idx_chTotal + m;
                                m_dispChStatus = SetChannelStatus(idx_chTotal + m);
                                m_ucChannel_Status.Set_Disp_CH_Status(mch, m_dispChStatus);
                            }

                            idx_chTotal += m_clsSys_Set.m_Sys_BD[i].BD_CH_Cnt;

                            for (int m = ch_c_idx; m < idx_chTotal; m++)
                            {
                                Board_Ch_Mapping[m] = i;
                            }
                            ch_c_idx = idx_chTotal;

                        }

                        // ------------------------------------
                        // 6. Real Time Graph (Cycler)
                        // ------------------------------------
                        if (m_bGraph_RT_Cycler)
                        {
                            if (m_Graph_RT_Cycler != null)
                            {
                                int boardid = Board_Ch_Mapping[m_iCur_CH_NO];  // ghbaik
                                int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(m_iCur_CH_NO);  // ghbaik2
                                double vvalue = 0;
                                double ivalue = 0;
                                double cvalue = 0;

                                #region LoadValues
                                //try
                                //{
                                //    if (m_Graph_RT_Cycler.FirstTime)
                                //    {
                                //        m_Graph_RT_Cycler.FirstTime = false;

                                //        System.IO.FileInfo fi = new FileInfo(logCyclerPath[m_iCur_CH_NO]);
                                //        if (fi.Exists)
                                //        {
                                //            string rln = "";

                                //            FileStream fstr = new FileStream(logCyclerPath[m_iCur_CH_NO], FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                                //            using (StreamReader sr = new StreamReader(fstr, System.Text.Encoding.UTF8))
                                //            {
                                //                while ((rln = sr.ReadLine()) != null)
                                //                {
                                //                    var packetlist = rln.Split(',');
                                //                    if (packetlist.Count() > 7)
                                //                    {
                                //                        if (double.TryParse(packetlist[3], out vvalue) &&
                                //                            double.TryParse(packetlist[4], out ivalue) &&
                                //                            double.TryParse(packetlist[5], out cvalue))
                                //                        {
                                //                            m_Graph_RT_Cycler.Add_Value(vvalue, ivalue, cvalue);
                                //                        }
                                //                    }
                                //                }
                                //            }
                                //        }

                                //    }
                                //}
                                //catch (Exception ex)
                                //{
                                //    Debug.WriteLine("File:" + ex.Message);
                                //}
                                #endregion

                                try
                                {                                     
                                    if (m_ucCycler_ABT_List[boardid].m_ChStatusList != null)
                                    {
                                        vvalue = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V;
                                        ivalue = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I;
                                        cvalue = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_Q;
                                    }
                                    m_Graph_RT_Cycler.Add_Value(vvalue, ivalue, cvalue);
                                }
                                catch (Exception ex)
                                {
                                    Debug.WriteLine("Mainframe[TimerEvent100::1467] - " + ex.Message);
                                }
                            }
                        }


                        // ------------------------------------
                        // 7. Renew Information
                        // ------------------------------------
                        if (m_clsAppSet.Enable_Set.Enable_AUX && m_AUXValue != null)
                        {
                            CalcAUXMinMax();
                        }

                        for (int i = 0; i < idx_chTotal; i++)
                        {
                            // ---------------------
                            // Finalization
                            // ---------------------
                            if (IsActivateEnding[i] > 0) IsActivateEnding[i]++;
                            if (IsActivateEnding[i] > 1)
                            {
                                IsActivateEnding[i] = 0;
                                EndTest2ndStep(i, false);
                            }

                            // ---------------------
                            // Renew Ch information
                            // ---------------------
                            ReNewChDispInformation(i);

                            if (m_timelimit[i] > 0)
                            {
                                m_timelimit[i]--;
                                if (m_timelimit[i] == 0)
                                {
                                    int curno = m_ucStepInfo_List[i].m_currentStepNo;
                                    if (m_ucStepInfo_List[i].m_steplist[curno].acia_status == cls_stepInfo.StepACIA.MBT_ON ||
                                        m_ucStepInfo_List[i].m_steplist[curno].acia_status == cls_stepInfo.StepACIA.MBT_ON_W_CYCLER)
                                    {
                                        m_ucMbT_List[i].DisCoNnect();
                                    }
                                    else
                                    {
                                        m_ucMcz_List[i].StopSerial();
                                    }

                                    EndCurrentStep(i, eNUM_CutOFF_Type.NONE);
                                }
                            }
                            if (m_timelimitSUB[i] > 0)
                            {
                                m_timelimitSUB[i]--;
                                if (m_timelimitSUB[i] == 0)
                                {
                                    int curno = m_ucStepInfo_List[i].m_currentStepNo;
                                    if (m_ucStepInfo_List[i].m_steplist[curno].acia_status == cls_stepInfo.StepACIA.MBT_ON ||
                                        m_ucStepInfo_List[i].m_steplist[curno].acia_status == cls_stepInfo.StepACIA.MBT_ON_W_CYCLER)
                                    {
                                        m_ucMbT_List[i].DisCoNnect();
                                    }
                                    else
                                    {
                                        m_ucMcz_List[i].StopSerial();
                                    }
                                }
                            }


                            // -----------------------------------
                            // Balancing 조건이 맞으면 할것.
                            // -----------------------------------
                            if (m_clsAppSet.Enable_Set.Enable_AUX && m_AUXValue != null)
                            {
                                try { DoBalacing(i); }
                                catch { }
                            }
                        }

                        // -----------------------------------
                        // ghbaik
                        // --------
                        // channel error array
                        // -----------------------------------
                        if (m_error == null)
                        {
                            m_error = new int[idx_chTotal];
                            for (int i2 = 0; i2 < idx_chTotal; i2++) m_error[i2] = 0;
                        }
                        else if (m_error.Length != idx_chTotal)
                        {
                            m_error = new int[idx_chTotal];
                            for (int i2 = 0; i2 < idx_chTotal; i2++) m_error[i2] = 0;
                        }


                        // ------------------------------------
                        // Check AUX Connection
                        // ------------------------------------                        
                        if (m_clsAppSet.Enable_Set.Enable_AUX)
                        {
                            if (m_ucAUX7019_List != null && m_auxType == AUX_TYPE.M_7017)
                            {
                                if (m_ucAUX7019_List.Count > 0)
                                {
                                    for (int i = 0; i < m_ucAUX7019_List.Count; i++)
                                    {
                                        if (!m_ucAUX7019_List[i].isConnected) { m_ucAUX7019_List[i].StartSerial(); }
                                    }


                                    // ------------------------------------
                                    // Checking AUX CutOff Condition
                                    // ------------------------------------
                                }
                            }

                            
                        }


                        DUPExecution = true;


                    }
                }

                // --------------------------
                // 30 sec
                // --------------------------
                if (t005_30sec.enable)
                {
                    t005_30sec.tick++;
                    if (t005_30sec.tick >= t005_30sec.limit)
                    {
                        t005_30sec.tick = 0;
                        for (int mCh = 0; mCh < IsOnTesting.Length; mCh++)
                        {
                            if (IsOnTesting[mCh])
                            {
                                if (!tos_iswritting)
                                {
                                    WriteTOSLog(mCh);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Mainframe[TimerEvent100::1532] - " + ex.Message);
            }

            //if (swatch.IsRunning)
            //{
            //    swatch.Stop();
            //    if (swatch.ElapsedMilliseconds > 100)
            //    {
            //        Debug.WriteLine("Timer 100ms Elasped : " + swatch.ElapsedMilliseconds.ToString() + " msec");
            //    }
            //}
        }

        
        // ------------------------------------
        //
        // ------------------------------------
        //private async void LoadRTGraph(int c_ch)
        //{
        //    int boardid = Board_Ch_Mapping[m_iCur_CH_NO];  // ghbaik
        //    int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(m_iCur_CH_NO);  // ghbaik2
        //    double vvalue = 0;
        //    double ivalue = 0;
        //    double cvalue = 0;

        //    try
        //    {
        //        if (m_Graph_RT_Cycler.FirstTime)
        //        {
        //            m_Graph_RT_Cycler.FirstTime = false;

        //            System.IO.FileInfo fi = new FileInfo(logCyclerPath[m_iCur_CH_NO]);
        //            if (fi.Exists)
        //            {
        //                string rln = "";

        //                FileStream fstr = new FileStream(logCyclerPath[m_iCur_CH_NO], FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        //                using (StreamReader sr = new StreamReader(fstr, System.Text.Encoding.UTF8))
        //                {
        //                    while ((rln = sr.ReadLine()) != null)
        //                    {
        //                        var packetlist = rln.Split(',');
        //                        if (packetlist.Count() > 7)
        //                        {
        //                            if (double.TryParse(packetlist[3], out vvalue) &&
        //                                double.TryParse(packetlist[4], out ivalue) &&
        //                                double.TryParse(packetlist[5], out cvalue))
        //                            {
        //                                m_Graph_RT_Cycler.Add_Value(vvalue, ivalue, cvalue);
        //                            }
        //                        }
        //                    }
        //                }
        //            }

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine("File:" + ex.Message);
        //    }
        //}

        // ------------------------------------
        // ghbaik
        // chidx : 0~ (base 0)
        // ------------------------------------
        private void ReNewChInfo4Pattern(int chidx)
        {
            if ((m_iCur_CH_NO >= 0) && (m_iCur_CH_NO == chidx))
            {
                Display_Channel_Status m_dispChStatus = new Display_Channel_Status();
                m_dispChStatus = SetChannelStatus(chidx);
                m_ucChannel_Status.Set_Disp_CH_Status(chidx, m_dispChStatus);
                m_ucChannel_Status.Display_Data_ChOnly(chidx);

                ReNewChDispInformation(chidx);
            }

        }


        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void ReNewChDispInformation(int chidx)
        {
            Set_Group_Ch_No(chidx);

            if (chidx >= 0)
            {
                //STEP_TYPE sttype = STEP_TYPE.NONE;
                //int rchno = 0;
                int m_cstepidx = 0;

                int boardid = Board_Ch_Mapping[chidx];  // ghbaik
                int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(chidx);  // ghbaik2

                // ghbaik2
                //if (m_ucBoard_Status.GetBoardConnectivity(boardid))
                //{
                //    bt_CH_Work_Start.Enabled = true;
                //    bt_CH_Work_End.Enabled = true;
                //    bt_CH_Work_Schedule.Enabled = true;
                //    bt_CH_Next_Step.Enabled = true;
                //    bt_CH_Graph_RT_Cycler.Enabled = true;
                //    bt_CH_Graph_RT_ACIA.Enabled = true;

                //    m_ucChannel_Status.SetPopupEnabledStatus(true);
                //}
                //else
                //{
                //    bt_CH_Work_Start.Enabled = false;
                //    bt_CH_Work_End.Enabled = false;
                //    bt_CH_Work_Schedule.Enabled = false;
                //    bt_CH_Next_Step.Enabled = false;
                //    bt_CH_Graph_RT_Cycler.Enabled = false;
                //    bt_CH_Graph_RT_ACIA.Enabled = false;

                //    m_ucChannel_Status.SetPopupEnabledStatus(false);
                //}

                //bt_CH_Work_Start.Enabled = true;

                if (!IsOnTesting[chidx])
                {
                    if (chidx == m_iCur_CH_NO)
                    {
                        Disp_Chanel_InitInfo(chidx);  // ghbaik
                    }
                    return;
                }


                try
                {
                    // rchno = chidx - m_ucCycler_ABT_List[boardid].ChannelStartIndex;
                    m_cstepidx = m_ucStepInfo_List[chidx].m_currentStepNo;

                    //Debug.WriteLine("1779 ----->>> rchno=" + rchno.ToString() + " ,chidx=" + chidx.ToString() + ", m_Cur_BD_idx=" + boardid.ToString() + ", m_ucCycler_ABT_List[m_Cur_BD_idx].ChannelStartIndex=" + m_ucCycler_ABT_List[m_Cur_BD_idx].ChannelStartIndex);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Mainframe[RenewChDisp::1783] - " + ex.Message);
                }

                // -------------------------------------------------------
                //public int CH_NO;               // 호출된 CH 번호
                // -------------------------------------------------------
                m_CurChStatusInfo.CH_NO = chidx + 1;

                // -------------------------------------------------------
                //public STEP_TYPE CH_StepType;   // 작업 Type
                // -------------------------------------------------------
                try
                {
                    m_CurChStatusInfo.CH_isChamberWarming = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_ChamberWarming;
                    // -------------------------------------------------------
                    // Paused?
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_isPaused = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].isPaused;

                    m_CurChStatusInfo.CH_STepMode = STEP_MODE.NONE;
                    switch (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype)
                    //switch (m_ucStepInfo_List[chidx].m_steplist[m_cstepidx].steptype)
                    {
                        case cls_stepInfo.enumStepType.CYCLE_START: m_CurChStatusInfo.CH_StepType = STEP_TYPE.CYCLE_START; break;
                        case cls_stepInfo.enumStepType.CYCLE_END: m_CurChStatusInfo.CH_StepType = STEP_TYPE.CYCLE_END; break;

                        case cls_stepInfo.enumStepType.Charge:
                            //case cls_stepInfo.enumStepType.UDDS_CHARGE:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.CHARGE;
                            switch (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode)
                            {
                                case cls_stepInfo.enumStepMode.CC: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CC; break;
                                case cls_stepInfo.enumStepMode.CV: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CV; break;
                                case cls_stepInfo.enumStepMode.CP: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CP; break;
                                case cls_stepInfo.enumStepMode.CR: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CR; break;
                                case cls_stepInfo.enumStepMode.CCCV: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CCCV; break;
                                case cls_stepInfo.enumStepMode.CPCV_CP: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CPCV; break;
                                case cls_stepInfo.enumStepMode.CPCV_CV: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CPCV; break;
                            }
                            break;

                        case cls_stepInfo.enumStepType.Discharge:
                            //case cls_stepInfo.enumStepType.UDDS_DISCHARGE:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.DISCHARGE;
                            switch (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode)
                            {
                                case cls_stepInfo.enumStepMode.CC: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CC; break;
                                case cls_stepInfo.enumStepMode.CV: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CV; break;
                                case cls_stepInfo.enumStepMode.CP: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CP; break;
                                case cls_stepInfo.enumStepMode.CR: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CR; break;
                                case cls_stepInfo.enumStepMode.CCCV: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CCCV; break;
                                case cls_stepInfo.enumStepMode.CPCV_CP: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CPCV; break;
                                case cls_stepInfo.enumStepMode.CPCV_CV: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CPCV; break;
                            }
                            break;

                        // ghbaik
                        case cls_stepInfo.enumStepType.Pattern:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.PATTERN;
                            switch (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode)
                            {
                                case cls_stepInfo.enumStepMode.CC: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CC; break;
                                case cls_stepInfo.enumStepMode.CP: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CP; break;
                                case cls_stepInfo.enumStepMode.CR: m_CurChStatusInfo.CH_STepMode = STEP_MODE.CR; break;
                                default: m_CurChStatusInfo.CH_STepMode = STEP_MODE.NONE; break;
                            }
                            break;

                        case cls_stepInfo.enumStepType.Rest:
                            //case cls_stepInfo.enumStepType.UDDS_REST:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.REST; break;

                        case cls_stepInfo.enumStepType.MBT:
                        case cls_stepInfo.enumStepType.MCZ:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.ACIA; break;

                        case cls_stepInfo.enumStepType.STANDBY:
                        case cls_stepInfo.enumStepType.STANDBY_wALARM:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.NONE; break;

                        case cls_stepInfo.enumStepType.OCV:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.OCV; break;  // ghbaik

                        case cls_stepInfo.enumStepType.InsulationTest:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.INSULATE; break;

                        case cls_stepInfo.enumStepType.Pause:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.PAUSE; break;

                        case cls_stepInfo.enumStepType.Ready:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.READY; break;

                        case cls_stepInfo.enumStepType.Wait_Charge:
                        case cls_stepInfo.enumStepType.Wait_Discharge:
                        case cls_stepInfo.enumStepType.Wait_InsulTest:
                        case cls_stepInfo.enumStepType.Wait_MBT:
                        case cls_stepInfo.enumStepType.Wait_MCZ:
                        case cls_stepInfo.enumStepType.Wait_OCV:
                        case cls_stepInfo.enumStepType.Wait_Pattern:
                        case cls_stepInfo.enumStepType.Wait_Rest:
                        case cls_stepInfo.enumStepType.Wait_Pause:
                        case cls_stepInfo.enumStepType.Wait_Ready:
                            m_CurChStatusInfo.CH_StepType = STEP_TYPE.WAIT; break;
                    }
                }
                catch { }

                // -------------------------------------------------------
                //public string CH_Code;          // 동작 Code
                // -------------------------------------------------------
                try
                {
                    m_CurChStatusInfo.CH_Code = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].StatusCodeString;

                    //if (m_ucCycler_ABT_List[m_Cur_BD_idx].m_ChStatusList[rchno].StatusCode == 0)
                    //{
                    //    // m_CurChStatusInfo.CH_Code = m_ucCycler_ABT_List[m_Cur_BD_idx].m_ChStatusList[rchno].StatusCode.ToString() + "(정상)";
                    //    m_CurChStatusInfo.CH_Code = m_ucCycler_ABT_List[m_Cur_BD_idx].m_ChStatusList[rchno].StatusCode.ToString() + "(OK)";
                    //}
                    //else
                    //{
                    //    m_CurChStatusInfo.CH_Code = m_ucCycler_ABT_List[m_Cur_BD_idx].m_ChStatusList[rchno].StatusCode.ToString();
                    //}
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Mainframe[RenewChDisp::1903] - " + ex.Message);
                    Debug.WriteLine("1888      >>> rchno=" + bzch.ToString() + " ,chidx=" + chidx.ToString() + ", boardidx=" + boardid.ToString());
                }

                // -------------------------------------------------------
                // public DateTime CH_Total_Time;      // 공정 진행 시간
                // -------------------------------------------------------
                // totaltime은 검사시작할때 처음 기록하고 업데이트 하지 않는다. --

                try
                {
                    //Display_Channel_Status dcs = new Display_Channel_Status();
                    //dcs = m_ucChannel_Status.Get_Disp_CH_Status(chidx);

                    // -------------------------------------------------------
                    //public DateTime CH_Step_Time;       // Step 진행 시간
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Step_Time = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].StepTime;
                    m_CurChStatusInfo.CH_Spent_Time = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime_Step; //.SpentTime;
                    // m_CurChStatusInfo.CH_Step_Time = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].StartTime;
                    // m_CurChStatusInfo.CH_Step_Time = m_ucStepInfo_List[chidx].m_steplist[m_cstepidx].starttime;
                    //m_CurChStatusInfo.CH_Step_Time = dcs.ch_s_Step_Start_Time;

                    // m_CurChStatusInfo.CH_Total_Time = m_ucStepInfo_List[chidx].TestStartTime;
                    m_CurChStatusInfo.CH_Total_Time = m_ucStepInfo_List[chidx].TestReStartTime;
                    m_CurChStatusInfo.CH_TotSpent_Time = m_ucStepInfo_List[chidx].OGTime_Total; //.TestSpentTime;

                    // -------------------------------------------------------
                    //public int CH_Total_Cycle;
                    // -------------------------------------------------------
                    // ghbaik
                    //int m_curidx = m_ucStepInfo_List[chidx].m_depthCycle - 1;
                    //if (m_curidx < 0) m_curidx = 0;

                    m_CurChStatusInfo.CH_Total_Cycle = m_ucStepInfo_List[chidx].m_totCycle; 

                    // -------------------------------------------------------
                    //public int CH_Cur_Cycle;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Cur_Cycle = m_ucStepInfo_List[chidx].m_curCycle; // m_cstepidx + 1;

                    // -------------------------------------------------------
                    //public int CH_Total_Step;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Total_Step = m_ucStepInfo_List[chidx].m_steplist.Count();

                    // -------------------------------------------------------
                    //public int CH_Cur_Step;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Cur_Step = m_cstepidx + 1;

                    // -------------------------------------------------------
                    //public int CH_Volt;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Volt = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V;

                    // -------------------------------------------------------
                    //public int CH_Curr;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Curr = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I;

                    // -------------------------------------------------------
                    //public int CH_Capa;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Capa = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_Q; // .Current_Q;

                    // -------------------------------------------------------
                    //public int CH_Char_Capa;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Char_Capa = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurrentCha_Q;

                    // -------------------------------------------------------
                    //public int CH_Disc_Capa;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Disc_Capa = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurrentDisch_Q;

                    // -------------------------------------------------------
                    //public int CH_Energy;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Energy = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_E; //.Current_E;

                    // -------------------------------------------------------
                    //public int CH_Charge_wh;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Charge_wh = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurrentCha_E;

                    // -------------------------------------------------------
                    //public int CH_Discharge_wh;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Discharge_wh = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurrentDischa_E;

                    // -------------------------------------------------------
                    //public int CH_Power;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Power = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_P;


                    // -------------------------------------------------------
                    //public int CH_Temperature;
                    // -------------------------------------------------------
                    m_CurChStatusInfo.CH_Temperature = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T;

                    // -------------------------------------------------------
                    //public int CH_Frequency;
                    // -------------------------------------------------------
                    if (typelistacir[chidx] == 1) m_CurChStatusInfo.CH_Frequency = m_ucMbT_List[chidx].MeasureData.freq;
                    else if (typelistacir[chidx] == 2) m_CurChStatusInfo.CH_Frequency = m_ucMcz_List[chidx].MeasureData.freq;
                    else m_CurChStatusInfo.CH_Frequency = -1;

                    // -------------------------------------------------------
                    //public int CH_IM;
                    // -------------------------------------------------------
                    if (typelistacir[chidx] == 1) m_CurChStatusInfo.CH_IM = m_ucMbT_List[chidx].MeasureData.IM * 1000.0;
                    else if (typelistacir[chidx] == 2) m_CurChStatusInfo.CH_IM = m_ucMcz_List[chidx].MeasureData.IM * 1000.0;
                    else m_CurChStatusInfo.CH_IM = 0; // -1;
                    //m_CurChStatusInfo.CH_IM = m_ucMbT_List[chidx].MeasureData.IM; // m_ucCycler_ABT_List[m_Cur_BD_idx].m_ChStatusList[rchno].Acia_Im;

                    // -------------------------------------------------------
                    //public int CH_RE;
                    // -------------------------------------------------------
                    if (typelistacir[chidx] == 1) m_CurChStatusInfo.CH_RE = m_ucMbT_List[chidx].MeasureData.RE * 1000.0;
                    else if (typelistacir[chidx] == 2) m_CurChStatusInfo.CH_RE = m_ucMcz_List[chidx].MeasureData.RE * 1000.0;
                    else m_CurChStatusInfo.CH_RE = 0; // -1;
                    //m_CurChStatusInfo.CH_RE = m_ucMbT_List[chidx].MeasureData.RE; // m_ucCycler_ABT_List[m_Cur_BD_idx].m_ChStatusList[rchno].Acia_Re;

                    // -------------------------------------------------------
                    //public int CH_RS;
                    // -------------------------------------------------------
                    if (typelistacir[chidx] == 1) m_CurChStatusInfo.CH_RS = m_ucMbT_List[chidx].MeasureData.Rs * 1000.0;
                    else if (typelistacir[chidx] == 2) m_CurChStatusInfo.CH_RS = m_ucMcz_List[chidx].MeasureData.Rs * 1000.0;
                    else m_CurChStatusInfo.CH_RS = 0; // -1;
                    //m_CurChStatusInfo.CH_RS = m_ucMbT_List[chidx].MeasureData.Rs; // m_ucCycler_ABT_List[m_Cur_BD_idx].m_ChStatusList[rchno].Acia_Rs;

                    // -------------------------------------------------------
                    //public int CH_RCT;
                    // -------------------------------------------------------
                    if (typelistacir[chidx] == 1) m_CurChStatusInfo.CH_RCT = m_ucMbT_List[chidx].MeasureData.Rct * 1000.0;
                    else if (typelistacir[chidx] == 2) m_CurChStatusInfo.CH_RCT = m_ucMcz_List[chidx].MeasureData.Rct * 1000.0;
                    else m_CurChStatusInfo.CH_RCT = 0; // -1;
                    //m_CurChStatusInfo.CH_RCT = m_ucMbT_List[chidx].MeasureData.Rct; // m_ucCycler_ABT_List[m_Cur_BD_idx].m_ChStatusList[rchno].Acia_Rct;


                    m_CurChStatusInfo.Work_Name = work_names[chidx];
                    // m_CurChStatusInfo.Schedule_Name = sche_names[chidx];
                    m_CurChStatusInfo.Schedule_Name = Path.GetFileNameWithoutExtension(sche_names[chidx]);
                    //m_CurChStatusInfo.Schedule_Path = Recipe_Files[chidx];

                    // -------------------------------------------------------
                    //public string Schedule_Name;
                    // -------------------------------------------------------
                    // 시험 시작시에 초기화하고, 건들지 않는다.
                    if (chidx == m_iCur_CH_NO)
                    {
                        Disp_Chanel_Info(m_CurChStatusInfo);
                    }
                    //else
                    //{
                    //    //Disp_Chanel_InitInfo(chidx);
                    //}
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Mainframe[RenewChDisp::2058] - " + ex.Message);
                    //Debug.WriteLine("2037      >>> rchno=" + rchno.ToString() + " ,chidx=" + chidx.ToString() + ", m_Cur_BD_idx=" + m_Cur_BD_idx.ToString() + ", m_ucCycler_ABT_List[m_Cur_BD_idx].ChannelStartIndex ?");
                }
            }
        }


        // ------------------------------------
        // ghbaik
        // ------------------------------------       
        private void ReNewBoardInformation()
        {
            // ------------------------------------------------
            // 1. Check cycler connection 
            // ------------------------------------------------
            int bdcount = m_ucBoard_Status.GetBoardCount();
            cls_devCyclerABT instABT;

            // ------------------------------------------------
            // Build/Modify Board & Channel List
            // ------------------------------------------------
            m_Tot_Ch_Count = 0;
            if (m_ucCycler_ABT_List != null)
            {
                m_ucCycler_ABT_List.Clear();
            }
            //if (m_ucCycler_ABT_List == null)
            //{
            m_ucCycler_ABT_List = new List<cls_devCyclerABT>();
            //m_ucCycler_ABT_List.Clear();

            for (int i = 0; i < bdcount; i++)
            {
                // instABT = new cls_devCyclerABT(this, i);
                instABT = new cls_devCyclerABT(this, i, cyclog_intv);

                instABT.datalog_path = Application.StartupPath + "\\device";

                try
                {
                    instABT.ChannelStartIndex = m_Tot_Ch_Count;
                    instABT.ChannelCount = m_clsSys_Set.m_Sys_BD[i].BD_CH_Cnt;
                    m_Tot_Ch_Count += m_clsSys_Set.m_Sys_BD[i].BD_CH_Cnt;

                    instABT.OnConnected += Connected_cyclerABT;
                    instABT.OnDisconnected += Disconnected_cyclerABT;
                    instABT.OnStepEnd += StepEnd_cyclerABT;

                    //ghbaik
                    instABT.OnAlarm += CheckSafetyCondition; // Cycler_AlarmABT;
                    instABT.OnWriteRegLog += WriteRegLog;
                    instABT.hMiliSecondFactor = hmilfactor;
                    instABT.OnChamberReady += ChamberWait_cyclerABT;  // Chamber 온도 상승대기

                    m_ucCycler_ABT_List.Add(instABT);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Mainframe[RenewBoard::1893] - " + ex.Message);
                }

            }

            if (m_Tot_Ch_Count > 0)
            {
                Board_Ch_Mapping = new int[m_Tot_Ch_Count];

                // --------------------------
                // ghbaik
                // --------------------------
                typelistacir = new byte[m_Tot_Ch_Count];
                for (int i = 0; i < m_Tot_Ch_Count; i++)
                {
                    typelistacir[i] = 0; // not used - default
                }

                // --------------------
                // work_names
                // --------------------
                Array.Resize(ref work_names, m_Tot_Ch_Count);

                // --------------------
                // schedule_names
                // --------------------
                Array.Resize(ref sche_names, m_Tot_Ch_Count);

                //+ Add by LBG : Recipe 파일 경로 저장 배열 초기화
                Array.Resize(ref Recipe_Files, m_Tot_Ch_Count);
                //-

                //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
                //Array.Resize(ref m_Log_Opt_Chk_Work, m_Tot_Ch_Count);
                //Array.Resize(ref m_Log_Opt_Chk_File, m_Tot_Ch_Count);
                //Array.Resize(ref m_Log_Opt_Chk_Time, m_Tot_Ch_Count);
                Array.Resize(ref m_Log_Opt_File, m_Tot_Ch_Count);
                //-
            }
        }

        #region ReNewBoardInformation(int boardid)
        //private void ReNewBoardInformation(int boardid)
        //{
        //    if (m_ucCycler_ABT_List == null)
        //    {
        //        return;
        //    }

        //    if (m_ucCycler_ABT_List.Count() <= boardid)
        //    {
        //        return;
        //    }

        //    m_ucCycler_ABT_List[boardid].StopTCP();
        //    m_ucCycler_ABT_List[boardid].DisCoNnect();
        //    m_ucCycler_ABT_List[boardid].tcpcli.Close();

        //    m_ucCycler_ABT_List.RemoveAt(boardid);

        //    cls_devCyclerABT instABT = new cls_devCyclerABT(this, boardid);

        //    instABT.datalog_path = Application.StartupPath + "\\device";

        //    try
        //    {
        //        instABT.ChannelStartIndex = m_Tot_Ch_Count;
        //        instABT.ChannelCount = m_clsSys_Set.m_Sys_BD[boardid].BD_CH_Cnt;
        //        //m_Tot_Ch_Count += m_clsSys_Set.m_Sys_BD[brdid].BD_CH_Cnt;

        //        instABT.OnConnected += Connected_cyclerABT;
        //        instABT.OnDisconnected += Disconnected_cyclerABT;
        //        instABT.OnStepEnd += StepEnd_cyclerABT;

        //        //ghbaik
        //        instABT.OnAlarm += Cycler_AlarmABT;
        //        instABT.hMiliSecondFactor = hmilfactor;

        //        m_ucCycler_ABT_List.Add(instABT);
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine("Mainframe[RenewBoard::1893] - " + ex.Message);
        //    }

        //    // ----------------
        //    // Insert New Cycler TCP Client
        //    // ----------------
        //    m_ucCycler_ABT_List.Insert(boardid, instABT);


        //    int bdcount = m_ucBoard_Status.GetBoardCount();
        //    m_Tot_Ch_Count = 0;

        //    for (int i = 0; i < bdcount; i++)
        //    {
        //        m_Tot_Ch_Count += m_clsSys_Set.m_Sys_BD[i].BD_CH_Cnt;
        //    }
        //    if (m_Tot_Ch_Count > 0)
        //    {
        //        Board_Ch_Mapping = new int[m_Tot_Ch_Count];

        //        // --------------------------
        //        // ghbaik
        //        // --------------------------
        //        typelistacir = new byte[m_Tot_Ch_Count];
        //        for (int i = 0; i < m_Tot_Ch_Count; i++)
        //        {
        //            typelistacir[i] = 0; // not used - default
        //        }

        //        // --------------------
        //        // work_names
        //        // --------------------
        //        Array.Resize(ref work_names, m_Tot_Ch_Count);

        //        // --------------------
        //        // schedule_names
        //        // --------------------
        //        Array.Resize(ref sche_names, m_Tot_Ch_Count);

        //        //+ Add by LBG : Recipe 파일 경로 저장 배열 초기화
        //        Array.Resize(ref Recipe_Files, m_Tot_Ch_Count);
        //        //-

        //        //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
        //        //Array.Resize(ref m_Log_Opt_Chk_Work, m_Tot_Ch_Count);
        //        //Array.Resize(ref m_Log_Opt_Chk_File, m_Tot_Ch_Count);
        //        //Array.Resize(ref m_Log_Opt_Chk_Time, m_Tot_Ch_Count);
        //        Array.Resize(ref m_Log_Opt_File, m_Tot_Ch_Count);
        //        //-
        //    }
        //}

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        #endregion

        //public void WriteRegLog(int mch, float rcvf)
        public void WriteRegLog (int mch, bool Makeup)
        {
            // WriteBasicLog(mch, "Curr:" + rcvf.ToString("F3"));
            // 한번 부르면 100이나 1000등 interval부터 시작한다. base를 0부터 시작해야 한다.
            // 즉, 최초 한번은 거를것.
            if (Makeup) AddTickStepAndTotalTime(mch, 0);  // 모드 시작하고 최초 , 예를들어, 전압 인가하고 최초의 로그
            else        AddTickStepAndTotalTime(mch, 2);  // 진행 중 중간에 BMS등의 신호로 전류 변경
            WriteBasicLog(mch, "");
            
        }

        // ------------------------------------------
        //
        // ------------------------------------------
        private void Connected_cyclerABT(int boardid)
        {
            try
            {
                Display_Board_Status bdstatus = m_ucBoard_Status.GetBoardStatus(boardid);
                bdstatus.bd_s_No = boardid + 1;
                bdstatus.bd_s_Conected = true;
                bdstatus.bd_s_CH_Cnt = m_clsSys_Set.m_Sys_BD[boardid].BD_CH_Cnt;
                bdstatus.bd_s_IP_Addr = m_ucCycler_ABT_List[boardid].strTCPIP;

                // bdstatus.bd_s_CH_Wait_Cnt 
                // bdstatus.bd_s_CH_Work_Cnt 

                m_ucBoard_Status.Set_Disp_BD_Status(boardid, bdstatus);

                m_ucCycler_ABT_List[boardid].OpenLog();

                // ReNewBoardInformation();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Mainframe[Connected_cyclerABT::2007] - " + ex.Message);
            }
        }

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void Disconnected_cyclerABT(int boardid)
        {
            try
            {
                if (m_ucCycler_ABT_List != null)
                {
                    if (m_ucCycler_ABT_List.Count() > boardid)
                    {
                        Display_Board_Status bdstatus = m_ucBoard_Status.GetBoardStatus(boardid);
                        bdstatus.bd_s_No = boardid + 1;
                        bdstatus.bd_s_Conected = false;
                        bdstatus.bd_s_CH_Cnt = 0;
                        bdstatus.bd_s_IP_Addr = m_ucCycler_ABT_List[boardid].strTCPIP;

                        m_ucBoard_Status.Set_Disp_BD_Status(boardid, bdstatus);
                        m_ucCycler_ABT_List[boardid].CloseLog();
                    }
                }
                //m_ucCycler_ABT_List[boardidx].dummycount = 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Mainframe[DisConnected_cyclerABT::2031] - " + ex.Message);
            }
        }


        // ------------------------------------
        // ghbaik
        // ------------------------------------
        //private void Cycler_AlarmABT(int chidx)
        //{
        //    // ------------------------------------
        //    // ghbaik
        //    // ------------------------------------
        //    Display_Channel_Status dcl = m_ucChannel_Status.Get_Disp_CH_Status(chidx);
        //    dcl.ch_s_Exist_Alarm = true;
        //    //dcl.ch_s_Backup_Alarm = true;
        //    m_ucChannel_Status.Set_Disp_CH_Status(chidx, dcl);
        //}

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void ChamberWait_cyclerABT(int ch)
        {
            if (StartCurrentStep(ch, false))
            {
                m_timelimit[ch] = -1;
                EndCurrentStep(ch, eNUM_CutOFF_Type.NONE);
            }
        }

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void StepEnd_cyclerABT(int chidx, ABT.eNUM_CutOFF_Type cotype, double Cumm_Qh, double Cumm_Wh, bool isCPCV_CP_Step)
        {
            if (isCPCV_CP_Step)
            {
                EndCurrentCPCV_CP_Step(chidx);
            }
            else
            {
                try
                {
                    cls_stepInfo CurStInfo = new cls_stepInfo(this);
                    CurStInfo = m_ucStepInfo_List[chidx];
                    cls_stepInfo.struStep ssstep = m_ucStepInfo_List[chidx].m_steplist[CurStInfo.m_currentStepNo];

                    ssstep.cmmu_Qh = Cumm_Qh;
                    ssstep.cmmu_Wh = Cumm_Wh;

                    m_ucStepInfo_List[chidx].m_steplist[CurStInfo.m_currentStepNo] = ssstep;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Mainframe.cs[StepEnd_cyclerABT::2051] - " + ex.Message);
                }
                
                EndCurrentStep(chidx, cotype);
            }
        }


        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void Connected_MBT(int chidx)
        {
            int cno = m_ucStepInfo_List[chidx].m_currentStepNo;

            double m1_sfreq = m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mbtFreqStart;
            double m1_efreq = m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mbtFreqEnd;
            int m1_density = m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mbtDensity;
            cls_stepInfo.CurrentRange m1_Irange = m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mbtIRange;
            int m1_scycle = m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mbtSkipCycle;
            //int m1_delay = 12; // m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mzxDelayTime;

            // Start
            m_ucMbT_List[chidx].StartACIR(m1_sfreq, m1_efreq, m1_density, m1_Irange, m1_scycle, m1_density, m_isMBTKONA);
        }

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void IsNotConnected_MBT(int chidx)
        {
            EndCurrentStep(chidx, eNUM_CutOFF_Type.NONE);
        }

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void StepEnd_MBT(int chidx)
        {
            int curno = 0;
            try
            {
                curno = m_ucStepInfo_List[chidx].m_currentStepNo;
            }
            catch { }

            if (m_ucStepInfo_List[chidx].m_steplist[curno].acia_status != cls_stepInfo.StepACIA.MBT_ON_W_CYCLER)
            {
                EndCurrentStep(chidx, eNUM_CutOFF_Type.NONE);
            }
        }

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void Connected_MCZ(int chidx)
        {
            float fval = 0;
            try
            {
                int cno = m_ucStepInfo_List[chidx].m_currentStepNo;

                // -----------------
                // Test Current
                // -----------------
                fval = m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mczTestCurrent;
                switch (fval)
                {
                    case 2.0f: // 0.2f:
                        m_ucMcz_List[chidx].McZ_Test_Current = cls_devMCZ.MCZ_TESTCURRENT.A200ms;
                        break;

                    case 0.4f: // 0.04f:
                        m_ucMcz_List[chidx].McZ_Test_Current = cls_devMCZ.MCZ_TESTCURRENT.A40ms;
                        break;

                    case 0.2f: // 0.02f:
                        m_ucMcz_List[chidx].McZ_Test_Current = cls_devMCZ.MCZ_TESTCURRENT.A20ms;
                        break;

                    default:
                        m_ucMcz_List[chidx].McZ_Test_Current = cls_devMCZ.MCZ_TESTCURRENT.A200ms; // A400ms;  400은 사용안함.
                        break;
                }

                // ---------------------
                // Test Voltage
                // ---------------------
                m_ucMcz_List[chidx].McZ_Test_Voltage = cls_devMCZ.MCZ_TESTVOLTAGE.TYPE_A;

                //public int mczDelayTime;
                //[FieldOffset(20)]
                //public int mczMeasurementType;  // 1-range, 0-single
                //[FieldOffset(24)]
                //public float mczFreq;           // single 측정시 주파수
                // ---------------------
                // Decade
                // ---------------------
                fval = m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mczDensity;
                switch (fval)
                {
                    case 3f:
                        m_ucMcz_List[chidx].McZ_Test_Decade = cls_devMCZ.MCZ_DECADE.DECADE_3;
                        break;

                    default:
                        m_ucMcz_List[chidx].McZ_Test_Decade = cls_devMCZ.MCZ_DECADE.DECADE_6;
                        break;
                }

                //public int mczMeasurementType;  // 1-range, 0-single
                //[FieldOffset(24)]
                //public float mczFreq;           // single 측정시 주파수
                // ---------------------
                // Decade
                // ---------------------
                fval = m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mczDelayTime;
                switch (fval)
                {
                    case 2f:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._2sec; break;

                    case 4f:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._4sec; break;

                    case 6f:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._6sec; break;

                    case 8f:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._8sec; break;

                    case 10f:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._10sec; break;

                    case 12f:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._12sec; break;

                    case 14f:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._14sec; break;

                    case 16f:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._16sec; break;

                    case 18f:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._18sec; break;

                    default:
                        m_ucMcz_List[chidx].McZ_Test_Delay = cls_devMCZ.MCZ_TEST_DELAY._12sec; break;
                }

                // ---------------------
                // Decade
                // ---------------------
                fval = m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mczMeasurementType;
                if (fval == 0)
                {
                    m_ucMcz_List[chidx].McZ_acir_type = cls_devMCZ.FREQTYPE.SPECTRUM;
                    m_ucMcz_List[chidx].McZ_Test_Frequence = cls_devMCZ.MCZ_FREQ_RANGE.From4kHzTo1Hz;
                }
                else if (fval == 1)
                {
                    m_ucMcz_List[chidx].McZ_acir_type = cls_devMCZ.FREQTYPE.SPECTRUM;
                    m_ucMcz_List[chidx].McZ_Test_Frequence = cls_devMCZ.MCZ_FREQ_RANGE.From4kHzTo0_Dot_1Hz;
                }
                else
                {
                    m_ucMcz_List[chidx].McZ_acir_type = cls_devMCZ.FREQTYPE.SINGLE;
                    int f2val = (int)(m_ucStepInfo_List[chidx].m_steplist[cno].operaCondition.mczFreq * 100f);
                    switch (f2val)
                    {
                        case 400000: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F4000Hz; break;
                        case 316228: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F3162_28Hz; break;
                        case 215443: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F2154_43Hz; break;
                        case 146780: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F1467_8Hz; break;
                        case 100000: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F1000Hz; break;

                        case 68129: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F681_29Hz; break;
                        case 46416: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F464_16Hz; break;
                        case 31623: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F316_23Hz; break;
                        case 21544: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F215_44Hz; break;
                        case 14678: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F146_78Hz; break;
                        case 10000: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F100Hz; break;

                        case 6813: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F68_13Hz; break;
                        case 4642: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F46_42Hz; break;
                        case 3162: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F31_62Hz; break;
                        case 2154: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F21_54Hz; break;
                        case 1468: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F14_68Hz; break;
                        case 1000: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F10Hz; break;

                        case 681: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F6_81Hz; break;
                        case 464: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F4_64Hz; break;
                        case 316: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F3_16Hz; break;
                        case 215: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F2_15Hz; break;
                        case 147: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F1_47Hz; break;
                        case 100: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F1Hz; break;

                        case 68: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F0_68Hz; break;
                        case 46: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F0_46Hz; break;
                        case 32: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F0_32Hz; break;
                        case 22: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F0_22Hz; break;
                        case 15: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F0_15Hz; break;
                        case 10: m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F0_1Hz; break;

                        default:
                            m_ucMcz_List[chidx].McZ_Test_FreqSingle = cls_devMCZ.MCZ_FREQ_SINGLE.F1000Hz;
                            break;
                    }

                }

                //m_ucMcz_List[chidx].SendStart();
                m_ucMcz_List[chidx].MeasureData.Reset();
                m_ucMcz_List[chidx].SendStartByTimer(1000);  // 1초 대기후 실행
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Mainframe[Connected_MCZ::2265] - " + ex.Message);
            }
        }

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void IsNotConnected_MCZ(int chidx)
        {
            EndCurrentStep(chidx, eNUM_CutOFF_Type.NONE);
        }

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void StepEnd_MCZ(int chidx)
        {
            int curno = 0;
            try
            {
                curno = m_ucStepInfo_List[chidx].m_currentStepNo;
            }
            catch { }

            if (m_ucStepInfo_List[chidx].m_steplist[curno].acia_status != cls_stepInfo.StepACIA.MBT_ON_W_CYCLER)
            {
                EndCurrentStep(chidx, eNUM_CutOFF_Type.NONE);
            }
        }

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void StepEnd_UDDS(int chidx)
        {
            int curno = 0;
            try
            {
                curno = m_ucStepInfo_List[chidx].m_currentStepNo;
            }
            catch { }

            EndCurrentStep(chidx, eNUM_CutOFF_Type.NONE);
        }

        // ------------------------------------
        // ghbaik
        // ------------------------------------
        private void SelectedStepInfoFile(int chidx, string xmlpath, string m_workpath) //, string logFname)
        {
            if (m_ucStepInfo_List == null) return;
            if (chidx < 0 || chidx > m_ucStepInfo_List.Count) return;

            int bstart = m_ucStepInfo_List[chidx].BuildStepCondition(xmlpath);

            // --------------------------------------
            // Start STep 
            // --------------------------------------
            if (bstart == OK)
            {
                // start

                m_CurChStatusInfo.Work_Name = m_workpath;
                m_CurChStatusInfo.Schedule_Name = xmlpath;
                //m_CurChStatusInfo.Schedule_Name = Path.GetFileNameWithoutExtension(xmlpath);
                //m_CurChStatusInfo.Schedule_Path = xmlpath;

                //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
                //m_CurChStatusInfo.Log_Opt_Chk_Work = n_Log_Opt_Set.Chk_Work;
                //m_CurChStatusInfo.Log_Opt_Chk_File = n_Log_Opt_Set.Chk_File;
                //m_CurChStatusInfo.Log_Opt_Chk_Time = n_Log_Opt_Set.Chk_Time;

                //m_CurChStatusInfo.Log_Opt_File = n_Log_Opt_Set.Log_File;
                //-
                StartTest(chidx);
            }
        }

        private bool isChannelAlived(int chidx)
        {
            bool bret = false;
            int boardid = Board_Ch_Mapping[chidx];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(chidx);  // ghbaik2
            if (m_ucCycler_ABT_List[boardid].m_ChStatusList != null)
            {
                if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V > 1)
                {
                    bret = true;
                }
            }
            return bret;
        }


        private delegate void Delegate_ClearStatusFlag(int chno);
        public void ClearStatusFlag(int chno)
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_ClearStatusFlag(ClearStatusFlag);
                this.Invoke(d, new object[] { chno });
                return;
            }

            int boardno = 0;
            int realchno = 0;
            for (int i = 1; i < m_clsSys_Set.m_Sys_BD.Count; i++)
            {
                if (chno < m_ucCycler_ABT_List[i].ChannelStartIndex) break;
                boardno = i;
            }
            realchno = chno - m_ucCycler_ABT_List[boardno].ChannelStartIndex;

            m_ucCycler_ABT_List[boardno].ClearStatusFlag(realchno);
        }

        // ------------------------------------
        // ghbaik
        // chno : base 0, display할때만 +1해서 표시!!
        // ------------------------------------
        //private delegate Display_Channel_Status Delegate_Set_Ch_Status(int chno);
        private Display_Channel_Status SetChannelStatus(int chno)
        {

            //if (this.InvokeRequired)
            //{
            //    var d = new Delegate_Set_Ch_Status(SetChannelStatus);
            //    this.Invoke(d, new object[] { chno });
            //    return null;
            //}
            Display_Channel_Status m_dispChStatus = new Display_Channel_Status();

            int boardno = 0;
            int realchno = 0;
            for (int i = 1; i < m_clsSys_Set.m_Sys_BD.Count; i++)
            {
                if (chno < m_ucCycler_ABT_List[i].ChannelStartIndex) break;
                boardno = i;
            }

            if (m_ucCycler_ABT_List[boardno].isConnected)
            {
                realchno = chno - m_ucCycler_ABT_List[boardno].ChannelStartIndex;

                
                // -----------------------------------------
                // ghbaik2
                // -----------------------------------------
                m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(chno);

                // ghbaik
                m_dispChStatus.ch_s_Code = m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].StatusCodeString;

                // -
                // 230511
                // -
                m_dispChStatus.isChamberWarming = m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].m_ChamberWarming;

                switch (m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].m_step.steptype)
                {
                    case cls_stepInfo.enumStepType.STANDBY:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.NONE;
                        break;
                    case cls_stepInfo.enumStepType.CYCLE_START:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.CYCLE_START;
                        break;
                    case cls_stepInfo.enumStepType.Charge:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.CHARGE;
                        break;
                    case cls_stepInfo.enumStepType.Discharge:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.DISCHARGE;
                        break;
                    case cls_stepInfo.enumStepType.Rest:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.REST;
                        break;
                    case cls_stepInfo.enumStepType.OCV:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.OCV;
                        break;
                    case cls_stepInfo.enumStepType.MBT:
                    case cls_stepInfo.enumStepType.MCZ:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.ACIA;
                        break;
                    case cls_stepInfo.enumStepType.InsulationTest:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.INSULATE;
                        break;
                    case cls_stepInfo.enumStepType.CYCLE_END:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.CYCLE_END;
                        break;

                    case cls_stepInfo.enumStepType.Pause:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.PAUSE;
                        break;
                    case cls_stepInfo.enumStepType.Ready:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.READY;
                        break;

                    case cls_stepInfo.enumStepType.Pattern:
                        if (m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].m_step.operaCondition.fltCurrent < 0) m_dispChStatus.ch_s_Step_Type = STEP_TYPE.DISCHARGE;
                        else m_dispChStatus.ch_s_Step_Type = STEP_TYPE.CHARGE;
                        break;

                    case cls_stepInfo.enumStepType.Wait_Charge:
                    case cls_stepInfo.enumStepType.Wait_Discharge:
                    case cls_stepInfo.enumStepType.Wait_InsulTest:
                    case cls_stepInfo.enumStepType.Wait_MBT:
                    case cls_stepInfo.enumStepType.Wait_MCZ:
                    case cls_stepInfo.enumStepType.Wait_OCV:
                    case cls_stepInfo.enumStepType.Wait_Pattern:
                    case cls_stepInfo.enumStepType.Wait_Rest:
                    case cls_stepInfo.enumStepType.Wait_Pause:
                    case cls_stepInfo.enumStepType.Wait_Ready:
                        m_dispChStatus.ch_s_Step_Type = STEP_TYPE.WAIT;
                        break;
                }

                //+ Add By LBG - 22.11.18 : Step Mode 추가
                switch (m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].m_step.stepmode)
                {
                    case cls_stepInfo.enumStepMode.CCCV: m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CCCV; break;
                    case cls_stepInfo.enumStepMode.CC: m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CC; break;
                    case cls_stepInfo.enumStepMode.CP: m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CP; break;
                    case cls_stepInfo.enumStepMode.CR: m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CR; break;
                    case cls_stepInfo.enumStepMode.CV: m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CV; break;
                    case cls_stepInfo.enumStepMode.CPCV_CP:
                    case cls_stepInfo.enumStepMode.CPCV_CV:
                        m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CPCV; break;
                    default: m_dispChStatus.ch_s_Step_Mode = STEP_MODE.NONE; break;
                }
                //-

                // -
                // 
                // -
                m_dispChStatus.ch_s_Spent_Time = m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].OGTime_Step;
                m_dispChStatus.ch_s_TotSpent_Time = m_ucStepInfo_List[chno].OGTime_Total;

                //m_dispChStatus.isTesting = true;
                //m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);

                m_dispChStatus.ch_s_Curr = m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].Current_I;
                m_dispChStatus.ch_s_Volt = m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].Current_V;

                //
                m_dispChStatus.ch_s_Capa = (float)m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].CurStep_Q; //  .Current_Q;
                m_dispChStatus.ch_s_Energy = (float)m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].CurStep_E; //.Current_E;
                m_dispChStatus.ch_s_Power = (float)m_ucCycler_ABT_List[boardno].m_ChStatusList[realchno].Current_P;

                m_dispChStatus.ch_s_Sche_Name = sche_names[chno]; // m_CurChStatusInfo.Schedule_Name;
                m_dispChStatus.ch_s_Work_Name = work_names[chno]; // m_CurChStatusInfo.Work_Name;

                //+ Add By LBG - 22.11.18 : Alarm Status 표시 추가를 위한 Flag
                // Alarm이 있을 경우 하단 Flag 값에 넣어 주세요...
                //m_dispChStatus.ch_s_Exist_Alarm;
                //-
            }
            else
            {
                m_dispChStatus.ch_s_CH_No = chno + 1;
                m_dispChStatus.ch_s_Code = ""; // 0; // ghbaik
                m_dispChStatus.ch_s_Step_Type = STEP_TYPE.NONE;
                //+ Add By LBG - 22.11.18 : Step Mode 추가
                m_dispChStatus.ch_s_Step_Mode = STEP_MODE.NONE;
                //-
                //m_dispChStatus.ch_s_Status      = "Waiting"; // "N/A (Not Connected)";
                m_dispChStatus.ch_s_Curr = 0;
                m_dispChStatus.ch_s_Volt = 0;

                m_dispChStatus.ch_s_Capa = 0;
                m_dispChStatus.ch_s_Energy = 0;
                m_dispChStatus.ch_s_Power = 0;

                m_dispChStatus.ch_s_Work_Name = "";
                m_dispChStatus.ch_s_Sche_Name = "";
            }
            return m_dispChStatus;
        }

        private void Mainframe_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit the program?", "ABT v2", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                KillTimer(1);
                KillTimer(2);


                Timer10ms.Stop();
                Timer100ms.Stop();


                if (m_ucCycler_ABT_List != null)
                {
                    for (int i = 0; i < m_ucCycler_ABT_List.Count; i++)
                    {
                        m_ucCycler_ABT_List[i].DisCoNnect();
                    }
                    m_ucCycler_ABT_List.Clear();
                }

                if (m_ucStepInfo_List != null)
                {
                    m_ucStepInfo_List.Clear();
                }

                if (m_ucMbT_List != null)
                {
                    m_ucMbT_List.Clear();
                }

                if (m_ucBalancer != null)
                {
                    if (m_ucBalancer.isConnected)
                    {
                        m_ucBalancer.ClosePortForced();
                        m_ucBalancer.StopSerial();
                    }
                }
            }
            else
            {
                e.Cancel = true;
            }
        }

        #region LBG
        /// <summary>
        /// LBG : 사용자가 EMG 버튼을 클릭 하였을 시 Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_EMG_Click(object sender, EventArgs e)
        {
            frmEMG_Msg n_Dlg = new frmEMG_Msg(this);
            n_Dlg.StartPosition = FormStartPosition.CenterParent;

            if (n_Dlg.ShowDialog() == DialogResult.OK)
            {
                // 비상정지를 할 경우 코드 입력
                try
                {
                    for (int i = 0; i < m_Tot_Ch_Count; i++)
                    {
                        //EndTest(i);
                        EndTest2ndStep(i, true);
                    }
                }
                catch { }
            }
        }

        // -----------------------------------
        // ghbaik
        // -----------------------------------
        private delegate void SetLabelText_delegate(Label ctrl_lbl, string msg);
        public void SetLabelText(Label ctrl_lbl, string msg)
        {
            if (this.InvokeRequired)
            {
                SetLabelText_delegate d = new SetLabelText_delegate(SetLabelText);
                this.Invoke(d, new object[] { ctrl_lbl, msg });
                return;
            }

            if (ctrl_lbl == null || msg == null) return;
            if (ctrl_lbl.Text == msg)
            {
                ctrl_lbl.ForeColor = Color.Black;
            }
            else
            {
                ctrl_lbl.Text = msg;
                ctrl_lbl.ForeColor = Color.IndianRed;
            }

        }

        /// <summary>
        /// LBG : Cross Threading 방지 Delegate 선언
        /// </summary>
        /// <param name="n_Info"></param>
        private delegate void Delegate_Disp_Chanel_Info(Channel_Info n_Info);
        /// <summary>
        /// LBG : 채널 상세 정보 출력을 위한 Display 함수
        /// </summary>
        /// <param name="n_Info"></param>
        public void Disp_Chanel_Info(Channel_Info n_Info)
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Disp_Chanel_Info(Disp_Chanel_Info);
                this.Invoke(d, new object[] { n_Info });
                return;
            }

            int mych = n_Info.CH_NO - 1;
            if (mych < 0) mych = 0;

            //+ 공정 진행 정보
            //+ Add by LBG - 230403 : 언어 변경 적용
            if (this.SystemLanguage == LanguageType.KOREAN)
            {
                grp_Ch_Info.Text = " 채널 공정 정보 [채널 " + n_Info.CH_NO.ToString("D2") + "]";
                // ghbaik
                //grp_Ch_Info.Text = " Channel status [CH-" + n_Info.CH_NO.ToString("D2") + "]";
            }
            else if (this.SystemLanguage == LanguageType.ENGLISH)
            {
                grp_Ch_Info.Text = " Channel Running Information [CH " + n_Info.CH_NO.ToString("D2") + "]";
            }
            //-

            // -----------------------
            // ghbaik
            // -----------------------
            string mstr = "-";
            switch (n_Info.CH_StepType)
            {
                case STEP_TYPE.PAUSE: mstr = "PAUSE"; break;
                case STEP_TYPE.READY: mstr = "READY"; break;

                case STEP_TYPE.CYCLE_START: mstr = "CYCLE START"; break;

                case STEP_TYPE.CHARGE: mstr = "CHARGE";
                    switch (n_Info.CH_STepMode)
                    {
                        case STEP_MODE.CC: mstr = mstr + "(CC)"; break;
                        case STEP_MODE.CV: mstr = mstr + "(CV)"; break;
                        case STEP_MODE.CCCV: mstr = mstr + "(CC/CV)"; break;
                        case STEP_MODE.CP: mstr = mstr + "(CP)"; break;
                        case STEP_MODE.CR: mstr = mstr + "(CR)"; break;
                        case STEP_MODE.CPCV: mstr = mstr + "(CP/CV)"; break;
                        default:
                            mstr = mstr + "(??)"; break;
                    }
                    break;

                case STEP_TYPE.DISCHARGE: mstr = "DISCHARGE";
                    switch (n_Info.CH_STepMode)
                    {
                        case STEP_MODE.CC: mstr = mstr + "(CC)"; break;
                        case STEP_MODE.CV: mstr = mstr + "(CV)"; break;
                        case STEP_MODE.CCCV: mstr = mstr + "(CC/CV)"; break;
                        case STEP_MODE.CP: mstr = mstr + "(CP)"; break;
                        case STEP_MODE.CR: mstr = mstr + "(CR)"; break;
                        case STEP_MODE.CPCV: mstr = mstr + "(CP/CV)"; break;
                        default:
                            mstr = mstr + "(??)"; break;
                    }
                    break;

                case STEP_TYPE.PATTERN: mstr = "PATTERN"; break;  // ghbaik

                case STEP_TYPE.REST: mstr = "REST"; break;
                case STEP_TYPE.ACIA: mstr = "ACIA"; break;
                case STEP_TYPE.INSULATE: mstr = "INSULATE"; break;
                case STEP_TYPE.CYCLE_END: mstr = "CYCLE END"; break;
                case STEP_TYPE.WORK_END: mstr = "WORK END"; break;
                case STEP_TYPE.NONE: mstr = "STANDBY"; break;
                case STEP_TYPE.OCV: mstr = "OCV"; break;

                case STEP_TYPE.WAIT:
                    mstr = "PAUSE";
                    //if (n_Info.CH_isPaused) mstr = "Pause";
                    //else mstr = "Wait";
                    break;
            }

            if (n_Info.CH_isChamberWarming)
            {
                mstr = "CHAMBER WAIT..";
            }

            SetLabelText(lb_V_CH_Type, mstr);
            lb_V_CH_Type.Text = mstr;
            lb_V_CH_Code.Text = n_Info.CH_Code;

            if (IsOnTesting[mych])
            {
                TimeSpan tdiff = new TimeSpan(0,0,0,0,0);

                // -------------
                // Total
                // -------------
                //tdiff = DateTime. Now - n_Info. CH_Total_Time;
                //if (!n_Info.CH_isPaused)
                //{
                //    tdiff = DateTime.Now - n_Info.CH_Total_Time;                    
                //}
                //tdiff = tdiff.Add(n_Info.CH_TotSpent_Time);

                tdiff = n_Info.CH_TotSpent_Time;
                if (tdiff.Days > 0)
                {
                    mstr = tdiff.Days.ToString("D2") + " " + tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
                }
                else
                {
                    mstr = tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
                }
                lb_V_CH_T_Time.Text = mstr; // 

                // --------------------
                // Step
                // -------------------
                //tdiff = new TimeSpan(0, 0, 0, 0);
                //if (!n_Info.CH_isPaused)
                //{
                //    tdiff = DateTime.Now - n_Info.CH_Step_Time;
                //}
                //tdiff = tdiff.Add(n_Info.CH_Spent_Time);
                tdiff = n_Info.CH_Spent_Time;
                if (tdiff.Days > 0)
                {
                    mstr = tdiff.Days.ToString("D2") + " " + tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
                }
                else
                {
                    mstr = tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
                }
                lb_V_CH_S_Time.Text = mstr; // SetLabelText(lb_V_CH_S_Time, mstr);
            }

            SetLabelText(lb_V_CH_T_Cycle, n_Info.CH_Total_Cycle.ToString()); //lb_V_CH_T_Cycle.Text    = n_Info.CH_Total_Cycle.ToString();
            SetLabelText(lb_V_CH_C_Cycle, n_Info.CH_Cur_Cycle.ToString()); //lb_V_CH_C_Cycle.Text    = n_Info.CH_Cur_Cycle.ToString();
            SetLabelText(lb_V_CH_T_Step, n_Info.CH_Total_Step.ToString()); //lb_V_CH_T_Step.Text     = n_Info.CH_Total_Step.ToString();
            SetLabelText(lb_V_CH_C_Step, n_Info.CH_Cur_Step.ToString()); //lb_V_CH_C_Step.Text     = n_Info.CH_Cur_Step.ToString();

            //+ Add by LBG - 230403 : 언어 변경 적용
            if (SystemLanguage == LanguageType.KOREAN)
            {
                lb_V_CH_Schedule.Text = "스케쥴명 : " + Path.GetFileNameWithoutExtension(n_Info.Schedule_Name); //lb_V_CH_Schedule.Text   = n_Info.Schedule_Name;
            }
            else if (SystemLanguage == LanguageType.ENGLISH)
            {
                lb_V_CH_Schedule.Text = "Sche. Name : " + Path.GetFileNameWithoutExtension(n_Info.Schedule_Name); //lb_V_CH_Schedule.Text   = n_Info.Schedule_Name;
            }

            //+ Add By LBG - 230103 : 백이사님 요청, Work Name 표시 추가
            if (SystemLanguage == LanguageType.KOREAN)
            {
                lb_V_CH_WorkName.Text = "작업명 : " + n_Info.Work_Name; //lb_V_CH_Schedule.Text   = n_Info.Schedule_Name;
            }
            else if (SystemLanguage == LanguageType.ENGLISH)
            {
                lb_V_CH_WorkName.Text = "Work Name : " + n_Info.Work_Name; //lb_V_CH_Schedule.Text   = n_Info.Schedule_Name;
            }
            //-
            //-

            //+ 동작 정보
            SetLabelText(lb_V_CH_Volt, n_Info.CH_Volt.ToString("0.000")); //lb_V_CH_Volt.Text           = n_Info.CH_Volt.ToString("0.000");
            SetLabelText(lb_V_CH_Curr, n_Info.CH_Curr.ToString("0.000")); //lb_V_CH_Curr.Text           = n_Info.CH_Curr.ToString("0.000");
            SetLabelText(lb_V_CH_Capa, n_Info.CH_Capa.ToString("0.000")); //lb_V_CH_Capa.Text           = n_Info.CH_Capa.ToString("0.00000");
            SetLabelText(lb_V_CH_C_Capa, n_Info.CH_Char_Capa.ToString("0.000")); //lb_V_CH_C_Capa.Text         = n_Info.CH_Char_Capa.ToString("0.00000");
            SetLabelText(lb_V_CH_D_Capa, n_Info.CH_Disc_Capa.ToString("0.000")); //lb_V_CH_D_Capa.Text         = n_Info.CH_Disc_Capa.ToString("0.00000");
            SetLabelText(lb_V_CH_Energy, n_Info.CH_Energy.ToString("0.000")); //lb_V_CH_Energy.Text         = n_Info.CH_Energy.ToString("0.00000");
            SetLabelText(lb_V_CH_C_Energy, n_Info.CH_Charge_wh.ToString("0.000")); //lb_V_CH_ChargeWh.Text       = n_Info.CH_Charge_wh.ToString("0.00000");
            SetLabelText(lb_V_CH_D_Energy, n_Info.CH_Discharge_wh.ToString("0.000")); //lb_V_CH_DischargeWh.Text    = n_Info.CH_Discharge_wh.ToString("0.00000");
            SetLabelText(lb_V_CH_Power, n_Info.CH_Power.ToString("0.000")); //lb_V_CH_Power.Text          = n_Info.CH_Power.ToString("0.00000");

            if (n_Info.CH_Temperature > -20)
            {
                // SetLabelText(lb_V_CH_Temperature, n_Info.CH_Temperature.ToString("0.000")); //lb_V_CH_Temperature.Text    = n_Info.CH_Temperature.ToString("0.000");
                SetLabelText(lb_V_CH_Temperature, n_Info.CH_Temperature.ToString("0.0")); //lb_V_CH_Temperature.Text    = n_Info.CH_Temperature.ToString("0.000");
            }
            else
            {
                SetLabelText(lb_V_CH_Temperature, "");
            }

            if (n_Info.CH_Frequency > 0)
            {
                SetLabelText(lb_V_CH_Freq, n_Info.CH_Frequency.ToString("0.000")); //lb_V_CH_Freq.Text           = n_Info.CH_Frequency.ToString("0.000");
                SetLabelText(lb_V_CH_IM, n_Info.CH_IM.ToString("0.00000")); //lb_V_CH_IM.Text             = n_Info.CH_IM.ToString("0.00000");
                SetLabelText(lb_V_CH_RE, n_Info.CH_RE.ToString("0.00000")); //lb_V_CH_RE.Text             = n_Info.CH_RE.ToString("0.00000");
                SetLabelText(lb_V_CH_RS, n_Info.CH_RS.ToString("0.00000")); //lb_V_CH_RS.Text             = n_Info.CH_RS.ToString("0.00000"); // LBG
                SetLabelText(lb_V_CH_RCT, n_Info.CH_RCT.ToString("0.00000")); //lb_V_CH_RCT.Text            = n_Info.CH_RCT.ToString("0.00000");// LBG
            }
            else
            {
                SetLabelText(lb_V_CH_Freq, "");
                SetLabelText(lb_V_CH_IM, "");
                SetLabelText(lb_V_CH_RE, "");
                SetLabelText(lb_V_CH_RS, "");
                SetLabelText(lb_V_CH_RCT, "");
            }
            //-
        }

        private delegate void Delegate_Disp_Chanel_InitInfo(int ch);
        public void Disp_Chanel_InitInfo(int ch)
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Disp_Chanel_InitInfo(Disp_Chanel_InitInfo);
                this.Invoke(d, new object[] { ch });
                return;
            }


            //+ 공정 진행 정보
            // ghbaik
            //grp_Ch_Info.Text = " 채널 상세 정보 [채널 " + (ch + 1).ToString("D2") + "]";
            //+ Add by LBG - 230403 : 언어 변경 적용
            if (this.SystemLanguage == LanguageType.KOREAN)
            {
                grp_Ch_Info.Text = " 채널 공정 정보 [채널 " + (ch + 1).ToString("D2") + "]";
            }
            else if (this.SystemLanguage == LanguageType.ENGLISH)
            {
                grp_Ch_Info.Text = " Channel Running Information [CH " + (ch + 1).ToString("D2") + "]";
            }
            //-

            // -----------------------
            // ghbaik
            // -----------------------
            string mstr = " "; //ghbaik,  "Idle";
            lb_V_CH_Type.Text = mstr;

            lb_V_CH_Code.Text = " ";

            lb_V_CH_T_Time.Text = " ";
            lb_V_CH_S_Time.Text = " ";

            lb_V_CH_T_Cycle.Text = " ";
            lb_V_CH_C_Cycle.Text = " ";
            lb_V_CH_T_Step.Text = " ";
            lb_V_CH_C_Step.Text = " ";

            lb_V_CH_Schedule.Text = " ";
            //+ Add By LBG - 230103 : 백이사님 요청 Work Name 추가
            lb_V_CH_WorkName.Text = " ";
            //-
            //-

            //+ 동작 정보
            lb_V_CH_Volt.Text = " "; // n_Info.CH_Volt.ToString("0.000");
            lb_V_CH_Curr.Text = " "; //           = n_Info.CH_Curr.ToString("0.000");
            lb_V_CH_Capa.Text = " "; //           = n_Info.CH_Capa.ToString("0.00000");
            lb_V_CH_C_Capa.Text = " "; //         = n_Info.CH_Char_Capa.ToString("0.00000");
            lb_V_CH_D_Capa.Text = " "; //        = n_Info.CH_Disc_Capa.ToString("0.00000");
            lb_V_CH_Energy.Text = " "; //         = n_Info.CH_Energy.ToString("0.00000");
            lb_V_CH_C_Energy.Text = " "; //      = n_Info.CH_Charge_wh.ToString("0.00000");
            lb_V_CH_D_Energy.Text = " "; //   = n_Info.CH_Discharge_wh.ToString("0.00000");
            lb_V_CH_Power.Text = " "; //         = n_Info.CH_Power.ToString("0.00000");

            lb_V_CH_Temperature.Text = " "; //    = n_Info.CH_Temperature.ToString("0.000");
            lb_V_CH_Freq.Text = " "; //          = n_Info.CH_Frequency.ToString("0.000");
            lb_V_CH_IM.Text = " "; //             = n_Info.CH_IM.ToString("0.00000");
            lb_V_CH_RE.Text = " "; //             = n_Info.CH_RE.ToString("0.00000");
            lb_V_CH_RS.Text = " "; //            = n_Info.CH_RS.ToString("0.00000"); // LBG
            lb_V_CH_RCT.Text = " "; //            = n_Info.CH_RCT.ToString("0.00000");// LBG
            //-
        }


        // --------------------------------------------------
        // ghbaik
        // --------
        // 채널을 선택하면, 선택한 채널 인덱스 배열 목록을 설정
        // --------------------------------------------------
        public void SetScheduleSelection(int[] setsche)
        {
            if (setsche == null)
            {
                m_SelCh4Schedule = null;
                return;
            }
            if (setsche.Length < 1)
            {
                m_SelCh4Schedule = null;
                return;
            }

            m_SelCh4Schedule = new int[setsche.Length];
            Array.Copy(setsche, m_SelCh4Schedule, m_SelCh4Schedule.Length);


            bool pMenuActive = false;
            int boardid = 0;
            int selch = 0;
            // ------------------------------------------------------------------------
            // 여러채널 선택했을때, 통신보드가 살아있는 놈이 한개라도 있어야 팝업이 유효함.
            // ------------------------------------------------------------------------
            for (int i = 0; i < m_SelCh4Schedule.Length; i++)
            {
                selch = m_SelCh4Schedule[i];
                boardid = Board_Ch_Mapping[selch];  // ghbaik
                if (m_ucBoard_Status.GetBoardConnectivity(boardid))
                {
                    pMenuActive = true;
                    break;
                }
                
            }

            if (pMenuActive)
            {
                bt_CH_Work_Start.Enabled = true;
                bt_CH_Work_End.Enabled = true;
                bt_CH_Work_Schedule.Enabled = true;
                bt_CH_Next_Step.Enabled = true;
                bt_CH_Graph_RT_Cycler.Enabled = true;
                bt_CH_Graph_RT_ACIA.Enabled = true;

                m_ucChannel_Status.SetPopupEnabledStatus(true);
            }
            else
            {
                bt_CH_Work_Start.Enabled = false;
                bt_CH_Work_End.Enabled = false;
                bt_CH_Work_Schedule.Enabled = false;
                bt_CH_Next_Step.Enabled = false;
                bt_CH_Graph_RT_Cycler.Enabled = false;
                bt_CH_Graph_RT_ACIA.Enabled = false;

                m_ucChannel_Status.SetPopupEnabledStatus(false);
            }

        }

        /// <summary>
        /// LBG : 선택된 채널의 작업 시작 버튼 Click Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_CH_Work_Start_Click(object sender, EventArgs e)
        {
            // 만약 실행중이면,,,, 무시되어야 한다.
            if (m_SelCh4Schedule == null) return;
            if (IsOnTesting[m_iCur_CH_NO])
            {
                return;
            }

            if (m_iCur_CH_NO >= 0)
            {
                //frmInput_Text n_frmInput_Text = new frmInput_Text("작업 이름을 입력하세요.");
                frmInput_Text n_frmInput_Text = null;
                string dfltWrkname = DateTime.Now.ToString("yyyyMMdd_HHmm");

                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    n_frmInput_Text = new frmInput_Text("작업 이름을 입력하세요.", this, dfltWrkname);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    n_frmInput_Text = new frmInput_Text("Please enter a work name.", this, dfltWrkname);
                }
                //-
                n_frmInput_Text.StartPosition = FormStartPosition.CenterParent;

                if (n_frmInput_Text.ShowDialog() == DialogResult.OK)
                {
                    frmRecipe_List n_frmRecipe_List = new frmRecipe_List(this);
                    n_frmRecipe_List.StartPosition = FormStartPosition.CenterParent;

                    n_frmRecipe_List.WORK_NAME = n_frmInput_Text.INPUT_TEXT;

                    if (n_frmRecipe_List.ShowDialog() == DialogResult.OK)
                    {
                        string n_sRecipe_Path = n_frmRecipe_List.RECIPE_PATH;

                        if (n_sRecipe_Path.Length > 0)
                        {
                            System.Text.RegularExpressions.Regex rgx = new System.Text.RegularExpressions.Regex("[^a-zA-Z0-9가-힣_]");
                            string fName = "";
                            int selch = 0;
                            for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                            {
                                selch = m_SelCh4Schedule[i];
                                if (!IsOnTesting[selch])
                                {
                                    work_names[selch] = n_frmRecipe_List.WORK_NAME.Trim();
                                    sche_names[selch] = Path.GetFileNameWithoutExtension(n_sRecipe_Path);
                                    Recipe_Files[selch] = n_sRecipe_Path;

                                    //+ Add by LBG -230308 : 작업 로그명 설정 기능 추가
                                    //SelectedStepInfoFile(m_SelCh4Schedule[i], n_sRecipe_Path, work_names[m_SelCh4Schedule[i]]);
                                    fName = "";
                                    if (n_frmRecipe_List.LOG_OPT_USE_WorkNm) fName += ("_" + work_names[selch]);
                                    if (n_frmRecipe_List.LOG_OPT_USE_Schedule) fName += ("_" + sche_names[selch]);
                                    if (n_frmRecipe_List.LOG_OPT_USE_UserInput && n_frmRecipe_List.LOG_OPT_USER_INPUT.Trim().Length > 0) fName += ("_" + n_frmRecipe_List.LOG_OPT_USER_INPUT);
                                    if (n_frmRecipe_List.LOG_OPT_USE_Time) fName += ("_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                                    m_Log_Opt_File[selch] = rgx.Replace(fName, "");

                                    SelectedStepInfoFile(selch, n_sRecipe_Path, work_names[selch]); //, m_Log_Opt_File[i]);
                                                                                                   //-
                                }
                            }

                        }
                    }
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("작업하실 채널을 먼저 선택하여 주십시오.", "작업 시작", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the channel you want to work on first.", "Start Work", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        /// <summary>
        /// LBG : 선택된 채널의 작업 종료 버튼 Click Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_CH_Work_End_Click(object sender, EventArgs e)
        {
            if (m_SelCh4Schedule == null)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("작업하실 채널을 먼저 선택하여 주십시오.", "작업 종료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the channel you want to work on first.", "Stop Work", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                return;
            }

            if (m_iCur_CH_NO >= 0)
            {
                for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                {
                    //EndTest(m_SelCh4Schedule[i]);
                    EndTest2ndStep(m_SelCh4Schedule[i], true);
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("작업하실 채널을 먼저 선택하여 주십시오.", "작업 종료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the channel you want to work on first.", "Stop Work", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
            // EndTest(m_Cur_Ch_idx);
        }

        /// <summary>
        /// LBG : 선택된 채널의 작업 일시 정지 버튼 Click Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_CH_Work_Pause_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// LBG : 선택된 채널의 작업 예약 설정 버튼 Click Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_CH_Work_Reserve_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// LBG : 선택된 채널의 현재 작업 중인 Schedule 확인 버튼 Click Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_CH_Work_Schedule_Click(object sender, EventArgs e)
        {
            if (!m_bCurSchedule_View)
            {
                m_bCurSchedule_View = true;
                m_frmRecipeView = new frmRecipe_View(this, m_iCur_CH_NO, Recipe_Files[m_iCur_CH_NO]); // m_CurChStatusInfo.Schedule_Path);
                m_frmRecipeView.StartPosition = FormStartPosition.CenterParent;
                m_frmRecipeView.ShowDialog();
            }
            else
            {
                m_frmRecipeView.Activate();
            }
        }

        /// <summary>
        /// LBG : 선택된 채널의 작업 Schedule 변경 버튼 Click Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_CH_Change_Scehdule_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// LBG : 선택된 채널의 현재 작업 Step을 다음 Step으로 변경 버튼 Click Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_CH_Next_Step_Click(object sender, EventArgs e)
        {
            if (m_SelCh4Schedule == null) return;
            if (m_iCur_CH_NO >= 0)
            {
                for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                {
                    EndCurrentStep(m_SelCh4Schedule[i], eNUM_CutOFF_Type.NONE);
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("작업하실 채널을 먼저 선택하여 주십시오.", "다음 작업", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the channel you want to work on first.", "Next Work", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        /// <summary>
        /// LBG : 선택된 채널의 Cycler 실시간 그래프 출력 버튼 Click Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_CH_Graph_RT_Cycler_Click(object sender, EventArgs e)
        {
            if (!m_bGraph_RT_Cycler)
            {
                m_bGraph_RT_Cycler = true;

                m_Graph_RT_Cycler = new frmGraph_RT_Cycler(this, m_iCur_CH_NO);
                m_Graph_RT_Cycler.StartPosition = FormStartPosition.CenterParent;

                m_Graph_RT_Cycler.Show();
            }
        }

        /// <summary>
        /// LBG : 선택된 채널의 ACIA 실시간 그래프 출력 버튼 Click Event 함수
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private int isACIAStep(int ch_acia)
        {
            int iret = 0;   // NO ACIA
            try
            {
                int CurrentNo; // = mtControlData[ch].CurrentNo;
                cls_stepInfo CurStInfo = new cls_stepInfo(this);
                cls_stepInfo.struStep mStep = new cls_stepInfo.struStep();

                CurStInfo = m_ucStepInfo_List[m_iCur_CH_NO];
                CurrentNo = CurStInfo.m_currentStepNo;
                mStep = CurStInfo.m_steplist[CurrentNo];

                iret = 0;
                if (CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.MCZ) { iret = 2; }
                else if (CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.MBT) { iret = 1; }
                
            }
            catch { }

            return iret;
        }

        private void bt_CH_Graph_RT_ACIA_Click(object sender, EventArgs e)
        {
            int iret = isACIAStep(m_iCur_CH_NO);

            if ( (!m_bGraph_RT_ACIA) && (iret > 0) )
            {
                m_bGraph_RT_ACIA = true;

                m_Graph_RT_ACIA = new frmGraph_RT_ACIA(this, m_iCur_CH_NO);
                m_Graph_RT_ACIA.StartPosition = FormStartPosition.CenterParent;

                m_Graph_RT_ACIA.Show();

                PreProcessMxZ(m_iCur_CH_NO);
            }
        }
        private void PreProcessMxZ(int c_ch)
        {
            try
            {
                int iret = isACIAStep(c_ch);
                if (iret == 2)
                {
                    // MCZ
                    if (m_ucMcz_List[c_ch].mcz_dataindex > 0)
                    {
                        for (int i = 0; i < m_ucMcz_List[c_ch].mcz_dataindex; i++)
                        {
                            m_Graph_RT_ACIA.Add_Value_Nyquist(m_ucMcz_List[c_ch].graph[1, i]*1000, m_ucMcz_List[c_ch].graph[2, i]*1000);
                            m_Graph_RT_ACIA.Add_Value_Bode(m_ucMcz_List[c_ch].graph[0, i], m_ucMcz_List[c_ch].graph[3, i]*1000, m_ucMcz_List[c_ch].graph[4, i]);
                        }
                    }
                }
                else if (iret == 1)
                {
                    // MBT
                    if (m_ucMbT_List[c_ch].LastItemIndex > 0)
                    {
                        for (int i = 0; i < m_ucMbT_List[c_ch].LastItemIndex; i++)
                        {
                            m_Graph_RT_ACIA.Add_Value_Nyquist(m_ucMbT_List[c_ch].meis_item[i].zdata.real * 1000, m_ucMbT_List[c_ch].meis_item[i].zdata.img * 1000);
                            m_Graph_RT_ACIA.Add_Value_Bode(m_ucMbT_List[c_ch].meis_item[i].info.freq, m_ucMbT_List[c_ch].meis_item[i].zdata.mag * 1000, m_ucMbT_List[c_ch].meis_item[i].zdata.phase);
                        }
                    }
                }

            }
            catch { }
        }
        #endregion

        // ---------------------------------------------------
        //
        // ---------------------------------------------------
        // public TypeOfSafetyViolation CheckSafetyCondition(int ch)
        public void CheckSafetyCondition(int ch)
        {
            bool IsSafetyViolated = false;
            TypeOfSafetyViolation res = TypeOfSafetyViolation.NONE;
            //int idx = 0;
            string merr = "";
            double value = 0, valueL = 0, valueU = 0;

            if (m_ucStepInfo_List == null) { return; }
            if (m_ucStepInfo_List.Count <= ch) { return; }

            cls_stepInfo CurStInfo = new cls_stepInfo(this);

            try
            {
                CurStInfo = m_ucStepInfo_List[ch];
                if (CurStInfo == null) { return; }
            }
            catch
            {
            }

            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

            if (m_ucCycler_ABT_List[boardid].m_ChStatusList == null)
            {
                return;
            }

            IsSafetyViolated = false;

            // -------------------------------------------
            // Check Safety by Voltage
            // -------------------------------------------
            if (CurStInfo.m_safety.safety_volt_enable)
            {
                valueL = CurStInfo.m_safety.safety_volt_l;
                value = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V;
                valueU = CurStInfo.m_safety.safety_volt_h;
                if (value <= valueL)
                {
                    IsSafetyViolated = true;
                    res |= TypeOfSafetyViolation.UnderVolt;
                    merr = "UVP";
                }
                else if (value >= valueU)
                {
                    IsSafetyViolated = true;
                    res |= TypeOfSafetyViolation.OverVolt;
                    merr = "OVP";
                }
            }
            else
            {
                if (CurStInfo.m_steplist.Count > ch)
                {
                    if (CurStInfo.m_steplist[ch].steptype == cls_stepInfo.enumStepType.Charge ||
                        CurStInfo.m_steplist[ch].steptype == cls_stepInfo.enumStepType.Discharge)
                    {
                        if (Math.Abs(m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V) < 0.5)
                        {
                            IsSafetyViolated = true;
                            res |= TypeOfSafetyViolation.UnderVolt;
                            if (IsSafetyViolated) merr = merr + ",UVP";
                            else merr = "UVP";
                        }
                    }
                }
            }

            // -------------------------------------------
            // Check Safety by Current
            // -------------------------------------------
            if (CurStInfo.m_safety.safety_curr_enable)
            {
                valueL = (CurStInfo.m_safety.safety_curr_h) * (-1);
                value = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I;
                valueU = CurStInfo.m_safety.safety_curr_h;
                if (Math.Abs(value) < 1000)
                {
                    if (value <= valueL)
                    {
                        res |= TypeOfSafetyViolation.UnderCurr;
                        if (IsSafetyViolated) merr = merr + ",OCP";
                        else merr = "OCP";
                        IsSafetyViolated = true;
                    }
                    if (value >= valueU)
                    {
                        res |= TypeOfSafetyViolation.OverCurr;
                        if (IsSafetyViolated) merr = merr + ",UCP";
                        else merr = "UCP";
                        IsSafetyViolated = true;
                    }
                }
            }
            else
            {
                if (CurStInfo.m_steplist.Count > ch)
                {
                    if (CurStInfo.m_steplist[ch].steptype == cls_stepInfo.enumStepType.Charge ||
                    CurStInfo.m_steplist[ch].steptype == cls_stepInfo.enumStepType.Discharge)
                    {
                        if (Math.Abs(m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I) < 0.01)
                        {
                            IsSafetyViolated = true;
                            res |= TypeOfSafetyViolation.UnderCurr;
                            if (IsSafetyViolated) merr = merr + ",UCP";
                            else merr = "UCP";
                        }
                    }
                }
            }

            // -------------------------------------------
            // Check Safety by Temperature
            // -------------------------------------------
            //+ Revision by LBG - 230410 : Chamber & Chiller 안전 조건 추가
            // 수정 요건 필요~!!!
            if (CurStInfo.m_safety.safety_Chamber_enable)
            {
                valueL = CurStInfo.m_safety.safety_Chamber_l;
                value = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T;
                valueU = CurStInfo.m_safety.safety_Chamber_h;
                if (value <= valueL)
                {
                    res |= TypeOfSafetyViolation.UnderTemp;
                    if (IsSafetyViolated) merr = merr + ",OTP";
                    else merr = "OTP";
                    IsSafetyViolated = true;
                }
                if (value >= valueU)
                {                    
                    res |= TypeOfSafetyViolation.OverTemp;
                    if (IsSafetyViolated) merr = merr + ",UTP";
                    else merr = "UTP";
                    IsSafetyViolated = true;
                }
            }

            //if (CurStInfo.m_safety.safety_temp_enable)
            //{
            //    valueL = CurStInfo.m_safety.safety_temp_l;
            //    value = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T;
            //    valueU = CurStInfo.m_safety.safety_temp_h;
            //    if (value <= valueL)
            //    {
            //        res |= TypeOfSafetyViolation.UnderTemp;
            //        if (IsSafetyViolated) merr = merr + ",OTP";
            //        else merr = "OTP";
            //        IsSafetyViolated = true;
            //    }
            //    if (value >= valueU)
            //    {
            //        res |= TypeOfSafetyViolation.OverTemp;
            //        if (IsSafetyViolated) merr = merr + ",UTP";
            //        else merr = "UTP";
            //        IsSafetyViolated = true;
            //    }
            //}
            //-

            // -------------------------------------------
            // Check Safety by AUX/DAQ Volt
            // -------------------------------------------
            if (CurStInfo.m_safety.safety_DAUvolt_enable)
            {
                //bool valuefound = false;
                //valueL = CurStInfo.m_safety.safety_curr_l;
                //valueU = CurStInfo.m_safety.safety_curr_h;

                //if (m_auxType == AUX_TYPE.MT_DAU)
                //{
                    
                //}
                //else if (m_auxType == AUX_TYPE.M_7017)
                //{
                    
                //}
                //else
                //{
                //    value = 0;
                //}
                
                //if (valuefound && (value <= valueL))
                //{
                //    IsSafetyViolated = true;
                //    res = TypeOfSafetyViolation.UnderCurr;
                //}
                //if (valuefound && value >= valueU)
                //{
                //    IsSafetyViolated = true;
                //    res = TypeOfSafetyViolation.OverCurr;
                //}
            }

            // -------------------------------------------
            // Check Safety by AUX/DAQ Temperature
            // -------------------------------------------
            if (CurStInfo.m_safety.safety_DAUtemp_enable)
            {

            }

            // -------------------------------------------
            // Check Safety by BMS Voltage
            // -------------------------------------------
            if (CurStInfo.m_safety.safety_BMSvolt_enable)
            {

            }

            // -------------------------------------------
            // Check Safety by BMS Temperature
            // -------------------------------------------
            if (CurStInfo.m_safety.safety_BMStempt_enable)
            {

            }

            // -------------------------------------------
            // Check Safety by tVOC
            // -------------------------------------------
            if ( CurStInfo.m_safety.safety_tVOC_enable)
            {

            }

            if ((m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmCode & (int)TypeOfSafetyViolation.COMMErr) != 0)
            {
                if (IsSafetyViolated) merr = merr + ",COM";
                else merr = "COM";

                IsSafetyViolated = true;
                res |= TypeOfSafetyViolation.COMMErr;
            }

            if ((m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmCode & (int)TypeOfSafetyViolation.ETC) != 0)
            {
                if (IsSafetyViolated) merr = merr + ",DEV";
                else merr = "DEV";

                IsSafetyViolated = true;
                res |= TypeOfSafetyViolation.ETC;
            }

            if (IsSafetyViolated)
            {              
                if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmSet == 0)
                {
                    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmSet = 1;
                    m_ucCycler_ABT_List[boardid].MakeWritePacketOnlyABT(cls_devCyclerABT.ABTPACKETYPE.STANDBY, bzch + 1, 0, 0, false, cls_devCyclerABT.CheckCutOffFlag.DONOT_Check);
                }

                //m_ucCycler_ABT_List[boardid].WriteCyclerLogWithEvent(bzch, merr);
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmCode = (int)res;
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].StatusCodeString = merr;


                // ---------------------
                // STep 정지/중지/대기
                // 2023 ghccc
                // ---------------------
                SuspendCurrentStep(ch);


                Display_Channel_Status m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(ch);
                m_dispChStatus.ch_s_Exist_Alarm = true;
                m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);
            }
            else if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmSet != 0)
            {
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmSet = 0;

                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].AlarmCode = 0;
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].StatusCodeString = "0(OK)";

                Display_Channel_Status m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(ch);
                m_dispChStatus.ch_s_Exist_Alarm = false;
                m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);
            }
            // return (res);
        }

        // ---------------------------------------------------
        //
        // ---------------------------------------------------
        public bool StartTest(int ch)
        {
            // --------------------------------------
            // 전압이 1V 이상 있을때만 스케쥴 실행 
            // --------------------------------------
            if (!isChannelAlived(ch)) return false;

            if (m_ucStepInfo_List == null) { return false; }
            if (m_ucStepInfo_List.Count <= ch) { return false; }

            cls_stepInfo CurStInfo = new cls_stepInfo(this);
            try
            {
                CurStInfo = m_ucStepInfo_List[ch];
                if (CurStInfo == null) { return false; }
            }
            catch
            {
            }

            // --------------- 아래 #2179로 이동
            // 중간에 반영해야 할 값들이 더 있어서
            //CurStInfo.ch = ch;
            //CurStInfo.m_currentStepNo = 0;
            //m_ucStepInfo_List[ch] = CurStInfo;
            // ---------------------------------


            // --------------------------------------------------------
            // Cycle STart / Cycle End 처리
            // public int[,] Cycling = new int[CyclingSize, 3];  // Cycle 시작 Start index, end index, Count
            // --------------------------------------------------------
            #region CYCLE START / END 처리 >>>>>
            for (int i = 0; i < CST_CyclingSize; i++)
            {
                for (int m = 0; m < 3; m++)
                {
                    cycling[ch, i, m] = 0;
                }
            }

            // p3p
            int m_srtidx = 0;
            int m_endidx = 0;
            List<int> endplist = new List<int>();

            if (m_ucStepInfo_List[ch].m_steplist != null)
            {
                if (m_ucStepInfo_List[ch].m_steplist.Count > 0)
                {
                    for (short i = 0; i < m_ucStepInfo_List[ch].m_steplist.Count; i++)
                    {
                        // Cycle 시작 Stepno, End stepnumber, Start index, end index, Count
                        switch (m_ucStepInfo_List[ch].m_steplist[i].steptype)
                        {
                            case cls_stepInfo.enumStepType.CYCLE_START:
                                cycling[ch, m_srtidx, 0] = i;
                                endplist.Add(m_srtidx);

                                if (m_srtidx < CST_CyclingSize) m_srtidx++;
                                break;

                            case cls_stepInfo.enumStepType.CYCLE_END:
                                if (endplist.Count > 0)
                                {
                                    m_endidx = endplist[endplist.Count - 1];
                                    endplist.RemoveAt(endplist.Count - 1);

                                    cycling[ch, m_endidx, 1] = i;
                                    cycling[ch, m_endidx, 2] = (short)m_ucStepInfo_List[ch].m_steplist[i].operaCondition.mValue;  // 반복횟수
                                }
                                break;
                        }
                    }

                    // -------------------------------------------------------
                    // loop index process
                    // -------------------------------------------------------
                    // m_endidx = endplist.Count(); ghbaik
                    m_endidx = m_srtidx;
                    //m_totloop_count = new int[m_endidx];

                    // -------------------------------------------------------
                    // End 없는 경우, Start없는 경우 처리
                    // -------------------------------------------------------
                    for (int i = 0; i < CST_CyclingSize; i++)
                    {
                        if (cycling[ch, i, 0] < 0 || cycling[ch, i, 1] < 0)
                        {
                            cycling[ch, i, 2] = 1;
                        }
                    }

                    // -------------------------------------------------------
                    // 중간 공백 제거
                    // -------------------------------------------------------
                    for (int i = 0; i < (CST_CyclingSize - 1); i++)
                    {
                        if (cycling[ch, i, 0] == -1)
                        {
                            for (int m = (i + 1); m < CST_CyclingSize; m++)
                            {
                                cycling[ch, m - 1, 0] = cycling[ch, m, 0];
                                cycling[ch, m - 1, 1] = cycling[ch, m, 1];
                                cycling[ch, m - 1, 2] = cycling[ch, m, 2];
                            }
                        }
                    }
                }

                // ghbaik
                CurStInfo.m_totCycle = 1;
                CurStInfo.m_curCycle = 1;

                CurStInfo.ResetCycCount();

                //if (m_endidx > 0)
                //{
                //    CurStInfo.m_depthCycle = 0;
                //    CurStInfo.m_curCycle = new int[m_endidx];
                //    CurStInfo.m_totCycle = new int[m_endidx];

                //    for (int i = 0; i < m_endidx; i++)
                //    {
                //        CurStInfo.m_curCycle[i] = 0;
                //        CurStInfo.m_totCycle[i] = cycling[ch, i, 2];
                //    }
                //}
                //else
                //{
                //    CurStInfo.m_depthCycle = 0;  // 0 초기화, 1~n (사용할때는 1을 빼서 인덱스로 사용)
                //}

                CurStInfo.TestStartTime = DateTime.Now;
                CurStInfo.TestReStartTime = DateTime.Now;                
                CurStInfo.OGTime_Total = new TimeSpan(0, 0, 0, 0, 0);
                CurStInfo.OGTime_Total_4log = new TimeSpan(0, 0, 0, 0, 0);
                CurStInfo.OGTime_Total_Final = new TimeSpan(0, 0, 0, 0, 0);
            }

            // ----------------------
            // ghbaik
            // ----------------------            
            CurStInfo.ch = ch;
            CurStInfo.m_currentStepNo = 0;
            m_ucStepInfo_List[ch] = CurStInfo;

            #endregion

            // ------------------------------
            // Work folder
            // ------------------------------            
            string fldpath = Application.StartupPath + "\\Data\\" + work_names[ch];
            try
            {
                DirectoryInfo di = new DirectoryInfo(fldpath);

                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }

            // ------------------------------
            // open Log
            // ------------------------------            
            fldpath = fldpath + "\\" + sche_names[ch];
            try
            {
                DirectoryInfo di = new DirectoryInfo(fldpath);
                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }

            // m_Log_Opt_File[i]

            string detailedname = m_Log_Opt_File[ch]; // "_" + work_names[ch] + "_" + sche_names[ch] + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");
            fldpath = string.Format("{0}\\{1:yyyyMMdd_HHmmss}\\CH{2:00}", fldpath, DateTime.Now, (ch + 1));
            try
            {
                DirectoryInfo di = new DirectoryInfo(fldpath);
                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }

            // ------------------------------
            // 아래에서 여기로 이동
            // ------------------------------
            double volth = 0.0, voltl = 0.0, curh = 0.0, curl = 0.0;
            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

            // ------------------------------
            // open Log
            // ------------------------------
            string _m_lpath = fldpath + "\\Ch" + (ch + 1).ToString() + detailedname + "_Datalog.csv";
            logReg[ch] = new StreamWriter(_m_lpath, true, System.Text.Encoding.UTF8);
            string mtitle = "Module,Channel,StartTime,EndTime,Total Cycle,Current Cycle,Step No,Step Type,STep Code,Step Time,Total Time,InitV(V),Voltage(V),Current(A),Capacity(Ah),Energy(Wh),Power(W),ChargeCapacity(Ah),DischargeCapacity(Ah),ChargeEnergy(Wh),DischargeEnergy(Wh)"; 
            //string mtitle = "Timestamp, Step No, Step, Voltage(V), Current(A), Capacity(Ah), Energy(Wh), Power(W), Freq(Hz), Re(mΩ), Im(mΩ), Mag(mΩ), Rs(mΩ), Rct(mΩ), Temp(℃)";

            bool useElem = false;
            if (m_clsSys_Set.m_bUse_MBT || m_clsSys_Set.m_bUse_MCZ)
            {
                try
                {
                    if (m_clsSys_Set.m_Sys_MBT.Count() > 0) useElem = true;
                }
                catch { }
                try
                {
                    if (m_clsSys_Set.m_Sys_MCZ.Count() > 0) useElem = true;
                }
                catch { }

                if (useElem)
                {
                    mtitle = mtitle + ",Freq(Hz),Re(mΩ),Im(mΩ),Mag(mΩ),Rs(mΩ),Rct(mΩ),Temp(℃)";
                }
            }

            if (m_ucChamber.EnableFlag)
            {
                mtitle += ",Chamber SP(℃)";
                mtitle += ",Chamber PV(℃)";
            }
            //if (m_clsSys_Set.m_bUse_Chamber && m_clsSys_Set.m_Sys_Chamber != null)
            //{
            //    if (m_clsSys_Set.m_bUse_Chamber)
            //    {
            //        for (int i = 0; i < m_clsSys_Set.m_Sys_Chamber.Count(); i++)
            //        {
            //            if (m_clsSys_Set.m_Sys_Chamber[i].Chamber_Use)
            //            {
            //                mtitle += (",Chamber #" + (i + 1.ToString()) + "SP(℃)");
            //                mtitle += (",Chamber #" + (i + 1.ToString()) + "PV(℃)");
            //            }
            //        }
            //    }
            //}

            if (m_ucChiller.EnableFlag)
            {
                mtitle += ",Chiller #" + "SP(℃)";
                mtitle += ",Chiller #" + "PV(℃)";
                mtitle += ",Chiller #" + "SP LPM";
                mtitle += ",Chiller #" + "PV LPM";
            }
            //if (m_clsSys_Set.m_bUse_Chiller && m_clsSys_Set.m_Sys_Chiller != null)
            //{ 
            //    if (m_clsSys_Set.m_bUse_Chiller)
            //    {
            //        for (int i = 0; i < m_clsSys_Set.m_Sys_Chiller.Count(); i++)
            //        {
            //            if (m_clsSys_Set.m_Sys_Chiller[i].Chiller_Use)
            //            {
            //                mtitle += (",Chiller #" + (i + 1.ToString()) + "SP(℃)");
            //                mtitle += (",Chiller #" + (i + 1.ToString()) + "PV(℃)");
            //                mtitle += (",Chiller #" + (i + 1.ToString()) + "SP LPM");
            //                mtitle += (",Chiller #" + (i + 1.ToString()) + "PV LPM");
            //            }
            //        }
            //    }
            //}

            if (m_AUXEnableMain)
            {
                mtitle += ",Balancing,";
                for (int i = 0; i < m_AUXValue.Length; i++)
                {
                    mtitle += (",AUX #" + (i + 1.ToString()) + "Value") ;
                }
            }

            if (m_powersupply)
            {
                mtitle += ",PowerSupply_SP(V),PowerSupply_PV(V)";
            }

            WriteLogOut(ch, mtitle);

            // ------------------------------
            // Step Result Log
            // ------------------------------
            _m_lpath = fldpath + "\\Ch" + (ch + 1).ToString() + detailedname + "_StepResult.csv";
            logStepRes[ch] = new StreamWriter(_m_lpath, true, System.Text.Encoding.UTF8);
            mtitle = "Timestamp,Step No,Step,Current Cycle,Total Cycle,Cut_Off Type,Initial Voltage(V),Voltage(V),Current(A),Capacity(Ah),Energy(Wh),Power(W)";
            if (m_clsSys_Set.m_bUse_MBT || m_clsSys_Set.m_bUse_MCZ)
            {
                mtitle = mtitle + ",Freq(Hz),Re(mΩ),Im(mΩ),Mag(mΩ),Rs(mΩ),Rct(mΩ),Temp(℃)";
            }
            //mtitle = "Timestamp, Step No, Step, Current Cycle, Total Cycle, Cut_Off Type, Initial Voltage(V), Voltage(V), Current(A), Capacity(Ah), Energy(Wh), Freq(Hz), Re(mΩ), Im(mΩ), Mag(mΩ), Rs(mΩ), Rct(mΩ), Temp(℃)";
            WriteStepResLog(ch, mtitle, ABT.eNUM_CutOFF_Type.NONE);

            // ------------------------------
            // open cycler log
            // ------------------------------
            _m_lpath = fldpath + "\\Ch" + (ch + 1).ToString() + detailedname + "_Cycler.cyc";

            cfile[ch] = new FileStream(_m_lpath, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite);
            logCycler[ch] = new StreamWriter(cfile[ch], System.Text.Encoding.UTF8);
            mtitle = "Timestamp,Step No,Step,Voltage(V),Current(A),Capacity(Ah),Energy(Wh),Power(W),Temp(℃)";
            WriteCyclerLogOut(ch, mtitle);

            logCyclerPath[ch] = _m_lpath;

            //+ Add by LBG : Cycler Data 추가 (Step End Data)
            _m_lpath = fldpath + "\\Ch" + (ch + 1).ToString() + detailedname + "_Cycler_Summary.cyc";
            logCyclerRes[ch] = new StreamWriter(_m_lpath, true, System.Text.Encoding.UTF8);
            mtitle = "Timestamp,Step No,Step,Voltage(V),Current(A),Capacity(Ah),Energy(Wh),Power(W),Temp(℃)";
            //mtitle = "Timestamp, Step No, Step, Voltage(V), Current(A), Capacity(Ah), Energy(Wh), Temp(℃)";
            WriteCyclerResOut(ch, mtitle);


            // --------------------------------
            // assign path
            // --------------------------------
            if (m_ucMbT_List != null)
            {
                if (m_ucMbT_List.Count > ch)
                {
                    m_ucMbT_List[ch].datalog_path = fldpath;
                }
            }
            if (m_ucMcz_List != null)
            {
                if (m_ucMcz_List.Count > ch)
                {
                    m_ucMcz_List[ch].datalog_path = fldpath;
                }
            }
            if (m_ucUDDS_List != null)
            {
                if (m_ucUDDS_List.Count > ch)
                {
                    m_ucUDDS_List[ch].datalog_path = fldpath;
                }
            }

            if (m_ucChamber.EnableFlag)
            {
                if (m_ucChamber.StartSerial())
                {
                    m_ucChamber.SetReadTimer();
                    m_ucChamber.StopAction();
                    Thread.Sleep(100);
                }
            }
            if (m_ucChiller.EnableFlag)
            {
                if (m_ucChiller.StartSerial())
                {
                    m_ucChiller.SetReadTimer();
                    m_ucChiller.StopAction();
                    Thread.Sleep(100);
                }
            }

            // ---------------------------------------------------------------

            //+ Add by LBG : 작업 시작 Recipe 파일
            if (File.Exists(Recipe_Files[ch]))
            {
                string n_sDestFile = fldpath + "\\" + sche_names[ch] + ".xml";
                File.Copy(Recipe_Files[ch], n_sDestFile);
            }
            //-

            // IsOnTesting[ch] = true;  ghbaik 20230205

            // ghnnn
            //Display_Channel_Status m_dispChStatus = new Display_Channel_Status();
            //m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(ch);
            //m_dispChStatus.ch_s_Total_Start_Time = DateTime.Now;
            //m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);

            // m_CurChStatusInfo.CH_Total_Time = DateTime.Now;
            m_currentStep[ch] = 0;

            // ----------------------------------------------------------------
            // Set Safety
            // ----------------------------------------------------------------
            //double volth = 0.0, voltl = 0.0, curh = 0.0, curl = 0.0;

            //int boardid = Board_Ch_Mapping[ch];  // ghbaik
            //int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

            m_timelimit[ch] = -1;
            volth = Math.Abs((double)(CurStInfo.m_safety.safety_volt_h)) * 1000;
            voltl = Math.Abs((double)(CurStInfo.m_safety.safety_volt_l)) * 1000;
            curh = (double)(CurStInfo.m_safety.safety_curr_h) * 1000;
            curl = (double)(CurStInfo.m_safety.safety_curr_l) * 1000;

            m_ucCycler_ABT_List[boardid].Write_Safety_PacketABT(bzch, voltl, volth, curl, curh);
            // ----------------------------------------------------------------

            m_ChamberReact[ch] = false;

            //m_eStepType[ch] = cls_stepInfo.enumStepType.STANDBY;
            //m_eStepMode[ch] = cls_stepInfo.enumStepMode.STANDBY;

            if (StartCurrentStep(ch, false))
            {
                m_timelimit[ch] = -1;
                EndCurrentStep(ch, eNUM_CutOFF_Type.NONE);
            }

            return true;
        }

        private ACIR_TYPE p_acirtype = ACIR_TYPE.MBT;
        // ---------------------------------------------------
        //
        // ---------------------------------------------------
        #region Commented
        // 
        //public enum U_CBOARD_TYPE { USE_CURRENT_ComBOARD = 0, FIND_BOARDNo_Using_Ch }
        //public int GetChNumber(int ch) //, U_CBOARD_TYPE BD_searchType)
        //{
        //    int bodno = 0;
        //    int rlchno = 0;

        //    try
        //    {
        //        for (int i = 1; i < m_clsSys_Set.m_Sys_BD.Count; i++)
        //        {
        //            if (ch < m_ucCycler_ABT_List[i].ChannelStartIndex) break;
        //            bodno = i;
        //        }

        //        //if (BD_searchType == U_CBOARD_TYPE.FIND_BOARDNo_Using_Ch)
        //        //{
        //        //    for (int i = 1; i < m_clsSys_Set.m_Sys_BD.Count; i++)
        //        //    {
        //        //        if (ch < m_ucCycler_ABT_List[i].ChannelStartIndex) break;
        //        //        bodno = i;
        //        //    }
        //        //}
        //        //else if (BD_searchType == U_CBOARD_TYPE.USE_CURRENT_ComBOARD)
        //        //{
        //        //    bodno = m_Cur_BD_idx;
        //        //}
        //        //rlchno = rlchno - m_ucCycler_ABT_List[bodno].ChannelStartIndex;
        //        rlchno = ch - m_ucCycler_ABT_List[bodno].ChannelStartIndex;
        //    }
        //    catch
        //    { rlchno = 0; }

        //    return (rlchno);
        //}
        #endregion

        // --------------------
        // ghbbb
        // --------------------
        public void GetMBTTemperature(int ch, float ftmp)
        {
            //int rlchno = GetChNumber(ch); // , U_CBOARD_TYPE.FIND_BOARDNo_Using_Ch);
            int boardid = Board_Ch_Mapping[ch];
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);

            //if (ftmp > -25 && ftmp < 100)
            if (ftmp < 100)
            {
                // m_ucCycler_ABT_List[m_Cur_BD_idx].m_ChStatusList[rlchno].Current_T = ftmp;
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T = ftmp;
            }
        }

        // --------------------------------------------------------------------------------
        //
        // --------------------------------------------------------------------------------
        public void WriteTOSLog(int ch)
        {
            if (!tos_activation) return;

            int boardid = Board_Ch_Mapping[ch];
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);
            string msgbasic = "";
            bool sche_done = false;

            tos_iswritting = true;

            // ------------------------------
            // open Log for TOS 연동
            // ------------------------------            
            string _t_path = "C:\\Data\\" + work_names[ch] + "\\M" + (boardid + 1).ToString("D2") + "CH" + (ch + 1).ToString("D3"); 
            try
            {
                DirectoryInfo di = new DirectoryInfo(_t_path);
                if (di.Exists == false)
                {
                    di.Create();
                }
            }
            catch { }
            _t_path += ("\\" + work_names[ch] + ".txt");

            using (StreamWriter logTOS = new StreamWriter(_t_path, false, System.Text.Encoding.UTF8))
            {
                string ttitle = "CHANNEL_STATUS_CD, " +
                                "MODULE, " +
                                "CHANNEL_NO, " +
                                "START_TIME, " +
                                "END_TIME, " +
                                "STEP_NO, " +
                                "STEP_TYPE_CD, " +
                                "STATUS_LV2, " +
                                "STATUS_LV3, " +
                                "STATUS_CD, " +
                                "STEP_TIME, " +
                                "TOTAL_TIME, " +
                                "VOLTAGE, " +
                                "CURRENT, " +
                                "CAPACITY, " +
                                "POWER, " +
                                "WATT_HOUR, " +
                                "IMPEDANCE, " +
                                "TEMPERATURE, " +
                                "CUR_CYCLE, " +
                                "TOT_CYCLE, " +
                                "AVG_VOLTAGE, " +
                                "AVG_CURRENT, " +
                                "CHARGE_CAPACITY, " +
                                "DISCHARGE_CAPACITY, " +
                                "SCH_NAME, " +
                                "SV, " +
                                "DIAG, " +
                                "DATA_LOSS";
                logTOS.WriteLine(ttitle);
                logTOS.Flush();

                // -----------------------------------------
                // 29 ITEM
                //ttitle = "CHANNEL_STATUS_CD, MODULE, CHANNEL_NO, START_TIME, END_TIME, STEP_NO, STEP_TYPE_CD, STATUS_LV2, STATUS_LV3, STATUS_CD, STEP_TIME, TOTAL_TIME, VOLTAGE, CURRENT, " +
                //         "CAPACITY, POWER, WATT_HOUR, IMPEDANCE, TEMPERATURE, CUR_CYCLE, TOT_CYCLE, AVG_VOLTAGE, AVG_CURRENT, CHARGE_CAPACITY, DISCHARGE_CAPACITY, SCH_NAME, SV, DIAG, DATA_LOSS";
                // -----------------------------------------
                // 28 ITEM (without STATUS_CD)
                //ttitle = "CHANNEL_STATUS_CD, MODULE, CHANNEL_NO, START_TIME, END_TIME, STEP_NO, STEP_TYPE_CD, STATUS_LV2, STATUS_LV3, STEP_TIME, TOTAL_TIME, VOLTAGE, CURRENT, " +
                //         "CAPACITY, POWER, WATT_HOUR, IMPEDANCE, TEMPERATURE, CUR_CYCLE, TOT_CYCLE, AVG_VOLTAGE, AVG_CURRENT, CHARGE_CAPACITY, DISCHARGE_CAPACITY, SCH_NAME, SV, DIAG, DATA_LOSS";
                // -----------------------------------------


                // ------------------------------------------------------
                // 1. CHANNEL_STATUS_CD
                // ------------------------------------------------------            
                switch (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype)
                {
                    case cls_stepInfo.enumStepType.Charge:
                    case cls_stepInfo.enumStepType.Discharge:
                    case cls_stepInfo.enumStepType.CYCLE_START:
                    case cls_stepInfo.enumStepType.CYCLE_END:
                    case cls_stepInfo.enumStepType.MBT:
                    case cls_stepInfo.enumStepType.MCZ:
                    case cls_stepInfo.enumStepType.Rest:
                    case cls_stepInfo.enumStepType.OCV:
                    case cls_stepInfo.enumStepType.InsulationTest:
                    case cls_stepInfo.enumStepType.Pattern:
                        msgbasic = "ONGOING,";
                        break;
                    case cls_stepInfo.enumStepType.STANDBY:
                    case cls_stepInfo.enumStepType.STANDBY_wALARM:
                    case cls_stepInfo.enumStepType.WORK_END:
                    case cls_stepInfo.enumStepType.WORK_END_wALARM:
                        msgbasic = "COMPLETE,";
                        sche_done = true;
                        break;
                    default:
                        msgbasic = "STOP,";
                        break;
                }

                int cstepno = m_ucStepInfo_List[ch].m_currentStepNo;

                // ------------------------------------------------------
                // 2. MODULE
                // ------------------------------------------------------
                msgbasic += (boardid + 1).ToString() + ",";

                // ------------------------------------------------------
                // 3. CHANNEL_NO
                // ------------------------------------------------------
                msgbasic += (ch + 1).ToString() + ",";

                // ------------------------------------------------------
                // 4. START_TIME
                // ------------------------------------------------------
                msgbasic += m_ucStepInfo_List[ch].TestStartTime.ToString("yyyy-MM-dd HH:mm:ss") + ",";

                // ------------------------------------------------------
                // 5. END_TIME
                // ------------------------------------------------------
                if (sche_done)
                {
                    msgbasic += m_ucStepInfo_List[ch].TestEndTime.ToString("yyyy-MM-dd HH:mm:ss") + ",";
                }
                else
                {
                    msgbasic += ",";
                }

                // ------------------------------------------------------
                // 6. STEP_NO
                // ------------------------------------------------------                
                msgbasic += cstepno.ToString() + ",";

                // ------------------------------------------------------
                // 7. STEP_TYPE_CD
                // Error 코드등 표시
                // ------------------------------------------------------
                msgbasic += ",";

                // ------------------------------------------------------
                // 8. STATUS_LV2
                // ------------------------------------------------------
                msgbasic += ",";

                // ------------------------------------------------------
                // 9. STATUS_LV3
                // ------------------------------------------------------
                msgbasic += ",";

                // ------------------------------------------------------
                // 10. STATUS_CD
                // ------------------------------------------------------
                msgbasic += ",";

                // ------------------------------------------------------
                // 11. STEP_TIME
                // ------------------------------------------------------
                TimeSpan tdiff = new TimeSpan(0, 0, 0, 0);

                //if (sche_done)
                //{
                //    int nstep = cstepno - 1;
                //    //bool find = false;

                //    for (int i2 = nstep; i2 > 0; i2--)
                //    {
                //        if (m_ucStepInfo_List[ch].m_steplist[i2].steptype > cls_stepInfo.enumStepType.CYCLE_END &&
                //            m_ucStepInfo_List[ch].m_steplist[i2].steptype < cls_stepInfo.enumStepType.WORK_END)
                //        {
                //            nstep = i2;
                //            break;
                //        }
                //    }

                //    // tdiff = m_ucStepInfo_List[ch].m_steplist[nstep].endtime - m_ucStepInfo_List[ch].m_steplist[nstep].starttime;
                //    tdiff = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].EndTime - m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].StepTime;                    
                //}
                //else
                //{
                //    //tdiff = DateTime.Now - m_ucStepInfo_List[ch].m_steplist[cstepno].starttime;
                //    tdiff = DateTime.Now - m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].StepTime;
                //}
                //tdiff = tdiff.Add(m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].SpentTime);
                tdiff = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].OGTime_Step;

                if (tdiff.Days > 0)
                {
                    msgbasic += (tdiff.Days.ToString("D2") + " " + tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2") + "." + tdiff.Milliseconds.ToString("D2") + ",");
                }
                else
                {
                    msgbasic += (tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2") + "." + tdiff.Milliseconds.ToString("D2") + ",");
                }

                // ------------------------------------------------------
                // 12. TOTAL_TIME
                // ------------------------------------------------------
                tdiff = new TimeSpan(0, 0, 0, 0);
                //if (sche_done)
                //{
                //    // tdiff = m_ucStepInfo_List[ch].TestEndTime - m_ucStepInfo_List[ch].TestStartTime;
                //    tdiff = m_ucStepInfo_List[ch].TestEndTime - m_ucStepInfo_List[ch].TestReStartTime;
                //}
                //else
                //{
                //    tdiff = DateTime.Now - m_ucStepInfo_List[ch].TestReStartTime;                                        
                //}
                //tdiff = tdiff.Add(m_ucStepInfo_List[ch].TestSpentTime);
                tdiff = m_ucStepInfo_List[ch].OGTime_Total;

                if (tdiff.Days > 0)
                {
                    msgbasic += (tdiff.Days.ToString("D2") + " " + tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2") + "." + tdiff.Milliseconds.ToString("D2") + ",");
                }
                else
                {
                    msgbasic += (tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2") + "." + tdiff.Milliseconds.ToString("D2") + ",");
                }

                // ------------------------------------------------------
                // 13. VOLTAGE
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V.ToString("F3") + ",";

                // ------------------------------------------------------
                // 14. CURRENT
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I.ToString("F3") + ",";

                // ------------------------------------------------------
                // 15. CAPACITY
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_Q.ToString("F3") + ",";
                //msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_Q.ToString("F3") + ",";

                // ------------------------------------------------------
                // 16. POWER
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_P.ToString("F3") + ",";

                // ------------------------------------------------------
                // 17. WATT_HOUR
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_E.ToString("F3") + ",";
                //msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_E.ToString("F3") + ",";

                // ------------------------------------------------------
                // 18. IMPEDANCE
                // ------------------------------------------------------
                if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I != 0)
                {
                    msgbasic += (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V / m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I).ToString("F3") + ",";
                }
                else
                {
                    msgbasic += "0, ";
                }


                // ------------------------------------------------------
                // 19. TEMPERATURE
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F2") + ",";


                // ------------------------------------------------------
                // 20. CUR_CYCLE
                // ------------------------------------------------------
                msgbasic += m_ucStepInfo_List[ch].m_curCycle.ToString() + ",";

                // ------------------------------------------------------
                // 21. TOT_CYCLE
                // ------------------------------------------------------
                msgbasic += m_ucStepInfo_List[ch].m_totCycle.ToString() + ",";

                // ------------------------------------------------------
                // 22. AVG_VOLTAGE
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Avg_V.ToString("F3") + ",";

                // ------------------------------------------------------
                // 23. AVG_CURRENT
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Avg_I.ToString("F3") + ",";

                // ------------------------------------------------------
                // 24. CHARGE_CAPACITY
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurrentCha_Q.ToString("F3") + ",";

                // ------------------------------------------------------
                // 25. DISCHARGE_CAPACITY
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurrentDisch_Q.ToString("F3") + ",";

                // ------------------------------------------------------
                // 26. SCH_NAME
                // ------------------------------------------------------
                try
                {
                    msgbasic += Path.GetFileNameWithoutExtension(sche_names[ch]) + ",";
                }
                catch
                {
                    msgbasic += "NA, ";
                }

                // ------------------------------------------------------
                // 27. SV
                // ------------------------------------------------------
                msgbasic += m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F2") + ",";

                // ------------------------------------------------------
                // 28. DIAG
                // ------------------------------------------------------
                msgbasic += ",";

                // ------------------------------------------------------
                // 29. DATA_LOSS
                // ------------------------------------------------------
                // msgbasic += "NA, ";


                logTOS.WriteLine(msgbasic);
                logTOS.Flush();
            }

            tos_iswritting = false;
        }

        // --------------------------------------------------------------------------------
        //
        // --------------------------------------------------------------------------------
        public void WriteBasicLog(int ch, string emgMsg)
        {
            bool NoError = true;
            //int rlchno = GetChNumber(ch); //, U_CBOARD_TYPE.FIND_BOARDNo_Using_Ch);
            int boardid = Board_Ch_Mapping[ch];  
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch); 

            try
            {
                if (logReg[ch] == null) return;
            }
            catch
            {
                NoError = false;
            }

            if (!NoError) return;

            //-
            //
            // -
            //AddTickStepAndTotalTime(ch, tickoption);

            // "Timestamp, Step, Mode, Voltage, Current, Capacity(Q), Energy(E), 
            string msgbasic = "";
            string msgcyclog = "";

            cls_devCyclerABT.struCyclerStatus cyInfo = new cls_devCyclerABT.struCyclerStatus();
            cls_stepInfo CurStInfo = new cls_stepInfo(this);
            cls_stepInfo.enumStepType eStepType;
            cls_stepInfo.enumStepMode eStepMode;

            cyInfo = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch];
            CurStInfo = m_ucStepInfo_List[ch];


            msgbasic = (boardid + 1).ToString() + "," + (ch + 1).ToString() + "," +       // Module, Channel, 
                        cyInfo.StartTime.ToString("yyyy-MM-dd HH:mm:ss") + "," +           // StartTime, 
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "," +               // EndTime, 
                        CurStInfo.m_totCycle.ToString() + "," + CurStInfo.m_curCycle.ToString() + "," +     // Total Cycle, Current Cycle, 
                        CurStInfo.m_currentStepNo.ToString() + ",";                           // Step No, 
            try
            {
                if (cyInfo.m_ChamberWarming)
                {
                    if (SystemLanguage == LanguageType.KOREAN) msgbasic = msgbasic + "챔버대기,,";
                    else msgbasic = msgbasic + "Chamber Waiting,,";
                }
                else
                {
                    // Step Type, STep Code, 
                    if (emgMsg.Length < 2)
                    {
                        eStepType = cyInfo.m_step.steptype;
                        eStepMode = cyInfo.m_step.stepmode;

                        //msgbasic = msgbasic + cyInfo.m_step.steptype.ToString();
                        if (SystemLanguage == LanguageType.KOREAN)
                        {
                            switch (eStepType)
                            {
                                case cls_stepInfo.enumStepType.Charge: msgbasic = msgbasic + "충전,"; break;
                                case cls_stepInfo.enumStepType.Discharge: msgbasic = msgbasic + "방전,"; break;
                                case cls_stepInfo.enumStepType.Rest: msgbasic = msgbasic + "휴지,"; break;
                                case cls_stepInfo.enumStepType.OCV: msgbasic = msgbasic + "OCV,"; break;
                                case cls_stepInfo.enumStepType.Pattern: msgbasic = msgbasic + "패턴,"; break;
                                default:
                                    msgbasic = msgbasic + eStepType.ToString() + ","; break;
                            }
                        }
                        else
                        {
                            msgbasic = msgbasic + eStepType.ToString() + ",";
                        }

                        if (cyInfo.m_STepStatus == cls_devCyclerABT.STEP_STATUS.FINISHING)
                        {
                            if (SystemLanguage == LanguageType.KOREAN)
                            {
                                msgbasic = msgbasic + "STEP종료,";
                            }
                            else
                            {
                                msgbasic = msgbasic + "Complete,";
                            }
                        }
                        else
                        {
                            if (SystemLanguage == LanguageType.KOREAN)
                            {
                                switch (eStepType)
                                {
                                    case cls_stepInfo.enumStepType.Charge: msgbasic = msgbasic + "충전진행,"; break;
                                    case cls_stepInfo.enumStepType.Discharge: msgbasic = msgbasic + "방전진행,"; break;
                                    case cls_stepInfo.enumStepType.Rest: msgbasic = msgbasic + "REST진행,"; break;
                                    case cls_stepInfo.enumStepType.OCV: msgbasic = msgbasic + "OCV진행,"; break;
                                    default: msgbasic = msgbasic + "작업진행,"; break;
                                }
                            }
                            else
                            {
                                switch (eStepType)
                                {
                                    case cls_stepInfo.enumStepType.Charge: msgbasic = msgbasic + "Charging,"; break;
                                    case cls_stepInfo.enumStepType.Discharge: msgbasic = msgbasic + "Discharging,"; break;
                                    case cls_stepInfo.enumStepType.Rest: msgbasic = msgbasic + "Resting,"; break;
                                    case cls_stepInfo.enumStepType.OCV: msgbasic = msgbasic + "OCV Resting,"; break;
                                    default: msgbasic = msgbasic + "ING,"; break;
                                }
                            }
                        }
                    }
                    else
                    {
                        msgbasic = msgbasic + emgMsg + ",,";
                    }
                }


                if (cyInfo.m_STepStatus == cls_devCyclerABT.STEP_STATUS.FINISHING)
                {

                        msgbasic = msgbasic + cyInfo.OGTime_Step_Final.Days.ToString("D2") + ":" + cyInfo.OGTime_Step_Final.Hours.ToString("D2") + ":" +
                                              cyInfo.OGTime_Step_Final.Minutes.ToString("D2") + ":" + cyInfo.OGTime_Step_Final.Seconds.ToString("D2") + ":" +
                                cyInfo.OGTime_Step_Final.Milliseconds.ToString("D3") + ",";
                    
                    msgbasic = msgbasic + CurStInfo.OGTime_Total_Final.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_Final.Hours.ToString("D2") + ":" +
                                            CurStInfo.OGTime_Total_Final.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_Final.Seconds.ToString("D2") + ":" +
                                            CurStInfo.OGTime_Total_Final.Milliseconds.ToString("D3") + ",";

                    msgcyclog = CurStInfo.OGTime_Total_Final.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_Final.Hours.ToString("D2") + ":" +
                                CurStInfo.OGTime_Total_Final.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_Final.Seconds.ToString("D2") + ":" +
                                CurStInfo.OGTime_Total_Final.Milliseconds.ToString("D3") + ",";

                    }
                else
                {
                    // Step Time, Total Time, 

                        msgbasic = msgbasic + cyInfo.OGTime_Step_4log.Days.ToString("D2") + ":" + cyInfo.OGTime_Step_4log.Hours.ToString("D2") + ":" +
                                              cyInfo.OGTime_Step_4log.Minutes.ToString("D2") + ":" + cyInfo.OGTime_Step_4log.Seconds.ToString("D2") + ":" +
                                              cyInfo.OGTime_Step_4log.Milliseconds.ToString("D3") + ",";


                        msgbasic = msgbasic + CurStInfo.OGTime_Total_4log.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Hours.ToString("D2") + ":" +
                                              CurStInfo.OGTime_Total_4log.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Seconds.ToString("D2") + ":" +
                                              CurStInfo.OGTime_Total_4log.Milliseconds.ToString("D3") + ",";

                        msgcyclog = CurStInfo.OGTime_Total_4log.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Hours.ToString("D2") + ":" +
                                    CurStInfo.OGTime_Total_4log.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Seconds.ToString("D2") + ":" +
                                    CurStInfo.OGTime_Total_4log.Milliseconds.ToString("D3") + ",";
                }

                if (cyInfo.m_STepStatus == cls_devCyclerABT.STEP_STATUS.FINISHING)
                {
                    // -
                    // Complete는 한번만.
                    // -
                    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.WHATEVER;
                }

                // InitV(V), Voltage(V), Current(A), Capacity(Ah), Energy(Wh), Power(W), 
                msgbasic = msgbasic + CurStInfo.LastInitVoltage.ToString("F3") + ","; 
                msgbasic = msgbasic + cyInfo.Current_V.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.Current_I.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurStep_Q.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurStep_E.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.Current_P.ToString("F3") + ",";

                // -
                msgcyclog = msgcyclog + CurStInfo.m_currentStepNo.ToString() + ",";
                msgcyclog = msgcyclog + cyInfo.m_step.steptype.ToString() + ",";
                msgcyclog = msgcyclog + cyInfo.Current_V.ToString("F3") + ",";
                msgcyclog = msgcyclog + cyInfo.Current_I.ToString("F3") + ",";
                msgcyclog = msgcyclog + cyInfo.CurStep_Q.ToString("F3") + ",";
                msgcyclog = msgcyclog + cyInfo.CurStep_E.ToString("F3") + ",";
                msgcyclog = msgcyclog + cyInfo.Current_P.ToString("F3") + ",";


                // ChargeCapacity(Ah), DischargeCapacity(Ah), ChargeEnergy(Wh), DischargeEnergy(Wh),
                msgbasic = msgbasic + cyInfo.CurrentCha_Q.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurrentDisch_Q.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurrentCha_E.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurrentDischa_E.ToString("F3"); // + ",";

                if (m_clsSys_Set.m_bUse_MBT || m_clsSys_Set.m_bUse_MCZ)
                {
                    bool useElem = false;
                    try
                    {
                        if (m_clsSys_Set.m_Sys_MBT.Count() > 0) useElem = true;
                    }
                    catch { }
                    try
                    {
                        if (m_clsSys_Set.m_Sys_MCZ.Count() > 0) useElem = true;
                    }
                    catch { }

                    if (useElem)
                    {
                        // Freq, Re, Im, Rs, Rct, T";
                        if (p_acirtype == ACIR_TYPE.MBT)
                        {
                            msgbasic = msgbasic + ",";
                            msgbasic = msgbasic + m_ucMbT_List[ch].MeasureData.freq.ToString("F3") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.RE * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.IM * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Mag * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Rs * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Rct * 1000.0).ToString("F5") + ",";
                            if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T < 100)
                            {
                                msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F2");
                            }
                            else
                            {
                                msgbasic = msgbasic + " ";
                            }
                        }
                        else
                        {
                            msgbasic = msgbasic + ",";
                            msgbasic = msgbasic + m_ucMcz_List[ch].MeasureData.freq.ToString("F3") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.RE * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.IM * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Mag * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Rs * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Rct * 1000.0).ToString("F5") + ",";
                            if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T < 100)
                            {
                                msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F2");
                            }
                            else
                            {
                                msgbasic = msgbasic + " ";
                            }
                        }
                    }
                }

                if (m_ucChamber.EnableFlag)
                //if (m_clsSys_Set.m_bUse_Chamber && m_clsSys_Set.m_Sys_Chamber != null)
                {
                    //for (int i = 0; i < m_clsSys_Set.m_Sys_Chamber.Count(); i++)
                    //{
                        //if (m_clsSys_Set.m_Sys_Chamber[i].Chamber_Use)
                        //{
                            msgbasic = msgbasic + "," + m_ucChamber.SP.ToString("F2"); // m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chamber_SP.ToString("F2");
                            msgbasic = msgbasic + "," + m_ucChamber.PV.ToString("F2"); // m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chamber_PV.ToString("F2");
                        //}
                    //}
                }

                if (m_ucChiller.EnableFlag)
                //if (m_clsSys_Set.m_bUse_Chiller &&  m_clsSys_Set.m_Sys_Chiller != null)
                {
                    //for (int i = 0; i < m_clsSys_Set.m_Sys_Chiller.Count(); i++)
                    //{
                    //if (m_clsSys_Set.m_Sys_Chiller[i].Chiller_Use)
                    //{
                    msgbasic = msgbasic + "," + m_ucChiller.SP.ToString("F2"); // m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_SP.ToString("F2");
                    msgbasic = msgbasic + "," + m_ucChiller.PV.ToString("F2"); // m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_PV.ToString("F2");
                    msgbasic = msgbasic + "," + m_ucChiller.Flow_SP.ToString("f2"); // m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_SP_Flow.ToString("F0");
                    msgbasic = msgbasic + "," + m_ucChiller.Flow_PV.ToString("f2"); // m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_PV_Flow.ToString("F0");
                        //}
                    //}
                }

                if (m_AUXEnableMain)
                {
                    bool isbaln = false;
                    if (m_ucBalancer != null)
                    {
                        if (m_ucBalancer.isBalancing)
                        {
                            for (int i = 0; i < m_ucBalancer.BalancingList.Length; i++)
                            {
                                if (m_ucBalancer.BalancingList[i] == 1)
                                {
                                    isbaln = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (isbaln)
                    {
                        switch (m_ucBalancer.BalancingResis)
                        {
                            case BALANCING_RESISTER_TYPE.R20: msgbasic = msgbasic + ", 20(Ω)"; break;
                            case BALANCING_RESISTER_TYPE.R40: msgbasic = msgbasic + ", 40(Ω)"; break;
                            case BALANCING_RESISTER_TYPE.R60: msgbasic = msgbasic + ", 60(Ω)"; break;
                        }

                        for (int i = 0; i < m_ucBalancer.BalancingList.Length; i++)
                        {
                            if (m_ucBalancer.BalancingList[i] == 1)
                            {
                                msgbasic += ((i + 1).ToString() + "/");
                            }
                        }
                    }
                    else
                    {
                        msgbasic = msgbasic + ",";
                    }

                    for (int i = 0; i < m_AUXValue.Length; i++)
                    {
                        msgbasic = msgbasic + "," + m_AUXValue[i].ToString("F3");
                    }
                }

                if (m_powersupply)
                {
                    msgbasic = msgbasic + "," + m_ucPowerSupply_PT.SP_Voltage.ToString("F2") + "," + m_ucPowerSupply_PT.PV_Voltage.ToString("F2");
                }
            }
            catch
            {
                msgbasic = msgbasic + " logErr";
            }
            WriteLogOut(ch, msgbasic);
            WriteCyclerLogOut(ch, msgcyclog);

            //m_eStepType[ch] = cyInfo.m_step.steptype;
            //m_eStepMode[ch] = cyInfo.m_step.stepmode;
        }

        public void WriteStepResLog(int ch, string msg, ABT.eNUM_CutOFF_Type cotype)
        {
            bool NoError = true;
            //int rlchno = GetChNumber(ch); //, U_CBOARD_TYPE.FIND_BOARDNo_Using_Ch);
            int boardid = Board_Ch_Mapping[ch];
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);
            cls_stepInfo CurStInfo = new cls_stepInfo(this);

            try
            {
                if (logStepRes[ch] == null) return;
            }
            catch
            {
                NoError = false;
            }

            if (!NoError) return;

            try
            {
                if ( msg.Length < 2 &&
                     ( m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype > cls_stepInfo.enumStepType.CYCLE_END  &&
                       m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype < cls_stepInfo.enumStepType.WORK_END
                     )                     
                   )
                {
                    // "Timestamp, Step No, Step, Mode, Current Cycle, Total Cycle, Cut_Off Type, Initial Voltage(V), Voltage(V), Current(A), Capacity(Ah), Energy(Wh), Power(W), Freq(Hz), Re(mΩ), Im(mΩ), Mag(mΩ), Rs(mΩ), Rct(mΩ), Temp(℃)";
                    string msgbasic = "";
                    CurStInfo = m_ucStepInfo_List[ch];

                    // msgbasic = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ",";
                    msgbasic = CurStInfo.OGTime_Total_4log.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Hours.ToString("D2") + ":" +
                               CurStInfo.OGTime_Total_4log.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Seconds.ToString("D2") + ":" +
                               CurStInfo.OGTime_Total_4log.Milliseconds.ToString("D3") + ",";

                    msgbasic = msgbasic + m_ucStepInfo_List[ch].m_currentStepNo.ToString() + ",";                   
                    
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype.ToString() + ",";
                    //if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Charge ||
                    //m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Discharge ||
                    //m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Pattern)
                    //{
                    //    if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CP ||
                    //    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CV)
                    //    {
                    //        msgbasic = msgbasic + "[CPCV], ";
                    //    }
                    //    else if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode > cls_stepInfo.enumStepMode.REST &&
                    //             m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode < cls_stepInfo.enumStepMode.OCV)
                    //    {
                    //        msgbasic = msgbasic + "[" + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode.ToString() + "], ";
                    //    }
                    //    else
                    //    {
                    //        msgbasic = msgbasic + ",";
                    //    }
                    //}
                    //else
                    //{
                    //    msgbasic = msgbasic + ",";
                    //}


                    //int m_curidx = m_ucStepInfo_List[ch].m_depthCycle - 1;
                    //if (m_curidx < 0) m_curidx = 0;
                    //msgbasic = msgbasic + m_ucStepInfo_List[ch].m_curCycle[m_curidx].ToString() + ",";
                    //msgbasic = msgbasic + m_ucStepInfo_List[ch].m_totCycle[m_curidx].ToString() + ",";
                    msgbasic = msgbasic + m_ucStepInfo_List[ch].m_curCycle.ToString() + ",";
                    msgbasic = msgbasic + m_ucStepInfo_List[ch].m_totCycle.ToString() + ",";

                    switch (cotype)
                    {
                        case eNUM_CutOFF_Type.TIME: msgbasic = msgbasic + "Time, "; break;
                        case eNUM_CutOFF_Type.VOLTAGE: msgbasic = msgbasic + "Voltage, "; break;
                        case eNUM_CutOFF_Type.CURRENT: msgbasic = msgbasic + "Current, "; break;
                        case eNUM_CutOFF_Type.CAPACITY: msgbasic = msgbasic + "Capacity, "; break;
                        case eNUM_CutOFF_Type.DOD: msgbasic = msgbasic + "Capacity[DOD], "; break;
                        case eNUM_CutOFF_Type.AUX_VOLTAGE: msgbasic = msgbasic + "AUX Voltage, "; break;
                        case eNUM_CutOFF_Type.AUX_TEMP: msgbasic = msgbasic + "AUX Temperature, "; break;
                        case eNUM_CutOFF_Type.SAFETY: msgbasic = msgbasic + "Safety Violation, "; break;
                        case eNUM_CutOFF_Type.CAN: msgbasic = msgbasic + "CAN, "; break;
                        case eNUM_CutOFF_Type.TEMPERATURE: msgbasic = msgbasic + "Temperature, "; break;
                        case eNUM_CutOFF_Type.ENERGY: msgbasic = msgbasic + "Energy[Wh], "; break;
                        case eNUM_CutOFF_Type.deltaVoltage: msgbasic = msgbasic + "dV, "; break;
                        case eNUM_CutOFF_Type.SOC: msgbasic = msgbasic + "Capacity[SOC], "; break;
                        case eNUM_CutOFF_Type.NONE: msgbasic = msgbasic + ","; break;
                        default: msgbasic = msgbasic + "Other Reason, "; break;
                    }
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].StartVolt.ToString("F3") + ",";


                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V.ToString("F3") + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I.ToString("F3") + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_Q.ToString("F3") + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_E.ToString("F3") + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_P.ToString("F3") + ",";

                    if (m_clsSys_Set.m_bUse_MBT || m_clsSys_Set.m_bUse_MCZ)
                    {
                        if (p_acirtype == ACIR_TYPE.MBT)
                        {
                            msgbasic = msgbasic + m_ucMbT_List[ch].MeasureData.freq.ToString("F3") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.RE * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.IM * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Mag * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Rs * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Rct * 1000.0).ToString("F5") + ",";
                        }
                        else
                        {
                            msgbasic = msgbasic + m_ucMcz_List[ch].MeasureData.freq.ToString("F3") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.RE * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.IM * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Mag * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Rs * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Rct * 1000.0).ToString("F5") + ",";
                        }
                        // ghbaik2
                        msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F3");
                    }

                    logStepRes[ch].WriteLine(msgbasic);
                    logStepRes[ch].Flush();
                }
                else if (msg.Length > 1)
                {
                    logStepRes[ch].WriteLine(msg);
                    logStepRes[ch].Flush();
                }
                
            }
            catch { }
        }

        public void WriteBasicLogwithNyquist(int ch, ACIR_TYPE acirtype)
        {
            bool NoError = true;
            int boardid = Board_Ch_Mapping[ch];
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);
            try
            {
                //-- for Debug
                // if (ch != 0) return;
                //rlchno = ch - m_ucCycler_ABT_List[m_].ChannelStartIndex;

                try
                {
                    if (acirtype == ACIR_TYPE.MBT)
                    {
                        typelistacir[ch] = 1;
                        p_acirtype = ACIR_TYPE.MBT;
                    }
                    else
                    {
                        typelistacir[ch] = 2;
                        p_acirtype = ACIR_TYPE.MCZ;
                    }
                }
                catch { }

                if (m_bGraph_RT_ACIA)
                {
                    if (m_Graph_RT_ACIA != null)
                    {
                        if (acirtype == ACIR_TYPE.MBT)
                        {
                            m_Graph_RT_ACIA.Add_Value_Nyquist(m_ucMbT_List[ch].MeasureData.RE*1000, m_ucMbT_List[ch].MeasureData.IM*1000);
                            m_Graph_RT_ACIA.Add_Value_Bode(m_ucMbT_List[ch].MeasureData.freq, m_ucMbT_List[ch].MeasureData.Mag*1000, m_ucMbT_List[ch].MeasureData.Ph);
                            //m_Graph_RT_ACIA.Add_Value_Nyquist(m_ucMbT_List[ch].MeasureData.RE, m_ucMbT_List[ch].MeasureData.IM);
                            //m_Graph_RT_ACIA.Add_Value_Bode(m_ucMbT_List[ch].MeasureData.freq, m_ucMbT_List[ch].MeasureData.Mag, m_ucMbT_List[ch].MeasureData.Ph);
                        }
                        else
                        {
                            m_Graph_RT_ACIA.Add_Value_Nyquist(m_ucMcz_List[ch].MeasureData.RE*1000, m_ucMcz_List[ch].MeasureData.IM*1000);
                            m_Graph_RT_ACIA.Add_Value_Bode(m_ucMcz_List[ch].MeasureData.freq, m_ucMcz_List[ch].MeasureData.Mag*1000, m_ucMcz_List[ch].MeasureData.Ph);
                            //m_Graph_RT_ACIA.Add_Value_Nyquist(m_ucMcz_List[ch].MeasureData.RE, m_ucMcz_List[ch].MeasureData.IM);
                            //m_Graph_RT_ACIA.Add_Value_Bode(m_ucMcz_List[ch].MeasureData.freq, m_ucMcz_List[ch].MeasureData.Mag, m_ucMcz_List[ch].MeasureData.Ph);
                        }
                    }
                }
            }
            catch { }


            try
            {
                if (logReg[ch] == null) return;
            }
            catch
            {
                NoError = false;
            }

            if (!NoError) return;

            //-
            //
            // -
            //AddTickStepAndTotalTime(ch, tickoption);

            // "Timestamp, Step, Mode, Voltage, Current, Capacity(Q), Energy(E), 
            string msgbasic = "";
            string msgcyclog = "";

            cls_devCyclerABT.struCyclerStatus cyInfo = new cls_devCyclerABT.struCyclerStatus();
            cls_stepInfo CurStInfo = new cls_stepInfo(this);
            cls_stepInfo.enumStepType eStepType;
            cls_stepInfo.enumStepMode eStepMode;

            cyInfo = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch];
            CurStInfo = m_ucStepInfo_List[ch];


            msgbasic = (boardid + 1).ToString() + "," + (ch + 1).ToString() + "," +       // Module, Channel, 
                        cyInfo.StartTime.ToString("yyyy-MM-dd HH:mm:ss") + "," +           // StartTime, 
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "," +               // EndTime, 
                        CurStInfo.m_totCycle.ToString() + "," + CurStInfo.m_curCycle.ToString() + "," +     // Total Cycle, Current Cycle, 
                        CurStInfo.m_currentStepNo.ToString() + ",";                           // Step No, 
            try
            {
                // Step Type, STep Code, 
                
                eStepType = cyInfo.m_step.steptype;
                eStepMode = cyInfo.m_step.stepmode;
                //if (cyInfo.m_STepStatus == cls_devCyclerABT.STEP_STATUS.FINISHING)
                //{
                //    eStepType = m_eStepType[ch];
                //    eStepMode = m_eStepMode[ch];
                //}

                //msgbasic = msgbasic + cyInfo.m_step.steptype.ToString();
                if (SystemLanguage == LanguageType.KOREAN)
                {
                    switch (eStepType)
                    {
                        case cls_stepInfo.enumStepType.Charge: msgbasic = msgbasic + "충전,"; break;
                        case cls_stepInfo.enumStepType.Discharge: msgbasic = msgbasic + "방전,"; break;
                        case cls_stepInfo.enumStepType.Rest: msgbasic = msgbasic + "휴지,"; break;
                        case cls_stepInfo.enumStepType.OCV: msgbasic = msgbasic + "OCV,"; break;
                        case cls_stepInfo.enumStepType.Pattern: msgbasic = msgbasic + "패턴,"; break;
                        default:
                            msgbasic = msgbasic + eStepType.ToString() + ","; break;
                    }
                }
                else
                {
                    msgbasic = msgbasic + eStepType.ToString() + ",";
                }

                //if (eStepType == cls_stepInfo.enumStepType.Charge || eStepType == cls_stepInfo.enumStepType.Discharge || eStepType == cls_stepInfo.enumStepType.Pattern)
                //{
                //    if (eStepMode == cls_stepInfo.enumStepMode.CPCV_CP || eStepMode == cls_stepInfo.enumStepMode.CPCV_CV)
                //    {
                //        msgbasic = msgbasic + "[CPCV], ";
                //    }
                //    else if (eStepMode > cls_stepInfo.enumStepMode.REST && eStepMode < cls_stepInfo.enumStepMode.OCV)
                //    {
                //        msgbasic = msgbasic + "[" + eStepMode.ToString() + "], ";
                //    }
                //    else
                //    {
                //        msgbasic = msgbasic + ",";
                //    }
                //}
                //else 
                //{
                //    msgbasic = msgbasic + ",";
                //}

                if (cyInfo.m_STepStatus == cls_devCyclerABT.STEP_STATUS.FINISHING)
                {
                    if (SystemLanguage == LanguageType.KOREAN)
                    {
                        msgbasic = msgbasic + "STEP종료,";
                    }
                    else
                    {
                        msgbasic = msgbasic + "Complete,";
                    }
                }
                else
                {
                    if (SystemLanguage == LanguageType.KOREAN)
                    {
                        switch (eStepType)
                        {
                            case cls_stepInfo.enumStepType.Charge: msgbasic = msgbasic + "충전진행,"; break;
                            case cls_stepInfo.enumStepType.Discharge: msgbasic = msgbasic + "방전진행,"; break;
                            case cls_stepInfo.enumStepType.Rest: msgbasic = msgbasic + "REST진행,"; break;
                            case cls_stepInfo.enumStepType.OCV: msgbasic = msgbasic + "OCV진행,"; break;
                            default: msgbasic = msgbasic + "작업진행,"; break;
                        }
                    }
                    else
                    {
                        switch (eStepType)
                        {
                            case cls_stepInfo.enumStepType.Charge: msgbasic = msgbasic + "Charging,"; break;
                            case cls_stepInfo.enumStepType.Discharge: msgbasic = msgbasic + "Discharging,"; break;
                            case cls_stepInfo.enumStepType.Rest: msgbasic = msgbasic + "Resting,"; break;
                            case cls_stepInfo.enumStepType.OCV: msgbasic = msgbasic + "OCV Resting,"; break;
                            default: msgbasic = msgbasic + "ING,"; break;
                        }
                    }
                }               


                if (cyInfo.m_STepStatus == cls_devCyclerABT.STEP_STATUS.FINISHING)
                {

                    msgbasic = msgbasic + cyInfo.OGTime_Step_Final.Days.ToString("D2") + ":" + cyInfo.OGTime_Step_Final.Hours.ToString("D2") + ":" +
                                cyInfo.OGTime_Step_Final.Minutes.ToString("D2") + ":" + cyInfo.OGTime_Step_Final.Seconds.ToString("D2") + ":" +
                                cyInfo.OGTime_Step_Final.Milliseconds.ToString("D3") + ",";

                    msgbasic = msgbasic + CurStInfo.OGTime_Total_Final.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_Final.Hours.ToString("D2") + ":" +
                                            CurStInfo.OGTime_Total_Final.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_Final.Seconds.ToString("D2") + ":" +
                                            CurStInfo.OGTime_Total_Final.Milliseconds.ToString("D3") + ",";

                    msgcyclog = CurStInfo.OGTime_Total_Final.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_Final.Hours.ToString("D2") + ":" +
                                CurStInfo.OGTime_Total_Final.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_Final.Seconds.ToString("D2") + ":" +
                                CurStInfo.OGTime_Total_Final.Milliseconds.ToString("D3") + ",";

                }
                else
                {
                    // Step Time, Total Time, 

                    msgbasic = msgbasic + cyInfo.OGTime_Step_4log.Days.ToString("D2") + ":" + cyInfo.OGTime_Step_4log.Hours.ToString("D2") + ":" +
                                          cyInfo.OGTime_Step_4log.Minutes.ToString("D2") + ":" + cyInfo.OGTime_Step_4log.Seconds.ToString("D2") + ":" +
                                          cyInfo.OGTime_Step_4log.Milliseconds.ToString("D3") + ",";


                    msgbasic = msgbasic + CurStInfo.OGTime_Total_4log.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Hours.ToString("D2") + ":" +
                                          CurStInfo.OGTime_Total_4log.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Seconds.ToString("D2") + ":" +
                                          CurStInfo.OGTime_Total_4log.Milliseconds.ToString("D3") + ",";

                    msgcyclog = CurStInfo.OGTime_Total_4log.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Hours.ToString("D2") + ":" +
                                CurStInfo.OGTime_Total_4log.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Seconds.ToString("D2") + ":" +
                                CurStInfo.OGTime_Total_4log.Milliseconds.ToString("D3") + ",";
                }

                if (cyInfo.m_STepStatus == cls_devCyclerABT.STEP_STATUS.FINISHING)
                {
                    // -
                    // Complete는 한번만.
                    // -
                    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.WHATEVER;
                }

                // InitV(V), Voltage(V), Current(A), Capacity(Ah), Energy(Wh), Power(W), 
                msgbasic = msgbasic + CurStInfo.LastInitVoltage.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.Current_V.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.Current_I.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurStep_Q.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurStep_E.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.Current_P.ToString("F3") + ",";

                // -
                msgcyclog = msgcyclog + CurStInfo.m_currentStepNo.ToString() + ",";
                msgcyclog = msgcyclog + cyInfo.m_step.steptype.ToString() + ",";
                msgcyclog = msgcyclog + cyInfo.Current_V.ToString("F3") + ",";
                msgcyclog = msgcyclog + cyInfo.Current_I.ToString("F3") + ",";
                msgcyclog = msgcyclog + cyInfo.CurStep_Q.ToString("F3") + ",";
                msgcyclog = msgcyclog + cyInfo.CurStep_E.ToString("F3") + ",";
                msgcyclog = msgcyclog + cyInfo.Current_P.ToString("F3") + ",";


                // ChargeCapacity(Ah), DischargeCapacity(Ah), ChargeEnergy(Wh), DischargeEnergy(Wh),
                msgbasic = msgbasic + cyInfo.CurrentCha_Q.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurrentDisch_Q.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurrentCha_E.ToString("F3") + ",";
                msgbasic = msgbasic + cyInfo.CurrentDischa_E.ToString("F3"); // + ",";

                if (m_clsSys_Set.m_bUse_MBT || m_clsSys_Set.m_bUse_MCZ)
                {
                    bool useElem = false;
                    try
                    {
                        if (m_clsSys_Set.m_Sys_MBT.Count() > 0) useElem = true;
                    }
                    catch { }
                    try
                    {
                        if (m_clsSys_Set.m_Sys_MCZ.Count() > 0) useElem = true;
                    }
                    catch { }

                    if (useElem)
                    {
                        // Freq, Re, Im, Rs, Rct, T";
                        if (p_acirtype == ACIR_TYPE.MBT)
                        {
                            msgbasic = msgbasic + ",";
                            msgbasic = msgbasic + m_ucMbT_List[ch].MeasureData.freq.ToString("F3") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.RE * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.IM * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Mag * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Rs * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Rct * 1000.0).ToString("F5") + ",";
                            if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T < 100)
                            {
                                msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F2");
                            }
                            else
                            {
                                msgbasic = msgbasic + " ";
                            }
                        }
                        else
                        {
                            msgbasic = msgbasic + ",";
                            msgbasic = msgbasic + m_ucMcz_List[ch].MeasureData.freq.ToString("F3") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.RE * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.IM * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Mag * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Rs * 1000.0).ToString("F5") + ",";
                            msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Rct * 1000.0).ToString("F5") + ",";
                            if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T < 100)
                            {
                                msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F2");
                            }
                            else
                            {
                                msgbasic = msgbasic + " ";
                            }
                        }
                    }
                }

                if (m_clsSys_Set.m_bUse_Chamber && m_clsSys_Set.m_Sys_Chamber != null)
                {
                    for (int i = 0; i < m_clsSys_Set.m_Sys_Chamber.Count(); i++)
                    {
                        if (m_clsSys_Set.m_Sys_Chamber[i].Chamber_Use)
                        {
                            msgbasic = msgbasic + "," + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chamber_SP.ToString("F2");
                            msgbasic = msgbasic + "," + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chamber_PV.ToString("F2");
                        }
                    }
                }

                if (m_clsSys_Set.m_bUse_Chiller &&  m_clsSys_Set.m_Sys_Chiller != null)
                {
                    for (int i = 0; i < m_clsSys_Set.m_Sys_Chiller.Count(); i++)
                    {
                        if (m_clsSys_Set.m_Sys_Chiller[i].Chiller_Use)
                        {
                            msgbasic = msgbasic + "," + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_SP.ToString("F2");
                            msgbasic = msgbasic + "," + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_PV.ToString("F2");
                            msgbasic = msgbasic + "," + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_SP_Flow.ToString("F0");
                            msgbasic = msgbasic + "," + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_SP_Flow.ToString("F0");
                        }
                    }
                }

                if (m_AUXEnableMain)
                {
                    bool isbaln = false;
                    if (m_ucBalancer != null)
                    {
                        if (m_ucBalancer.isBalancing)
                        {
                            for (int i = 0; i < m_ucBalancer.BalancingList.Length; i++)
                            {
                                if (m_ucBalancer.BalancingList[i] == 1)
                                {
                                    isbaln = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (isbaln)
                    {
                        switch (m_ucBalancer.BalancingResis)
                        {
                            case BALANCING_RESISTER_TYPE.R20: msgbasic = msgbasic + ", 20(Ω)"; break;
                            case BALANCING_RESISTER_TYPE.R40: msgbasic = msgbasic + ", 40(Ω)"; break;
                            case BALANCING_RESISTER_TYPE.R60: msgbasic = msgbasic + ", 60(Ω)"; break;
                        }

                        for (int i = 0; i < m_ucBalancer.BalancingList.Length; i++)
                        {
                            if (m_ucBalancer.BalancingList[i] == 1)
                            {
                                msgbasic += ((i + 1).ToString() + "/");
                            }
                        }
                    }
                    else
                    {
                        msgbasic = msgbasic + ",";
                    }

                    for (int i = 0; i < m_AUXValue.Length; i++)
                    {
                        msgbasic = msgbasic + "," + m_AUXValue[i].ToString("F3");
                    }
                }

                if (m_powersupply)
                {
                    msgbasic = msgbasic + "," + m_ucPowerSupply_PT.SP_Voltage.ToString("F2") + "," + m_ucPowerSupply_PT.PV_Voltage.ToString("F2");                    
                }
            }
            catch
            {
                msgbasic = msgbasic + " logErr";
            }
            WriteLogOut(ch, msgbasic);
            //WriteCyclerLogOut(ch, msgcyclog);

            //m_eStepType[ch] = cyInfo.m_step.steptype;
            //m_eStepMode[ch] = cyInfo.m_step.stepmode;

            ReNewChDispInformation(ch);
        }

        private void WriteLogOut(int ch, string msg)
        {
            bool NoError = true;
            try
            {
                if (logReg[ch] == null) return;
            }
            catch
            {
                NoError = false;
            }
            if (!NoError) return;

            try
            {
                logReg[ch].WriteLine(msg);
                logReg[ch].Flush();
            }
            catch { }
        }

        // --------------------------------------------------------------------------------
        //
        // --------------------------------------------------------------------------------
        //public void WriteCyclerLog(int ch)
        //{
        //    bool NoError = true;
        //    //int rlchno = GetChNumber(ch); //, U_CBOARD_TYPE.FIND_BOARDNo_Using_Ch);
        //    int boardid = Board_Ch_Mapping[ch];
        //    int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);

        //    try
        //    {
        //        if (logCycler[ch] == null) return;
        //    }
        //    catch
        //    {
        //        NoError = false;
        //    }

        //    if (!NoError) return;

        //    // "Timestamp, Step, Mode, Voltage, Current, Capacity(Q), Energy(E), Freq, Re, Im, Rs, Rct";
        //    string msgbasic = "", msgcycler = "";

        //    msgbasic = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ",";
        //    msgbasic = msgbasic + m_ucStepInfo_List[ch].m_currentStepNo.ToString() + ",";
        //    try
        //    {
        //        if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Wait_Charge ||
        //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Wait_Discharge ||
        //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Wait_InsulTest ||
        //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Wait_MBT ||
        //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Wait_MCZ ||
        //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Wait_OCV ||
        //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Wait_Rest ||
        //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Pause ||
        //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Wait_Pause )
        //        {
        //            msgbasic = msgbasic + "Pause,";
        //        }
        //        else
        //        {
        //            msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype.ToString() + ",";

        //            //if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Charge ||
        //            //    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Discharge ||
        //            //    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype == cls_stepInfo.enumStepType.Pattern)
        //            //{
        //            //    if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CP ||
        //            //        m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CV)
        //            //    {
        //            //        msgbasic = msgbasic + "[CPCV],";
        //            //    }
        //            //    else
        //            //    if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode > cls_stepInfo.enumStepMode.REST &&
        //            //        m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode < cls_stepInfo.enumStepMode.OCV)
        //            //    {
        //            //        msgbasic = msgbasic + "[" + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode.ToString() + "],";
        //            //    }
        //            //    else
        //            //    {
        //            //        msgbasic = msgbasic + ",";
        //            //    }
        //            //}
        //            //else
        //            //{
        //            //    msgbasic = msgbasic + ",";
        //            //}
        //        }

        //        msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V.ToString("F3") + ",";
        //        msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I.ToString("F3") + ",";
        //        msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_Q.ToString("F3") + ",";
        //        msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_E.ToString("F3") + ",";
        //        msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_P.ToString("F3") + ",";

        //        msgcycler = msgbasic;

        //        if (m_clsSys_Set.m_bUse_MBT || m_clsSys_Set.m_bUse_MCZ)
        //        {
        //            bool useElem = false;
        //            try
        //            {
        //                if (m_clsSys_Set.m_Sys_MBT.Count() > 0) useElem = true;
        //            }
        //            catch { }
        //            try
        //            {
        //                if (m_clsSys_Set.m_Sys_MCZ.Count() > 0) useElem = true;
        //            }
        //            catch { }

        //            if (useElem)
        //            {
        //                // Freq, Re, Im, Rs, Rct, T";
        //                if (p_acirtype == ACIR_TYPE.MBT)
        //                {
        //                    msgbasic = msgbasic + m_ucMbT_List[ch].MeasureData.freq.ToString("F3") + ",";
        //                    msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.RE * 1000.0).ToString("F5") + ",";
        //                    msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.IM * 1000.0).ToString("F5") + ",";
        //                    msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Mag * 1000.0).ToString("F5") + ",";
        //                    msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Rs * 1000.0).ToString("F5") + ",";
        //                    msgbasic = msgbasic + (m_ucMbT_List[ch].MeasureData.Rct * 1000.0).ToString("F5") + ",";

        //                    if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T < 100)
        //                    {
        //                        msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F2");
        //                    }
        //                    else
        //                    {
        //                        msgbasic = msgbasic + " ";
        //                    }
        //                }
        //                else
        //                {
        //                    msgbasic = msgbasic + m_ucMcz_List[ch].MeasureData.freq.ToString("F3") + ",";
        //                    msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.RE * 1000.0).ToString("F5") + ",";
        //                    msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.IM * 1000.0).ToString("F5") + ",";
        //                    msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Mag * 1000.0).ToString("F5") + ",";
        //                    msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Rs * 1000.0).ToString("F5") + ",";
        //                    msgbasic = msgbasic + (m_ucMcz_List[ch].MeasureData.Rct * 1000.0).ToString("F5") + ",";

        //                    if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T < 100)
        //                    {
        //                        msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F2");
        //                    }
        //                    else
        //                    {
        //                        msgbasic = msgbasic + " ";
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        msgbasic = msgbasic + " logErr";
        //    }
        //    //WriteLogOut(ch, msgbasic);
        //    msgcycler = msgbasic;
        //    WriteCyclerLogOut(ch, msgcycler);
        //}

        // ghbaik
        private void WriteCyclerLogOut(int ch, string msg)
        {
            bool NoError = true;

            try
            {
                if (logCycler[ch] == null) return;
            }
            catch
            {
                NoError = false;
            }
            if (!NoError) return;

            try
            {
                logCycler[ch].WriteLine(msg);
                logCycler[ch].Flush();
            }
            catch { }
        }
        
        private void CloseCyclerLog(int ch)
        {
            try
            {
                if (logCycler[ch] != null) logCycler[ch].Close();
                if (cfile[ch] != null) cfile[ch].Close();
            }
            catch { }

            try
            {
                logCycler[ch] = null;
                logCyclerPath[ch] = "";
                cfile[ch] = null;
            }
            catch { }
        }
        ////+ Add by LBG : Cycler Step End Data 기록 부분 추가
        public void WriteCyclerResOut(int ch, string msg)
        {
            bool NoError = true;
            //int rlchno = GetChNumber(ch); //, U_CBOARD_TYPE.FIND_BOARDNo_Using_Ch);
            int boardid = Board_Ch_Mapping[ch];
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);
            cls_stepInfo CurStInfo = new cls_stepInfo(this);

            try
            {
                if (logCyclerRes[ch] == null) return;
            }
            catch
            {
                NoError = false;
            }

            if (!NoError) return;

            try
            {
                if (msg == "")
                {
                    // "Timestamp, Step, Mode, Voltage, Current, Capacity(Q), Energy(E), Freq, Re, Im, Rs, Rct";
                    string msgbasic = "";
                    CurStInfo = m_ucStepInfo_List[ch];

                    //msgbasic = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ",";
                    msgbasic = CurStInfo.OGTime_Total_4log.Days.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Hours.ToString("D2") + ":" +
                              CurStInfo.OGTime_Total_4log.Minutes.ToString("D2") + ":" + CurStInfo.OGTime_Total_4log.Seconds.ToString("D2") + ":" +
                              CurStInfo.OGTime_Total_4log.Milliseconds.ToString("D3") + ",";

                    msgbasic = msgbasic + m_ucStepInfo_List[ch].m_currentStepNo.ToString() + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype.ToString() + ",";
                    //if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CP ||
                    //    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode == cls_stepInfo.enumStepMode.CPCV_CV)
                    //{
                    //    msgbasic = msgbasic + "[CPCV],";
                    //}
                    //else if (m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode > cls_stepInfo.enumStepMode.REST &&
                    //         m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode < cls_stepInfo.enumStepMode.OCV)
                    //{
                    //    msgbasic = msgbasic + "[" + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode.ToString() + "],";
                    //}
                    //else
                    //{
                    //    msgbasic = msgbasic + ",";
                    //}

                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V.ToString("F3") + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I.ToString("F3") + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_Q.ToString("F3") + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].CurStep_E.ToString("F3") + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_P.ToString("F3") + ",";
                    msgbasic = msgbasic + m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_T.ToString("F2");

                    logCyclerRes[ch].WriteLine(msgbasic);
                }
                else
                {
                    logCyclerRes[ch].WriteLine(msg);
                }
                logCyclerRes[ch].Flush();
            }
            catch { }
        }
        //-

        // -------------------------------------
        // ghbaik
        // -------------------------------------
        private void CloseLog(int ch)
        {
            try
            {
                if (logReg[ch] != null) logReg[ch].Close();
            }
            catch { }

            try
            {
                logReg[ch] = null;
            }
            catch { }
        }

        // -------------------------------------
        // ghbaik
        // -------------------------------------
        private void CloseStepResLog(int ch)
        {
            try
            {
                if (logStepRes[ch] != null) logStepRes[ch].Close();
            }
            catch { }

            try
            {
                logStepRes[ch] = null;
            }
            catch { }
        }

        // -------------------------------------
        // ghbaik
        // -------------------------------------
        private void CloseCyclerResLog(int ch)
        {
            try
            {
                if (logCyclerRes[ch] != null) logCyclerRes[ch].Close();
            }
            catch { }

            try
            {
                logCyclerRes[ch] = null;
            }
            catch { }
        }



        // --------------------------------------------------------------------------------
        //
        // --------------------------------------------------------------------------------
        public void EndTest(int ch)
        {
            IsActivateEnding[ch] = 1;
        }

        public void EndTest2ndStep(int ch, bool beStopped)
        {
            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

            // ----------------------------
            // 실행중인 스케쥴이 없다면 종료
            // ----------------------------
            if (!IsOnTesting[ch]) return;

            // ------------------------------------------
            // 필요하다면 Timer 죽일것.
            // -----------------------------------------
            IsOnTesting[ch] = false; // 다시 false로 복구

            // ----------------------------
            // 전압이 안 떠있으면 의미 없음.
            // ----------------------------
            try
            {
                if (isChannelAlived(ch))
                {
                    m_ucCycler_ABT_List[boardid].ClearStatusFlag(bzch);
                    m_ucCycler_ABT_List[boardid].ForceToStandByABT(bzch);
                }
            }
            catch { }

            try
            {
                m_ucUDDS_List[ch].boolForceExit = true;
            }
            catch { }

            try
            {
                if (m_ucMbT_List[ch].isConnected)
                {
                    m_ucMbT_List[ch].DisCoNnect();
                }
            }
            catch { }

            try
            {
                if (m_ucMcz_List[ch].isConnected)
                {
                    m_ucMcz_List[ch].StopSerial();
                }
            }
            catch { }

            if (m_ucChamber.isConnected)
            {
                m_ucChamber.StopAction();
                m_ucChamber.StopSerial();
            }
            if (m_ucChiller.isConnected)
            {
                m_ucChiller.StopAction();
                m_ucChiller.StopSerial();
            }


            if (m_ucStepInfo_List == null) { return; }
            if (m_ucStepInfo_List.Count <= ch) { return; }

            cls_stepInfo CurStInfo = new cls_stepInfo(this);
            try
            {
                CurStInfo = m_ucStepInfo_List[ch];

                if (CurStInfo == null) { return; }
                if (CurStInfo.m_currentStepNo < 0) { return; }
            }
            catch
            {
            }

            CurStInfo.TestEndTime = DateTime.Now;
            m_ucStepInfo_List[ch] = CurStInfo;
            // --------------------------
            // TOS
            // --------------------------
            if (!tos_iswritting)
            {
                WriteTOSLog(ch);
            }

            if (m_ucBalancer != null)
            {
                if (m_ucBalancer.isBalancing)
                {
                    m_ucBalancer.isBalancing = false;
                    m_ucBalancer.SendBalancingOffCmd();
                }
            }

            // -----------------------------
            // ghbaik            
            // -----------------------------
            Display_Channel_Status m_dispChStatus = new Display_Channel_Status();
            m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(ch);


            // ---------------------
            // Pattern 중간에 세울때
            // ---------------------
            if (m_ucStepInfo_List[ch].m_steplist[m_ucStepInfo_List[ch].m_currentStepNo].steptype == cls_stepInfo.enumStepType.Pattern)
            {
                if (m_ucUDDS_List[ch].isConnected) m_ucUDDS_List[ch].STOPPattern();
            }

            // ---------------------
            // 
            // ---------------------
            if (beStopped)
            {
                m_dispChStatus.ch_s_Step_Type = STEP_TYPE.STOP;
            }
            else
            {
                m_dispChStatus.ch_s_Step_Type = STEP_TYPE.WORK_END;
            }
            m_CurChStatusInfo.CH_StepType = STEP_TYPE.WORK_END;

            m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);
            m_ucChannel_Status.Display_Data_ChOnly(ch);

            // ---------------------
            // 
            // ---------------------
            m_ucChannel_Status.SaveChannelStatus();


            try
            {                                
                
            }
            catch { }
            AddTickStepAndTotalTime(ch, 0);
            WriteBasicLog(ch, "Test Complete");
            WriteStepResLog(ch, "", ABT.eNUM_CutOFF_Type.NONE);
            
            ReNewChDispInformation(ch);

            m_dispChStatus.isTesting = false;
            m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);

            //m_CurChStatusInfo.CH_StepType = STEP_TYPE.NONE;
            // IsOnTesting[ch] = false; // 다시 false로 복구

            logCond[ch] = 0;
            logBuff[ch] = 0;
         

            CloseLog(ch);
            CloseStepResLog(ch);
            CloseCyclerLog(ch);
            CloseCyclerResLog(ch);

            IsActivateEnding[ch] = 0;

            CurStInfo.m_currentStepNo = -1;
            m_ucStepInfo_List[ch] = CurStInfo;

        }

        // ---------------------------------------------------
        // ch : channel number, base 0 (+1 to display)
        // ---------------------------------------------------
        public void EndCurrentStep(int ch, eNUM_CutOFF_Type cotype)
        {
            try
            {
                // delay logging
                logBuff[ch] = logCond[ch];
            }
            catch { }

            // ------------------------------------------
            // 필요하다면 Timer 죽일것.
            // 예를들어, ACIA 타이머 같은것.
            // ------------------------------------------
            balancingActivated[ch] = 0;


            if (m_ucStepInfo_List == null) { EndTest2ndStep(ch, true); return; }
            if (m_ucStepInfo_List.Count <= ch) { EndTest2ndStep(ch, true); return; }

            // ------------------------
            //
            // ------------------------
            if (m_ucStepInfo_List[ch].m_steplist[m_ucStepInfo_List[ch].m_currentStepNo].steptype > cls_stepInfo.enumStepType.CYCLE_END &&
                m_ucStepInfo_List[ch].m_steplist[m_ucStepInfo_List[ch].m_currentStepNo].steptype < cls_stepInfo.enumStepType.WORK_END)
            {
                m_ucChannel_Status.SaveChannelStatus();
            }
            ClearStatusFlag(ch);


            // ---------------------
            // Pattern 중간에 세울때
            // ---------------------
            if (m_ucUDDS_List[ch].isConnected || (m_ucStepInfo_List[ch].m_steplist[m_ucStepInfo_List[ch].m_currentStepNo].steptype == cls_stepInfo.enumStepType.Pattern))
            {
                m_ucUDDS_List[ch].ENdPattern();
            }
            
            if (m_ucMbT_List[ch].isConnected)
            {
                m_ucMbT_List[ch].DisCoNnect();
            }

            if (m_ucMcz_List[ch].isConnected)
            {
                m_ucMcz_List[ch].StopSerial();
            }

            if (m_ucBalancer != null)
            {
                if (m_ucBalancer.isBalancing)
                {
                    m_ucBalancer.isBalancing = false;
                    m_ucBalancer.SendBalancingOffCmd();
                }
            }

            if (m_ucCANSigCtrl.isConnected)
            {
                m_ucCANSigCtrl.StopPCANComm();
            }

            cls_stepInfo CurStInfo = new cls_stepInfo(this);

            try
            {
                CurStInfo = m_ucStepInfo_List[ch];

                if (CurStInfo == null) { EndTest2ndStep(ch, true); return; }
                if (CurStInfo.m_currentStepNo < 0) { EndTest2ndStep(ch, true); return; }

                // ghbaik
                if (CurStInfo.m_steplist[CurStInfo.m_currentStepNo].steptype == cls_stepInfo.enumStepType.MBT ||
                    CurStInfo.m_steplist[CurStInfo.m_currentStepNo].steptype == cls_stepInfo.enumStepType.MCZ)
                {
                    if (m_Graph_RT_ACIA != null)
                    {
                        if (m_bGraph_RT_ACIA)
                        {
                            m_Graph_RT_ACIA.nyqu_activeIndex++;
                            m_Graph_RT_ACIA.bodeZ_activeIndex++;
                            m_Graph_RT_ACIA.bodeT_activeIndex++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Mainframe[CurrentStepEnd::3817] - " + ex.Message);
                EndTest2ndStep(ch, true);
                return;
            }

            // -----------------------------
            // 여기로 이동
            // -----------------------------
            try
            {
                int boardid = Board_Ch_Mapping[ch];
                int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);

                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_ChamberWarming = false;

                if (!CurStInfo.isTempPaused)
                {

                    cls_stepInfo.struStep _mstep = new cls_stepInfo.struStep();
                    _mstep = CurStInfo.m_steplist[CurStInfo.m_currentStepNo];

                    //+ Add by LBG : Step 종료시 Cycler Data 별도 저장
                    if (_mstep.steptype == cls_stepInfo.enumStepType.Rest
                     || _mstep.steptype == cls_stepInfo.enumStepType.OCV
                     || _mstep.steptype == cls_stepInfo.enumStepType.Charge
                     || _mstep.steptype == cls_stepInfo.enumStepType.Discharge
                     || _mstep.steptype == cls_stepInfo.enumStepType.Pattern
                     || _mstep.steptype == cls_stepInfo.enumStepType.MBT
                     || _mstep.steptype == cls_stepInfo.enumStepType.MCZ)
                    {
                        // ---
                        // Cycler Log
                        // ---
                        m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.FINISHING;
                        //
                        AddTickStepAndTotalTime(ch, 0);
                        WriteBasicLog(ch, "");
                        logBuff[ch] = logCond[ch];

                        // -------------------------
                        // STep Result
                        // -------------------------
                        WriteStepResLog(ch, "", cotype);
                        if (_mstep.steptype != cls_stepInfo.enumStepType.MBT && _mstep.steptype != cls_stepInfo.enumStepType.MCZ)
                        {
                            WriteCyclerResOut(ch, "");
                        }

                        // -
                        // Time Reset
                        // -
                        AddTickStepAndTotalTime(ch, 3);
                        //m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.WHATEVER;
                    }
                    else
                    {
                        WriteStepResLog(ch, "", cotype);
                    }
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine("Mainframe[CurrentStepEnd::3786] - " + ex.Message);
                EndTest2ndStep(ch, true);
                return;
            }
            ////-
            /// 

            Display_Channel_Status m_dispChStatus = new Display_Channel_Status();
            m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(ch);
            m_dispChStatus.ch_s_CutOffType = cotype;  // ghbaik
            m_dispChStatus.isChamberWarming = false;
            m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);

            bool isallocated = false;
            int stepnumber = 0;
            if (cotype != eNUM_CutOFF_Type.NONE)
            {
                // 특정번호로 점프                
                switch (cotype)
                {
                    case eNUM_CutOFF_Type.VOLTAGE:
                        if (CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_V_Enabled)
                        {
                            isallocated = true;
                            stepnumber = CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_V_StepNo;
                        }
                        break;

                    case eNUM_CutOFF_Type.CURRENT:
                        if (CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_I_Enabled)
                        {
                            isallocated = true;
                            stepnumber = CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_I_StepNo;
                        }
                        break;

                    case eNUM_CutOFF_Type.TIME:
                        if (CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_Time_Enabled)
                        {
                            isallocated = true;
                            stepnumber = CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_Time_StepNo;
                        }
                        break;

                    case eNUM_CutOFF_Type.CAPACITY:
                        if (CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_Q_Enabled)
                        {
                            isallocated = true;
                            stepnumber = CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_Q_StepNo;
                        }
                        break;

                    case eNUM_CutOFF_Type.ENERGY:
                        if (CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_E_Enabled)
                        {
                            isallocated = true;
                            stepnumber = CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_E_StepNo;
                        }
                        break;

                    case eNUM_CutOFF_Type.DOD:
                        // ----------------
                        // Energy는 어떻게?
                        // ----------------
                        if (CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_Percent_Q_Enabled)
                        {
                            isallocated = true;
                            stepnumber = CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_Percent_Q_StepNo;
                        }
                        break;

                    case eNUM_CutOFF_Type.SOC:

                        if (CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_Percent_Q_Enabled)
                        {
                            isallocated = true;
                            stepnumber = CurStInfo.m_steplist[CurStInfo.m_currentStepNo].cutoffCondition.CutOff_Percent_Q_StepNo;
                        }
                        break;

                    case eNUM_CutOFF_Type.AUX_VOLTAGE:
                        isallocated = true;
                        stepnumber = m_AuxEndStepNumber[ch];
                        break;

                    case eNUM_CutOFF_Type.deltaVoltage:
                        break;

                    default:
                        break;
                }
            }

            //cls_stepInfo.struStep _mstep = new cls_stepInfo.struStep();
            //_mstep = CurStInfo.m_steplist[CurStInfo.m_currentStepNo];
            //_mstep.endtime = DateTime.Now;
            //CurStInfo.m_steplist[CurStInfo.m_currentStepNo] = _mstep;

            //-----------------------------
            //여기로 이동
            //---------------------------- -
            //try
            //{
            //    int boardid = Board_Ch_Mapping[ch];
            //    m_ucCycler_ABT_List[boardid].MakeABTReadPacket();

            //    if (!CurStInfo.isTempPaused)
            //    {
            //        -------------------------
            //        STep Result
            //        ------------------------ -
            //       WriteStepResLog(ch, "", cotype);


            //        cls_stepInfo.struStep _mstep = new cls_stepInfo.struStep();
            //        _mstep = CurStInfo.m_steplist[CurStInfo.m_currentStepNo];

            //        +Add by LBG : Step 종료시 Cycler Data 별도 저장
            //        if (_mstep.steptype == cls_stepInfo.enumStepType.Rest
            //         || _mstep.steptype == cls_stepInfo.enumStepType.OCV
            //         || _mstep.steptype == cls_stepInfo.enumStepType.Charge
            //         || _mstep.steptype == cls_stepInfo.enumStepType.Discharge
            //         || _mstep.steptype == cls_stepInfo.enumStepType.Pattern
            //         || _mstep.steptype == cls_stepInfo.enumStepType.MBT
            //         || _mstep.steptype == cls_stepInfo.enumStepType.MCZ)
            //        {
            //            ---
            //            Cycler Log
            //            -- -
            //            if (_mstep.steptype != cls_stepInfo.enumStepType.MBT && _mstep.steptype != cls_stepInfo.enumStepType.MCZ)
            //            {
            //                WriteCyclerResOut(ch, "");
            //            }

            //            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);
            //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.FINISHING;
            //            AddTickStepAndTotalTime(ch, 0);
            //            WriteBasicLog(ch, "", 0);
            //            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.WHATEVER;
            //        }
            //    }

            //}
            //catch (Exception ex)
            //{
            //    Debug.WriteLine("Mainframe[CurrentStepEnd::3786] - " + ex.Message);
            //    EndTest2ndStep(ch, true);
            //    return;
            //}
            ////-
            ///

            if (isallocated)
            {             
                if (stepnumber <= 0)
                {
                    CurStInfo.m_currentStepNo++;
                }
                else
                {
                    CurStInfo.m_currentStepNo = stepnumber - 1;
                }
            }
            else
            {
                CurStInfo.m_currentStepNo++;
            }
            isallocated = false;

            m_currentStep[ch] = CurStInfo.m_currentStepNo;
            m_ucStepInfo_List[ch] = CurStInfo;

            if (StartCurrentStep(ch, false))
            {
                m_timelimit[ch] = -1;
                EndCurrentStep(ch, eNUM_CutOFF_Type.NONE);
            }

            if (IsActivateEnding[ch] > 0)
            {
                IsActivateEnding[ch] = 0;
                EndTest2ndStep(ch, false);
            }
        }
        // --
        //
        // --
        public void EndCurrentCPCV_CP_Step(int ch)
        {
            int CurrentNo = 0;

            if (m_ucStepInfo_List == null) { EndTest2ndStep(ch, true); return; }
            if (m_ucStepInfo_List.Count <= ch) { EndTest2ndStep(ch, true); return; }

            cls_stepInfo CurStInfo = new cls_stepInfo(this);
            try
            {
                CurStInfo = m_ucStepInfo_List[ch];

                if (CurStInfo == null) { EndTest2ndStep(ch, true); return; }
                if (CurStInfo.m_currentStepNo < 0) { EndTest2ndStep(ch, true); return; }

                // ghbaik
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Mainframe[CurrentStepEnd::4135] - " + ex.Message);
                EndTest2ndStep(ch, true);
                return;
            }

            CurrentNo = CurStInfo.m_currentStepNo;

            if (CurStInfo.m_steplist == null) { EndTest2ndStep(ch, true); return;  }
            if (CurrentNo >= CurStInfo.m_steplist.Count) { EndTest2ndStep(ch, true); return; }

            //if (CurStInfo.m_steplist[CurrentNo].stepmode != cls_stepInfo.enumStepMode.CPCV_CP)
            //{
            //    Debug.WriteLine("Mainframe[CurrentStepEnd::4147] - CPCV Step error");
            //    EndTest2ndStep(ch);
            //    return;
            //}


            cls_stepInfo.struStep _step = CurStInfo.m_steplist[CurrentNo];
            _step.stepmode = cls_stepInfo.enumStepMode.CPCV_CV;
            CurStInfo.m_steplist[CurrentNo] = _step;


            // ghbaik2
            m_ucStepInfo_List[ch] = CurStInfo;

            // ghbaik2
            //int rlchno = GetChNumber(ch); //, U_CBOARD_TYPE.USE_CURRENT_ComBOARD);

            //double volth = 0.0, voltl = 0.0, curh = 0.0, curl = 0.0;

            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

            double refvalue = 0, secondvalue = 0; //, measV = 0;

            refvalue = (double)CurStInfo.m_steplist[CurrentNo].operaCondition.fltVolt;
            secondvalue = m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_I;

            if (_step.steptype == cls_stepInfo.enumStepType.Charge)
            {
                if (refvalue < 0) refvalue *= (-1);
                if (secondvalue < 0) secondvalue *= (-1);
            }
            else
            {
                if (refvalue > 0) refvalue *= (-1);
                if (secondvalue > 0) secondvalue *= (-1);
            }

            m_ucCycler_ABT_List[boardid].Write_CCCV_PacketABT(bzch, refvalue, secondvalue);

            //WriteBasicLogTag(ch, "Step : " + CurrentNo.ToString() + ",   Intv : " + CurStInfo.m_steplist[CurrentNo].wIntv.ToString());
            //templog.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + " : Start finish");
        }

        // ------------------------------------------------
        // ghccc
        // Safety 조건, 알람 발생등의 상황
        // 현재 Step 정지하고, 화면 깜박임.
        // ------------------------------------------------
        public void SuspendCurrentStep(int ch)
        {
            // --------------------------------------
            // Test중이 아니라면 일시중지를 할 수 없다.
            // --------------------------------------
            if (!IsOnTesting[ch]) return;
            // --------------------------------------

            int CurrentNo; // = mtControlData[ch].CurrentNo;
            cls_stepInfo CurStInfo = new cls_stepInfo(this);
            Display_Channel_Status m_dispChStatus = new Display_Channel_Status();

            try
            {
                if (m_ucStepInfo_List == null) { EndTest2ndStep(ch, true); return ; }
                if (m_ucStepInfo_List.Count <= ch) { EndTest2ndStep(ch, true); return ; }
            }
            catch { }

            CurStInfo = m_ucStepInfo_List[ch];
            try
            {
                if (CurStInfo == null) { EndTest2ndStep(ch, true); return ; }
                if (CurStInfo.m_currentStepNo < 0) { EndTest2ndStep(ch, true); return ; }
            }
            catch { }

            // --------------------------------------------------
            // 일시정지 재진입 방지
            // --------------------------------------------------
            if (CurStInfo.isTempPaused) return;

            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

            CurrentNo = CurStInfo.m_currentStepNo;

            if (CurStInfo.m_steplist == null) { return ; }
            if (CurrentNo >= CurStInfo.m_steplist.Count) { EndTest2ndStep(ch, true); return ; }

            cls_stepInfo.struStep mStep = new cls_stepInfo.struStep();

            //Debug.WriteLine("Ch=" + (ch + 1).ToString() + ", RealCh=" + bzch.ToString() + "," + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " >> STepType=" +
            //                CurStInfo.m_steplist[CurrentNo].steptype.ToString() + ",  STepMode=" + CurStInfo.m_steplist[CurrentNo].stepmode.ToString());

            
            m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(ch);
            m_dispChStatus.ch_s_CutOffType = eNUM_CutOFF_Type.NONE; // ghbaik
            m_dispChStatus.ch_s_Step_Type = STEP_TYPE.PAUSE;
            m_dispChStatus.ch_s_isPaused = true;

            //TimeSpan ts = DateTime.Now - m_dispChStatus.ch_s_Step_Time;
            //m_dispChStatus.ch_s_Spent_Time = m_dispChStatus.ch_s_Spent_Time.Add(ts);

            //ts = DateTime.Now - m_dispChStatus.ch_s_Total_Time;
            //m_dispChStatus.ch_s_TotSpent_Time = m_dispChStatus.ch_s_TotSpent_Time.Add(ts);

            m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);

            mStep = CurStInfo.m_steplist[CurrentNo];

            switch (mStep.steptype)
            {
                case cls_stepInfo.enumStepType.Pattern:
                    m_ucUDDS_List[ch].PAUSEPattern();
                    m_ucCycler_ABT_List[boardid].Write_Rest_PacketABT_byCC0A(bzch);
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_Pattern;
                    break;

                case cls_stepInfo.enumStepType.MBT:
                    m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                    m_ucMbT_List[ch].STOPAcia();
                    m_ucMbT_List[ch].DisCoNnect();
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_MBT;
                    break;

                case cls_stepInfo.enumStepType.MCZ:  // ghbaik
                    m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                    m_ucMcz_List[ch].StopSerial();
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_MCZ;
                    break;

                case cls_stepInfo.enumStepType.Charge:
                    m_ucCycler_ABT_List[boardid].Write_Rest_PacketABT_byCC0A(bzch);                             
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_Charge;
                    break;

                case cls_stepInfo.enumStepType.Discharge:
                    m_ucCycler_ABT_List[boardid].Write_Rest_PacketABT_byCC0A(bzch);
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_Discharge;
                    break;

                case cls_stepInfo.enumStepType.Rest:
                    m_ucCycler_ABT_List[boardid].Write_Rest_PacketABT_byCC0A(bzch);
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_Rest;
                    break;

                // ghbaik
                case cls_stepInfo.enumStepType.OCV:
                    m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_OCV;
                    break;

                case cls_stepInfo.enumStepType.Pause:
                    m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_Pause;
                    break;

                case cls_stepInfo.enumStepType.Ready:
                    m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_Ready;
                    break;

                default:
                    m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                    mStep.steptype = cls_stepInfo.enumStepType.Wait_Ready;
                    break;

            }

            // ------------------
            // 일시정지
            // ------------------
            CurStInfo.isTempPaused = true;

            m_ucCycler_ABT_List[boardid].SetPauseTime(bzch);
            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype = mStep.steptype;

            //ts = DateTime.Now - CurStInfo.TestReStartTime;
            //CurStInfo.TestSpentTime = CurStInfo.TestSpentTime.Add(DateTime.Now - CurStInfo.TestReStartTime);
            
            CurStInfo.m_steplist[CurrentNo] = mStep;

            m_ucStepInfo_List[ch] = CurStInfo;

            AddTickStepAndTotalTime(ch, 2);
            WriteBasicLog(ch, "Pause");
        }

        // ------------------------------------------------
        // ghccc
        // 정지상태의 현재 Step 재개
        // ------------------------------------------------
        public void ResumeCurrentStep(int ch)
        {
            int CurrentNo; // = mtControlData[ch].CurrentNo;
            cls_stepInfo CurStInfo = new cls_stepInfo(this);
           //Display_Channel_Status m_dispChStatus = new Display_Channel_Status();

            try
            {
                if (m_ucStepInfo_List == null) { EndTest2ndStep(ch, true); return; }
                if (m_ucStepInfo_List.Count <= ch) { EndTest2ndStep(ch, true); return; }
            }
            catch { }

            CurStInfo = m_ucStepInfo_List[ch];

            try
            {
                if (CurStInfo == null) { EndTest2ndStep(ch, true); return; }
                if (CurStInfo.m_currentStepNo < 0) { EndTest2ndStep(ch, true); return; }
            }
            catch { }

            // -----------------------------------------
            // 일시정지 상태가 아니라면 Resume 할 수 없다.
            // -----------------------------------------
            if (!CurStInfo.isTempPaused) return;

            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

            CurrentNo = CurStInfo.m_currentStepNo;

            if (CurStInfo.m_steplist == null) { return; }
            if (CurrentNo >= CurStInfo.m_steplist.Count) { EndTest2ndStep(ch, true); return; }

            cls_stepInfo.struStep mStep = new cls_stepInfo.struStep();
            mStep = CurStInfo.m_steplist[CurrentNo];

            Display_Channel_Status m_dispChStatus = new Display_Channel_Status();
            m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(ch);

            double volth = 0.0, voltl = 0.0, curh = 0.0, curl = 0.0;

            m_timelimit[ch] = -1;
            volth = Math.Abs((double)(CurStInfo.m_safety.safety_volt_h)) * 1000;
            voltl = Math.Abs((double)(CurStInfo.m_safety.safety_volt_l)) * 1000;
            curh = (double)(CurStInfo.m_safety.safety_curr_h) * 1000;
            curl = (double)CurStInfo.m_safety.safety_curr_l * 1000;

            bool isPossible = true;

            switch (mStep.steptype)
            {
                case cls_stepInfo.enumStepType.Wait_Pattern:
                    mStep.steptype = cls_stepInfo.enumStepType.Pattern;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.PATTERN;
                    break;

                case cls_stepInfo.enumStepType.Wait_MBT:
                    mStep.steptype = cls_stepInfo.enumStepType.MBT;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.ACIA;
                    break;

                case cls_stepInfo.enumStepType.Wait_MCZ:  // ghbaik
                    mStep.steptype = cls_stepInfo.enumStepType.MCZ;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.ACIA;
                    break;

                case cls_stepInfo.enumStepType.Wait_Charge:
                    mStep.steptype = cls_stepInfo.enumStepType.Charge;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.CHARGE;
                    break;

                case cls_stepInfo.enumStepType.Wait_Discharge:
                    mStep.steptype = cls_stepInfo.enumStepType.Discharge;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.DISCHARGE;
                    break;

                case cls_stepInfo.enumStepType.Wait_Rest:
                    mStep.steptype = cls_stepInfo.enumStepType.Rest;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.REST;
                    break;

                case cls_stepInfo.enumStepType.Wait_OCV:
                    mStep.steptype = cls_stepInfo.enumStepType.OCV;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.OCV;
                    break;

                case cls_stepInfo.enumStepType.Wait_Pause:
                    mStep.steptype = cls_stepInfo.enumStepType.Pause;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.PAUSE;
                    break;

                case cls_stepInfo.enumStepType.Wait_Ready:
                    mStep.steptype = cls_stepInfo.enumStepType.Ready;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.READY;
                    break;

                default:
                    isPossible = false;
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.NONE;
                    break;
            }

            // -------------------------------------
            // Wait 상태가 아니라면, Resume 할수 없다.
            // -------------------------------------
            if (!isPossible) { return; }

            // --------------------------------------------
            // 충방전은 모아서 여기서 처리
            // --------------------------------------------
            switch (mStep.steptype)
            {
                case cls_stepInfo.enumStepType.Pattern:
                    //string pattern_path = CurStInfo.m_steplist[CurrentNo].strPath;
                    m_ucUDDS_List[ch].RESUMEPattern();
                    break;

                case cls_stepInfo.enumStepType.MBT:
                    #region
                    //m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                    //m_timelimit[ch] = 5;
                    //if (m_ucMbT_List[ch] != null)
                    //{
                    //    if (m_ucMbT_List.Count > ch)
                    //    {
                    //        int midx = m_clsSys_Link.Get_MBT_Index(ch);
                    //        m_ucMbT_List[ch].strTCPIP = m_clsSys_Set.m_Sys_MBT[midx].MBT_IP;
                    //        m_ucMbT_List[ch].strTCPPort = "2000"; //.strTCPIP = m_clsSys_Set.m_Sys_MBT[midx].MBT_TCP_Port;

                    //        if (m_ucMbT_List[ch].isConnected)
                    //        {
                    //            m_ucMbT_List[ch].DisCoNnect();
                    //        }
                    //        m_ucMbT_List[ch].CONnect();

                    //        m_timelimit[ch] = 240;  // 4 min, 240 sec
                    //    }
                    //}
                    #endregion
                    break;

                case cls_stepInfo.enumStepType.MCZ:  // ghbaik
                    #region
                    //m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                    //m_timelimit[ch] = 5;
                    //if (m_ucMcz_List[ch] != null)
                    //{
                    //    if (m_ucMcz_List.Count > ch)
                    //    {
                    //        int midx = m_clsSys_Link.Get_MxZ_Index(ch);
                    //        m_ucMcz_List[ch].mcz_comport_number = m_clsSys_Set.m_Sys_MCZ[midx].MCZ_COM_Port;
                    //        m_ucMcz_List[ch].StartSerial();

                    //        if (m_ucMcz_List[ch].isConnected)
                    //        {
                    //            m_ucMcz_List[ch].mcz_login();
                    //        }

                    //        m_timelimit[ch] = 240;
                    //    }
                    //}
                    #endregion
                    break;

                case cls_stepInfo.enumStepType.Charge:
                case cls_stepInfo.enumStepType.Discharge:
                case cls_stepInfo.enumStepType.Rest:
                case cls_stepInfo.enumStepType.OCV:  // ghbaik

                    #region
                    double refvalue = 0.0, secondvalue = 0.0;

                    // ---------------------------
                    // Board Index : base 0
                    // ---------------------------
                    refvalue = 0.0;
                    secondvalue = 0.0;
                    switch (mStep.stepmode)
                    {
                        case cls_stepInfo.enumStepMode.REST:
                            m_ucCycler_ABT_List[boardid].Write_Rest_PacketABT_byCC0A(bzch);
                            break;
                        case cls_stepInfo.enumStepMode.STANDBY:
                            m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                            break;
                        case cls_stepInfo.enumStepMode.OCV:
                            m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, true);
                            break;

                        case cls_stepInfo.enumStepMode.CC:
                            #region
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CC; // ghbaik

                            switch (mStep.steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = mStep.operaCondition.fltCurrent;
                                    if (refvalue < 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = mStep.operaCondition.fltCurrent;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].Write_CC_PacketABT(bzch, refvalue, secondvalue, false);
                            #endregion
                            break;

                        case cls_stepInfo.enumStepMode.CV:
                            #region
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CV; // ghbaik

                            switch (mStep.steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = (double)mStep.operaCondition.fltVolt;
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = (double)mStep.operaCondition.fltVolt;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].Write_CV_PacketABT(bzch, refvalue);
                            #endregion
                            break;

                        case cls_stepInfo.enumStepMode.CCCV:
                            #region
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CCCV; // ghbaik

                            switch (mStep.steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = (double)mStep.operaCondition.fltVolt;
                                    secondvalue = (double)mStep.operaCondition.fltCurrent;
                                    if (secondvalue < 0)
                                    {
                                        secondvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = (double)mStep.operaCondition.fltVolt;
                                    secondvalue = (double)mStep.operaCondition.fltCurrent;
                                    if (secondvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                        secondvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].Write_CCCV_PacketABT(bzch, refvalue, secondvalue);
                            #endregion
                            break;

                        case cls_stepInfo.enumStepMode.CP:
                            #region
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CP; // ghbaik

                            switch (mStep.steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = mStep.operaCondition.fltValue;
                                    if (refvalue < 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = mStep.operaCondition.fltValue;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].Write_CP_PacketABT(bzch, refvalue, secondvalue, false);
                            #endregion
                            break;

                        case cls_stepInfo.enumStepMode.CR:
                            #region
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CR; // ghbaik

                            switch (mStep.steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = mStep.operaCondition.fltValue;
                                    if (refvalue < 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = mStep.operaCondition.fltValue;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].Write_CR_PacketABT(bzch, refvalue, secondvalue, false);
                            #endregion
                            break;

                        case cls_stepInfo.enumStepMode.CPCV_CP:
                            #region
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CPCV; // ghbaik
                            secondvalue = 0;
                            switch (CurStInfo.m_steplist[CurrentNo].steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = (double)mStep.operaCondition.fltCPValue;
                                    if (refvalue < 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = (double)mStep.operaCondition.fltCPValue; //.fltValue; // .fltCPValue;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].Write_CP_PacketABT(bzch, refvalue, secondvalue, false);
                            #endregion
                            break;

                        default:
                            m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                            break;
                    }
                    #endregion

                    #region Resume 할때는 EIS는 제외. (남은시간 및 EIS 측정시간 문제 소지)
                    //if (m_clsAppSet.Enable_Set.Enable_ACIR)
                    //{
                    //    if (CurStInfo.m_steplist[CurrentNo].acia_status == cls_stepInfo.StepACIA.MBT_ON ||
                    //        CurStInfo.m_steplist[CurrentNo].acia_status == cls_stepInfo.StepACIA.MBT_ON_W_CYCLER)
                    //    {
                    //        m_timelimitSUB[ch] = 5;

                    //        if (m_ucMbT_List[ch] != null)
                    //        {
                    //            if (m_ucMbT_List.Count > ch)
                    //            {
                    //                int midx = m_clsSys_Link.Get_MBT_Index(ch);
                    //                m_ucMbT_List[ch].strTCPIP = m_clsSys_Set.m_Sys_MBT[midx].MBT_IP;
                    //                m_ucMbT_List[ch].strTCPPort = "2000"; //.strTCPIP = m_clsSys_Set.m_Sys_MBT[midx].MBT_TCP_Port;

                    //                if (m_ucMbT_List[ch].isConnected)
                    //                {
                    //                    m_ucMbT_List[ch].DisCoNnect();
                    //                }

                    //                m_ucMbT_List[ch].CONnect();

                    //                m_timelimitSUB[ch] = 240;  // 4 min, 240 sec
                    //            }
                    //        }
                    //    }

                    //    if (CurStInfo.m_steplist[CurrentNo].acia_status == cls_stepInfo.StepACIA.MXZ_ON ||
                    //        CurStInfo.m_steplist[CurrentNo].acia_status == cls_stepInfo.StepACIA.MXZ_ON_W_CYCLER)
                    //    {
                    //        m_timelimitSUB[ch] = 5;
                    //        if (m_ucMcz_List[ch] != null)
                    //        {
                    //            if (m_ucMcz_List.Count > ch)
                    //            {
                    //                int midx = m_clsSys_Link.Get_MxZ_Index(ch);
                    //                m_ucMcz_List[ch].mcz_comport_number = m_clsSys_Set.m_Sys_MCZ[midx].MCZ_COM_Port;
                    //                m_ucMcz_List[ch].StartSerial();

                    //                if (m_ucMcz_List[ch].isConnected)
                    //                {
                    //                    m_ucMcz_List[ch].mcz_login();
                    //                }

                    //                m_timelimitSUB[ch] = 240;
                    //            }
                    //        }
                    //    }
                    //}
                    #endregion
                    break;
            }

            CurStInfo.isTempPaused = false;

            m_ucCycler_ABT_List[boardid].SetResumeTime(bzch);
            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.steptype = mStep.steptype;
            // CurStInfo.TestReStartTime = DateTime.Now;

            m_dispChStatus.ch_s_isPaused = false;
            m_dispChStatus.ch_s_Total_Time = DateTime.Now;
            m_dispChStatus.ch_s_Step_Time = DateTime.Now;

            m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);

            CurStInfo.m_steplist[CurrentNo] = mStep;
            
            m_ucStepInfo_List[ch] = CurStInfo;

            // --------------------------------
            // MBT/MCZ는 resume이 Restart임
            // --------------------------------
            if (mStep.steptype == cls_stepInfo.enumStepType.MBT || mStep.steptype == cls_stepInfo.enumStepType.MCZ)
            {
                if (StartCurrentStep(ch, false))
                {
                    m_timelimit[ch] = -1;
                    EndCurrentStep(ch, eNUM_CutOFF_Type.NONE);
                }
            }
        }

        // ------------------------------------------------
        // ghccc
        // 다음 Step으로 이동 
        // ------------------------------------------------
        public void SkipCurrentStep(int ch)
        {
            m_timelimit[ch] = -1;
            EndCurrentStep(ch, eNUM_CutOFF_Type.NONE);
        }

        // ---------------------------------------------------
        //
        // ---------------------------------------------------
        public bool StartCurrentStep(int ch, bool forceFinish)
        {
            int CurrentNo; // = mtControlData[ch].CurrentNo;
            cls_stepInfo CurStInfo = new cls_stepInfo(this);


            if (forceFinish) { EndTest2ndStep(ch, true); return false; }
            try
            {
                if (m_ucStepInfo_List == null) { EndTest2ndStep(ch, true); return false; }
                if (m_ucStepInfo_List.Count <= ch) { EndTest2ndStep(ch, true); return false; }
            }
            catch { }

            CurStInfo = m_ucStepInfo_List[ch];
            try
            {
                if (CurStInfo == null) { EndTest2ndStep(ch, true); return false; }
                if (CurStInfo.m_currentStepNo < 0) { EndTest2ndStep(ch, true); return false; }
            }
            catch { }

            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

            m_AuxEndStepNumber[ch] = 0;

            CurrentNo = CurStInfo.m_currentStepNo;

            if (CurStInfo.m_steplist == null) { return false; }
            if (CurrentNo >= CurStInfo.m_steplist.Count) { EndTest2ndStep(ch, true); return false; }

            // ghbaik2
            cls_stepInfo.struStep mStep = new cls_stepInfo.struStep();


            // -----------------------------
            // 
            // ------------------------------
            try
            {                
                mStep = CurStInfo.m_steplist[CurrentNo];
                mStep.Chamber_MaintainUse = mStep.Chamber_MaintainUse_buff;

                // ----------------------------------------
                // DOD의 경우는 여기서 조건을 구성한다.
                // ghbaik
                // ----------------------------------------

                if (mStep.cutoffCondition.CutOff_Percent_Q_Enabled)
                {
                    if (mStep.cutoffCondition.CutOff_Percent_Q_RefStep >= 0)
                    {
                        double m_CumQ = CurStInfo.m_steplist[mStep.cutoffCondition.CutOff_Percent_Q_RefStep].cmmu_Qh;
                        double m_CumW = CurStInfo.m_steplist[mStep.cutoffCondition.CutOff_Percent_Q_RefStep].cmmu_Wh;
                        double dPerc = mStep.cutoffCondition.CutOff_Percent_Q / 100;
                        if (mStep.cutoffCondition.CutOff_Percent_Q > 0) m_CumQ *= dPerc;
                        //m_CumQ *= 1000;
                        mStep.cutoffCondition.CutOff_E_Value = (float)m_CumQ;

                        Debug.WriteLine("    >>>> STep=" + CurrentNo.ToString() + ", Perc=" + mStep.cutoffCondition.CutOff_Percent_Q.ToString() + ", QValue=" + mStep.cutoffCondition.CutOff_E_Value.ToString());
                    }
                }
                else
                {
                    mStep.cutoffCondition.CutOff_Percent_Q = 0;
                }

                // ----------------------
                // 
                if (m_ChamberReact[ch])
                {
                    mStep.Chamber_MaintainUse = false;
                    m_ChamberReact[ch] = false;
                }



                CurStInfo.m_steplist[CurrentNo] = mStep;                
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step = mStep;
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].ResetInStep();
                m_ucCycler_ABT_List[boardid].SetStartTime(bzch);

                // -
                // Reset
                // -
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Mainframe[CurrentStepStart::4020] - " + ex.Message);
                EndTest2ndStep(ch, true);
                return false;
            }

            // ----------
            //
            // ----------
            CurStInfo.isTempPaused = false;
            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].isPaused = false;

            // ------------------
            // Initial Voltage
            // ------------------
            CurStInfo.LastInitVoltage = (float)m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].Current_V;

            // ghbaik2
            m_ucStepInfo_List[ch] = CurStInfo;

            Display_Channel_Status m_dispChStatus = new Display_Channel_Status();            
            m_dispChStatus = m_ucChannel_Status.Get_Disp_CH_Status(ch);
           // m_dispChStatus.ch_s_Backup_Alarm = false;
            m_dispChStatus.ch_s_CutOffType = eNUM_CutOFF_Type.NONE; // ghbaik
            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.NONE; // ghbaik

            // --
            //
            // --

            logopt[ch] = 0;
            // -----------------------------
            // Chamber 조건 먼저 검사
            // ------------------------------
            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_ChamberWarming = false;
            if (m_ucChamber.EnableFlag)
            {
                if (CurStInfo.m_steplist[CurrentNo].Chamber_Enable)
                {
                    if (CurStInfo.m_steplist[CurrentNo].Chamber_MaintainUse)
                    {
                        if (Math.Abs(m_ucChamber.SP - CurStInfo.m_steplist[CurrentNo].Chamber_SP) > 0.1)
                        {
                            m_ucChamber.SP = CurStInfo.m_steplist[CurrentNo].Chamber_SP;
                            m_ucChamber.Inclination = 1.0f;
                            m_ucChamber.SendWriteSPValue();
                            Thread.Sleep(100);
                            m_ucChamber.StartAction();
                            Thread.Sleep(100);
                            m_ucChamber.StopAction();

                            m_ChamberReact[ch] = true;

                            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_ChamberWarming = true;
                            return false;
                        }
                        m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_ChamberWarming = false;
                    }
                }
            }


            logopt[ch] = 0;
            switch (CurStInfo.m_steplist[CurrentNo].steptype)
            {
                case cls_stepInfo.enumStepType.CYCLE_START:
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.CYCLE_START;
                    break;

                case cls_stepInfo.enumStepType.CYCLE_END:
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.CYCLE_END;
                    break;

                case cls_stepInfo.enumStepType.Pattern:
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.PATTERN;
                    break;


                case cls_stepInfo.enumStepType.MBT:

                case cls_stepInfo.enumStepType.MCZ:  // ghbaik
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.ACIA;
                    break;

                case cls_stepInfo.enumStepType.Charge:                
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.CHARGE; 
                    break;

                case cls_stepInfo.enumStepType.Discharge:
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.DISCHARGE;
                    break;

                case cls_stepInfo.enumStepType.Rest:
                //case cls_stepInfo.enumStepType.UDDS_REST:
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.REST;
                    break;

                // ghbaik
                case cls_stepInfo.enumStepType.OCV :
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.OCV;
                    break;

                // ghbaik
                case cls_stepInfo.enumStepType.WORK_END:
                case cls_stepInfo.enumStepType.WORK_END_wALARM:
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.WORK_END;
                    break;

                case cls_stepInfo.enumStepType.Pause:
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.PAUSE;
                    break;

                case cls_stepInfo.enumStepType.Ready:
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.READY;
                    break;

                default:
                    m_dispChStatus.ch_s_Step_Type = STEP_TYPE.NONE;
                    break;
            }

            // ------
            // display status
            // -----
            #region
            m_dispChStatus.isTesting = true;
            m_dispChStatus.ch_s_Step_No = CurrentNo + 1;
            m_dispChStatus.ch_s_isPaused = false;
            //m_dispChStatus.ch_s_Total_Time = DateTime.Now;
            m_dispChStatus.ch_s_Step_Time = DateTime.Now;
            //m_dispChStatus.ch_s_TotSpent_Time = new TimeSpan(0, 0, 0, 0, 0);
            m_dispChStatus.ch_s_Spent_Time = new TimeSpan(0, 0, 0, 0, 0);
            m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);
            #endregion

            #region First Log 
            //if (CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.Charge ||
            //    CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.Discharge ||
            //    CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.MBT ||
            //    CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.OCV ||
            //    CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.Pattern ||
            //    CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.Rest ||
            //    CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.OCV ||
            //    CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.MCZ ||
            //    CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.Pause)
            //{
            //    logopt[ch] = 0;
            //    //AddTickStepAndTotalTime(ch, logopt[ch]);       
            //    WriteBasicLog(ch, "", logopt[ch]);
            //    logopt[ch] = 1;
            //    WriteCyclerLog(ch);
            //    logBuff[ch] = logCond[ch];
            //}
            #endregion



            double volth = 0.0, voltl = 0.0, curh = 0.0, curl = 0.0;
            volth = Math.Abs((double)(CurStInfo.m_safety.safety_volt_h)) * 1000;
            voltl = Math.Abs((double)(CurStInfo.m_safety.safety_volt_l)) * 1000;
            curh = (double)(CurStInfo.m_safety.safety_curr_h) * 1000;
            curl = (double)(CurStInfo.m_safety.safety_curr_l) * 1000;
            m_timelimit[ch] = -1;

            bool doEndCurStep = false;
            switch (CurStInfo.m_steplist[CurrentNo].steptype)
            {
                case cls_stepInfo.enumStepType.CYCLE_START:
                    #region
                    // -------- gw123---------------------
                    // Cycle Start는 아무일 안하고 다음 Step으로 이동한다.
                    // -----------------------------------
                    CurStInfo.START_CYCLE();
                    doEndCurStep = true;

                    #endregion
                    break;

                case cls_stepInfo.enumStepType.CYCLE_END:
                    #region
                    // 반복 카운트를 하나 빼고, 가장 가까운 위에 있는 Cycle Start로 간다.
                    // Nested Loop 처리. (gw123)                        
                    // ---------------------------------------------
                    // 현재 카운트 정리
                    // ---------------------------------------------                    
                    int m_count = CurStInfo.m_steplist[CurrentNo].operaCondition.mValue - 1;
                    int stepidx = -1;  // p3p
                    
                    CurStInfo.m_totCycle++;
                    if (m_count > 0)
                    {
                        cls_stepInfo.struStep m2_step = CurStInfo.m_steplist[CurrentNo];
                        m2_step.operaCondition.mValue = m_count;
                        CurStInfo.m_steplist[CurrentNo] = m2_step;

                        // CYCLE START로 이동. 
                        CurStInfo.m_islooping = false;
                        for (int i = 0; i < CST_CyclingSize; i++)
                        {
                            if (cycling[ch, i, 1] == CurrentNo)
                            {
                                stepidx = cycling[ch, i, 0];
                                CurStInfo.m_islooping = true;
                                break;
                            }
                        }

                        if (stepidx != -1)
                        {
                            CurStInfo.m_currentStepNo = stepidx;
                            m_currentStep[ch] = stepidx;
                        }
                        

                    }
                    CurStInfo.END_CYCLE();
                    m_ucStepInfo_List[ch] = CurStInfo;

                    doEndCurStep = true;

                    //CurStInfo.m_depthCycle--;  // ghbaik
                    //if (CurStInfo.m_depthCycle < 0) CurStInfo.m_depthCycle = 0;
                    #endregion
                    break;

                case cls_stepInfo.enumStepType.MBT:
                    #region
                    if (m_clsAppSet.Enable_Set.Enable_ACIR)
                    {
                        m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                        m_timelimit[ch] = 5;
                        if (m_ucMbT_List[ch] != null)
                        {
                            if (m_ucMbT_List.Count > ch)
                            {
                                int midx = m_clsSys_Link.Get_MBT_Index(ch);
                                m_ucMbT_List[ch].strTCPIP = m_clsSys_Set.m_Sys_MBT[midx].MBT_IP;
                                m_ucMbT_List[ch].strTCPPort = "2000"; //.strTCPIP = m_clsSys_Set.m_Sys_MBT[midx].MBT_TCP_Port;

                                if (m_ucMbT_List[ch].isConnected)
                                {
                                    m_ucMbT_List[ch].DisCoNnect();
                                }
                                m_ucMbT_List[ch].CONnect();

                                m_timelimit[ch] = 240;  // 4 min, 240 sec
                            }
                        }
                    }
                    else
                    {
                        doEndCurStep = true;
                    }
                    #endregion
                    break;

                case cls_stepInfo.enumStepType.MCZ:
                    #region
                    if (m_clsAppSet.Enable_Set.Enable_ACIR)
                    {
                        m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);

                        m_timelimit[ch] = 5;
                        if (m_ucMcz_List[ch] != null)
                        {
                            if (m_ucMcz_List.Count > ch)
                            {
                                int midx = m_clsSys_Link.Get_MxZ_Index(ch);
                                m_ucMcz_List[ch].mcz_comport_number = m_clsSys_Set.m_Sys_MCZ[midx].MCZ_COM_Port;
                                m_ucMcz_List[ch].StartSerial();

                                if (m_ucMcz_List[ch].isConnected)
                                {
                                    m_ucMcz_List[ch].mcz_login();
                                }

                                m_timelimit[ch] = 240;
                            }
                        }
                    }
                    else
                    {
                        doEndCurStep = true;
                    }
                    #endregion
                    break;

                case cls_stepInfo.enumStepType.Pattern:                    
                    string pattern_path = CurStInfo.m_steplist[CurrentNo].strPath;
                    m_ucUDDS_List[ch].SetPatternPath(pattern_path, volth, voltl, curh, curl);
                    break;

                case cls_stepInfo.enumStepType.Charge:
                case cls_stepInfo.enumStepType.Discharge:
                case cls_stepInfo.enumStepType.Rest:
                case cls_stepInfo.enumStepType.OCV:  // ghbaik

                    #region
                    double refvalue = 0.0, secondvalue = 0.0;

                    // ---------------------------
                    // Board Index : base 0
                    // ---------------------------
                    refvalue = 0.0;
                    secondvalue = 0.0;
                    switch (CurStInfo.m_steplist[CurrentNo].stepmode)
                    {
                        case cls_stepInfo.enumStepMode.REST:
                            m_ucCycler_ABT_List[boardid].Write_Rest_PacketABT_byCC0A(bzch);
                            break;
                        case cls_stepInfo.enumStepMode.STANDBY:
                            m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                            break;
                        case cls_stepInfo.enumStepMode.OCV:
                            m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, true);
                            break;

                        case cls_stepInfo.enumStepMode.CC:
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CC; // ghbaik

                            switch (CurStInfo.m_steplist[CurrentNo].steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = CurStInfo.m_steplist[CurrentNo].operaCondition.fltCurrent;
                                    if (refvalue < 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = CurStInfo.m_steplist[CurrentNo].operaCondition.fltCurrent;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.MATCH_UP;
                            m_ucCycler_ABT_List[boardid].Write_CC_PacketABT(bzch, refvalue, secondvalue, false);
                            break;

                        case cls_stepInfo.enumStepMode.CV:
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CV; // ghbaik

                            switch (CurStInfo.m_steplist[CurrentNo].steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = (double)CurStInfo.m_steplist[CurrentNo].operaCondition.fltVolt;
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = (double)CurStInfo.m_steplist[CurrentNo].operaCondition.fltVolt;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.MATCH_UP;
                            m_ucCycler_ABT_List[boardid].Write_CV_PacketABT(bzch, refvalue);
                            break;

                        case cls_stepInfo.enumStepMode.CCCV:
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CCCV; // ghbaik

                            switch (CurStInfo.m_steplist[CurrentNo].steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = (double)CurStInfo.m_steplist[CurrentNo].operaCondition.fltVolt;
                                    secondvalue = (double)CurStInfo.m_steplist[CurrentNo].operaCondition.fltCurrent;
                                    if (secondvalue < 0)
                                    {
                                        secondvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = (double)CurStInfo.m_steplist[CurrentNo].operaCondition.fltVolt;
                                    secondvalue = (double)CurStInfo.m_steplist[CurrentNo].operaCondition.fltCurrent;
                                    if (secondvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                        secondvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.MATCH_UP;
                            m_ucCycler_ABT_List[boardid].Write_CCCV_PacketABT(bzch, refvalue, secondvalue);
                            break;

                        case cls_stepInfo.enumStepMode.CP:
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CP; // ghbaik

                            switch (CurStInfo.m_steplist[CurrentNo].steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = CurStInfo.m_steplist[CurrentNo].operaCondition.fltValue;
                                    if (refvalue < 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = CurStInfo.m_steplist[CurrentNo].operaCondition.fltValue;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.MATCH_UP;
                            m_ucCycler_ABT_List[boardid].Write_CP_PacketABT(bzch, refvalue, secondvalue, false);
                            break;

                        case cls_stepInfo.enumStepMode.CR:
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CR; // ghbaik

                            switch (CurStInfo.m_steplist[CurrentNo].steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = CurStInfo.m_steplist[CurrentNo].operaCondition.fltValue;
                                    if (refvalue < 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = CurStInfo.m_steplist[CurrentNo].operaCondition.fltValue;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.MATCH_UP;
                            m_ucCycler_ABT_List[boardid].Write_CR_PacketABT(bzch, refvalue, secondvalue, false);
                            break;

                        case cls_stepInfo.enumStepMode.CPCV_CP:
                            m_dispChStatus.ch_s_Step_Mode = STEP_MODE.CPCV; // ghbaik
                            secondvalue = 0;
                            switch (CurStInfo.m_steplist[CurrentNo].steptype)
                            {
                                case cls_stepInfo.enumStepType.Charge:
                                    refvalue = (double)CurStInfo.m_steplist[CurrentNo].operaCondition.fltCPValue;
                                    if (refvalue < 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                                case cls_stepInfo.enumStepType.Discharge:
                                    refvalue = (double)CurStInfo.m_steplist[CurrentNo].operaCondition.fltCPValue; //.fltValue; // .fltCPValue;
                                    if (refvalue > 0)
                                    {
                                        refvalue *= (-1.0);
                                    }
                                    break;
                            }
                            m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_STepStatus = cls_devCyclerABT.STEP_STATUS.MATCH_UP;
                            m_ucCycler_ABT_List[boardid].Write_CP_PacketABT(bzch, refvalue, secondvalue, false);
                            break;

                        default:
                            m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                            break;
                    }
                    #endregion

                    #region
                    if (m_clsAppSet.Enable_Set.Enable_ACIR)
                    {
                        if (CurStInfo.m_steplist[CurrentNo].acia_status == cls_stepInfo.StepACIA.MBT_ON ||
                            CurStInfo.m_steplist[CurrentNo].acia_status == cls_stepInfo.StepACIA.MBT_ON_W_CYCLER)
                        {
                            m_timelimitSUB[ch] = 5;

                            if (m_ucMbT_List[ch] != null)
                            {
                                if (m_ucMbT_List.Count > ch)
                                {
                                    int midx = m_clsSys_Link.Get_MBT_Index(ch);
                                    m_ucMbT_List[ch].strTCPIP = m_clsSys_Set.m_Sys_MBT[midx].MBT_IP;
                                    m_ucMbT_List[ch].strTCPPort = "2000"; //.strTCPIP = m_clsSys_Set.m_Sys_MBT[midx].MBT_TCP_Port;

                                    if (m_ucMbT_List[ch].isConnected)
                                    {
                                        m_ucMbT_List[ch].DisCoNnect();
                                    }

                                    m_ucMbT_List[ch].CONnect();

                                    m_timelimitSUB[ch] = 240;  // 4 min, 240 sec
                                }
                            }
                        }

                        if (CurStInfo.m_steplist[CurrentNo].acia_status == cls_stepInfo.StepACIA.MXZ_ON ||
                            CurStInfo.m_steplist[CurrentNo].acia_status == cls_stepInfo.StepACIA.MXZ_ON_W_CYCLER)
                        {
                            m_timelimitSUB[ch] = 5;
                            if (m_ucMcz_List[ch] != null)
                            {
                                if (m_ucMcz_List.Count > ch)
                                {
                                    int midx = m_clsSys_Link.Get_MxZ_Index(ch);
                                    m_ucMcz_List[ch].mcz_comport_number = m_clsSys_Set.m_Sys_MCZ[midx].MCZ_COM_Port;
                                    m_ucMcz_List[ch].StartSerial();

                                    if (m_ucMcz_List[ch].isConnected)
                                    {
                                        m_ucMcz_List[ch].mcz_login();
                                    }

                                    m_timelimitSUB[ch] = 240;
                                }
                            }
                        }
                    }
                    #endregion
                    break;

                    // ghbaik
                case cls_stepInfo.enumStepType.WORK_END:
                    EndTest(ch);
                    break;

                case cls_stepInfo.enumStepType.InsulationTest:
                    doEndCurStep = true;
                    break;

                case cls_stepInfo.enumStepType.Pause:
                    m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                    break;

                case cls_stepInfo.enumStepType.Ready:
                    // DO NOT Anything
                    break;

                //case cls_stepInfo.enumStepType.Wait_Charge:
                //case cls_stepInfo.enumStepType.Wait_Discharge:
                //case cls_stepInfo.enumStepType.Wait_Rest:
                //case cls_stepInfo.enumStepType.Wait_OCV:
                //case cls_stepInfo.enumStepType.Wait_Pattern:
                //    m_ucCycler_ABT_List[boardid].Write_Standby_PacketABT(bzch, false);
                //    break;

                //case cls_stepInfo.enumStepType.Wait_MBT:
                //    m_ucMbT_List[ch].STOPAcia();
                //    m_ucMbT_List[ch].DisCoNnect();
                //    break;

                //case cls_stepInfo.enumStepType.Wait_MCZ:
                //    m_ucMcz_List[ch].StopSerial();
                //    break;


                default:
                    // --------------------
                    // Error Handling
                    // - ------------------
                    doEndCurStep = true;
                    break;
            }

            // -------------------------------------------
            // Chamber
            // 온도만 설정하고 다음스텝으로 넘어가는 경우..
            // -------------------------------------------
            if (m_ucChamber.EnableFlag)
            {
                if (CurStInfo.m_steplist[CurrentNo].Chamber_Enable)
                {
                    if (!CurStInfo.m_steplist[CurrentNo].Chamber_MaintainUse)
                    {
                        m_ucChamber.SP = CurStInfo.m_steplist[CurrentNo].Chamber_SP;
                        m_ucChamber.Inclination = 1.0f;
                        m_ucChamber.SendWriteSPValue();
                        Thread.Sleep(100);
                        m_ucChamber.StartAction();
                        Thread.Sleep(100);
                        m_ucChamber.StopAction();
                    }
                }
            }

            // ------------------
            // Chiller
            // ------------------
            if (m_ucChiller.EnableFlag)
            {
                if (CurStInfo.m_steplist[CurrentNo].Chiller_Enable)
                {
                    m_ucChiller.SP = CurStInfo.m_steplist[CurrentNo].Chiller_SP;
                    m_ucChiller.Inclination = 1.0f;
                    m_ucChiller.Flow_SP = CurStInfo.m_steplist[CurrentNo].Chiller_SP_Flow;
                    m_ucChiller.Flow_Inclination = 1.0f;
                    m_ucChiller.SendWriteSPValue();
                    Thread.Sleep(100);
                    m_ucChiller.SendWriteFlowSPValue();
                    Thread.Sleep(100);
                    m_ucChamber.StartAction();
                    Thread.Sleep(100);
                    m_ucChamber.StopAction();
                }
            }

            // -------------------------------------------
            // AUX && Balancing
            // -------------------------------------------
            #region
            bool bfind = false;
            List<AUX_Volt_Recipe> vrcp = CurStInfo.m_steplist[CurrentNo].lstAUXVolt;            
            if (vrcp != null)
            {
                for (int i = 0; i < vrcp.Count(); i++)
                {
                    if (vrcp[i].AUX_V_Recipe_Balance) { bfind = true; break; }
                }
            }
            if (bfind) { balancingActivated[ch] = 1; }
            else balancingActivated[ch] = 0;

            // ------------------------------------------
            // 밸런싱 조건
            // balancingActivated[ch] == 1
            // m_AUXEnableMain = true
            // m_AUXValue[ch] 값이 들어 올 것.
            // ------------------------------------------

            if (balancingActivated[ch] == 1 && m_AUXEnableMain)
            {
                // ----------------------------------------------
                // Balancing
                // ----------------------------------------------
                m_ucBalancer.BalancingResis = CurStInfo.m_steplist[CurrentNo].AUX_Balancing_Volt_R_Type;
                m_ucBalancer.ResetBalancingList();
                float dstart = CurStInfo.m_steplist[CurrentNo].AUX_Balancing_Volt_Dev_Start * 0.001f;
                for (int i = 0; i < vrcp.Count(); i++)
                {
                    if (vrcp[i].AUX_V_Recipe_Balance)
                    {
                        Debug.WriteLine("m_AUXValue[i] - AUX_V_min = " + (m_AUXValue[i] - AUX_V_min).ToString("F3"));
                        if (m_AUXValue[i] > CurStInfo.m_steplist[CurrentNo].AUX_Balancing_Volt_Lower && 
                            m_AUXValue[i] < CurStInfo.m_steplist[CurrentNo].AUX_Balancing_Volt_Upper &&
                            (m_AUXValue[i] - AUX_V_min) > dstart)
                        {
                            // ---------------------------------------
                            // 현재는 i 의 범위는 1부터 8까지이다.
                            // ---------------------------------------
                            m_ucBalancer.SetBalancingMode(i + 1, true);
                        }
                    }
                }

                m_ucBalancer.isBalancing = true;
                m_ucBalancer.SendWriteCmdArray();

            }
            #endregion

            CurStInfo.m_curCycle = CurStInfo.m_cyccount[CurStInfo.m_cycidx];

            // ----------------------------
            // BMS Control Checking
            // ----------------------------
            #region
            if (CurStInfo.m_steplist[CurrentNo].BMS_C_Use)
            {
                ABT.MDBC_Info mydbc = new MDBC_Info();

                m_ucCANSigCtrl.Ch = ch;

                mydbc.Signal_Addr = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_C.BMS_Addr;
                mydbc.Signal_Offset = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_C.BMS_Offset;
                mydbc.Signal_Size = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_C.BMS_Size;
                mydbc.Signal_Factor = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_C.BMS_Factor;

                m_ucCANSigCtrl.CC_COntrol = mydbc;
                m_ucCANSigCtrl.StartPCANCommFD();
            }
            else
            if (CurStInfo.m_steplist[CurrentNo].BMS_P_Use)
            {
                ABT.MDBC_Info mydbc = new MDBC_Info();

                m_ucCANSigCtrl.Ch = ch;

                mydbc.Signal_Addr = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_P.BMS_Addr;
                mydbc.Signal_Offset = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_P.BMS_Offset;
                mydbc.Signal_Size = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_P.BMS_Size;
                mydbc.Signal_Factor = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_P.BMS_Factor;

                m_ucCANSigCtrl.CP_COntrol = mydbc;

                mydbc.Signal_Addr = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_C.BMS_Addr;
                mydbc.Signal_Offset = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_C.BMS_Offset;
                mydbc.Signal_Size = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_C.BMS_Size;
                mydbc.Signal_Factor = CurStInfo.m_steplist[CurrentNo].BMS_Work_Info_C.BMS_Factor;

                m_ucCANSigCtrl.CC_COntrol = mydbc;

                m_ucCANSigCtrl.StartPCANCommFD();
            }
            else
            {
                if (m_ucCANSigCtrl.isConnected)
                {
                    m_ucCANSigCtrl.StopPCANComm();
                }
            }
            #endregion

            #region POWER SUPPLY
            if (CurStInfo.m_steplist[CurrentNo].PowerSupply_Enable)
            {
                if (m_ucPowerSupply_PT.isConnected)
                {
                    int sp = CurStInfo.m_steplist[CurrentNo].PowerSupply_V;
                    if (sp > 1 && sp < 50)
                    {
                        m_ucPowerSupply_PT.SetSPValue(CurStInfo.m_steplist[CurrentNo].PowerSupply_V);
                    }
                }
            }
            #endregion


            // ----------
            // TOS
            // ---------
            if ((CurStInfo.m_steplist[CurrentNo].steptype != cls_stepInfo.enumStepType.WORK_END) &&
                (CurStInfo.m_steplist[CurrentNo].steptype != cls_stepInfo.enumStepType.WORK_END_wALARM))
            {
                IsOnTesting[ch] = true;

                if (!tos_iswritting)
                {
                    WriteTOSLog(ch);
                }
            }

            logCond[ch] = CurStInfo.m_steplist[CurrentNo].wIntv.wCond_Time / 10;  // 10ms 단위
            logBuff[ch] = logCond[ch];
            //if (logBuff[ch] == 0) logBuff[ch] = logCond[ch];  // 최초 한번만 넣어주면 그 다음은 알아서 동작한다.

            return (doEndCurStep);
        }


        // --------------------------------------
        // Chamber
        // --------------------------------------
        public void GotChamberTemp(int ch, float value_pv, float value_sp)
        {
            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

            try
            {
                mPV_Limit = value_pv;
                for (int i = 0; i < m_ucCycler_ABT_List[boardid].m_ChStatusList.Length; i++)
                {
                    m_ucCycler_ABT_List[boardid].m_ChStatusList[i].m_step.Chamber_PV = value_pv;
                }
            }
            catch { }
        }

        // --------------------------------------
        // Chiller
        // --------------------------------------
        public void GotChillerValue(int ch, float value_pv, float value_sp, float value_flow_pv, float value_flow_sp)
        {

        }
        public void ChillerCoolerON(int ch)
        {
            AddTickStepAndTotalTime(ch, 2);
            WriteBasicLog(ch, "Cooler ON");
        }
        public void ChillerCoolerOff(int ch)
        {
            AddTickStepAndTotalTime(ch, 2);
            WriteBasicLog(ch, "Cooler OFF");
        }

        // --------------------------------------
        // BMS Control Signal
        // --------------------------------------
        public void GotBMSControlValues(int ch, float value, byte type)
        {
            int CurrentNo; // = mtControlData[ch].CurrentNo;
            cls_stepInfo CurStInfo = new cls_stepInfo(this);

            // ---
            // 시험중이 아니라면 제어신호는 필요 없음
            // ---
            if (!IsOnTesting[ch]) return;

            //try
            //{
            //    if (m_ucStepInfo_List == null) { return; }
            //    if (m_ucStepInfo_List.Count <= ch) { return; }
            //}
            //catch { }

            CurStInfo = m_ucStepInfo_List[ch];
            //try
            //{
            //    if (CurStInfo == null) { return; }
            //    if (CurStInfo.m_currentStepNo < 0) { return; }
            //}
            //catch { }
            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2
            CurrentNo = CurStInfo.m_currentStepNo;
       
            double refvalue = 0;
            if (CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.Charge)
            {
                refvalue = (double)value;
                if (refvalue < 0)
                {
                    refvalue *= (-1.0);
                }

                if (type == 1)
                {
                    m_ucCycler_ABT_List[boardid].Write_CC_Event(bzch, refvalue, false);
                }
                else
                if (type == 2)
                {
                    m_ucCycler_ABT_List[boardid].Write_CP_Event(bzch, refvalue, false);                      
                }
            }
            else if (CurStInfo.m_steplist[CurrentNo].steptype == cls_stepInfo.enumStepType.Discharge)
            { 
               
                refvalue = (double)value;
                if (refvalue > 0)
                {
                    refvalue *= (-1.0);
                }

                if (type == 1)
                {
                    m_ucCycler_ABT_List[boardid].Write_CC_Event(bzch, refvalue, false);
                }
                else if (type == 2)
                {
                    m_ucCycler_ABT_List[boardid].Write_CP_Event(bzch, refvalue, false);
                }
            }

            AddTickStepAndTotalTime(ch, 2);
            WriteBasicLog(ch, "BMS Control");
            //WriteBasicLog(ch, "");
            //if (type == 2) WriteBasicLog(ch, "BMS Ctrl - CP");
            //else WriteBasicLog(ch, "BMS Ctrl - CC");

            ReNewChDispInformation(ch);
            Display_Channel_Status m_dispChStatus = new Display_Channel_Status();
            m_dispChStatus = SetChannelStatus(ch);
            m_ucChannel_Status.Set_Disp_CH_Status(ch, m_dispChStatus);
            m_ucChannel_Status.Display_Data_ChOnly(ch);
        }

        // ----------
        //
        // ----------
        public void CalcAUXMinMax()
        {
            if (!m_clsAppSet.Enable_Set.Enable_AUX) return;
            if (m_AUXValue == null) return;

            double vsum = 0;
            int mcnt = 0;

            AUX_V_avg = 0;
            AUX_V_min = 999.99;
            AUX_V_max = 0;
            if (m_AUXValue != null)
            {
                for (int i = 0; i < m_AUXValue.Length; i++)
                {
                    if (m_AUXValue[i] > 0.1)
                    {
                        AUX_V_avg += m_AUXValue[i];
                        mcnt++;

                        if (m_AUXValue[i] > AUX_V_max) AUX_V_max = m_AUXValue[i];
                        if (m_AUXValue[i] < AUX_V_min) AUX_V_min = m_AUXValue[i];
                    }
                }
            }

            if (mcnt == 0) mcnt = 1;
            AUX_V_avg = AUX_V_avg / mcnt;
            if (AUX_V_min > 5)
            {
                AUX_V_min = 0;
            }
        }
        // --------------------------------------------------------------
        // 밸런싱은 전체 셀 대상으로 작업을 하나, 특정 채널 스케쥴에서
        // 일정을 만들어 작업하게 된다. 채널은 모듈이나 팩.
        // --------------------------------------------------------------
        public void DoBalacing(int ch)
        {
            if (m_ucBalancer == null) return;
            if (m_ucBalancer.isBalancing == false) return;
            if (!IsOnTesting[ch]) return;

            // -------------------------------------------
            // AUX && Balancing
            // -------------------------------------------
            cls_stepInfo CurStInfo = new cls_stepInfo(this);
            if (m_ucStepInfo_List == null)
            {
                EndTest2ndStep(ch, true);
                return;
            }
            if (m_ucStepInfo_List.Count <= ch)
            {
                EndTest2ndStep(ch, true);
                return;
            }

            CurStInfo = m_ucStepInfo_List[ch];
            int CurrentNo = CurStInfo.m_currentStepNo;

            List<AUX_Volt_Recipe> vrcp = CurStInfo.m_steplist[CurrentNo].lstAUXVolt;

            // ----------------------------------------------
            // Balancing
            // ----------------------------------------------
            m_ucBalancer.BalancingResis = CurStInfo.m_steplist[CurrentNo].AUX_Balancing_Volt_R_Type;
            bool ifAnyCell = false;
            for (int i = 0; i < m_ucBalancer.BalancingList.Length; i++)
            {
                float dend = CurStInfo.m_steplist[CurrentNo].AUX_Balancing_Volt_Dev_End * 0.001f;
                if (m_ucBalancer.BalancingList[i] == 1)
                {
                    // 종료전압 편차까지 밸런싱 실시
                    if (m_AUXValue[i] > CurStInfo.m_steplist[CurrentNo].AUX_Balancing_Volt_Lower &&
                        m_AUXValue[i] < CurStInfo.m_steplist[CurrentNo].AUX_Balancing_Volt_Upper &&
                        (m_AUXValue[i] - AUX_V_min) > dend)
                    {
                        // ---------------------------------------
                        // 현재는 i 의 범위는 1부터 8까지이다.
                        // ---------------------------------------
                        m_ucBalancer.SetBalancingMode(i + 1, true);
                        ifAnyCell = true;
                    }
                    else
                    {
                        m_ucBalancer.SetBalancingMode(i + 1, false);
                    }
                }
            }

            if (ifAnyCell)
            {
                m_ucBalancer.SendWriteCmdArray();
            }
            else
            {                
                m_ucBalancer.isBalancing = false;
                m_ucBalancer.ResetBalancingList();
                m_ucBalancer.SendBalancingOffCmd();
            }
        }

        // ---------------------------------------------------
        //
        // ---------------------------------------------------
        // public void SendPatternCommand2ABT(int ch, int ntype, double refvalue, double volth, double voltl, double curh, double curl)
        public void SendPatternCommand2ABT(int ch, int ntype, double refvalue)
        {
            try
            {
                int boardid = Board_Ch_Mapping[ch];  // ghbaik
                int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2

                if (ntype == 1)  // CP
                {
                    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode = cls_stepInfo.enumStepMode.CP;
                    m_ucCycler_ABT_List[boardid].Write_CP_PacketABT(bzch, refvalue, 0, true);
                }
                else if (ntype == 2) // CR
                {
                    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode = cls_stepInfo.enumStepMode.CR;
                    m_ucCycler_ABT_List[boardid].Write_CR_PacketABT(bzch, refvalue, 0, true);
                }
                else if(ntype == 1)  // CC
                {
                    m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.stepmode = cls_stepInfo.enumStepMode.CC;
                    m_ucCycler_ABT_List[boardid].Write_CC_PacketABT(bzch, refvalue, 0, true);
                }
                else
                {
                    m_ucCycler_ABT_List[boardid].ClearStatusFlag(bzch);
                }
            }
            catch { }
        }

        // ---------------------------------------------------
        //
        // ---------------------------------------------------
        private delegate void Delegate_Set_grpChName(int ch);
        public void Set_Group_Ch_No(int ch)
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Set_grpChName(Set_Group_Ch_No);
                this.Invoke(d, new object[] { ch });
                return;
            }

            //grp_Ch_Info.Text = "채널 상세 정보 [CH-" + (ch+1).ToString("00") + "]";
            //grp_chcontrol.Text = "채널 제어 [CH-" + (ch + 1).ToString("00") + "]"; 
            
        }

        /// <summary>
        /// 프로그램 Log 작성 시 Log 파일 Access 중복 접근 방지를 위한 Lock Value
        /// </summary>
        object m_obLock_Log = new object();

        /// <summary>
        /// Exception 발생 시 해당 내용 Log로 저장하기 위한 Function
        /// </summary>
        /// <param name="n_sSender">Exception 발생 Function</param>
        /// <param name="n_sMsg">Exception 내용</param>
        public void Write_Log(string n_sSender, string n_sMsg)
        {
            DateTime n_NowDate = DateTime.Now;

            string n_sFolder_Path = Application.StartupPath + "\\log\\System\\" + string.Format("{0:0000}\\{1:00}\\{2:00}\\", n_NowDate.Year, n_NowDate.Month, n_NowDate.Day);
            string n_sFile_Name = n_sFolder_Path + string.Format("[{0:00}]ABT_Debug_Msg.log", n_NowDate.Hour);

            if (!Directory.Exists(n_sFolder_Path))
            {
                Directory.CreateDirectory(n_sFolder_Path);
            }

            lock (m_obLock_Log)
            {
                // StreamWriter n_SreamWriter = new StreamWriter(n_sFile_Name, true, Encoding.Default);
                StreamWriter n_SreamWriter = new StreamWriter(n_sFile_Name, true, System.Text.Encoding.Default);  // ghbaik
                n_SreamWriter.WriteLine(string.Format("[{0:yyyy-MM-dd HH:mm:ss.fff}],{1},{2}", n_NowDate, n_sSender, n_sMsg));
                n_SreamWriter.Close();
            }
        }

        // --------------------------------
        //
        // --------------------------------
        private void bt_BuzzerStop_Click(object sender, EventArgs e)
        {
            int bzch = 0;
            int boardid = 0;

            //if (m_iCur_CH_NO >= 0)
            //{
            //    for (int i = 0; i < m_SelCh4Schedule.Length; i++)
            //    {
            //        bzch = m_SelCh4Schedule[i];
            //        boardidx = Board_Ch_Mapping[bzch];  // ghbaik
            //        m_ucCycler_ABT_List[boardidx].ClearAlarmABT(bzch);
            //    }
            //}

            for (int i = 0; i < m_Tot_Ch_Count; i++)
            {
                //boardidx = Board_Ch_Mapping[bzch];  // ghbaik
                //m_ucCycler_ABT_List[boardidx].ClearAlarmABT(bzch);

                boardid = Board_Ch_Mapping[i];  // ghbaik
                bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(i);  // ghbaik2

                m_ucCycler_ABT_List[boardid].MakeABTClearAlarmPacket(bzch);
            }
        }

        /// <summary>
        /// Main Menu의 항목에 대하여 표시 여부 설정
        /// </summary>
        private void MainMenu_Visiable_Set()
        {
            if(!m_clsAppSet.Enable_Set.Enable_Engneer)
            {
                if(!m_clsAppSet.Enable_Set.Enable_CAN)
                {
                    mn_Setting.Visible = false;
                }
                else
                {
                    mn_Setting_System.Visible = false;
                    mn_Setting_Mapping.Visible = false;
                }
            }
            else
            {
                mn_Setting_System.Visible = true;
                mn_Setting_Mapping.Visible = true;
            }

            if (!m_clsAppSet.Enable_Set.Enable_AUX)
            {
                mn_Setting_AUX.Visible = false;
            }
            else
            {
                mn_Setting_AUX.Visible = true;
            }
        }

        /// <summary>
        /// 채널 상태에서 Popup 메뉴 버튼 결과 이벤트
        /// </summary>
        /// <param name="CH_NO">선택한 채널 번호</param>
        /// <param name="PopRet">버튼 동작 결과</param>
        private void CH_Status_Popup_Event(int CH_NO, CH_Status_Popup_Ret PopRet)
        {
            int selch = 0;
            bool rEnough = false;

            if (m_SelCh4Schedule == null) return; 
            if (m_SelCh4Schedule.Length < 1) return;

            switch (PopRet)
            {
                case CH_Status_Popup_Ret.WorkStart:
                    // -----------------------------------------------------------------------
                    // 여러 채널 선택했을때, 최소 1개이상의 공정안돌리고 있는 채널이 있어야 실행!
                    // -----------------------------------------------------------------------
                    rEnough = false;
                    for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                    {
                        selch = m_SelCh4Schedule[i];
                        if (!IsOnTesting[selch])
                        {
                            rEnough = true;
                            break;
                        }
                    }
                    if (!rEnough) return;
                    
                    // -------------------------------------
                    //if (m_iCur_CH_NO >= 0) 의미없음. ghccc
                    //{

                    frmInput_Text n_frmInput_Text = null;
                    string dfltWrkname = DateTime.Now.ToString("yyyyMMdd_HHmm");

                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (SystemLanguage == LanguageType.KOREAN)
                    {
                        n_frmInput_Text = new frmInput_Text("작업 이름을 입력하세요.", this, dfltWrkname );
                    }
                    else if (SystemLanguage == LanguageType.ENGLISH)
                    {
                        n_frmInput_Text = new frmInput_Text("Please enter a work name.", this, dfltWrkname );
                    }
                    //-
                    n_frmInput_Text.StartPosition = FormStartPosition.CenterParent;

                    if (n_frmInput_Text.ShowDialog() == DialogResult.OK)
                    {
                        frmRecipe_List n_frmRecipe_List = new frmRecipe_List(this);
                        n_frmRecipe_List.StartPosition = FormStartPosition.CenterParent;

                        n_frmRecipe_List.WORK_NAME = n_frmInput_Text.INPUT_TEXT;

                        if (n_frmRecipe_List.ShowDialog() == DialogResult.OK)
                        {
                            string n_sRecipe_Path = n_frmRecipe_List.RECIPE_PATH;

                            if (n_sRecipe_Path.Length > 0)
                            {
                                //OnSelectStepinfo?.Invoke(m_CH_No_to_Test, n_sRecipe_Path);
                                // ghbaik
                                //m_SelCh4Schedule

                                //work_names[m_Cur_Ch_idx] = n_frmRecipe_List.WORK_NAME.Trim();
                                //sche_names[m_Cur_Ch_idx] = Path.GetFileNameWithoutExtension(n_sRecipe_Path);
                                //Recipe_Files[m_Cur_Ch_idx] = n_sRecipe_Path;
                                //SelectedStepInfoFile(m_Cur_Ch_idx, n_sRecipe_Path);

                                //+ Add by LBG -230308 : 작업 로그명 설정 기능 추가
                                //LOG_OPT_SET n_stLog_Opt = new LOG_OPT_SET();
                                //n_stLog_Opt.Init_Set();

                                //n_stLog_Opt.Chk_Work = n_frmRecipe_List.LOG_OPT_USE_WorkNm;
                                //n_stLog_Opt.Chk_File = n_frmRecipe_List.LOG_OPT_USE_UserInput;
                                //n_stLog_Opt.Chk_Time = n_frmRecipe_List.LOG_OPT_USE_Time;
                                //n_stLog_Opt.Log_File = n_frmRecipe_List.LOG_OPT_USER_INPUT;
                                //-

                                System.Text.RegularExpressions.Regex rgx = new System.Text.RegularExpressions.Regex("[^a-zA-Z0-9가-힣_]");
                                string fName = "";
                                    
                                for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                                {
                                    selch = m_SelCh4Schedule[i];
                                    if (!IsOnTesting[selch])
                                    {
                                        work_names[selch] = n_frmRecipe_List.WORK_NAME.Trim();
                                        sche_names[selch] = Path.GetFileNameWithoutExtension(n_sRecipe_Path);
                                        Recipe_Files[selch] = n_sRecipe_Path;

                                        //+ Add by LBG -230308 : 작업 로그명 설정 기능 추가
                                        //SelectedStepInfoFile(m_SelCh4Schedule[i], n_sRecipe_Path, work_names[m_SelCh4Schedule[i]]);
                                        fName = "";
                                        if (n_frmRecipe_List.LOG_OPT_USE_WorkNm) fName += ("_" + work_names[selch]);
                                        if (n_frmRecipe_List.LOG_OPT_USE_Schedule) fName += ("_" + sche_names[selch]);
                                        if (n_frmRecipe_List.LOG_OPT_USE_UserInput && n_frmRecipe_List.LOG_OPT_USER_INPUT.Trim().Length > 0) fName += ("_" + n_frmRecipe_List.LOG_OPT_USER_INPUT);
                                        if (n_frmRecipe_List.LOG_OPT_USE_Time) fName += ("_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                                        m_Log_Opt_File[selch] = rgx.Replace(fName, "");

                                        SelectedStepInfoFile(selch, n_sRecipe_Path, work_names[selch]); //, m_Log_Opt_File[i]);
                                        //-
                                    }
                                }
                            }
                        }
                    }
                    //}
                    break;

                case CH_Status_Popup_Ret.AlarmClear:
                    int boardid = 0; // Board_Ch_Mapping[CH_NO];  // ghbaik
                    int bzch = 0; // m_ucCycler_ABT_List[boardid].GetChInBoard(CH_NO);  // ghbaik2
                    for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                    {
                        selch = m_SelCh4Schedule[i];
                        boardid = Board_Ch_Mapping[selch];  // ghbaik
                        bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(selch);  // ghbaik2
                        m_ucCycler_ABT_List[boardid].MakeABTClearAlarmPacket(bzch);
                    }                    
                    break;

                case CH_Status_Popup_Ret.WorkPause:
                    // -----------------------------------------------------------------------
                    // 여러 채널 선택했을때, 최소 1개이상의 공정돌리고 있는 채널이 있어야 실행!
                    // -----------------------------------------------------------------------
                    rEnough = false;
                    for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                    {
                        selch = m_SelCh4Schedule[i];
                        if (IsOnTesting[selch])
                        {
                            rEnough = true;
                            break;
                        }
                    }
                    if (!rEnough) return;

                    for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                    {
                        selch = m_SelCh4Schedule[i];
                        if (IsOnTesting[selch])
                        {
                            SuspendCurrentStep(selch);
                        }
                    }
                    break;

                case CH_Status_Popup_Ret.ContinueStart:
                    // -----------------------------------------------------------------------
                    // 여러 채널 선택했을때, 최소 1개이상의 공정돌리고 있는 채널이 있어야 실행!
                    // -----------------------------------------------------------------------
                    rEnough = false;
                    for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                    {
                        selch = m_SelCh4Schedule[i];
                        if (IsOnTesting[selch])
                        {
                            rEnough = true;
                            break;
                        }
                    }
                    if (!rEnough) return;


                    for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                    {
                        selch = m_SelCh4Schedule[i];
                        if (IsOnTesting[selch])
                        {
                            ResumeCurrentStep(selch);
                        }
                    }
                    break;

                case CH_Status_Popup_Ret.WorkStop_Now:
                    // -----------------------------------------------------------------------
                    // 여러 채널 선택했을때, 최소 1개이상의 공정돌리고 있는 채널이 있어야 실행!
                    // -----------------------------------------------------------------------
                    rEnough = false;
                    for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                    {
                        selch = m_SelCh4Schedule[i];
                        if (IsOnTesting[selch])
                        {
                            rEnough = true;
                            break;
                        }
                    }
                    if (!rEnough) return;
                    
                    for (int i = 0; i < m_SelCh4Schedule.Length; i++)
                    {
                        EndTest2ndStep(m_SelCh4Schedule[i], true);
                        // EndTest(m_SelCh4Schedule[i]);
                    }                    
                    break;

                case CH_Status_Popup_Ret.ScheduleView:
                    if (!m_bCurSchedule_View)
                    {
                        m_bCurSchedule_View = true;
                        m_frmRecipeView = new frmRecipe_View(this, m_iCur_CH_NO, Recipe_Files[m_iCur_CH_NO]); // m_CurChStatusInfo.Schedule_Path);
                        m_frmRecipeView.StartPosition = FormStartPosition.CenterParent;
                        m_frmRecipeView.ShowDialog();
                    }
                    else
                    {
                        m_frmRecipeView.Activate();
                    }
                    break;

                case CH_Status_Popup_Ret.GraphView:
                    if (!m_bGraph_RT_Cycler)
                    {
                        m_bGraph_RT_Cycler = true;

                        m_Graph_RT_Cycler = new frmGraph_RT_Cycler(this, m_iCur_CH_NO);
                        m_Graph_RT_Cycler.StartPosition = FormStartPosition.CenterParent;

                        m_Graph_RT_Cycler.Show();
                    }
                    break;

                default:
                    // None
                    break;

            }
        }

        private void 도구ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        // ------------------------------------------
        // ghbaik
        // ------------------------------------------
        private void ReadPacketAUXM7019(int mModuleId, string strRead)
        {
            char[] splits = new char[] { '+', '-' };

            if (strRead == null) return;
            if (!m_AUXEnableMain) return;


            strRead = strRead.Replace("\r", "");

            var readlist = strRead.Split(splits);
            if (readlist == null) return;
            if (readlist.Length < 2) return;

            if (readlist[0].Trim() != ">") return;

            // ----------------------------------------------
            // index 1 부터 readlist.Length - 1 까지가 갯수임.
            // ----------------------------------------------
            int aux_count = readlist.Length - 1;

            if (mModuleId < 1 || mModuleId > 255) mModuleId = 1;
            if (m_unitpermodule < 1 || m_unitpermodule > 255) m_unitpermodule = 8;

            int basem = (mModuleId - 1) * m_unitpermodule;
            double auxval = 0;
            int m_idxaux = 0;

            try
            {
                for (int i = 0; i < aux_count; i++)
                {
                    double.TryParse(readlist[i + 1], out auxval);

                    m_idxaux = basem + i;
                    if (m_idxaux < m_AUXValue.Length)
                    {
                        m_AUXValue[m_idxaux] = auxval;
                    }
                }
            }
            catch { }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if (m_ucChiller.StartSerial())
            //{
            //    m_ucChiller.SetReadTimer();
            //    m_ucChiller.StopAction(1);
            //    Thread.Sleep(100);
            //    m_ucChiller.SP = 50;
            //    m_ucChiller.Inclination = 1; // 0.5f;
            //    m_ucChiller.Flow_SP = 15;
            //    m_ucChiller.Flow_Inclination = 1; // 0.5f;
            //    m_ucChiller.SendWriteSPValue();
            //    Thread.Sleep(100);
            //    m_ucChiller.SendWriteFlowSPValue();
            //    Thread.Sleep(100);
            //    m_ucChiller.StartAction();
            //}

            if (m_ucChamber.StartSerial())
            {
                m_ucChamber.SetReadTimer();
                m_ucChamber.StopAction();
                Thread.Sleep(100);
                m_ucChamber.SP = 40;
                m_ucChamber.Inclination = 1.0f; // 0.5f;
                m_ucChamber.SendWriteSPValue();
                Thread.Sleep(100);
                m_ucChamber.StartAction();
                Thread.Sleep(100);
                m_ucChamber.StopAction();
            }

            //if (m_ucPowerSupply_PT.isConnected)
            //{
            //    m_ucPowerSupply_PT.SetSPValue(9);
            //}
            // ----------------------------------
            //string m_sLoadRecipe_Path = Application.StartupPath + "\\Schedule\\Test1\\t1.xml";
            //cls_devCAN m_can = new cls_devCAN(this);
            //ABT.MDBC_Info mydbc = new MDBC_Info();
            //clsRecipeData m_CurRecipeData = new clsRecipeData(this, m_sLoadRecipe_Path);
            //frmCAN_Source_Set n_SourSet = new frmCAN_Source_Set(this, m_CurRecipeData, 2);

            //if (n_SourSet.ShowDialog() == DialogResult.OK)
            //{
            //    CAN_Safety_Info n_Info = n_SourSet.CAN_SIGNAL_SET;

            //    mydbc.Signal_Addr = n_Info.Signal_Addr;
            //    mydbc.Signal_Offset = n_Info.Signal_Offset;
            //    mydbc.Signal_Size = n_Info.Signal_Size;
            //    mydbc.Signal_Factor = n_Info.Signal_Factor;

            //    m_can.CC_COntrol = mydbc;
            //}

            //m_can.OnGotValue += GotBMSControlValues;
            //m_can.StartPCANCommFD();
            // ------------------------------------------------

            //var timeSpan = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            //double value = timeSpan.TotalSeconds;

            // value *= 1000;

            //cls_devBalancing mtbal = new cls_devBalancing(this);

            //m_ucBalancer.SetBalancingMode(1, true);
            //m_ucBalancer.SetBalancingMode(2, true);
            //m_ucBalancer.SetBalancingMode(3, true);
            //m_ucBalancer.SetBalancingMode(4, true);
            //m_ucBalancer.SetBalancingMode(5, true);
            //m_ucBalancer.SetBalancingMode(6, true);
            //m_ucBalancer.SetBalancingMode(7, true);
            //m_ucBalancer.SetBalancingMode(8, true);

            //m_ucBalancer.SendWriteCmdArray();

            //int cno = 1;
            //int.TryParse(textBox2.Text, out cno);
            //m_ucBalancer.SendWriteCmd(cno, true);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //m_ucChamber.SP = 50;
            //m_ucChamber.Inclination = 0.5f;
            //m_ucChamber.SendWriteSPValue();

            //int cno = 1;
            //int.TryParse(textBox1.Text, out cno);
            //m_ucBalancer.SendWriteCmd(cno, false);

            //Display_AUX_Data dpAux = new Display_AUX_Data();
            //List<Display_AUX_Data> lstAux = new List<Display_AUX_Data>();

            //m_ucBalancer.SendBalancingOffCmd();

            //int i2 = DateTime.Now.Second;

            //for (int i = 0; i < 30; i++)
            //{
            //    dpAux.AUX_Name = (i+1+i2).ToString();
            //    dpAux.AUX_Lower = (i+1+i2).ToString("F3") + "V";
            //    dpAux.AUX_Upper = (i+1+i2).ToString("F3") + "V";
            //    dpAux.AUX_Value = (i+1+i2).ToString("F3") + "V";
            //    lstAux.Add(dpAux);
            //}

            //m_ucChannel_Status.Update_AUX();

            //m_ucChannel_Status.Disp_AUX_Val = lstAux;


            //cls_devCyclerABT.EightByte ebyte = new cls_devCyclerABT.EightByte();
            //ebyte.dbldata = 2.45; // 4.25;
            //byte b1 = ebyte.b1;

            //string chstr = "";
            //Display_AUX_Data dpAux = new Display_AUX_Data();
            //List<Display_AUX_Data> lstAux = new List<Display_AUX_Data>();
            //for (int iaux = 0; iaux < m_AUXValue.Length; iaux++)
            //{
            //    for (int m = 0; m < m_AUX_ChCnt; m++)
            //    {
            //        if (iaux < ChStartNo[m])
            //        {
            //            chstr = "Ch" + (m + 1).ToString();
            //            break;
            //        }
            //    }

            //    if (iaux % 4 == 0) m_AUXValue[iaux] = DateTime.Now.Millisecond;

            //    if (iaux < m_voltcount)
            //    {
            //        dpAux.AUX_Name = chstr + " AUX Volt " + (iaux + 1).ToString("D2");
            //        dpAux.AUX_Lower = " -";
            //        dpAux.AUX_Upper = " -";
            //        dpAux.AUX_Value = m_AUXValue[iaux].ToString("F3") + "V";
            //    }
            //    else
            //    {
            //        dpAux.AUX_Name = chstr + " AUX Temp " + (iaux - m_voltcount + 1).ToString("D2");
            //        dpAux.AUX_Lower = " -";
            //        dpAux.AUX_Upper = " -";
            //        dpAux.AUX_Value = m_AUXValue[iaux].ToString("F3") + "℃";
            //    }
            //    lstAux.Add(dpAux);
            //}
            //m_ucChannel_Status.Disp_AUX_Val = lstAux;
            //m_ucChannel_Status.Update_AUX();
        }


        // ----------------
        //
        // ----------------
        private Size GetActualPixelSize(TableLayoutPanel panel, int col, int row)
        {
            if (panel.ColumnCount <= col || col < 0 || panel.RowCount <= row || row < 0) return Size.Empty;
            int w = panel.Width, h = panel.Height;
            int nw, nh;

            // 고정 픽셀이면 width를 바로 알수 있다.
            if (panel.ColumnStyles[col].SizeType == SizeType.Absolute)
            {
                nw = (int)panel.ColumnStyles[col].Width;
            }
            // 다른 요소들을 검사후 값을 알아낼 수 있다.
            else
            {
                int another = 0;
                for (int i = 0; i < panel.ColumnCount; ++i)
                {
                    if (panel.ColumnStyles[i].SizeType == SizeType.Absolute)
                        another += (int)panel.ColumnStyles[i].Width;
                }
                nw = (int)((w - another) * (panel.ColumnStyles[col].Width / (float)100));
            }

            // 고정 픽셀이면 height를 바로 알수있다.
            if (panel.RowStyles[row].SizeType == SizeType.Absolute)
            {
                nh = (int)panel.RowStyles[row].Height;
            }
            // 다른 요소들을 검사후 값을 알아낼 수 있다.
            else
            {
                int another = 0;

                for (int i = 0; i < panel.RowCount; ++i)
                {
                    if (panel.RowStyles[i].SizeType == SizeType.Absolute)
                        another += (int)panel.RowStyles[i].Height;
                }
                nh = (int)((h - another) * (panel.RowStyles[row].Height / (float)100));
            }
            return new Size(nw, nh);
        }

        private void tlp_CH_Info_Data_Resize(object sender, EventArgs e)
        {
            Size mysize = GetActualPixelSize(tlp_CH_Info_Data, 1, 1);
            lb_V_CH_Volt.Size = mysize; // GetActualPixelSize(tlp_CH_Info_Data, 2, 1);
            lb_V_CH_Curr.Size = mysize;
            lb_V_CH_Capa.Size = mysize;
            lb_V_CH_C_Capa.Size = mysize;
            lb_V_CH_D_Capa.Size = mysize;
            lb_V_CH_Energy.Size = mysize;
            lb_V_CH_C_Energy.Size = mysize;
            lb_V_CH_D_Energy.Size = mysize;
            lb_V_CH_Power.Size = mysize;

            mysize = GetActualPixelSize(tlp_CH_Info_Data, 3, 1);
            lb_V_CH_Temperature.Size = mysize;
            lb_V_CH_Freq.Size = mysize;
            lb_V_CH_RE.Size = mysize;
            lb_V_CH_IM.Size = mysize;
            lb_V_CH_RS.Size = mysize;
            lb_V_CH_RCT.Size = mysize;
        }

        private void tlp_CH_Info_Work_Resize(object sender, EventArgs e)
        {
            Size mysize = GetActualPixelSize(tlp_CH_Info_Work, 1, 1);
            lb_V_CH_Type.Size = mysize; // GetActualPixelSize(tlp_CH_Info_Work, 2, 1);
            lb_V_CH_Code.Size = mysize;
            lb_V_CH_S_Time.Size = mysize;
            lb_V_CH_T_Time.Size = mysize;
            lb_V_CH_C_Cycle.Size = mysize;
            lb_V_CH_T_Cycle.Size = mysize;
            lb_V_CH_C_Step.Size = mysize;
            lb_V_CH_T_Step.Size = mysize;
        }



        // ----------------------------------------------------------------------
        // Menu바를 컨트롤 키를 누른 상태에서 더블클릭 하면 나타나는 히든 메뉴
        // ----------------------------------------------------------------------
        private void mn_Main_DoubleClick(object sender, EventArgs e)
        {
            if (((Control.ModifierKeys & Keys.Control) == Keys.Control))
            {
                PseudoDataMaker psfrm = new PseudoDataMaker(m_iCur_CH_NO, this);
                psfrm.Show();
                psfrm.Focus();
            }
        }

        public void SetChamberPV(int ch, float pv_value)
        {
            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2
            try
            {
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chamber_PV = pv_value;
            }
            catch { }
        }
        public void SetChillerPV(int ch, float pv_value)
        {
            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2
            try
            {
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_PV = pv_value;
            }
            catch { }
        }
        public void SetChillerLPMPV(int ch, float pv_value)
        {
            int boardid = Board_Ch_Mapping[ch];  // ghbaik
            int bzch = m_ucCycler_ABT_List[boardid].GetChInBoard(ch);  // ghbaik2
            try
            {
                m_ucCycler_ABT_List[boardid].m_ChStatusList[bzch].m_step.Chiller_PV_Flow = pv_value;
            }
            catch { }
        }

        private void mn_Setting_Click(object sender, EventArgs e)
        {

        }
    }
}
