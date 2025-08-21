using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Net;
using System.Net.Sockets;
using MinTech.Device.ZIM.Packets;
using MinTech.Device.ZIM;
//using Multimedia;


namespace MinTech.ABTClass
{
    class cls_devMBT
    {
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


        int _lastGetItem = 0;
        public int LastItemIndex
        {
            get {return _lastGetItem;}
        }

        // ----------------------------------------------------------
        // 
        // ----------------------------------------------------------
        int ch = 0;  // 실제 번호는 1부터임.
        public int MBT_CH_NO
        {
            get { return ch; }
            set { ch = value; }
        }

        ABT.Mainframe m_frmMain;

        private MinTech.Device.ZIM.CommObj dAcia = new CommObj();

        private string m_logpath =  "";
        public string datalog_path
        {
            get { return m_logpath; }
            set { m_logpath = value; }
        }
        private StreamWriter w_logstream = null;

        public bool isConnected = false;

        // ------------------------------------------------------
        // Step End Event
        // ------------------------------------------------------
        public delegate void RaiseStepEndEventHandler(int pch);  // , ABT.Mainframe.DeViceTyPe m_dvtype
        public RaiseStepEndEventHandler OnStepEnd = null;

        // ------------------------------------------------------
        // Connect Error (Communication Error) Event
        // ------------------------------------------------------
        public delegate void RaiseComErrorEventHandler(int pch);  // ABT.Mainframe.DeViceTyPe m_dvtype
        public RaiseComErrorEventHandler OnCommunicationError = null;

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
        public ReadPacketEventHandler OnReadMBTData = null;

        // ------------------------------------------------------
        // Read Temp
        // ------------------------------------------------------
        public delegate void ReadTempEventHandler(int ch, float ftemp);
        public ReadTempEventHandler OnReadTemperature = null;

        // ------------------------------------------------------
        // Properties
        // ------------------------------------------------------
        private string strTCPip = "192.168.0.215";
        [Category("MinTech Attributes")]
        public string strTCPIP
        {
            get { return strTCPip; }
            set
            {
                strTCPip = value;
            }
        }

        private string strTCPport = "2000";
        [Category("MinTech Attributes")]
        public string strTCPPort
        {
            get { return strTCPport; }
            set
            {
                strTCPport = value;
            }
        }

        public enum ACIAMEAsureStatus { CHECK_Idle, STOP_Measure, WRITE_Cond, START_Measure, RESET_FPGA_ON, RESET_FPGA_OFF }

        public struct AciaControl
        {
            public bool enable; // true - Start measure, false - Don't need
            public ACIAMEAsureStatus status;   // 0 - initial, 1 - stop measure, 2 - start measure
            public int timer;   // 500ms counter - 2초, 1초 제어 위해 사용
            public int i_timer; // 0 ~ limit
            public int limit;   // 500ms timer count limit : count / 2 = seconds

            public void Reset()
            {
                enable = false;
                status = ACIAMEAsureStatus.CHECK_Idle;
                timer = 0;
                i_timer = 0;
                limit = 0;
            }

            public void makeEnable(int m_limit)
            {
                enable = true;

                status = ACIAMEAsureStatus.CHECK_Idle;
                i_timer = 0;
                limit = m_limit;
            }

            public void changeStatus(ACIAMEAsureStatus m_status)
            {
                status = m_status;
                timer = 0;
            }
        };
        private AciaControl m_ctrlAcia = new AciaControl();

        public struct ACIAMeasureResultData
        {
            public int Mode;
            public float Voltage;
            public float Temp;

            public double freq;
            public double RE;
            public double IM;
            public double Mag;  // ghbaik
            public double Ph;  // ghbaik

            public float Rs;
            public float Rct;
            public float Cdl;

            public void Reset()
            {
                Mode = 0x00;
                Voltage = 0.0f;
                Temp = 0.0f;

                freq = 0;
                RE = 0;
                IM = 0;
                Mag = 0;
                Ph = 0;

                Rs = 0.0f;
                Rct = 0.0f;
                Cdl = 0.0f;
            }
        };

        public struct ACIAMeasureIntermediateData
        {
            public float eltime;
            public int Mode;
            public int CurrentNo;
            public int TotalNo;
            public float Voltage;
            public float Temp;
            public double Hz;
            //public float    Hz;
            public float Re;
            public float Im;
            public float Mag;
            public float Ph;

            public float Curr;      // p4p

            //public ACIAMeasureIntermediateData(float peltime, int pMode, int pCurrentNo, int pTotalNo, float pVoltage, float pTemp, 
            //                                   float pHz, float pRe, float pIm, float pBe, float pPh)
            //public ACIAMeasureIntermediateData(float peltime, int pMode, int pCurrentNo, int pTotalNo, float pVoltage, float pTemp,
            //                                   double pHz, float pRe, float pIm, float pBe, float pPh, )
            //{
            //    eltime = peltime;
            //    Mode = pMode;
            //    CurrentNo = pCurrentNo;
            //    TotalNo = pTotalNo;
            //    Voltage = pVoltage;
            //    Temp = pTemp;
            //    Hz = pHz;
            //    Re = pRe;
            //    Im = pIm;
            //    Mag = pBe;
            //    Ph = pPh;
            //}

            public void Reset()
            {
                eltime = 0.0f;
                Mode = 0x00;
                CurrentNo = 0x00;
                TotalNo = 0x00;
                Voltage = 0.0f;
                Temp = 0.0f;
                Hz = 0.0f;
                Re = 0.0f;
                Im = 0.0f;
                Mag = 0.0f;
                Ph = 0.0f;
                Curr = 0;  // p4p
            }
        }


        public ACIAMeasureResultData MeasureData = new ACIAMeasureResultData();

        // ----------------------------------------------------------
        //
        // ----------------------------------------------------------

        public enum EmACIA_Mode { ACIA_SINGLE = 0, ACIA_SPECTRUM };
        // ---------------------------------------
        // MBT1000 STatus
        // 0 : spectrum
        // 1 : single
        // ---------------------------------------
        public int m_mbt1000status = (int) EmACIA_Mode.ACIA_SINGLE; 

        private static st_zim_eis_status meis_status = new st_zim_eis_status();

        private const int CNT_FreqCountMAX = 50; //31;
        private int CNT_FreqCount = 29;

        public st_zim_eis_item[] meis_item = new st_zim_eis_item[DeviceConstants.MAX_EIS_FREQ_CNT];

