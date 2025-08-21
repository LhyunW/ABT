using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using System.Collections;
using System.Globalization;
using System.Windows.Forms;
using System.Diagnostics;

using Multimedia;

namespace MinTech.ABTClass
{
    class cls_devMCZ
    {
        // -------------------------------------
        // ghbaik : for test
        // -------------------------------------
        //private StreamWriter w_test = null;
        private StreamWriter w_logstream = null;

        private short sdelay = 0;
        private short sdelay_limit = 5;
        private short sdelay_count = 0;

        // --------------------------------------
        // Communication Port
        // --------------------------------------
        private string m_strcomport = "COM1";
        public string mcz_comport_number
        {
            get { return m_strcomport; }
            set { m_strcomport = value; }
        }
        // --------------------------------------
        // Communication speed
        // --------------------------------------
        private int m_intbaudrate = 115200;
        public int mcz_baudrate
        {
            get { return m_intbaudrate; }
            set { m_intbaudrate = value; }
        }


        // --------------------------------------
        // Scanning Type
        // --------------------------------------
        public enum FREQTYPE { SPECTRUM = 0, SINGLE = 1 };
        private FREQTYPE m_acirtype = FREQTYPE.SPECTRUM;
        public FREQTYPE McZ_acir_type
        {
            get { return m_acirtype; }
            set { m_acirtype = value; }
        }

        // --------------------------------------
        // Test Current
        // --------------------------------------
        public enum MCZ_TESTCURRENT {  A400ms = 0, A200ms = 1, A40ms = 2, A20ms = 3};
        private MCZ_TESTCURRENT m_testcurrent = MCZ_TESTCURRENT.A400ms;
        public MCZ_TESTCURRENT McZ_Test_Current
        {
            get { return m_testcurrent; }
            set { m_testcurrent = value; }
        }
        
        // --------------------------------------
        // Test Voltage
        // --------------------------------------
        public enum MCZ_TESTVOLTAGE { TYPE_A = 0, TYPE_B = 1};
        private MCZ_TESTVOLTAGE m_testvoltage = MCZ_TESTVOLTAGE.TYPE_A;
        public MCZ_TESTVOLTAGE McZ_Test_Voltage
        {
            get { return m_testvoltage; }
            set { m_testvoltage = value; }
        }


        // --------------------------------------
        // Test Decade (Density)
        // --------------------------------------
        public enum MCZ_DECADE { DECADE_3 = 0, DECADE_6 = 1 };
        private MCZ_DECADE m_testdecade = MCZ_DECADE.DECADE_6;
        public MCZ_DECADE McZ_Test_Decade
        {
            get { return m_testdecade; }
            set { m_testdecade = value; }
        }

        // --------------------------------------
        // Freq Range
        // --------------------------------------
        public enum MCZ_FREQ_RANGE { From4kHzTo1Hz = 0, From4kHzTo0_Dot_1Hz = 1 };
        private MCZ_FREQ_RANGE m_freqrange = MCZ_FREQ_RANGE.From4kHzTo0_Dot_1Hz;
        public MCZ_FREQ_RANGE McZ_Test_Frequence
        {
            get { return m_freqrange; }
            set { m_freqrange = value; }
        }

        // --------------------------------------
        // Freq Single
        // --------------------------------------
        public enum MCZ_FREQ_SINGLE { F4000Hz = 0, F3162_28Hz, F2154_43Hz, F1467_8Hz, F1000Hz,
            F681_29Hz, F464_16Hz, F316_23Hz, F215_44Hz, F146_78Hz, F100Hz,
            F68_13Hz, F46_42Hz, F31_62Hz, F21_54Hz, F14_68Hz, F10Hz,
            F6_81Hz, F4_64Hz, F3_16Hz, F2_15Hz, F1_47Hz, F1Hz,
            F0_68Hz, F0_46Hz, F0_32Hz, F0_22Hz, F0_15Hz, F0_1Hz }
        private MCZ_FREQ_SINGLE m_freqsingle = MCZ_FREQ_SINGLE.F1000Hz;
        public MCZ_FREQ_SINGLE McZ_Test_FreqSingle
        {
            get { return m_freqsingle; }
            set { m_freqsingle = value; }
        }

        // --------------------------------------
        // Delay
        // --------------------------------------
        public enum MCZ_TEST_DELAY { _2sec = 0, _4sec, _6sec, _8sec, _10sec, _12sec, _14sec, _16sec, _18sec };
        private MCZ_TEST_DELAY m_testdelay = MCZ_TEST_DELAY._12sec;
        public MCZ_TEST_DELAY McZ_Test_Delay
        {
            get { return m_testdelay; }
            set { m_testdelay = value; }
        }

        public enum MCZ_SKIP_CYCLE { _0cycle = 0, _1cycle, _2cycle, _3cycle, _4cycle, 
                                     _5cycle, _6cycle, _7cycle, _8cycle, _9cycle,
                                     _10cycle, _11cycle, _12cycle, _13cycle, _14cycle, _15cycle, };
        private MCZ_SKIP_CYCLE m_testskipcycle = MCZ_SKIP_CYCLE._2cycle;
        public MCZ_SKIP_CYCLE McZ_Test_SkipCycle
        {
            get { return m_testskipcycle; }
            set { m_testskipcycle = value; }
        }

        string m_strcurrent = "0.4A";

        // ----------------------
        //
        // ----------------------
        public enum SERIALSTATUS { NOT_CONNECTED, CONNECTED, OK, ERROR };
        private const ushort R_OK = 0;
        private const ushort R_ERR = 1;

        public enum MetaCOMMAND { SERIAL = 0, MODEL = 1, VERSION = 2, CONNECT = 3, NULL = 4 };
        private MetaCOMMAND cmdType = MetaCOMMAND.NULL;
        public MetaCOMMAND McZ_command_type
        {
            get { return cmdType; }
            set { cmdType = value; }
        }



        // ----------------------------------------------------------
        // 
        // ----------------------------------------------------------
        int ch = 0;  // 실제 번호는 1부터임.
        public int mcz_Ch_No
        {
            get { return ch; }
            set { ch = value; }
        }

        private int m_idx = 0;
        public int mcz_dataindex
        {
            get { return m_idx; }
            set { m_idx = value; }
        }

        string m_sPortNo = "COM1";
        public string mcz_SerialPort
        {
            get { return m_sPortNo; }
            set { m_sPortNo = value; }
        }

        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        public int dcount_metainfo = 0;
        public int dcount_retry = 0;
        public byte[] metacmdpkt = null;
        public bool response = false;
        public int dcount_start = 0;
        public int dcount_stop = 0;
        public int dcount_frequency = 0;

        public bool boolStartACK = false;
        public bool boolStopACK = false;

        public byte[] resendpkt = null;


        

        //string m_logkey = "";
        string m_strserial = "";
        public string mcz_serial
        {
            get { return m_strserial; }
            set { m_strserial = value; }
        }

        string m_strmodel = "";
        public string mcz_model
        {
            get { return m_strmodel; }
            set { m_strmodel = value; }
        }

        string m_strversion = "";
        public string mcz_version
        {
            get { return m_strversion; }
            set { m_strversion = value; }
        }

        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        public double freq_start = 4000;
        public double freq_end = 0.1;
        public int freq_density = 6;

        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        private const int C_FREQ = 0;
        private const int C_RE = 1;
        private const int C_IM = 2;
        private const int C_MAG = 3;
        private const int C_PHASE = 4;
        private const int C_TEMP = 5;
        private const int C_VDC = 6;
        private const int C_TIMEGAP = 7;

        private const int C_IdxX = 8;
        private const int C_IdxY = 100;

        public float[,] graph = new float[C_IdxX, C_IdxY];



        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        ABT.Mainframe m_frmMain;
        public SerialPort m_serial = new SerialPort();

        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        private string m_logpath = "";
        public string datalog_path
        {
            get { return m_logpath; }
            set { m_logpath = value; }
        }

        public List<byte[]> m_rxbuff = new List<byte[]>();
        public int m_listcount = 0;
        //public bool m_rxdone = false;

