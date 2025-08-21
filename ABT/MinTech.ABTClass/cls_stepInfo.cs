using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.InteropServices;
using System.ComponentModel;
using ABT;

namespace MinTech.ABTClass
{
    public class cls_stepInfo
    {
        // -----------------------------------
        // 일시정지 확인용
        // 일시정지때는, 로깅도 불필요.
        // 정지시 로깅에 '일시정지 Pause' 표시
        // -----------------------------------
        public bool isTempPaused = false;

        // ---------------------------
        // 
        // ---------------------------
        public short m_curCycle = 1;  // 현재 Cycle 번호 (1~n)
        public short m_totCycle = 1;  // 전체 Cycle 갯수 (n개)

        private const int OK = 0;
        private const int NG = -1;
        private const int DISABLED = -1;

        // -----------------------------------------------------------------------------------------------------------
        // 
        // -----------------------------------------------------------------------------------------------------------
        public enum CurrentRange
        {
            [Description("Auto")]
            NotAssigned = -1,
            [Description("2 A")]
            I2A = 0,
            [Description("400 mA")]
            I400mA = 1,
            [Description("200 mA")]
            I200mA = 2,
            [Description("40 mA")]
            I40mA = 3,
            [Description("20 mA")]
            I20mA = 4,
            [Description("4 mA")]
            I4mA = 5,
            [Description("2 mA")]
            I2mA = 6,
            [Description("400 uA")]
            I400uA = 7,
        }

        // -----------------------------------------------------------------------------------------------------------
        // 
        // -----------------------------------------------------------------------------------------------------------
        public enum enumStepType
        {
            STANDBY = 0,    
            STANDBY_wALARM, 

            CYCLE_START, CYCLE_END,
            Wait_Rest, Rest,
            Wait_OCV, OCV, // ghbaik
            Wait_Charge, Charge,
            Wait_Discharge, Discharge,
            // ghbaik
            Wait_Pattern, Pattern,
            //PTRN_REST,
            //UDDS_CHARGE, UDDS_DISCHARGE,
            Wait_MBT, MBT, 
            Wait_MCZ, MCZ, 
            Wait_InsulTest, InsulationTest,

            Wait_Pause, Pause,
            Wait_Ready, Ready,

            WORK_END,
            WORK_END_wALARM
        };
        public enum enumStepMode
        {
            STANDBY = 0,
            REST,
            CC, CV, CCCV, CP, CR, CPCV_CP, CPCV_CV,
            OCV, // ghbaik
            //PTRN_Rest, PTRN_CC, 
            MBT_Single, MBT_Spectrum,
            MFZ_Single, MFZ_Spectrum,
            InsulationTest,
            READY,  // ghccc
            PTRN_START // ghbaik
        };

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        public enum enumSelection {  Notdefined = -1, Sele_E_Ah = 0, Sele_Q_Wh = 1 };

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        public enum enumMoving { NextStep = 0, MoveToDesignatedStep = 1 };

        // -----------------------------------------------------------------------------------------------------------
        // Notdefined : 초기상태임. 모든 step은 하나 이상의 Cut Off 조건을 가져야 하고, Notdefined는 될수 없음.
        // RepeatCount = ACIR, 절연저항등 측정 횟수 (0-해당 스텝 Activate되어 있는 동안, count > 0 : count만큼) 
        // -----------------------------------------------------------------------------------------------------------
        //public enum enumCutoffType { NotDefined, V, I, Q, E, P, dV, Time, Percent_Q, Percent_E, CV_time, RepeatCount};

        // -----------------------------------------------------------------------------------------------------------
        //
        // -----------------------------------------------------------------------------------------------------------
        public struct struSafety
        {
            public bool safety_volt_enable;
            public float safety_volt_l;
            public float safety_volt_h;

            public bool safety_curr_enable;
            public float safety_curr_l;
            public float safety_curr_h;

            public bool safety_capa_enable;
            public float safety_capa_l;
            public float safety_capa_h;

            public bool safety_temp_enable;
            public float safety_temp_l;
            public float safety_temp_h;

            //+ Revision by LBG - 230410 : Chamber & Chiller 안전 조건 추가
            //public bool safety_temp_enable;
            //public float safety_temp_l;
            //public float safety_temp_h;

            public bool safety_Chamber_enable;
            public float safety_Chamber_l;
            public float safety_Chamber_h;

            public bool safety_Chiller_enable;
            public float safety_Chiller_l;
            public float safety_Chiller_h;
            //-

            public List<AUX_Volt_Recipe> lstAUXVolt;
            public List<AUX_Temp_Recipe> lstAUXTemp;

            //public bool safety_DAQvolt_enable;
            //public float safety_DAQvolt_l;
            //public float safety_DAQvolt_h;

            //public bool safety_DAQtemp_enable;
            //public float safety_DAQtemp_l;
            //public float safety_DAQtemp_h;

            public bool safety_DAUvolt_enable;
            public float safety_DAUvolt_l;
            public float safety_DAUvolt_h;

            public bool safety_DAUtemp_enable;
            public float safety_DAUtemp_l;
            public float safety_DAUtemp_h;

            public bool safety_BMSvolt_enable;
            public float safety_BMSvolt_l;
            public float safety_BMSvolt_h;

            public bool safety_BMStempt_enable;
            public float safety_BMStemp_l;
            public float safety_BMStemp_h;

            public bool safety_tVOC_enable;
            public float safety_tVOC_l;
            public float safety_tVOC_h;

            public void Reset()
            {
                safety_volt_enable = false;
                safety_volt_l = 0;
                safety_volt_h = 0;

                safety_curr_enable = false;
                safety_curr_l = 0;
                safety_curr_h = 0;

                //+ Revision by LBG - 230410 : Chamber & Chiller 안전 조건 추가
                //safety_temp_enable = false;
                //safety_temp_l = 0;
                //safety_temp_h = 0;

                safety_Chamber_enable = false;
                safety_Chamber_l = 0;
                safety_Chamber_h = 0;

                safety_Chiller_enable = false;
                safety_Chiller_l = 0;
                safety_Chiller_h = 0;
                //-

                lstAUXVolt = new List<AUX_Volt_Recipe>();
                lstAUXTemp = new List<AUX_Temp_Recipe>();

                //safety_DAQvolt_enable = false;
                //safety_DAQvolt_l = 0;
                //safety_DAQvolt_h = 0;

                //safety_DAQtemp_enable = false;
                //safety_DAQtemp_l = 0;
                //safety_DAQtemp_h = 0;

                safety_DAUvolt_enable = false;
                safety_DAUvolt_l = 0;
                safety_DAUvolt_h = 0;

                safety_DAUtemp_enable = false;
                safety_DAUtemp_l = 0;
                safety_DAUtemp_h = 0;

                safety_BMSvolt_enable = false;
                safety_BMSvolt_l = 0;
                safety_BMSvolt_h = 0;

                safety_BMStempt_enable = false;
                safety_BMStemp_l = 0;
                safety_BMStemp_h = 0;

                safety_tVOC_enable = false;
                safety_tVOC_l = -1;
                safety_tVOC_h = 0;
        }
        }

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        [StructLayout(LayoutKind.Explicit)]
        public struct unionOperationCond
        {
            // ---------------------------------
            // Just Number
            // ---------------------------------
            [FieldOffset(0)]
            public int mValue;