        private st_zim_eis_cond meis_cond = new st_zim_eis_cond(0);
        private bool[] meis_sucess = new bool[DeviceConstants.MAX_EIS_FREQ_CNT];  // new

        public ChannelStatus ChStatus = new ChannelStatus();
        public ZParameters zParameters = new ZParameters();

        private int stepnoAcia = 0;

        private int m_maxstepAcia = 29;

        public EmACIA_Mode m_modeAcia = EmACIA_Mode.ACIA_SPECTRUM;
        // p5p
        public double mbt_startfreq = 4000;
        public double mbt_endfreq = 0.1;
        public int mbt_density = 6;
        public int mbt_delay = 12;
        public cls_stepInfo.CurrentRange mbt_Irange = cls_stepInfo.CurrentRange.I400mA;
        public int mbt_skipcycle = 1;

        public DateTime start_time;
        public DateTime end_time;

        private bool completedAcia = false;
        private bool RetAciaresult = true;
        //private DateTime ACIAStamp = DateTime.Now;
        //public int[] AciaGraphIndex = new int[2] { 0, 0 };
        private int AciaCompleteCounter = 0;
        private bool AciaRebootEnable = true;

        private st_mbt_temp mbt_temp = new st_mbt_temp();
        private st_mbt_inst_info mbt_Inst_Info = new st_mbt_inst_info();


        // -----------------------------------------------------------
        // Timer
        // -----------------------------------------------------------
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
        private mtTimerVar t001_InvokeRead = new mtTimerVar(false, 1, 0);
        //private Multimedia.Timer Timer100ms = new Multimedia.Timer();

        // -----------------------------------------------------------
        //
        // -----------------------------------------------------------
        // ------------------------------------------------------
        // Constructor, Distructor
        // ------------------------------------------------------        
        public cls_devMBT(int mch, ABT.Mainframe mfrm)
        {
            m_frmMain = mfrm;
            ch = mch;

            //m_logpath =  Application.StartupPath + "\\log\\default_path";

            MeasureData.Reset();

            mfrm.OnTick100ms += TimerEvent100;
            mfrm.OnTick10ms += TimerEvent10;

            
        }
        ~cls_devMBT()
        {
            DisCoNnect();
            CloseLog();
        }

        // --------------------------------------------------
        // Timer
        // --------------------------------------------------
        // ------------------------------------------------
        // 
        // ------------------------------------------------
        private void SetTimer(int nid, int intv)
        {
            intv = (int)((double)intv / 100);  // 100ms --> 1 tick
            if (intv < 1) intv = 1;            // default : 100ms

            switch (nid)
            {
                case 1: t001_InvokeRead = new mtTimerVar(true, intv, 0); break;
            }
        }

        // ----------------------------------------
        //
        // ----------------------------------------
        private void KillTimer(int nid)
        {
            switch (nid)
            {
                case 1: t001_InvokeRead.Reset(); break;
            }
        }