        // ------------------------------------
        // Received buffer
        // ------------------------------------
        public const int RX_BUFF_SIZE = 2096; //4096 8192;
        public int rxcount = 0;
        private byte[] rxbuff = new byte[RX_BUFF_SIZE];    //[15360];        
        public byte[] msgbyte = new byte[1];

        // ------------------------------------
        // 
        // ------------------------------------
        public string strComError;

        private string strComport = "COM1";
        private int iBaudrate = 9600;
        public bool isConnected = false;

        // ------------------------------------------------
        //ghbaik
        // ------------------------------------------------
        public bool Onscanning = false;
        //Multimedia.Timer Timer500ms = new Multimedia.Timer();
        DateTime starttime = DateTime.Now;
        //TimeSpan ts;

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
        private mtTimerVar t002 = new mtTimerVar(false, 1, 0);  // 1sec
        private mtTimerVar t003 = new mtTimerVar(false, 1, 0);  // 1sec

        // ------------------------------------------------------
        // Step End Event
        // ------------------------------------------------------
        public delegate void RaiseStepEndEventHandler(int pch);  // , ABT.Mainframe.DeViceTyPe m_dvtype
        public RaiseStepEndEventHandler OnStepEnd = null;

        // ------------------------------------------------------
        // Packet Receive Event
        // ------------------------------------------------------
        //public delegate void RaiseReceivedPacketEventHandler();
        //public RaiseReceivedPacketEventHandler OnPacketReceived = null;

        // ------------------------------------------------------
        // Connect Event
        // ------------------------------------------------------
        public delegate void RaiseConnectEventHandler(int pch); // ABT.Mainframe.DeViceTyPe m_dvtype
        public RaiseConnectEventHandler OnConnected = null;

        // ------------------------------------------------------
        // Disonnect Event
        // ------------------------------------------------------
        public delegate void RaiseDisonnectEventHandler(int pch);  // ABT.Mainframe.DeViceTyPe m_dvtype
        public RaiseDisonnectEventHandler OnIsNotConnected = null;

        // ------------------------------------------------------
        // Read data packet
        // ------------------------------------------------------
        public delegate void ReadPacketEventHandler(int ch, ABT.Mainframe.ACIR_TYPE acirtype);
        public ReadPacketEventHandler OnReadMCZData = null;

        public cls_devMBT.ACIAMeasureResultData MeasureData = new cls_devMBT.ACIAMeasureResultData();  

        // ------------------------------------------------------
        // Constructor, Distructor
        // ------------------------------------------------------
        public cls_devMCZ(int mch, ABT.Mainframe mfrm)
        {
            m_frmMain = mfrm;
            ch = mch;

            //m_logpath = Application.StartupPath + "\\log\\default_path";

            //OnPacketReceived += ReceivedPacketData;

            starttime = DateTime.Now;

            MeasureData.Reset();

            mfrm.OnTick100ms += TimerEvent100;
            mfrm.OnTick10ms += TimerEvent10;

            
        }
        ~cls_devMCZ()
        {
            if (this.m_serial.IsOpen)
            {
                ClosePort();
            }
        }

        #region BRS Algorithm
        private static double Pi1 = 4.0 * Math.Atan(1.0);
        private static double Pi2 = 8.0 * Math.Atan(1.0);

        public double TrimPhase(double prdPhase)
        {
            if (double.IsInfinity(prdPhase) || double.IsNaN(prdPhase))
            {
                return 0.0;
            }

            while (prdPhase > 2.0 * Pi1) { prdPhase -= 2.0 * Pi1; }
            while (prdPhase < -2.0 * Pi1) { prdPhase += 2.0 * Pi1; }
            if (prdPhase < -Pi1) { prdPhase += 2.0 * Pi1; }
            if (prdPhase > Pi1) { prdPhase -= 2.0 * Pi1; }

            return prdPhase;
        }

        public double MagnFromKartesian(double m_Re, double m_Im)
        {
            return Math.Sqrt(Math.Pow(m_Re, 2.0) + Math.Pow(m_Im, 2.0));
        }

        public double PhaseFromKartesian(double m_Re, double m_Im)
        {
            return Math.Atan2(m_Im, m_Re);
        }

        public void GetPolar(double m_RealR, double m_ImagR, ref double prdBetrag, ref double prdPhase)
        {
            double num1 = this.MagnFromKartesian(m_RealR, m_ImagR);
            double prdPhase1 = this.PhaseFromKartesian(m_RealR, m_ImagR);
            //Console.WriteLine("GetPolar1:{0}", (object)prdPhase1);
            double num2 = this.TrimPhase(prdPhase1);
            //Console.WriteLine("GetPolar2: {0}, {1}", (object)num1, (object)num2);
            prdBetrag = num1;
            prdPhase = num2;
        }

        public void GetKartesian(double m_Betrag_, double m_Phase_, ref double m_Real, ref double m_Imag)
        {
            double num = this.TrimPhase(m_Phase_);
            m_Real = m_Betrag_ * Math.Cos(num);
            m_Imag = m_Betrag_ * Math.Sin(num);
        }

        public void InvertKartesian(tsCARTESIAN sIn, tsCARTESIAN psOut)
        {
            double prdBetrag = 0.0;
            double prdPhase = 0.0;
            this.GetPolar(sIn.m_Re, sIn.m_Im, ref prdBetrag, ref prdPhase);
            this.GetKartesian(1.0 / prdBetrag, -prdPhase, ref psOut.m_Re, ref psOut.m_Im);
        }

        public double CfromCPE(tsRND_INVERS sRndInvers)
        {
            double x1 = sRndInvers.m_Frq * Pi2;
            double x2 = sRndInvers.m_ReRmess - sRndInvers.m_Rs;
            double m_ImRmess = sRndInvers.m_ImRmess;
            double m_Rp = sRndInvers.m_Rp;
            double m_nZ = sRndInvers.m_nZ;
            double num1 = Math.Atan(m_ImRmess / x2);
            double num2 = Math.Sqrt(Math.Pow(x2, 2.0) + Math.Pow(m_ImRmess, 2.0));
            double num3 = 1.0 / num2 * Math.Cos(num1);
            double x3 = 1.0 / num2 * Math.Sin(num1);
            double num4 = 1.0 / m_Rp;
            return Math.Sqrt(Math.Pow(num3 - num4, 2.0) + Math.Pow(x3, 2.0)) / Math.Pow(x1, m_nZ);
        }