            // ---------------------------------
            // CC, CV, CCCV, CPCV
            // ---------------------------------
            [FieldOffset(0)]
            public float fltVolt;
            [FieldOffset(4)]
            public float fltCurrent;


            // ---------------------------------
            // CP, CR
            // ---------------------------------
            [FieldOffset(0)]
            public float fltValue;
            [FieldOffset(4)]
            public float fltCPValue;  // for CPCV

            // ---------------------------------
            // UDDS
            // ---------------------------------
            //[FieldOffset(0)]
            //public string strPath;

            // ---------------------------------
            // MXZ
            //- Test Current (0.4A, 0.2A, 0.04A, 0.02A)
            //- Density(3, 6)
            //- Delay Time(2, 4, 6, 8, 10, 12, 14, 16, 18 sec)
            //- Range / Single(4kHz~1Hz, 4kHz ~0.1Hz, single)
            // ---------------------------------
            [FieldOffset(8)]
            public float mczTestCurrent;
            [FieldOffset(12)]
            public int mczDensity;
            [FieldOffset(16)]
            public int mczDelayTime;
            [FieldOffset(20)]
            public int mczMeasurementType;  // 1-range, 0-single
            [FieldOffset(24)]
            public float mczFreq;           // single 측정시 주파수


            // ---------------------------------
            // MBT
            //  - Density
            //  - I-Range(2A, 0.4A, 0.2A, 0.04A, 0.02A, 0.004A, 0.002A, 400㎂)
            //  - Skip Cycle(0~15 Sec)
            //  - Delay Time
            //  - 주파수 자동 생성(시작~종료 주파수)
            // ---------------------------------
            [FieldOffset(8)]
            public int mbtDensity;
            [FieldOffset(12)]
            public CurrentRange mbtIRange;
            [FieldOffset(16)]
            public int mbtSkipCycle;
            [FieldOffset(20)]
            public int mbtDelayTime;
            [FieldOffset(24)]
            public float mbtFreqStart; 
            [FieldOffset(28)]
            public float mbtFreqEnd;
            [FieldOffset(32)]
            public int mbtFreqCount;

            // ---------------------------------
            // 절연저항기
            // ---------------------------------
            [FieldOffset(8)]
            public float insulT_volt;
            [FieldOffset(12)]
            public int insulT_Time;
            [FieldOffset(16)]
            public int insulT_StartDelay;  // second
            [FieldOffset(20)]
            public int insulT_RepeatCondition;


            public void Reset(int freqcount = 1)
            {
                //strPath = "";

                fltVolt = 0;
                fltCurrent = 0;

                fltValue = 0;

                mbtDensity = 0;
                mbtIRange = CurrentRange.I400mA;
                mbtSkipCycle = 0;
                mbtDelayTime = 0;

                mbtFreqStart = 4000.0f;
                mbtFreqEnd = 0.1f;
                mbtFreqCount = 29;
            }



        };

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        public struct struCutOff
        {
            // { NotDefined, V, I, Q, E, P, dV, Time, Percent_Q, Percent_E, CV_time, RepeatCount};
            //[FieldOffset(0)]
            //public float fltCond;
            //[FieldOffset(0)]
            //public DateTime dtCond;

            //[FieldOffset(0)]
            //public enumSelection selType;
            //[FieldOffset(4)]
            //public int selStepNo;
            //[FieldOffset(8)]
            //public float selPercent;

            public bool CutOff_V_Enabled;  // ghbaik
            public float CutOff_V_Upper;
            public float CutOff_V_Lower;
            public int CutOff_V_StepNo;


            public bool CutOff_I_Enabled;  // ghbaik
            public float CutOff_I;
            public int CutOff_I_StepNo;

            public bool CutOff_Q_Enabled;  // ghbaik
            public float CutOff_Q;
            public int CutOff_Q_StepNo;

            public bool CutOff_E_Enabled;  // ghbaik
            public float CutOff_E;
            public int CutOff_E_StepNo;

            public bool CutOff_P_Enabled;  // ghbaik
            public float CutOff_P;
            public int CutOff_P_StepNo;

            public bool CutOff_dV_Enabled;  // ghbaik
            public float CutOff_dV;
            public int CutOff_dV_StepNo;

            public bool CutOff_Time_Enabled;  // ghbaik
            public int CutOff_Time;
            public int CutOff_Time_StepNo;

            public bool CutOff_Percent_Q_Enabled;  // ghbaik
            public int CutOff_Percent_Q_RefStep;
            public float CutOff_Percent_Q;
            public float CutOff_Q_Value;
            public int CutOff_Percent_Q_StepNo;

            public bool CutOff_Percent_E_Enabled;  // ghbaik
            public int CutOff_Percent_E_RefStep;
            public float CutOff_Percent_E;
            public float CutOff_E_Value;
            public int CutOff_Percent_E_StepNo;

            public bool CutOff_CV_Time_Enabled;  // ghbaik
            public int CutOff_CV_Time;
            public int CutOff_CV_Time_StepNo;

            public int CutOff_RepeatCount;
            public int CutOff_RepeatCount_StepNo;

            public void Reset()
            {
                CutOff_V_Enabled = false;  // ghbaik
                CutOff_V_Upper = 0;
                CutOff_V_Lower = 0;
                CutOff_V_StepNo = 0;  // enumMoving.NextStep;

                CutOff_I_Enabled = false;  // ghbaik
                CutOff_I = 0;
                CutOff_I_StepNo = 0; // enumMoving.NextStep;

                CutOff_Q_Enabled = false;  // ghbaik
                CutOff_Q = 0;
                CutOff_Q_StepNo = 0; // enumMoving.NextStep;

                CutOff_E_Enabled = false;  // ghbaik
                CutOff_E = 0;
                CutOff_E_StepNo = 0; // enumMoving.NextStep;

                CutOff_P_Enabled = false;  // ghbaik
                CutOff_P = 0;
                CutOff_P_StepNo = 0; // enumMoving.NextStep;

                CutOff_dV_Enabled = false;  // ghbaik
                CutOff_dV = 0;
                CutOff_dV_StepNo = 0; // enumMoving.NextStep;

                CutOff_Time_Enabled = false;  // ghbaik
                CutOff_Time = 0;
                CutOff_Time_StepNo = 0; // enumMoving.NextStep;

                CutOff_Percent_Q_Enabled = false;  // ghbaik
                CutOff_Percent_Q_RefStep = 0;  // disable
                CutOff_Percent_Q = 0;
                CutOff_Q_Value = 0;
                CutOff_Percent_Q_StepNo = 0;

                CutOff_Percent_E_Enabled = false;  // ghbaik
                CutOff_Percent_E_RefStep = 0;  // disable
                CutOff_Percent_E = 0;
                CutOff_E_Value = 0;
                CutOff_Percent_E_StepNo = 0; // enumMoving.NextStep;

                CutOff_CV_Time_Enabled = false;  // ghbaik
                CutOff_CV_Time = 0;
                CutOff_CV_Time_StepNo = 0; // enumMoving.NextStep;

                CutOff_RepeatCount = 0;
                CutOff_RepeatCount_StepNo = 0;
            }
        }

