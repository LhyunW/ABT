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

namespace ABT
{
    public partial class frmRecipe_List : Form
    {
        Mainframe m_MainFrame;

        ListViewItem m_CurGroupItem;
        ListViewItem m_CurScheduleItem;

        DirectoryInfo m_dirGroup_Base;
        DirectoryInfo[] m_dirGroup_List;

        DirectoryInfo m_dirSchedule_Base;
        FileInfo[] m_fileSchedule_List;

        string m_sWork_Name;

        bool m_bClose_Chk = false;

        // GHBAIK
        public delegate void RaiseSelectStepEventHandler(int channelindex, string stepfilepath);
        public RaiseSelectStepEventHandler OnStartTest = null;
        int step_Ch_No = 0;

        public int Sel_Ch_No
        {
            get { return step_Ch_No;  }
            set { step_Ch_No = value; }
        }

        public string WORK_NAME
        {
            get
            {
                return m_sWork_Name;
            }
            set
            {
                lb_Work_Name.Text = m_sWork_Name = value;
            }
        }

        string m_sRecipe_Path;

        public string RECIPE_PATH
        {
            get
            {
                return m_sRecipe_Path;
            }
        }

        //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
        public bool LOG_OPT_USE_WorkNm
        {
            get
            {
                return chb_File_Use_Work.Checked;
            }
        }

        // ghbbb
        public bool LOG_OPT_USE_Schedule
        {
            get
            {
                return chb_File_Use_Sche.Checked;
            }
        }

        public bool LOG_OPT_USE_UserInput
        {
            get
            {
                return chb_File_Use_UserInput.Checked;
            }
        }

        public bool LOG_OPT_USE_Time
        {
            get
            {
                return chb_File_Use_Time.Checked;
            }
        }

        public string LOG_OPT_USER_INPUT
        {
            get
            {
                if (chb_File_Use_UserInput.Checked)
                {
                    if (txt_User_Input.Text.Length > 0)
                    {
                        return txt_User_Input.Text;
                    }
                    else
                    {
                        return ""; // string.Empty;
                    }
                }
                else
                {
                    return ""; // string.Empty;
                }
            }
        }
        //-

        public frmRecipe_List(Mainframe n_MainFrame)
        {
            m_MainFrame = n_MainFrame;

            InitializeComponent();

            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                lv_Recipe_Safty.Items[0].SubItems[1].Text = "1. 전압 (V)";
                lv_Recipe_Safty.Items[1].SubItems[1].Text = "2. 전류 (A)";
                lv_Recipe_Safty.Items[2].SubItems[1].Text = "3. Chamber 온도 (℃)";
                lv_Recipe_Safty.Items[3].SubItems[1].Text = "4. Chiller 온도 (℃)";
                lv_Recipe_Safty.Items[4].SubItems[1].Text = "5. DAQ - 전압 (V)";
                lv_Recipe_Safty.Items[5].SubItems[1].Text = "6. DAQ - 온도 (℃)";
                //lv_Recipe_Safty.Items[6].SubItems[1].Text = "7. BMS - SOC (%)";
                //lv_Recipe_Safty.Items[7].SubItems[1].Text = "8. BMS - 전압 (V)";
                //lv_Recipe_Safty.Items[8].SubItems[1].Text = "9. BMS - 온도 (℃)";
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                lv_Recipe_Safty.Items[0].SubItems[1].Text = "1. Voltage (V)";
                lv_Recipe_Safty.Items[1].SubItems[1].Text = "2. Current (A)";
                lv_Recipe_Safty.Items[2].SubItems[1].Text = "3. Chamber Temp. (℃)";
                lv_Recipe_Safty.Items[3].SubItems[1].Text = "4. Chiller Temp. (℃)";
                lv_Recipe_Safty.Items[4].SubItems[1].Text = "5. DAQ - Voltage (V)";
                lv_Recipe_Safty.Items[5].SubItems[1].Text = "6. DAQ - Temp. (℃)";
                //lv_Recipe_Safty.Items[6].SubItems[1].Text = "7. BMS - SOC (%)";
                //lv_Recipe_Safty.Items[7].SubItems[1].Text = "8. BMS - Voltage (V)";
                //lv_Recipe_Safty.Items[8].SubItems[1].Text = "9. BMS - Temp. (℃)";
            }
            //-