        public int CalcZARC(tsRND_ANAYLZE_PAR sRndAnalyzePar, ref tsRNDPAR psRndPar)
        {
            double num1 = 0.0;
            tsPLOT_VAL_EIS tsPlotValEis = new tsPLOT_VAL_EIS();
            tsZARC_SPEC tsZarcSpec = new tsZARC_SPEC();
            tsMEAS_EIS tsMeasEis1 = new tsMEAS_EIS();
            tsMEAS_EIS tsMeasEis2 = new tsMEAS_EIS();
            tsMEAS_EIS tsMeasEis3 = new tsMEAS_EIS();
            tsPLOT_VAL_EIS psPlotOrgEis = sRndAnalyzePar.psPlotOrg_EIS;
            tsZARC_SPEC psZarc = sRndAnalyzePar.psZarc;
            int iStrtIdx = sRndAnalyzePar.iStrtIdx;
            int iStopIdx = sRndAnalyzePar.iStopIdx;
            psZarc.reset();
            int num2 = psPlotOrgEis.size - 1;
            if (psPlotOrgEis.size <= 0)
                return 1;
            double num3 = 0.0;
            int num4 = 0;

            for (int index = 0; index <= num2; ++index)
            {
                if (index > iStrtIdx && index < iStopIdx)
                {
                    double num5 = Math.Sqrt(Math.Pow(psPlotOrgEis.vsMeas[index].m_Re - psPlotOrgEis.vsMeas[iStrtIdx].m_Re, 2.0) +
                                Math.Pow(psPlotOrgEis.vsMeas[index].m_Im - psPlotOrgEis.vsMeas[iStrtIdx].m_Im, 2.0)) *
                                Math.Sqrt(Math.Pow(psPlotOrgEis.vsMeas[iStopIdx].m_Re - psPlotOrgEis.vsMeas[index].m_Re, 2.0) +
                                Math.Pow(psPlotOrgEis.vsMeas[iStopIdx].m_Im - psPlotOrgEis.vsMeas[index].m_Im, 2.0));
                    if (num5 >= num3)
                    {
                        num3 = num5;
                        num4 = index;
                    }
                }
            }

            int index1 = num4;
            tsMeasEis1.set_data(psPlotOrgEis.vsMeas[iStrtIdx].m_Re, psPlotOrgEis.vsMeas[iStrtIdx].m_Im, psPlotOrgEis.vsMeas[iStrtIdx].m_Frq, psPlotOrgEis.vsMeas[iStrtIdx].iIdx);
            tsMeasEis2.set_data(psPlotOrgEis.vsMeas[index1].m_Re, psPlotOrgEis.vsMeas[index1].m_Im, psPlotOrgEis.vsMeas[index1].m_Frq, psPlotOrgEis.vsMeas[index1].iIdx);
            tsMeasEis3.set_data(psPlotOrgEis.vsMeas[iStopIdx].m_Re, psPlotOrgEis.vsMeas[iStopIdx].m_Im, psPlotOrgEis.vsMeas[iStopIdx].m_Frq, psPlotOrgEis.vsMeas[index1].iIdx);
            double num6 = (tsMeasEis1.m_Re + tsMeasEis2.m_Re) / 2.0;
            double num7 = (tsMeasEis1.m_Im + tsMeasEis2.m_Im) / 2.0;
            double num8 = (tsMeasEis2.m_Re + tsMeasEis3.m_Re) / 2.0;
            double num9 = (tsMeasEis2.m_Im + tsMeasEis3.m_Im) / 2.0;
            double num10 = (tsMeasEis2.m_Im - tsMeasEis1.m_Im) / (tsMeasEis2.m_Re - tsMeasEis1.m_Re);

            if (Math.Abs(num10) > double.MaxValue)
                num10 = num10 >= 0.0 ? double.MaxValue : double.MinValue;
            double num11 = (tsMeasEis3.m_Im - tsMeasEis2.m_Im) / (tsMeasEis3.m_Re - tsMeasEis2.m_Re);

            if (Math.Abs(num11) > double.MaxValue)
                num11 = num11 >= 0.0 ? double.MaxValue : double.MinValue;

            if (Math.Abs(num10 / num11 - 1.0) < 1E-12)
                return 1;

            double x1;
            if (Math.Abs(num10) == 0.0 && Math.Abs(num11) != 0.0)
            {
                double num5 = -1.0 / num11;
                num1 = num6;
                x1 = (num1 - num8) * num5 + num9;
            }
            else if (Math.Abs(num11) == 0.0 && Math.Abs(num10) != 0.0)
            {
                double num5 = -1.0 / num10;
                x1 = (num9 - num7) / num5 + num6;
            }
            else
            {
                double num5 = -1.0 / num10;
                double num12 = -1.0 / num11;
                num1 = (num9 - num7 + num5 * num6 - num12 * num8) / (num5 - num12);
                x1 = num5 * (num1 - num6) + num7;
            }
            double x2 = Math.Sqrt(Math.Pow(num1 - tsMeasEis1.m_Re, 2.0) + Math.Pow(x1 - tsMeasEis1.m_Im, 2.0));
            double num13 = Math.Sqrt(Math.Pow(x2, 2.0) - Math.Pow(x1, 2.0));
            psZarc.m_CenterX = num1;
            psZarc.m_CenterY = x1;
            psZarc.m_Radius = x2;
            psZarc.m_InterpolSehne_2 = num13;
            psRndPar.m_Rs = num1 - num13;
            psRndPar.m_Rp = 2.0 * num13;
            psRndPar.m_nZ = 1.0 - Math.Atan(x1 / num13) / (0.5 * Pi1);
            return 0;
        }

        public void Randles0_Sequence(tsRND_ANAYLZE_PAR sRndAnalyzePar)
        {
            tsPLOT_VAL_EIS tsPlotValEis = new tsPLOT_VAL_EIS();
            tsRES_RANDLES_HLP tsResRandlesHlp1 = new tsRES_RANDLES_HLP();
            tsPlotValEis.reset();
            tsPLOT_VAL_EIS psPlotOrgEis = sRndAnalyzePar.psPlotOrg_EIS;
            if ((uint)sRndAnalyzePar.eTechnology > 3U)
                return;
            tsRES_RANDLES_HLP tsResRandlesHlp2 = this.Randles2_Analyze(sRndAnalyzePar);
            sRndAnalyzePar.pardZarcVal[4] = tsResRandlesHlp2.m_Aw1;
            sRndAnalyzePar.pardZarcVal[5] = tsResRandlesHlp2.m_Kap1;
        }

        public tsRES_RANDLES_HLP Randles2_Analyze(
        tsRND_ANAYLZE_PAR sRndAnalyzePar)
        {
            tsPLOT_VAL_EIS tsPlotValEis = new tsPLOT_VAL_EIS();
            double[] numArray = new double[6];
            tsRES_RANDLES_HLP tsResRandlesHlp = new tsRES_RANDLES_HLP();
            tsRNDPAR psRndPar = new tsRNDPAR();
            tsPLOT_VAL_EIS psPlotOrgEis = sRndAnalyzePar.psPlotOrg_EIS;

            double[] pardZarcVal = sRndAnalyzePar.pardZarcVal;
            double m_Ztriade = sRndAnalyzePar.m_Ztriade;
            double m_Ctriade = sRndAnalyzePar.m_CTriade;

            int eTechnology = (int)sRndAnalyzePar.eTechnology;
            int num = this.CalcZARC(sRndAnalyzePar, ref psRndPar);
            tsResRandlesHlp.bCalcErr = num;

            if (num == 1) { return tsResRandlesHlp; }

            pardZarcVal[0] = psRndPar.m_Rs;
            pardZarcVal[1] = psRndPar.m_Rp;
            pardZarcVal[3] = psRndPar.m_nZ;

            tsRND_INVERS sRndInvers = new tsRND_INVERS();
            sRndInvers.m_Rs = psRndPar.m_Rs / m_Ztriade;
            sRndInvers.m_Rp = psRndPar.m_Rp / m_Ztriade;
            sRndInvers.m_nZ = psRndPar.m_nZ;
            int iStrtIdx = sRndAnalyzePar.iStrtIdx;
            int iStopIdx = sRndAnalyzePar.iStopIdx;
            ref tsMEAS_EIS local = ref psPlotOrgEis.vsMeas[0];

            if (psPlotOrgEis.size <= 0)
            {
                tsResRandlesHlp.reset();
                return tsResRandlesHlp;
            }

            sRndInvers.m_Frq = psPlotOrgEis.vsMeas[iStrtIdx].m_Frq;
            sRndInvers.m_ReRmess = psPlotOrgEis.vsMeas[iStrtIdx].m_Re / m_Ztriade;
            sRndInvers.m_ImRmess = psPlotOrgEis.vsMeas[iStrtIdx].m_Im / m_Ztriade;
            pardZarcVal[2] = this.CfromCPE(sRndInvers);
            tsResRandlesHlp.reset();
            return tsResRandlesHlp;
        }

