using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

//using sysTimer = System.Threading.Timer;
//using sysTimeout = System.Threading.Timeout;

namespace ABT
{
    public partial class ucChannel_Status : UserControl
    {
        Mainframe m_MainFrame;

        private int m_pattern_rows = 20;

        int m_Sel_Ch_Index = 0; //-1; // 선택된 채널 인덱스, base 0
        public int Sel_CH_No
        {
            get { return m_Sel_Ch_Index; }
        }

        int m_iCH_Cnt = 0;
        List<Display_Channel_Status> m_CH_Status;

        // ------------------------------------------------------
        // Connect Event
        // ------------------------------------------------------
        //public delegate void RaiseInitDispChInformationEventHandler(int pch); // ABT.Mainframe.DeViceTyPe m_dvtype
        //public RaiseInitDispChInformationEventHandler OnRenewChInformation = null;


        //sysTimer m_tmr_Disp;

        //+ Add By LBG - 22.11.18 : Popup Menu에서 사용자가 누른 버튼의 값 Event
        public delegate void PopupMenuReturrnEventHandler(int CH_NO, CH_Status_Popup_Ret PopRet);
        public PopupMenuReturrnEventHandler OnPopupMenu_Event;
        //-

        //+ Add by LBG - 230110 : 메인화면에 AUX Data Display를 위한 Data Structure List 추가
        List<Display_AUX_Data> m_Disp_AUX_Val;

        public List<Display_AUX_Data> Disp_AUX_Val
        {
            set
            {
                m_Disp_AUX_Val = value;
            }
        }
        //-

        //+ Add by LBG - 230110 : 메인화면에 CAN Data Display를 위한 Data Structure List 추가
        List<Display_CAN_Data> m_Disp_CAN_Val;

        public List<Display_CAN_Data> Disp_CAN_Val
        {
            set
            {
                m_Disp_CAN_Val = value;
            }
        }
        //-

        // ----------------------------------------
        //
        // ----------------------------------------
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

        public ucChannel_Status(Mainframe n_Mainframe, int n_iCh_Cnt)
        {
            InitializeComponent();

            m_MainFrame = n_Mainframe;

            

            //lv_CH_State.DoubleBuffered(true);
            lv_AUX_State.DoubleBuffered(true);

            m_iCH_Cnt = n_iCh_Cnt;

            m_MainFrame.OnTick100ms += TimerEvent100;


            SetTimer(1, 1000);  // 1초 타이머
            SetTimer(2, 1000);  // 500ms 타이머
        }

        public void Set_Language()
        {
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
        }

        //private delegate void Delegate_CloseLogHandles();
        //public void CloseLogHandles()
        //{
        //    if (this.InvokeRequired)
        //    {
        //        var d = new Delegate_CloseLogHandles(CloseLogHandles);
        //        this.Invoke(d, new object[] { });
        //        return;
        //    }
        //    for (int i = 0; i < m_iCH_Cnt; i++)
        //    {
        //        logCycler[i].Close();
        //    }
        //}

