using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABT
{
    //+ Add by LBG - 230330 : 언어 정의 위치 변경
    public enum LanguageType { KOREAN = 0, ENGLISH = 1, CHINESE = 2 };

    public enum ContainerType{ FORM = 0, UserControl = 1 };
    //-

    public enum e_CyclerChStatusType { STANDBY = 0, CV = 1, CC = 2, CP = 3, CR = 4, STANDBY_2nd = 5, CCCV = 6, ALARM = 15 };

    public static class SysSet_Table
    {
        public const string m_tb_Name_Use = "Set_Use";
        public const string m_tb_Name_BD = "Set_BD";
        public const string m_tb_Name_DAQ = "Set_DAQ";
        public const string m_tb_Name_DMM = "Set_DMM";
        public const string m_tb_Name_Ins = "Set_Insulate";
        public const string m_tb_Name_DAU = "Set_DAU";
        public const string m_tb_Name_BMS = "Set_BMS";
        public const string m_tb_Name_MCZ = "Set_MCZ";
        public const string m_tb_Name_MBT = "Set_MBT";
        public const string m_tb_Name_MUX = "Set_MUX";
        public const string m_tb_Name_Chamber = "Set_Chamber";
        public const string m_tb_Name_Chiller = "Set_Chiller";

        public const string m_Col_No_DAQ = "DAQ_No";
        public const string m_Col_No_DMM = "DMM_No";
        public const string m_Col_No_Ins = "Ins_No";
        public const string m_Col_No_DAU = "DAU_No";
        public const string m_Col_No_BMS = "BMS_No";
        public const string m_Col_No_MCZ = "MCZ_No";
        public const string m_Col_No_MBT = "MBT_No";
        public const string m_Col_No_MUX = "MUX_No";
        public const string m_Col_No_Chamber = "Chamber_No";
        public const string m_Col_No_Chiller = "Chiller_No";
    }

    public struct Sys_Set_BD
    {
        public bool     BD_Use;
		public int      BD_No;
		public int      BD_Type;
        public int      BD_CH_Cnt;
		public string   BD_IP;
		public int      BD_TCP_Port;
		public string   BD_COM_Port;
    }

    public struct Sys_Set_DAQ
    {
        public bool     DAQ_Use;
		public int      DAQ_No;
		public int      DAQ_ComType;
		public string   DAQ_IP;
		public int      DAQ_TCP_Port;
		public string   DAQ_COM_Port;
    }

    public struct Sys_Set_DMM
    {
        public bool     DMM_Use;
		public int      DMM_No;
		public int      DMM_ComType;
		public string   DMM_IP;
		public int      DMM_TCP_Port;
		public string   DMM_COM_Port;
    }

    public struct Sys_Set_Insulate
    {
        public bool     Ins_Use;
		public int      Ins_No;
		public string   Ins_IP;
		public int      Ins_TCP_Port;
    }

    public struct Sys_Set_DAU
    {
        public bool     DAU_Use;
		public int      DAU_No;
		public string   DAU_IP;
		public int      DAU_TCP_Port;
    }

    public struct Sys_Set_BMS
    {
        public bool     BMS_Use;
		public int      BMS_No;
        public int      BMS_Protocol;
		public int      BMS_ComType;
		public string   BMS_IP;
		public int      BMS_TCP_Port;
		public string   BMS_COM_Port;
    }

    public struct Sys_Set_MCZ
    {
        public bool     MCZ_Use;
		public int      MCZ_No;
		public string   MCZ_COM_Port;
    }

    public struct Sys_Set_MBT
    {
        public bool     MBT_Use;
		public int      MBT_No;
		public string   MBT_IP;
		public int      MBT_TCP_Port;
    }

    public struct Sys_Set_MUX
    {
        public bool MUX_Use;
        public int MUX_No;
        public string MUX_IP;
        public int MUX_TCP_Port;
        public int MUX_CH_Cnt;
    }

    public struct Sys_Set_Chamber
    {
        public bool     Chamber_Use;
		public int      Chamber_No;
		public int      Chamber_ComType;
		public string   Chamber_IP;
		public int      Chamber_TCP_Port;
		public string   Chamber_COM_Port;
    }

    public struct Sys_Set_Chiller
    {
        public bool     Chiller_Use;
		public int      Chiller_No;
		public int      Chiller_ComType;
		public string   Chiller_IP;
		public int      Chiller_TCP_Port;
		public string   Chiller_COM_Port;
    }

    public struct Sys_Link
    {
        public bool Use;
        public int  No;
        public int  BD_No;
        public int  BD_CH;
        public int  DAQ_No;
        public int  DMM_No;
        public int  Ins_No;
		public int  DAU_No;
		public int  BMS_No;
		public int  MCZ_No;
        public int  MBT_No;
        public int  MUX_No;
        public int  MUX_CH;

        //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
        public int Chamber_No;
        public int Chiller_No;
        //-
    }

    public class Def_Menu
    {
        //+ Menu - File
        public const string File                    = "0";
        public const string File_Board              = "0-0";
        public const string File_Captuer            = "0-1";
        public const string File_Quit               = "0-2";
        //-

        //+ Menu - Edit
        public const string Edit                    = "0";
        public const string Edit_Sel                = "1-0";
        public const string Edit_Copy               = "1-1";
        //-

        //+ Menu - Controls
        public const string Control                 = "2";
        public const string Control_Start           = "2-0";
        public const string Control_Stop            = "2-1";
        public const string Control_Reserve         = "2-2";
        public const string Control_Pause           = "2-3";
        public const string Control_Pause_Pause     = "2-3-0";
        public const string Control_Pause_StepC     = "2-3-1";
        public const string Control_Pause_CycC      = "2-3-2";
        public const string Control_Pause_IoopC     = "2-3-3";
        public const string Control_Pause_ETC       = "2-3-4";
        public const string Control_Pause_Cancel    = "2-3-5";
        public const string Control_Resume          = "2-4";
        public const string Control_Next            = "2-5";
        public const string Control_Move            = "2-6";
        public const string Control_Reset           = "2-7";
        public const string Control_Schedule        = "2-8";
        public const string Control_Graph_Cycler    = "2-9";
        public const string Control_Graph_ACIA      = "2-10";
        //-

        //+ Menu - Setting
        public const string Set                     = "3";
        public const string Set_Sys                 = "3-0";
        public const string Set_SysLink             = "3-1";
        public const string Set_UserOpt             = "3-2";
        public const string Set_ChCode              = "3-3";
        public const string Set_Parallel            = "3-4";
        public const string Set_AUX                 = "3-5";
        //-

        //+ Menu - Schedule
        public const string Sche                    = "4";
        public const string Sche_Manager            = "4-0";
        public const string Sche_Data               = "4-1";
        public const string Sche_LosData            = "4-2";
        public const string Sche_Network            = "4-3";
        //-

        //+ Menu - View
        public const string View                    = "5";
        public const string View_Data               = "5-0";
        public const string View_Schedule           = "5-1";
        public const string View_Work               = "5-2";
        public const string View_System             = "5-3";
        public const string View_Device             = "5-4";
        public const string View_Reserve            = "5-5";
        public const string View_Connection         = "5-6";
        //-

        //+ Menu - Language
        public const string Lang                    = "6";
        public const string Lang_Kor                = "6-0";
        public const string Lang_Eng                = "6-1";
        //-

        //+ Menu - Help
        public const string Help                    = "7";
        public const string Help_Folder             = "7-0";
        public const string Help_About              = "7-1";
        //-
    }

    public struct Display_Board_Status
    {
        public int      bd_s_No;
        public bool     bd_s_Conected;
        public int      bd_s_CH_Cnt;
        public int      bd_s_CH_Wait_Cnt;
        public int      bd_s_CH_Work_Cnt;
        public string   bd_s_IP_Addr;
        public string   bd_s_Spec;
    }

    // ghbaik
    // public enum eNUM_CutOFF_Type { NONE = 0, VOLTAGE, CURRENT, CAPACITY, ENERGY, TIME, DOD, SOC, deltaVoltage, ELSE };
    // public enum eNUM_CutOFF_Type { NONE = 0, VOLTAGE, CURRENT, CAPACITY, ENERGY, TIME, DOD, SOC, deltaVoltage, AUX_VOLTAGE, AUX_TEMP, CAN, TEMPERATURE, SAFETY, ELSE };
    public enum eNUM_CutOFF_Type { NONE = 0, VOLTAGE, CURRENT, CAPACITY, ENERGY, TIME, DOD, SOC, POWER, deltaVoltage, AUX_VOLTAGE, AUX_TEMP, CAN, TEMPERATURE, SAFETY, ELSE };
    public struct Display_Channel_Status
    {
        public bool isTesting;
        public bool isChamberWarming;
        public int ch_s_CH_No;
        public int ch_s_Step_No;
        public STEP_TYPE ch_s_Step_Type;
        //+ Add By LBG - 22.11.18 : 채널 상태창에 Mode 추가
        public STEP_MODE ch_s_Step_Mode;
        //-
        //public int          ch_s_Code;  // 상태 Code 추가
        public string ch_s_Code;  // 상태 Code 추가

        public DateTime ch_s_Total_Time;  // ghbaik
        public DateTime ch_s_Step_Time;  // ghbaik

        public TimeSpan ch_s_TotSpent_Time;  // ghnnn
        public TimeSpan ch_s_Spent_Time;  // ghnnn
        //public DateTime ch_s_Step_End_Time;  // ghbaik

        public double ch_s_Volt;
        public double ch_s_Curr;
        public double ch_s_Capa;

        public double ch_s_Power;     // Power 추가
        public double ch_s_Temp;      // 온도 추가
        public double ch_s_Energy;    // Energy 추가        
        public bool ch_s_MUX_Status;
        public string ch_s_Sche_Name;
        public string ch_s_Work_Name;
        
        public eNUM_CutOFF_Type ch_s_CutOffType;  // ghbaik

        //+ Add By LBG - 22.11.18 : 채널 상태창에 알람 표시를 위한 Flag 추가
        public bool         ch_s_Exist_Alarm;

        public bool ch_s_isPaused;
        //public bool ch_s_Backup_Alarm;
        //-

        public void Reset()
        {
            isTesting = false;
            isChamberWarming = false;
            ch_s_CH_No              = 0;
            ch_s_Step_No            = 0;
            ch_s_Step_Type          = STEP_TYPE.NONE;
            ch_s_Step_Mode          = STEP_MODE.NONE;
            ch_s_Code = ""; // 0;  // 상태 Code 추가

            ch_s_Total_Time  = DateTime.Now;  // ghbaik
            ch_s_Step_Time    = DateTime.Now;  // ghbaik
            //ch_s_Step_End_Time      = DateTime.Now;   // ghbaik
            ch_s_TotSpent_Time = new TimeSpan(0, 0, 0, 0, 0);
            ch_s_Spent_Time = new TimeSpan(0, 0, 0, 0, 0);

            ch_s_Volt               = 0;
            ch_s_Curr               = 0;
            ch_s_Capa               = 0;
            ch_s_Power = 0;  // Power 추가
            ch_s_Temp = 999.99; // -50;   // 온도 추가
            ch_s_Energy             = 0;    // Energy 추가
            ch_s_MUX_Status         = false;
            ch_s_Sche_Name          = "";
            ch_s_Work_Name          = "";

            // ghbaik
            ch_s_CutOffType         = eNUM_CutOFF_Type.NONE;

            ch_s_Exist_Alarm        = false;
            ch_s_isPaused = false;
            //ch_s_Backup_Alarm = false;
        }
    }

    //+ Add by LBG - 230110 : 메인화면에 AUX Data Display를 위한 Data Structure 추가
    public struct Display_AUX_Data
    {
        public string AUX_Name;
        public string AUX_Lower;
        public string AUX_Upper;
        public string AUX_Value;

        public bool isBalancing;

        public void Reset()
        {
            AUX_Name = "";
            AUX_Lower = "";
            AUX_Upper = "";
            AUX_Value = "";

            isBalancing = false;
        }
    }
    //-

    //+ Add by LBG - 230110 : 메인화면에 CAN Data Display를 위한 Data Structure 추가
    public struct Display_CAN_Data
    {
        public string CAN_Name;
        public string CAN_Value;

        public void Reset()
        {
            CAN_Name = "";
            CAN_Value = "";
        }
    }
    //-

    //public struct Display_CH_Data
    //{
    //    public int      ch_No;
    //    public string   ch_Time;
    //    public string   ch_Time_Total;
    //    public string   ch_State;
    //    public float    ch_Volt;
    //    public float    ch_Curr;
    //    public float    ch_Capa;
    //    public float    ch_Char_Capa;
    //    public float    ch_Disc_Capa;
    //    public float    ch_Capatitance;
    //    public float    ch_Impedance;
    //    public float    ch_Power;
    //    public int      ch_Cycle_Cur;
    //    public int      ch_Cycle_Total;
    //    public string   ch_Test_Name;
    //    public string   ch_Schedule_Name;
    //    public string   ch_Code;
    //}

    public enum STEP_TYPE
    {
        //+ Revision by LBG - 23.03.20 : 온도 Step 추가
        //PAUSE           = -3,
        //READY           = -2,
        //NONE            = -1,
        //CYCLE_START     = 0,
        //CHARGE          = 1,
        //DISCHARGE       = 2,
        //PATTERN         = 3,
        //OCV             = 4,
        //REST            = 5,
        //ACIA            = 6,
        //INSULATE        = 7,
        //CYCLE_END       = 8,
        //WORK_END        = 9
        WAIT            = -5,  // ghccc 20230412
        STOP            = -4,  // ghccc 20230412
        PAUSE           = -3,
        READY           = -2,
        NONE            = -1,
        CYCLE_START     = 0,
        CHARGE          = 1,
        DISCHARGE       = 2,
        PATTERN         = 3,
        OCV             = 4,
        REST            = 5,
        ACIA            = 6,
        INSULATE        = 7,
        TEMPERATURE     = 8,
        CYCLE_END       = 8,
        WORK_END        = 9
        //-
    }

    public enum STEP_MODE
    {
        NONE        = -1,
        CCCV        = 0,
        CC          = 1,
        CP          = 2,
        CR          = 3,
        CV          = 4,
        CPCV                 // ghbaik
    }

    public enum CAPACITY_TYPE
    {
        CAPACITY    = 0,
        ENERGY      = 1
    }

    // ghbaik 230427
    public enum BALANCING_RESISTER_TYPE
    {
        R20 = 0,
        R40 = 1,
        R60 = 2
    }

    public struct Step_Info
    {
        //+ 기본 Step 정보
        public int          Step_No;
        //public int          Step_Type;
        public STEP_TYPE    Step_Type;

        public int          Step_Mode;
        //-

        //+ 충/방전 작업 설정 값
        public float        Work_CV;
        public float        Work_CC;
        public float        Work_CP;
        public float        Work_CR;
        //public float Work_CCCV;  // ghbaik
        public string       Work_Pattern;
        //-

        //+ Add by LBG - 230425 : CAN 기준값 설정 사용 정의
        public bool BMS_V_Use;
        public BMS_Work_Info BMS_Work_Info_V;
        public bool BMS_P_Use;
        public BMS_Work_Info BMS_Work_Info_P;
        public bool BMS_C_Use;
        public BMS_Work_Info BMS_Work_Info_C;

        public bool AUX_V_Use;
        public AUX_Work_Info AUX_Work_Info_V;
        //-

        //+ ACIA 작업 설정 값
        public bool         ACIA_Use;
        public int          ACIA_Type;   // 0: MBT, 1: MxZ
        //+ MBT
        public double       MBT_Start_Signal;
        public double       MBT_End_Signal;
        public double       MBT_I_Range;
        public int          MBT_Density;
        public int          MBT_Delay;
        public int          MBT_Skip_Cycle;
        //-

        //+ MxZ
        public int          MxZ_Start_Delay;
        public double       MxZ_Current;
        public int          MxZ_Density;
        public int          MxZ_Delay;
        public int          MxZ_Range_Signal;
        public double       MxZ_Single_Signal;
        //-
        //-

        //+ Insulate 작업 설정 값

        //-

        //+ 작업 종료 조건 설정 값
        public bool         Cut_Volt_Use;
        //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
        //public float        Cut_Volt;
        public float        Cut_Volt_Upper;
        public float        Cut_Volt_Lower;
        //-
        public bool         Cut_Curr_Use;
        public float        Cut_Curr;
        public bool         Cut_Time_Use;
        public int          Cut_Time;
        public int          Cut_Time_Hour;
        public int          Cut_Time_Min;
        public int          Cut_Time_Sec;
        public bool         Cut_Capacity_Use;
        public int          Cut_Capacity_Type;
        public float        Cut_Capacity;
        public int          Cut_SOC_DOD_Type;
        public bool         Cut_SOC_DOD_Use;
        public int          Cut_No_SOC_DOD;
        public int          Cut_Per_SOC_DOD;

        //+ Revision by LBG - 23.02.16 : Cut-Off 조건 추가
        public bool         Cut_Watt_Use;
        public float        Cut_Watt;
        public bool         Cut_Power_Use;
        public float        Cut_Power;
        public bool         Cut_CV_Time_Use;
        public int          Cut_CV_Time;
        public int          Cut_CV_Time_Hour;
        public int          Cut_CV_Time_Min;
        public int          Cut_CV_Time_Sec;
        //-
        //-

        //+ Revision by LBG - 230410 : Chamber 조건 설정 추가
        public bool         Chamber_Use;
        public float        Chamber_Target_Temp;
        //public int          Chamber_Target_Time;
        public bool         Chamber_Maintain_Use;
        //-

        //+ Revision by LBG - 230410 : Chiller 조건 설정 추가
        public bool         Chiller_Use;
		public float        Chiller_Target_Temp;
        public float        Chiller_Target_LPM;
		//public int          Chiller_Target_Time;
		public bool         Chiller_Maintain_Use;
        //public float        Chiller_Maintain_Temp;
        //-

        //+ Cycle 횟수 설정 값
        public int          Cycle_Cnt;
        //-

        //+ 기록 조건 설정 값
        public bool         Logging_Time_Use;
        public int          Logging_Time;           // ms

        public bool         Logging_Time_Volt_Use;  // 전압의 큰 변위가 발생 했을 시 Logging Time 사용 유무
        public int          Logging_Time_Volt;      // 전압의 큰 변위가 발생 했을 시 Logging Time (ms)
        public bool         Logging_Time_Curr_Use;  // 전류의 큰 변위가 발생 했을 시 Logging Time 사용 유무
        public int          Logging_Time_Curr;      // 전류의 큰 변위가 발생 했을 시 Logging Time (ms)
        public bool         Logging_Time_Temp_Use;  // 온도의 큰 변위가 발생 했을 시 Logging Time 사용 유무
        public int          Logging_Time_Temp;      // 온도의 큰 변위가 발생 했을 시 Logging Time (ms)
        //-

        //+ Revision by LBG - 230410 : Step 안전 조건 추가
        public bool         Step_Safety_Volt_Use;
        public float        Step_Safety_Volt_Lower;
        public float        Step_Safety_Volt_Upper;
        public bool         Step_Safety_Curr_Use;
        public float        Step_Safety_Curr_Lower;
        public float        Step_Safety_Curr_Upper;

        public bool         Step_Safety_Capa_Use;
        public float        Step_Safety_Capa_Lower;
        public float        Step_Safety_Capa_Upper;
        public bool         Step_Safety_Temp_Use;
        public float        Step_Safety_Temp_Lower;
        public float        Step_Safety_Temp_Upper;
        //-

        //+ Cut-Off 조건으로 이동 Step 설정
        public int          Move_Step_Volt;
        public int          Move_Step_Curr;
        public int          Move_Step_Time;
        public int          Move_Step_Capa;
        public int          Move_Step_SOC_DOD;

        //+ Add by LBG - 23.02.16 : 종료 조건 추가로 인한 Next Step 정보 추가
        public int          Move_Step_Watt;
        public int          Move_Step_Power;
        public int          Move_Step_CV_Time;
        //-
        //-

        //+ CAN 조건 사용 여부 설정
        public bool         CAN_USE;
        public string       CAN_File;
        public List<int>    CAN_INDEX;
        //-

        //+ CAN Power Supply 사용 설정
        public bool         CAN_POWER_USE;
        public float        CAN_POWER_VOLT;
        //-

        //+ AUX 조건 사용 여부 설정
        public bool         AUX_USE;
        public string       AUX_File;
        public List<int>    AUX_V_INDEX;
        public List<int>    AUX_T_INDEX;
        //-

        //+ AUX Cell Balancing 관련 설정 정보
        public BALANCING_RESISTER_TYPE AUX_Balancing_Volt_R_Type;       // 단위 : Ω
        public float AUX_Balancing_Volt_Lower;          // 단위 : V
        public float AUX_Balancing_Volt_Upper;          // 단위 : V
        public float AUX_Balancing_Volt_Dev_Start;      // 단위 : mV
        public float AUX_Balancing_Volt_Dev_End;        // 단위 : mV
        //-

        public void Reset()
        {
            //+ 기본 Step 정보
            Step_No                 = 0;
            Step_Type = STEP_TYPE.NONE; //= -1;
            Step_Mode               = -1;
            //-

            //+ 충/방전 작업 설정 값
            Work_CV                 = 0;
            Work_CC                 = 0;
            Work_CP                 = 0;
            Work_CR                 = 0;
            Work_Pattern            = "";
            //-

            //+ Add by LBG - 230425 : BMS & AUX 기준값 설정 사용 정의
            BMS_V_Use = false;
            BMS_Work_Info_V = new BMS_Work_Info();
            BMS_P_Use = false;
            BMS_Work_Info_P = new BMS_Work_Info();
            BMS_C_Use = false;
            BMS_Work_Info_C = new BMS_Work_Info();
            AUX_V_Use = false;
            AUX_Work_Info_V = new AUX_Work_Info();
            //-

            //+ ACIA 작업 설정 값
            //+ [Revision By LBG] 22.05.02 : ACIA의 MBT와 MxZ로 분리
            //+ MBT
            MBT_Start_Signal = 0;
            MBT_End_Signal          = 0;
            MBT_I_Range             = 0;
            MBT_Density             = 0;
            MBT_Delay               = 0;
            MBT_Skip_Cycle          = 0;
            //-

            //+ MxZ
            MxZ_Start_Delay         = 0;
            MxZ_Current             = 0;
            MxZ_Density             = 0;
            MxZ_Delay               = 0;
            MxZ_Range_Signal        = 0;
            MxZ_Single_Signal       = 0;
            //-

            //+ Insulate 작업 설정 값

            //-

            //+ 작업 종료 조건 설정 값
            Cut_Volt_Use            = false;
            //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
            //Cut_Volt                  = 0;
            Cut_Volt_Upper          = 0;
            Cut_Volt_Lower          = 0;
            //-
            Cut_Curr_Use            = false;
            Cut_Curr                = 0;
            Cut_Time_Use            = false;
            Cut_Time                = 0;
            Cut_Time_Hour           = 0;
            Cut_Time_Min            = 0;
            Cut_Time_Sec            = 0;
            Cut_Capacity_Use        = false;
            Cut_Capacity_Type       = 0;
            Cut_Capacity            = 0;
            Cut_SOC_DOD_Type        = 0;
            Cut_SOC_DOD_Use         = false;
            Cut_No_SOC_DOD          = 0;
            Cut_Per_SOC_DOD         = 0;
            //+ Revision by LBG - 23.02.16 : Cut-Off 조건 추가
            Cut_Watt_Use            = false;
            Cut_Watt                = 0;
            Cut_Power_Use           = false;
            Cut_Power               = 0;
            Cut_CV_Time_Use         = false;
            Cut_CV_Time             = 0;
            Cut_CV_Time_Hour        = 0;
            Cut_CV_Time_Min         = 0;
            Cut_CV_Time_Sec         = 0;
            //-
            //-

            //+ Revision by LBG - 230410 : Chamber 조건 설정 추가
            Chamber_Use             = false;
            Chamber_Target_Temp     = 0;
            //Chamber_Target_Time     = 0;
            Chamber_Maintain_Use    = false;
            //-

            //+ Revision by LBG - 230410 : Chiller 조건 설정 추가
            Chiller_Use             = false;
		    Chiller_Target_Temp     = 0;
            Chiller_Target_LPM      = 0;
		    //Chiller_Target_Time     = 0;
		    Chiller_Maintain_Use    = false;
            //Chiller_Maintain_Temp   = 0;
            //-

            //+ Cycle 횟수 설정 값
            Cycle_Cnt = -1;
            //-

            //+ 기록 조건 설정 값
            Logging_Time_Use        = false;
            Logging_Time            = 0;        // ms

            Logging_Time_Volt_Use   = false;    // 전압의 큰 변위가 발생 했을 시 Logging Time 사용 유무
            Logging_Time_Volt       = 0;        // 전압의 큰 변위가 발생 했을 시 Logging Time (ms)
            Logging_Time_Curr_Use   = false;    // 전류의 큰 변위가 발생 했을 시 Logging Time 사용 유무
            Logging_Time_Curr       = 0;        // 전류의 큰 변위가 발생 했을 시 Logging Time (ms)
            Logging_Time_Temp_Use   = false;    // 온도의 큰 변위가 발생 했을 시 Logging Time 사용 유무
            Logging_Time_Temp       = 0;        // 온도의 큰 변위가 발생 했을 시 Logging Time (ms)
            //-

            //+ Revision by LBG - 230410 : Step 안전 조건 추가
            Step_Safety_Volt_Use    = false;
            Step_Safety_Volt_Lower  = 0;
            Step_Safety_Volt_Upper  = 0;
            Step_Safety_Curr_Use    = false;
            Step_Safety_Curr_Lower  = 0;
            Step_Safety_Curr_Upper  = 0;

            Step_Safety_Capa_Use    = false;
            Step_Safety_Capa_Lower  = 0;
            Step_Safety_Capa_Upper  = 0;
            Step_Safety_Temp_Use    = false;
            Step_Safety_Temp_Lower  = 0;
            Step_Safety_Temp_Upper  = 0;
            //-

            //+ Cut-Off 조건 별로 Step 이동 정의
            Move_Step_Volt          = -1;      // -99일 경우 Next Step, -9일 경우 End
            Move_Step_Curr          = -1;
            Move_Step_Time          = -1;
            Move_Step_Capa          = -1;
            Move_Step_SOC_DOD       = -1;
            //-

            //+ CAN 조건 사용 여부 설정
            CAN_USE                 = false;
            CAN_INDEX               = new List<int>();
            //-

            //+ CAN Power Supply 사용 설정
            CAN_POWER_USE           = false;
            CAN_POWER_VOLT          = 0;
            //-

            //+ AUX 조건 사용 여부 설정
            AUX_USE                 = false;
            AUX_V_INDEX             = new List<int>();
            AUX_T_INDEX             = new List<int>();
            //-

            //+ AUX Cell Balancing 관련 설정 정보
            AUX_Balancing_Volt_R_Type       = BALANCING_RESISTER_TYPE.R20; 
            AUX_Balancing_Volt_Lower        = 0;   // 단위 : V
            AUX_Balancing_Volt_Upper        = 0;   // 단위 : V
            AUX_Balancing_Volt_Dev_Start    = 0;   // 단위 : mV
            AUX_Balancing_Volt_Dev_End      = 0;   // 단위 : mV
            //-
        }
    }

    public struct CAN_Safety_Info
    {
        public bool     CAN_Use;
        public string   File_Name;
        public string   Signal_Name;                // Signal Name
        public int      Signal_Addr;                // Signal Address
        public int      Signal_SBit;                // Signal Start Bit
        public int      Signal_Size;                // Signal Size
        public string   Signal_ByteOrder;           // Signal Byte Order (0 : Little [L], 1 : Big [B])
        public string   Signal_Type;                // Signal Value Type ( Unsigned : U, Signed : S)
        public float    Signal_Factor;              // Signal Factor
        public int      Signal_Offset;              // Signal Offset
        public int      Signal_Min;                 // Signal Min
        public int      Signal_Max;                 // Signal Max
        public string   Signal_Unit;                // Signal Unit
        public string   Signal_Comment;             // Signal Description
        public string   Signal_Value;               // Signal Value

        public float    CAN_Safty_Upper;
        public float    CAN_Safty_Lower;
        public float    CAN_Cut_Upper;
        public float    CAN_Cut_Lower;

        public int      CODE_NO;
        public string   CODE_Name;
        public string   CODE_Desc;

        public void Reset()
        {
            File_Name           = string.Empty;
            Signal_Name         = string.Empty;
            Signal_Addr         = -1;
            Signal_SBit         = -1;
            Signal_Size         = -1;
            Signal_ByteOrder    = string.Empty;
            Signal_Type         = string.Empty;
            Signal_Factor       = -1;
            Signal_Offset       = -1;
            Signal_Min          = -1;
            Signal_Max          = -1;
            Signal_Unit         = string.Empty;
            Signal_Comment      = string.Empty;
            Signal_Value        = string.Empty;

            CAN_Safty_Upper     = -1;
            CAN_Safty_Lower     = -1;
            CAN_Cut_Upper       = -1;
            CAN_Cut_Lower       = -1;

            CODE_NO             = -1;
            CODE_Name           = string.Empty;
            CODE_Desc           = string.Empty;
        }
    }

    public struct BMS_Work_Info
    {
        public string   BMS_Name;                // Signal Name
        public int      BMS_Addr;                // Signal Address
        public int      BMS_SBit;                // Signal Start Bit
        public int      BMS_Size;                // Signal Size
        public string   BMS_ByteOrder;           // Signal Byte Order (0 : Little [L], 1 : Big [B])
        public string   BMS_Type;                // Signal Value Type ( Unsigned : U, Signed : S)
        public float    BMS_Factor;              // Signal Factor
        public int      BMS_Offset;              // Signal Offset
        public int      BMS_Min;                 // Signal Min
        public int      BMS_Max;                 // Signal Max
        public string   BMS_Unit;                // Signal Unit
        public string   BMS_Comment;             // Signal Description

        public float    BMS_Safty_Upper;
        public float    BMS_Safty_Lower;
        public float    BMS_Cut_Upper;
        public float    BMS_Cut_Lower;

        public int      BMS_CODE_NO;
        public string   BMS_CODE_Name;
        public string   BMS_CODE_Desc;

        public void Reset()
        {
            BMS_Name            = string.Empty;
            BMS_Addr            = -1;
            BMS_SBit            = -1;
            BMS_Size            = -1;
            BMS_ByteOrder       = string.Empty;
            BMS_Type            = string.Empty;
            BMS_Factor          = -1;
            BMS_Offset          = -1;
            BMS_Min             = -1;
            BMS_Max             = -1;
            BMS_Unit            = string.Empty;
            BMS_Comment         = string.Empty;

            BMS_Safty_Upper     = -1;
            BMS_Safty_Lower     = -1;
            BMS_Cut_Upper       = -1;
            BMS_Cut_Lower       = -1;

            BMS_CODE_NO         = -1;
            BMS_CODE_Name       = string.Empty;
            BMS_CODE_Desc       = string.Empty;
        }
    }

    public struct AUX_Work_Info
    {
        public int      AUX_Idx;
        public string   AUX_Name;
        public float    AUX_Upper;
        public float    AUX_Lower;

        public void Reset()
        {
            AUX_Idx        = -1;
            AUX_Name       = string.Empty;
            AUX_Upper      = -1;
            AUX_Lower      = -1;
        }
    }

    public struct MDBC_Info
    {
        public bool     CAN_Use;
        public string   File_Name;
        public int      Step_Index;
        public string   Signal_Name;                // Signal Name
        public int      Signal_Addr;                // Signal Address
        public int      Signal_SBit;                // Signal Start Bit
        public int      Signal_Size;                // Signal Size
        public string   Signal_ByteOrder;           // Signal Byte Order (0 : Little [L], 1 : Big [B])
        public string   Signal_Type;                // Signal Value Type ( Unsigned : U, Signed : S)
        public float    Signal_Factor;              // Signal Factor
        public int      Signal_Offset;              // Signal Offset
        public int      Signal_Min;                 // Signal Min
        public int      Signal_Max;                 // Signal Max
        public string   Signal_Unit;                // Signal Unit
        public string   Signal_Comment;             // Signal Description
        public string   Signal_Value;               // Signal Value

        public float    CAN_Safty_Upper;
        public float    CAN_Safty_Lower;
        public float    CAN_Cut_Upper;
        public float    CAN_Cut_Lower;

        public int      CODE_NO;
        public string   CODE_Name;
        public string   CODE_Desc;

        public void Reset()
        {
            File_Name           = string.Empty;
            Step_Index          = -1;
            Signal_Name         = string.Empty;
            Signal_Addr         = -1;
            Signal_SBit         = -1;
            Signal_Size         = -1;
            Signal_ByteOrder    = string.Empty;
            Signal_Type         = string.Empty;
            Signal_Factor       = -1;
            Signal_Offset       = -1;
            Signal_Min          = -1;
            Signal_Max          = -1;
            Signal_Unit         = string.Empty;
            Signal_Comment      = string.Empty;
            Signal_Value        = string.Empty;

            CAN_Safty_Upper     = -1;
            CAN_Safty_Lower     = -1;
            CAN_Cut_Upper       = -1;
            CAN_Cut_Lower       = -1;

            CODE_NO             = -1;
            CODE_Name           = string.Empty;
            CODE_Desc           = string.Empty;
        }
    }

    public struct CAN_CODE_INFO
    {
        public string Code_No;
        public string Code_Name;
        public string Code_Desc;

        public void Reset()
        {
            Code_No     = string.Empty;
            Code_Name   = string.Empty;
            Code_Desc   = string.Empty;
        }
    }

    public static class AUX_Set_Table
    {
        public const string m_tb_Name_Volt = "AUX_Info_Volt";
        public const string m_tb_Name_Temp = "AUX_Info_Temp";
    }

    public struct AUX_Info_Volt
    {
        public int      AUX_V_Idx;
        public string   AUX_V_Name;
        public float    AUX_V_Upper;
        public float    AUX_V_Lower;

        public void Reset()
        {
            AUX_V_Idx   = -1;
            AUX_V_Name  = string.Empty;
            AUX_V_Upper = -1;
            AUX_V_Lower = -1;
        }
    }

    public struct AUX_Info_Temp
    {
        public int      AUX_T_Idx;
        public string   AUX_T_Name;
        public float    AUX_T_Upper;
        public float    AUX_T_Lower;

        public void Reset()
        {
            AUX_T_Idx   = -1;
            AUX_T_Name  = string.Empty;
            AUX_T_Upper = -1;
            AUX_T_Lower = -1;
        }
    }

    public struct AUX_Volt_Recipe
    {
        public bool     AUX_V_Recipe_Use;
        public string   AUX_V_Recipe_File;
        public int      AUX_V_Recipe_Step_Index;

        public int      AUX_V_Recipe_Idx;
        public string   AUX_V_Recipe_Name;
        public float    AUX_V_Recipe_Upper;
        public float    AUX_V_Recipe_Lower;
        public int      AUX_V_Recipe_Step;
        public bool     AUX_V_Recipe_Balance;


        public void Reset()
        {
            AUX_V_Recipe_Use        = false;
            AUX_V_Recipe_File       = string.Empty;
            AUX_V_Recipe_Step_Index = -1;
            AUX_V_Recipe_Idx        = -1;
            AUX_V_Recipe_Name       = string.Empty;
            AUX_V_Recipe_Upper      = -1;
            AUX_V_Recipe_Lower      = -1;
            AUX_V_Recipe_Step       = -1;
            AUX_V_Recipe_Balance    = false;
        }
    }

    public struct AUX_Temp_Recipe
    {
        public bool     AUX_T_Recipe_Use;
        public string   AUX_T_Recipe_File;
        public int      AUX_T_Recipe_Step_Index;
        public int      AUX_T_Recipe_Idx;
        public string   AUX_T_Recipe_Name;
        public float    AUX_T_Recipe_Upper;
        public float    AUX_T_Recipe_Lower;
        public int      AUX_T_Recipe_Step;

        public void Reset()
        {
            AUX_T_Recipe_Use    = false;
            AUX_T_Recipe_File   = string.Empty;
            AUX_T_Recipe_Step_Index = -1;
            AUX_T_Recipe_Idx    = -1;
            AUX_T_Recipe_Name   = string.Empty;
            AUX_T_Recipe_Upper  = -1;
            AUX_T_Recipe_Lower  = -1;
            AUX_T_Recipe_Step   = -1;
        }
    }

    public struct Alarm_Info
    {
        public int CH_NO;
        public string Alarm_Code;
        public string Alarm_Description;
    }

    public struct Channel_Info
    {
        public int CH_NO;               // 호출된 CH 번호

        public bool CH_isChamberWarming;
        public bool CH_isPaused;

        public STEP_TYPE CH_StepType;   // 작업 Type
        public STEP_MODE CH_STepMode;   // SStep Mode , ghbaik

        public string CH_Code;          // 동작 Code
        public DateTime CH_Total_Time;      // 공정 진행 시간
        public DateTime CH_Step_Time;       // Step 진행 시간
        public TimeSpan CH_TotSpent_Time;       // Step 진행 시간
        public TimeSpan CH_Spent_Time;

        public short CH_Total_Cycle;
        public short CH_Cur_Cycle;
        public int CH_Total_Step;
        public int CH_Cur_Step;

        // ghbaik
        public double CH_Volt;
        public double CH_Curr;
        public double CH_Capa;
        public double CH_Char_Capa;
        public double CH_Disc_Capa;
        public double CH_Energy;        // LBG
        public double CH_Charge_wh;     // LBG
        public double CH_Discharge_wh;  // LBG
        public double CH_Power;

        public double CH_Temperature;
        public double CH_Frequency;
        public double CH_IM;
        public double CH_RE;
        public double CH_RS;            // LBG
        public double CH_RCT;           // LBG

        public string Schedule_Name;
        //public string Schedule_Path;

        public string Work_Name;        //LBG

        //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
        public bool Log_Opt_Chk_Work;
        public bool Log_Opt_Chk_File;
        public bool Log_Opt_Chk_Time;

        public string Log_Opt_File;
        //-


        public void Reset()
        {
            CH_NO = 0;               // 호출된 CH 번호
            CH_isChamberWarming = false;
            CH_isPaused = false;
            CH_StepType = STEP_TYPE.NONE;   // 작업 Type

            CH_STepMode = STEP_MODE.NONE;

            CH_Code = "0";          // 동작 Code
            CH_Total_Time = DateTime.Now;      // 공정 진행 시간
            CH_Step_Time = DateTime.Now;       // Step 진행 시간 - Resume            
            CH_TotSpent_Time = new TimeSpan(0, 0, 0, 0, 0); 
            CH_Spent_Time = new TimeSpan(0, 0, 0, 0, 0); 

            CH_Total_Cycle = 0;
            CH_Cur_Cycle = 0;
            CH_Total_Step = 0;
            CH_Cur_Step = 0;

            // ghbaik
            CH_Volt = 0;
            CH_Curr = 0;
            CH_Capa = 0;
            CH_Char_Capa = 0;
            CH_Disc_Capa = 0;
            CH_Energy = 0;
            CH_Charge_wh = 0;
            CH_Discharge_wh = 0;
            CH_Power = 0;

            CH_Temperature = 0;
            CH_Frequency = -1; //  0;
            CH_IM = 0;
            CH_RE = 0;
            CH_RS = 0;
            CH_RCT = 0;

            Schedule_Name = "";
            //Schedule_Path = "";

            Work_Name = "";

            //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
            Log_Opt_Chk_Work = false;
            Log_Opt_Chk_File = false;
            Log_Opt_Chk_Time = false;

            Log_Opt_File = "";
            //-
        }
    }

    public struct Pattern_Info
    {
        public int      Step_No;    // Pattern Step Index
        public string   Type;       // Pattern Type :Charge, Discharge
        public string   Mode;       // Pattern Work Mode : CC, CP, CR
        public string   Ref;        // Pattern Work Reference : A, W, Ω
        public float    Time;       // Pattern Work Time : Sec

        public void Reset()
        {
            Step_No = -1;
            Type    = string.Empty;
            Mode    = string.Empty;
            Ref     = string.Empty;
            Time    = 0f;
        }
    }

    //+ Add By LBG - 22.11.18 : 채널 Status에서 Popup Menu 선택 시 반환 값
    public enum CH_Status_Popup_Ret
    {
        //+ Revision By LBG - 23.01.30 : 백이사님 요청으로 메뉴 변경 (Form -> Menustrip)
        //NONE            = -1,
        //Alarm_Clear     = 0,
        //Work_Continuous = 1,  // from Current Step, Added by ghbaik
        //Work_NextStep   = 2,  // from Next Step        
        //Work_Stop       = 3
        None            = -1,
        WorkStart       = 0,
        WorkStop        = 1,
        WorkStop_Now    = 2,
        WorkStop_Step   = 3,
        WorkStop_Cycle  = 4,
        WorkReserve     = 5,
        WorkPause       = 6,
        ContinueStart   = 7,
        NextStep        = 8,
        Initialize      = 9,
        AlarmClear      = 10,
        ScheduleView    = 11,
        ResultView      = 12,
        GraphView       = 13
        //-
    }
    //-
}