        //private void TimerEvent100(object source, EventArgs e)
        private void TimerEvent10()
        {

        }
        private void TimerEvent100()
        {

            // -----------------------------
            // 
            // -----------------------------
            if (t001_InvokeRead.enable)
            {
                t001_InvokeRead.tick++;
                if (t001_InvokeRead.tick >= t001_InvokeRead.limit)
                {
                    t001_InvokeRead.tick = 0;
                    // --------------------------------
                    // ACIA Measure
                    // --------------------------------
                    MeasureACIRData();
                }

                if (completedAcia)
                {
                    KillTimer(1);
                    t001_InvokeRead.Reset();
                }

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

            string fldpath = Application.StartupPath + "\\device\\ACIAMBT\\" + DateTime.Now.ToString("yyyy_MM_dd");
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
            fldpath = fldpath + "\\AciaMBT_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_Ch" + (ch + 1).ToString("D2") + ".aci";
            w_logstream = new StreamWriter(fldpath, true, System.Text.Encoding.UTF8);

            MessageOut("Created at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            MessageOut("IP Address = " + strTCPIP);
            MessageOut("-------------------------------------------------");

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

        // ------------------------------------------------
        // 
        // ------------------------------------------------
        //private void WriteLog(string m_logstring)
        //{
        //    if (w_logstream == null) { OpenLog(); }
        //    if (w_logstream != null)
        //    {
        //        w_logstream.WriteLine(m_logstring);
        //        w_logstream.Flush();
        //    }
        //}


        // ------------------------------------------------------------------------
        // Communication
        // ------------------------------------------------------------------------
        // ---------------------------------------
        // 127.0.0.1  --> [127][0][0][1]
        // ---------------------------------------
        private byte[] GetIPAddressBytes(string parmipstr)
        {
            int mint;
            string ipstr;

            char[] mdot = new char[] { '.' };
            byte[] b_ip = new byte[4] { 0x00, 0x00, 0x00, 0x00 };

            ipstr = parmipstr;
            for (int i = 0; i < 3; i++)
            {
                int mstart = ipstr.IndexOfAny(mdot, 0);
                if (mstart < 1) mstart = ipstr.Length;
                string msub = ipstr.Substring(0, mstart);

                if (Int32.TryParse(msub, out mint))
                {
                    b_ip[i] = (byte)mint;
                }
                else
                {
                    b_ip[0] = 0x00;
                }
                ipstr = ipstr.Substring(mstart + 1);
            }

            if (Int32.TryParse(ipstr, out mint))
            {
                b_ip[3] = (byte)mint;
            }
            else
            {
                b_ip[3] = 0x00;
            }

            return (b_ip);
        }
        // ------------------------------------------------
        // 
        // ------------------------------------------------
        public async void CONnect()
        {
            dAcia = new MinTech.Device.ZIM.CommObj();

            // ---- MBT 1000 for Test -------------
            // ip : 192.168.0.218
            // ip : 192.168.0.220
            // port : 2000
            // -------------------------------------
            int tport = 2000;
            dAcia.mConnTargetCfg.IpAddress = GetIPAddressBytes(strTCPip);
            Int32.TryParse(strTCPport, out tport);
            dAcia.mConnTargetCfg.Port = tport;

            isConnected = false;

            if (!ServerAlive(strTCPip, tport))
            {
                OnIsNotConnected?.Invoke(ch);
                return;
            }

            //if (!dAcia.Connect())
            if (!(await Task.Run(() => dAcia.Connect())))
            {
                isConnected = false;
                OnIsNotConnected?.Invoke(ch);  // ABT.Mainframe.DeViceTyPe.cycler_ABT
            }
            else
            {
                isConnected = true;
                MeasureData.Reset();
                OnConnected?.Invoke(ch);  // ABT.Mainframe.DeViceTyPe.cycler_ABT
            }

            return; // (isConnected);
        }

        // --------------------------------------------
        // 
        // --------------------------------------------
        public bool DisCoNnect()
        {

            if (isConnected)
            {
                if (dAcia != null)
                {
                    int tport = 2000;

                    if (ServerAlive(strTCPIP, tport))
                    {
                        dAcia.DisConnect();
                    }
                }

                // -
                isConnected = false;
                CloseLog();
            }

            //OnDisconnected?.Invoke(ch);  // ABT.Mainframe.DeViceTyPe.cycler_ABT
            return true;
        }

        public bool ServerAlive(string hsname, int ipaddr)
        {
            try
            {
                var ping = new System.Net.NetworkInformation.Ping();
                //var reply = ping.Send(hsname, ipaddr);
                var reply = ping.Send(hsname, 100);     // 300ms
                if (reply.Status == System.Net.NetworkInformation.IPStatus.Success)
                {
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
        
        // ---------------------------------------------------
        // 
        // ---------------------------------------------------
        public void BuildFrequency(double start, double end, int density)
        {
            ZParameters zparam = new ZParameters();
            List<double> ret = new List<double>();
            double local_init = 0;
            double loacl_end = 0;

            if (start > 1000)
            {
                local_init = 10000;
            }
            else if (start > 100)
            {
                local_init = 1000;
            }
            else if (start > 10)
            {
                local_init = 100;
            }
            else if (start > 1)
            {
                local_init = 10;
            }
            else if (start > 0.1)
            {
                local_init = 1;
            }
            else if (start > 0.01)
            {
                local_init = 0.1;
            }
            else
            {
                local_init = 0.01;
            }

            if (end >= 1000)
            {
                loacl_end = 1000;
            }
            else if (end >= 100)
            {
                loacl_end = 100;
            }
            else if (end >= 10)
            {
                loacl_end = 10;
            }
            else if (end >= 1)
            {
                loacl_end = 1;
            }
            else if (end >= 0.1)
            {
                loacl_end = 0.1;
            }
            else if (end >= 0.01)
            {
                loacl_end = 0.01;
            }

            {
                if (m_modeAcia != EmACIA_Mode.ACIA_SINGLE)
                {
                    zparam.InitialFrequency = local_init;  // p5p
                    List<double> tmpList = zparam.BuildFrequencies(local_init, loacl_end, density, 1);
                    ret.Add(start);
                    foreach (double db in tmpList)
                    {
                        if (db < start && db > end)
                        {
                            if (db == 10) ret.Add(9);
                            else ret.Add(db);
                        }
                    }
                    ret.Add(end);

                    CNT_FreqCount = ret.Count(); 
                    meis_item = new st_zim_eis_item[CNT_FreqCount];

                    for (int i = 0; i < CNT_FreqCount; i++)
                    {
                        meis_item[i].info.freq = ret[i];
                    }

                    m_maxstepAcia = CNT_FreqCount; 

                    // -------------------------------------
                    //
                    // --------------------------------------
                    meis_sucess = new bool[CNT_FreqCount]; // fcount1]; //[CNT_FreqCount];
                    for (int i = 0; i < meis_sucess.Length; i++) meis_sucess[i] = false;
                }
                else
                {
                    meis_item = new st_zim_eis_item[1];

                    meis_item[0].info.freq = start;  //1000.0; // 330.0;
                    m_maxstepAcia = 1;

                    // -------------------------------------
                    //
                    // --------------------------------------
                    meis_sucess = new bool[CNT_FreqCount];
                    meis_sucess[0] = false;
                }
            }
            ChStatus.CalibMode = 0;
        }

        // ---------------------------------------------------
        // 0 - single
        // 1 - spectrum
        // kona_fix : 10Hz --> 9Hz로 조정
        // ---------------------------------------------------
        public void StartACIR(double _m_sfreq, double _m_efreq, int _m_density, cls_stepInfo.CurrentRange _m_irange, int _m_scycle, int _m_delay, bool kona_fix)
        {
            #region

            mbt_startfreq = _m_sfreq;
            mbt_endfreq = _m_efreq;
            mbt_density = _m_density;
            mbt_Irange = _m_irange;
            mbt_skipcycle = _m_scycle;
            mbt_delay = _m_delay;

            start_time = DateTime.Now;

            if (mbt_startfreq != mbt_endfreq)
            {
                m_modeAcia = EmACIA_Mode.ACIA_SPECTRUM; //aakk,201908                        
                m_mbt1000status = 0;

                //BuildFrequency(mbt_startfreq, mbt_endfreq, mbt_density);

                //ACIAisTested = true;
                //ACIAisInserted++;

                // ----------------------------------------------
                // Define Charge OR Discharge
                // ----------------------------------------------
                //pOrder = CurrentNo;
                //pFqc1 = 0.0f;
                //dispNo = CurrentNo;
                //stepNumber = mtControlData.CurrentSequence[pOrder].StepNo;
                //iPos = 0;

                // ----------------------------------------------
                // to here
                // ----------------------------------------------
            }
            else
            {
                m_modeAcia = EmACIA_Mode.ACIA_SINGLE;
                m_mbt1000status = (int)EmACIA_Mode.ACIA_SINGLE;

                //BuildFrequency(mbt_startfreq, mbt_startfreq, mbt_density);
            }

            #endregion

            if (dAcia != null)
            {
                OpenLog();

                MeasureData.Reset();

                SendStartMeasureACIA(kona_fix);
                
                SetTimer(1, 200);
            }

        }

        // ---------------------------------------------------
        // ACIA - Approximation Start
        // ---------------------------------------------------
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

        // ---------------------------------------------------
        // ACIA - Approximation End
        // ---------------------------------------------------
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

        // ---------------------------------------------------
        // ACIA 1
        // ---------------------------------------------------
        private float GetCurrentValue(ushort enum_current)
        {
            float m_cstr = 0;

            switch (enum_current)
            {
                case 0:
                    m_cstr = 2000;
                    break;

                case 1:
                    m_cstr = 400;
                    break;

                case 2:
                    m_cstr = 200;
                    break;

                case 3:
                    m_cstr = 40;
                    break;

                case 4:
                    m_cstr = 20;
                    break;

                case 5:
                    m_cstr = 4;
                    break;

                case 6:
                    m_cstr = 2;
                    break;

                case 7:
                    m_cstr = 0.4f;
                    break;

                default:
                    m_cstr = 400;
                    break;
            }

            return m_cstr;
        }
        private string GetCurrentString(ushort enum_current)
        {
            string m_cstr = "";

            switch (enum_current)
            {
                case 0:
                    m_cstr = "2";
                    break;

                case 1:
                    m_cstr = "0.4"; // "400";
                    break;

                case 2:
                    m_cstr = "0.2"; // "200";
                    break;

                case 3:
                    m_cstr = "0.04";  //(40 / 1000).ToString(); // "40";
                    break;

                case 4:
                    m_cstr = "0.02"; // "20";
                    break;

                case 5:
                    m_cstr = "0.004"; // "4";
                    break;

                case 6:
                    m_cstr = "0.002"; // "2";
                    break;

                case 7:
                    m_cstr = "0.0004";
                    break;

                default:
                    m_cstr = "???";
                    break;
            }

            return m_cstr;
        }

        private void ReadMbtTemp()
        {
            RetAciaresult = dAcia.ReadData(ref mbt_temp);
        }

        //public struct stru_acir
        //{
        //    public double freq;
        //    public double real;
        //    public double img;
        //}

        // start : base 1 ~ 
        //public void GetItemList(int start_item, int end_item, stru_acir[] mbtresult)
        //{
        //    int arsize = 0;
        //    if (_lastGetItem > 0)
        //    {
        //        if (end_item > _lastGetItem) { arsize = _lastGetItem - start_item + 1; }
        //        else { arsize = end_item - start_item + 1; }
        //    }

        //    mbtresult[0].freq = -1;
        //    mbtresult[0].real = 0;
        //    mbtresult[0].img = 0;

        //    try
        //    {
        //        if (arsize > 1)
        //        {
        //            if (start_item < 1) start_item = 1;
        //            for (int i = 0; i < arsize; i++)
        //            {

        //                try
        //                {
        //                    mbtresult[i].freq = meis_item[i + start_item - 1].info.freq;
        //                    mbtresult[i].real = meis_item[i + start_item - 1].zdata.real;
        //                    mbtresult[i].img = meis_item[i + start_item - 1].zdata.img;
        //                }
        //                catch { }
        //            }
        //        }
        //    }
        //    catch { }
            
        //}

        public void ReceiveACIAData(int currentphaseno)
        {

            int CurrentNo, TotalNo;   // base = 0
            string str_rs = "", str_rct = "", str_cdl = "";

            CurrentNo = currentphaseno - 1;
            TotalNo = currentphaseno;

            if (m_modeAcia == EmACIA_Mode.ACIA_SINGLE) TotalNo = 1;
            else TotalNo = CNT_FreqCount;

            MeasureData.Voltage = (float)meis_item[CurrentNo].info.vdc.begin; // .end;
            MeasureData.Temp = (float)mbt_temp.temp;

            if (completedAcia)
            {
                #region
                KillTimer(1);
                ChStatus.CalibMode = 0;

                try
                {
                    MeasureData.Mode = (byte)m_modeAcia;
                }
                catch
                {
                    MeasureData.Voltage = 0.0f;
                    MeasureData.Temp = 0.0f;
                }

                double[] freqli = new double[TotalNo];
                double[] relist = new double[TotalNo];
                double[] imlist = new double[TotalNo];
                double[] result = new double[6] { 0, 0, 0, 0, 0, 0 };
                for (int i = 0; i < TotalNo; i++)
                {
                    freqli[i] = meis_item[i].info.freq;
                    relist[i] = meis_item[i].zdata.real;
                    imlist[i] = meis_item[i].zdata.img;
                }


                end_time = DateTime.Now;

                // aakk,201908
                // Spectrum 일때만 실행하도록 수정
                if (m_mbt1000status == 0)
                {
                    int start_index = Approximation_calc_starting(imlist);
                    int end_index = Approximation_calc_ending(start_index, relist, imlist);

                    MeasureData.Rs = 0.0f;
                    MeasureData.Rct = 0.0f;
                    MeasureData.Cdl = 0.0f;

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
                        calc_nyquist(TotalNo, start_index - 1, end_index - 1, freqli, relist, imlist, result);
                        if ((result[0] < 0) || (result[1] < 0) || (result[2] < 0))
                        {
                            // "Result Value : Out of Range";
                        }
                        else
                        {
                            MeasureData.Rs = (float)result[0];
                            MeasureData.Rct = (float)result[1];
                            MeasureData.Cdl = (float)result[2];
                        }
                    }

                    if (float.IsNaN(MeasureData.Rs))
                    {
                        MeasureData.Rs = 0.0f;
                        str_rs = "NaN";
                    }

                    if (float.IsNaN(MeasureData.Rct))
                    {
                        MeasureData.Rct = 0.0f;
                        str_rct = "NaN";
                    }


                    if (float.IsNaN(MeasureData.Cdl))
                    {
                        MeasureData.Cdl = 0.0f;
                        str_cdl = "NaN";
                    }


                    // ---------------------------------------
                    // Save ACIA Graph
                    // ---------------------------------------
                        
                    try
                    {                        
                        DirectoryInfo di = new DirectoryInfo(m_logpath);
                        if (di.Exists == false)
                        {
                            di.Create();
                        }
                        
                        string lfName = m_logpath + "\\aciaMBT_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_Ch" + (ch + 1).ToString() +  "_AciaTestResult.csv";

                        System.Text.RegularExpressions.Regex rgx = new System.Text.RegularExpressions.Regex("[^a-zA-Z0-9 -]");
                        string msg = "";
                        string msg2 = "", msg3 = "";
                        using (StreamWriter alogsw = new StreamWriter(lfName, true, System.Text.Encoding.UTF8))
                        {
                            msg = "Instrument Information"; alogsw.WriteLine(msg);
                            msg = ", Model, Serial No"; alogsw.WriteLine(msg);

                            msg2 = rgx.Replace(mbt_Inst_Info.ToModelStr(), "");
                            msg3 = rgx.Replace(mbt_Inst_Info.ToSerial_noStr(), "");
                            msg = ", " + msg2.Replace(" ", "") + ", " + msg3.Replace(" ", ""); alogsw.WriteLine(msg);

                            //msg = ", " + mbt_Inst_Info.ToModelStr() + ", " + mbt_Inst_Info.ToSerial_noStr(); alogsw.WriteLine(msg);
                            msg = " "; alogsw.WriteLine(msg);

                            msg = "Measuring Time"; alogsw.WriteLine(msg);
                            msg = ",Start, End, Duration(sec)"; alogsw.WriteLine(msg);
                            msg = "," + start_time.ToString("yyyy-MM-dd HH:mm:ss");
                            msg = msg + "," + end_time.ToString("yyyy-MM-dd HH:mm:ss");
                            TimeSpan ts = end_time - start_time;

                            msg = msg + "," + ts.TotalSeconds.ToString();
                            alogsw.WriteLine(msg);
                            msg = " "; alogsw.WriteLine(msg);

                            msg = "Measuring Conditions"; alogsw.WriteLine(msg);
                            msg = ",Alternating Current(A), Skip Cycles, Max Delay(sec)"; alogsw.WriteLine(msg);

                            msg = "," + GetCurrentString(meis_item[0].info.iacrng) + ",2,12"; alogsw.WriteLine(msg);

                            msg = " "; alogsw.WriteLine(msg);

                            msg = "Measurement Result"; alogsw.WriteLine(msg);
                            msg = ", No, Time(sec), Freq(Hz), Z_re(mOhm), Z_im(mOhm), Z_mag(mOhm), Z_phase(deg.), Vdc(V), Temp(C)"; alogsw.WriteLine(msg);

                            ACIAMeasureIntermediateData[] ACIAMeasureIntermediateData = new ACIAMeasureIntermediateData[CNT_FreqCount];
                            for (int i = 0; i < CNT_FreqCount; i++)
                            {
                                ACIAMeasureIntermediateData[i].Reset();
                            }
                            
                            int idatamax = ACIAMeasureIntermediateData.Length;
                            ACIAMeasureIntermediateData aimd = new ACIAMeasureIntermediateData();

                            int nOrder = 1;
                            for (int i2 = 0; i2 < idatamax; i2++)
                            {
                                aimd.Reset();
                                aimd.CurrentNo = i2 + 1;
                                aimd.TotalNo = idatamax;

                                aimd.eltime = (float)(meis_item[i2].info.msEnd - meis_item[i2].info.msBegin) / 1000.0f;
                                aimd.Mode = (byte)m_modeAcia;
                                aimd.Voltage = (float)meis_item[i2].info.vdc.begin; //.end;
                                aimd.Temp = (float)meis_item[i2].info.rtd.end;

                                aimd.Hz = meis_item[i2].info.freq;
                                aimd.Re = (float)meis_item[i2].zdata.real;
                                aimd.Im = (float)meis_item[i2].zdata.img;
                                aimd.Mag = (float)meis_item[i2].zdata.mag;
                                aimd.Ph = (float)meis_item[i2].zdata.phase;

                                // p4p
                                aimd.Curr = GetCurrentValue(meis_item[0].info.iacrng);

                                ACIAMeasureIntermediateData[i2] = aimd;

                                if (aimd.Voltage != 0.0f)
                                {
                                    //if (ACIAisInserted == 1)
                                    //{
                                    //    // Nyquist를 위한 값이므로, 최초 한번만 기록한다.
                                    //    InsertACIASTepData(ch, aimd);
                                    //}

                                    aimd.Re *= 1000.0f;
                                    aimd.Im *= 1000.0f;
                                    aimd.Mag *= 1000.0f;
                                    msg = "," + nOrder.ToString() + "," + aimd.eltime.ToString("F3") + "," + aimd.Hz.ToString("F6") + "," +
                                            aimd.Re.ToString("F10") + "," + aimd.Im.ToString("F10") + "," + aimd.Mag.ToString("F10") + "," +
                                            aimd.Ph.ToString("F5") + "," + aimd.Voltage.ToString("F5") + "," + aimd.Temp.ToString("F2");
                                    alogsw.WriteLine(msg);
                                    nOrder++;
                                }
                            }

                            msg = " "; alogsw.WriteLine(msg);
                            msg = "Value of Circuit Elements"; alogsw.WriteLine(msg);
                            msg = ",Rs(mOhm),Rct(mOhm),Cdl(F),Approx Start,Approx End"; alogsw.WriteLine(msg);

                            if (str_rs != "NaN")
                            {
                                str_rs = (MeasureData.Rs * 1000.0f).ToString("F6");
                            }

                            if (str_rct != "NaN")
                            {
                                str_rct = (MeasureData.Rct * 1000.0f).ToString("F6");
                            }

                            if (str_cdl != "NaN")
                            {
                                str_cdl = (MeasureData.Cdl / 1000.0f).ToString("F6");
                            }

                            msg = "," + str_rs + "," + str_rct + "," + str_cdl + "," + start_index.ToString() + "," + end_index.ToString();

                            alogsw.WriteLine(msg);
                        }

                    }
                    catch //(Exception ex)
                    {
                        //Trace.WriteLine(ex.Message);
                    }
                }

                CloseLog();

                MeasureData.Reset();

                DisCoNnect();

                OnStepEnd?.Invoke(ch);  // ABT.Mainframe.DeViceTyPe.cycler_ABT,

                //boolACIAisTesting = false;
                #endregion
            }
            else
            {
                #region
                // aakk,201908
                // SPECTRUM 일때만 실행하도록 수정함.
                //if (m_mbt1000status == 0)
                //{
                //    m_frmMain.m_frmDiag2nd.mtNyquistGraph1.mtCurNyquistIndex = 0;
                //    m_frmMain.m_frmDiag2nd.mtNyquistGraph1.ClearLists();

                //    // p6p
                //    //int ntpno = m_frmMain.m_batteryTyNo;
                //    //m_frmMain.m_frmDiag2nd.mtNyquistGraph1.SetDefaultList(ntpno);
                //    //m_frmMain.m_frmDiag2nd.mtNyquistGraph1.mtCurNyquistIndex = 1;

                //    m_frmMain.m_frmDiag2nd.mtBodeGraph1.ClearLists();
                //    m_frmMain.m_frmDiag2nd.mtBodeGraph2.ClearLists();
                //    for (int i = 0; i <= CurrentNo; i++)
                //    {
                //        if (ch == 0)
                //        {
                //            m_frmMain.m_frmDiag2nd.mtNyquistGraph1.AddList(meis_item1[i].zdata.real, meis_item1[i].zdata.img);
                //            m_frmMain.m_frmDiag2nd.mtBodeGraph1.AddList(meis_item1[i].info.freq, meis_item1[i].zdata.mag, meis_item1[i].zdata.phase);
                //            m_frmMain.m_frmDiag2nd.mtBodeGraph2.AddList(meis_item1[i].info.freq, meis_item1[i].zdata.mag, meis_item1[i].zdata.phase);
                //        }
                //        else
                //        {
                //            m_frmMain.m_frmDiag2nd.mtNyquistGraph1.AddList(meis_item2[i].zdata.real, meis_item2[i].zdata.img);
                //            m_frmMain.m_frmDiag2nd.mtBodeGraph1.AddList(meis_item2[i].info.freq, meis_item2[i].zdata.mag, meis_item2[i].zdata.phase);
                //            m_frmMain.m_frmDiag2nd.mtBodeGraph2.AddList(meis_item2[i].info.freq, meis_item2[i].zdata.mag, meis_item2[i].zdata.phase);
                //        }
                //    }
                //}
                //UI_MBC500_ACIAMeasureIntermediateAck(ch,MeasureData);
                #endregion
            }


        }

        // ---------------------------------------------------
        // aakk, defined newly
        // return :
        //        true : Normal
        //        false : Retry
        // ---------------------------------------------------
        //public bool MBC500_SendMeasureACIAData()
        private void ReadStatusFromACIA()
        {
            RetAciaresult = dAcia.ReadData(ref meis_status);
        }

        
        private void MessageOut(string msg)
        {
            if (w_logstream == null) return;
            try
            {
                w_logstream.WriteLine(msg);
                w_logstream.Flush();
            }
            catch { }
        }
        private void ReadMeasureDATA(int idx)
        {
            if (idx >= meis_item.Length) idx = meis_item.Length - 1;  // new 2020
            RetAciaresult = dAcia.ReadData(ref meis_item[idx], idx);
        }

        public async void STOPAcia()  // public int PNE_SendSchedule(int ch)
        {
            if (ServerAlive(strTCPip, 2000))
            {
                await Task.Run(() => dAcia.CmdStopMeasurement());
            }
            else
            {
                dAcia.isConnected = false;
            }
        }

        public async void MeasureACIRData()
        {
            bool readok = false;
            string AciaErr = "";

            string ACstr = "";
            bool boolwrite = true;
            bool boolstart = true;
            string strWrite = "";
            string strStart = "";

            // --------------------------------------------
            // Measure Start Re-Sending Request
            // --------------------------------------------
            if (m_ctrlAcia.enable)
            {
                m_ctrlAcia.i_timer++;
                if (m_ctrlAcia.i_timer >= m_ctrlAcia.limit)
                {
                    m_ctrlAcia.Reset();
                    // ----------------------------------
                    // 재시도 팝업 띄우기- 2초 후
                    // ----------------------------------
                    if (m_modeAcia == EmACIA_Mode.ACIA_SPECTRUM)
                    {
                        SetTimer(1, 2000);
                    }
                    return;
                }

                switch (m_ctrlAcia.status)
                {
                    case ACIAMEAsureStatus.CHECK_Idle:
                        // --------------------------------------------------------------------------------------------
                        RetAciaresult = dAcia.ReadData(ref meis_status);
                        if (!RetAciaresult)
                        {
                            // m_frmMain.Reset_MBT100(ch);  p7p  

                            ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Read Status - failed : Reset TCP/IP ";
                            MessageOut(ACstr); // AciaStream.WriteLine(ACstr);                          
                            return;
                        }
                        ChStatus.SetProperty(meis_status);

                        ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", ChStatus = , " + ChStatus.State.ToString() + ", TestStatus = ," +
                                meis_status.teststatus.ToString() + ", Measure Status = , " + meis_status.status.ToString() + ", FreqIndex = , " +
                                meis_status.freqindex.ToString() + ", FreqCount = , " + meis_status.freqcount.ToString();
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);


                        bool boolReboot = false;
                        if (meis_status.teststatus == 0) m_ctrlAcia.changeStatus(ACIAMEAsureStatus.WRITE_Cond);
                        else
                        {
                            switch (ChStatus.State)
                            {
                                case State.DetectedFaild:
                                case State.DetectedNotYetReady:
                                case State.DetectedOverTemperatue:
                                case State.DetecteFailedControl:
                                    boolReboot = true;
                                    m_ctrlAcia.changeStatus(ACIAMEAsureStatus.RESET_FPGA_ON);
                                    break;

                                default:
                                    boolReboot = false;
                                    m_ctrlAcia.changeStatus(ACIAMEAsureStatus.STOP_Measure);
                                    break;
                            }

                        }

                        if (!boolReboot)
                        {
                            // --------------------------------------------------------------------------------------------
                            // 온도 읽기
                            // --------------------------------------------------------------------------------------------
                            await Task.Run(() => ReadMbtTemp());
                            MeasureData.Temp = (float)mbt_temp.temp;
                            // --------------------------------------------------------------------------------------------
                        }
                        break;

                    case ACIAMEAsureStatus.STOP_Measure:
                        STOPAcia();   //p3p, dAcia.CmdStopMeasurement();

                        ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Stop Measurement";
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                        ACstr = " ";
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);

                        m_ctrlAcia.changeStatus(ACIAMEAsureStatus.CHECK_Idle);
                        break;

                    case ACIAMEAsureStatus.WRITE_Cond:
                        ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Measurement Channel =, Ch" + (ch + 1).ToString();
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);

                        ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Build Frequency List";
                        if (m_modeAcia == EmACIA_Mode.ACIA_SPECTRUM)
                        {
                            ACstr = ACstr + " [Spectrum : " + CNT_FreqCount.ToString() + " points] ...";
                        }
                        else
                        {
                            ACstr = ACstr + " [Single : 1 point] ...";
                        }
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);

                        boolwrite = dAcia.WriteData(meis_cond);
                        
                        if (boolwrite) { strWrite = " [Conditions Writing : OK]"; }
                        else { strWrite = " [Conditions Writing : -NG-]"; }

                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                        ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Parameters Setting, " + strWrite;

                        byte[] bytedata = meis_cond.ToByteArray();
                        
                        if (boolwrite)
                        {
                            m_ctrlAcia.changeStatus(ACIAMEAsureStatus.START_Measure);
                            SetTimer(1, 200);  // a1a
                        }
                        else
                        {
                            m_ctrlAcia.changeStatus(ACIAMEAsureStatus.CHECK_Idle);
                        }
                        break;

                    case ACIAMEAsureStatus.START_Measure:
                        boolstart = dAcia.CmdStartToMeasureImpedance();

                        if (boolstart) { strStart = ", [Measure Starting : OK]"; }
                        else { strStart = ", [Measure Starting : -NG-]"; }

                        ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Send Starting Request" + strStart;
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);


                        if (boolstart)
                        {
                            dAcia.ReadData(ref mbt_Inst_Info);
                            ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Get MBT Information [Model:" + mbt_Inst_Info.ToModelStr() + ", Serial:" + mbt_Inst_Info.ToSerial_noStr() + "]";
                            MessageOut(ACstr); // AciaStream.WriteLine(ACstr);

                            ACstr = " ";
                            MessageOut(ACstr); // MessageOut(ACstr); // AciaStream.WriteLine(ACstr);

                            m_ctrlAcia.Reset();

                            AciaCompleteCounter = 0;  // Preset                            
                        }
                        else
                        {
                            m_ctrlAcia.changeStatus(ACIAMEAsureStatus.CHECK_Idle);
                        }
                        // ----------------------
                        // p8p
                        // ----------------------
                        //SetTimer(400, 500);
                        break;

                    case ACIAMEAsureStatus.RESET_FPGA_ON:
                        dAcia.CmdResetFPGA(true);
                        m_ctrlAcia.changeStatus(ACIAMEAsureStatus.RESET_FPGA_OFF);

                        ACstr = " ";
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                        ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Reset FPGA ON...";
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                        break;

                    case ACIAMEAsureStatus.RESET_FPGA_OFF:
                        dAcia.CmdResetFPGA(false);

                        AciaRebootEnable = false;

                        m_ctrlAcia.changeStatus(ACIAMEAsureStatus.CHECK_Idle);

                        ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Reset FPGA OFF...";
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                        ACstr = " ";
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                        break;
                }
                return;
            }


            // ----------------------------------------------
            // Reboot ACIA
            // ----------------------------------------------
            if (AciaRebootEnable && (stepnoAcia == 0))  // 30 초
            {
                AciaCompleteCounter++;  // 1 tick = 500ms
                if (AciaCompleteCounter > 50)  // 25 초
                {
                    m_ctrlAcia.makeEnable(60 * 2);  // Reset by 30 seconds
                    m_ctrlAcia.changeStatus(ACIAMEAsureStatus.RESET_FPGA_ON);
                    AciaCompleteCounter = 0;
                    return;
                }
            }

            // ----------------------------------------------
            // Normal Status Process
            // ----------------------------------------------
            if ((ChStatus.State == State.Idle || ChStatus.State == State.DetecteNotYetCalibrated) && ChStatus.CalibMode > 0)
            {
                ChStatus.CalibMode = 0;
            }


            RetAciaresult = true;
            await Task.Run(() => ReadMbtTemp());
            if (!RetAciaresult)
            {

                AciaErr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Read Temp Error (Connection is lost)";
                MessageOut(AciaErr); // AciaStream.WriteLine(AciaErr);

                //return;
            }
            else
            {
                MeasureData.Temp = (float)mbt_temp.temp;

                OnReadTemperature?.Invoke(ch, MeasureData.Temp);
            }

            RetAciaresult = true;
            await Task.Run(() => ReadStatusFromACIA());
            if (!RetAciaresult)
            {
                AciaErr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Read Status (Connection is lost)";
                MessageOut(AciaErr); // AciaStream.WriteLine(AciaErr);
                return;
            }
            ChStatus.SetProperty(meis_status);


            ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", ChStatus = , " + ChStatus.State.ToString() + ", TestStatus = ," +
                             meis_status.teststatus.ToString() + ", Measure Status = , " + meis_status.status.ToString() + ", FreqIndex = , " +
                             meis_status.freqindex.ToString() + ", FreqCount = , " + meis_status.freqcount.ToString() + ", Channel = ," + (ch + 1).ToString();
            MessageOut(ACstr); // AciaStream.WriteLine(ACstr);


            // ----------------------------------------------
            // Reboot ACIA
            // ----------------------------------------------
            if ((ChStatus.State == State.DetectedFaild) || (ChStatus.State == State.DetectedNotYetReady) ||
                 (ChStatus.State == State.DetectedOverTemperatue) || (ChStatus.State == State.DetecteFailedControl))
            {
                m_ctrlAcia.makeEnable(60 * 2);  // Reset by 30 seconds
                m_ctrlAcia.changeStatus(ACIAMEAsureStatus.RESET_FPGA_ON);
                AciaCompleteCounter = 0;
                return;
            }

            int lastitem = (meis_status.teststatus != DeviceConstants.EIS_TESTSTATUS_FIN)
                    ? meis_status.freqindex
                    : meis_status.freqindex + 1;

            if ((lastitem > 0) && (lastitem <= CNT_FreqCount) &&
                 ((ChStatus.State == State.Running || ChStatus.State == State.Stopped || ChStatus.State == State.Finished) ||
                   (ChStatus.State == State.Idle && (lastitem == 1 || lastitem == CNT_FreqCount) && (stepnoAcia != lastitem))))
            {
                int meis_item_count = meis_item.Length;
                if ((meis_item_count > 0) && (stepnoAcia == 0 || (stepnoAcia > 0 && stepnoAcia != lastitem)))
                {

                    for (int i = 0; i < lastitem; i++)
                    {
                        //if (i < 0) continue;
                        if (meis_sucess[i]) continue;  // 이것때문에 for문을 0부터 시작함. 202004 NEW

                        ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Reading Request, Index = , " + i.ToString();
                        MessageOut(ACstr); // AciaStream.WriteLine(ACstr);

                        RetAciaresult = true;

                        await Task.Run(() => ReadMeasureDATA(i));
                        if (!RetAciaresult)
                        {
                            ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", NO Response ";
                            MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                        }
                        ChStatus.SetProperty(meis_item[i], i); // Simple EIS Result

                        try
                        {
                            ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Read Data, frequency = ," + meis_item[i].info.freq.ToString() + ", " +
                                    "Real = , " + meis_item[i].zdata.real + ", Img = ," + meis_item[i].zdata.img;

                            MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                        }
                        catch
                        {
                            ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Read Data, frequency = , Error";
                            MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                        }

                        double freqcond = 0;
                        freqcond = meis_cond.item[i].freq;
                        if ((meis_item[i].info.freq > (freqcond + freqcond * 0.1)) ||
                             (meis_item[i].info.freq < (freqcond - freqcond * 0.1)) ||
                             (meis_item[i].zdata.real == 0) ||
                             (meis_item[i].zdata.img == 0) ||
                             (meis_item[i].info.freq > 10000) ||
                             (meis_item[i].info.freq < 0.01))
                        {
                            ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Reading Request is failed, Index = , " + i.ToString();
                            MessageOut(ACstr); // AciaStream[0].WriteLine(ACstr);
                        }
                        else
                        {
                            meis_sucess[i] = true;
                            meis_item[i].info.rtd.end = MeasureData.Temp;

                            // ghbaik
                            MeasureData.freq = meis_item[i].info.freq;
                            MeasureData.RE = meis_item[i].zdata.real; // * 1000.0;
                            MeasureData.IM = meis_item[i].zdata.img; // * 1000.0;

                            // ghbaik
                            MeasureData.Mag = meis_item[i].zdata.mag; // * 1000.0;
                            MeasureData.Ph = meis_item[i].zdata.phase;

                            if ((i+1) > _lastGetItem)
                            {
                                _lastGetItem = (i+1);  // ghbaik
                                OnReadMBTData?.Invoke(ch, ABT.Mainframe.ACIR_TYPE.MBT);
                            }
                        }


                        // ---------------------------------------------------------------
                        // display packet
                        // ---------------------------------------------------------------
                        //byte[] bytedata = meis_item[i].ToByteArray();
                        //string msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Read packet = ," +  BitConverter.ToString(bytedata).Replace("-", " ");
                        //MessageOut(msg);
                        
                        readok = true;
                    }

                    // ------------------------------------------------------------------
                    // 20.01.13
                    // ------------------------------------------------------------------
                    if (lastitem > 0)
                    {
                        double dbegin = 0, dimg = 0;
                        dbegin = Math.Abs(meis_item[lastitem - 1].info.vdc.begin);
                        dimg = Math.Abs(meis_item[lastitem - 1].zdata.img);
                    }

                    stepnoAcia = lastitem;
                }

                // ---------------------------------------------
                // 0 - 26 : lastitem
                // m_maxstepAcia = 29 '27
                // ---------------------------------------------
                if (lastitem >= m_maxstepAcia)
                {
                    completedAcia = true;

                    ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Closing ... ";
                    MessageOut(ACstr); // AciaStream.WriteLine(ACstr);
                }

                //aakk,201908 
                // SIngle 모드일때는 한번만 찍고 나갈수 있도록
                if (m_mbt1000status == 1)
                {
                    if (!readok)
                    {
                        completedAcia = false;
                    }
                }

                if (readok)
                {
                    ReceiveACIAData(lastitem);
                }
            }

            //boolRetryACIA = true;
            return;
        }