        private void ucChannel_Status_Load(object sender, EventArgs e)
        {
            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
            clsExctensions.DoubleBuffered(lv_CH_State, true);


            // ----------------------------------------
            //
            // ----------------------------------------
            string msg = "";
            string flpath = "";
            ListViewItem lv = new ListViewItem();
            m_CH_Status = new List<Display_Channel_Status>();

            int itmp = 0;
            double dtmp = 0;
            string steptime, totaltime;
            Font nFntNorm = new Font("Tahome", 9.5f);

            lv_CH_State.BeginUpdate();
            lv_CH_State.Items.Clear();
            for (int i = 0; i < m_iCH_Cnt; i++)
            {
                Display_Channel_Status n_Status = new Display_Channel_Status();
                n_Status.Reset();

                flpath = Application.StartupPath + "\\log\\Data\\CH" + (i + 1).ToString("D3") + "_Status_SNapShot.cst";
                try
                {
                    if (File.Exists(flpath))
                    {
                        using (StreamReader logchst = new StreamReader(flpath, System.Text.Encoding.UTF8))
                        {
                            msg = logchst.ReadLine();

                            var rlist = msg.Split(',');
                            if (rlist == null) return;
                            //if (rlist.Length != lv.SubItems.Count) return;

                            // --------------------------------------
                            //
                            // --------------------------------------
                            n_Status.ch_s_CH_No = (i + 1);

                            if (!int.TryParse(rlist[1], out itmp))
                            {
                                itmp = -1;
                            }
                            n_Status.ch_s_Step_No = itmp;

                            
                            switch (rlist[2].Trim())
                            {
                                //case "Cycle Start": n_Status.ch_s_Step_Type = STEP_TYPE.CYCLE_START; break;
                                case "CHARGE": n_Status.ch_s_Step_Type = STEP_TYPE.CHARGE; break;
                                case "DISCHARGE": n_Status.ch_s_Step_Type = STEP_TYPE.DISCHARGE; break;
                                case "PATTERN": n_Status.ch_s_Step_Type = STEP_TYPE.PATTERN; break;
                                case "OCV": n_Status.ch_s_Step_Type = STEP_TYPE.OCV; break;
                                case "REST": n_Status.ch_s_Step_Type = STEP_TYPE.REST; break;
                                case "ACIA": n_Status.ch_s_Step_Type = STEP_TYPE.ACIA; break;
                                case "Insulate": n_Status.ch_s_Step_Type = STEP_TYPE.INSULATE; break;
                                //case "Cycle End": n_Status.ch_s_Step_Type = STEP_TYPE.CYCLE_END; break;
                                case "COMPLETE": n_Status.ch_s_Step_Type = STEP_TYPE.WORK_END; break;

                                case "WAIT": n_Status.ch_s_Step_Type = STEP_TYPE.WAIT; break;
                                case "STOP": n_Status.ch_s_Step_Type = STEP_TYPE.STOP; break;
                                case "PAUSE": n_Status.ch_s_Step_Type = STEP_TYPE.PAUSE; break;
                                case "READY": n_Status.ch_s_Step_Type = STEP_TYPE.READY; break;
                                default: n_Status.ch_s_Step_Type = STEP_TYPE.NONE; break;

                            }


                            switch (rlist[3].Trim())
                            {
                                case "CC/CV":
                                    n_Status.ch_s_Step_Mode = STEP_MODE.CCCV;
                                    break;
                                case "CC":
                                    n_Status.ch_s_Step_Mode = STEP_MODE.CC;
                                    break;
                                case "CP":
                                    n_Status.ch_s_Step_Mode = STEP_MODE.CP;
                                    break;
                                case "CR":
                                    n_Status.ch_s_Step_Mode = STEP_MODE.CR;
                                    break;
                                case "CV":
                                    n_Status.ch_s_Step_Mode = STEP_MODE.CV;
                                    break;
                                case "CP/CV":
                                    n_Status.ch_s_Step_Mode = STEP_MODE.CPCV;
                                    break;

                                default:
                                    n_Status.ch_s_Step_Mode = STEP_MODE.NONE;
                                    break;

                            }

                            n_Status.ch_s_Code = rlist[4].Trim();

                            steptime = rlist[5].Trim();
                            totaltime = rlist[6].Trim();

                            // ghbaik
                            // ghnnn
                            //n_Status.ch_s_Total_Start_Time = DateTime.Now;
                            //n_Status.ch_s_Step_Start_Time = DateTime.Now;
                            //n_Status.ch_s_Step_End_Time = DateTime.Now;

                            if (!double.TryParse(rlist[7], out dtmp)) { dtmp = 0; }
                            n_Status.ch_s_Volt = dtmp;

                            if (!double.TryParse(rlist[8], out dtmp)) { dtmp = 0; }
                            n_Status.ch_s_Curr = dtmp;

                            if (!double.TryParse(rlist[9], out dtmp)) { dtmp = 0; }
                            n_Status.ch_s_Capa = dtmp;

                            if (!double.TryParse(rlist[10], out dtmp)) { dtmp = 0; }
                            n_Status.ch_s_Energy = dtmp;

                            if (!double.TryParse(rlist[11], out dtmp)) { dtmp = 0; }
                            n_Status.ch_s_Power = dtmp;

                            if (rlist.Length == 15)
                            {
                                if (!double.TryParse(rlist[12], out dtmp)) { dtmp = 0; }
                                n_Status.ch_s_Temp = dtmp;

                                n_Status.ch_s_MUX_Status = false;

                                n_Status.ch_s_Sche_Name = rlist[13].Trim();
                                n_Status.ch_s_Work_Name = rlist[14].Trim();
                            }
                            else
                            {
                                // 14개
                                n_Status.ch_s_Temp = 999.99; // -50;
                                n_Status.ch_s_MUX_Status = false;

                                n_Status.ch_s_Sche_Name = rlist[12].Trim();
                                n_Status.ch_s_Work_Name = rlist[13].Trim();
                            }

                            // ghbaik
                            n_Status.ch_s_CutOffType = eNUM_CutOFF_Type.NONE;
                        }
                    }
                    else
                    {
                        n_Status.ch_s_CH_No = (i + 1);
                        n_Status.ch_s_Step_No = -1;

                        n_Status.ch_s_Step_Type = STEP_TYPE.NONE;
                        n_Status.ch_s_Step_Mode = STEP_MODE.NONE;

                        // ghbaik
                        steptime = "00:00:00";
                        totaltime = "00:00:00";

                        // ghnnn
                        //n_Status.ch_s_Total_Start_Time = DateTime.Now;
                        //n_Status.ch_s_Step_Start_Time = DateTime.Now;
                        //n_Status.ch_s_Step_End_Time = DateTime.Now;

                        n_Status.ch_s_Volt = 0;
                        n_Status.ch_s_Curr = 0;
                        n_Status.ch_s_Capa = 0;
                        n_Status.ch_s_Energy = 0;
                        n_Status.ch_s_Power = 0;

                        n_Status.ch_s_MUX_Status = false;

                        n_Status.ch_s_Sche_Name = "";
                        n_Status.ch_s_Work_Name = "";

                        // ghbaik
                        n_Status.ch_s_CutOffType = eNUM_CutOFF_Type.NONE;
                    }
                    m_CH_Status.Add(n_Status);

                    // -------------------------------------
                    // Display
                    // ------------------------------------
                    ListViewItem n_item = new ListViewItem((i + 1).ToString());
                    n_item.SubItems.Add(n_Status.ch_s_Step_No.ToString());
                    switch (n_Status.ch_s_Step_Type)
                    {
                        //case STEP_TYPE.CYCLE_START: BREAK; // n_item.SubItems.Add("CYCLEycle Start"); break;
                        case STEP_TYPE.CHARGE: n_item.SubItems.Add("CHARGE"); break;
                        case STEP_TYPE.DISCHARGE: n_item.SubItems.Add("DISCHARGE"); break;
                        case STEP_TYPE.PATTERN: n_item.SubItems.Add("PATTERN"); break;
                        case STEP_TYPE.OCV: n_item.SubItems.Add("OCV"); break;
                        case STEP_TYPE.REST: n_item.SubItems.Add("REST"); break;
                        case STEP_TYPE.ACIA: n_item.SubItems.Add("ACIA"); break;
                        case STEP_TYPE.INSULATE: n_item.SubItems.Add("Insulate"); break;
                        //case STEP_TYPE.CYCLE_END: n_item.SubItems.Add("CYCLE END"); break;
                        case STEP_TYPE.WORK_END: n_item.SubItems.Add("COMPLETE"); break;

                        case STEP_TYPE.WAIT: n_item.SubItems.Add("WAIT"); break;
                        case STEP_TYPE.STOP: n_item.SubItems.Add("STOP"); break;
                        case STEP_TYPE.PAUSE: n_item.SubItems.Add("PAUSE"); break;
                        case STEP_TYPE.READY: n_item.SubItems.Add("READY"); break;
                        default: n_item.SubItems.Add("STANDBY"); break;
                            //default: n_item.SubItems.Add("None"); break;
                    }

                    switch (n_Status.ch_s_Step_Mode)
                    {
                        case STEP_MODE.CCCV:
                            n_item.SubItems.Add("CC/CV");
                            break;
                        case STEP_MODE.CC:
                            n_item.SubItems.Add("CC");
                            break;
                        case STEP_MODE.CP:
                            n_item.SubItems.Add("CP");
                            break;
                        case STEP_MODE.CR:
                            n_item.SubItems.Add("CR");
                            break;
                        case STEP_MODE.CV:
                            n_item.SubItems.Add("CV");
                            break;
                        case STEP_MODE.CPCV:
                            n_item.SubItems.Add("CP/CV");
                            break;
                        default:
                            n_item.SubItems.Add("");
                            break;

                    }

                    //if (n_Status.ch_s_Code == 0) n_item.SubItems.Add("0(정상)");
                    //if (n_Status.ch_s_Code == 0) n_item.SubItems.Add("0(OK)");
                    //else n_item.SubItems.Add(n_Status.ch_s_Code.ToString());

                    n_item.SubItems.Add(n_Status.ch_s_Code);

                    n_item.SubItems.Add(steptime); // "00 00:00:00"); //n_Status.ch_s_Step_Time.ToString(@"hh\:mm\:ss"));  // ghbaik
                    n_item.SubItems.Add(totaltime); // n_Status.ch_s_Total_Time.ToString(@"hh\:mm\:ss"));  // ghbaik

                    n_item.SubItems.Add(n_Status.ch_s_Volt.ToString("0.000"));
                    n_item.SubItems.Add(n_Status.ch_s_Curr.ToString("0.000"));
                    n_item.SubItems.Add(n_Status.ch_s_Capa.ToString("0.000"));
                    n_item.SubItems.Add(n_Status.ch_s_Energy.ToString("0.000"));
                    n_item.SubItems.Add(n_Status.ch_s_Power.ToString("0.000"));
                    
                    if (n_Status.ch_s_Temp > -40)
                    {
                        n_item.SubItems.Add(n_Status.ch_s_Temp.ToString("0.0"));
                    }
                    else
                    {
                        n_item.SubItems.Add("");
                    }
                    
                    n_item.SubItems.Add(n_Status.ch_s_Sche_Name); 
                    n_item.SubItems.Add(n_Status.ch_s_Work_Name); 

                    n_item.UseItemStyleForSubItems = true;
                    n_item.ForeColor = Color.Black;
                    n_item.Font = nFntNorm;
                    n_item.BackColor = Color.White;

                    lv_CH_State.Items.Add(n_item);
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
            lv_CH_State.EndUpdate();


            // m_tmr_Disp = new sysTimer(tmr_Disp_Tick, null, 500, 1000);
            //-
        }

        private void ListView_Set_Height(ListView n_View, int n_iHeight)
        {
            ImageList n_ImgList = new ImageList();
            n_ImgList.Images.Clear();

            n_ImgList.ImageSize = new Size(1, n_iHeight);
            n_View.SmallImageList = n_ImgList;
        }

        public void Set_Disp_CH_Status(int n_iCH_No, Display_Channel_Status n_DispData)
        {
            if (m_CH_Status != null && n_iCH_No < m_CH_Status.Count)
            {
                m_CH_Status[n_iCH_No] = n_DispData;
            }
        }
        // ------------------------------
        // n_iCH_No : base 0
        // ------------------------------
        public Display_Channel_Status Get_Disp_CH_Status(int n_iCH_No)
        {
            Display_Channel_Status dcs = new Display_Channel_Status();
            dcs.Reset();
            if (m_CH_Status != null && n_iCH_No < m_CH_Status.Count)
            {
                dcs = m_CH_Status[n_iCH_No];
            }
            return dcs;
        }

        // -------------------
        private delegate void Delegate_Disp_Data();
        private void Display_Data()
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Disp_Data(Display_Data);
                this.Invoke(d, new object[] { });
                return;
            }

            if (lv_CH_State.Items.Count != m_CH_Status.Count) return;

            Font nFntBold = new Font("Tahome", 9.5f); //, FontStyle.Bold);
            Font nFntNorm = new Font("Tahome", 9.5f);

            Color fColor = Color.Black;
            Color bColor = Color.Honeydew; //.Lavender; //.PowderBlue;
            Color bColorUsed = Color.LightBlue; //.LightBlue; //.MediumSlateBlue;

            lv_CH_State.BeginUpdate();

            bool dispdur = true;
            for(int i = 0; i < m_CH_Status.Count; i++)
            {
                Display_Channel_Status n_Status = m_CH_Status[i];

                ListViewItem n_item = lv_CH_State.Items[i];

                n_item.SubItems[lv_Header_Ch_StepNo.Index].Text = n_Status.ch_s_Step_No.ToString();

                // ----------------------------------
                // ghbaik
                // ----------------------------------
                dispdur = n_Status.isTesting;
                if (!dispdur && n_Status.ch_s_Exist_Alarm)
                {
                    // ------------------------------------------------------------------------------------
                    // TEST 중이 아니거나, 알람 발생시에는 다른 값들은 Update하지 않고, 순시값만 업데이트한다.
                    // ------------------------------------------------------------------------------------
                    n_item.SubItems[lv_Header_Ch_Volt.Index].Text = n_Status.ch_s_Volt.ToString("0.000");
                    n_item.SubItems[lv_Header_Ch_Curr.Index].Text = n_Status.ch_s_Curr.ToString("0.000");
                    n_item.SubItems[lv_Header_Ch_Power.Index].Text = n_Status.ch_s_Power.ToString("0.000");
                }
                else
                {

                    // -------------------------------------------------------------
                    // 마지막 실행한 모드 표시하기 위해 정식 절차외는 표시하지 않음
                    // -------------------------------------------------------------
                    if (n_Status.isChamberWarming)
                    {
                        n_item.SubItems[lv_Header_Ch_Type.Index].Text = "CHAMBER";
                    }
                    else
                    {
                        switch (n_Status.ch_s_Step_Type)
                        {
                            case STEP_TYPE.PAUSE: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "PAUSE"; break;
                            case STEP_TYPE.READY: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "READY"; break;

                            case STEP_TYPE.CYCLE_START: break; // n_item.SubItems[lv_Header_Ch_Type.Index].Text = "Cycle Start"; break;
                            case STEP_TYPE.CHARGE: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "CHARGE"; break;
                            case STEP_TYPE.DISCHARGE: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "DISCHARGE"; break;
                            case STEP_TYPE.PATTERN: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "PATTERN"; break;
                            case STEP_TYPE.OCV: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "OCV"; break;
                            case STEP_TYPE.REST: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "REST"; break;
                            case STEP_TYPE.ACIA: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "ACIA"; break;
                            case STEP_TYPE.INSULATE: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "Insulate"; break;
                            case STEP_TYPE.CYCLE_END: break; // n_item.SubItems[lv_Header_Ch_Type.Index].Text = "Cycle End"; break;

                            case STEP_TYPE.WAIT: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "PAUSE"; break;
                            case STEP_TYPE.STOP: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "STOP"; break;
                            case STEP_TYPE.WORK_END: n_item.SubItems[lv_Header_Ch_Type.Index].Text = "COMPLETE"; break; // dispdur = false; break;
                                                                                                                        //default: break; // n_item.SubItems[lv_Header_Ch_Type.Index].Text = "StandBy"; break; // dispdur = false; break;
                        }
                    }
                    //+ Add By LBG - 22.11.18 : Step Mode 추가
                    if (n_Status.ch_s_Step_Type == STEP_TYPE.CHARGE || n_Status.ch_s_Step_Type == STEP_TYPE.DISCHARGE)
                    {
                        switch (n_Status.ch_s_Step_Mode)
                        {
                            case STEP_MODE.CCCV: n_item.SubItems[lv_Header_Ch_Mode.Index].Text = "CC/CV"; break;
                            case STEP_MODE.CC: n_item.SubItems[lv_Header_Ch_Mode.Index].Text = "CC"; break;
                            case STEP_MODE.CP: n_item.SubItems[lv_Header_Ch_Mode.Index].Text = "CP"; break;
                            case STEP_MODE.CR: n_item.SubItems[lv_Header_Ch_Mode.Index].Text = "CR"; break;
                            case STEP_MODE.CV: n_item.SubItems[lv_Header_Ch_Mode.Index].Text = "CV"; break;
                            case STEP_MODE.CPCV: n_item.SubItems[lv_Header_Ch_Mode.Index].Text = "CP/CV"; break;
                            default: n_item.SubItems[lv_Header_Ch_Mode.Index].Text = ""; break;
                        }
                    }
                    else// ghbaik
                    {
                        n_item.SubItems[lv_Header_Ch_Mode.Index].Text = "";
                    }

                    // 상태 코드 추가
                    // ghbaik
                    n_item.SubItems[lv_Header_Ch_Code.Index].Text = n_Status.ch_s_Code;

                    //-

                    TimeSpan tdiff = new TimeSpan(0, 0, 0, 0, 0);

                    n_item.Font = nFntBold;

                    // -------------------------
                    // Step Time
                    // -------------------------
                    //if (!n_Status.ch_s_isPaused)
                    //{
                    //    tdiff = DateTime.Now - n_Status.ch_s_Step_Time;
                    //}
                    //tdiff = tdiff.Add(n_Status.ch_s_Spent_Time);
                    tdiff = n_Status.ch_s_Spent_Time;

                    if (tdiff.Days > 0)
                    {
                        n_item.SubItems[lv_Header_Ch_StepTime.Index].Text = tdiff.Days.ToString("D2") + " " + tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
                    }
                    else
                    {
                        n_item.SubItems[lv_Header_Ch_StepTime.Index].Text = tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
                    }

                    // -------------------------
                    // Total
                    // -------------------------
                    //tdiff = new TimeSpan(0, 0, 0, 0);
                    //if (!n_Status.ch_s_isPaused)
                    //{
                    //    tdiff = DateTime.Now - n_Status.ch_s_Total_Time;
                    //}
                    //tdiff = tdiff.Add(n_Status.ch_s_Spent_Time);
                    tdiff = n_Status.ch_s_TotSpent_Time;

                    if (tdiff.Days > 0)
                    {
                        n_item.SubItems[lv_Header_Ch_TotalTime.Index].Text = tdiff.Days.ToString("D2") + " " + tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
                    }
                    else
                    {
                        n_item.SubItems[lv_Header_Ch_TotalTime.Index].Text = tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
                    }

                    n_item.SubItems[lv_Header_Ch_Volt.Index].Text = n_Status.ch_s_Volt.ToString("0.000");
                    n_item.SubItems[lv_Header_Ch_Curr.Index].Text = n_Status.ch_s_Curr.ToString("0.000");
                    n_item.SubItems[lv_Header_Ch_Power.Index].Text = n_Status.ch_s_Power.ToString("0.000");


                    if (dispdur) n_item.SubItems[lv_Header_Ch_ScheName.Index].Text = n_Status.ch_s_Work_Name; // n_Status.ch_s_Sche_Name; 순서바꿈 
                    else n_item.SubItems[lv_Header_Ch_ScheName.Index].Text = "";

                    n_item.SubItems[lv_Header_Ch_Capa.Index].Text = n_Status.ch_s_Capa.ToString("0.000");
                    n_item.SubItems[lv_Header_Ch_Energy.Index].Text = n_Status.ch_s_Energy.ToString("0.000");  //"0.000"; // n_Status.ch_s_Energy

                    if (n_Status.ch_s_Temp > -40)
                    {
                        n_item.SubItems[lv_Header_Ch_Temperature.Index].Text = n_Status.ch_s_Temp.ToString("0.0");
                    }
                    else
                    {
                        n_item.SubItems[lv_Header_Ch_Temperature.Index].Text = "";
                    }

                    if (dispdur) n_item.SubItems[lv_Header_Ch_WorkName.Index].Text = n_Status.ch_s_Sche_Name; // n_Status.ch_s_Work_Name; 순서바꿈
                    else n_item.SubItems[lv_Header_Ch_WorkName.Index].Text = "";
                }

                //+ Revision By LBG - 22.11.18 : Alarm이 있을 경우 해당 색상을 변경 
                if (n_Status.ch_s_Exist_Alarm)
                {                        
                    if (n_item.ForeColor == Color.Blue)
                    {
                        n_item.ForeColor = Color.Red;
                        n_item.BackColor = Color.Yellow;
                    }
                    else if(n_item.ForeColor == Color.Red)
                    {
                        n_item.ForeColor = Color.Blue;
                        n_item.BackColor = bColor;
                    }
                    else
                    {
                        n_item.ForeColor = Color.Red;
                        n_item.BackColor = Color.Yellow;
                    }
                }
                else
                {
                    if (dispdur)
                    {
                        switch (n_Status.ch_s_Step_Type)
                        {
                                
                            case STEP_TYPE.CHARGE:
                                fColor = Color.Red;
                                break;

                            case STEP_TYPE.DISCHARGE:
                                fColor = Color.Blue;
                                break;

                            case STEP_TYPE.PATTERN:
                                fColor = Color.BlueViolet;
                                break;

                            case STEP_TYPE.OCV:  
                            case STEP_TYPE.REST:
                                fColor = Color.DarkGreen; //.Green; //.BlueViolet;
                                break;

                            case STEP_TYPE.ACIA:
                            case STEP_TYPE.INSULATE:
                                fColor = Color.DarkGoldenrod; //.DarkOrange;                                    
                                break;

                            case STEP_TYPE.WORK_END:
                            case STEP_TYPE.STOP:
                            case STEP_TYPE.NONE:
                                fColor = Color.Black;
                                break;  // ghbaik

                            default:
                                fColor = Color.Indigo;
                                break;  // ghbaik
                        }

                        if (fColor == Color.Black)
                        {
                            n_item.UseItemStyleForSubItems = true;
                            n_item.ForeColor = Color.Black;
                            n_item.Font = nFntNorm;
                            n_item.BackColor = bColor;
                        }
                        else
                        {
                            n_item.UseItemStyleForSubItems = false;
                            for (int i2 = 0; i2 < n_item.SubItems.Count; i2++)
                            {
                                n_item.SubItems[i2].Font = nFntBold;

                                n_item.SubItems[i2].ForeColor = fColor;
                                if ((i2 < 4) || (i2 == 7) || (i2 == 8))
                                {
                                    n_item.SubItems[i2].BackColor = bColorUsed;
                                }
                                else
                                {
                                    n_item.SubItems[i2].BackColor = bColor;
                                }
                                    
                            }
                        }
                    }
                    else
                    {
                        n_item.UseItemStyleForSubItems = true;
                        n_item.ForeColor = Color.Black;
                        if (n_Status.ch_s_Volt > 0.1f)
                        {
                            n_item.Font = nFntBold;
                            n_item.BackColor = bColor; // Color.PowderBlue;// .LightCyan; //.WhiteSmoke;
                        }
                        else
                        {
                            n_item.Font = nFntNorm;
                            n_item.BackColor = Color.White;
                        }
                    }
                }
                //-
            }
            lv_CH_State.EndUpdate();                
        }
        // -------------------
        // c_num : 0~  (Ch number - 1)
        // ---------------------
        public delegate void Delegate_Disp_Data_ChOnly(int c_num);
        public void Display_Data_ChOnly(int c_num)
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Disp_Data_ChOnly(Display_Data_ChOnly);
                this.Invoke(d, new object[] { c_num });
                return;
            }