        // --
        // ghbbb
        // --
        public struct struWriteCond
        {
            public int wCond_Time;
            public int wCond_Volt;
            public int wCond_Curr;
            public int wCond_Temp;

            public void Reset()
            {
                wCond_Time = 1000;
                wCond_Volt = 0;
                wCond_Curr = 0;
                wCond_Temp = 0;
            }
        }

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        public enum StepSTatus { NOT_STARTED = -2, ERROR_ON_RUNNING = -1, STANDBY = 0, COMPLETED = 2, RUNNING = 3, PATTERN = 4};  // value > 0 --> running
        public enum StepACIA { NOT_APPLIED = -1, MBT_ON, MBT_ON_W_CYCLER, MBT_ING, MBT_OFF, MXZ_ON, MXZ_ON_W_CYCLER, MXZ_ING, MXZ_OFF };

        public struct struStep
        {
            public int No;

            // -------------------------
            // 
            // -------------------------
            public StepSTatus status;    
            public StepACIA acia_status;

            // -------------------------
            // 시간 관리를 통일하기 위해 여기는 삭제
            // -------------------------
            //public DateTime starttime;
            //public DateTime endtime;
            //public DateTime steptime;   // ghccc
            //public TimeSpan spentime;   // ghccc

            // -------------------------
            // 
            // -------------------------
            public enumStepType steptype;
            public enumStepMode stepmode;
            public unionOperationCond operaCondition;
            public struCutOff cutoffCondition;
            public struWriteCond wIntv;
            public string strPath;  // for UDDS

            // ghbaik
            //public bool processed_0A_rest;

            public double Limit_Q;  // 용량 상한 (설정값, Step별, 0일 경우 사용안함), ghccc

            public double cmmu_Qh;  // 실행 기간동안 누적 Q
            public double cmmu_Wh;  // W

            // ---------------------------------------
            // ghmmm
            // ---------------------------------------
            // Chamber
            public bool Chamber_Enable;
            //public enum CHAMBERCHILLER { NOT_USE = -1, ENABLE, NOT_CONNECTED, RUN, STOP };
            //public CHAMBERCHILLER Chamber_Status;
            public bool Chamber_MaintainUse_buff;  // 온도만족해야 스텝종료
            public bool Chamber_MaintainUse;  // 온도만족해야 스텝종료
            public float Chamber_SP;  // 설정값
            public float Chamber_PV;  // 측정값

            public bool PowerSupply_Enable;
            public int PowerSupply_V;

            // Chiller
            public bool Chiller_Enable;
            //public CHAMBERCHILLER Chiller_Status;
            public float Chiller_SP;       // 설정값(충방전기 온도임, 냉각수 온도 아님)
            public float Chiller_SP_Flow;  // 설정값-유량

            //public float Chiller_SV_OFF;  // 설정값(충방전기 온도임, 냉각수 온도 아님)
            //public float Chiller_SV_OFF_Flow;  // 설정값-유량

            public float Chiller_PV;  // 측정값(충방전기 온도임, 냉각수 온도 아님)
            public float Chiller_PV_Flow;  // 측정값-유량

            public float Chiller_ON_SP; // 냉각수 ON 배터리온도
            public float Chiller_OFF_SP; // 냉각수 OFF 배터리 온도

            public BALANCING_RESISTER_TYPE AUX_Balancing_Volt_R_Type;       // 단위 : Ω
            public float AUX_Balancing_Volt_Lower;          // 단위 : V
            public float AUX_Balancing_Volt_Upper;          // 단위 : V
            public float AUX_Balancing_Volt_Dev_Start;      // 단위 : mV
            public float AUX_Balancing_Volt_Dev_End;        // 단위 : mV

            // ghbaik
            public List<AUX_Volt_Recipe> lstAUXVolt;
            public List<AUX_Temp_Recipe> lstAUXTemp;

            // ghbaik
            public bool BMS_V_Use;
            public BMS_Work_Info BMS_Work_Info_V;
            public bool BMS_P_Use;
            public BMS_Work_Info BMS_Work_Info_P;
            public bool BMS_C_Use;
            public BMS_Work_Info BMS_Work_Info_C;

            public bool AUX_V_Use;
            public AUX_Work_Info AUX_Work_Info_V;