        //public async void UpdateTempACIAData(int ch)
        //{
        //    if (dAcia == null) return;

        //    // ----------------------------------
        //    // TCP/IP 재연결
        //    // ----------------------------------
        //    //bool MBT100connected = false;

        //    RetAciaresult = true;
        //    await Task.Run(() => ReadMbtTemp());

        //    if (RetAciaresult) MeasureData.Temp = (float)mbt_temp.temp;
        //    else
        //    {
        //        MeasureData.Temp = -50;
        //    }

        //}


        double GetEnumToInt(cls_stepInfo.CurrentRange IC_para)
        {
            double IdblRange = 0;
            switch (IC_para)
            {
                case cls_stepInfo.CurrentRange.I2A:
                    IdblRange = 2000;
                    break;

                case cls_stepInfo.CurrentRange.I400mA:
                    IdblRange = 400;
                    break;

                case cls_stepInfo.CurrentRange.I200mA:
                    IdblRange = 200;
                    break;

                case cls_stepInfo.CurrentRange.I40mA:
                    IdblRange = 40;
                    break;

                case cls_stepInfo.CurrentRange.I20mA:
                    IdblRange = 20;
                    break;

                case cls_stepInfo.CurrentRange.I4mA:
                    IdblRange = 4;
                    break;

                case cls_stepInfo.CurrentRange.I2mA:
                    IdblRange = 2;
                    break;

                case cls_stepInfo.CurrentRange.I400uA:
                    IdblRange = 0.4;
                    break;

                default:
                    IdblRange = 400; 
                    break;
            }
            return (IdblRange);
        }