            if (m_CH_Status.Count < c_num) return;

            Font nFntBold = new Font("Tahome", 9.5f); //, FontStyle.Bold);
            Font nFntNorm = new Font("Tahome", 9.5f);
            Color fColor = Color.Black;
            Color bColor = Color.Honeydew; //.Lavender; //.PowderBlue;
            Color bColorUsed = Color.LightBlue; //.LightBlue; //.MediumSlateBlue;

            lv_CH_State.BeginUpdate();

            bool dispdur = true;
            int index = c_num; // c_num-1;

            Display_Channel_Status n_Status = m_CH_Status[index];
            //ListViewItem n_item = lv_CH_State.Items[index];

            lv_CH_State.Items[index].SubItems[lv_Header_Ch_StepNo.Index].Text = n_Status.ch_s_Step_No.ToString();

            // ----------------------------------
            // ghbaik
            // ----------------------------------
            //dispdur = true;

            //if (i < 12) n_Status.ch_s_Volt = 2;
            //if (i < 10)
            //    n_Status.ch_s_Step_Type = (STEP_TYPE)(i % 8);

            switch (n_Status.ch_s_Step_Type)
            {
                case STEP_TYPE.PAUSE: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "PAUSE"; break;
                case STEP_TYPE.READY: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "READY"; break;

                case STEP_TYPE.CYCLE_START: break; // lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "Cycle Start"; break;
                case STEP_TYPE.CHARGE: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "CHARGE"; break;
                case STEP_TYPE.DISCHARGE: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "DISCHARGE"; break;
                case STEP_TYPE.PATTERN: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "PATTERN"; break;
                case STEP_TYPE.OCV: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "OCV"; break;
                case STEP_TYPE.REST: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "REST"; break;
                case STEP_TYPE.ACIA: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "ACIA"; break;
                case STEP_TYPE.INSULATE: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "Insulate"; break;
                case STEP_TYPE.CYCLE_END: break; // lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "Cycle End"; break;

                case STEP_TYPE.WAIT: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "WAIT"; break;
                case STEP_TYPE.STOP: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "STOP"; break;
                case STEP_TYPE.WORK_END: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "COMPLETE"; break; // dispdur = false; break;
                //default: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Type.Index].Text = "StandBy"; dispdur = false; break;  // ghbaik
            }