        public void calc_nyquist(
        int sample_count,
        int start_index,
        int end_index,
        double[] freq_list,
        double[] re_list,
        double[] im_list,
        double[] result)
        {
            tsPLOT_VAL_EIS tsPlotValEis = new tsPLOT_VAL_EIS(sample_count);
            tsZARC_SPEC tsZarcSpec = new tsZARC_SPEC();
            tsMEAS_EIS tsMeasEis = new tsMEAS_EIS();
            for (int index = 0; index < sample_count; ++index)
            {
                if (index == 0)
                    tsPlotValEis.reset();
                tsMeasEis.m_Re = re_list[index];
                tsMeasEis.m_Im = im_list[index];
                tsMeasEis.m_Frq = freq_list[index];
                tsMeasEis.iIdx = index;
                tsPlotValEis.vsMeas[tsPlotValEis.size++] = tsMeasEis;
            }

            tsRND_ANAYLZE_PAR sRndAnalyzePar = new tsRND_ANAYLZE_PAR();
            double[] numArray1 = new double[6];
            int[] numArray2 = new int[2] { start_index, end_index };
            double num1 = 1000.0;
            double num2 = 1.0;
            sRndAnalyzePar.psPlotOrg_EIS = tsPlotValEis;
            sRndAnalyzePar.psZarc = tsZarcSpec;
            sRndAnalyzePar.pardZarcVal = numArray1;
            sRndAnalyzePar.iStrtIdx = numArray2[0];
            sRndAnalyzePar.iStopIdx = numArray2[1];
            sRndAnalyzePar.paiFreqIdxOut = numArray2;
            sRndAnalyzePar.m_Ztriade = num1;
            sRndAnalyzePar.m_CTriade = num2;
            sRndAnalyzePar.eTechnology = teTECHNOLOGY.E_A_NOTECH;
            sRndAnalyzePar.eApprOpt = teAPPR_OPT.E_AO_MANUELL;
            sRndAnalyzePar.iAusschlussWeight = 5;
            this.Randles0_Sequence(sRndAnalyzePar);
            result[0] = numArray1[0];
            result[1] = numArray1[1];
            result[2] = numArray1[2];
            result[3] = tsZarcSpec.m_CenterX;
            result[4] = tsZarcSpec.m_CenterY;
            result[5] = tsZarcSpec.m_Radius;
        }

        public struct tsMEAS_EIS
        {
            public double m_Re;
            public double m_Im;
            public double m_Frq;
            public int iIdx;

            public void set_data(double _rdRe, double _rdIm, double _rdFrq, int _iIdx)
            {
                this.m_Re = _rdRe;
                this.m_Im = _rdIm;
                this.m_Frq = _rdFrq;
                this.iIdx = _iIdx;
            }
        }

        public class tsPLOT_VAL_EIS
        {
            //public BRSMain.tsMEAS_EIS[] vsMeas = new BRSMain.tsMEAS_EIS[24];
            public tsMEAS_EIS[] vsMeas = null;
            public int size;
            private int narraysize = 0;
            public tsPLOT_VAL_EIS()
            {
                narraysize = 50;
                vsMeas = new tsMEAS_EIS[50];
            }
            public tsPLOT_VAL_EIS(int nsize)
            {
                narraysize = nsize;
                vsMeas = new tsMEAS_EIS[nsize];
            }

            public void reset()
            {
                this.size = 0;
                //for (int index = 0; index < 24; ++index)
                for (int index = 0; index < narraysize; ++index)
                    this.vsMeas[index].set_data(0.0, 0.0, 0.0, 0);
            }
        }

        public class tsZARC_SPEC
        {
            public double m_Radius;
            public double m_CenterX;
            public double m_CenterY;
            public double m_InterpolSehne_2;

            public void reset()
            {
                this.m_Radius = 0.0;
                this.m_CenterX = 0.0;
                this.m_CenterY = 0.0;
                this.m_InterpolSehne_2 = 0.0;
            }

            public void set_data(double _rdRadius, double _rdCenterX, double _rdCenterY, double _rdInterpolSehne_2)
            {
                this.m_Radius = _rdRadius;
                this.m_CenterX = _rdCenterX;
                this.m_CenterY = _rdCenterY;
                this.m_InterpolSehne_2 = _rdInterpolSehne_2;
            }
        }

        public enum teTECHNOLOGY
        {
            E_A_NOTECH,
            E_B_DLAW,
            E_C_ALLIGATOR,
            E_D,
        }

        public enum teAPPR_OPT
        {
            E_AO_AUTO,
            E_AO_MANUELL,
        }

        public class tsRND_ANAYLZE_PAR
        {
            public tsPLOT_VAL_EIS psPlot_EIS = new tsPLOT_VAL_EIS();
            public tsPLOT_VAL_EIS psPlotOrg_EIS = new tsPLOT_VAL_EIS();
            public tsZARC_SPEC psZarc = new tsZARC_SPEC();
            public double[] pardZarcVal;
            public int iStrtIdx;
            public int iStopIdx;
            public int[] paiFreqIdxOut;
            public double m_Ztriade;
            public double m_CTriade;
            public teTECHNOLOGY eTechnology;
            public teAPPR_OPT eApprOpt;
            public int iAusschlussWeight;

            public void ref_psZarc(ref tsZARC_SPEC t)
            {
                this.psZarc = t;
            }

            public void ref_plot(ref tsPLOT_VAL_EIS t)
            {
                this.psPlotOrg_EIS = t;
            }
        }

        public class tsCARTESIAN
        {
            public double m_Re;
            public double m_Im;
        }

        public class tsRNDPAR
        {
            public double m_Frq = 0;
            public double m_Rs = 0;
            public double m_Rp = 0;
            public double m_nZ = 0;
            public double m_Cp = 0;
            public double m_Aw = 0;
            public double m_Ls = 0;
        }

        public class tsRND_INVERS
        {
            public double m_Frq;
            public double m_ReRmess;
            public double m_ImRmess;
            public double m_Rs;
            public double m_Rp;
            public double m_nZ;
        }

        public class tsFRAMEIDX
        {
            public int iStart = 0;
            public int iStop = 0;
        }

        public class tsZARC_PAR
        {
            public int iStrtIdx = 0;
            public int iStopIdx = 0;
            public tsRNDPAR psRes = null;
        }

        public class tsRES_RANDLES_HLP
        {
            public double m_Imag0;
            public double m_Aw0;
            public double m_Kap0;
            public double m_Imag1;
            public double m_Aw1;
            public double m_Kap1;
            public int bCalcErr;

            public void reset()
            {
                this.m_Imag0 = 0.0;
                this.m_Aw0 = 0.0;
                this.m_Kap0 = 0.0;
                this.m_Imag1 = 0.0;
                this.m_Aw1 = 0.0;
                this.m_Kap1 = 0.0;
                this.bCalcErr = 0;
            }
        }
        #endregion