            public void Reset(int cutoff_cond_count = 0)
            {
                No = 0;

                status = StepSTatus.STANDBY;
                //sub_status = StepSTatus.STANDBY;
                acia_status = StepACIA.NOT_APPLIED;

                //starttime = DateTime.Now;
                //endtime = DateTime.Now;
                //steptime = DateTime.Now;
                //spentime = new TimeSpan(0, 0, 0, 0, 0);

                steptype = enumStepType.STANDBY;
                stepmode = enumStepMode.STANDBY;

                operaCondition = new unionOperationCond();
                operaCondition.Reset();

                cutoffCondition = new struCutOff();
                cutoffCondition.Reset();

                wIntv.Reset();
                //wIntv = 1000;

                strPath = "";

                // ghbaik
                //processed_0A_rest = false;

                Limit_Q = 0;

                cmmu_Qh = 0;
                cmmu_Wh = 0;

                Chamber_Enable = false;
                //Chamber_Status = CHAMBERCHILLER.NOT_USE;
                Chamber_MaintainUse_buff = false;
                Chamber_MaintainUse = false;
                Chamber_SP = 0;  // 설정값
                Chamber_PV = 0;  // 측정값

                PowerSupply_Enable = false;
                PowerSupply_V = 0;

                // Chiller
                Chiller_Enable = false;
                //Chiller_Status = CHAMBERCHILLER.NOT_USE;
                Chiller_SP = 0;       // 설정값(충방전기 온도임, 냉각수 온도 아님)
                Chiller_SP_Flow = 0;  // 설정값-유량

                //Chiller_SV_OFF = 0;  // 설정값(충방전기 온도임, 냉각수 온도 아님)
                //Chiller_SV_OFF_Flow = 0;  // 설정값-유량

                Chiller_PV = 0;  // 측정값(충방전기 온도임, 냉각수 온도 아님)
                Chiller_PV_Flow = 0;  // 측정값-유량

                Chiller_ON_SP = 0;
                Chiller_OFF_SP = 0;

                lstAUXVolt = new List<AUX_Volt_Recipe>();
                lstAUXVolt.Clear();

                lstAUXTemp = new List<AUX_Temp_Recipe>();
                lstAUXTemp.Clear();

                // -
                // ghbaik
                // -
                BMS_V_Use = false;
                BMS_Work_Info_V = new BMS_Work_Info();
                BMS_Work_Info_V.Reset();

                BMS_P_Use = false;
                BMS_Work_Info_P = new BMS_Work_Info();
                BMS_Work_Info_P.Reset();

                BMS_C_Use = false;
                BMS_Work_Info_C = new BMS_Work_Info();
                BMS_Work_Info_C.Reset();

                AUX_V_Use = false;
                AUX_Work_Info_V = new AUX_Work_Info();
                AUX_Work_Info_V.Reset();
            }
        }

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        public int ch = 0;  // base 0-ch1, 1-ch2, ..
        
        // --------------------------------------
        // StepInfo List
        // --------------------------------------
        // struStep m_step = new struStep();

        public struSafety m_safety = new struSafety();
        public List<struStep> m_steplist = new List<struStep>();
        public int m_currentStepNo = -1; // base 0, (when display add +1)


        public DateTime TestStartTime = DateTime.Now;
        public DateTime TestReStartTime = DateTime.Now;
        public TimeSpan OGTime_Total_4log = new TimeSpan(0, 0, 0, 0, 0);
        public TimeSpan OGTime_Total_Final = new TimeSpan(0, 0, 0, 0, 0);
        public TimeSpan OGTime_Total = new TimeSpan(0, 0, 0, 0, 0);  
        public DateTime TestEndTime = DateTime.Now;

        public float LastInitVoltage = 0;

        // --------------------------------------
        // StepInfo List
        // --------------------------------------
        public float[] freqList = new float[1] { 1000.0f };

        // --------------------------------------------
        // START를 만나면 CycleIndex 하나씩 증가
        // CycleCount 는 START-END 쌍에서만 증가
        // END를 만나 빠져나올때 CycleIndex 감소
        // LOOP에서 START로 다시 갈때는 CycleIndex 증가
        // --------------------------------------------
        public short[] m_cyccount = new short[10]; // 10중 loop가 최대임.
        public short m_cycidx = 0;
        public bool m_islooping = false;  // looping 반복 - true, looping 끝 - false


        Mainframe m_MainFrame;

        public cls_stepInfo(Mainframe n_MainFrame)
        {
            m_MainFrame = n_MainFrame;
        }

        public cls_stepInfo(Mainframe n_MainFrame, int mch)
        {
            m_MainFrame = n_MainFrame;
            ch = mch;
        }

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        public void ResetCycCount()
        {
            m_cycidx = -1;
            for (int i = 0; i < 10; i++) m_cyccount[i] = 0;
        }

        // ----------------------------
        //
        // ----------------------------
        public void START_CYCLE()
        {
            if (m_cycidx < 9) m_cycidx++;  // 10개가 MAX 루프
            m_cyccount[m_cycidx] = 1;
        }

        // ----------------------------
        //
        // ----------------------------
        public void END_CYCLE()
        {
            if (m_cycidx > 0)
            {
                m_cyccount[m_cycidx]++;
                if (!m_islooping)
                {
                    m_cycidx--;
                }
                m_islooping = false;
            }
        }

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        //public void Initialize()
        //{
        //    ch = 0;
        //    m_step.Reset();

        //    if (m_steplist != null) m_steplist.Clear();

        //    m_safety.Reset();
        //    m_currentStepNo = -1;
        //}

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        //public void Initialize(int step_count)
        //{
        //    m_ch = 0;
        //    //m_step.Reset();
        //    if (m_steplist != null) m_steplist.Clear();
        //    for (int i = 0; i < step_count; i++)
        //    {
        //        m_steplist.Add(m_step);
        //    }
        //}

        // -----------------------------------------------------------------------------------------------------------
        //  
        // -----------------------------------------------------------------------------------------------------------
        public int GetStepCount()
        {
            if (m_steplist == null) return 0;
            return m_steplist.Count();
        }

        // -----------------------------------------------------------------------------------------------------------
        // idx : 0 ~ step count-1
        // -----------------------------------------------------------------------------------------------------------
        public struStep FetchOneStep(int idx)
        {
            if (idx >= m_steplist.Count)
            {
                struStep nullstep = new struStep();
                nullstep.Reset();

                return nullstep;
            }
            return m_steplist[idx];
        }


        // -----------------------------------------------------------------------------------------------------------
        // idx : 0 ~ step count-1
        // No  : idx + 1
        // -----------------------------------------------------------------------------------------------------------
        public int AddStepInfo(enumStepType steptype, unionOperationCond arguCond, struCutOff arguCutoff, string uddspath = "")
        {
            int ret = NG;
            int idx = 1;
            if (m_steplist != null) idx = m_steplist.Count;

            try
            {
                struStep mstif = new struStep();

                mstif.No = idx + 1;
                mstif.steptype = steptype;

                mstif.operaCondition = arguCond;
                mstif.cutoffCondition = arguCutoff;
                mstif.strPath = uddspath;
                m_steplist.Add(mstif);
                ret = OK;
            }
            catch { }
            return ret;

        }

        // -----------------------------------------------------------------------------------------------------------
        // 
        // -----------------------------------------------------------------------------------------------------------
        public int UpdateStepInfo(int idx, enumStepType steptype, unionOperationCond arguCond, struCutOff arguCutoff, string uddspath = "")
        {
            int ret = NG;

            if (m_steplist == null) return ret;
            if (m_steplist.Count < 1) return ret;
            if (m_steplist.Count >= idx) return ret;

            try
            {
                struStep mstif = m_steplist[idx];

                mstif.No = idx + 1;
                mstif.steptype = steptype;

                mstif.operaCondition = arguCond;
                mstif.cutoffCondition = arguCutoff;

                if (uddspath.Length > 0) mstif.strPath = uddspath;

                m_steplist[idx] = mstif;
                ret = OK;
            }
            catch { }
            return ret;
        }