            //+ Add By LBG - 22.11.18 : Step Mode 추가
            if (n_Status.ch_s_Step_Type == STEP_TYPE.CHARGE || n_Status.ch_s_Step_Type == STEP_TYPE.DISCHARGE)
            {
                switch (n_Status.ch_s_Step_Mode)
                {
                    case STEP_MODE.CCCV: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Mode.Index].Text = "CC/CV"; break;
                    case STEP_MODE.CC: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Mode.Index].Text = "CC"; break;
                    case STEP_MODE.CP: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Mode.Index].Text = "CP"; break;
                    case STEP_MODE.CR: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Mode.Index].Text = "CR"; break;
                    case STEP_MODE.CV: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Mode.Index].Text = "CV"; break;
                    case STEP_MODE.CPCV:lv_CH_State.Items[index].SubItems[lv_Header_Ch_Mode.Index].Text = "CP/CV"; break;
                    default: lv_CH_State.Items[index].SubItems[lv_Header_Ch_Mode.Index].Text = ""; break;
                }
            }
            else
            {
                // ghbaik
                lv_CH_State.Items[index].SubItems[lv_Header_Ch_Mode.Index].Text = "";
            }
            //-

            // 상태 코드 추가
            // ghbaik
            lv_CH_State.Items[index].SubItems[lv_Header_Ch_Code.Index].Text = n_Status.ch_s_Code;
            
            TimeSpan tdiff = new TimeSpan(0, 0, 0, 0, 0);

            lv_CH_State.Items[index].Font = nFntBold;

            // -------------------------
            // Step Time
            // -------------------------
            //if (!n_Status.ch_s_isPaused)
            //{
            //    tdiff = DateTime.Now - n_Status.ch_s_Step_Time;
            //}
            //tdiff = tdiff.Add(n_Status.ch_s_Spent_Time);
            tdiff = n_Status.ch_s_Spent_Time;

            if (tdiff.Days > 0)
            {
                lv_CH_State.Items[index].SubItems[lv_Header_Ch_StepTime.Index].Text = tdiff.Days.ToString("D2") + " " + tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
            }
            else
            {
                lv_CH_State.Items[index].SubItems[lv_Header_Ch_StepTime.Index].Text = tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
            }

            // -------------------------
            // Total
            // -------------------------
            //tdiff = new TimeSpan(0, 0, 0, 0);
            //if (!n_Status.ch_s_isPaused)
            //{
            //    tdiff = DateTime.Now - n_Status.ch_s_Total_Time;
            //}
            //tdiff = tdiff.Add(n_Status.ch_s_Spent_Time);
            tdiff = n_Status.ch_s_TotSpent_Time;

            if (tdiff.Days > 0)
            {
                lv_CH_State.Items[index].SubItems[lv_Header_Ch_TotalTime.Index].Text = tdiff.Days.ToString("D2") + " " + tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
            }
            else
            {
                lv_CH_State.Items[index].SubItems[lv_Header_Ch_TotalTime.Index].Text = tdiff.Hours.ToString("D2") + ":" + tdiff.Minutes.ToString("D2") + ":" + tdiff.Seconds.ToString("D2");
            }

            lv_CH_State.Items[index].SubItems[lv_Header_Ch_Volt.Index].Text = n_Status.ch_s_Volt.ToString("0.000");
            lv_CH_State.Items[index].SubItems[lv_Header_Ch_Curr.Index].Text = n_Status.ch_s_Curr.ToString("0.000");
            lv_CH_State.Items[index].SubItems[lv_Header_Ch_Capa.Index].Text = n_Status.ch_s_Capa.ToString("0.000");

            // Energy 추가
            lv_CH_State.Items[index].SubItems[lv_Header_Ch_Energy.Index].Text = n_Status.ch_s_Energy.ToString("0.000");  //"0.000"; // n_Status.ch_s_Energy
            // Power 추가
            lv_CH_State.Items[index].SubItems[lv_Header_Ch_Power.Index].Text = n_Status.ch_s_Power.ToString("0.000");

            if (n_Status.ch_s_Temp > -40)
            {
                lv_CH_State.Items[index].SubItems[lv_Header_Ch_Temperature.Index].Text = n_Status.ch_s_Temp.ToString("0.0");
            }
            else
            {
                lv_CH_State.Items[index].SubItems[lv_Header_Ch_Temperature.Index].Text = "";
            }

            lv_CH_State.Items[index].SubItems[lv_Header_Ch_ScheName.Index].Text = n_Status.ch_s_Work_Name; //n_Status.ch_s_Sche_Name; 순서바꿈

            //if (n_Status.ch_s_MUX_Status)
            //{
            //    //n_item.SubItems[lv_Header_Ch_MUX.Index].Text = "○";
            //}
            //else
            //{
            //    //n_item.SubItems[lv_Header_Ch_MUX.Index].Text = "X";
            //}

            lv_CH_State.Items[index].SubItems[lv_Header_Ch_WorkName.Index].Text = n_Status.ch_s_Sche_Name; // n_Status.ch_s_Work_Name; 순서바꿈


            //+ Revision By LBG - 22.11.18 : Alarm이 있을 경우 해당 색상을 변경 
            if (n_Status.ch_s_Exist_Alarm)
            {
                if (lv_CH_State.Items[index].ForeColor == Color.Blue)
                {
                    lv_CH_State.Items[index].ForeColor = Color.Red;
                    lv_CH_State.Items[index].BackColor = Color.Yellow;
                }
                else if (lv_CH_State.Items[index].ForeColor == Color.Red)
                {
                    lv_CH_State.Items[index].ForeColor = Color.Blue;
                    lv_CH_State.Items[index].BackColor = Color.LightBlue;
                }
                else
                {
                    lv_CH_State.Items[index].ForeColor = Color.Red;
                    lv_CH_State.Items[index].BackColor = Color.Yellow;
                }
            }
            else
            {
                if (dispdur)
                {
                    switch (n_Status.ch_s_Step_Type)
                    {
                        case STEP_TYPE.CHARGE:
                            fColor = Color.Red;
                            break;

                        case STEP_TYPE.DISCHARGE:
                            fColor = Color.Blue;
                            break;

                        case STEP_TYPE.PATTERN:
                            fColor = Color.BlueViolet;
                            break;

                        case STEP_TYPE.OCV:
                        case STEP_TYPE.REST:
                            fColor = Color.DarkGreen; //.Green; //.BlueViolet;
                            break;

                        case STEP_TYPE.ACIA:
                        case STEP_TYPE.INSULATE:
                            fColor = Color.DarkGoldenrod; //.DarkOrange;                                    
                            break;

                        case STEP_TYPE.WORK_END:
                        case STEP_TYPE.STOP:
                        case STEP_TYPE.NONE:
                            fColor = Color.Black;
                            break;  // ghbaik

                        default:
                            fColor = Color.Indigo;
                            break;  // ghbaik
                    }

                    if (fColor == Color.Black)
                    {
                        lv_CH_State.Items[index].UseItemStyleForSubItems = true;
                        lv_CH_State.Items[index].ForeColor = Color.Black;
                        lv_CH_State.Items[index].Font = nFntBold;
                        lv_CH_State.Items[index].BackColor = bColor; // Color.LightBlue; // .LightCyan; //.WhiteSmoke;
                    }
                    else
                    {
                        lv_CH_State.Items[index].UseItemStyleForSubItems = false;
                        for (int i2 = 0; i2 < lv_CH_State.Items[index].SubItems.Count; i2++)
                        {
                            lv_CH_State.Items[index].SubItems[i2].Font = nFntBold;

                            lv_CH_State.Items[index].SubItems[i2].ForeColor = fColor;
                            if ((i2 < 4) || (i2 == 7) || (i2 == 8))
                            {
                                lv_CH_State.Items[index].SubItems[i2].BackColor = bColorUsed;
                            }
                            else
                            {
                                lv_CH_State.Items[index].SubItems[i2].BackColor = bColor;
                            }

                        }
                    }
                }
                else
                {
                    lv_CH_State.Items[index].UseItemStyleForSubItems = true;
                    lv_CH_State.Items[index].ForeColor = Color.Black;
                    if (n_Status.ch_s_Volt > 0.1f)
                    {
                        lv_CH_State.Items[index].Font = nFntBold;
                        lv_CH_State.Items[index].BackColor = bColor; // Color.LightBlue; //.WhiteSmoke;
                    }
                    else
                    {
                        lv_CH_State.Items[index].Font = nFntNorm;
                        lv_CH_State.Items[index].BackColor = Color.White;
                    }
                }
            }
            lv_CH_State.EndUpdate();
            
        }


        // ghbaik
        private void lv_CH_State_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (lv_CH_State.SelectedItems.Count > 0)
            {
                int itemindex = lv_CH_State.SelectedItems[0].Index;
                if (itemindex >= 0)
                {
                    m_Sel_Ch_Index = itemindex;             // Ch 설정 
                    m_MainFrame.Cur_CH_NO = itemindex;      // main에도 반영

                    Clear_Pattern_Info();
                    //OnRenewChInformation?.Invoke(itemindex); ghbaik


                    // ------------------------------------
                    // 선택된 Ch index 설정
                    // ------------------------------------
                    int[] newary = new int[lv_CH_State.SelectedItems.Count];
                    for (int i = 0; i < newary.Length; i++)
                    {
                        newary[i] = lv_CH_State.SelectedItems[i].Index;
                    }
                    m_MainFrame.SetScheduleSelection(newary);

                    //int i1 = lv_CH_State.SelectedItems[0].Index;
                    //int i2 = lv_CH_State.SelectedItems[1].Index;
                }
            }
        }

        // -----------------------------------------
        // ghbaik
        // -----------------------------------------
        private delegate void Delegate_Clear_PatternInfo();
        public void Clear_Pattern_Info()
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Clear_PatternInfo(Clear_Pattern_Info);
                this.Invoke(d, new object[] { });
                return;
            }
            lv_Pattern_State.Items.Clear();
        }

        private delegate void Delegate_Disp_PatternInfo(int ch, int no, string stype, string smode, string svalue, string stime);
        public void Display_PatternInfo(int ch, int no, string stype, string smode, string svalue, string stime)
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Disp_PatternInfo(Display_PatternInfo);
                this.Invoke(d, new object[] { ch, no, stype, smode, svalue, stime });
                return;
            }

            if (m_Sel_Ch_Index >= 0 && m_Sel_Ch_Index == ch)
            {
                if (lv_Pattern_State.Items.Count > m_pattern_rows)
                {
                    lv_Pattern_State.Items.RemoveAt(m_pattern_rows);
                }

                ListViewItem n_Item = new ListViewItem(no.ToString());
                n_Item.SubItems.Add(stype);
                n_Item.SubItems.Add(smode);
                n_Item.SubItems.Add(svalue);
                n_Item.SubItems.Add(stime);

                lv_Pattern_State.Items.Insert(0, n_Item); // .Add(n_Item);

                //OnRenewChInformation?.Invoke(ch); //ghbaik
            }
        }


        /// <summary>
        /// DataTable로 넘겨 줄 경우
        /// </summary>
        /// <param name="n_dt_Pattern">Pattern 정보를 담고 있는 Data Table</param>
        /// Data Table의 Column 종류와 Name은 => Time, Pulse, Ref으로 구성,
        /// Time은 초단위
        /// Pulse는 공정 모드, 0:CC, 1:CP, 2:CR
        /// Ref는 동작 설정 값, CC:A, CP:W, CR:Ω => 마이너스:방전, 플러스:충전
        //public void Disp_Pattern_Info(DataTable n_dt_Pattern)
        //{
        //    if(n_dt_Pattern != null && n_dt_Pattern.Rows.Count > 0)
        //    {
        //        List<ListViewItem> n_ItemList = new List<ListViewItem>();

        //        for(int i = 0; i < n_dt_Pattern.Rows.Count; i++)
        //        {
        //            float n_fTime = 0f;
        //            float.TryParse(n_dt_Pattern.Rows[i]["Time"].ToString(), out n_fTime);

        //            int n_iPulse = 0;
        //            int.TryParse(n_dt_Pattern.Rows[i]["Pulse"].ToString(), out n_iPulse);

        //            float n_fRef = 0f;
        //            float.TryParse(n_dt_Pattern.Rows[i]["Ref"].ToString(), out n_fRef);

        //            string n_sType  = string.Empty;
        //            string n_sMode  = string.Empty;
        //            string n_sRef   = string.Empty;
        //            string n_sTime  = n_fTime.ToString();

        //            if (n_fRef >= 0)    {   n_sType = "Charge";     }
        //            else                {   n_sType = "Discharge";  }

        //            if (n_iPulse == 0)      {   n_sMode = "CC"; n_sRef = n_fRef.ToString(); }   //n_sRef = n_fRef.ToString("0 A");  }   // 단위를 표시 할 경우 주석 처리된 코드 사용
        //            else if (n_iPulse == 1) {   n_sMode = "CP"; n_sRef = n_fRef.ToString(); }   //n_sRef = n_fRef.ToString("0 W");  }   // 단위를 표시 할 경우 주석 처리된 코드 사용
        //            else if (n_iPulse == 2) {   n_sMode = "CR"; n_sRef = n_fRef.ToString(); }   //n_sRef = n_fRef.ToString("0 Ω"); }   // 단위를 표시 할 경우 주석 처리된 코드 사용

        //            ListViewItem n_Item = new ListViewItem((i + 1).ToString());
        //            n_Item.SubItems.Add(n_sType);
        //            n_Item.SubItems.Add(n_sMode);
        //            n_Item.SubItems.Add(n_sRef);
        //            n_Item.SubItems.Add(n_sTime);

        //            n_ItemList.Add(n_Item);
        //        }

        //        if (n_ItemList.Count > 0)
        //        {
        //            lv_Pattern_State.Items.AddRange(n_ItemList.ToArray());
        //        }
        //    }
        //}

        /// <summary>
        /// List 혹은 Array로 넘겨 줄 경우
        /// Data 정의는 clsDefine에 정의 되어 있음
        /// </summary>
        /// <param name="n_Pattern_List">Pattern의 모든 정보를 담고 있는 구조체 List</param>
        //public void Disp_Pattern_Info(List<Pattern_Info> n_Pattern_List)
        //{
        //    if(n_Pattern_List != null && n_Pattern_List.Count > 0)
        //    {
        //        List<ListViewItem> n_ItemList = new List<ListViewItem>();

        //        for(int i = 0; i < n_Pattern_List.Count; i++)
        //        {
        //            Pattern_Info n_Info = n_Pattern_List[i];

        //            //string n_sRef_Unit = string.Empty;

        //            //if (n_Info.Mode.Equals("CC"))       {   n_sRef_Unit = " A";  }
        //            //else if (n_Info.Mode.Equals("CP"))  {   n_sRef_Unit = " W";  }
        //            //else if (n_Info.Mode.Equals("CR"))  {   n_sRef_Unit = " Ω"; }

        //            ListViewItem n_Item = new ListViewItem(n_Info.Step_No.ToString());
        //            n_Item.SubItems.Add(n_Info.Type);
        //            n_Item.SubItems.Add(n_Info.Mode);
        //            n_Item.SubItems.Add(n_Info.Ref);
        //            //n_Item.SubItems.Add(n_Info.Ref + n_sRef_Unit); // 단위를 붙일 경우 위의 주석을 해제하고 이 코드 사용
        //            n_Item.SubItems.Add(n_Info.Time.ToString());

        //            n_ItemList.Add(n_Item);
        //        }

        //        if (n_ItemList.Count > 0)
        //        {
        //            lv_Pattern_State.Items.AddRange(n_ItemList.ToArray());
        //        }
        //    }
        //}

        //private delegate void delegate_Set_Pattern_Idx(int n_iPattern_Idx);
        /// <summary>
        /// 현재 진행 중인 Pattern의 Index(Step No)를 넘겨 주면 해당 Index로 Listview를 스크롤
        /// </summary>
        /// <param name="n_iPattern_Idx">Pattern 진행 Step No, 0 Base</param>
        //public void Set_Pattern_Idx(int n_iPattern_Idx)
        //{
        //    if (this.InvokeRequired)
        //    {
        //        var d = new delegate_Set_Pattern_Idx(Set_Pattern_Idx);
        //        this.Invoke(d, new object[] { n_iPattern_Idx });
        //    }
        //    else
        //    {
        //        if(lv_Pattern_State.Items.Count > 0)
        //        {
        //            lv_Pattern_State.BeginUpdate();

        //            if (n_iPattern_Idx > 0)
        //            {
        //                lv_Pattern_State.Items[n_iPattern_Idx - 1].BackColor = Color.White;                         // 기존 색을 변경한 것을 원복
        //            }

        //            lv_Pattern_State.Items[n_iPattern_Idx].BackColor = Color.Orange;                                // 지정된 Index에 색칠

        //            int n_MoveRowIndex = Math.Min(Math.Max(0, n_iPattern_Idx), lv_Pattern_State.Items.Count - 1);   // 지정된 Index로 이동하기 위한 중간 위치 계산
        //            lv_Pattern_State.EnsureVisible(n_MoveRowIndex);                                                 // 계산된 값을 기준으로 Listview 이동

        //            lv_Pattern_State.EndUpdate();
        //        }
        //    }
        //}

        private void lv_CH_State_MouseClick(object sender, MouseEventArgs e)
        {
            if (lv_CH_State.Items.Count > 0)
            {
                if (e.Button == MouseButtons.Right)
                {
                    //+ Revision By LBG : 백이사님 요청으로 Popup Menu 변경 (Form -> Menustrip)
                    //int n_iCur_CH_No = -1;

                    //ListViewItem n_CurGroupItem = lv_CH_State.GetItemAt(e.X, e.Y);
                    //n_iCur_CH_No = n_CurGroupItem.Index;

                    //if (n_iCur_CH_No >= 0)
                    //{
                    //    frmCH_Status_Popup n_Popup_Menu = new frmCH_Status_Popup(m_CH_Status[n_iCur_CH_No].ch_s_Exist_Alarm);
                    //    //frmCH_Status_Popup n_Popup_Menu = new frmCH_Status_Popup(true);
                    //    n_Popup_Menu.StartPosition = FormStartPosition.Manual;
                    //    n_Popup_Menu.Location = Cursor.Position;

                    //    if (n_Popup_Menu.ShowDialog() == DialogResult.OK)
                    //    {
                    //        OnPopupMenu_Event?.Invoke(n_iCur_CH_No, n_Popup_Menu.Popup_Menu_Ret);
                    //    }
                    //}
                    //-

                    Point n_StartLocation = lv_CH_State.PointToScreen(e.Location);
                    cms_Popup.Show(n_StartLocation);
                }
            }
        }

        // -------------------------------
        //
        // -------------------------------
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
                    // 
                    // --------------------------------------
                    if (m_CH_Status.Count > 0)
                    {
                        Display_Data();
                    }

                }
            }

            if (t002.enable)
            {
                t002.tick++;
                if (t002.tick >= t002.limit)
                {
                    t002.tick = 0;

                    // --------------------------------------
                    // 
                    // --------------------------------------
                    if (m_Disp_AUX_Val != null)
                    {
                        if (m_Disp_AUX_Val.Count > 0)
                        {
                            Update_AUX();
                        }
                    }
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
                case 2: t001.Reset(); break;
            }
        }

        private void ucChannel_Status_Resize(object sender, EventArgs e)
        {
            lbl_sep1.Left = lv_CH_State.Left;
            if (m_iCH_Cnt > 20)
            {
                lbl_sep1.Width = lv_CH_State.Width - 20;
            }
            else
            {
                lbl_sep1.Width = lv_CH_State.Width;
            }

            lbl_sep2.Left = lv_Pattern_State.Left;
            lbl_sep2.Width = lv_Pattern_State.Width;


            m_pattern_rows = (int)((float)(lv_Pattern_State.Height - 22) / 18.2f);
            if (m_pattern_rows < 10) m_pattern_rows = 10;

            lbl_sep3.Left = lv_AUX_State.Left;
            lbl_sep3.Width = lv_AUX_State.Width;

            lbl_sep4.Left = lv_CAN_State.Left;
            lbl_sep4.Width = lv_CAN_State.Width;

            lbl_sep5.Left = lv_CAN_State.Left;
            lbl_sep5.Width = lv_CAN_State.Width;
        }

        // ----------------------------------------------
        //
        // ----------------------------------------------
        public delegate void Delegate_Switch_Tabs(int tabindex);
        public void Active_Tab_Page(int tabindex)
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Switch_Tabs(Active_Tab_Page);
                this.Invoke(d, new object[] { tabindex });

                return;
            }
            try
            {
                tabs.SelectedIndex = tabindex;
            }
            catch { }
        }


        //+ Add by LBG - 230110 : 메인화면에 AUX Data Display를 위한 Delegate와 Function 추가
        public delegate void Delegate_Disp_AUX();
        public void Display_AUX()
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Disp_Data(Display_AUX);
                this.Invoke(d, new object[] { });
            }
            else
            {
                if (m_Disp_AUX_Val != null && m_Disp_AUX_Val.Count > 0)
                {
                    lv_AUX_State.BeginUpdate();

                    if (lv_AUX_State.Items.Count > 0)
                    {
                        lv_AUX_State.Items.Clear();
                    }

                    lv_AUX_State.BackColor = Color.Honeydew;

                    List<ListViewItem> n_Item_List = new List<ListViewItem>();
                    float fval = 0;
                    for (int i = 0; i < m_Disp_AUX_Val.Count; i++)
                    {
                        Display_AUX_Data n_Data = m_Disp_AUX_Val[i];

                        ListViewItem n_Item = new ListViewItem((i + 1).ToString("00"));
                        n_Item.SubItems.Add(n_Data.AUX_Name);
                        n_Item.SubItems.Add(n_Data.AUX_Lower);
                        n_Item.SubItems.Add(n_Data.AUX_Upper);
                        n_Item.SubItems.Add(n_Data.AUX_Value);

                        fval = 0;
                        float.TryParse(n_Data.AUX_Value, out fval);

                        n_Item.BackColor = Color.White;
                        if (fval > 0.1f)
                        {
                            n_Item.ForeColor = Color.DarkBlue;
                        }
                        else
                        {
                            n_Item.ForeColor = Color.Gainsboro;
                        }
                        n_Item_List.Add(n_Item);
                    }

                    lv_AUX_State.Items.AddRange(n_Item_List.ToArray());
                

                    lv_AUX_State.EndUpdate();
                }
                else
                {
                    if (lv_AUX_State.Items.Count > 0)
                    {
                        lv_AUX_State.Items.Clear();
                    }
                }
            }
        }
        // ----
        //
        // ----
        public delegate void Delegate_Update_AUX();
        public void Update_AUX()
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Update_AUX(Update_AUX);
                this.Invoke(d, new object[] { });
            }
            else
            {

                if (m_Disp_AUX_Val != null && m_Disp_AUX_Val.Count > 0)
                {
                    lv_AUX_State.BeginUpdate();

                    List<ListViewItem> n_Item_List = null;
                    float fval = 0;
                    int slen = 0, ival = 0;

                    if (lv_AUX_State.Items.Count == 0)
                    {
                        n_Item_List = new List<ListViewItem>();
                    }

                    for (int i = 0; i < m_Disp_AUX_Val.Count; i++)
                    {
                        if (lv_AUX_State.Items.Count >= m_Disp_AUX_Val.Count)
                        {
                            lv_AUX_State.Items[i].SubItems[4].Text = m_Disp_AUX_Val[i].AUX_Value;

                            fval = 0;
                            slen = m_Disp_AUX_Val[i].AUX_Value.Length;
                            if (slen > 2)
                            {
                                float.TryParse(m_Disp_AUX_Val[i].AUX_Value.Substring(0, slen - 1), out fval);

                                lv_AUX_State.Items[i].BackColor = Color.White;
                                if (fval > 0.1f)
                                {
                                    if (i < 3) lv_AUX_State.Items[i].ForeColor = Color.DimGray;
                                    else lv_AUX_State.Items[i].ForeColor = Color.DarkBlue;
                                }
                                else
                                {
                                    lv_AUX_State.Items[i].ForeColor = Color.Gainsboro;
                                }
                            }
                            else
                            {
                                lv_AUX_State.Items[i].BackColor = Color.White;
                                lv_AUX_State.Items[i].ForeColor = Color.Gainsboro;
                            }
                        }
                        else
                        {
                            Display_AUX_Data n_Data = m_Disp_AUX_Val[i];

                            ListViewItem n_Item = new ListViewItem((i + 1).ToString("00"));
                            n_Item.SubItems.Add(n_Data.AUX_Name);
                            n_Item.SubItems.Add(n_Data.AUX_Lower);
                            n_Item.SubItems.Add(n_Data.AUX_Upper);
                            n_Item.SubItems.Add(n_Data.AUX_Value);

                            fval = 0;
                            float.TryParse(n_Data.AUX_Value, out fval);
                            fval *= 10;
                            ival = (int)(Math.Abs(fval) * 100.0f);

                            n_Item.BackColor = Color.White;
                            if (ival > 1)
                            {
                                n_Item.ForeColor = Color.DarkBlue;
                            }
                            else
                            {
                                // --------------------------
                                // 전압값이 0.1V 이하거나
                                // 온도가 0~0.1도 사이인 경우
                                // --------------------------
                                n_Item.ForeColor = Color.Gainsboro;
                            }
                            n_Item_List.Add(n_Item);
                        }

                        if (lv_AUX_State.Items.Count < m_Disp_AUX_Val.Count)
                        {
                            lv_AUX_State.Items.Clear();
                            lv_AUX_State.Items.AddRange(n_Item_List.ToArray());
                        }
                    
                    }
                    lv_AUX_State.EndUpdate();             
                }
            }
        }
        //-


        //+ Add by LBG - 230110 : 메인화면에 CAN Data Display를 위한 Delegate와 Function 추가
        private delegate void Delegate_Disp_CAN();
        private void Display_CAN()
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Disp_Data(Display_CAN);
                this.Invoke(d, new object[] { });
            }
            else
            {
                if (m_Disp_CAN_Val != null && m_Disp_CAN_Val.Count > 0)
                {
                    lv_CAN_State.BeginUpdate();

                    lv_CAN_State.BackColor = Color.Honeydew;

                    if (lv_CAN_State.Items.Count > 0)
                    {
                        lv_CAN_State.Items.Clear();
                    }
                
                    List<ListViewItem> n_Item_List = new List<ListViewItem>();
                    float fval = 0;
                    for (int i = 0; i < m_Disp_CAN_Val.Count; i++)
                    {
                        Display_CAN_Data n_Data = m_Disp_CAN_Val[i];

                        ListViewItem n_Item = new ListViewItem((i + 1).ToString("00"));
                        n_Item.SubItems.Add(n_Data.CAN_Name);
                        n_Item.SubItems.Add(n_Data.CAN_Value);

                        fval = 0;
                        float.TryParse(n_Data.CAN_Value, out fval);

                        n_Item.BackColor = Color.White;
                        if (fval > 0.1f)
                        {
                            n_Item.ForeColor = Color.DarkBlue;
                        }
                        else if (fval == 0)
                        {
                            n_Item.ForeColor = Color.Silver;
                        }
                        else
                        {
                            n_Item.ForeColor = Color.Gainsboro;
                        }

                        n_Item_List.Add(n_Item);
                    }

                    lv_CAN_State.Items.AddRange(n_Item_List.ToArray());
                

                    lv_CAN_State.EndUpdate();
                }
                else
                {
                    if (lv_CAN_State.Items.Count > 0)
                    {
                        lv_CAN_State.Items.Clear();
                    }
                }
            }
        }

        //private void lv_AUX_State_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    ListViewItem n_item = (ListViewItem)sender;
        //    n_item.Selected = false;
        //}

        //+ Add By LBG - 23.01.30 : 백이사님 요청으로 Popup Menu 변경 (Form -> Menustrip)
        private void cms_bt_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem n_Item = (ToolStripMenuItem)sender;
            string n_CtrlName = n_Item.Name;

            CH_Status_Popup_Ret n_Menu_Ret = CH_Status_Popup_Ret.None;
            switch (n_CtrlName)
            {
                case "cms_bt_WorkStart":
                    n_Menu_Ret = CH_Status_Popup_Ret.WorkStart;
                    break;
                case "cms_bt_WorkStop":     // 사용 안함
                    n_Menu_Ret = CH_Status_Popup_Ret.WorkStop;
                    break;
                case "cms_bt_WorkStop_Now":
                    n_Menu_Ret = CH_Status_Popup_Ret.WorkStop_Now;
                    break;
                case "cms_bt_WorkStop_Step":
                    n_Menu_Ret = CH_Status_Popup_Ret.WorkStop_Step;
                    break;
                case "cms_bt_WorkStop_Cycle":
                    n_Menu_Ret = CH_Status_Popup_Ret.WorkStop_Cycle;
                    break;
                case "cms_bt_WorkReserve":
                    n_Menu_Ret = CH_Status_Popup_Ret.WorkReserve;
                    break;
                case "cms_bt_WorkPause":
                    n_Menu_Ret = CH_Status_Popup_Ret.WorkPause;
                    break;
                case "cms_bt_ContinueStart":
                    n_Menu_Ret = CH_Status_Popup_Ret.ContinueStart;
                    break;
                case "cms_bt_NextStep":
                    n_Menu_Ret = CH_Status_Popup_Ret.NextStep;
                    break;
                case "cms_bt_Initialize":
                    n_Menu_Ret = CH_Status_Popup_Ret.Initialize;
                    break;
                case "cms_bt_AlarmClear":
                    n_Menu_Ret = CH_Status_Popup_Ret.AlarmClear;
                    break;
                case "cms_bt_ScheduleView":
                    n_Menu_Ret = CH_Status_Popup_Ret.ScheduleView;
                    break;
                case "cms_bt_ResultView":
                    n_Menu_Ret = CH_Status_Popup_Ret.ResultView;
                    break;
                case "cms_bt_GraphView":
                    n_Menu_Ret = CH_Status_Popup_Ret.GraphView;
                    break;
            }

            if(n_Menu_Ret != CH_Status_Popup_Ret.None)
            {
                if (m_Sel_Ch_Index >= 0)
                {
                    OnPopupMenu_Event?.Invoke(m_Sel_Ch_Index, n_Menu_Ret);
                }
            }
        }

        //
        // ghbaik
        // 
        private delegate void Delegate_Set_cms_Enable();
        private void Set_cms_Menu_Enable()
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Set_cms_Enable(Set_cms_Menu_Enable);
                this.Invoke(d, new object[] { });
                return;
            }

        }

        //-

        // ghbaik
        //private void WriteCyclerLogOut(int ch, string msg)
        //{
        //    bool NoError = true;

        //    try
        //    {
        //        if (logCycler[ch] == null) return;
        //    }
        //    catch
        //    {
        //        NoError = false;
        //    }
        //    if (!NoError) return;

        //    try
        //    {
        //        logCycler[ch].WriteLine(msg);
        //        logCycler[ch].Flush();
        //    }
        //    catch { }
        //}
        // -------------------------------------
        // ghbaik
        // -------------------------------------
        //private void CloseCyclerLog(int ch)
        //{
        //    try
        //    {
        //        if (logCycler[ch] != null) logCycler[ch].Close();
        //    }
        //    catch { }

        //    try
        //    {
        //        logCycler[ch] = null;
        //    }
        //    catch { }
        //}

        // ----------------------------------
        //
        // ----------------------------------
        public delegate void Delegate_SaveChannelStatus();
        public void SaveChannelStatus()
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_SaveChannelStatus(SaveChannelStatus);
                this.Invoke(d, new object[] { });
                return;
            }

            if (m_iCH_Cnt < 1) return;

            string msg = "";
            string flpath = "";
            ListViewItem lv = new ListViewItem();
            // StreamWriter logchst;
            for (int i = 0; i < m_iCH_Cnt; i++)
            {
                flpath = Application.StartupPath + "\\log\\Data\\"; 
                try
                {
                    DirectoryInfo di = new DirectoryInfo(flpath);
                    if (di.Exists == false)
                    {
                        di.Create();
                    }
                }
                catch { }
                flpath +=  "CH" + (i + 1).ToString("D3") + "_Status_SNapShot.cst";
                using (StreamWriter logchst = new StreamWriter(flpath, false, System.Text.Encoding.UTF8))
                {

                    lv = lv_CH_State.Items[i];
                    msg = "";
                    for (int m = 0; m < lv.SubItems.Count; m++)
                    {
                        if (m == (lv.SubItems.Count - 1))
                        {
                            msg += lv.SubItems[m].Text.Trim();
                        }
                        else
                        {
                            msg += lv.SubItems[m].Text.Trim() + ",";
                        }
                    }
                    logchst.WriteLine(msg);
                }
                //logchst.Close();
            }
        }

        public delegate void Delegate_SetPopupEnabledStatus(bool value);
        public void SetPopupEnabledStatus(bool value)
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_SetPopupEnabledStatus(SetPopupEnabledStatus);
                this.Invoke(d, new object[] { value });
                return;
            }

            cms_bt_WorkStart.Enabled = value;

            cms_bt_WorkStop.Enabled = value;
            cms_bt_WorkStop_Now.Enabled = value;

            cms_bt_WorkPause.Enabled = value;
            cms_bt_ContinueStart.Enabled = value;

            // cms_bt_WorkStop_Cycle.Enabled = value;
            // cms_bt_WorkStop_Step.Enabled = value;

            cms_bt_ScheduleView.Enabled = value;
            cms_bt_GraphView.Enabled = value;
        }


        // ----------------------------------
        //
        // ----------------------------------        
        //private void listView1_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        //{
        //    e.DrawDefault = true;
        //}

        //private void listView1_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        //{
        //    //if (this.lv_CH_State.SelectedIndices.Contains(e.ItemIndex))
        //    //{
        //    //    e.SubItem.BackColor = System.Drawing.SystemColors.MenuHighlight;
        //    //}
        //    //else
        //    //{
        //    //    e.SubItem.BackColor = Color.White;
        //    //}
        //    e.DrawBackground();
        //    e.DrawText();
        //}
    }
}