        // -------------------------------------------------------
        // open communication port
        // -------------------------------------------------------
        public bool StartSerial() //OpenPort()
        {
            strComport = m_strcomport;
            iBaudrate = m_intbaudrate;

            try
            {
                isConnected = false;
                if (strComport == "")
                {
                    //MessageBox.Show("통신포트가 설정되지 않았습니다.");
                    return false;
                }

                //ClosePort();
                if (this.m_serial.IsOpen)
                {
                    try
                    {
                        this.m_serial.Close();
                    }
                    catch { }
                }

                rxcount = 0;
                //m_pStart = false;

                // ---------------------------------------------------------
                // Set comport
                // ---------------------------------------------------------
                this.m_serial.ReadBufferSize = 2048;
                this.m_serial.WriteBufferSize = 2048;
                this.m_serial.BaudRate = iBaudrate;
                this.m_serial.DataBits = 8;
                this.m_serial.StopBits = StopBits.One;

                this.m_serial.Parity = Parity.None;

                this.m_serial.Handshake = Handshake.None;
                this.m_serial.PortName = strComport;        // COM1, COM2,...
                this.m_serial.RtsEnable = true; // false;
                this.m_serial.DtrEnable = true; // false;

                this.m_serial.Open();
                if (!this.m_serial.IsOpen) return false;

                m_serial.DiscardInBuffer();
                m_serial.DiscardOutBuffer();

                this.m_serial.DataReceived += new SerialDataReceivedEventHandler(EventDataReceived);
                this.m_serial.ErrorReceived += new SerialErrorReceivedEventHandler(EventErrorReceived);

                //this.SerialStop = false;

                // buffer clear
                int rsize = m_serial.BytesToRead;
                m_serial.Read(rxbuff, rxcount, rsize);
                rxcount = 0;

                isConnected = true;

                OpenLog();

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
            if (isConnected)
            {
                dcount_stop = 1;

                byte[] pstart = new byte[] { 0x53, 0x54, 0x54, 0x45, 0x44 };

                resendpkt = new byte[pstart.Length];
                Buffer.BlockCopy(pstart, 0, resendpkt, 0, pstart.Length);

                SerialWrite(pstart);
            }

            m_serial.DiscardInBuffer();
            m_serial.DiscardOutBuffer();


            CloseLog();
            ClosePort();

            try
            {
                this.m_serial.DataReceived -= EventDataReceived;
                this.m_serial.ErrorReceived -= EventErrorReceived;
            }
            catch { }

            isConnected = false;
            //m_pStart = false;
        }

        // -------------------------------------------------------
        // close com port
        // -------------------------------------------------------
        //public async void ClosePort()
        public void ClosePort()
        {
            try
            {
                if (m_serial.IsOpen)
                {
                    m_serial.Close();
                    //await Task.Run(() => m_serial.DiscardInBuffer());
                    //await Task.Run(() => m_serial.DiscardOutBuffer());
                    //await Task.Run(() => m_serial.Close());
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

            ClosePort();

            try
            {
                this.m_serial.DataReceived -= EventDataReceived;
                this.m_serial.ErrorReceived -= EventErrorReceived;
            }
            catch { }

            isConnected = false;
        }

        // -------------------------------------------------------
        // Output data to comport
        // -------------------------------------------------------
        public void SerialWrite(byte[] data)
        {
            try
            {
                //m_rxdone = false;
                strComError = "";

                if (!m_serial.IsOpen) return;
                m_serial.Write(data, 0, data.Length);

            }
            catch //(Exception ex)
            {
            }
        }

        // ------------------------------------
        // 
        // ------------------------------------
        void EventDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!m_serial.IsOpen) return;

            int rsize = 0; // m_Serial.BytesToRead;

            try
            {
                if (m_serial.BytesToRead > 0)
                {
                    //rsize = serport.BytesToRead;

                    if (!m_serial.IsOpen) return;
                    m_serial.Read(rxbuff, rxcount, rsize = m_serial.BytesToRead);
                    rxcount += rsize;

                    if (rxcount > rxbuff.Length) { rxcount = rxbuff.Length; }

                    if (!m_serial.IsOpen) return;

                }
            }
            catch //(Exception ex)
            { }

            if (rxcount > 8)
            {
                if (!m_serial.IsOpen) return;

                //int spos = 0;
                //int lpos = 0;

                int sidx = -1;
                int eidx = -1;

                for (int i = 0; i < rxcount - 3; i++)
                {
                    if (rxbuff[i] == 0x53 && rxbuff[i + 1] == 0x54 && rxbuff[i + 2] == 0x2c)  // "ST,"
                    {
                        sidx = i;
                        break;
                    }
                }
                for (int i = 4; i < rxcount; i++)
                {
                    if (rxbuff[i] == 0x2c && rxbuff[i + 1] == 0x45 && rxbuff[i + 2] == 0x44)  // ",ED"
                    {
                        eidx = i + 3;
                        break;
                    }
                }

                if (sidx >= 0 && eidx > 0) // ",ED"
                {
                    msgbyte = new byte[eidx];

                    Buffer.BlockCopy(rxbuff, 0, msgbyte, 0, eidx);
                    ReceivedPacketData();
                    // OnPacketReceived ?.Invoke();  

                    rxcount = 0;
                }

            }
        }


        // ------------------------------------
        // 
        // ------------------------------------
        void EventErrorReceived(object sender, SerialErrorReceivedEventArgs e)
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
            if (w_logstream != null)
            {
                w_logstream.Close();
                w_logstream = null;
            }

            string fldpath = Application.StartupPath + "\\device\\ACIAMzX\\" + DateTime.Now.ToString("yyyy_MM_dd");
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
            fldpath = fldpath + "\\AciaMxZ_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_Ch" + (ch + 1).ToString("D2") + ".aci";
            w_logstream = new StreamWriter(fldpath, true, System.Text.Encoding.UTF8);

            WriteLog("Created at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            WriteLog("Port = " + m_strcomport);
            WriteLog("Baudrate = " + m_intbaudrate);
            WriteLog("-------------------------------------------------");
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

        //// ------------------------------------------------
        //// 
        //// ------------------------------------------------
        private void WriteLog(string m_logstring)
        {
            if (w_logstream != null)
            {
                w_logstream.WriteLine(m_logstring);
                w_logstream.Flush();
            }
        }

        // ----------------------------------
        //
        // ----------------------------------
        public void ReceivedPacketData()
        {
            string msg = "";
            float dval = 0;
            float fv_freq = 0.0f;

            string m_str = Encoding.UTF8.GetString(msgbyte);
            //string m_str = Encoding.ASCII.GetString(msgbyte).Trim();
            m_str = m_str.Replace("\r", "");
            m_str = m_str.Replace("\n", "");
            m_str = m_str.Replace("\0", "");

            var utf8bytes = Encoding.UTF8.GetBytes(m_str);
            m_str = Encoding.ASCII.GetString(utf8bytes).Trim();

            try
            {
                var packetlist = m_str.Split(',');
                string msgout = "";

                if (packetlist.Count() == 3)
                {
                    switch (packetlist[1])
                    {
                        case "END":
                            // Measuring End
                            dcount_frequency = 0;
                            EndScanning();
                            break;

                        case "BATTERY":
                            // Low Battery
                            WriteLog("  >> " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", Low Battery");
                            dcount_frequency = 0;
                            EndScanning();
                            break;

                        case "ACK":
                            dcount_start = 0;
                            dcount_stop = 0;
                            break;

                        case "NACK":
                            break;

                        default:
                            msg = packetlist[1];
                            switch (cmdType)
                            {
                                case MetaCOMMAND.SERIAL:
                                    dcount_metainfo = 0;
                                    m_strserial = msg;
                                    cmdType = MetaCOMMAND.MODEL;
                                    WriteLog("");
                                    WriteLog("  >> " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", Send Req. DevModel");
                                    break;

                                case MetaCOMMAND.MODEL:
                                    dcount_metainfo = 0;
                                    m_strmodel = msg;
                                    cmdType = MetaCOMMAND.VERSION;
                                    WriteLog("  >> " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", Send Req. Version");
                                    break;

                                case MetaCOMMAND.VERSION:
                                    dcount_metainfo = 0;
                                    m_strversion = msg;
                                    cmdType = MetaCOMMAND.CONNECT;
                                    sdelay = 0;
                                    WriteLog("  >> " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", Send Req. Connection");

                                    MeasureData.Reset();

                                    OnConnected?.Invoke(ch);
                                    break;

                                case MetaCOMMAND.CONNECT:
                                    sdelay = 0;
                                    OnConnected?.Invoke(ch);
                                    break;

                                default:                                    
                                    cmdType = MetaCOMMAND.SERIAL;
                                    break;
                            }

                            if (cmdType != MetaCOMMAND.CONNECT)
                            {
                                //SendMetaInfoRequest(cmdType);
                                SetTimer(2, 1000);
                            }
                            break;
                    }
                }
                else if (packetlist.Count() == 4)
                {
                    msg = packetlist[1];
                    if (float.TryParse(msg, out dval))
                    {
                        // VDC
                        MeasureData.Voltage = dval;
                    }

                    msg = packetlist[2];
                    if (float.TryParse(msg, out dval))
                    {
                        // Tempereture
                        MeasureData.Temp = dval;
                    }

                }
                else if (packetlist.Count() > 9)
                {
                    int freqexist = 0;

                    TimeSpan tsgap = DateTime.Now - GapTime;

                    // ----------------------------
                    // frequency

                    // ----------------------------
                    msg = packetlist[2];
                    if (float.TryParse(msg, out fv_freq))
                    {
                        freqexist = FindFrequency(fv_freq);
                    }
                    else
                    {
                        // invalid
                        freqexist = 0;
                    }

                    
                    if (freqexist < 0)
                    {
                        // ---------------------
                        //
                        // ---------------------
                        graph[C_FREQ, m_idx] = fv_freq;

                        // ----------------------------
                        // RE
                        // ----------------------------
                        int pindex = 3;
                        msg = packetlist[pindex++];
                        if (!float.TryParse(msg, out dval))
                        {
                            dval = 0;
                        }
                        graph[C_RE, m_idx] = dval;

                        // ----------------------------
                        // IM
                        // ----------------------------
                        msg = packetlist[pindex++];
                        if (!float.TryParse(msg, out dval))
                        {
                            dval = 0;
                        }
                        graph[C_IM, m_idx] = dval;

                        // ----------------------------
                        // MAG
                        // ----------------------------
                        msg = packetlist[pindex++];
                        if (!float.TryParse(msg, out dval))
                        {
                            dval = 0;
                        }
                        graph[C_MAG, m_idx] = dval;

                        // ----------------------------
                        // PHASE
                        // ----------------------------
                        msg = packetlist[pindex++];
                        if (!float.TryParse(msg, out dval))
                        {
                            dval = 0;
                        }
                        graph[C_PHASE, m_idx] = dval;

                        // ----------------------------
                        // TEMP
                        // ----------------------------
                        msg = packetlist[pindex++];
                        if (!float.TryParse(msg, out dval))
                        {
                            dval = 0;
                        }
                        graph[C_TEMP, m_idx] = dval;

                        // ----------------------------
                        // VDC
                        // ----------------------------
                        msg = packetlist[pindex++];
                        if (!float.TryParse(msg, out dval))
                        {
                            dval = 0;
                        }
                        graph[C_VDC, m_idx] = dval;

                        // ----------------------------
                        // Timegap
                        // ----------------------------
                        graph[C_TIMEGAP, m_idx] = (float)(tsgap.TotalMilliseconds / 1000);  //acia[7, m_idx];

                        // ----------------------------
                        // MeasureData
                        // ----------------------------
                        MeasureData.freq = graph[C_FREQ, m_idx];
                        MeasureData.RE = graph[C_RE, m_idx];
                        MeasureData.IM = graph[C_IM, m_idx];
                        MeasureData.Mag = graph[C_MAG, m_idx];
                        MeasureData.Ph = graph[C_PHASE, m_idx];
                        MeasureData.Temp = graph[C_TEMP, m_idx];
                        MeasureData.Voltage = graph[C_VDC, m_idx];

                        // ---------------------
                        //
                        // ---------------------
                        msgout = "  << " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                        for (int ii = 0; ii < packetlist.Count(); ii++)
                        {
                            msgout += (", " + packetlist[ii]);
                        }
                        WriteLog(msgout);


                        // ----------------------------------
                        // Create event for Nyquist & Bode
                        // ----------------------------------
                        OnReadMCZData?.Invoke(ch, ABT.Mainframe.ACIR_TYPE.MCZ);

                        m_idx++;
                    }
                    else
                    {
                        msgout = "  << " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", <FreqListErr>";
                        for (int ii = 0; ii < packetlist.Count(); ii++)
                        {
                            msgout += (", " + packetlist[ii]);
                        }
                        WriteLog(msgout);
                    }
                    GapTime = DateTime.Now;
                }
                else
                {
                    msgout = "  << " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", <ElseCaseErr>";
                    for (int ii = 0; ii < packetlist.Count(); ii++)
                    {
                        msgout += (", " + packetlist[ii]);
                    }
                    WriteLog(msgout);
                }
            }
            catch // (Exception ex)
            { }

        }

        public int FindFrequency(float tfreq)
        {
            int m_found = -1;

            try
            {
                for (int m = 0; m < m_idx; m++)  // b3b
                {
                    if (graph[C_FREQ, m] == tfreq)
                    {
                        m_found = m;
                        break;
                    }
                }
            }
            catch { }
            return (m_found);
        }

        public int FindRecord(string m_rno, float zfreq)
        {
            int recno = -1;

            try
            {
                if (!int.TryParse(m_rno, out recno))
                {
                    recno = -1;
                }
                else
                {
                    if (recno <= m_idx)
                    {
                        if (graph[C_FREQ, recno] != zfreq)
                        {
                            recno = -1;
                        }
                    }
                    else
                    {
                        recno = -1;
                    }
                }
            }
            catch
            {

            }

            return (recno);
        }

        public void EndScanning()
        {
            mcz_logoff();
            Onscanning = false;

            CalcAcir();
            SaveResultData();

            MeasureData.Reset();

            WriteLog(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", END Scanning");
            WriteLog("");

            StopSerial();

            
            

            OnStepEnd?.Invoke(ch); 
        }

        // --------------
        // ghbaik
        // --------------
        public void CalcAcir()
        {
            if (m_idx < 1) return;

            try
            {
                double[] freqli = new double[m_idx];
                double[] relist = new double[m_idx];
                double[] imlist = new double[m_idx];
                double[] result = new double[6] { 0, 0, 0, 0, 0, 0 };

                float Rs = 0, Rct = 0, Cdl = 0;
                //string str_rs = "", str_rct = "", str_cdl = "";

                for (int i = 0; i < m_idx; i++)
                {
                    //freqli[i] = (double)acia[0, i];
                    //relist[i] = (double)acia[1, i];
                    //imlist[i] = (double)acia[2, i];
                    freqli[i] = (double)graph[0, i];
                    relist[i] = (double)graph[1, i];
                    imlist[i] = (double)graph[2, i];
                }

                int start_index = Approximation_calc_starting(imlist);
                int end_index = Approximation_calc_ending(start_index, relist, imlist);

                //txt_startidx.Text = start_index.ToString();
                //txt_endidx.Text = end_index.ToString();

                if (start_index <= 0 || end_index > imlist.Length || end_index <= 0 || start_index > imlist.Length)
                {
                    // "Start, End Index : Out of Range";
                }
                else if (start_index > (imlist.Length - 3))
                {
                    result[0] = relist[start_index - 1];
                    // "Start, End Index : Out of Range";
                }
                else
                {
                    calc_nyquist(m_idx, start_index - 1, end_index - 1, freqli, relist, imlist, result);
                    if ((result[0] < 0) || (result[1] < 0) || (result[2] < 0))
                    {
                        // "Result Value : Out of Range";
                    }
                    else
                    {
                        Rs = (float)result[0];
                        Rct = (float)result[1];
                        Cdl = (float)result[2];
                    }
                }

                if (float.IsNaN(Rs))
                {
                    Rs = 0.0f;
                    //str_rs = "NaN";
                }
                else
                {
                    //str_rs = (Rs * 1000.0f).ToString("F5");
                    Rs *= 1000.0f;
                }

                if (float.IsNaN(Rct))
                {
                    Rct = 0.0f;
                    //str_rct = "NaN";
                }
                else
                {
                    //str_rct = (Rct * 1000.0f).ToString("F5");
                    Rct *= 1000.0f;
                }


                if (float.IsNaN(Cdl))
                {
                    Cdl = 0.0f;
                    //str_cdl = "NaN";
                }
                else
                {
                    //str_cdl = (Cdl / 1000.0f).ToString("F5");
                    Cdl /= 1000.0f;
                }

                //lbl_rs.Text = str_rs;
                //lbl_rct.Text = str_rct;
                //lbl_cdl.Text = str_cdl;
                MeasureData.Rs = Rs;
                MeasureData.Rct = Rct;
                MeasureData.Cdl = Cdl;
            }
            catch { }
        }
        public int Approximation_calc_starting(double[] Zimg)
        {
            int ret = -1;
            for (int i = 0; i < Zimg.Length - 3; i++)
            {
                if (Zimg[i] < 0)
                {
                    ret = i;
                    break;
                }
            }
            if (ret > 0)
            {
                if (Math.Abs(Zimg[ret] * 10000 / 10000) > Math.Abs(Zimg[ret - 1] * 10000 / 10000))
                {
                    ret = ret - 1;
                }
            }
            if (ret > -1)
            {
                return ret + 1;
            }
            else
            {
                return ret;
            }
        }
        public int Approximation_calc_ending(int starting_point, double[] Zreal, double[] Zimg)
        {
            int ret = -1, min_im_diff_idx = -1;
            double prev_im_diff = 10000.0;
            if ((Zreal.Length > 3) && (Zreal.Length < starting_point + 3))
                return ret;

            if ((Zreal[Zreal.Length - 1] * 10000.0 / 10000.0) >= (Zreal[Zreal.Length - 1] * 10000.0 / 10000.0))
            {
                if (Math.Abs(Zimg[Zreal.Length - 1] * 10000.0 / 10000.0) < Math.Abs(Zimg[Zreal.Length - 2] * 10000.0 / 10000.0))
                {
                    ret = Zreal.Length - 1;
                }
                else
                {
                    for (int i = Zreal.Length - 2; i >= (starting_point - 1 + 3); i--)
                    {
                        if (Math.Abs(Zimg[i] * 10000.0 / 10000.0) > Math.Abs(Zimg[i + 1] * 10000.0 / 10000.0))
                        {
                            ret = i + 1;
                            break;
                        }
                        if (prev_im_diff >= Math.Abs((Zimg[i] * 10000.0 / 10000.0) - (Zimg[i + 1] * 10000.0 / 10000.0)))
                        {
                            prev_im_diff = Math.Abs((Zimg[i] * 10000.0 / 10000.0) - (Zimg[i + 1] * 10000.0 / 10000.0));
                            min_im_diff_idx = i;
                        }
                    }
                    if (ret == -1)
                    {
                        ret = min_im_diff_idx + 1;
                    }
                }
            }
            return ret;
        }

        // --------------
        // ghbaik
        // --------------
        public void SaveHeader(StreamWriter wfile, string strSerial, string strModel)
        {
            string msg = "";

            // ---------------------------------------
            // Header
            // ---------------------------------------
            msg = "Instrument Information"; wfile.WriteLine(msg);
            msg = ", Model, Serial No"; wfile.WriteLine(msg);
            //msg = ", MCZ-100, BetaT"; wfile.WriteLine(msg);
            msg = "," + strModel + "," + strSerial; wfile.WriteLine(msg);
            msg = " "; wfile.WriteLine(msg);

            msg = "Measuring Time"; wfile.WriteLine(msg);
            msg = ",Start, End, Duration(sec)"; wfile.WriteLine(msg);
            //msg = ",2021-01-01 00:00:00 ,2021-01-01 00:03:04, 184.0917";

            TimeSpan ts2 = ETime - STime;


            ProcessTime = ts2;

            int tgap = ts2.Hours * 3600 + ts2.Minutes * 60 + ts2.Seconds;
            msg = "," + STime.ToString("yyyy-MM-dd HH:mm:ss") + "," + ETime.ToString("yyyy-MM-dd HH:mm:ss") + "," + ts2.TotalSeconds.ToString(); // tgap.tot.ToString() + "." + ts2.Milliseconds.ToString("D4");
            wfile.WriteLine(msg);

            msg = " "; wfile.WriteLine(msg);

            msg = "Measuring Condition"; wfile.WriteLine(msg);
            msg = ",Alternating Current(A), Skip Cycles, Max Delay(sec)"; wfile.WriteLine(msg);
            //msg = ",0.2,2,12"; wfile.WriteLine(msg); 

            msg = "," + m_strcurrent.Replace("A", "") + "," + ((int)(m_testskipcycle)).ToString() + "," + ((int)(m_testdelay+1)*2).ToString(); wfile.WriteLine(msg);
            //msg = "," + GetCurrentString(meis_item1[0].info.iacrng) + "," + ((int)(m_testskipcycle)).ToString() + "," + ((int)(m_testdelay + 1) * 2).ToString(); wfile.WriteLine(msg);
            

            msg = " "; wfile.WriteLine(msg);

            msg = "Measurement Result"; wfile.WriteLine(msg);
            msg = ", No, Time(sec), Freq(Hz), Z_re(mOhm), Z_im(mOhm), Z_mag(mOhm), Z_phase(deg.), Vdc(V), Temp(C)"; wfile.WriteLine(msg);
        }

        private void SaveResultData() //(string csvname, bool boolSfift)
        {

            try  // 쓰레드가 먼저 종료되버리면 에러나니까..
            {
                //string Wfile = Application.StartupPath + "\\data\\" + this.Text + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".csv";
                // ghbaik : csv --> aci
                string msg = "";

                if (m_idx < 1) return;

                DirectoryInfo di = new DirectoryInfo(m_logpath);
                if (di.Exists == false)
                {
                    di.Create();
                }
                string Wfile = m_logpath + "\\aciaMCZ_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_Ch" + (ch + 1).ToString() + "_AciaTestResult.aci";


                double[] freqli = new double[m_idx];
                double[] relist = new double[m_idx];
                double[] imlist = new double[m_idx];
                double[] result = new double[6] { 0, 0, 0, 0, 0, 0 };


                //if (csvname.Length > 4)
                //{
                //    Wfile = csvname;
                //}


                using (StreamWriter wfile = new StreamWriter(Wfile, false, System.Text.Encoding.UTF8))
                {
                    //// ---------------------------------------
                    //// Header
                    //// ---------------------------------------

                    SaveHeader(wfile, m_strserial, m_strmodel);


                    // ---------------------------------------
                    // Body
                    // ---------------------------------------
                    //string m_rstr = "";
                    //string m_str = "";

                    //int m_order = 0, ipos = 0;
                    //bool p_start = false;

                    for (int i = 0; i < m_idx; i++)
                    {
                        msg = "," + (i + 1).ToString() + "," + graph[C_TIMEGAP, i].ToString("F4") + "," + graph[C_FREQ, i].ToString("F2") + "," +
                             (graph[C_RE, i] * 1000).ToString("F6") + "," + (graph[C_IM, i] * 1000).ToString("F6") + "," + (graph[C_MAG, i] * 1000).ToString("F6") + "," + graph[C_PHASE, i].ToString("F6") + ", " + graph[C_VDC, i].ToString("F3") + "," + graph[C_TEMP, i];
 
                        wfile.WriteLine(msg);
                        wfile.Flush();
                    }


                    for (int i = 0; i < m_idx; i++)
                    {
                        freqli[i] = (double)graph[0, i];
                        relist[i] = (double)graph[1, i];
                        imlist[i] = (double)graph[2, i];
                    }

                    int start_index = Approximation_calc_starting(imlist);
                    int end_index = Approximation_calc_ending(start_index, relist, imlist);


                    msg = " "; wfile.WriteLine(msg);
                    msg = "Value of Circuit Elements"; wfile.WriteLine(msg);
                    msg = ",Rs(mOhm),Rct(mOhm),Cdl(F),Approx Start,Approx End"; wfile.WriteLine(msg);


                    double Rs = 0;
                    double Rct = 0;
                    double Cdl = 0;

                    string str_rs = "";
                    string str_rct = "";
                    string str_cdl = "";

                    //mtAciaMeasure brsm = new mtAciaMeasure();

                    if (start_index <= 0 || end_index > imlist.Length || end_index <= 0 || start_index > imlist.Length)
                    {

                    }
                    else if (start_index > (imlist.Length - 3))
                    {
                        result[0] = relist[start_index - 1];
                    }
                    else
                    {
                        calc_nyquist(m_idx, start_index - 1, end_index - 1, freqli, relist, imlist, result);
                        if ((result[0] < 0) || (result[1] < 0) || (result[2] < 0))
                        {
                            // "Result Value : Out of Range";
                        }
                        else
                        {
                            Rs = result[0];
                            Rct = result[1];
                            Cdl = result[2];
                        }
                    }

                    if (double.IsNaN(Rs))
                    {
                        Rs = 0;
                        str_rs = "NaN";
                    }
                    else
                    {
                        str_rs = (Rs * 1000.0f).ToString("F5");
                    }

                    if (double.IsNaN(Rct))
                    {
                        Rct = 0;
                        str_rct = "NaN";
                    }
                    else
                    {
                        str_rct = (Rct * 1000.0f).ToString("F5");
                    }

                    if (double.IsNaN(Cdl))
                    {
                        Cdl = 0;
                        str_cdl = "NaN";
                    }
                    else
                    {
                        str_cdl = (Cdl / 1000.0f).ToString("F5");
                    }

                    // ---------------------------------------
                    // Tail
                    // ---------------------------------------                
                    msg = "," + str_rs + "," + str_rct + "," + str_cdl + "," + start_index.ToString() + "," + end_index.ToString();
                    wfile.WriteLine(msg);

                    wfile.Close();
                }
            }
            catch (Exception ex2)
            {
                Debug.Write("MCZ::1746 - " + ex2.Message);
            }
        }


        // --------------------------
        //
        // --------------------------
        public void mcz_login()
        {
            if (isConnected)
            {
                //cmdType = MetaCOMMAND.CONNECT; //.SERIAL; //.NULL;
                cmdType = MetaCOMMAND.SERIAL; //.NULL;
                dcount_metainfo = 0;
                SetTimer(1, 1000);

                SendMetaInfoRequest(cmdType);
            }
        }
        public void mcz_logoff()
        {
            //if (isConnected)
            //{
                cmdType = MetaCOMMAND.NULL;
                dcount_metainfo = 0;
                KillTimer(1);
            //}
        }


        // ------------------------
        // Timer
        // ------------------------
        //public void TimerEvent500(object source, EventArgs e)
        public void TimerEvent10()
        {
            // 10ms timer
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
                    if (dcount_frequency > 0)
                    {
                        dcount_frequency++;
                        if (dcount_frequency > 5)
                        {
                            dcount_frequency = 0;
                            EndScanning();
                        }
                    }

                    if (sdelay > 0) sdelay++;
                    if (sdelay > sdelay_limit)
                    {
                        sdelay = 0;
                        sdelay_limit = 5;

                        cmdType = MetaCOMMAND.SERIAL;

                        SetTimer(2, 1000);
                        // SendMetaInfoRequest(cmdType);
                        // OnConnected?.Invoke(ch);
                    }

                }

            }

            if (t002.enable)
            {
                t002.tick++;
                if (t002.tick >= t002.limit)
                {
                    t002.tick = 0;

                    KillTimer(2);
                    SendMetaInfoRequest(cmdType);
                }
            }

            if (t003.enable)
            {
                t003.tick++;
                if (t003.tick >= t003.limit)
                {
                    t003.tick = 0;

                    KillTimer(2);
                    KillTimer(3);
                    SendStart();
                }
            }
        }