            m_sRecipe_Path = string.Empty;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
        }

        private void frmRecipe_List_Load(object sender, EventArgs e)
        {
            Init_Group_List(Application.StartupPath);
        }

        private void Init_Group_List(string n_sPath)
        {
            if (lv_Recipe_Group.Items.Count > 0)
            {
                lv_Recipe_Group.Items.Clear();
            }

            string n_sFullPath = n_sPath + Properties.Resources.Group_Path;

            if (Directory.Exists(n_sFullPath))
            {
                if (m_dirGroup_Base == null)
                {
                    m_dirGroup_Base = new DirectoryInfo(n_sFullPath);
                }

                m_dirGroup_List = m_dirGroup_Base.GetDirectories();

                if (m_dirGroup_List.Length > 0)
                {
                    lv_Recipe_Group.BeginUpdate();
                    for (int i = 0; i < m_dirGroup_List.Length; i++)
                    {
                        ListViewItem n_Item = new ListViewItem((i + 1).ToString());
                        n_Item.SubItems.Add(m_dirGroup_List[i].Name);

                        lv_Recipe_Group.Items.Add(n_Item);
                    }
                    lv_Recipe_Group.EndUpdate();
                }
            }
            else
            {
                Directory.CreateDirectory(n_sFullPath);
                m_dirGroup_Base = new DirectoryInfo(n_sFullPath);
            }
        }

        private void bt_Sel_Ok_Click(object sender, EventArgs e)
        {
            if(lb_Sel_Recipe_Name.Text.Length <= 0)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("스케줄을 선택하지 않으셨습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("You have not selected a schedule.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                m_bClose_Chk = false;
            }
            else
            {
                //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
                //m_bClose_Chk = true;

                int n_iFileName_Length = 0;

                if (chb_File_Use_Work.Checked)
                {
                    n_iFileName_Length = lb_Work_Name.Text.Length;
                }

                if (chb_File_Use_Time.Checked)
                {
                    n_iFileName_Length = n_iFileName_Length + 16;
                }

                if (chb_File_Use_UserInput.Checked)
                {
                    n_iFileName_Length = n_iFileName_Length + txt_User_Input.Text.Length;

                    if (n_iFileName_Length > 0 && 240 >= n_iFileName_Length)
                    {
                        m_bClose_Chk = true;
                    }
                    else
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("'사용자 입력 내용'이 240자를 넘었습니다.\n입력 가능 범위는 240자 이내 입니다.\n\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("'User Input' has more than 240 characters.\nThe range can be up to 240 characters.\n\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                        m_bClose_Chk = false;
                    }
                }
                else
                {
                    m_bClose_Chk = true;
                }
                //-
            }
        }