        // -----------------------------------------------------------------------------------------------------------
        // 
        // -----------------------------------------------------------------------------------------------------------
        public int RemoveStepInfo(int idx)
        {
            int ret = NG;

            if (m_steplist == null) return ret;
            if (m_steplist.Count < 1) return ret;
            if (m_steplist.Count >= idx) return ret;

            try
            {
                m_steplist.RemoveAt(idx);
                ret = OK;
            }
            catch { }
            return ret;
        }


        public ABTClass.cls_stepInfo.CurrentRange GetCurrentRange(double dparav)
        {
            ABTClass.cls_stepInfo.CurrentRange crang = CurrentRange.I400mA;

            switch (dparav)
            {
                case 2: crang = CurrentRange.I2A; break;
                case 0.4: crang = CurrentRange.I400mA; break;
                case 0.2: crang = CurrentRange.I200mA; break;
                case 0.04: crang = CurrentRange.I40mA; break;
                case 0.02: crang = CurrentRange.I20mA; break;
                case 0.004: crang = CurrentRange.I4mA; break;
                case 0.002: crang = CurrentRange.I2mA; break;
                default:
                  crang = CurrentRange.I200mA; break;
            }

            return (crang);
        }

        // -----------------------------------------------------------------------------------------------------------
        // idx : 0 ~ step count-1
        // No  : idx + 1
        // ----------------------------------------
        // 0  : OK
        // -1 : NG
        // ----------------------------------------
        // XML에서 읽어서 처리
        // -----------------------------------------------------------------------------------------------------------
        public int BuildStepCondition(string m_xmlpath)
        {
            // --------------------------------------------------
            // File 없으면 return NG
            // --------------------------------------------------
            if (!File.Exists(m_xmlpath))
            {
                return NG;
            }

            clsRecipeData n_RecipeData = new clsRecipeData(m_MainFrame, m_xmlpath);

            if (n_RecipeData.Step_List == null)
            {
                return NG;
            }


            // ------------------------------------------------
            // Safety Condition
            // ------------------------------------------------
            m_safety.Reset();
            m_safety.safety_volt_enable = n_RecipeData.Volt_Use;
            m_safety.safety_volt_l = n_RecipeData.Volt_Min;
            m_safety.safety_volt_h = n_RecipeData.Volt_Max;

            m_safety.safety_curr_enable = n_RecipeData.Curr_Use;
            m_safety.safety_curr_l = n_RecipeData.Curr_Min;
            m_safety.safety_curr_h = n_RecipeData.Curr_Max;

            m_safety.safety_capa_enable = n_RecipeData.Capa_Use;
            m_safety.safety_capa_l = n_RecipeData.Capa_Min;
            m_safety.safety_capa_h = n_RecipeData.Capa_Max;

            m_safety.safety_temp_enable = n_RecipeData.Temp_Use;
            m_safety.safety_temp_l = n_RecipeData.Temp_Min;
            m_safety.safety_temp_h = n_RecipeData.Temp_Max;

            //+ Revision by LBG - 230410 : Chamber & Chiller 안전 조건 추가
            //m_safety.safety_temp_enable = n_RecipeData.Temp_Use;
            //m_safety.safety_temp_l = n_RecipeData.Temp_Min;
            //m_safety.safety_temp_h = n_RecipeData.Temp_Max;

            m_safety.safety_Chamber_enable = n_RecipeData.Chamber_Use;
            m_safety.safety_Chamber_l = n_RecipeData.Chamber_Min;
            m_safety.safety_Chamber_h = n_RecipeData.Chamber_Max;

            m_safety.safety_Chiller_enable = n_RecipeData.Chiller_Use;
            m_safety.safety_Chiller_l = n_RecipeData.Chiller_Min;
            m_safety.safety_Chiller_h = n_RecipeData.Chiller_Max;
            //-

            #region Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
            //+ Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
            //m_safety.safety_DAUvolt_enable = n_RecipeData.DaqV_Use;
            //m_safety.safety_DAUvolt_l = n_RecipeData.DaqV_Min;
            //m_safety.safety_DAUvolt_h = n_RecipeData.DaqV_Max;

            //m_safety.safety_DAUtemp_enable = n_RecipeData.DaqT_Use;
            //m_safety.safety_DAUtemp_l = n_RecipeData.DaqT_Min;
            //m_safety.safety_DAUtemp_h = n_RecipeData.DaqT_Max;
            //-
            #endregion


            //n_Item.Checked = n_RecipeData.BMSs_Use;
            //n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.BMSs_Min.ToString("0");
            //n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.BMSs_Max.ToString("0");

            //n_Item.Checked = n_RecipeData.BMSv_Use;
            //n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.BMSv_Min.ToString("0.000");
            //n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.BMSv_Max.ToString("0.000");

            //n_Item.Checked = n_RecipeData.BMSt_Use;
            //n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.BMSt_Min.ToString("0.0");
            //n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.BMSt_Max.ToString("0.0");


            // ------------------------------------------------
            // 
            // ------------------------------------------------
            //enumStepType steptype = new enumStepType();
            struStep mstif = new struStep();
            Step_Info n_StepInfo = new Step_Info();

            if (n_RecipeData.Step_List.Count > 0)
            {
                m_steplist.Clear();
                for (int i = 0; i < n_RecipeData.Step_List.Count; i++)
                {
                    n_StepInfo = n_RecipeData.Step_List[i];
                    mstif.Reset();

                    //+ 1. Step 번호
                    mstif.No = n_StepInfo.Step_No;
                    //-

                    //+ 2. Step Type
                    mstif.steptype = enumStepType.STANDBY;
                    mstif.stepmode = enumStepMode.STANDBY;

                    switch (n_StepInfo.Step_Type)
                    {
                        case STEP_TYPE.CYCLE_START:
                            mstif.steptype = enumStepType.CYCLE_START;
                            break;

                        case STEP_TYPE.CYCLE_END:
                            mstif.steptype = enumStepType.CYCLE_END;
                            mstif.operaCondition.mValue = n_StepInfo.Cycle_Cnt;  // repeat count
                            break;

                        case STEP_TYPE.CHARGE:
                            mstif.steptype = enumStepType.Charge;
                            //+ 3. Step Mode + 4. 공정 조건                    
                            switch ((STEP_MODE)n_StepInfo.Step_Mode)
                            {
                                case STEP_MODE.CCCV:
                                    mstif.stepmode = enumStepMode.CCCV;
                                    mstif.operaCondition.fltCurrent = n_StepInfo.Work_CC;
                                    mstif.operaCondition.fltVolt = n_StepInfo.Work_CV;
                                    break;
                                case STEP_MODE.CC:
                                    mstif.stepmode = enumStepMode.CC;
                                    mstif.operaCondition.fltCurrent = n_StepInfo.Work_CC;
                                    break;
                                case STEP_MODE.CP:
                                    mstif.stepmode = enumStepMode.CP;
                                    mstif.operaCondition.fltValue = n_StepInfo.Work_CP;
                                    break;
                                case STEP_MODE.CR:
                                    mstif.stepmode = enumStepMode.CR;
                                    mstif.operaCondition.fltValue = n_StepInfo.Work_CR;
                                    break;
                                case STEP_MODE.CV:
                                    mstif.stepmode = enumStepMode.CV;
                                    //mstif.operaCondition.fltCurrent = n_StepInfo.Work_CC;  // ghbaik
                                    mstif.operaCondition.fltVolt = n_StepInfo.Work_CV;
                                    break;

                                case STEP_MODE.CPCV:
                                    mstif.stepmode = enumStepMode.CPCV_CP;
                                    mstif.operaCondition.fltCurrent = n_StepInfo.Work_CP;
                                    mstif.operaCondition.fltVolt = n_StepInfo.Work_CV;
                                    break;
                            }
                            break;
                        case STEP_TYPE.DISCHARGE:
                            mstif.steptype = enumStepType.Discharge;
                            //+ 3. Step Mode + 4. 공정 조건                    
                            switch ((STEP_MODE)n_StepInfo.Step_Mode)
                            {
                                case STEP_MODE.CCCV:
                                    mstif.stepmode = enumStepMode.CCCV;
                                    mstif.operaCondition.fltCurrent = n_StepInfo.Work_CC;
                                    mstif.operaCondition.fltVolt = n_StepInfo.Work_CV;
                                    break;
                                case STEP_MODE.CC:
                                    mstif.stepmode = enumStepMode.CC;
                                    mstif.operaCondition.fltCurrent = n_StepInfo.Work_CC;
                                    break;
                                case STEP_MODE.CP:
                                    mstif.stepmode = enumStepMode.CP;
                                    mstif.operaCondition.fltValue = n_StepInfo.Work_CP;
                                    break;
                                case STEP_MODE.CR:
                                    mstif.stepmode = enumStepMode.CR;
                                    mstif.operaCondition.fltValue = n_StepInfo.Work_CR;
                                    break;
                                case STEP_MODE.CV:
                                    mstif.stepmode = enumStepMode.CV;
                                    //mstif.operaCondition.fltCurrent = n_StepInfo.Work_CC;  // ghbaik
                                    mstif.operaCondition.fltVolt = n_StepInfo.Work_CV;
                                    break;

                                case STEP_MODE.CPCV:
                                    mstif.stepmode = enumStepMode.CPCV_CP;
                                    mstif.operaCondition.fltCurrent = n_StepInfo.Work_CP;
                                    mstif.operaCondition.fltVolt = n_StepInfo.Work_CV;
                                    break;
                            }
                            break;
                        case STEP_TYPE.REST:
                            mstif.steptype = enumStepType.Rest;
                            mstif.stepmode = enumStepMode.REST;
                            break;
                        case STEP_TYPE.ACIA:
                            //mstif.steptype = enumStepType.MBT;
                            //mstif.operaCondition.
                            break;
                        case STEP_TYPE.INSULATE:
                            mstif.steptype = enumStepType.InsulationTest;
                            break;

                            // ghbaik
                        case STEP_TYPE.PATTERN:
                            mstif.steptype = enumStepType.Pattern;
                            mstif.strPath = n_StepInfo.Work_Pattern;
                            break;

                            // ghbaik
                        case STEP_TYPE.OCV:
                            mstif.steptype = enumStepType.OCV;
                            mstif.stepmode = enumStepMode.OCV;
                            break;

                            // ghbaik
                        case STEP_TYPE.WORK_END:
                            mstif.steptype = enumStepType.WORK_END;
                            break;
                    }

                    if (n_StepInfo.Step_Type == STEP_TYPE.ACIA)
                    {
                        if (n_StepInfo.ACIA_Type == 0)   // MBT
                        {
                            if (n_StepInfo.MBT_Start_Signal > 0 && n_StepInfo.MBT_End_Signal > 0 && n_StepInfo.MBT_I_Range > 0 && n_StepInfo.MBT_Density > 0 && n_StepInfo.MBT_Delay > 0 && n_StepInfo.MBT_Skip_Cycle > 0)
                            {
                                mstif.operaCondition.mbtFreqStart = (float)n_StepInfo.MBT_Start_Signal; // 4000.0f;
                                mstif.operaCondition.mbtFreqEnd = (float)n_StepInfo.MBT_End_Signal; // 0.1f;

                                mstif.operaCondition.mbtDensity = n_StepInfo.MBT_Density; // 6;
                                mstif.operaCondition.mbtDelayTime = 12;
                                mstif.operaCondition.mbtIRange = GetCurrentRange(n_StepInfo.MBT_I_Range);
                                mstif.operaCondition.mbtSkipCycle = n_StepInfo.MBT_Skip_Cycle; // 2;

                                mstif.acia_status = StepACIA.MBT_ON;
                                mstif.steptype = enumStepType.MBT;
                            }
                            else
                            {
                                
                            }
                        }
                        else                            // MxZ
                        {
                            if (n_StepInfo.MxZ_Start_Delay >= 0 && n_StepInfo.MxZ_Current > 0 && n_StepInfo.MxZ_Density > 0 && n_StepInfo.MxZ_Delay >= 0 && (n_StepInfo.MxZ_Range_Signal >= 0 || n_StepInfo.MxZ_Single_Signal > 0) )
                            {
                                mstif.operaCondition.mczMeasurementType = n_StepInfo.MxZ_Range_Signal;
                                mstif.operaCondition.mczTestCurrent = (float)n_StepInfo.MxZ_Current;
                                mstif.operaCondition.mczDensity = n_StepInfo.MxZ_Density;
                                mstif.operaCondition.mczDelayTime = n_StepInfo.MxZ_Delay;

                                if (n_StepInfo.MxZ_Single_Signal > 0)
                                {
                                    mstif.operaCondition.mczFreq = (float)n_StepInfo.MxZ_Single_Signal;
                                }
                                else
                                {
                                    mstif.operaCondition.mczFreq = 1000.0f;
                                }
                                mstif.acia_status = StepACIA.MXZ_ON;
                                mstif.steptype = enumStepType.MCZ;
                            }
                            else
                            {

                            }
                        }
                    }
                    else
                    {

                        if (n_StepInfo.ACIA_Use)                            
                        {
                            if (n_StepInfo.ACIA_Type == 0)   // MBT
                            {
                                //mstif.operaCondition.mbtFreqStart = 4000.0f;
                                //mstif.operaCondition.mbtFreqEnd = 0.1f;

                                //mstif.operaCondition.mbtDensity = 6;
                                //mstif.operaCondition.mbtDelayTime = 12;
                                //mstif.operaCondition.mbtIRange = CurrentRange.I400mA;
                                //mstif.operaCondition.mbtSkipCycle = 2;

                                mstif.operaCondition.mbtFreqStart = (float)n_StepInfo.MBT_Start_Signal; // 4000.0f;
                                mstif.operaCondition.mbtFreqEnd = (float)n_StepInfo.MBT_End_Signal; // 0.1f;

                                mstif.operaCondition.mbtDensity = n_StepInfo.MBT_Density; // 6;
                                mstif.operaCondition.mbtDelayTime = 12;
                                mstif.operaCondition.mbtIRange = GetCurrentRange(n_StepInfo.MBT_I_Range);
                                mstif.operaCondition.mbtSkipCycle = n_StepInfo.MBT_Skip_Cycle; // 2;

                                mstif.acia_status = StepACIA.MBT_ON_W_CYCLER;
                            }
                            else
                            {
                                mstif.operaCondition.mczMeasurementType = n_StepInfo.MxZ_Range_Signal;
                                mstif.operaCondition.mczTestCurrent = (float)n_StepInfo.MxZ_Current;
                                mstif.operaCondition.mczDensity = n_StepInfo.MxZ_Density;
                                mstif.operaCondition.mczDelayTime = n_StepInfo.MxZ_Delay;

                                if (n_StepInfo.MxZ_Single_Signal > 0)
                                {
                                    mstif.operaCondition.mczFreq = (float)n_StepInfo.MxZ_Single_Signal;
                                }
                                else
                                {

                                    mstif.operaCondition.mczFreq = (float)n_StepInfo.MxZ_Single_Signal;
                                }
                                mstif.acia_status = StepACIA.MXZ_ON_W_CYCLER;
                            }


                        }
                    }
                    //-                

                    //+ 5. 종료 조건
                    //Cut_Volt
                    if (n_StepInfo.Cut_Volt_Use)
                    {
                        mstif.cutoffCondition.CutOff_V_Enabled = true;  // ghbaik
                        //mstif.cutoffCondition.CutOff_V = n_StepInfo.Cut_Volt;

                        //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
                        //mstif.cutoffCondition.CutOff_V = n_StepInfo.Cut_Volt_Upper * 1000.0f;  // ghbaik
                        if (n_StepInfo.Step_Type == STEP_TYPE.CHARGE)
                        {
                            mstif.cutoffCondition.CutOff_V_Upper = n_StepInfo.Cut_Volt_Upper; // * 1000.0f;  // ghbaik
                        }
                        else if (n_StepInfo.Step_Type == STEP_TYPE.DISCHARGE)
                        {
                            mstif.cutoffCondition.CutOff_V_Lower = n_StepInfo.Cut_Volt_Lower; // * 1000.0f;  // ghbaik
                        }
                        else if (n_StepInfo.Step_Type == STEP_TYPE.PATTERN)
                        {
                            //+ 현재 작업 Type이 Pattern일 경우 전압 Cut-Off 조건을 상한 하한 설정 사용하시면 됩니다.
                            mstif.cutoffCondition.CutOff_V_Upper = n_StepInfo.Cut_Volt_Upper; // * 1000.0f;  // ghbaik
                            mstif.cutoffCondition.CutOff_V_Lower = n_StepInfo.Cut_Volt_Lower; // * 1000.0f;  // ghbaik
                            //-
                        }
                        //-
                        mstif.cutoffCondition.CutOff_V_StepNo = n_StepInfo.Move_Step_Volt;  // ghbaik
                    }

                    //Cut_Curr
                    if (n_StepInfo.Cut_Curr_Use)
                    {
                        mstif.cutoffCondition.CutOff_I_Enabled = true;  // ghbaik
                        //mstif.cutoffCondition.CutOff_I = n_StepInfo.Cut_Curr;
                        mstif.cutoffCondition.CutOff_I = n_StepInfo.Cut_Curr; // * 1000.0f;  // ghbaik
                        mstif.cutoffCondition.CutOff_I_StepNo = n_StepInfo.Move_Step_Curr;  // ghbaik
                    }

                    //Cut_Time
                    if (n_StepInfo.Cut_Time_Use)
                    {
                        mstif.cutoffCondition.CutOff_Time_Enabled = true;  // ghbaik
                        mstif.cutoffCondition.CutOff_Time = n_StepInfo.Cut_Time * 1000;  // sec
                        mstif.cutoffCondition.CutOff_Time_StepNo = n_StepInfo.Move_Step_Time;  // ghbaik
                    }

                    //Cut_Capacity
                    if (n_StepInfo.Cut_Capacity_Use)
                    {
                        if (n_StepInfo.Cut_Capacity_Type == (int)CAPACITY_TYPE.CAPACITY)
                        {
                            mstif.cutoffCondition.CutOff_Q_Enabled = true;  // ghbaik
                            //mstif.cutoffCondition.CutOff_Q = n_StepInfo.Cut_Capacity;  // "(Ah)";
                            mstif.cutoffCondition.CutOff_Q = n_StepInfo.Cut_Capacity; // * 1000.0f;  // "(Ah)";
                            mstif.cutoffCondition.CutOff_Q_StepNo = n_StepInfo.Move_Step_Capa;  // ghbaik
                        }
                        else if (n_StepInfo.Cut_Capacity_Type == (int)CAPACITY_TYPE.ENERGY)
                        {
                            // -------------------------------
                            // 나중에 Wh도 지원할것.
                            // -------------------------------

                            mstif.cutoffCondition.CutOff_E_Enabled = true;  // ghbaik
                            //mstif.cutoffCondition.CutOff_E = n_StepInfo.Cut_Capacity;  //  "(Wh)";
                            mstif.cutoffCondition.CutOff_E = n_StepInfo.Cut_Capacity; // * 1000.0f;  //  "(Wh)";
                            mstif.cutoffCondition.CutOff_E_StepNo = n_StepInfo.Move_Step_Capa;  // ghbaik


                        }
                    }

                    //Cut_SOC_DOD
                    if (n_StepInfo.Cut_SOC_DOD_Use)
                    {
                        mstif.cutoffCondition.CutOff_Percent_Q_Enabled = true;  // ghbaik
                        mstif.cutoffCondition.CutOff_Percent_Q = n_StepInfo.Cut_Per_SOC_DOD;
                        mstif.cutoffCondition.CutOff_Percent_Q_RefStep = n_StepInfo.Cut_No_SOC_DOD;
                        mstif.cutoffCondition.CutOff_Percent_Q_StepNo = n_StepInfo.Move_Step_SOC_DOD;  // ghbaik

                        // -------------------------------
                        // 나중에 Wh도 지원할것.
                        // -------------------------------
                    }
                    //-

                    //+ 6. 기록 조건
                    // ------------------------------------------
                    // 10ms 단위로 기록 시간 조절 (10ms이하 절사)
                    // ------------------------------------------
                    if (n_StepInfo.Logging_Time_Use)
                    {
                        mstif.wIntv.wCond_Time = (n_StepInfo.Logging_Time / 10) * 10;  // ms
                    }
                    else
                    {
                        mstif.wIntv.wCond_Time = 1000; // 1 sec is default
                    }
                    ///mstif.wIntv.wCond_Time = (mstif.wIntv.wCond_Time / 10) * 10;


                    // ------------------
                    // ghbbb
                    // ------------------
                    if (n_StepInfo.Logging_Time_Volt_Use && n_StepInfo.Logging_Time_Volt >= 0.001)
                    {
                        mstif.wIntv.wCond_Volt = n_StepInfo.Logging_Time_Volt;  // mV
                    }
                    else { mstif.wIntv.wCond_Volt = 0; }

                    if (n_StepInfo.Logging_Time_Curr_Use && n_StepInfo.Logging_Time_Curr >= 0.001)
                    {
                        mstif.wIntv.wCond_Curr = n_StepInfo.Logging_Time_Curr;  // mV
                    }
                    else { mstif.wIntv.wCond_Curr = 0; }

                    if (n_StepInfo.Logging_Time_Temp_Use && n_StepInfo.Logging_Time_Temp >= 0.01)
                    {
                        mstif.wIntv.wCond_Temp = n_StepInfo.Logging_Time_Temp;  // mV
                    }
                    else { mstif.wIntv.wCond_Temp = 0; }


                    //-
                    // Chamber
                    // -
                    if (n_StepInfo.Chamber_Use)
                    {
                        mstif.Chamber_Enable = true;
                        mstif.Chamber_SP = n_StepInfo.Chamber_Target_Temp;
                        mstif.Chamber_MaintainUse = n_StepInfo.Chamber_Maintain_Use;
                        mstif.Chamber_MaintainUse_buff = mstif.Chamber_MaintainUse;
                    }
                    else
                    {
                        mstif.Chamber_Enable = false;
                        mstif.Chamber_SP = -999.99f;
                    }

                    // -
                    // Chiller
                    // -
                    if (n_StepInfo.Chiller_Use)
                    {
                        mstif.Chiller_Enable = true;
                        mstif.Chiller_SP = n_StepInfo.Chiller_Target_Temp;
                        mstif.Chiller_SP_Flow = n_StepInfo.Chiller_Target_LPM;

                        mstif.Chiller_ON_SP = 35;  // 임시로
                        mstif.Chiller_OFF_SP = 30;  // 임시로
                    }
                    else
                    {
                        mstif.Chiller_Enable = false;
                        mstif.Chiller_SP = -999.99f;
                    }

                    //-
                    // --------
                    // AUX
                    // --------
                    if (n_StepInfo.AUX_USE)
                    {
                    try
                    {
                        if (n_RecipeData.AUX_Volt_List[i] != null)
                        {
                            if (n_RecipeData.AUX_Volt_List[i].Count > 0)
                            {
                                for (int m = 0; m < n_RecipeData.AUX_Volt_List[i].Count; m++)
                                {
                                    if (n_RecipeData.AUX_Volt_List[i][m].AUX_V_Recipe_Use)
                                    {
                                        mstif.lstAUXVolt.Add(n_RecipeData.AUX_Volt_List[i][m]);
                                    }
                                }

                                // + ghbaik 230427 for Balancing
                                mstif.AUX_Balancing_Volt_R_Type = n_StepInfo.AUX_Balancing_Volt_R_Type;
                                mstif.AUX_Balancing_Volt_Lower = n_StepInfo.AUX_Balancing_Volt_Lower;
                                mstif.AUX_Balancing_Volt_Upper = n_StepInfo.AUX_Balancing_Volt_Upper;
                                mstif.AUX_Balancing_Volt_Dev_Start = n_StepInfo.AUX_Balancing_Volt_Dev_Start;
                                mstif.AUX_Balancing_Volt_Dev_End = n_StepInfo.AUX_Balancing_Volt_Dev_End;
                            }
                        }
                    }
                    catch { mstif.lstAUXVolt.Clear(); }

                    try
                    { 
                        if (n_RecipeData.AUX_Temp_List[i] != null)
                        {
                            if (n_RecipeData.AUX_Temp_List[i].Count > 0)
                            {
                                for (int m = 0; m < n_RecipeData.AUX_Temp_List[i].Count; m++)
                                {
                                    if (n_RecipeData.AUX_Temp_List[i][m].AUX_T_Recipe_Use)
                                    {
                                        mstif.lstAUXTemp.Add(n_RecipeData.AUX_Temp_List[i][m]);
                                    }
                                }
                            }
                        }
                    }
                    catch { mstif.lstAUXTemp.Clear(); }

                }


                    // -
                    // BMS Control
                    // -
                    
                     
                    if (n_StepInfo.BMS_P_Use)
                    {
                        mstif.BMS_P_Use = true;
                        mstif.BMS_Work_Info_P = n_StepInfo.BMS_Work_Info_P;
                        mstif.BMS_Work_Info_C = n_StepInfo.BMS_Work_Info_C;
                    }
                    else
                    if (n_StepInfo.BMS_C_Use)
                    {
                        mstif.BMS_C_Use = true;
                        mstif.BMS_Work_Info_C = n_StepInfo.BMS_Work_Info_C;
                    }


                    // Power Supply
                    if (n_StepInfo.CAN_POWER_USE)
                    {
                        mstif.PowerSupply_Enable = true;
                        mstif.PowerSupply_V = (int)n_StepInfo.CAN_POWER_VOLT;
                    }
                    else
                    {
                        mstif.PowerSupply_Enable = false;
                        mstif.PowerSupply_V = 0;
                    }

                    m_steplist.Add(mstif);
                }
            }
            else
            {
                return NG;
            }

            return OK;
        }

        // ------------------
        //public void PauseStepTime(int stepno)
        //{
        //    struStep m_step = new struStep();
        //    m_step = m_steplist[stepno];
        //    m_step.spentime.Add(DateTime.Now - m_step.steptime);
        //    m_steplist[stepno] = m_step;
        //}
        //public void ResumeStepTime(int stepno)
        //{
        //    struStep m_step = new struStep();
        //    m_step = m_steplist[stepno];
        //    m_step.steptime = DateTime.Now;
        //    m_steplist[stepno] = m_step;
        //}

    }
}