        public void SetTimer(int nid, int intv)
        {
            intv = (int)((double)intv / 100.0); // 100ms --> 1 tick
            if (intv < 1) intv = 1;

            switch (nid)
            {
                case 1: t001 = new mtTimerVar(true, intv, 0); break;
                case 2: t002 = new mtTimerVar(true, intv, 0); break;
                case 3: t003 = new mtTimerVar(true, intv, 0); break;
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
                case 2: t002.Reset(); break;
                case 3: t003.Reset(); break;
            }
        }

        private void CancelConnect()
        {
            KillTimer(1);
            cmdType = MetaCOMMAND.NULL;
            dcount_metainfo = 0;
            response = false;
        }

        public void SendNACK()
        {
            //if (m_serial.isConnected)
            if (isConnected)
            {
                SerialWrite(resendpkt);
            }
        }

        // a1a
        public void SendMetaInfoRequest(MetaCOMMAND ctype)
        {
            bool doact = true;
            if (isConnected)
            {
                byte[] pstart = new byte[] { 0x53, 0x54, 0x41, 0x45, 0x44 };

                switch (ctype)
                {
                    case MetaCOMMAND.SERIAL:
                        //dispConnect(" Get Serial Number..");
                        pstart[2] = 0x52; // (byte)'R';
                        
                        break;

                    case MetaCOMMAND.MODEL:
                        //dispConnect(" Get Model Info..");
                        pstart[2] = 0x4D; // (byte)'M';
                        break;

                    case MetaCOMMAND.VERSION:
                        //dispConnect(" Get Version Info..");
                        pstart[2] = 0x56; // (byte)'V';
                        break;

                    default:
                        doact = false;
                        break;
                }

                string rmsg = BitConverter.ToString(pstart).Replace("-", " ");
                WriteLog("  >> " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", Meta, " + rmsg);

                if (doact)
                {
                    metacmdpkt = new byte[pstart.Length];
                    Buffer.BlockCopy(pstart, 0, metacmdpkt, 0, pstart.Length);

                    sdelay = 1;
                    sdelay_limit = 5;
                    SerialWrite(pstart);

                    cmdType = ctype;
                }

                sdelay_count++;
                if (sdelay_count > 12)
                {
                    // --------------------------------
                    // 1분동안 연결 안되면, 다음스텝으로
                    // --------------------------------
                    sdelay = 0;
                    StopSerial();
                    
                    OnStepEnd?.Invoke(ch);                    
                }
            }
        }