        public void SendStartMeasureACIA(bool kona_fix)
        {
            string ACstr = "";

            if (dAcia == null) return;

            ACstr = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss (fff)") + "]" + ", Start Logging... ";
            MessageOut(ACstr); // AciaStream.WriteLine(ACstr);

            m_ctrlAcia.Reset();

            stepnoAcia = 0;
            completedAcia = false;
            ChStatus.CalibMode = 0;

            // -------------------------------------
            // 2020 NEW
            //AciaCompleteStart = false;
            AciaCompleteCounter = 0;
            AciaRebootEnable = true;

            double dblrange = GetEnumToInt(mbt_Irange);
            meis_cond = zParameters.mtGetFreqList((int)m_modeAcia, mbt_startfreq, mbt_endfreq, mbt_density, dblrange, mbt_skipcycle, mbt_delay);

            // -------------------------------------------------------
            // KONA FACT은 10 Hz에서 흔들림. 9 Hz로 바꾸어 주어야 함.
            // -------------------------------------------------------
            if (kona_fix)
            {
                for (int i = 0; i < meis_cond.item.Count(); i++)
                {
                    if (meis_cond.item[i].freq == 10)
                    {
                        meis_cond.item[i].freq = 9;
                    }
                }
            }


            ChStatus.CalibMode = 0;

            // ghbaik
            //_lastDispItem = 0;  // 0개 log 기록했음.
            _lastGetItem = 0;   // 0개 가지고 있음

            // ---------------------------------------------------------------
            // 
            // ---------------------------------------------------------------
            if (m_modeAcia == EmACIA_Mode.ACIA_SINGLE)
            {
                CNT_FreqCount = 1;
                meis_sucess = new bool[1] { false };
            }
            else
            {
                CNT_FreqCount = meis_cond.count;
                meis_sucess = new bool[CNT_FreqCount];
                for (int i = 0; i < meis_sucess.Length; i++) { meis_sucess[i] = false; }
            }
            
            // ---------------------------------------------------------------
            // 
            // ---------------------------------------------------------------
            m_ctrlAcia.makeEnable(60 * 2);  // 500ms counter, 60 * 2 = 1 min

        }
    }
}