        private void bt_Sel_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            m_bClose_Chk = true;
            this.Close();
        }

        private void lv_Recipe_Group_MouseClick(object sender, MouseEventArgs e)
        {
            m_CurGroupItem = lv_Recipe_Group.GetItemAt(e.X, e.Y);
            Init_Schedule_List();

            if(lv_Recipe_Step.Items.Count > 0)
            {
                lv_Recipe_Step.Items.Clear();

                for (int i = 0; i < lv_Recipe_Safty.Items.Count; i++)
                {
                    lv_Recipe_Safty.Items[i].Checked = false;

                    lv_Recipe_Safty.Items[i].SubItems[2].Text = "0";
                    lv_Recipe_Safty.Items[i].SubItems[4].Text = "0";
                }
            }
        }

        private void Init_Schedule_List()
        {
            if (lv_Recipe_Schedule.Items.Count > 0)
            {
                lv_Recipe_Schedule.Items.Clear();
            }

            int n_idxRow = lv_Recipe_Group.Items.IndexOf(m_CurGroupItem);
            string n_sFullPath = m_dirGroup_List[n_idxRow].FullName;

            if (Directory.Exists(n_sFullPath))
            {
                m_dirSchedule_Base = new DirectoryInfo(n_sFullPath);

                m_fileSchedule_List = m_dirSchedule_Base.GetFiles("*.xml", System.IO.SearchOption.TopDirectoryOnly);

                if (m_fileSchedule_List != null && m_fileSchedule_List.Length > 0)
                {
                    lv_Recipe_Schedule.BeginUpdate();
                    for (int i = 0; i < m_fileSchedule_List.Length; i++)
                    {
                        ListViewItem n_Item = new ListViewItem((i + 1).ToString());
                        n_Item.SubItems.Add(m_fileSchedule_List[i].Name);

                        lv_Recipe_Schedule.Items.Add(n_Item);
                    }
                    lv_Recipe_Schedule.EndUpdate();
                }
            }
            else
            {
                Directory.CreateDirectory(n_sFullPath);
                m_dirSchedule_Base = new DirectoryInfo(n_sFullPath);
            }
        }

        private void lv_Recipe_Schedule_MouseClick(object sender, MouseEventArgs e)
        {
            m_CurScheduleItem = lv_Recipe_Schedule.GetItemAt(e.X, e.Y);

            int n_idxRow = lv_Recipe_Schedule.Items.IndexOf(m_CurScheduleItem);

            lb_Sel_Recipe_Name.Text = m_CurScheduleItem.SubItems[1].Text;

            m_sRecipe_Path = m_dirSchedule_Base.FullName + "\\" + m_CurScheduleItem.SubItems[1].Text;

            if (lv_Recipe_Step.Items.Count > 0)
            {
                lv_Recipe_Step.Items.Clear();

                for (int i = 0; i < lv_Recipe_Safty.Items.Count; i++)
                {
                    lv_Recipe_Safty.Items[i].Checked = false;

                    lv_Recipe_Safty.Items[i].SubItems[2].Text = "0";
                    lv_Recipe_Safty.Items[i].SubItems[4].Text = "0";
                }
            }

            if (!File.Exists(m_sRecipe_Path))
            {
                return;
            }

            clsRecipeData n_RecipeData = new clsRecipeData(m_MainFrame, m_sRecipe_Path);

            Display_Safety(n_RecipeData);
            Disp_Schedule(n_RecipeData);
        }

        private void Display_Safety(clsRecipeData n_RecipeData)
        {
            for (int i = 0; i < lv_Recipe_Safty.Items.Count; i++)
            {
                ListViewItem n_Item = lv_Recipe_Safty.Items[i];

                switch (i)
                {
                    case 0:     // Voltage
                        n_Item.Checked = true;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Volt_Min.ToString("0.000");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Volt_Max.ToString("0.000");
                        break;
                    case 1:     // Current
                        n_Item.Checked = true;
                        //+ Revision By LBG - 22.11.18 : 전류 조건은 수정 및 입력 안되고 App_Set에 설정되어 있는 값만 표출
                        //n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Curr_Min.ToString("0.000");
                        //n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Curr_Max.ToString("0.000");
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "";
                        n_Item.SubItems[lv_Header_Safty_Range.Index].Text = "";
                        //n_RecipeData.Curr_Max = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Max;
                        //n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Curr_Max.ToString("0.000");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Curr_Max.ToString("0.000");
                        //-
                        break;
                    case 2:     // Capacity
                        n_Item.Checked = n_RecipeData.Capa_Use;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Capa_Min.ToString("0.000");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Capa_Max.ToString("0.000");
                        break;
                    case 3:     // Temp.
                        n_Item.Checked = n_RecipeData.Temp_Use;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Temp_Min.ToString("0.0");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Temp_Max.ToString("0.0");
                        break;
                    //+ Revision by LBG - 230410 : Chamber 안전 조건 추가
                    case 4:     // Chamber
                        n_Item.Checked = n_RecipeData.Chamber_Use;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Chamber_Min.ToString("0.0");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Chamber_Max.ToString("0.0");
                        break;
                    //-
                    //+ Revision by LBG - 230410 : Chiller 안전 조건 추가
                    case 5:     // Chiller
                        n_Item.Checked = n_RecipeData.Chiller_Use;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Chiller_Min.ToString("0.0");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Chiller_Max.ToString("0.0");
                        break;
                        //-
                    #region Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
                    //+ Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
                    //case 4:     // DAQ Voltage
                    //    n_Item.Checked = n_RecipeData.DaqV_Use;
                    //    n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.DaqV_Min.ToString("0.000");
                    //    n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.DaqV_Max.ToString("0.000");
                    //    break;
                    //case 5:     // DAQ Temp.
                    //    n_Item.Checked = n_RecipeData.DaqT_Use;
                    //    n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.DaqT_Min.ToString("0.0");
                    //    n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.DaqT_Max.ToString("0.0");
                    //    break;
                    //case 6:     // BMS SOC
                    //    n_Item.Checked = n_RecipeData.BMSs_Use;
                    //    n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.BMSs_Min.ToString("0");
                    //    n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.BMSs_Max.ToString("0");
                    //    break;
                    //case 7:     // BMS Voltage
                    //    n_Item.Checked = n_RecipeData.BMSv_Use;
                    //    n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.BMSv_Min.ToString("0.000");
                    //    n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.BMSv_Max.ToString("0.000");
                    //    break;
                    //case 8:     // BMS Temp.
                    //    n_Item.Checked = n_RecipeData.BMSt_Use;
                    //    n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.BMSt_Min.ToString("0.0");
                    //    n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.BMSt_Max.ToString("0.0");
                    //    break;
                    //-
                    #endregion
                }
            }
        }

        private void Disp_Schedule(clsRecipeData n_RecipeData)
        {
            if (n_RecipeData.Step_List.Count > 0)
            {
                lv_Recipe_Step.BeginUpdate();
                for (int i = 0; i < n_RecipeData.Step_List.Count; i++)
                {
                    Step_Info n_StepInfo = n_RecipeData.Step_List[i];

                    //+ 1. Step 번호
                    ListViewItem n_Item = new ListViewItem(n_StepInfo.Step_No.ToString());
                    //-

                    //+ 2. Step Type
                    string n_StepBuf = string.Empty;
                    switch (n_StepInfo.Step_Type)
                    {
                        case STEP_TYPE.CYCLE_START:
                            n_StepBuf = "Cycle Start";
                            break;
                        case STEP_TYPE.CHARGE:
                            n_StepBuf = "Charge";
                            break;
                        case STEP_TYPE.DISCHARGE:
                            n_StepBuf = "Discharge";
                            break;
                        case STEP_TYPE.PATTERN:
                            n_StepBuf = "Pattern";
                            break;
                        case STEP_TYPE.OCV:
                            n_StepBuf = "OCV";
                            break;
                        case STEP_TYPE.REST:
                            n_StepBuf = "Rest";
                            break;
                        case STEP_TYPE.ACIA:
                            n_StepBuf = "ACIA";
                            break;
                        case STEP_TYPE.INSULATE:
                            n_StepBuf = "Insulate";
                            break;
                        case STEP_TYPE.CYCLE_END:
                            n_StepBuf = "Cycle End";
                            break;
                        case STEP_TYPE.WORK_END:
                            n_StepBuf = "Schedule End";
                            break;

                        case STEP_TYPE.PAUSE:
                            n_StepBuf = "Pause";
                            break;

                        case STEP_TYPE.READY:
                            n_StepBuf = "Ready";
                            break;
                    }
                    n_Item.SubItems.Add(n_StepBuf);
                    n_StepBuf = string.Empty;
                    //-

                    //+ 3. Step Mode + 4. 공정 조건
                    string n_sWork_Option = string.Empty;

                    switch ((STEP_MODE)n_StepInfo.Step_Mode)
                    {
                        case STEP_MODE.CCCV:
                            n_StepBuf = "CC/CV";
                            n_sWork_Option = string.Format("V={0}(V), I={1}(A)", n_StepInfo.Work_CV, n_StepInfo.Work_CC);
                            break;
                        case STEP_MODE.CC:
                            n_StepBuf = "CC";
                            n_sWork_Option = string.Format("I={0}(A)", n_StepInfo.Work_CC);
                            break;
                        case STEP_MODE.CP:
                            n_StepBuf = "CP";
                            n_sWork_Option = string.Format("P={0}(W)", n_StepInfo.Work_CP);
                            break;
                        case STEP_MODE.CR:
                            n_StepBuf = "CR";
                            n_sWork_Option = string.Format("R={0}(Ω)", n_StepInfo.Work_CR);
                            break;
                        case STEP_MODE.CV:
                            n_StepBuf = "CV";
                            n_sWork_Option = string.Format("V={0}(V)", n_StepInfo.Work_CV);
                            break;
                        case STEP_MODE.CPCV:
                            n_StepBuf = "CV";
                            n_sWork_Option = string.Format("V={0}(V), P={1}(W)", n_StepInfo.Work_CV, n_StepInfo.Work_CP);
                            break;
                    }

                    if (n_StepInfo.Step_Type == STEP_TYPE.REST
                        || n_StepInfo.Step_Type == STEP_TYPE.PATTERN
                        || n_StepInfo.Step_Type == STEP_TYPE.OCV)
                    {
                        n_StepBuf = string.Empty;
                    }

                    if (n_StepInfo.ACIA_Use)
                    {
                        //ACIA
                        if (n_StepInfo.Step_Type == STEP_TYPE.ACIA || n_StepInfo.Step_Type == STEP_TYPE.REST)
                        {
                            if (n_StepInfo.ACIA_Type == 0)       // MBT
                            {
                                n_sWork_Option = string.Format("I-Range: {0}, Density: {1}", n_StepInfo.MBT_I_Range, n_StepInfo.MBT_Density);
                            }
                            else if (n_StepInfo.ACIA_Type == 1)  // MxZ
                            {
                                n_sWork_Option = string.Format("Test Current: {0}, Density: {1}", n_StepInfo.MxZ_Current, n_StepInfo.MxZ_Density);
                            }
                        }
                        else
                        {
                            if (n_StepInfo.ACIA_Type == 0)       // MBT
                            {
                                n_sWork_Option += string.Format(", ACIA(I-Range: {0}, Density: {1})", n_StepInfo.MBT_I_Range, n_StepInfo.MBT_Density);
                            }
                            else if (n_StepInfo.ACIA_Type == 1)  // MxZ
                            {
                                n_sWork_Option += string.Format(", ACIA(Test Current: {0}, Density: {1})", n_StepInfo.MxZ_Current, n_StepInfo.MxZ_Density);
                            }
                        }
                    }

                    n_Item.SubItems.Add(n_StepBuf);
                    n_StepBuf = string.Empty;

                    if (n_StepInfo.Step_Type == STEP_TYPE.PATTERN)
                    {
                        FileInfo n_FileInfo = new FileInfo(n_StepInfo.Work_Pattern);
                        n_sWork_Option = n_FileInfo.Name;
                    }

                    n_Item.SubItems.Add(n_sWork_Option);
                    //-

                    //+ 5. 종료 조건
                    bool n_bAdding = false;
                    string n_sCutOffText = string.Empty;

                    //Cut_Volt
                    if (n_StepInfo.Cut_Volt_Use)
                    {
                        //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
                        //if (n_StepInfo.Step_Type == STEP_TYPE.CHARGE)
                        //{
                        //    n_sCutOffText = string.Format("V≥{0}(V)", n_StepInfo.Cut_Volt);
                        //}
                        //else if(n_StepInfo.Step_Type == STEP_TYPE.DISCHARGE)
                        //{
                        //    n_sCutOffText = string.Format("V≤{0}(V)", n_StepInfo.Cut_Volt);
                        //}
                        if (n_StepInfo.Step_Type == STEP_TYPE.CHARGE)
                        {
                            n_sCutOffText = string.Format("V≥{0}(V)", n_StepInfo.Cut_Volt_Upper);
                        }
                        else if (n_StepInfo.Step_Type == STEP_TYPE.DISCHARGE)
                        {
                            n_sCutOffText = string.Format("V≤{0}(V)", n_StepInfo.Cut_Volt_Lower);
                        }
                        else if (n_StepInfo.Step_Type == STEP_TYPE.PATTERN)
                        {
                            n_sCutOffText = string.Format("Upper_V≤{0}(V), Lower_V≥{1}(V)", n_StepInfo.Cut_Volt_Upper, n_StepInfo.Cut_Volt_Lower);
                        }
                        //-

                        n_bAdding = true;
                    }

                    //Cut_Curr
                    if (n_StepInfo.Cut_Curr_Use)
                    {
                        if (n_bAdding)
                        {
                            n_sCutOffText = n_sCutOffText + ", ";
                        }

                        n_sCutOffText += string.Format("I≤{0}(A)", n_StepInfo.Cut_Curr);

                        n_bAdding = true;
                    }

                    //Cut_Time
                    if (n_StepInfo.Cut_Time_Use)
                    {
                        if (n_bAdding)
                        {
                            n_sCutOffText = n_sCutOffText + ", ";
                        }

                        n_sCutOffText += string.Format("Δt≤{0}(sec)", n_StepInfo.Cut_Time);

                        n_bAdding = true;
                    }

                    //Cut_Capacity
                    if (n_StepInfo.Cut_Capacity_Use)
                    {
                        if (n_bAdding)
                        {
                            n_sCutOffText = n_sCutOffText + ", ";
                        }

                        string n_Unit = string.Empty;

                        if (n_StepInfo.Cut_Capacity_Type == (int)CAPACITY_TYPE.CAPACITY)
                        {
                            n_Unit = "(Ah)";
                        }
                        else if (n_StepInfo.Cut_Capacity_Type == (int)CAPACITY_TYPE.ENERGY)
                        {
                            n_Unit = "(Wh)";
                        }

                        n_sCutOffText += string.Format("Capacity≥{0}{1}", n_StepInfo.Cut_Capacity, n_Unit);

                        n_bAdding = true;
                    }

                    //Cut_SOC_DOD
                    if (n_StepInfo.Cut_SOC_DOD_Use)
                    {
                        if (n_bAdding)
                        {
                            n_sCutOffText = n_sCutOffText + ", ";
                        }

                        //if (n_StepInfo.Step_Type == STEP_TYPE.CHARGE)
                        if (n_StepInfo.Cut_SOC_DOD_Type == 0) // DOD
                        {
                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                n_sCutOffText += string.Format("DOD : Step {0}의 {1}%", n_StepInfo.Cut_No_SOC_DOD, n_StepInfo.Cut_Per_SOC_DOD);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                n_sCutOffText += string.Format("DOD : Step {0} of {1}%", n_StepInfo.Cut_No_SOC_DOD, n_StepInfo.Cut_Per_SOC_DOD);
                            }
                            //-
                        }
                        //else if (n_StepInfo.Step_Type == STEP_TYPE.DISCHARGE)
                        else if (n_StepInfo.Cut_SOC_DOD_Type == 1)
                        {
                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                n_sCutOffText += string.Format("SOC : Step {0}의 {1}(%)", n_StepInfo.Cut_No_SOC_DOD, n_StepInfo.Cut_Per_SOC_DOD);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                n_sCutOffText += string.Format("SOC : Step {0} of {1}(%)", n_StepInfo.Cut_No_SOC_DOD, n_StepInfo.Cut_Per_SOC_DOD);
                            }
                            //-
                        }
                    }

                    //ACIA
                    if (n_StepInfo.ACIA_Use)
                    {
                        if (n_StepInfo.Step_Type == STEP_TYPE.ACIA)
                        {
                            if (n_StepInfo.ACIA_Type == 0)       // MBT
                            {
                                n_sCutOffText = string.Format("Start Freq.: {0}㎐, End Freq.: {1}㎐", n_StepInfo.MBT_Start_Signal, n_StepInfo.MBT_End_Signal);
                            }
                            else if (n_StepInfo.ACIA_Type == 1)  // MxZ
                            {
                                if (n_StepInfo.MxZ_Range_Signal == 0)    // Single Signal
                                {
                                    n_sCutOffText = "Range Freq.: 4000㎐ ~ 1㎐";
                                }
                                else if (n_StepInfo.MxZ_Range_Signal == 1)    // Single Signal
                                {
                                    n_sCutOffText = "Range Freq.: 4000㎐ ~ 0.1㎐";
                                }
                                else if (n_StepInfo.MxZ_Range_Signal == 2)    // Single Signal
                                {
                                    n_sCutOffText = string.Format("Single Freq.: {0}㎐", n_StepInfo.MxZ_Single_Signal);
                                }
                            }
                        }
                        else
                        {
                            if (n_StepInfo.ACIA_Type == 0)       // MBT
                            {
                                n_sCutOffText += string.Format(", ACIA(Start Freq.: {0}㎐, End Freq.: {1}㎐)", n_StepInfo.MBT_Start_Signal, n_StepInfo.MBT_End_Signal);
                            }
                            else if (n_StepInfo.ACIA_Type == 1)  // MxZ
                            {
                                if (n_StepInfo.MxZ_Range_Signal == 0)    // Single Signal
                                {
                                    n_sCutOffText += ", ACIA(Range Freq.: 4000㎐ ~ 1㎐)";
                                }
                                else if (n_StepInfo.MxZ_Range_Signal == 1)    // Single Signal
                                {
                                    n_sCutOffText += ", ACIA(Range Freq.: 4000㎐ ~ 0.1㎐)";
                                }
                                else if (n_StepInfo.MxZ_Range_Signal == 2)    // Single Signal
                                {
                                    n_sCutOffText += string.Format(", ACIA(Single Freq.: {0}㎐)", n_StepInfo.MxZ_Single_Signal);
                                }
                            }
                        }
                    }

                    //n_Item.SubItems.Add(n_sCutOffText);
                    //-

                    //+ 6.1. Cycle 횟수
                    if (n_StepInfo.Step_Type == STEP_TYPE.CYCLE_END)
                    {
                        n_sCutOffText = "Cycle Count : " + n_StepInfo.Cycle_Cnt.ToString();
                    }
                    //-

                    n_Item.SubItems.Add(n_sCutOffText);

                    //+ 6.2. 기록 조건
                    if (n_StepInfo.Step_Type != STEP_TYPE.CYCLE_START
                        && n_StepInfo.Step_Type != STEP_TYPE.CYCLE_END
                        && n_StepInfo.Step_Type != STEP_TYPE.WORK_END)
                    {
                        if (n_StepInfo.Logging_Time_Use)
                        {
                            n_Item.SubItems.Add("Δt=" + n_StepInfo.Logging_Time.ToString() + " (㎳)");
                        }
                        else
                        {
                            n_Item.SubItems.Add("None");
                        }
                    }
                    else
                    {
                        n_Item.SubItems.Add("");
                    }
                    //-

                    //+ Move Step 조건
                    string n_sMoveStep = string.Empty;

                    if (n_StepInfo.Move_Step_Volt > -1)
                    {
                        n_sMoveStep = "V:" + (n_StepInfo.Move_Step_Volt + 1).ToString();
                    }

                    if (n_StepInfo.Move_Step_Curr > -1)
                    {
                        if (!n_sMoveStep.Equals(string.Empty))
                        {
                            n_sMoveStep += ", A:" + (n_StepInfo.Move_Step_Curr + 1).ToString();
                        }
                        else
                        {
                            n_sMoveStep = "A:" + (n_StepInfo.Move_Step_Curr + 1).ToString();
                        }
                    }

                    if (n_StepInfo.Move_Step_Time > -1)
                    {
                        if (!n_sMoveStep.Equals(string.Empty))
                        {
                            n_sMoveStep += ", T:" + (n_StepInfo.Move_Step_Time + 1).ToString();
                        }
                        else
                        {
                            n_sMoveStep = "T:" + (n_StepInfo.Move_Step_Time + 1).ToString();
                        }
                    }

                    if (n_StepInfo.Move_Step_Capa > -1)
                    {
                        if (!n_sMoveStep.Equals(string.Empty))
                        {
                            n_sMoveStep += ", C:" + (n_StepInfo.Move_Step_Capa + 1).ToString();
                        }
                        else
                        {
                            n_sMoveStep = "C:" + (n_StepInfo.Move_Step_Capa + 1).ToString();
                        }
                    }

                    if (n_StepInfo.Move_Step_SOC_DOD > -1)
                    {
                        if (!n_sMoveStep.Equals(string.Empty))
                        {
                            n_sMoveStep += ", S&D:" + (n_StepInfo.Move_Step_SOC_DOD + 1).ToString();
                        }
                        else
                        {
                            n_sMoveStep = "S&D:" + (n_StepInfo.Move_Step_SOC_DOD + 1).ToString();
                        }
                    }

                    if (n_sMoveStep.Length <= 0)
                    {
                        n_sMoveStep = "Next Step";
                    }

                    if (n_StepInfo.Step_Type != STEP_TYPE.CYCLE_START
                        && n_StepInfo.Step_Type != STEP_TYPE.CYCLE_END
                        && n_StepInfo.Step_Type != STEP_TYPE.WORK_END)
                    {
                        n_Item.SubItems.Add(n_sMoveStep);
                    }
                    else
                    {
                        n_Item.SubItems.Add("");
                    }
                    //-

                    lv_Recipe_Step.Items.Add(n_Item);
                }

                ColumnSizeAutoChange(lv_Recipe_Step);

                lv_Recipe_Step.EndUpdate();
            }
        }

        private void ColumnSizeAutoChange(ListView n_ListView)
        {
            n_ListView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            ListView.ColumnHeaderCollection n_Item_CC = n_ListView.Columns;

            for (int i = 0; i < n_Item_CC.Count; i++)
            {
                int n_iCol_Width = TextRenderer.MeasureText(n_Item_CC[i].Text, n_ListView.Font).Width + 10;

                if (n_iCol_Width > n_Item_CC[i].Width)
                {
                    n_Item_CC[i].Width = n_iCol_Width;
                }
            }
        }

        private void frmRecipe_List_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(!m_bClose_Chk)
            {
                e.Cancel = true;
            }
        }

        //+ Add by LBG - 230308 : 작업 로그명 설정 기능 추가
        private void chb_File_Use_UserInput_CheckedChanged(object sender, EventArgs e)
        {
            if(chb_File_Use_UserInput.Checked)
            {
                txt_User_Input.Enabled = true;
            }
            else
            {
                txt_User_Input.Enabled = false;
                txt_User_Input.Text = "";
            }
        }
        //-
    }
}