        public void SendStartByTimer(int msec)
        {
            SetTimer(3, msec);
        }

        public void SendStart()
        {
            if (isConnected) // if (m_serial.isConnected)
            {
                //                             S    T     S     1    A/B   3/6    0/1  1-9    E    D
                // byte[] pstart = new byte[] { 0x53, 0x54, 0x53, 0x31, 0x41, 0x33, 0x30, 0x31, 0x45, 0x44 };
                //                             S    T     S     1    A/B   3/6    0/1/2   1-9     01~29      E     D
                byte[] pstart = new byte[] { 0x53, 0x54, 0x53, 0x31, 0x41, 0x33, 0x30, 0x31, 0x30, 0x30, 0x45, 0x44 };

                //m_curstr = cb_testcurrent.Text;
                m_strcurrent = "0.4A";
                switch (m_testcurrent)
                {
                    case MCZ_TESTCURRENT.A400ms: m_strcurrent = "2A"; break; // "0.2A"; break; // "0.4A"; break;
                    case MCZ_TESTCURRENT.A200ms: m_strcurrent = "2A"; break; // // "0.2A"; break;
                    case MCZ_TESTCURRENT.A40ms: m_strcurrent = "0.4A"; break;
                    case MCZ_TESTCURRENT.A20ms: m_strcurrent = "0.2A"; break;
                }

                pstart[3] += (byte)m_testcurrent;  // Test Current
                pstart[4] += (byte)m_testvoltage;  // Test Voltage
                if (m_testdecade == MCZ_DECADE.DECADE_6) pstart[5] = 0x36;  // Decade
                else pstart[5] = 0x33;

                // a1a
                //if (cb_freq.Items.Count > 21) pstart[6] += (byte)1;
                //else pstart[6] += (byte)0;  // Frequency, 임시로 0 사용. 후에 주파수 리스트로 변경해야 함.
                if (m_acirtype == FREQTYPE.SPECTRUM)
                {
                    pstart[6] = (byte)(0x30 + (byte)m_freqrange);  // '0', '1' for Spectrum

                    pstart[8] = 0x30;
                    pstart[9] = 0x30;

                }
                else
                {
                    pstart[6] = 0x32;  // '2' for single

                    pstart[8] = (byte)(0x30 + (byte)(m_freqsingle + 1) / 10);
                    pstart[9] = (byte)(0x30 + (byte)(m_freqsingle + 1) % 10);
                }


                pstart[7] += (byte)m_testdelay;  // Delay

                m_idx = 0;

                dcount_frequency = 0;

                MeasureData.Reset();

                STime = DateTime.Now;
                GapTime = DateTime.Now;

                resendpkt = new byte[pstart.Length];
                Buffer.BlockCopy(pstart, 0, resendpkt, 0, pstart.Length);

                Onscanning = true;
                starttime = DateTime.Now;

                string rmsg = BitConverter.ToString(pstart).Replace("-", " ");
                WriteLog("  >> " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", Scanning, " + rmsg);

                SerialWrite(pstart);              

                dcount_start = 1;


                sdelay = 1;
                sdelay_limit = 240;  // 4분
                sdelay_count = 0;
            }
        }

        //public void SendStop()
        //{
        //    if (isConnected)
        //    {
        //        dcount_stop = 1;

        //        byte[] pstart = new byte[] { 0x53, 0x54, 0x54, 0x45, 0x44 };

        //        resendpkt = new byte[pstart.Length];
        //        Buffer.BlockCopy(pstart, 0, resendpkt, 0, pstart.Length);

        //        SerialWrite(pstart);
        //    }

        //    cmdType = MetaCOMMAND.NULL;
        //    CloseLog();

        //    KillTimer(1);
        //}
    }
}
