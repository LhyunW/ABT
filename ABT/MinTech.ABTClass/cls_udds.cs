using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace MinTech.ABTClass
{
    class cls_udds
    {
        ABT.Mainframe m_frmMain;
        int ch = 0;

        public string udds_path = "";
        public bool isValidPath = false;

        private StreamReader ptfile = null;

        public bool isConnected = false;
        public int nFetchNumber = 0;

        private bool m_forcexit = false;
        public bool boolForceExit
        {
            get { return m_forcexit; }
            set { m_forcexit = value; }
        }

        // ------------------------------------------------------
        //
        // ------------------------------------------------------
        private string m_logpath = "";
        public string datalog_path
        {
            get { return m_logpath; }
            set { m_logpath = value; }
        }
        private StreamWriter w_logstream = null;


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
        private mtTimerVar t002 = new mtTimerVar(false, 1, 0);  // 100ms

        private double volth = 0;
        private double voltl = 0;
        private double curh = 0;
        private double curl = 0;

        // ------------------------------------------------------
        // Step End Event
        // ------------------------------------------------------
        public delegate void RaiseStepEndEventHandler(int pch);  // , ABT.Mainframe.DeViceTyPe m_dvtype
        public RaiseStepEndEventHandler OnStepEnd = null;

        // ------------------------------------------------------
        // small step end in Pattern File
        // ------------------------------------------------------
        public delegate void RaisePatternChInfoEventHandler(int pch); // ABT.Mainframe.DeViceTyPe m_dvtype
        public RaisePatternChInfoEventHandler OnRenewChPatternInfo = null;

        // -------------------------------------------------
        
        // -------------------------------------------------
        public cls_udds(int mch, ABT.Mainframe mfrm)
        {
            m_frmMain = mfrm;
            ch = mch;

            isValidPath = false;
            isConnected = false;

            KillTimer(1);

            mfrm.OnTick100ms += TimerEvent100;
            mfrm.OnTick10ms += TimerEvent10;

        }

        // ------------------------------------------------------------------------
        // LOG
        // ------------------------------------------------------------------------
        // ------------------------------------------------
        // 
        // ------------------------------------------------
        private void OpenLog()
        {
            DirectoryInfo di = new DirectoryInfo(m_logpath);
            if (di.Exists == false)
            {
                di.Create();
            }

            string _m_lpath = m_logpath + "\\log_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_Ch" + (ch + 1).ToString() + "_PatternResult.udds";
            w_logstream = new StreamWriter(_m_lpath, true, System.Text.Encoding.UTF8);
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

        // -------------------------------------------------
        //
        // -------------------------------------------------
        public bool path_validation()
        {
            isValidPath = System.IO.File.Exists(udds_path);
            return (isValidPath);            
        }

        // -------------------------------------------------
        //
        // -------------------------------------------------
        public bool SetPatternPath(string u_path, double p_volth, double p_voltl, double p_curh, double p_curl)
        {
            try
            {
                udds_path = u_path;
                isValidPath = System.IO.File.Exists(udds_path);
                if (!isValidPath) return (false);

                if (ptfile != null) ptfile.Close();
                ptfile = new StreamReader(u_path, System.Text.Encoding.UTF8);

                isConnected = true;
                nFetchNumber = 0;

                volth = p_volth;
                voltl = p_voltl;
                curh = p_curh;
                curl = p_curl;

                OpenLog();

                m_forcexit = false;
                FetchPattern();
                SetTimer(2, 500);  // SetTimer(2, 100);

                return (true);
            }
            catch
            {
                if (ptfile != null) ptfile.Close();
                CloseLog();
                return false;
            }
        }

        // -------------------------------------------------
        //
        // -------------------------------------------------
        public void FetchPattern()
        {
            bool fetchwrong = false;

            if (ptfile == null)
            {
                CloseLog();
                KillTimer(1);
                OnStepEnd?.Invoke(ch); 
                return;
            }

            fetchwrong = false;
            if (m_forcexit) { fetchwrong = true; }

            if (!fetchwrong)
            {
                string rln = ptfile.ReadLine();
                if (rln != null)
                {
                    rln = rln.Trim();
                    if (rln.Length < 4)
                    {
                        fetchwrong = true;
                    }
                    else
                    {
                        if (rln.IndexOf("Time") >= 0 || rln.IndexOf("TIME") >= 0)
                        {
                            rln = ptfile.ReadLine();
                        }
                        rln = rln.Trim();

                        var rlnlist = rln.Split(',');
                        if (rlnlist != null)
                        {
                            if (rlnlist.Length == 3)
                            {
                                double dtime = 1;
                                int ntype = 0;
                                double dvalue = 1;

                                if (!double.TryParse(rlnlist[0], out dtime))
                                {
                                    dtime = -1;
                                }
                                if (!int.TryParse(rlnlist[1], out ntype))
                                {
                                    ntype = -1;
                                }
                                if (!double.TryParse(rlnlist[2], out dvalue))
                                {
                                    dvalue = 0;
                                }

                                if (dtime == -1 || ntype == -1) { fetchwrong = true; }
                                else
                                {

                                    nFetchNumber++;

                                    string stype = "Dis";
                                    string smode = "CC";

                                    if (dvalue > 0) stype = "Cha";

                                    if (ntype == 1) smode = "CP";
                                    else if (ntype == 2) smode = "CR";


                                    m_frmMain.m_ucChannel_Status.Display_PatternInfo(ch, nFetchNumber, stype, smode, dvalue.ToString("F3"), dtime.ToString("F1"));


                                    try
                                    {
                                        w_logstream.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", " +
                                                            nFetchNumber.ToString() + "," + stype + "," + smode + "," + dvalue.ToString("F3") + "," + dtime.ToString("F1"));
                                        w_logstream.Flush();
                                    }
                                    catch { }

                                    dtime *= 1000;  // 100ms = 0.1 * 1000

                                    m_frmMain.SendPatternCommand2ABT(ch, ntype, dvalue);
                                    SetTimer(1, (int)dtime);
                                }
                            }
                            else { fetchwrong = true; }
                        }
                        else { fetchwrong = true; }
                    }
                }
                else { fetchwrong = true; }
            }

            if (fetchwrong)
            {
                m_frmMain.m_ucChannel_Status.Display_PatternInfo(ch, nFetchNumber, "END", "-", "-", "-");
                
                CloseLog();
                KillTimer(1);
                KillTimer(2);
                OnStepEnd?.Invoke(ch);
            }
        }

        // -------------------------------------------------
        //
        // -------------------------------------------------
        public void ENdPattern()
        {
            m_frmMain.m_ucChannel_Status.Display_PatternInfo(ch, nFetchNumber, "CUTOFF", "-", "-", "-");
            CloseLog();
            KillTimer(1);
            KillTimer(2);
        }

        public void STOPPattern()
        {
            m_frmMain.m_ucChannel_Status.Display_PatternInfo(ch, nFetchNumber, "STOP", "-", "-", "-");
            CloseLog();
            KillTimer(1);
            KillTimer(2);
        }

        public void PAUSEPattern()
        {
            m_frmMain.m_ucChannel_Status.Display_PatternInfo(ch, nFetchNumber, "PAUSE", "-", "-", "-");
            t001.Reset();
            t002.Reset();
        }

        public void RESUMEPattern()
        {
            m_forcexit = false;
            FetchPattern();
            SetTimer(2, 500);
        }

        // -------------------------------------------------
        //
        // -------------------------------------------------
        public void TimerEvent100()
        {
            if (t002.enable)
            {
                t002.tick++;
                if (t002.tick >= t002.limit)
                {
                    t002.tick = 0;

                    // --------------------------------------
                    //
                    // --------------------------------------
                    OnRenewChPatternInfo?.Invoke(ch);
                }
            }

            // 100ms Timer
            if (t001.enable)
            {
                t001.tick++;
                if (t001.tick >= t001.limit)
                {
                    t001.tick = 0;

                    // --------------------------------------
                    //
                    // --------------------------------------
                    FetchPattern();
                }
            }
        }

        // -------------------------------------------------
        //
        // -------------------------------------------------
        public void TimerEvent10()
        {
            // 10ms Timer
        }

        // -------------------------------------------------
        //
        // -------------------------------------------------
        private void SetTimer(int nid, int intv)
        {
            intv = (int)((double)intv / 100.0); // 100ms --> 1 tick
            if (intv < 1) intv = 1;

            switch (nid)
            {
                case 1: t001 = new mtTimerVar(true, intv, 0); break;
                case 2: t002 = new mtTimerVar(true, intv, 0); break;
            }
        }

        // ----------------------------------------
        //
        // ----------------------------------------
        private void KillTimer(int nid)
        {
            switch (nid)
            {
                case 1:
                    t001.Reset();
                    if (ptfile != null) ptfile.Close();
                    ptfile = null;
                    isConnected = false;

                    t002.Reset();
                    break;

                case 2:
                    t002.Reset();
                    break;
            }
        }
    }
}
