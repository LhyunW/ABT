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
using Microsoft.VisualBasic.FileIO;
using System.Text.RegularExpressions;

namespace ABT
{
    public partial class frmRecipe : Form
    {
        Mainframe m_MainFrame;

        ListViewItem m_CurGroupItem;
        ListViewItem.ListViewSubItem m_CurGroupSubItem;

        ListViewItem m_CurScheduleItem;
        ListViewItem.ListViewSubItem m_CurScheduleSubItem;

        ListViewItem m_CurSafetyItem;
        ListViewItem.ListViewSubItem m_CurSafetySubItem;

        ListViewItem m_CurStepItem;

        DirectoryInfo m_dirGroup_Base;
        DirectoryInfo[] m_dirGroup_List;

        DirectoryInfo m_dirSchedule_Base;
        FileInfo[] m_fileSchedule_List;

        Color m_Color_Sel   = ColorTranslator.FromHtml("#4374D9");
        Color m_Color_Group = ColorTranslator.FromHtml("#97EFF2");
        Color m_Color_Base  = Color.AliceBlue;

        string m_sLoadRecipe_Path;

        clsRecipeData m_CurRecipeData;

        bool m_bRecipe_Load;

        List<string> m_Step_No;

        string m_Cur_CAN_File;
        Dictionary<int, List<MDBC_Info>> m_Cur_CAN;

        string m_Cur_AUX_File;
        Dictionary<int, List<AUX_Volt_Recipe>> m_Cur_AUX_V_Val;
        Dictionary<int, List<AUX_Temp_Recipe>> m_Cur_AUX_T_Val;

        //+ Add by LBG - 230425 : CAN 및 AUX 기준값 설정 사용 정의
        BMS_Work_Info m_BMS_Work_Info_V = new BMS_Work_Info();
        BMS_Work_Info m_BMS_Work_Info_P = new BMS_Work_Info();
        BMS_Work_Info m_BMS_Work_Info_C = new BMS_Work_Info();

        AUX_Work_Info m_AUX_Work_Info_V = new AUX_Work_Info();

        bool m_bDisp_BMS_V = false;
        bool m_bDisp_BMS_P = false;
        bool m_bDisp_BMS_C = false;
        bool m_bDisp_AUX_V = false;
        //-

        //public List<int> disableItems = new List<int>();
        public List<String> disableItems = new List<String>();
        public Font dispFT = new Font("Tahoma", 12.0f); //, FontStyle.Bold);


        //+ Add by LBG - 23.03.08 : Pattern File 선택 경로 임시 저장 Buffer
        private string m_sPattern_Path_Buff;
        //-


        public frmRecipe(Mainframe n_MainFrame)
        {
            m_MainFrame = n_MainFrame;

            InitializeComponent();

            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                lv_Recipe_Safty.Items[0].SubItems[1].Text = "1. 전압 (V)";
                lv_Recipe_Safty.Items[1].SubItems[1].Text = "2. 전류 (A)";
                lv_Recipe_Safty.Items[2].SubItems[1].Text = "3. 용량 (Ah)";
                lv_Recipe_Safty.Items[3].SubItems[1].Text = "4. 온도 (℃)";
                lv_Recipe_Safty.Items[4].SubItems[1].Text = "5. Chamber 온도 (℃)";
                lv_Recipe_Safty.Items[5].SubItems[1].Text = "6. Chiller 온도 (℃)";
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                lv_Recipe_Safty.Items[0].SubItems[1].Text = "1. Voltage (V)";
                lv_Recipe_Safty.Items[1].SubItems[1].Text = "2. Current (A)";
                lv_Recipe_Safty.Items[2].SubItems[1].Text = "3. Capacity (Ah)";
                lv_Recipe_Safty.Items[3].SubItems[1].Text = "4. Temperature (℃)";
                lv_Recipe_Safty.Items[4].SubItems[1].Text = "5. Chamber Temp. (℃)";
                lv_Recipe_Safty.Items[5].SubItems[1].Text = "6. Chiller Temp. (℃)";
            }
            //-

            m_sLoadRecipe_Path = string.Empty;

            m_CurRecipeData = null;

            m_bRecipe_Load = false;

            m_Cur_CAN_File = null;
            m_Cur_AUX_File = null;

            //this.cb_Step_Type.DrawMode = DrawMode.OwnerDrawFixed;
            //this.cb_Step_Type.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cb_Step_Type_DrawItem);
            //this.cb_Step_Type.SelectedIndexChanged += new System.EventHandler(this.cb_Step_Type_SelectedIndexChanged);

            if (!m_MainFrame.m_clsAppSet.Enable_Set.Enable_ACIR)
            {
                disableItems.Add("ACIA");
            }
            if (!m_MainFrame.m_clsAppSet.Enable_Set.Enable_Insulate)
            {
                disableItems.Add("Insulate Test");
            }

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
        }

        private void frmRecipe_Load(object sender, EventArgs e)
        {
            Init_Group_List(Application.StartupPath);

            Ctrl_StepDetail_Forbid();
        }

        private void Init_Group_List(string n_sPath)
        {
            if(lv_Recipe_Group.Items.Count > 0)
            {
                lv_Recipe_Group.Items.Clear();
            }

            string n_sFullPath = n_sPath + Properties.Resources.Group_Path;

            if(Directory.Exists(n_sFullPath))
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

        private void bt_Group_New_Click(object sender, EventArgs e)
        {
            frmInput_Text n_frmInput_Text = null;

            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_frmInput_Text = new frmInput_Text("Group 이름을 입력하여 주세요.", m_MainFrame);
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_frmInput_Text = new frmInput_Text("Please enter a group name.", m_MainFrame);
            }
            //-
            n_frmInput_Text.StartPosition = FormStartPosition.CenterParent;

            if (n_frmInput_Text.ShowDialog() == DialogResult.OK)
            {
                string n_sInput_Val = n_frmInput_Text.INPUT_TEXT;

                if(n_sInput_Val != null && n_sInput_Val.Length > 0)
                {
                    string n_dir_Full_Path = m_dirGroup_Base.FullName + "\\" + n_sInput_Val;

                    if(Directory.Exists(n_dir_Full_Path))
                    {
                        // 해당 폴더가 동일하게 있을 시 처리
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("입력하신 이름과 동일한 그룹이 이미 있습니다.\n확인 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("The same group as the name you entered already exists.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                    else
                    {
                        Directory.CreateDirectory(n_dir_Full_Path);

                        Init_Group_List(Application.StartupPath);
                    }
                }
            }
        }

        private void bt_Group_Del_Click(object sender, EventArgs e)
        {
            //+ Add by LBG - 230403 : 언어 변경 적용
            string n_sMsgBox = string.Empty;
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_sMsgBox = "정말로 해당 그룹을 삭제하시겠습니까?";
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_sMsgBox = "Are you sure you want to delete this group?";
            }
            //-
            if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                string n_Dir_Del_Name = lv_Recipe_Group.SelectedItems[0].SubItems[1].Text;

                DirectoryInfo n_Dir_Del_Info = null;

                for(int i = 0; i < m_dirGroup_List.Length; i++)
                {
                    if(n_Dir_Del_Name.Equals(m_dirGroup_List[i].Name))
                    {
                        n_Dir_Del_Info = m_dirGroup_List[i];
                        Array.Clear(m_dirGroup_List, 0, m_dirGroup_List.Length);
                        break;
                    }
                }

                if (n_Dir_Del_Info != null)
                {
                    FileSystem.DeleteDirectory(n_Dir_Del_Info.FullName, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
                }

                Init_Group_List(Application.StartupPath);
            }
        }

        private void lv_Recipe_Group_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(lv_Recipe_Group.Items.Count > 0)
            {
//                 foreach(ListViewItem n_item in lv_Recipe_Group.Items)
//                 {
//                     n_item.BackColor = m_Color_Base;
//                 }
            }
        }

        private void lv_Recipe_Group_MouseClick(object sender, MouseEventArgs e)
        {
            m_CurGroupItem = lv_Recipe_Group.GetItemAt(e.X, e.Y);

            //m_CurGroupItem.BackColor = m_Color_Sel;

            Init_Schedule_List();

            if (txt_Safty_Input.Visible)
            {
                txt_Safty_Input.Text = "";
                txt_Safty_Input.Visible = false;
            }

            Display_Init_Safety();
            Display_Init_Step();

            Initialize_Edit();
        }

        private void bt_Group_Edit_Click(object sender, EventArgs e)
        {
            if (m_CurGroupItem == null)
            {
                return;
            }

            int n_idxRow = lv_Recipe_Group.Items.IndexOf(m_CurGroupItem);

            m_CurGroupSubItem = m_CurGroupItem.SubItems[1];
            int n_idxSub = m_CurGroupItem.SubItems.IndexOf(m_CurGroupSubItem);

            int n_idxCol = -1;

            int n_Posleft = m_CurGroupSubItem.Bounds.Left + 2;
            int n_PosWidth = m_CurGroupSubItem.Bounds.Width;

            txt_Group_Input.SetBounds(n_Posleft + lv_Recipe_Group.Left,
                m_CurGroupSubItem.Bounds.Top + lv_Recipe_Group.Top,
                n_PosWidth, m_CurGroupSubItem.Bounds.Height);

            if (string.IsNullOrEmpty(m_CurGroupSubItem.Text))
            {
                if (n_idxCol != -1 && n_idxRow > 0 && !lv_Recipe_Group.Items[n_idxRow - 1].SubItems[n_idxCol].Text.Equals(""))
                {
                    txt_Group_Input.Text = lv_Recipe_Group.Items[n_idxRow - 1].SubItems[n_idxCol].Text;
                }
                else
                {
                    txt_Group_Input.Text = "";
                }
            }
            else
            {
                txt_Group_Input.Text = m_CurGroupSubItem.Text;
            }

            txt_Group_Input.Show();
            txt_Group_Input.Focus();
        }

        private void bt_Group_Copy_Click(object sender, EventArgs e)
        {
            if(m_CurGroupItem == null)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("복사하실 그룹을 먼저 선택하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the group you want to copy first.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                return;
            }

            frmInput_Text n_frmInput_Text = null;

            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_frmInput_Text = new frmInput_Text("복사 후 정의할 그룹 이름을 입력하여 주세요.", m_MainFrame);
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_frmInput_Text = new frmInput_Text("Please enter the name of the group you want to define after copying.", m_MainFrame);
            }
            //-
            n_frmInput_Text.StartPosition = FormStartPosition.CenterParent;
            if (n_frmInput_Text.ShowDialog() == DialogResult.OK)
            {
                string n_sInput_Val = n_frmInput_Text.INPUT_TEXT;

                if (n_sInput_Val != null && n_sInput_Val.Length > 0)
                {
                    string n_dir_Copy_New_Full_Path = m_dirGroup_Base.FullName + "\\" + n_sInput_Val;
                    string n_dir_Copy_Ori_Full_Path = m_dirGroup_Base.FullName + "\\" + m_CurGroupItem.SubItems[1].Text;

                    if (Directory.Exists(n_dir_Copy_New_Full_Path))
                    {
                        // 해당 폴더가 동일하게 있을 시 처리
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("입력하신 이름과 동일한 그룹이 이미 있습니다.\n확인 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("The same group as the name you entered already exists.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                    else
                    {
                        
                        FileSystem.CopyDirectory(n_dir_Copy_Ori_Full_Path, n_dir_Copy_New_Full_Path, UIOption.OnlyErrorDialogs);
                        Init_Group_List(Application.StartupPath);
                    }
                }
            }
        }

        private void txt_Group_Input_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;
                    string n_sDirName = txt_Group_Input.Text;
                    n_sDirName = Regex.Replace(n_sDirName, @"[^a-zA-Z0-9가-힣_]", "", RegexOptions.Singleline);

                    if (Directory.Exists(m_dirGroup_Base.FullName + "\\" + n_sDirName))
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("입력하신 이름과 동일한 그룹이 이미 있습니다.\n확인 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("The same group as the name you entered already exists.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                    else
                    {
                        int n_idxRow = lv_Recipe_Group.Items.IndexOf(m_CurGroupItem);

                        Directory.Move(m_dirGroup_List[n_idxRow].FullName, m_dirGroup_Base + "\\" + n_sDirName);

                        Init_Group_List(Application.StartupPath);

                        m_dirSchedule_Base = null;
                        m_fileSchedule_List = null;

                        m_dirSchedule_Base = new DirectoryInfo(m_dirGroup_Base + "\\" + n_sDirName);
                        m_fileSchedule_List = m_dirSchedule_Base.GetFiles("*.xml", System.IO.SearchOption.TopDirectoryOnly);

                        lv_Recipe_Schedule.Items.Clear();
                    }

                    txt_Group_Input.Hide();
                    break;
                case Keys.Escape:
                    e.Handled = true;
                    txt_Group_Input.Hide();
                    break;
                default:
                    return;
            }
            lv_Recipe_Group.Focus();
        }

        private void txt_Group_Input_Leave(object sender, EventArgs e)
        {
            txt_Group_Input.Hide();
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

                        //+ Revision by LBG - 230410 : 확장명 제거 후 표시
                        //n_Item.SubItems.Add(m_fileSchedule_List[i].Name);
                        string[] n_sFileName_Splite = m_fileSchedule_List[i].Name.Split('.');
                        n_Item.SubItems.Add(n_sFileName_Splite[0]);
                        //-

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

        private void bt_Schedule_New_Click(object sender, EventArgs e)
        {
            if(m_CurGroupItem == null)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("선택된 그룹이 없습니다.\n확인 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("No group selected.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                return;
            }

            frmInput_Text n_frmInput_Text = null;

            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_frmInput_Text = new frmInput_Text("Schedule 이름을 입력하여 주세요.", m_MainFrame);
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_frmInput_Text = new frmInput_Text("Please enter a name for the schedule.", m_MainFrame);
            }
            //-
            n_frmInput_Text.StartPosition = FormStartPosition.CenterParent;
            if (n_frmInput_Text.ShowDialog() == DialogResult.OK)
            {
                string n_sInput_Val = n_frmInput_Text.INPUT_TEXT;

                if (n_sInput_Val != null && n_sInput_Val.Length > 0)
                {
                    string n_File_New_Full_Path = m_dirSchedule_Base.FullName + "\\" + n_sInput_Val + ".xml";
                    string n_File_Ori_Full_Path = m_dirGroup_Base.FullName + "\\Define_Recipe.xml";

                    if (File.Exists(n_File_New_Full_Path))
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("입력하신 이름과 동일한 스케줄이 이미 있습니다.\n확인 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("The same schedule as the name you entered already exists.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                    else
                    {
                        File.Copy(n_File_Ori_Full_Path, n_File_New_Full_Path);

                        clsRecipeData n_RecipeData = new clsRecipeData(m_MainFrame, n_File_New_Full_Path);
                        
                        if(m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Min > -1)
                        {
                            n_RecipeData.Volt_Min = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Min;
                        }

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Max > -1)
                        {
                            n_RecipeData.Volt_Max = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Max;
                        }

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Min > -1)
                        {
                            n_RecipeData.Curr_Min = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Min;
                        }

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Max > -1)
                        {
                            n_RecipeData.Curr_Max = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Max;
                        }

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Capa_Min > -1)
                        {
                            n_RecipeData.Capa_Min = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Capa_Min;
                        }

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Capa_Max > -1)
                        {
                            n_RecipeData.Capa_Max = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Capa_Max;
                        }

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Temp_Min > -1)
                        {
                            n_RecipeData.Temp_Min = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Temp_Min;
                        }

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Temp_Max > -1)
                        {
                            n_RecipeData.Temp_Max = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Temp_Max;
                        }

                        n_RecipeData.Recipe_WriteVal(n_File_New_Full_Path);

                        Init_Schedule_List();
                    }
                }
            }
        }

        private void bt_Schedule_Del_Click(object sender, EventArgs e)
        {
            string n_sMsgBox = string.Empty;
            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_sMsgBox = "정말로 해당 스케줄을 삭제하시겠습니까?";
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_sMsgBox = "Are you sure you want to delete that schedule?";
            }
            //-
            if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                //+ Revision by LBG - 230410 : 파일 확장명 제거로 인한 변경
                //string n_File_Del_Name = lv_Recipe_Schedule.SelectedItems[0].SubItems[1].Text;
                string n_File_Del_Name = lv_Recipe_Schedule.SelectedItems[0].SubItems[1].Text + ".xml";
                //-

                FileInfo n_File_Del_Info = null;

                for (int i = 0; i < m_fileSchedule_List.Length; i++)
                {
                    if (n_File_Del_Name.Equals(m_fileSchedule_List[i].Name))
                    {
                        n_File_Del_Info = m_fileSchedule_List[i];
                        Array.Clear(m_fileSchedule_List, 0, m_fileSchedule_List.Length);
                        break;
                    }
                }

                if (n_File_Del_Info != null)
                {
                    FileSystem.DeleteFile(n_File_Del_Info.FullName, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
                }

                Init_Schedule_List();
            }
        }

        private void lv_Recipe_Schedule_MouseClick(object sender, MouseEventArgs e)
        {
            m_CurScheduleItem = lv_Recipe_Schedule.GetItemAt(e.X, e.Y);
            ////m_CurScheduleItem.BackColor = m_Color_Sel;

            //if(txt_Safty_Input.Visible)
            //{
            //    txt_Safty_Input.Text = "";
            //    txt_Safty_Input.Visible = false;
            //}

            //+ Revision by LBG - 230410 : 파일 확장명 제거로 인한 변경
            //string n_File_Del_Name = lv_Recipe_Schedule.SelectedItems[0].SubItems[1].Text;
            string n_File_Sel_Name = lv_Recipe_Schedule.SelectedItems[0].SubItems[1].Text + ".xml";
            //-

            for (int i = 0; i < m_fileSchedule_List.Length; i++)
            {
                if (n_File_Sel_Name.Equals(m_fileSchedule_List[i].Name))
                {
                    m_sLoadRecipe_Path = m_fileSchedule_List[i].FullName;
                    break;
                }
            }

            if (m_CurRecipeData != null)
            {
                m_CurRecipeData = null;
            }

            m_CurRecipeData = new clsRecipeData(m_MainFrame, m_sLoadRecipe_Path);

            Display_Safety(m_CurRecipeData);
            Display_Step(m_CurRecipeData);

            m_bRecipe_Load = true;

            if (m_Cur_CAN == null)
            {
                m_Cur_CAN = m_CurRecipeData.MDBC_List;
            }

            if (m_Cur_AUX_V_Val == null)
            {
                m_Cur_AUX_V_Val = m_CurRecipeData.AUX_Volt_List;
            }

            if (m_Cur_AUX_T_Val == null)
            {
                m_Cur_AUX_T_Val = m_CurRecipeData.AUX_Temp_List;
            }

            if (txt_Safty_Input.Visible)
            {
                txt_Safty_Input.Text = "";
                txt_Safty_Input.Visible = false;
            }

            Initialize_Edit();
        }

        private void bt_Schedule_Edit_Click(object sender, EventArgs e)
        {
            if (m_CurScheduleItem == null)
            {
                return;
            }

            int n_idxRow = lv_Recipe_Schedule.Items.IndexOf(m_CurScheduleItem);

            m_CurScheduleSubItem = m_CurScheduleItem.SubItems[1];
            int n_idxSub = m_CurScheduleItem.SubItems.IndexOf(m_CurScheduleSubItem);

            int n_idxCol = -1;

            int n_Posleft = m_CurScheduleSubItem.Bounds.Left + 2;
            int n_PosWidth = m_CurScheduleSubItem.Bounds.Width;

            txt_Schedule_Input.SetBounds(n_Posleft + lv_Recipe_Schedule.Left,
                m_CurScheduleSubItem.Bounds.Top + lv_Recipe_Schedule.Top,
                n_PosWidth, m_CurScheduleSubItem.Bounds.Height);

            if (string.IsNullOrEmpty(m_CurScheduleSubItem.Text))
            {
                if (n_idxCol != -1 && n_idxRow > 0 && !lv_Recipe_Schedule.Items[n_idxRow - 1].SubItems[n_idxCol].Text.Equals(""))
                {
                    txt_Schedule_Input.Text = lv_Recipe_Schedule.Items[n_idxRow - 1].SubItems[n_idxCol].Text;
                }
                else
                {
                    txt_Schedule_Input.Text = "";
                }
            }
            else
            {
                txt_Schedule_Input.Text = m_CurScheduleSubItem.Text;
            }

            txt_Schedule_Input.Show();
            txt_Schedule_Input.Focus();
        }

        private void bt_Schedule_Copy_Click(object sender, EventArgs e)
        {
            if (m_CurScheduleItem == null)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("복사하실 스케줄을 먼저 선택하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the schedule you want to copy first.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                return;
            }

            frmInput_Text n_frmInput_Text = null;

            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_frmInput_Text = new frmInput_Text("복사 후 정의할 스케줄의 이름을 입력하여 주세요.", m_MainFrame);
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_frmInput_Text = new frmInput_Text("Please enter the name of the schedule you want to define after copying.", m_MainFrame);
            }
            //-
            n_frmInput_Text.StartPosition = FormStartPosition.CenterParent;

            if (n_frmInput_Text.ShowDialog() == DialogResult.OK)
            {
                string n_sInput_Val = n_frmInput_Text.INPUT_TEXT;

                if (n_sInput_Val != null && n_sInput_Val.Length > 0)
                {
                    string n_dir_Copy_New_Full_Path = m_dirSchedule_Base.FullName + "\\" + n_sInput_Val + ".xml";
                    //+ Revision by LBG - 230410 : 파일 확장명 제거로 인한 변경
                    //string n_dir_Copy_Ori_Full_Path = m_dirSchedule_Base.FullName + "\\" + m_CurScheduleItem.SubItems[1].Text;
                    string n_dir_Copy_Ori_Full_Path = m_dirSchedule_Base.FullName + "\\" + m_CurScheduleItem.SubItems[1].Text + ".xml";
                    //-

                    if (File.Exists(n_dir_Copy_New_Full_Path))
                    {
                        // 해당 폴더가 동일하게 있을 시 처리
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("입력하신 이름과 동일한 스케줄이 이미 있습니다.\n확인 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("The same schedule as the name you entered already exists.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                    else
                    {
                        File.Copy(n_dir_Copy_Ori_Full_Path, n_dir_Copy_New_Full_Path);
                        Init_Schedule_List();
                    }
                }
            }
        }

        private void txt_Schedule_Input_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;

                    string n_sFileName = txt_Schedule_Input.Text;
                    n_sFileName = Regex.Replace(n_sFileName, @"[^a-zA-Z0-9가-힣_]", "", RegexOptions.Singleline);

                    if (File.Exists(m_dirSchedule_Base.FullName + "\\" + n_sFileName + ".xml"))
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("입력하신 이름과 동일한 스케줄이 이미 있습니다.\n확인 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("The same schedule as the name you entered already exists.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                    else
                    {
                        int n_idxRow = lv_Recipe_Schedule.Items.IndexOf(m_CurScheduleItem);
                        File.Move(m_fileSchedule_List[n_idxRow].FullName, m_dirSchedule_Base.FullName + "\\" + n_sFileName + ".xml");

                        Init_Schedule_List();
                    }

                    txt_Schedule_Input.Hide();
                    break;
                case Keys.Escape:
                    e.Handled = true;
                    txt_Schedule_Input.Hide();
                    break;
                default:
                    return;
            }
            lv_Recipe_Schedule.Focus();
        }

        private void txt_Schedule_Input_Leave(object sender, EventArgs e)
        {
            txt_Schedule_Input.Hide();
        }

        private void lv_Recipe_Safty_MouseClick(object sender, MouseEventArgs e)
        {
            if (m_bRecipe_Load)
            {
                m_CurSafetyItem = lv_Recipe_Safty.GetItemAt(e.X, e.Y);

                if (m_CurSafetyItem == null )
                {
                    return;
                }

                int n_idxRow = lv_Recipe_Safty.Items.IndexOf(m_CurSafetyItem);

                //+ Add By LBG - 22.11.18 : Safety 조건 중 전류 조건 수정 불가
                //if(n_idxRow == 1)
                //{
                //    return;
                //}
                //-

                m_CurSafetySubItem = m_CurSafetyItem.GetSubItemAt(e.X, e.Y);
                int n_idxSub = m_CurSafetyItem.SubItems.IndexOf(m_CurSafetySubItem);

                int n_idxCol = -1;

                switch (n_idxSub)
                {
                    case 0:             // 사용 유무
                    case 1:             // 조건 종류
                        return;
                    case 2:             // 최소
                        n_idxCol = 2;
                        if (n_idxRow == 1)
                        {
                            m_CurSafetySubItem.Name = "Curr_Min_Edit";
                        }
                        else if (n_idxRow == 0)
                        {
                            m_CurSafetySubItem.Name = "Volt_Min_Edit";
                        }
                        break;
                    case 3:             // 범위
                        return;
                    case 4:             // 최대
                        n_idxCol = 4;
                        if (n_idxRow == 1)
                        {
                            m_CurSafetySubItem.Name = "Curr_Max_Edit";
                        }
                        else if (n_idxRow == 0)
                        {
                            m_CurSafetySubItem.Name = "Volt_Max_Edit";
                        }
                        break;
                }

                int n_Posleft = m_CurSafetySubItem.Bounds.Left + 2;
                int n_PosWidth = m_CurSafetySubItem.Bounds.Width;

                txt_Safty_Input.SetBounds(n_Posleft + lv_Recipe_Safty.Left,
                    m_CurSafetySubItem.Bounds.Top + lv_Recipe_Safty.Top,
                    n_PosWidth, m_CurSafetySubItem.Bounds.Height);

                if (string.IsNullOrEmpty(m_CurSafetySubItem.Text))
                {
                    if (n_idxCol != -1 && n_idxRow > 0 && !lv_Recipe_Safty.Items[n_idxRow - 1].SubItems[n_idxCol].Text.Equals(""))
                    {
                        txt_Safty_Input.Text = lv_Recipe_Safty.Items[n_idxRow - 1].SubItems[n_idxCol].Text;
                    }
                    else
                    {
                        txt_Safty_Input.Text = "";
                    }
                }
                else
                {
                    txt_Safty_Input.Text = m_CurSafetySubItem.Text;
                }

                txt_Safty_Input.Show();
                txt_Safty_Input.Focus();
                txt_Safty_Input.SelectAll();
            }
        }

        private void txt_Safty_Input_KeyDown(object sender, KeyEventArgs e)
        {
            switch(e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;
                    if (m_CurSafetySubItem.Name.Equals("Curr_Max_Edit"))
                    {
                        float n_fInput_Curr = 0f;
                        float.TryParse(txt_Safty_Input.Text, out n_fInput_Curr);

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Max < n_fInput_Curr)
                        {
                            string n_sMsg = string.Empty;

                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                n_sMsg = "입력하신 Safety 전류 MAX 조건이 최대값을 초과 하였습니다.\n입력 허용 최대값 : "
                                + m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Max.ToString()
                                + "\n\n확인 후 진행하여 주세요.";
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                n_sMsg = "The Safety Current MAX condition entered has exceeded the maximum value.\nMaximum input allowed : "
                                + m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Max.ToString()
                                + "\n\nPlease check and proceed.";
                            }
                            //-

                            MessageBox.Show(n_sMsg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else
                        {
                            string n_sSafty_Check_Msg = string.Empty;

                            if (!Check_Safty(out n_sSafty_Check_Msg))
                            {
                                MessageBox.Show(n_sSafty_Check_Msg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            else
                            {
                                Recipe_Safety_Accept();
                                m_CurSafetySubItem.Text = txt_Safty_Input.Text;
                            }
                        }
                    }
                    else if (m_CurSafetySubItem.Name.Equals("Curr_Min_Edit"))
                    {
                        float n_fInput_Curr = 0f;
                        float.TryParse(txt_Safty_Input.Text, out n_fInput_Curr);

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Min > n_fInput_Curr)
                        {
                            string n_sMsg = string.Empty;

                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                n_sMsg = "입력하신 Safety 전류 MIN 조건이 최소값을 초과 하였습니다.\n입력 허용 최소값 : "
                                + m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Min.ToString()
                                + "\n\n확인 후 진행하여 주세요.";
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                n_sMsg = "The Safety Current MIN condition entered has exceeded the minimum value.\nMinimum input allowed : "
                                + m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Min.ToString()
                                + "\n\nPlease check and proceed.";
                            }
                            //-

                            MessageBox.Show(n_sMsg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else
                        {
                            string n_sSafty_Check_Msg = string.Empty;

                            if (!Check_Safty(out n_sSafty_Check_Msg))
                            {
                                MessageBox.Show(n_sSafty_Check_Msg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            else
                            {
                                Recipe_Safety_Accept();
                                m_CurSafetySubItem.Text = txt_Safty_Input.Text;
                            }
                        }
                    }
                    else if (m_CurSafetySubItem.Name.Equals("Volt_Max_Edit"))
                    {
                        float n_fInput_Volt = 0f;
                        float.TryParse(txt_Safty_Input.Text, out n_fInput_Volt);

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Max < n_fInput_Volt)
                        {
                            string n_sMsg = string.Empty;

                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                n_sMsg = "입력하신 Safety 전압 MAX 조건이 최대값을 초과 하였습니다.\n입력 허용 최대값 : "
                                + m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Max.ToString()
                                + "\n\n확인 후 진행하여 주세요.";
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                n_sMsg = "The Safety Voltage MAX condition entered has exceeded the maximum value.\nMaximum input allowed : "
                                + m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Max.ToString()
                                + "\n\nPlease check and proceed.";
                            }
                            //-

                            MessageBox.Show(n_sMsg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else
                        {
                            string n_sSafty_Check_Msg = string.Empty;

                            if (!Check_Safty(out n_sSafty_Check_Msg))
                            {
                                MessageBox.Show(n_sSafty_Check_Msg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            else
                            {
                                Recipe_Safety_Accept();
                                m_CurSafetySubItem.Text = txt_Safty_Input.Text;
                            }
                        }
                    }
                    else if (m_CurSafetySubItem.Name.Equals("Volt_Min_Edit"))
                    {
                        float n_fInput_Volt = 0f;
                        float.TryParse(txt_Safty_Input.Text, out n_fInput_Volt);

                        if (m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Min > n_fInput_Volt)
                        {
                            string n_sMsg = string.Empty;

                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                n_sMsg = "입력하신 Safety 전압 MIN 조건이 최소값을 초과 하였습니다.\n입력 허용 최소값 : "
                                + m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Min.ToString()
                                + "\n\n확인 후 진행하여 주세요.";
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                n_sMsg = "The Safety Voltage MIN condition entered has exceeded the minimum value.\nMinimum input allowed : "
                                + m_MainFrame.m_clsAppSet.Enable_Set.Safety_Volt_Min.ToString()
                                + "\n\nPlease check and proceed.";
                            }
                            //-

                            MessageBox.Show(n_sMsg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else
                        {
                            string n_sSafty_Check_Msg = string.Empty;

                            if (!Check_Safty(out n_sSafty_Check_Msg))
                            {
                                MessageBox.Show(n_sSafty_Check_Msg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            else
                            {
                                Recipe_Safety_Accept();
                                m_CurSafetySubItem.Text = txt_Safty_Input.Text;
                            }
                        }
                    }
                    else
                    {
                        string n_sSafty_Check_Msg = string.Empty;

                        if (!Check_Safty(out n_sSafty_Check_Msg))
                        {
                            MessageBox.Show(n_sSafty_Check_Msg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            Recipe_Safety_Accept();
                            m_CurSafetySubItem.Text = txt_Safty_Input.Text;
                        }
                    }
                    txt_Safty_Input.Hide();

                    Recipe_Safety_Accept();

                    break;
                case Keys.Escape:
                    e.Handled = true;
                    txt_Safty_Input.Hide();
                    break;
                default:
                    return;
            }
            lv_Recipe_Safty.Focus();
        }

        //사용 안함 - Schedule List 한번 클릭으로만 변경
        private void lv_Recipe_Schedule_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string n_File_Del_Name = lv_Recipe_Schedule.SelectedItems[0].SubItems[1].Text;

            for (int i = 0; i < m_fileSchedule_List.Length; i++)
            {
                if (n_File_Del_Name.Equals(m_fileSchedule_List[i].Name))
                {
                    m_sLoadRecipe_Path = m_fileSchedule_List[i].FullName;
                    break;
                }
            }

            if (m_CurRecipeData != null)
            {
                m_CurRecipeData = null;
            }

            m_CurRecipeData = new clsRecipeData(m_MainFrame, m_sLoadRecipe_Path);

            Display_Safety(m_CurRecipeData);
            Display_Step(m_CurRecipeData);

            m_bRecipe_Load = true;

            if (m_Cur_CAN == null)
            {
                m_Cur_CAN = m_CurRecipeData.MDBC_List;
            }

            if (m_Cur_AUX_V_Val == null)
            {
                m_Cur_AUX_V_Val = m_CurRecipeData.AUX_Volt_List;
            }

            if (m_Cur_AUX_T_Val == null)
            {
                m_Cur_AUX_T_Val = m_CurRecipeData.AUX_Temp_List;
            }

            if (txt_Safty_Input.Visible)
            {
                txt_Safty_Input.Text = "";
                txt_Safty_Input.Visible = false;
            }
        }

        private void Display_Init_Safety()
        {
            for (int i = 0; i < lv_Recipe_Safty.Items.Count; i++)
            {
                ListViewItem n_Item = lv_Recipe_Safty.Items[i];

                switch (i)
                {
                    case 0:
                        n_Item.Checked = true;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "0.000";
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = "0.000";
                        break;
                    case 1:
                        n_Item.Checked = true;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "0.000";
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = "0.000";
                        break;
                    case 2:
                        n_Item.Checked = false;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "0.0";
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = "0.0";
                        break;
                    case 3:
                        n_Item.Checked = false;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "0.000";
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = "0.000";
                        break;
                    case 4:
                        n_Item.Checked = false;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "0.0";
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = "0.0";
                        break;
                    case 5:
                        n_Item.Checked = false;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "0";
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = "0";
                        break;
                    case 6:
                        n_Item.Checked = false;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "0.000";
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = "0.000";
                        break;
                    case 7:
                        n_Item.Checked = false;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "0.0";
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = "0.0";
                        break;
                }
            }

            lb_T_Safety_CAN_File.BackColor = Color.White;
            lb_T_Safety_CAN_File.Enabled = false;

            lb_V_Safety_CAN_File.BackColor = Color.LightGray;
            lb_V_Safety_CAN_File.Enabled = false;
            lb_V_Safety_CAN_File.Text = string.Empty;

            m_Cur_CAN_File = string.Empty;
        }

        private void Display_Safety(clsRecipeData n_RecipeData)
        {
            for(int i = 0; i < lv_Recipe_Safty.Items.Count; i++)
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
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Curr_Min.ToString("0.000");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Curr_Max.ToString("0.000");
                        //n_Item.SubItems[lv_Header_Safty_Min.Index].Text = "";
                        //n_Item.SubItems[lv_Header_Safty_Range.Index].Text = "";
                        ////n_RecipeData.Curr_Max = m_MainFrame.m_clsAppSet.Enable_Set.Safety_Curr_Max;
                        ////n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Curr_Max.ToString("0.000");
                        //n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Curr_Max.ToString("0.000");
                        //-
                        break;
                    case 2:     // Temp
                        n_Item.Checked = n_RecipeData.Temp_Use;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Temp_Min.ToString("0.0");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Temp_Max.ToString("0.0");
                        break;
                    //+ Revision by LBG - 230410 : Chamber 안전 조건 추가
                    case 3:     // Chamber
                        n_Item.Checked = n_RecipeData.Chamber_Use;
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Chamber_Min.ToString("0.0");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Chamber_Max.ToString("0.0");
                        break;
                    //-
                    //+ Revision by LBG - 230410 : Chiller 안전 조건 추가
                    case 4:     // Chiller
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

                if(n_RecipeData.CAN_SAFETY_INFO_LIST != null && n_RecipeData.CAN_SAFETY_INFO_LIST.Count > 0)
                {
                    lb_T_Safety_CAN_File.BackColor = Color.LightSteelBlue;
                    lb_T_Safety_CAN_File.Enabled = true;

                    lb_V_Safety_CAN_File.BackColor = Color.White;
                    lb_V_Safety_CAN_File.Enabled = true;
                    lb_V_Safety_CAN_File.Text = n_RecipeData.CAN_SAFETY_INFO_LIST[0].File_Name;
                    m_Cur_CAN_File = n_RecipeData.CAN_SAFETY_INFO_LIST[0].File_Name;
                }
                else
                {
                    lb_T_Safety_CAN_File.BackColor = Color.White;
                    lb_T_Safety_CAN_File.Enabled = false;

                    lb_V_Safety_CAN_File.BackColor = Color.LightGray;
                    lb_V_Safety_CAN_File.Enabled = false;
                    lb_V_Safety_CAN_File.Text = string.Empty;

                    m_Cur_CAN_File = string.Empty;
                }
            }
        }

        private void Display_Init_Step()
        {
            if (lv_Recipe_Step.Items.Count > 0)
            {
                lv_Recipe_Step.Items.Clear();
            }
        }

        private void Display_Step(clsRecipeData n_RecipeData)
        {
            if(lv_Recipe_Step.Items.Count > 0)
            {
                lv_Recipe_Step.Items.Clear();
            }

            if(n_RecipeData.Step_List.Count > 0)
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
                    switch(n_StepInfo.Step_Type)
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
                            n_StepBuf = "CP/CV";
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
                    if(n_StepInfo.Cut_Volt_Use)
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
                            n_sCutOffText = string.Format("Upper_V≥{0}(V), Lower_V≤{1}(V)", n_StepInfo.Cut_Volt_Upper, n_StepInfo.Cut_Volt_Lower);
                        }
                        //-

                        n_bAdding = true;
                    }

                    //Cut_Curr
                    if (n_StepInfo.Cut_Curr_Use)
                    {
                        if(n_bAdding)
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
                    if (n_StepInfo.Cut_SOC_DOD_Type == 0) // DOD
                    {
                        rdb_DOD.Checked = true;
                    }
                    else if(n_StepInfo.Cut_SOC_DOD_Type == 1) // SOC
                    {
                        rdb_SOC.Checked = true;
                    }
                    else
                    {
                        rdb_DOD.Checked = true;
                    }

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
                                n_sCutOffText += string.Format("DOD : Step {0}의 {1}%", (n_StepInfo.Cut_No_SOC_DOD + 1), n_StepInfo.Cut_Per_SOC_DOD);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                n_sCutOffText += string.Format("DOD : Step {0} of {1}%", (n_StepInfo.Cut_No_SOC_DOD + 1), n_StepInfo.Cut_Per_SOC_DOD);
                            }
                            //-
                        }
                        //else if (n_StepInfo.Step_Type == STEP_TYPE.DISCHARGE)
                        else if (n_StepInfo.Cut_SOC_DOD_Type == 1)
                        {
                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                n_sCutOffText += string.Format("SOC : Step {0}의 {1}%", (n_StepInfo.Cut_No_SOC_DOD + 1), n_StepInfo.Cut_Per_SOC_DOD);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                n_sCutOffText += string.Format("SOC : Step {0} of {1}%", (n_StepInfo.Cut_No_SOC_DOD + 1), n_StepInfo.Cut_Per_SOC_DOD);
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

                    if(n_StepInfo.Move_Step_Volt > -1)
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

        private void Display_CAN(bool n_bCheck_Use)
        {
            if(n_bCheck_Use)
            {
                chb_CAN_Use.Checked = true;
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    chb_CAN_Use.Text = "적용된 CAN 설정이 있습니다.";
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    chb_CAN_Use.Text = "There are applied CAN settings.";
                }
                //-
            }
            else
            {
                chb_CAN_Use.Checked = false;
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    chb_CAN_Use.Text = "적용된 CAN 설정이 없습니다.";
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    chb_CAN_Use.Text = "There are applied CAN settings.";
                }
                //-
            }
        }

        private void Display_AUX(bool n_bCheck_Use)
        {
            if (n_bCheck_Use)
            {
                chb_AUX_Use.Checked = true;
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    chb_AUX_Use.Text = "적용된 AUX 설정이 있습니다.";
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    chb_AUX_Use.Text = "There are applied AUX settings.";
                }
                //-
            }
            else
            {
                chb_AUX_Use.Checked = false;
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    chb_AUX_Use.Text = "적용된 AUX 설정이 있습니다.";
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    chb_AUX_Use.Text = "There are applied AUX settings.";
                }
                //-
            }
        }

        private void ColumnSizeAutoChange(ListView n_ListView)
        {
            n_ListView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            ListView.ColumnHeaderCollection n_Item_CC = n_ListView.Columns;

            for(int i = 0; i < n_Item_CC.Count; i++)
            {
                int n_iCol_Width = TextRenderer.MeasureText(n_Item_CC[i].Text, n_ListView.Font).Width + 10;

                if(n_iCol_Width > n_Item_CC[i].Width)
                {
                    n_Item_CC[i].Width = n_iCol_Width;
                }
            }
        }

        private void lv_Recipe_Step_MouseClick(object sender, MouseEventArgs e)
        {
            if (m_bRecipe_Load)
            {
                m_CurStepItem = lv_Recipe_Step.GetItemAt(e.X, e.Y);

                if (m_CurStepItem == null)
                {
                    return;
                }

                for(int i = 0; i < lv_Recipe_Step.Items.Count; i++)
                {
                    lv_Recipe_Step.Items[i].BackColor = m_Color_Base;
                }


                cb_Step_Type.Enabled = true;
                cb_Step_Type.BackColor = Color.LightSteelBlue; //.Azure; // White;

                int n_CurIndex = m_CurStepItem.Index;

                if (n_CurIndex > 0 && n_CurIndex < lv_Recipe_Step.Items.Count)
                {
                    int n_iJump_Cnt     = 0;
                    int n_iStart_Idx    = -1;
                    int n_iEnd_Idx      = -1;

                    for(int i = n_CurIndex; i >= 0; i--)
                    {
                        string n_sGet_Type = lv_Recipe_Step.Items[i].SubItems[1].Text;

                        if(n_sGet_Type.Equals("Cycle End"))
                        {
                            n_iJump_Cnt++;
                        }
                        else if (n_sGet_Type.Equals("Cycle Start"))
                        {
                            if(n_iJump_Cnt == 0)
                            {
                                n_iStart_Idx = i;
                                break;
                            }
                            else
                            {
                                n_iJump_Cnt--;
                            }
                        }
                    }

                    n_iJump_Cnt = 0;

                    for (int i = n_CurIndex; i < lv_Recipe_Step.Items.Count; i++)
                    {
                        string n_sGet_Type = lv_Recipe_Step.Items[i].SubItems[1].Text;

                        if (n_sGet_Type.Equals("Cycle Start"))
                        {
                            n_iJump_Cnt++;
                        }
                        else if (n_sGet_Type.Equals("Cycle End"))
                        {
                            if (n_iJump_Cnt == 0)
                            {
                                n_iEnd_Idx = i;
                                break;
                            }
                            else
                            {
                                n_iJump_Cnt--;
                            }
                        }
                    }

                    // Cycle Start와 Cycle End 선택시 Index 설정 오류 방지
                    if (n_iStart_Idx >= 0 && n_iEnd_Idx >= 0 && n_CurIndex >= 0)
                    {
                        lv_Recipe_Step.Items[n_iStart_Idx].BackColor    = m_Color_Group;
                        lv_Recipe_Step.Items[n_iEnd_Idx].BackColor      = m_Color_Group;
                        lv_Recipe_Step.Items[n_CurIndex].BackColor      = m_Color_Sel;
                    }
                }

                //Step_Editing_Display_Init();
                //Step_Editing_Display_Init(true);
                if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type >= STEP_TYPE.CYCLE_START && m_CurRecipeData.Step_List[n_CurIndex].Step_Type <= STEP_TYPE.CYCLE_END) // && m_CurRecipeData.Step_List[n_CurIndex].Step_Type < STEP_TYPE.WORK_END)
                {
                    Step_Editing_Display();
                }
                else if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.NONE)
                {
                    Step_Editing_Display();
                }
                else
                {
                    Initialize_Edit();
                }
            }

            if (txt_Safty_Input.Visible)
            {
                txt_Safty_Input.Text = "";
                txt_Safty_Input.Visible = false;
            }
        }

        private void bt_Step_Det_Ins_Click(object sender, EventArgs e)
        {
            if(m_bRecipe_Load)
            {
                if(m_CurStepItem != null)
                {
                    int n_CurIndex = m_CurStepItem.Index;

                    //if(n_CurIndex == 0)
                    //{
                    //    n_CurIndex = 1;
                    //}
                    //else if(n_CurIndex == lv_Recipe_Step.Items.Count - 1)
                    //{
                    //    n_CurIndex--;
                    //}

                    if(n_CurIndex < 0)
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("먼저 삽입하실 위치를 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("Please select the location you want to insert first and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                        return;
                    }

                    Step_Info n_Step_Info_New = new Step_Info();

                    //n_Step_Info_New = m_CurRecipeData.Step_List[n_CurIndex];
                    n_Step_Info_New.Reset();

                    if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type != STEP_TYPE.CYCLE_END
                        && m_CurRecipeData.Step_List[n_CurIndex].Step_Type != STEP_TYPE.WORK_END)
                    {
                        n_CurIndex = n_CurIndex + 1;
                    }

                    m_CurRecipeData.Step_List.Insert(n_CurIndex, n_Step_Info_New);

                    for (int i = 0; i < m_CurRecipeData.Step_List.Count; i++)
                    {
                        Step_Info n_Step_Info           = m_CurRecipeData.Step_List[i];
                        n_Step_Info.Step_No             = i + 1;
                        m_CurRecipeData.Step_List[i]    = n_Step_Info;
                    }

                    Display_Step(m_CurRecipeData);
                }
                else
                {
                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        MessageBox.Show("먼저 삽입하실 위치를 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        MessageBox.Show("Please select the location to insert it first.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //-
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("먼저 변경하실 Schedule를 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the schedule you want to change first and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void bt_Step_Det_Del_Click(object sender, EventArgs e)
        {
            if (m_bRecipe_Load)
            {
                if (m_CurStepItem != null)
                {
                    int n_CurIndex = m_CurStepItem.Index;

                    if(n_CurIndex < 1)
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("먼저 삭제하실 Step를 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("First, select the step you want to delete and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                        return;
                    }

                    if(n_CurIndex > 0 && n_CurIndex < lv_Recipe_Step.Items.Count - 1)
                    {
                        m_CurRecipeData.Step_List.RemoveAt(n_CurIndex);

                        for(int i = 0; i < m_CurRecipeData.Step_List.Count; i++)
                        {
                            Step_Info n_Step_Info = m_CurRecipeData.Step_List[i];

                            n_Step_Info.Step_No = i + 1;
                            m_CurRecipeData.Step_List[i] = n_Step_Info;
                        }

                        Display_Step(m_CurRecipeData);
                    }
                    else
                    {
                        // 삭제 안된다고 메세지 띄워야 하나???
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("해당 Step은 삭제 하실 수 없습니다.\n(예:Cycle Start 혹은 Cycle End Step인 경우)", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("You cannot delete this step.\n (for example, Cycle Start or Cycle End Step)", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                }
                else
                {
                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        MessageBox.Show("먼저 삭제하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        MessageBox.Show("First, select the step you want to delete and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //-
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("먼저 변경하실 Schedule을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the schedule you want to change first and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void bt_Step_Det_Up_Click(object sender, EventArgs e)
        {
            if (m_bRecipe_Load)
            {
                if (m_CurStepItem != null)
                {
                    int n_CurIndex = m_CurStepItem.Index;

                    if (n_CurIndex < 1)
                    {
                        MessageBox.Show("먼저 이동하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("작업하실", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("Please", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                        return;
                    }

                    if (n_CurIndex > 1 && n_CurIndex < lv_Recipe_Step.Items.Count - 1)
                    {
                        Step_Info n_Step_Info_Move = m_CurRecipeData.Step_List[n_CurIndex];

                        m_CurRecipeData.Step_List.RemoveAt(n_CurIndex);
                        m_CurRecipeData.Step_List.Insert(n_CurIndex - 1, n_Step_Info_Move);

                        for (int i = 0; i < m_CurRecipeData.Step_List.Count; i++)
                        {
                            Step_Info n_Step_Info = m_CurRecipeData.Step_List[i];

                            n_Step_Info.Step_No = i + 1;
                            m_CurRecipeData.Step_List[i] = n_Step_Info;
                        }

                        Display_Step(m_CurRecipeData);

                        if ((n_CurIndex - 1) > 0)
                        {
                            lv_Recipe_Step.Items[n_CurIndex - 1].Selected = true;
                            lv_Recipe_Step.Focus();

                            m_CurStepItem = lv_Recipe_Step.Items[n_CurIndex - 1];
                        }
                    }
                    else
                    {
                        // 이동 안된다고 메세지 띄워야 하나???
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("해당 Step은 위로 이동 하실 수 없습니다.\n(예:Cycle Start 혹은 Cycle End Step, Cycle Start 다음 Step)", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("This step cannot be moved up.\n(Ex.:Cycle Start or Cycle End Step, Cycle Start Next Step)", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                }
                else
                {
                    MessageBox.Show("먼저 이동하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        MessageBox.Show("먼저 이동하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        MessageBox.Show("Please select the step you want to move first and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //-
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("먼저 변경하실 Schedule을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("Please select the schedule you want to change first and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void bt_Step_Det_Dn_Click(object sender, EventArgs e)
        {
            if (m_bRecipe_Load)
            {
                if (m_CurStepItem != null)
                {
                    int n_CurIndex = m_CurStepItem.Index;

                    if(n_CurIndex < 1)
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("먼저 이동하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("Please select the step you want to move first and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                        return;
                    }

                    if (n_CurIndex > 0 && n_CurIndex < lv_Recipe_Step.Items.Count - 2)
                    {
                        Step_Info n_Step_Info_Move = m_CurRecipeData.Step_List[n_CurIndex];

                        m_CurRecipeData.Step_List.RemoveAt(n_CurIndex);
                        m_CurRecipeData.Step_List.Insert(n_CurIndex + 1, n_Step_Info_Move);

                        for (int i = 0; i < m_CurRecipeData.Step_List.Count; i++)
                        {
                            Step_Info n_Step_Info = m_CurRecipeData.Step_List[i];

                            n_Step_Info.Step_No = i + 1;
                            m_CurRecipeData.Step_List[i] = n_Step_Info;
                        }

                        Display_Step(m_CurRecipeData);

                        if ((n_CurIndex + 1) < lv_Recipe_Step.Items.Count)
                        {
                            lv_Recipe_Step.Items[n_CurIndex + 1].Selected = true;
                            lv_Recipe_Step.Focus();

                            m_CurStepItem = lv_Recipe_Step.Items[n_CurIndex + 1];
                        }
                    }
                    else
                    {
                        // 이동 안된다고 메세지 띄워야 하나???
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("해당 Step은 아래로 이동 하실 수 없습니다.\n(예:Cycle Start 혹은 Cycle End Step, Cycle End 이전 Step)", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("The step cannot be moved down.\n(Ex.:Cycle Start or Cycle End Step, Cycle End Prev Step)", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                }
                else
                {
                    MessageBox.Show("먼저 이동하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        MessageBox.Show("먼저 이동하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        MessageBox.Show("Please select the step you want to move first and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //-
                }
            }
            else
            {
                MessageBox.Show("먼저 변경하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);  // ghbaik
                                                                                                                                  //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("먼저 변경하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("First, please select the step you want to change and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void bt_Step_Det_Init_Click(object sender, EventArgs e)
        {
            if (m_bRecipe_Load)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                string n_sMsgBox = string.Empty;
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    n_sMsgBox = "해당 Schedule을 초기화 하시겠습니까?\n(변경하신 내용은 저장되지 않습니다.)";
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    n_sMsgBox = "Are you sure you want to initialize that schedule?\n(Your changes will not be saved.)";
                }
                //-

                if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    m_CurRecipeData = null;

                    m_CurRecipeData = new clsRecipeData(m_MainFrame, m_sLoadRecipe_Path);

                    Display_Safety(m_CurRecipeData);
                    Display_Step(m_CurRecipeData);

                    m_bRecipe_Load = true;

                    Ctrl_StepDetail_Forbid();
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("지정한 Schedule이 없습니다. 확인 후 진행하세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("The specified schedule does not exist. Please check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void bt_Step_Det_Edit_Click(object sender, EventArgs e)
        {
            //Step_Editing_Display_Init();
            Step_Editing_Display();
        }

        private void bt_Step_Set_Init_Click(object sender, EventArgs e)
        {
            if (m_bRecipe_Load)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                string n_sMsgBox = string.Empty;
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    n_sMsgBox = "해당 Step 상세 정보를 초기화 하시겠습니까?\n(변경하신 내용은 저장되지 않습니다.)";
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    n_sMsgBox = "Are you sure you want to initialize these step details?\n(Your changes will not be saved.)";
                }
                //-
                if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Ctrl_StepDetail_Forbid();

                    //Step_Editing_Display_Init();
                    Step_Editing_Display();
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("지정한 Step이 없습니다. 확인 후 진행하세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("The specified step does not exist. Please check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void Step_Editing_Display()
        {
            if (m_bRecipe_Load)
            {
                if (m_CurStepItem != null)
                {
                    int n_CurIndex = m_CurStepItem.Index;

                    if (n_CurIndex >= 0 && n_CurIndex < lv_Recipe_Step.Items.Count)
                    {
                        //Ctrl_StepDetail_Forbid();

                        if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.WORK_END)
                        {
                            cb_Step_Type.SelectedIndex = -1;
                            cb_Step_Type.Enabled = false;
                            cb_Step_Type.BackColor = Color.Gainsboro;
                            Ctrl_StepDetail_Type_Enable((int)m_CurRecipeData.Step_List[n_CurIndex].Step_Type);
                        }
                        else if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.CYCLE_START)
                        {
                            cb_Step_Type.Enabled = true;

                            cb_Step_Type.SelectedIndex = (int)m_CurRecipeData.Step_List[n_CurIndex].Step_Type;
                            Ctrl_StepDetail_Type_Enable((int)m_CurRecipeData.Step_List[n_CurIndex].Step_Type);
                        }
                        else if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.NONE)
                        {
                            cb_Step_Type.Enabled = true;

                            cb_Step_Type.SelectedIndex = -1;
                            Ctrl_StepDetail_Type_Enable((int)m_CurRecipeData.Step_List[n_CurIndex].Step_Type);
                        }
                        else
                        {
                            cb_Step_Type.Enabled = true;

                            cb_Step_Type.SelectedIndex = (int)m_CurRecipeData.Step_List[n_CurIndex].Step_Type;
                            Ctrl_StepDetail_Type_Enable((int)m_CurRecipeData.Step_List[n_CurIndex].Step_Type);

                            cb_Step_Mode.SelectedIndex = m_CurRecipeData.Step_List[n_CurIndex].Step_Mode;
                            Ctrl_StepDetail_Mode_Enable(m_CurRecipeData.Step_List[n_CurIndex].Step_Mode);

                            if (m_CurRecipeData.Step_List[n_CurIndex].Work_CV > 0)
                            {
                                nud_Work_CV.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Work_CV;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].Work_CP > 0)
                            {
                                nud_Work_CP.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Work_CP;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].Work_CR > 0)
                            {
                                nud_Work_CR.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Work_CR;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].Work_CC > 0)
                            {
                                nud_Work_CC.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Work_CC;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].Work_Pattern.Length > 0)
                            {
                                if (File.Exists(m_CurRecipeData.Step_List[n_CurIndex].Work_Pattern))
                                {
                                    //+ Revision By LBG - 23.03.07 : Pattern 파일명만 표시하도록 수정
                                    //lb_Work_Pattern.Text = m_CurRecipeData.Step_List[n_CurIndex].Work_Pattern;
                                    string[] n_sPattern_Sub = m_CurRecipeData.Step_List[n_CurIndex].Work_Pattern.Split('\\');
                                    if (n_sPattern_Sub.Length > 0)
                                    {
                                        lb_Work_Pattern.Text = n_sPattern_Sub[n_sPattern_Sub.Length - 1];
                                    }
                                    else
                                    {
                                        lb_Work_Pattern.Text = m_CurRecipeData.Step_List[n_CurIndex].Work_Pattern;
                                    }
                                    //-
                                }
                                //+ Add By LBG - 23.03.07 : 해당 패턴 파일이 없을 경우, 없다고 표시 해주기...
                                else
                                {
                                    //lb_Work_Pattern.Text = "Pattern에 대한 설정이 있으나 해당 설정 파일이 없습니다.";
                                    lb_Work_Pattern.Text = "";
                                }
                                //-
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].BMS_V_Use)
                            {
                                m_bDisp_BMS_V = true;
                                chb_Source_Volt_BMS.Checked = true;

                                m_BMS_Work_Info_V = m_CurRecipeData.Step_List[n_CurIndex].BMS_Work_Info_V;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].BMS_P_Use)
                            {
                                m_bDisp_BMS_P = true;
                                chb_Source_Power_BMS.Checked = true;

                                m_BMS_Work_Info_P = m_CurRecipeData.Step_List[n_CurIndex].BMS_Work_Info_P;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].BMS_C_Use)
                            {
                                m_bDisp_BMS_C = true;
                                chb_Source_Current_BMS.Checked = true;

                                m_BMS_Work_Info_C = m_CurRecipeData.Step_List[n_CurIndex].BMS_Work_Info_C;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].AUX_V_Use)
                            {
                                m_bDisp_AUX_V = true;
                                chb_Source_Volt_AUX.Checked = true;

                                m_AUX_Work_Info_V = m_CurRecipeData.Step_List[n_CurIndex].AUX_Work_Info_V;
                            }

                            //+ [Revision By LBG] 22.05.02 : ACIA의 MBT와 MxZ로 분리
                            // ACIA 사용 유무
                            if (m_CurRecipeData.Step_List[n_CurIndex].ACIA_Use)
                            {
                                chb_ACIA_Use.Checked = true;

                                // ACIA Type
                                if (m_CurRecipeData.Step_List[n_CurIndex].ACIA_Type >= 0)
                                {
                                    if (m_CurRecipeData.Step_List[n_CurIndex].ACIA_Type == 0)
                                    {
                                        rdb_MBT.Checked = true;
                                    }
                                    else
                                    {
                                        rdb_MxZ.Checked = true;
                                    }
                                }
                                else
                                {
                                    rdb_MBT.Checked = true;
                                }

                                //+ MBT
                                if (m_CurRecipeData.Step_List[n_CurIndex].MBT_Start_Signal >= 0)
                                {
                                    decimal n_Value = 0;
                                    decimal.TryParse(m_CurRecipeData.Step_List[n_CurIndex].MBT_Start_Signal.ToString(), out n_Value);
                                    nud_MBT_Start_Freq.Value = n_Value;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MBT_End_Signal >= 0)
                                {
                                    decimal n_Value = 0;
                                    decimal.TryParse(m_CurRecipeData.Step_List[n_CurIndex].MBT_End_Signal.ToString(), out n_Value);
                                    nud_MBT_End_Freq.Value = n_Value;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MBT_I_Range >= 0)
                                {
                                    string n_sValue = m_CurRecipeData.Step_List[n_CurIndex].MBT_I_Range.ToString();
                                    int n_Index = -1;

                                    for (int i = 0; i < cb_MBT_Range.Items.Count; i++)
                                    {
                                        if (n_sValue.Equals(cb_MBT_Range.Items[i]))
                                        {
                                            n_Index = i;
                                            break;
                                        }
                                    }
                                    cb_MBT_Range.SelectedIndex = n_Index;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MBT_Density >= 1)
                                {
                                    cb_MBT_Density.SelectedIndex = m_CurRecipeData.Step_List[n_CurIndex].MBT_Density - 1;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MBT_Delay >= 1)
                                {
                                    cb_MBT_Delay.SelectedIndex = m_CurRecipeData.Step_List[n_CurIndex].MBT_Delay - 1;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MBT_Skip_Cycle >= 0)
                                {
                                    cb_MBT_Skip_Cycle.SelectedIndex = m_CurRecipeData.Step_List[n_CurIndex].MBT_Skip_Cycle;
                                }
                                //-

                                //+ MxZ
                                if (m_CurRecipeData.Step_List[n_CurIndex].MxZ_Start_Delay >= 0)
                                {
                                    nud_MxZ_Start_Delay.Value = m_CurRecipeData.Step_List[n_CurIndex].MxZ_Start_Delay;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MxZ_Current >= 0)
                                {
                                    string n_sValue = m_CurRecipeData.Step_List[n_CurIndex].MxZ_Current.ToString();
                                    int n_Index = -1;

                                    for (int i = 0; i < cb_MxZ_Current.Items.Count; i++)
                                    {
                                        if (n_sValue.Equals(cb_MxZ_Current.Items[i]))
                                        {
                                            n_Index = i;
                                            break;
                                        }
                                    }
                                    cb_MxZ_Current.SelectedIndex = n_Index;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MxZ_Density >= 0)
                                {
                                    string n_sValue = m_CurRecipeData.Step_List[n_CurIndex].MxZ_Density.ToString();
                                    int n_Index = -1;

                                    for (int i = 0; i < cb_MxZ_Density.Items.Count; i++)
                                    {
                                        if (n_sValue.Equals(cb_MxZ_Density.Items[i]))
                                        {
                                            n_Index = i;
                                            break;
                                        }
                                    }
                                    cb_MxZ_Density.SelectedIndex = n_Index;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MxZ_Delay >= 0)
                                {
                                    string n_sValue = m_CurRecipeData.Step_List[n_CurIndex].MxZ_Delay.ToString();
                                    int n_Index = -1;

                                    for (int i = 0; i < cb_MxZ_Delay.Items.Count; i++)
                                    {
                                        if (n_sValue.Equals(cb_MxZ_Delay.Items[i]))
                                        {
                                            n_Index = i;
                                            break;
                                        }
                                    }
                                    cb_MxZ_Delay.SelectedIndex = n_Index;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MxZ_Range_Signal >= 0)
                                {
                                    cb_MxZ_Range_Freq.SelectedIndex = m_CurRecipeData.Step_List[n_CurIndex].MxZ_Range_Signal;
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].MBT_Skip_Cycle >= 0)
                                {
                                    string n_sValue = m_CurRecipeData.Step_List[n_CurIndex].MxZ_Single_Signal.ToString();
                                    int n_Index = -1;

                                    for (int i = 0; i < cb_MxZ_Single_Freq.Items.Count; i++)
                                    {
                                        if (n_sValue.Equals(cb_MxZ_Single_Freq.Items[i]))
                                        {
                                            n_Index = i;
                                            break;
                                        }
                                    }
                                    cb_MxZ_Single_Freq.SelectedIndex = n_Index;
                                }
                                //-
                            }
                            else
                            {
                                chb_ACIA_Use.Checked = false;
                            }
                            //-


                            chb_Cut_Volt.Checked = m_CurRecipeData.Step_List[n_CurIndex].Cut_Volt_Use;

                            //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가 및 수정
                            //if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Volt > 0)
                            //{
                            //    nud_Cut_Volt.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Cut_Volt;
                            //}

                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Volt_Upper > 0)
                            {
                                nud_Cut_Volt_Upper.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Cut_Volt_Upper;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Volt_Lower > 0)
                            {
                                nud_Cut_Volt_Lower.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Cut_Volt_Lower;
                            }
                            //-

                            chb_Cut_Curr.Checked = m_CurRecipeData.Step_List[n_CurIndex].Cut_Curr_Use;
                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Curr > 0)
                            {
                                nud_Cut_Curr.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Cut_Curr;
                            }

                            chb_Cut_Time.Checked = m_CurRecipeData.Step_List[n_CurIndex].Cut_Time_Use;

                            nud_Cut_Time_Hour.Value = 0;
                            nud_Cut_Time_Min.Value = 0;
                            nud_Cut_Time_Sec.Value = 0;

                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Time_Hour > 0)
                            {
                                nud_Cut_Time_Hour.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Cut_Time_Hour;
                            }
                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Time_Min > 0)
                            {
                                nud_Cut_Time_Min.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Cut_Time_Min;
                            }
                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Time_Sec > 0)
                            {
                                nud_Cut_Time_Sec.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Cut_Time_Sec;
                            }

                            chb_Cut_Capacity.Checked = m_CurRecipeData.Step_List[n_CurIndex].Cut_Capacity_Use;
                            switch ((CAPACITY_TYPE)m_CurRecipeData.Step_List[n_CurIndex].Cut_Capacity_Type)
                            {
                                case CAPACITY_TYPE.CAPACITY:
                                    lb_T_Cut_Capacity_Unit.Text = "(Ah)";
                                    break;
                                case CAPACITY_TYPE.ENERGY:
                                    lb_T_Cut_Capacity_Unit.Text = "(Wh)";
                                    break;
                            }
                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Capacity > 0)
                            {
                                nud_Cut_Capacity.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Cut_Capacity;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_SOC_DOD_Type == 0) // DOD
                            {
                                rdb_DOD.Checked = true;
                            }
                            else                                                            // SOC
                            {
                                rdb_SOC.Checked = true;
                            }

                            chb_Cut_SOC_DOD.Checked = m_CurRecipeData.Step_List[n_CurIndex].Cut_SOC_DOD_Use;

                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_No_SOC_DOD < cb_Cut_SOC_DOD_Step.Items.Count)
                            {
                                cb_Cut_SOC_DOD_Step.SelectedIndex = m_CurRecipeData.Step_List[n_CurIndex].Cut_No_SOC_DOD;
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Per_SOC_DOD > 0)
                            {
                                nud_Cut_SOC_DOD_Per.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Cut_Per_SOC_DOD;
                            }

                            if (cb_Cut_SOC_DOD_Step.Items.Count > 0)
                            {
                                cb_Cut_SOC_DOD_Step.Items.Clear();
                            }

                            for (int i = 0; i < lv_Recipe_Step.Items.Count; i++)
                            {
                                cb_Cut_SOC_DOD_Step.Items.Add((i + 1).ToString());
                            }

                            //if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.CHARGE)
                            if (m_CurRecipeData.Step_List[n_CurIndex].Cut_SOC_DOD_Type == 0)     // DOD
                            {
                                chb_Cut_SOC_DOD.Text = "DOD종료 :";
                            }
                            //else if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.DISCHARGE)
                            else if (m_CurRecipeData.Step_List[n_CurIndex].Cut_SOC_DOD_Type == 1)
                            {
                                chb_Cut_SOC_DOD.Text = "SOC종료 :";
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.CYCLE_END)
                            {
                                chb_Cycle_Cnt.Enabled = true;
                                chb_Cycle_Cnt.Checked = true;
                                nud_Cycle_Cnt.Enabled = true;

                                if (m_CurRecipeData.Step_List[n_CurIndex].Cycle_Cnt > 0)
                                {
                                    chb_Cycle_Cnt.Checked = true;
                                    nud_Cycle_Cnt.Value = m_CurRecipeData.Step_List[n_CurIndex].Cycle_Cnt;
                                }
                                else
                                {
                                    chb_Cycle_Cnt.Checked = true;
                                    nud_Cycle_Cnt.Value = 1;
                                }
                            }
                            else
                            {
                                chb_Cycle_Cnt.Enabled = false;
                                nud_Cycle_Cnt.Enabled = false;

                                chb_Cycle_Cnt.Checked = false;
                                nud_Cycle_Cnt.Value = 0;
                            }

                            //+ Move Step 정보 Display
                            {
                                List<int> n_Step_No_Start = new List<int>();
                                List<int> n_Step_No_End = new List<int>();
                                List<string> n_Step_No = new List<string>();

                                for (int i = 0; i < m_CurRecipeData.Step_List.Count; i++)
                                {
                                    if (m_CurRecipeData.Step_List[i].Step_Type == STEP_TYPE.CYCLE_START)
                                    {
                                        n_Step_No_Start.Add(i);
                                    }

                                    if (m_CurRecipeData.Step_List[i].Step_Type == STEP_TYPE.CYCLE_END)
                                    {
                                        n_Step_No_End.Add(i);
                                    }
                                }

                                n_Step_No.Add("0:Next Step");

                                for (int i = 0; i < m_CurRecipeData.Step_List.Count; i++)
                                {
                                    if (m_CurRecipeData.Step_List[i].Step_Type == STEP_TYPE.CYCLE_START)
                                    {
                                        n_Step_No.Add((i + 1).ToString() + ":Cycle Start");
                                    }
                                    else if (m_CurRecipeData.Step_List[i].Step_Type == STEP_TYPE.WORK_END)
                                    {
                                        n_Step_No.Add((i + 1).ToString() + ":Schedule End");
                                    }
                                    else
                                    {
                                        for (int k = 0; k < n_Step_No_End.Count; k++)
                                        {
                                            if (n_Step_No_Start[k] < n_CurIndex && n_CurIndex < n_Step_No_End[k])
                                            {
                                                if (n_Step_No_Start[k] < i && i < n_Step_No_End[k])
                                                {
                                                    if (i != n_CurIndex)
                                                    {
                                                        n_Step_No.Add((i + 1).ToString());
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                //+ Revision by LBG - 23.02.16 : Next Step 셋팅 부분이 중첩적으로 추가되는 현상이 있어 코드 수정 및 추가 Cut-Off 조건으로 인한 코드 생성
                                //cb_Move_Step_Volt.Items.AddRange(n_Step_No.ToArray());
                                //cb_Move_Step_Curr.Items.AddRange(n_Step_No.ToArray());
                                //cb_Move_Step_Time.Items.AddRange(n_Step_No.ToArray());
                                //cb_Move_Step_Capa.Items.AddRange(n_Step_No.ToArray());
                                //cb_Move_Step_SOC_DOD.Items.AddRange(n_Step_No.ToArray());

                                if (cb_Move_Step_Volt.Items.Count > 0) { cb_Move_Step_Volt.Items.Clear(); }
                                cb_Move_Step_Volt.Items.AddRange(n_Step_No.ToArray());

                                if (cb_Move_Step_Curr.Items.Count > 0) { cb_Move_Step_Curr.Items.Clear(); }
                                cb_Move_Step_Curr.Items.AddRange(n_Step_No.ToArray());

                                if (cb_Move_Step_Time.Items.Count > 0) { cb_Move_Step_Time.Items.Clear(); }
                                cb_Move_Step_Time.Items.AddRange(n_Step_No.ToArray());

                                if (cb_Move_Step_Capa.Items.Count > 0) { cb_Move_Step_Capa.Items.Clear(); }
                                cb_Move_Step_Capa.Items.AddRange(n_Step_No.ToArray());

                                if (cb_Move_Step_SOC_DOD.Items.Count > 0) { cb_Move_Step_SOC_DOD.Items.Clear(); }
                                cb_Move_Step_SOC_DOD.Items.AddRange(n_Step_No.ToArray());

                                if (cb_Move_Step_Watt.Items.Count > 0) { cb_Move_Step_Watt.Items.Clear(); }
                                cb_Move_Step_Watt.Items.AddRange(n_Step_No.ToArray());

                                if (cb_Move_Step_Power.Items.Count > 0) { cb_Move_Step_Power.Items.Clear(); }
                                cb_Move_Step_Power.Items.AddRange(n_Step_No.ToArray());

                                if (cb_Move_Step_CV_Time.Items.Count > 0) { cb_Move_Step_CV_Time.Items.Clear(); }
                                cb_Move_Step_CV_Time.Items.AddRange(n_Step_No.ToArray());
                                //-

                                m_Step_No = n_Step_No;

                                cb_Move_Step_Volt.SelectedIndex = 0;
                                cb_Move_Step_Curr.SelectedIndex = 0;
                                cb_Move_Step_Time.SelectedIndex = 0;
                                cb_Move_Step_Capa.SelectedIndex = 0;
                                cb_Move_Step_SOC_DOD.SelectedIndex = 0;

                                if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Volt_Use)
                                {
                                    if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_Volt > -1)
                                    {
                                        int n_iSel_Idx = -1;

                                        for (int i = 0; i < n_Step_No.Count; i++)
                                        {
                                            string n_sMoveStep = Regex.Replace(n_Step_No[i], @"\D", "");

                                            if (int.TryParse(n_sMoveStep, out n_iSel_Idx))
                                            {
                                                if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_Volt == n_iSel_Idx)
                                                {
                                                    cb_Move_Step_Volt.SelectedIndex = i + 1;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Curr_Use)
                                {
                                    if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_Curr > -1)
                                    {
                                        int n_iSel_Idx = -1;

                                        for (int i = 0; i < n_Step_No.Count; i++)
                                        {
                                            string n_sMoveStep = Regex.Replace(n_Step_No[i], @"\D", "");

                                            if (int.TryParse(n_sMoveStep, out n_iSel_Idx))
                                            {
                                                if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_Curr == n_iSel_Idx)
                                                {
                                                    cb_Move_Step_Curr.SelectedIndex = i + 1;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Time_Use)
                                {
                                    if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_Time > -1)
                                    {
                                        int n_iSel_Idx = -1;

                                        for (int i = 0; i < n_Step_No.Count; i++)
                                        {
                                            string n_sMoveStep = Regex.Replace(n_Step_No[i], @"\D", "");

                                            if (int.TryParse(n_sMoveStep, out n_iSel_Idx))
                                            {
                                                if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_Time == n_iSel_Idx)
                                                {
                                                    cb_Move_Step_Time.SelectedIndex = i + 1;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].Cut_Capacity_Use)
                                {
                                    if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_Capa > -1)
                                    {
                                        int n_iSel_Idx = -1;

                                        for (int i = 0; i < n_Step_No.Count; i++)
                                        {
                                            string n_sMoveStep = Regex.Replace(n_Step_No[i], @"\D", "");

                                            if (int.TryParse(n_sMoveStep, out n_iSel_Idx))
                                            {
                                                if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_Capa == n_iSel_Idx)
                                                {
                                                    cb_Move_Step_Capa.SelectedIndex = i + 1;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }

                                if (m_CurRecipeData.Step_List[n_CurIndex].Cut_SOC_DOD_Use)
                                {
                                    if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_SOC_DOD > -1)
                                    {
                                        int n_iSel_Idx = -1;

                                        for (int i = 0; i < n_Step_No.Count; i++)
                                        {
                                            string n_sMoveStep = Regex.Replace(n_Step_No[i], @"\D", "");

                                            if (int.TryParse(n_sMoveStep, out n_iSel_Idx))
                                            {
                                                if (m_CurRecipeData.Step_List[n_CurIndex].Move_Step_SOC_DOD == n_iSel_Idx)
                                                {
                                                    cb_Move_Step_SOC_DOD.SelectedIndex = i + 1;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type != STEP_TYPE.CYCLE_START
                                && m_CurRecipeData.Step_List[n_CurIndex].Step_Type != STEP_TYPE.CYCLE_END)
                            {
                                if (m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Use)
                                {
                                    chb_Logging_Time.Checked = m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Use;

                                    if (m_CurRecipeData.Step_List[n_CurIndex].Logging_Time > 0)
                                    {
                                        nud_Logging_Time.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Logging_Time;
                                    }
                                }
                                else
                                {
                                    if (m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.CHARGE
                                        || m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.DISCHARGE
                                        || m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.REST
                                        || m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.PATTERN
                                        || m_CurRecipeData.Step_List[n_CurIndex].Step_Type == STEP_TYPE.OCV)
                                    {
                                        chb_Logging_Time.Checked = true;
                                        nud_Logging_Time.Value = 1000;
                                    }
                                }

                                chb_Logging_Time_Volt.Checked = m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Volt_Use;
                                if (m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Volt > 0)
                                {
                                    nud_Logging_Time_Volt.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Volt;
                                }

                                chb_Logging_Time_Curr.Checked = m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Curr_Use;
                                if (m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Curr > 0)
                                {
                                    nud_Logging_Time_Curr.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Curr;
                                }

                                chb_Logging_Time_Temp.Checked = m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Temp_Use;
                                if (m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Temp > 0)
                                {
                                    nud_Logging_Time_Temp.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Logging_Time_Temp;
                                }

                                //+ Chamber & Chiller Disp[lay
                                // Chamber
                                if(m_CurRecipeData.Step_List[n_CurIndex].Chamber_Use)
                                {
                                    chb_Chamber_Use.Checked         = true;
                                    nud_Chamber_Temp.Value          = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Chamber_Target_Temp;

                                    if (m_CurRecipeData.Step_List[n_CurIndex].Chamber_Maintain_Use)
                                    {
                                        chb_Chamber_Work.Checked    = true;
                                    }
                                    else
                                    {
                                        chb_Chamber_Work.Checked    = false;
                                    }
                                }
                                else
                                {
                                    chb_Chamber_Use.Checked         = false;
                                    nud_Chamber_Temp.Value          = 0;
                                    chb_Chamber_Work.Checked        = false;
                                }

                                // Chiller
                                if (m_CurRecipeData.Step_List[n_CurIndex].Chiller_Use)
                                {
                                    chb_Chiller_Use.Checked         = true;
                                    nud_Chiller_Temp.Value          = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Chiller_Target_Temp;
                                    nud_Chiller_LPM.Value           = (decimal)m_CurRecipeData.Step_List[n_CurIndex].Chiller_Target_LPM;

                                    if (m_CurRecipeData.Step_List[n_CurIndex].Chiller_Maintain_Use)
                                    {
                                        chb_Chiller_Work.Checked    = true;
                                    }
                                    else
                                    {
                                        chb_Chiller_Work.Checked    = false;
                                    }
                                }
                                else
                                {
                                    chb_Chiller_Use.Checked         = false;
                                    nud_Chiller_Temp.Value          = 0;
                                    nud_Chiller_LPM.Value           = 0;
                                    chb_Chiller_Work.Checked        = false;
                                }
                                //-

                                Display_CAN(m_CurRecipeData.Step_List[n_CurIndex].CAN_USE);
                                Display_AUX(m_CurRecipeData.Step_List[n_CurIndex].AUX_USE);

                                if(m_CurRecipeData.Step_List[n_CurIndex].CAN_POWER_USE)
                                {
                                    chb_PS_Use.Checked = m_CurRecipeData.Step_List[n_CurIndex].CAN_POWER_USE;
                                    nud_CAN_Volt.Value = (decimal)m_CurRecipeData.Step_List[n_CurIndex].CAN_POWER_VOLT;
                                }
                                else
                                {
                                    chb_PS_Use.Checked = false;
                                    nud_CAN_Volt.Value = 0;
                                }

                                //if (m_CurRecipeData.Step_List[n_CurIndex].CAN_File != null && m_CurRecipeData.Step_List[n_CurIndex].CAN_File.Length > 0)
                                //{
                                //    m_Cur_CAN_File = m_CurRecipeData.Step_List[n_CurIndex].CAN_File;
                                //}
                                //else
                                //{
                                //    m_Cur_CAN_File = null;
                                //}

                                if (m_CurRecipeData.Step_List[n_CurIndex].AUX_File != null && m_CurRecipeData.Step_List[n_CurIndex].AUX_File.Length > 0)
                                {
                                    m_Cur_AUX_File = m_CurRecipeData.Step_List[n_CurIndex].AUX_File;
                                }
                                else
                                {
                                    m_Cur_AUX_File = null;
                                }
                            }
                            else
                            {

                            }
                        }
                    }
                    else
                    {
                        Ctrl_StepDetail_Type_Enable((int)m_CurRecipeData.Step_List[n_CurIndex].Step_Type);
                        //Ctrl_StepDetail_Forbid();
                    }
                }
            }
        }


        // -----------------------------------------
        // ghbbb2
        //---------
        // STepType
        // ------------------------------------------
        private void cb_Step_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            //+ Revision By LBG - 22.11.18 : Step Type이 ACIA, Insulate일 경우 수정 막기
            //Step_Editing_Display_Init(true, false);
            //Ctrl_StepDetail_Type_Enable(cb_Step_Type.SelectedIndex);

            if (disableItems != null)
            {
                if (disableItems.Count > 0 && cb_Step_Type.SelectedIndex >= 0)
                {
                    for (int i = 0; i < disableItems.Count; i++)
                    {
                        //if (cb_Step_Type.SelectedIndex == disableItems[i])
                        if (cb_Step_Type.SelectedItem.ToString() == disableItems[i])
                        {
                            cb_Step_Type.SelectedIndex = -1;
                            return;
                        }
                    }
                }
            }

            Ctrl_StepDetail_Type_Enable(cb_Step_Type.SelectedIndex);

        }

        private void cb_Step_Mode_SelectedIndexChanged(object sender, EventArgs e)
        {
            Ctrl_StepDetail_Mode_Enable(cb_Step_Mode.SelectedIndex);
        }

        // -----------------------------------------
        // ghbbb2
        //---------
        // STepType
        // ------------------------------------------
        private void Ctrl_StepDetail_Type_Enable(int n_Step_Type)
        {
            bt_Ext_CAN.Enabled                      = m_MainFrame.m_clsAppSet.Enable_Set.Enable_CAN;
            bt_Ext_AUX.Enabled                      = m_MainFrame.m_clsAppSet.Enable_Set.Enable_AUX;

            #region Initializer Color & Value
            // Step Type
            cb_Step_Type.BackColor                  = Color.Gainsboro;

            // Cycler
            cb_Step_Mode.BackColor                  = Color.Gainsboro;
            nud_Work_CV.BackColor                   = Color.White;
            nud_Work_CP.BackColor                   = Color.White;
            nud_Work_CR.BackColor                   = Color.White;
            nud_Work_CC.BackColor                   = Color.White;

            // Cycler Source 선택
            chb_Source_Volt_BMS.BackColor        = Color.White;
            chb_Source_Power_BMS.BackColor       = Color.White;
            chb_Source_Current_BMS.BackColor     = Color.White;

            chb_Source_Volt_AUX.BackColor        = Color.White;

            // ACIA
            // MBT
            nud_MBT_Start_Freq.BackColor            = Color.White;
            nud_MBT_End_Freq.BackColor              = Color.White;
            cb_MBT_Range.BackColor                  = Color.Gainsboro;
            cb_MBT_Density.BackColor                = Color.Gainsboro;
            cb_MBT_Delay.BackColor                  = Color.Gainsboro;
            cb_MBT_Skip_Cycle.BackColor             = Color.Gainsboro;

            // MxZ
            nud_MxZ_Start_Delay.BackColor           = Color.White;
            cb_MxZ_Current.BackColor                = Color.Gainsboro;
            cb_MxZ_Density.BackColor                = Color.Gainsboro;
            cb_MxZ_Delay.BackColor                  = Color.Gainsboro;
            cb_MxZ_Range_Freq.BackColor             = Color.Gainsboro;
            cb_MxZ_Single_Freq.BackColor            = Color.Gainsboro;

            // Pattern
            lb_Work_Pattern.BackColor               = Color.White;

            // Cut-Off
            // Voltage
            nud_Cut_Volt_Upper.BackColor            = Color.White;
            nud_Cut_Volt_Lower.BackColor            = Color.White;
            cb_Move_Step_Volt.BackColor             = Color.Gainsboro;

            // Current
            nud_Cut_Curr.BackColor                  = Color.White;
            cb_Move_Step_Curr.BackColor             = Color.Gainsboro;

            // Time
            nud_Cut_Time_Hour.BackColor             = Color.White;
            nud_Cut_Time_Min.BackColor              = Color.White;
            nud_Cut_Time_Sec.BackColor              = Color.White;
            cb_Move_Step_Time.BackColor             = Color.Gainsboro;

            // Capacity
            nud_Cut_Capacity.BackColor              = Color.White;
            cb_Move_Step_Capa.BackColor             = Color.Gainsboro;

            // DOD
            cb_Cut_SOC_DOD_Step.BackColor           = Color.Gainsboro;
            nud_Cut_SOC_DOD_Per.BackColor           = Color.White;
            cb_Move_Step_SOC_DOD.BackColor          = Color.Gainsboro;

            // WattHour
            nud_Cut_Watt.BackColor                  = Color.White;
            cb_Move_Step_Watt.BackColor             = Color.Gainsboro;

            // Power
            nud_Cut_Power.BackColor                 = Color.White;
            cb_Move_Step_Power.BackColor            = Color.Gainsboro;

            // CV Time
            nud_Cut_CVTime_Hour.BackColor           = Color.White;
            nud_Cut_CVTime_Min.BackColor            = Color.White;
            nud_Cut_CVTime_Sec.BackColor            = Color.White;
            cb_Move_Step_CV_Time.BackColor          = Color.Gainsboro;

            //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
            chb_Chamber_Use.BackColor               = Color.White;
            nud_Chamber_Temp.BackColor              = Color.White;
            //nud_Chamber_Time.BackColor              = Color.White;
            chb_Chamber_Work.BackColor              = Color.White;

            chb_Chamber_Use.Checked                 = false;
            chb_Chamber_Work.Checked                = false;

            chb_Chiller_Use.BackColor               = Color.White;
            nud_Chiller_Temp.BackColor              = Color.White;
            nud_Chiller_LPM.BackColor               = Color.White;
            //nud_Chiller_Time.BackColor              = Color.White;
            chb_Chiller_Work.BackColor              = Color.White;
            //nud_Chiller_Range.BackColor             = Color.White;

            chb_Chiller_Use.Checked                 = false;
            chb_Chiller_Work.Checked                = false;
            //-

            // Logging
            nud_Logging_Time.BackColor              = Color.White;
            nud_Logging_Time_Volt.BackColor         = Color.White;
            nud_Logging_Time_Temp.BackColor         = Color.White;
            nud_Cycle_Cnt.BackColor                 = Color.White;
            nud_Logging_Time_Curr.BackColor         = Color.White;

            //+ Revision by LBG - 230410 : Step 안전 조건 추가
            // Step Safety
            chb_Step_Safety_Volt.BackColor          = Color.White;
            nud_Step_Safety_Volt_Upper.BackColor    = Color.White;
            nud_Step_Safety_Volt_Lower.BackColor    = Color.White;
            chb_Step_Safety_Curr.BackColor          = Color.White;
            nud_Step_Safety_Curr_Upper.BackColor    = Color.White;
            nud_Step_Safety_Curr_Lower.BackColor    = Color.White;
            chb_Step_Safety_Capa.BackColor          = Color.White;
            nud_Step_Safety_Capa_Upper.BackColor    = Color.White;
            nud_Step_Safety_Capa_Lower.BackColor    = Color.White;
            chb_Step_Safety_Temp.BackColor          = Color.White;
            nud_Step_Safety_Temp_Upper.BackColor    = Color.White;
            nud_Step_Safety_Temp_Lower.BackColor    = Color.White;
            //-
            #endregion

            switch ((STEP_TYPE)n_Step_Type)
            {
                case STEP_TYPE.CYCLE_START:
                    #region Cycle Start
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = true;
                    cb_Step_Type.BackColor          = Color.LightSteelBlue;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled            = false;
                    nud_Work_CV.Enabled             = false;
                    nud_Work_CP.Enabled             = false;
                    nud_Work_CR.Enabled             = false;
                    nud_Work_CC.Enabled             = false;
                    bt_Pattern_Load.Enabled         = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled          = false;
                    lb_T_Work_CV.Enabled            = false;
                    lb_T_Work_CP.Enabled            = false;
                    lb_T_Work_CR.Enabled            = false;
                    lb_T_Work_CC.Enabled            = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = false;

                    rdb_MBT.Enabled                 = false;
                    nud_MBT_Start_Freq.Enabled      = false;
                    nud_MBT_End_Freq.Enabled        = false;
                    cb_MBT_Range.Enabled            = false;
                    cb_MBT_Density.Enabled          = false;
                    cb_MBT_Delay.Enabled            = false;
                    cb_MBT_Skip_Cycle.Enabled       = false;

                    rdb_MxZ.Enabled                 = false;
                    nud_MxZ_Start_Delay.Enabled     = false;
                    cb_MxZ_Current.Enabled          = false;
                    cb_MxZ_Density.Enabled          = false;
                    cb_MxZ_Delay.Enabled            = false;
                    cb_MxZ_Range_Freq.Enabled       = false;
                    cb_MxZ_Single_Freq.Enabled      = false;

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled            = false;
                    chb_Cut_Curr.Enabled            = false;
                    chb_Cut_Time.Enabled            = false;
                    chb_Cut_Capacity.Enabled        = false;
                    chb_Cut_SOC_DOD.Enabled         = false;
                    chb_Cut_Watt.Enabled            = false;
                    chb_Cut_Power.Enabled           = false;
                    chb_Cut_CV_Time.Enabled         = false;
                    //-

                    //+ Value
                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = false;
                    nud_Cut_Curr.Enabled            = false;
                    nud_Cut_Time_Hour.Enabled       = false;
                    nud_Cut_Time_Min.Enabled        = false;
                    nud_Cut_Time_Sec.Enabled        = false;
                    nud_Cut_Capacity.Enabled        = false;
                    cb_Cut_SOC_DOD_Step.Enabled     = false;
                    nud_Cut_SOC_DOD_Per.Enabled     = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled       = false;
                    cb_Move_Step_Curr.Enabled       = false;
                    cb_Move_Step_Time.Enabled       = false;
                    cb_Move_Step_Capa.Enabled       = false;
                    cb_Move_Step_SOC_DOD.Enabled    = false;
                    cb_Move_Step_Watt.Enabled       = false;
                    cb_Move_Step_Power.Enabled      = false;
                    cb_Move_Step_CV_Time.Enabled    = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = false;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = false;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = false;
                    chb_Logging_Time.Enabled        = false;
                    chb_Logging_Time_Volt.Enabled   = false;
                    chb_Logging_Time_Curr.Enabled   = false;
                    chb_Logging_Time_Temp.Enabled   = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = false;
                    nud_Logging_Time.Enabled        = false;
                    nud_Logging_Time_Volt.Enabled   = false;
                    nud_Logging_Time_Curr.Enabled   = false;
                    nud_Logging_Time_Temp.Enabled   = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // Step Safety
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 5. AUX 및 CAN 사용 설정
                    chb_CAN_Use.Checked             = false;
                    chb_CAN_Use.Text                = "적용된 CAN 설정이 없습니다.";
                    chb_AUX_Use.Checked             = false;
                    chb_AUX_Use.Text                = "적용된 AUX 설정이 없습니다.";
                    bt_Ext_CAN.Enabled              = false;
                    bt_Ext_AUX.Enabled              = false;
                    //-
                    #endregion
                    break;

                case STEP_TYPE.CHARGE:
                    #region Charge
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = true;
                    cb_Step_Type.BackColor          = Color.LightSteelBlue;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    lb_T_Work_Mode.Enabled          = true;
                    cb_Step_Mode.Enabled            = true;
                    cb_Step_Mode.BackColor          = Color.LightSteelBlue; //Azure; //.White;

                    cb_Step_Mode_SelectedIndexChanged(null, null);

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = true;
                    rdb_MBT.Enabled                 = true;
                    rdb_MxZ.Enabled                 = true;

                    if (rdb_MBT.Checked)
                    {
                        nud_MBT_Start_Freq.Enabled  = true;
                        nud_MBT_End_Freq.Enabled    = true;
                        cb_MBT_Range.Enabled        = true;
                        cb_MBT_Density.Enabled      = true;
                        cb_MBT_Delay.Enabled        = true;
                        cb_MBT_Skip_Cycle.Enabled   = true;

                        nud_MBT_Start_Freq.BackColor = Color.LightSteelBlue;
                        nud_MBT_End_Freq.BackColor  = Color.LightSteelBlue;
                        cb_MBT_Range.BackColor      = Color.LightSteelBlue;
                        cb_MBT_Density.BackColor    = Color.LightSteelBlue;
                        cb_MBT_Delay.BackColor      = Color.LightSteelBlue;
                        cb_MBT_Skip_Cycle.BackColor = Color.LightSteelBlue;
                    }
                    else
                    {
                        nud_MxZ_Start_Delay.Enabled = true;
                        cb_MxZ_Current.Enabled      = true;
                        cb_MxZ_Density.Enabled      = true;
                        cb_MxZ_Delay.Enabled        = true;
                        cb_MxZ_Range_Freq.Enabled   = true;

                        nud_MxZ_Start_Delay.BackColor = Color.LightSteelBlue;
                        cb_MxZ_Current.BackColor    = Color.LightSteelBlue;
                        cb_MxZ_Density.BackColor    = Color.LightSteelBlue;
                        cb_MxZ_Delay.BackColor      = Color.LightSteelBlue;
                        cb_MxZ_Range_Freq.BackColor = Color.LightSteelBlue;

                        cb_MxZ_Single_Freq.Enabled  = false;
                    }

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정

                    //+ Use Check
                    chb_Cut_Volt.Enabled            = true;
                    chb_Cut_Curr.Enabled            = true;
                    chb_Cut_Time.Enabled            = true;
                    chb_Cut_Capacity.Enabled        = true;
                    chb_Cut_SOC_DOD.Enabled         = true;
                    chb_Cut_Watt.Enabled            = true;
                    chb_Cut_Power.Enabled           = true;
                    chb_Cut_CV_Time.Enabled         = true;
                    //-

                    //+ Value
                    if (chb_Cut_Volt.Checked)       {   nud_Cut_Volt_Upper.Enabled  = true; }   else    {   nud_Cut_Volt_Upper.Enabled  = false;    }
                    if (chb_Cut_Curr.Checked)       {   nud_Cut_Curr.Enabled        = true; }   else    {   nud_Cut_Curr.Enabled        = false;    }
                    if (chb_Cut_Time.Checked)       {   nud_Cut_Time_Hour.Enabled   = true; nud_Cut_Time_Hour.Enabled   = true; nud_Cut_Time_Hour.Enabled   = true; }
                    else                            {   nud_Cut_Time_Hour.Enabled   = false;nud_Cut_Time_Hour.Enabled   = false;nud_Cut_Time_Hour.Enabled   = false;}
                    if (chb_Cut_Capacity.Checked)   {   nud_Cut_Capacity.Enabled    = true; }   else    {   nud_Cut_Capacity.Enabled    = false;    }
                    if (chb_Cut_SOC_DOD.Checked)    {   cb_Cut_SOC_DOD_Step.Enabled = true; nud_Cut_SOC_DOD_Per.Enabled = true; }   else    {   cb_Cut_SOC_DOD_Step.Enabled = false;    nud_Cut_SOC_DOD_Per.Enabled = true;    }

                    nud_Cut_Volt_Lower.Enabled      = false;
                    nud_Cut_Volt_Upper.Enabled      = true;
                    nud_Cut_Volt_Upper.BackColor    = Color.LightSteelBlue;
                    nud_Cut_Curr.BackColor          = Color.LightSteelBlue;
                    nud_Cut_Time_Hour.BackColor     = Color.LightSteelBlue;
                    nud_Cut_Time_Min.BackColor      = Color.LightSteelBlue;
                    nud_Cut_Time_Sec.BackColor      = Color.LightSteelBlue;
                    nud_Cut_Capacity.BackColor      = Color.LightSteelBlue;
                    cb_Cut_SOC_DOD_Step.BackColor   = Color.LightSteelBlue;
                    nud_Cut_SOC_DOD_Per.BackColor   = Color.LightSteelBlue;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = true;
                    chb_Chamber_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = true;
                    chb_Chiller_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = true;
                    chb_Logging_Time.Enabled        = true;
                    chb_Logging_Time_Volt.Enabled   = true;
                    chb_Logging_Time_Curr.Enabled   = true;
                    chb_Logging_Time_Temp.Enabled   = true;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = true;
                    nud_Logging_Time.Enabled        = true;
                    nud_Logging_Time_Volt.Enabled   = true;
                    nud_Logging_Time_Curr.Enabled   = true;
                    nud_Logging_Time_Temp.Enabled   = true;

                    nud_Cycle_Cnt.BackColor         = Color.LightSteelBlue;
                    nud_Logging_Time.BackColor      = Color.LightSteelBlue;
                    nud_Logging_Time_Volt.BackColor = Color.LightSteelBlue;
                    nud_Logging_Time_Curr.BackColor = Color.LightSteelBlue;
                    nud_Logging_Time_Temp.BackColor = Color.LightSteelBlue;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = true;
                    chb_Step_Safety_Volt.BackColor      = Color.LightSteelBlue;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = true;
                    chb_Step_Safety_Curr.BackColor      = Color.LightSteelBlue;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = true;
                    chb_Step_Safety_Capa.BackColor      = Color.LightSteelBlue;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = true;
                    chb_Step_Safety_Temp.BackColor      = Color.LightSteelBlue;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    bt_Ext_CAN.Enabled              = true;
                    bt_Ext_AUX.Enabled              = true;
                    //-

                    if (cb_Cut_SOC_DOD_Step.Items.Count > 0)
                    {
                        cb_Cut_SOC_DOD_Step.Items.Clear();
                    }

                    for (int i = 0; i < lv_Recipe_Step.Items.Count; i++)
                    {
                        cb_Cut_SOC_DOD_Step.Items.Add((i + 1).ToString());
                    }

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가

                    //-
                    #endregion

                    break;
                case STEP_TYPE.DISCHARGE:
                    #region Discharge
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = true;
                    cb_Step_Type.BackColor          = Color.LightSteelBlue;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    lb_T_Work_Mode.Enabled          = true;
                    cb_Step_Mode.Enabled            = true;
                    cb_Step_Mode.BackColor          = Color.LightSteelBlue; //Azure; //.White;

                    cb_Step_Mode_SelectedIndexChanged(null, null);

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = true;
                    rdb_MBT.Enabled                 = true;
                    rdb_MxZ.Enabled                 = true;

                    if (rdb_MBT.Checked)
                    {
                        nud_MBT_Start_Freq.Enabled  = true;
                        nud_MBT_End_Freq.Enabled    = true;
                        cb_MBT_Range.Enabled        = true;
                        cb_MBT_Density.Enabled      = true;
                        cb_MBT_Delay.Enabled        = true;
                        cb_MBT_Skip_Cycle.Enabled   = true;

                        nud_MBT_Start_Freq.BackColor = Color.LightSteelBlue;
                        nud_MBT_End_Freq.BackColor  = Color.LightSteelBlue;
                        cb_MBT_Range.BackColor      = Color.LightSteelBlue;
                        cb_MBT_Density.BackColor    = Color.LightSteelBlue;
                        cb_MBT_Delay.BackColor      = Color.LightSteelBlue;
                        cb_MBT_Skip_Cycle.BackColor = Color.LightSteelBlue;
                    }
                    else
                    {
                        nud_MxZ_Start_Delay.Enabled = true;
                        cb_MxZ_Current.Enabled      = true;
                        cb_MxZ_Density.Enabled      = true;
                        cb_MxZ_Delay.Enabled        = true;
                        cb_MxZ_Range_Freq.Enabled   = true;

                        nud_MxZ_Start_Delay.BackColor = Color.LightSteelBlue;
                        cb_MxZ_Current.BackColor    = Color.LightSteelBlue;
                        cb_MxZ_Density.BackColor    = Color.LightSteelBlue;
                        cb_MxZ_Delay.BackColor      = Color.LightSteelBlue;
                        cb_MxZ_Range_Freq.BackColor = Color.LightSteelBlue;

                        cb_MxZ_Single_Freq.Enabled  = false;
                    }

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정

                    //+ Use Check
                    chb_Cut_Volt.Enabled            = true;
                    chb_Cut_Curr.Enabled            = true;
                    chb_Cut_Time.Enabled            = true;
                    chb_Cut_Capacity.Enabled        = true;
                    chb_Cut_SOC_DOD.Enabled         = true;
                    chb_Cut_Watt.Enabled            = true;
                    chb_Cut_Power.Enabled           = true;
                    chb_Cut_CV_Time.Enabled         = true;
                    //-

                    //+ Value
                    if(chb_Cut_Volt.Checked)        {   nud_Cut_Volt_Lower.Enabled  = true; }   else    {   nud_Cut_Volt_Lower.Enabled  = false;    }
                    if (chb_Cut_Curr.Checked)       {   nud_Cut_Curr.Enabled        = true; }   else    {   nud_Cut_Curr.Enabled        = false;    }
                    if (chb_Cut_Time.Checked)       {   nud_Cut_Time_Hour.Enabled   = true; nud_Cut_Time_Hour.Enabled   = true; nud_Cut_Time_Hour.Enabled   = true; }
                    else                            {   nud_Cut_Time_Hour.Enabled   = false;nud_Cut_Time_Hour.Enabled   = false;nud_Cut_Time_Hour.Enabled   = false;}
                    if (chb_Cut_Capacity.Checked)   {   nud_Cut_Capacity.Enabled    = true; }   else    {   nud_Cut_Capacity.Enabled    = false;    }
                    if (chb_Cut_SOC_DOD.Checked)    {   cb_Cut_SOC_DOD_Step.Enabled = true; nud_Cut_SOC_DOD_Per.Enabled = true; }   else    {   cb_Cut_SOC_DOD_Step.Enabled = false;    nud_Cut_SOC_DOD_Per.Enabled = true;    }

                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = true;
                    nud_Cut_Volt_Lower.BackColor    = Color.LightSteelBlue;
                    nud_Cut_Curr.BackColor          = Color.LightSteelBlue;
                    nud_Cut_Time_Hour.BackColor     = Color.LightSteelBlue;
                    nud_Cut_Time_Min.BackColor      = Color.LightSteelBlue;
                    nud_Cut_Time_Sec.BackColor      = Color.LightSteelBlue;
                    nud_Cut_Capacity.BackColor      = Color.LightSteelBlue;
                    cb_Cut_SOC_DOD_Step.BackColor   = Color.LightSteelBlue;
                    nud_Cut_SOC_DOD_Per.BackColor   = Color.LightSteelBlue;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = true;
                    chb_Chamber_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = true;
                    chb_Chiller_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = true;
                    chb_Logging_Time.Enabled        = true;
                    chb_Logging_Time_Volt.Enabled   = true;
                    chb_Logging_Time_Curr.Enabled   = true;
                    chb_Logging_Time_Temp.Enabled   = true;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = true;
                    nud_Logging_Time.Enabled        = true;
                    nud_Logging_Time_Volt.Enabled   = true;
                    nud_Logging_Time_Curr.Enabled   = true;
                    nud_Logging_Time_Temp.Enabled   = true;

                    nud_Cycle_Cnt.BackColor         = Color.LightSteelBlue;
                    nud_Logging_Time.BackColor      = Color.LightSteelBlue;
                    nud_Logging_Time_Volt.BackColor = Color.LightSteelBlue;
                    nud_Logging_Time_Curr.BackColor = Color.LightSteelBlue;
                    nud_Logging_Time_Temp.BackColor = Color.LightSteelBlue;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = true;
                    chb_Step_Safety_Volt.BackColor      = Color.LightSteelBlue;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = true;
                    chb_Step_Safety_Curr.BackColor      = Color.LightSteelBlue;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = true;
                    chb_Step_Safety_Capa.BackColor      = Color.LightSteelBlue;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = true;
                    chb_Step_Safety_Temp.BackColor      = Color.LightSteelBlue;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    bt_Ext_CAN.Enabled                  = true;
                    bt_Ext_AUX.Enabled                  = true;
                    //-

                    if (cb_Cut_SOC_DOD_Step.Items.Count > 0)
                    {
                        cb_Cut_SOC_DOD_Step.Items.Clear();
                    }

                    for (int i = 0; i < lv_Recipe_Step.Items.Count; i++)
                    {
                        cb_Cut_SOC_DOD_Step.Items.Add((i + 1).ToString());
                    }
                    #endregion
                    break;

                case STEP_TYPE.PATTERN:
                    #region Pattern
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = true;
                    cb_Step_Type.BackColor          = Color.LightSteelBlue;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled            = false;
                    nud_Work_CV.Enabled             = false;
                    nud_Work_CP.Enabled             = false;
                    nud_Work_CR.Enabled             = false;
                    nud_Work_CC.Enabled             = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled          = false;
                    lb_T_Work_CV.Enabled            = false;
                    lb_T_Work_CP.Enabled            = false;
                    lb_T_Work_CR.Enabled            = false;
                    lb_T_Work_CC.Enabled            = false;

                    // ACIA
                    lb_T_MBT_Start_Freq.Enabled     = false;
                    lb_T_MBT_End_Freq.Enabled       = false;
                    lb_T_MBT_Range.Enabled          = false;
                    lb_T_MBT_Density.Enabled        = false;
                    lb_T_MBT_Delay.Enabled          = false;
                    lb_T_MBT_SkipCycle.Enabled      = false;

                    lb_T_MxZ_Start_Delay.Enabled    = false;
                    lb_T_MxZ_Current.Enabled        = false;
                    lb_T_MxZ_Density.Enabled        = false;
                    lb_T_MxZ_Delay.Enabled          = false;
                    lb_T_MxZ_Range.Enabled          = false;
                    lb_T_MxZ_Single.Enabled         = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = true;
                    lb_Work_Pattern.Enabled         = true;
                    lb_Work_Pattern.BackColor       = Color.LightSteelBlue; // .White;
                    bt_Pattern_Load.Enabled         = true;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = false;

                    rdb_MBT.Enabled                 = false;
                    nud_MBT_Start_Freq.Enabled      = false;
                    nud_MBT_End_Freq.Enabled        = false;
                    cb_MBT_Range.Enabled            = false;
                    cb_MBT_Density.Enabled          = false;
                    cb_MBT_Delay.Enabled            = false;
                    cb_MBT_Skip_Cycle.Enabled       = false;

                    rdb_MxZ.Enabled                 = false;
                    nud_MxZ_Start_Delay.Enabled     = false;
                    cb_MxZ_Current.Enabled          = false;
                    cb_MxZ_Density.Enabled          = false;
                    cb_MxZ_Delay.Enabled            = false;
                    cb_MxZ_Range_Freq.Enabled       = false;
                    cb_MxZ_Single_Freq.Enabled      = false;

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled            = true;
                    chb_Cut_Curr.Enabled            = false;
                    chb_Cut_Time.Enabled            = false;
                    chb_Cut_Capacity.Enabled        = false;
                    chb_Cut_SOC_DOD.Enabled         = false;
                    chb_Cut_Watt.Enabled            = false;
                    chb_Cut_Power.Enabled           = false;
                    chb_Cut_CV_Time.Enabled         = false;
                    //-

                    //+ Value
                    if (chb_Cut_Volt.Checked)
                    {
                        nud_Cut_Volt_Upper.Enabled  = true;
                        nud_Cut_Volt_Lower.Enabled  = true;
                    }
                    else
                    {
                        nud_Cut_Volt_Upper.Enabled  = false;
                        nud_Cut_Volt_Lower.Enabled  = false;
                    }
                    nud_Cut_Volt_Upper.BackColor    = Color.LightSteelBlue;
                    nud_Cut_Volt_Lower.BackColor    = Color.LightSteelBlue;
                    nud_Cut_Curr.Enabled            = false;
                    nud_Cut_Time_Hour.Enabled       = false;
                    nud_Cut_Time_Min.Enabled        = false;
                    nud_Cut_Time_Sec.Enabled        = false;
                    nud_Cut_Capacity.Enabled        = false;
                    cb_Cut_SOC_DOD_Step.Enabled     = false;
                    nud_Cut_SOC_DOD_Per.Enabled     = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled       = false;
                    cb_Move_Step_Curr.Enabled       = false;
                    cb_Move_Step_Time.Enabled       = false;
                    cb_Move_Step_Capa.Enabled       = false;
                    cb_Move_Step_SOC_DOD.Enabled    = false;
                    cb_Move_Step_Watt.Enabled       = false;
                    cb_Move_Step_Power.Enabled      = false;
                    cb_Move_Step_CV_Time.Enabled    = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = true;
                    chb_Chamber_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = true;
                    chb_Chiller_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = false;
                    chb_Logging_Time.Enabled        = false;
                    chb_Logging_Time_Volt.Enabled   = false;
                    chb_Logging_Time_Curr.Enabled   = false;
                    chb_Logging_Time_Temp.Enabled   = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = false;
                    nud_Logging_Time.Enabled        = false;
                    nud_Logging_Time_Volt.Enabled   = false;
                    nud_Logging_Time_Curr.Enabled   = false;
                    nud_Logging_Time_Temp.Enabled   = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    chb_CAN_Use.Checked             = false;
                    chb_CAN_Use.Text                = "적용된 CAN 설정이 없습니다.";
                    chb_AUX_Use.Checked             = false;
                    chb_AUX_Use.Text                = "적용된 AUX 설정이 없습니다.";
                    bt_Ext_CAN.Enabled              = false;
                    bt_Ext_AUX.Enabled              = false;
                    //-
                    lb_Work_Pattern.Enabled = true;
                    lb_Work_Pattern.BackColor = Color.LightSteelBlue; // .White;

                    bt_Pattern_Load.Enabled = true;
                    //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가 및 수정
                    chb_Cut_Volt.Enabled = true;

                    nud_Cut_Volt_Upper.Enabled = true;
                    nud_Cut_Volt_Lower.Enabled = true;
                    //-

                    chb_Logging_Time.Enabled = true;
                    nud_Logging_Time.Enabled = true;

                    chb_Logging_Time_Volt.Enabled = true;
                    nud_Logging_Time_Volt.Enabled = true;

                    chb_Logging_Time_Curr.Enabled = true;
                    nud_Logging_Time_Curr.Enabled = true;

                    chb_Logging_Time_Temp.Enabled = true;
                    nud_Logging_Time_Temp.Enabled = true;
                    #endregion
                    break;

                case STEP_TYPE.OCV:
                    #region OCV
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = true;
                    cb_Step_Type.BackColor          = Color.LightSteelBlue;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled            = false;
                    nud_Work_CV.Enabled             = false;
                    nud_Work_CP.Enabled             = false;
                    nud_Work_CR.Enabled             = false;
                    nud_Work_CC.Enabled             = false;
                    bt_Pattern_Load.Enabled         = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled          = false;
                    lb_T_Work_CV.Enabled            = false;
                    lb_T_Work_CP.Enabled            = false;
                    lb_T_Work_CR.Enabled            = false;
                    lb_T_Work_CC.Enabled            = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = false;

                    rdb_MBT.Enabled                 = false;
                    nud_MBT_Start_Freq.Enabled      = false;
                    nud_MBT_End_Freq.Enabled        = false;
                    cb_MBT_Range.Enabled            = false;
                    cb_MBT_Density.Enabled          = false;
                    cb_MBT_Delay.Enabled            = false;
                    cb_MBT_Skip_Cycle.Enabled       = false;

                    rdb_MxZ.Enabled                 = false;
                    nud_MxZ_Start_Delay.Enabled     = false;
                    cb_MxZ_Current.Enabled          = false;
                    cb_MxZ_Density.Enabled          = false;
                    cb_MxZ_Delay.Enabled            = false;
                    cb_MxZ_Range_Freq.Enabled       = false;
                    cb_MxZ_Single_Freq.Enabled      = false;

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled            = false;
                    chb_Cut_Curr.Enabled            = false;
                    chb_Cut_Time.Enabled            = true;
                    chb_Cut_Capacity.Enabled        = false;
                    chb_Cut_SOC_DOD.Enabled         = false;
                    chb_Cut_Watt.Enabled            = false;
                    chb_Cut_Power.Enabled           = false;
                    chb_Cut_CV_Time.Enabled         = false;
                    //-

                    //+ Value
                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = false;
                    nud_Cut_Curr.Enabled            = false;
                    nud_Cut_Time_Hour.Enabled       = true;
                    nud_Cut_Time_Min.Enabled        = true;
                    nud_Cut_Time_Sec.Enabled        = true;
                    nud_Cut_Time_Hour.BackColor     = Color.LightSteelBlue;
                    nud_Cut_Time_Min.BackColor      = Color.LightSteelBlue;
                    nud_Cut_Time_Sec.BackColor      = Color.LightSteelBlue;
                    nud_Cut_Capacity.Enabled        = false;
                    cb_Cut_SOC_DOD_Step.Enabled     = false;
                    nud_Cut_SOC_DOD_Per.Enabled     = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled       = false;
                    cb_Move_Step_Curr.Enabled       = false;
                    cb_Move_Step_Time.Enabled       = false;
                    cb_Move_Step_Capa.Enabled       = false;
                    cb_Move_Step_SOC_DOD.Enabled    = false;
                    cb_Move_Step_Watt.Enabled       = false;
                    cb_Move_Step_Power.Enabled      = false;
                    cb_Move_Step_CV_Time.Enabled    = false;
                    //-
                    //-

                                        //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = true;
                    chb_Chamber_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = true;
                    chb_Chiller_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = false;
                    chb_Logging_Time.Enabled        = false;
                    chb_Logging_Time_Volt.Enabled   = false;
                    chb_Logging_Time_Curr.Enabled   = false;
                    chb_Logging_Time_Temp.Enabled   = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = false;
                    nud_Logging_Time.Enabled        = true;
                    nud_Logging_Time_Volt.Enabled   = false;
                    nud_Logging_Time_Curr.Enabled   = false;
                    nud_Logging_Time_Temp.Enabled   = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    bt_Ext_CAN.Enabled = true;
                    bt_Ext_AUX.Enabled = true;
                    //-
                    //-
                    #endregion
                    break;

                case STEP_TYPE.REST:
                    #region Rest
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = true;
                    cb_Step_Type.BackColor          = Color.LightSteelBlue;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled            = false;
                    nud_Work_CV.Enabled             = false;
                    nud_Work_CP.Enabled             = false;
                    nud_Work_CR.Enabled             = false;
                    nud_Work_CC.Enabled             = false;
                    bt_Pattern_Load.Enabled         = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled          = false;
                    lb_T_Work_CV.Enabled            = false;
                    lb_T_Work_CP.Enabled            = false;
                    lb_T_Work_CR.Enabled            = false;
                    lb_T_Work_CC.Enabled            = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = false;

                    rdb_MBT.Enabled                 = false;
                    nud_MBT_Start_Freq.Enabled      = false;
                    nud_MBT_End_Freq.Enabled        = false;
                    cb_MBT_Range.Enabled            = false;
                    cb_MBT_Density.Enabled          = false;
                    cb_MBT_Delay.Enabled            = false;
                    cb_MBT_Skip_Cycle.Enabled       = false;

                    rdb_MxZ.Enabled                 = false;
                    nud_MxZ_Start_Delay.Enabled     = false;
                    cb_MxZ_Current.Enabled          = false;
                    cb_MxZ_Density.Enabled          = false;
                    cb_MxZ_Delay.Enabled            = false;
                    cb_MxZ_Range_Freq.Enabled       = false;
                    cb_MxZ_Single_Freq.Enabled      = false;

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled            = false;
                    chb_Cut_Curr.Enabled            = false;
                    chb_Cut_Time.Enabled            = true;
                    chb_Cut_Capacity.Enabled        = false;
                    chb_Cut_SOC_DOD.Enabled         = false;
                    chb_Cut_Watt.Enabled            = false;
                    chb_Cut_Power.Enabled           = false;
                    chb_Cut_CV_Time.Enabled         = false;
                    //-

                    //+ Value
                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = false;
                    nud_Cut_Curr.Enabled            = false;
                    nud_Cut_Time_Hour.Enabled       = true;
                    nud_Cut_Time_Min.Enabled        = true;
                    nud_Cut_Time_Sec.Enabled        = true;
                    nud_Cut_Time_Hour.BackColor     = Color.LightSteelBlue;
                    nud_Cut_Time_Min.BackColor      = Color.LightSteelBlue;
                    nud_Cut_Time_Sec.BackColor      = Color.LightSteelBlue;
                    nud_Cut_Capacity.Enabled        = false;
                    cb_Cut_SOC_DOD_Step.Enabled     = false;
                    nud_Cut_SOC_DOD_Per.Enabled     = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled       = false;
                    cb_Move_Step_Curr.Enabled       = false;
                    cb_Move_Step_Time.Enabled       = false;
                    cb_Move_Step_Capa.Enabled       = false;
                    cb_Move_Step_SOC_DOD.Enabled    = false;
                    cb_Move_Step_Watt.Enabled       = false;
                    cb_Move_Step_Power.Enabled      = false;
                    cb_Move_Step_CV_Time.Enabled    = false;
                    //-
                    //-

                                        //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = true;
                    chb_Chamber_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = true;
                    chb_Chiller_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = false;
                    chb_Logging_Time.Enabled        = false;
                    chb_Logging_Time_Volt.Enabled   = false;
                    chb_Logging_Time_Curr.Enabled   = false;
                    chb_Logging_Time_Temp.Enabled   = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = false;
                    nud_Logging_Time.Enabled        = true;
                    nud_Logging_Time_Volt.Enabled   = false;
                    nud_Logging_Time_Curr.Enabled   = false;
                    nud_Logging_Time_Temp.Enabled   = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    bt_Ext_CAN.Enabled              = true;
                    bt_Ext_AUX.Enabled              = true;
                    //-
                    #endregion
                    break;

                case STEP_TYPE.ACIA:
                    #region ACIA
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled = true;
                    cb_Step_Type.BackColor = Color.LightSteelBlue;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled            = false;
                    nud_Work_CV.Enabled             = false;
                    nud_Work_CP.Enabled             = false;
                    nud_Work_CR.Enabled             = false;
                    nud_Work_CC.Enabled             = false;
                    bt_Pattern_Load.Enabled         = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled          = false;
                    lb_T_Work_CV.Enabled            = false;
                    lb_T_Work_CP.Enabled            = false;
                    lb_T_Work_CR.Enabled            = false;
                    lb_T_Work_CC.Enabled            = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = true;
                    rdb_MBT.Enabled                 = true;
                    rdb_MxZ.Enabled                 = true;

                    if (rdb_MBT.Checked)
                    {
                        nud_MBT_Start_Freq.Enabled  = true;
                        nud_MBT_End_Freq.Enabled    = true;
                        cb_MBT_Range.Enabled        = true;
                        cb_MBT_Density.Enabled      = true;
                        cb_MBT_Delay.Enabled        = true;
                        cb_MBT_Skip_Cycle.Enabled   = true;

                        nud_MBT_Start_Freq.BackColor = Color.LightSteelBlue;
                        nud_MBT_End_Freq.BackColor  = Color.LightSteelBlue;
                        cb_MBT_Range.BackColor      = Color.LightSteelBlue;
                        cb_MBT_Density.BackColor    = Color.LightSteelBlue;
                        cb_MBT_Delay.BackColor      = Color.LightSteelBlue;
                        cb_MBT_Skip_Cycle.BackColor = Color.LightSteelBlue;
                    }
                    else
                    {
                        nud_MxZ_Start_Delay.Enabled = true;
                        cb_MxZ_Current.Enabled      = true;
                        cb_MxZ_Density.Enabled      = true;
                        cb_MxZ_Delay.Enabled        = true;
                        cb_MxZ_Range_Freq.Enabled   = true;

                        nud_MxZ_Start_Delay.BackColor = Color.LightSteelBlue;
                        cb_MxZ_Current.BackColor    = Color.LightSteelBlue;
                        cb_MxZ_Density.BackColor    = Color.LightSteelBlue;
                        cb_MxZ_Delay.BackColor      = Color.LightSteelBlue;
                        cb_MxZ_Range_Freq.BackColor = Color.LightSteelBlue;

                        cb_MxZ_Single_Freq.Enabled  = false;
                    }

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled            = false;
                    chb_Cut_Curr.Enabled            = false;
                    chb_Cut_Time.Enabled            = false;
                    chb_Cut_Capacity.Enabled        = false;
                    chb_Cut_SOC_DOD.Enabled         = false;
                    chb_Cut_Watt.Enabled            = false;
                    chb_Cut_Power.Enabled           = false;
                    chb_Cut_CV_Time.Enabled         = false;
                    //-

                    //+ Value
                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = false;
                    nud_Cut_Curr.Enabled            = false;
                    nud_Cut_Time_Hour.Enabled       = false;
                    nud_Cut_Time_Min.Enabled        = false;
                    nud_Cut_Time_Sec.Enabled        = false;
                    nud_Cut_Capacity.Enabled        = false;
                    cb_Cut_SOC_DOD_Step.Enabled     = false;
                    nud_Cut_SOC_DOD_Per.Enabled     = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled       = false;
                    cb_Move_Step_Curr.Enabled       = false;
                    cb_Move_Step_Time.Enabled       = false;
                    cb_Move_Step_Capa.Enabled       = false;
                    cb_Move_Step_SOC_DOD.Enabled    = false;
                    cb_Move_Step_Watt.Enabled       = false;
                    cb_Move_Step_Power.Enabled      = false;
                    cb_Move_Step_CV_Time.Enabled    = false;
                    //-
                    //-

                                        //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = true;
                    chb_Chamber_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = true;
                    chb_Chiller_Use.BackColor       = Color.LightSteelBlue;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = false;
                    chb_Logging_Time.Enabled        = false;
                    chb_Logging_Time_Volt.Enabled   = false;
                    chb_Logging_Time_Curr.Enabled   = false;
                    chb_Logging_Time_Temp.Enabled   = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = false;
                    nud_Logging_Time.Enabled        = false;
                    nud_Logging_Time_Volt.Enabled   = false;
                    nud_Logging_Time_Curr.Enabled   = false;
                    nud_Logging_Time_Temp.Enabled   = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    chb_CAN_Use.Checked             = false;
                    chb_CAN_Use.Text                = "적용된 CAN 설정이 없습니다.";
                    chb_AUX_Use.Checked             = false;
                    chb_AUX_Use.Text                = "적용된 AUX 설정이 없습니다.";
                    bt_Ext_CAN.Enabled              = false;
                    bt_Ext_AUX.Enabled              = false;
                    //-
                    #endregion
                    break;

                case STEP_TYPE.INSULATE:
                    #region INSULATE
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = true;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled            = false;
                    nud_Work_CV.Enabled             = false;
                    nud_Work_CP.Enabled             = false;
                    nud_Work_CR.Enabled             = false;
                    nud_Work_CC.Enabled             = false;
                    bt_Pattern_Load.Enabled         = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled          = false;
                    lb_T_Work_CV.Enabled            = false;
                    lb_T_Work_CP.Enabled            = false;
                    lb_T_Work_CR.Enabled            = false;
                    lb_T_Work_CC.Enabled            = false;

                    // ACIA
                    lb_T_MBT_Start_Freq.Enabled     = false;
                    lb_T_MBT_End_Freq.Enabled       = false;
                    lb_T_MBT_Range.Enabled          = false;
                    lb_T_MBT_Density.Enabled        = false;
                    lb_T_MBT_Delay.Enabled          = false;
                    lb_T_MBT_SkipCycle.Enabled      = false;

                    lb_T_MxZ_Start_Delay.Enabled    = false;
                    lb_T_MxZ_Current.Enabled        = false;
                    lb_T_MxZ_Density.Enabled        = false;
                    lb_T_MxZ_Delay.Enabled          = false;
                    lb_T_MxZ_Range.Enabled          = false;
                    lb_T_MxZ_Single.Enabled         = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = false;

                    rdb_MBT.Enabled                 = false;
                    nud_MBT_Start_Freq.Enabled      = false;
                    nud_MBT_End_Freq.Enabled        = false;
                    cb_MBT_Range.Enabled            = false;
                    cb_MBT_Density.Enabled          = false;
                    cb_MBT_Delay.Enabled            = false;
                    cb_MBT_Skip_Cycle.Enabled       = false;

                    rdb_MxZ.Enabled                 = false;
                    nud_MxZ_Start_Delay.Enabled     = false;
                    cb_MxZ_Current.Enabled          = false;
                    cb_MxZ_Density.Enabled          = false;
                    cb_MxZ_Delay.Enabled            = false;
                    cb_MxZ_Range_Freq.Enabled       = false;
                    cb_MxZ_Single_Freq.Enabled      = false;

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled            = false;
                    chb_Cut_Curr.Enabled            = false;
                    chb_Cut_Time.Enabled            = false;
                    chb_Cut_Capacity.Enabled        = false;
                    chb_Cut_SOC_DOD.Enabled         = false;
                    chb_Cut_Watt.Enabled            = false;
                    chb_Cut_Power.Enabled           = false;
                    chb_Cut_CV_Time.Enabled         = false;
                    //-

                    //+ Value
                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = false;
                    nud_Cut_Curr.Enabled            = false;
                    nud_Cut_Time_Hour.Enabled       = false;
                    nud_Cut_Time_Min.Enabled        = false;
                    nud_Cut_Time_Sec.Enabled        = false;
                    nud_Cut_Capacity.Enabled        = false;
                    cb_Cut_SOC_DOD_Step.Enabled     = false;
                    nud_Cut_SOC_DOD_Per.Enabled     = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled       = false;
                    cb_Move_Step_Curr.Enabled       = false;
                    cb_Move_Step_Time.Enabled       = false;
                    cb_Move_Step_Capa.Enabled       = false;
                    cb_Move_Step_SOC_DOD.Enabled    = false;
                    cb_Move_Step_Watt.Enabled       = false;
                    cb_Move_Step_Power.Enabled      = false;
                    cb_Move_Step_CV_Time.Enabled    = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = false;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = false;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = false;
                    chb_Logging_Time.Enabled        = false;
                    chb_Logging_Time_Volt.Enabled   = false;
                    chb_Logging_Time_Curr.Enabled   = false;
                    chb_Logging_Time_Temp.Enabled   = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = false;
                    nud_Logging_Time.Enabled        = false;
                    nud_Logging_Time_Volt.Enabled   = false;
                    nud_Logging_Time_Curr.Enabled   = false;
                    nud_Logging_Time_Temp.Enabled   = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    chb_CAN_Use.Checked             = false;
                    chb_CAN_Use.Text                = "적용된 CAN 설정이 없습니다.";
                    chb_AUX_Use.Checked             = false;
                    chb_AUX_Use.Text                = "적용된 AUX 설정이 없습니다.";
                    bt_Ext_CAN.Enabled              = false;
                    bt_Ext_AUX.Enabled              = false;
                    //-
                    #endregion
                    break;

                case STEP_TYPE.CYCLE_END:
                    #region Cycle End
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = true;
                    cb_Step_Type.BackColor          = Color.LightSteelBlue;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled            = false;
                    nud_Work_CV.Enabled             = false;
                    nud_Work_CP.Enabled             = false;
                    nud_Work_CR.Enabled             = false;
                    nud_Work_CC.Enabled             = false;
                    bt_Pattern_Load.Enabled         = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled          = false;
                    lb_T_Work_CV.Enabled            = false;
                    lb_T_Work_CP.Enabled            = false;
                    lb_T_Work_CR.Enabled            = false;
                    lb_T_Work_CC.Enabled            = false;

                    // ACIA
                    lb_T_MBT_Start_Freq.Enabled     = false;
                    lb_T_MBT_End_Freq.Enabled       = false;
                    lb_T_MBT_Range.Enabled          = false;
                    lb_T_MBT_Density.Enabled        = false;
                    lb_T_MBT_Delay.Enabled          = false;
                    lb_T_MBT_SkipCycle.Enabled      = false;

                    lb_T_MxZ_Start_Delay.Enabled    = false;
                    lb_T_MxZ_Current.Enabled        = false;
                    lb_T_MxZ_Density.Enabled        = false;
                    lb_T_MxZ_Delay.Enabled          = false;
                    lb_T_MxZ_Range.Enabled          = false;
                    lb_T_MxZ_Single.Enabled         = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = false;

                    rdb_MBT.Enabled                 = false;
                    nud_MBT_Start_Freq.Enabled      = false;
                    nud_MBT_End_Freq.Enabled        = false;
                    cb_MBT_Range.Enabled            = false;
                    cb_MBT_Density.Enabled          = false;
                    cb_MBT_Delay.Enabled            = false;
                    cb_MBT_Skip_Cycle.Enabled       = false;

                    rdb_MxZ.Enabled                 = false;
                    nud_MxZ_Start_Delay.Enabled     = false;
                    cb_MxZ_Current.Enabled          = false;
                    cb_MxZ_Density.Enabled          = false;
                    cb_MxZ_Delay.Enabled            = false;
                    cb_MxZ_Range_Freq.Enabled       = false;
                    cb_MxZ_Single_Freq.Enabled      = false;

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled            = false;
                    chb_Cut_Curr.Enabled            = false;
                    chb_Cut_Time.Enabled            = false;
                    chb_Cut_Capacity.Enabled        = false;
                    chb_Cut_SOC_DOD.Enabled         = false;
                    chb_Cut_Watt.Enabled            = false;
                    chb_Cut_Power.Enabled           = false;
                    chb_Cut_CV_Time.Enabled         = false;
                    //-

                    //+ Value
                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = false;
                    nud_Cut_Curr.Enabled            = false;
                    nud_Cut_Time_Hour.Enabled       = false;
                    nud_Cut_Time_Min.Enabled        = false;
                    nud_Cut_Time_Sec.Enabled        = false;
                    nud_Cut_Capacity.Enabled        = false;
                    cb_Cut_SOC_DOD_Step.Enabled     = false;
                    nud_Cut_SOC_DOD_Per.Enabled     = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled       = false;
                    cb_Move_Step_Curr.Enabled       = false;
                    cb_Move_Step_Time.Enabled       = false;
                    cb_Move_Step_Capa.Enabled       = false;
                    cb_Move_Step_SOC_DOD.Enabled    = false;
                    cb_Move_Step_Watt.Enabled       = false;
                    cb_Move_Step_Power.Enabled      = false;
                    cb_Move_Step_CV_Time.Enabled    = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = false;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = false;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = true;
                    chb_Logging_Time.Enabled        = false;
                    chb_Logging_Time_Volt.Enabled   = false;
                    chb_Logging_Time_Curr.Enabled   = false;
                    chb_Logging_Time_Temp.Enabled   = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = true;
                    nud_Cycle_Cnt.BackColor         = Color.LightSteelBlue;
                    nud_Logging_Time.Enabled        = false;
                    nud_Logging_Time_Volt.Enabled   = false;
                    nud_Logging_Time_Curr.Enabled   = false;
                    nud_Logging_Time_Temp.Enabled   = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    chb_CAN_Use.Checked             = false;
                    chb_CAN_Use.Text                = "적용된 CAN 설정이 없습니다.";
                    chb_AUX_Use.Checked             = false;
                    chb_AUX_Use.Text                = "적용된 AUX 설정이 없습니다.";
                    bt_Ext_CAN.Enabled              = false;
                    bt_Ext_AUX.Enabled              = false;
                    //-
                    #endregion
                    break;
                
                case STEP_TYPE.WORK_END:
                    #region Work End
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = false;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled            = false;
                    nud_Work_CV.Enabled             = false;
                    nud_Work_CP.Enabled             = false;
                    nud_Work_CR.Enabled             = false;
                    nud_Work_CC.Enabled             = false;
                    bt_Pattern_Load.Enabled         = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled          = false;
                    lb_T_Work_CV.Enabled            = false;
                    lb_T_Work_CP.Enabled            = false;
                    lb_T_Work_CR.Enabled            = false;
                    lb_T_Work_CC.Enabled            = false;

                    // ACIA
                    lb_T_MBT_Start_Freq.Enabled     = false;
                    lb_T_MBT_End_Freq.Enabled       = false;
                    lb_T_MBT_Range.Enabled          = false;
                    lb_T_MBT_Density.Enabled        = false;
                    lb_T_MBT_Delay.Enabled          = false;
                    lb_T_MBT_SkipCycle.Enabled      = false;

                    lb_T_MxZ_Start_Delay.Enabled    = false;
                    lb_T_MxZ_Current.Enabled        = false;
                    lb_T_MxZ_Density.Enabled        = false;
                    lb_T_MxZ_Delay.Enabled          = false;
                    lb_T_MxZ_Range.Enabled          = false;
                    lb_T_MxZ_Single.Enabled         = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = false;

                    rdb_MBT.Enabled                 = false;
                    nud_MBT_Start_Freq.Enabled      = false;
                    nud_MBT_End_Freq.Enabled        = false;
                    cb_MBT_Range.Enabled            = false;
                    cb_MBT_Density.Enabled          = false;
                    cb_MBT_Delay.Enabled            = false;
                    cb_MBT_Skip_Cycle.Enabled       = false;

                    rdb_MxZ.Enabled                 = false;
                    nud_MxZ_Start_Delay.Enabled     = false;
                    cb_MxZ_Current.Enabled          = false;
                    cb_MxZ_Density.Enabled          = false;
                    cb_MxZ_Delay.Enabled            = false;
                    cb_MxZ_Range_Freq.Enabled       = false;
                    cb_MxZ_Single_Freq.Enabled      = false;

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled            = false;
                    chb_Cut_Curr.Enabled            = false;
                    chb_Cut_Time.Enabled            = false;
                    chb_Cut_Capacity.Enabled        = false;
                    chb_Cut_SOC_DOD.Enabled         = false;
                    chb_Cut_Watt.Enabled            = false;
                    chb_Cut_Power.Enabled           = false;
                    chb_Cut_CV_Time.Enabled         = false;
                    //-

                    //+ Value
                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = false;
                    nud_Cut_Curr.Enabled            = false;
                    nud_Cut_Time_Hour.Enabled       = false;
                    nud_Cut_Time_Min.Enabled        = false;
                    nud_Cut_Time_Sec.Enabled        = false;
                    nud_Cut_Capacity.Enabled        = false;
                    cb_Cut_SOC_DOD_Step.Enabled     = false;
                    nud_Cut_SOC_DOD_Per.Enabled     = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled       = false;
                    cb_Move_Step_Curr.Enabled       = false;
                    cb_Move_Step_Time.Enabled       = false;
                    cb_Move_Step_Capa.Enabled       = false;
                    cb_Move_Step_SOC_DOD.Enabled    = false;
                    cb_Move_Step_Watt.Enabled       = false;
                    cb_Move_Step_Power.Enabled      = false;
                    cb_Move_Step_CV_Time.Enabled    = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = false;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = false;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = false;
                    chb_Logging_Time.Enabled        = false;
                    chb_Logging_Time_Volt.Enabled   = false;
                    chb_Logging_Time_Curr.Enabled   = false;
                    chb_Logging_Time_Temp.Enabled   = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = false;
                    nud_Logging_Time.Enabled        = false;
                    nud_Logging_Time_Volt.Enabled   = false;
                    nud_Logging_Time_Curr.Enabled   = false;
                    nud_Logging_Time_Temp.Enabled   = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    chb_CAN_Use.Checked             = false;
                    chb_CAN_Use.Text                = "적용된 CAN 설정이 없습니다.";
                    chb_AUX_Use.Checked             = false;
                    chb_AUX_Use.Text                = "적용된 AUX 설정이 없습니다.";
                    bt_Ext_CAN.Enabled              = false;
                    bt_Ext_AUX.Enabled              = false;
                    //-
                    #endregion
                    break;

                case STEP_TYPE.NONE:
                    #region None
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled                = true;
                    cb_Step_Type.BackColor              = Color.LightSteelBlue;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled                = false;
                    nud_Work_CV.Enabled                 = false;
                    nud_Work_CP.Enabled                 = false;
                    nud_Work_CR.Enabled                 = false;
                    nud_Work_CC.Enabled                 = false;
                    bt_Pattern_Load.Enabled             = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled              = false;
                    lb_T_Work_CV.Enabled                = false;
                    lb_T_Work_CP.Enabled                = false;
                    lb_T_Work_CR.Enabled                = false;
                    lb_T_Work_CC.Enabled                = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled           = false;
                    lb_Work_Pattern.Enabled             = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled                = false;

                    rdb_MBT.Enabled                     = false;
                    nud_MBT_Start_Freq.Enabled          = false;
                    nud_MBT_End_Freq.Enabled            = false;
                    cb_MBT_Range.Enabled                = false;
                    cb_MBT_Density.Enabled              = false;
                    cb_MBT_Delay.Enabled                = false;
                    cb_MBT_Skip_Cycle.Enabled           = false;

                    rdb_MxZ.Enabled                     = false;
                    nud_MxZ_Start_Delay.Enabled         = false;
                    cb_MxZ_Current.Enabled              = false;
                    cb_MxZ_Density.Enabled              = false;
                    cb_MxZ_Delay.Enabled                = false;
                    cb_MxZ_Range_Freq.Enabled           = false;
                    cb_MxZ_Single_Freq.Enabled          = false;

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled                = false;
                    chb_Cut_Curr.Enabled                = false;
                    chb_Cut_Time.Enabled                = false;
                    chb_Cut_Capacity.Enabled            = false;
                    chb_Cut_SOC_DOD.Enabled             = false;
                    chb_Cut_Watt.Enabled                = false;
                    chb_Cut_Power.Enabled               = false;
                    chb_Cut_CV_Time.Enabled             = false;
                    //-

                    //+ Value
                    nud_Cut_Volt_Upper.Enabled          = false;
                    nud_Cut_Volt_Lower.Enabled          = false;
                    nud_Cut_Curr.Enabled                = false;
                    nud_Cut_Time_Hour.Enabled           = false;
                    nud_Cut_Time_Min.Enabled            = false;
                    nud_Cut_Time_Sec.Enabled            = false;
                    nud_Cut_Capacity.Enabled            = false;
                    cb_Cut_SOC_DOD_Step.Enabled         = false;
                    nud_Cut_SOC_DOD_Per.Enabled         = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled           = false;
                    cb_Move_Step_Curr.Enabled           = false;
                    cb_Move_Step_Time.Enabled           = false;
                    cb_Move_Step_Capa.Enabled           = false;
                    cb_Move_Step_SOC_DOD.Enabled        = false;
                    cb_Move_Step_Watt.Enabled           = false;
                    cb_Move_Step_Power.Enabled          = false;
                    cb_Move_Step_CV_Time.Enabled        = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled             = false;
                    nud_Chamber_Temp.Enabled            = false;
                    //nud_Chamber_Time.Enabled            = false;
                    chb_Chamber_Work.Enabled            = false;

                    chb_Chiller_Use.Enabled             = false;
                    nud_Chiller_Temp.Enabled            = false;
                    nud_Chiller_LPM.Enabled             = false;
                    //nud_Chiller_Time.Enabled            = false;
                    chb_Chiller_Work.Enabled            = false;
                    //nud_Chiller_Range.Enabled           = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled               = false;
                    chb_Logging_Time.Enabled            = false;
                    chb_Logging_Time_Volt.Enabled       = false;
                    chb_Logging_Time_Curr.Enabled       = false;
                    chb_Logging_Time_Temp.Enabled       = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled               = false;
                    nud_Logging_Time.Enabled            = false;
                    nud_Logging_Time_Volt.Enabled       = false;
                    nud_Logging_Time_Curr.Enabled       = false;
                    nud_Logging_Time_Temp.Enabled       = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // Step Safety
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 5. AUX 및 CAN 사용 설정
                    chb_CAN_Use.Checked                 = false;
                    chb_CAN_Use.Text                    = "적용된 CAN 설정이 없습니다.";
                    chb_AUX_Use.Checked                 = false;
                    chb_AUX_Use.Text                    = "적용된 AUX 설정이 없습니다.";
                    bt_Ext_CAN.Enabled                  = false;
                    bt_Ext_AUX.Enabled                  = false;
                    //-

                    Initialize_Edit();

                    cb_Step_Type.Enabled = true;
                    cb_Step_Type.BackColor = Color.LightSteelBlue;
                    #endregion
                    break;

                default:
                    #region Default
                    //+ 1. 시험 항목 지정
                    cb_Step_Type.Enabled            = false;
                    //-

                    //+ 2. 시험 모드/조건 설정
                    //충방전 시험 조건 설정
                    cb_Step_Mode.Enabled            = false;
                    nud_Work_CV.Enabled             = false;
                    nud_Work_CP.Enabled             = false;
                    nud_Work_CR.Enabled             = false;
                    nud_Work_CC.Enabled             = false;
                    bt_Pattern_Load.Enabled         = false;

                    // Cycler
                    lb_T_Work_Mode.Enabled          = false;
                    lb_T_Work_CV.Enabled            = false;
                    lb_T_Work_CP.Enabled            = false;
                    lb_T_Work_CR.Enabled            = false;
                    lb_T_Work_CC.Enabled            = false;

                    // ACIA
                    lb_T_MBT_Start_Freq.Enabled     = false;
                    lb_T_MBT_End_Freq.Enabled       = false;
                    lb_T_MBT_Range.Enabled          = false;
                    lb_T_MBT_Density.Enabled        = false;
                    lb_T_MBT_Delay.Enabled          = false;
                    lb_T_MBT_SkipCycle.Enabled      = false;

                    lb_T_MxZ_Start_Delay.Enabled    = false;
                    lb_T_MxZ_Current.Enabled        = false;
                    lb_T_MxZ_Density.Enabled        = false;
                    lb_T_MxZ_Delay.Enabled          = false;
                    lb_T_MxZ_Range.Enabled          = false;
                    lb_T_MxZ_Single.Enabled         = false;

                    //Pattern
                    lb_T_Work_Pattern.Enabled       = false;
                    lb_Work_Pattern.Enabled         = false;

                    //ACIA 측정 조건 설정
                    chb_ACIA_Use.Enabled            = false;

                    rdb_MBT.Enabled                 = false;
                    nud_MBT_Start_Freq.Enabled      = false;
                    nud_MBT_End_Freq.Enabled        = false;
                    cb_MBT_Range.Enabled            = false;
                    cb_MBT_Density.Enabled          = false;
                    cb_MBT_Delay.Enabled            = false;
                    cb_MBT_Skip_Cycle.Enabled       = false;

                    rdb_MxZ.Enabled                 = false;
                    nud_MxZ_Start_Delay.Enabled     = false;
                    cb_MxZ_Current.Enabled          = false;
                    cb_MxZ_Density.Enabled          = false;
                    cb_MxZ_Delay.Enabled            = false;
                    cb_MxZ_Range_Freq.Enabled       = false;
                    cb_MxZ_Single_Freq.Enabled      = false;

                    //Insulate 측정 조건 설정
                    //-

                    //+ 3. 시험 종료 조건 설정
                    //+ Use Check
                    chb_Cut_Volt.Enabled            = false;
                    chb_Cut_Curr.Enabled            = false;
                    chb_Cut_Time.Enabled            = false;
                    chb_Cut_Capacity.Enabled        = false;
                    chb_Cut_SOC_DOD.Enabled         = false;
                    chb_Cut_Watt.Enabled            = false;
                    chb_Cut_Power.Enabled           = false;
                    chb_Cut_CV_Time.Enabled         = false;
                    //-

                    //+ Value
                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = false;
                    nud_Cut_Curr.Enabled            = false;
                    nud_Cut_Time_Hour.Enabled       = false;
                    nud_Cut_Time_Min.Enabled        = false;
                    nud_Cut_Time_Sec.Enabled        = false;
                    nud_Cut_Capacity.Enabled        = false;
                    cb_Cut_SOC_DOD_Step.Enabled     = false;
                    nud_Cut_SOC_DOD_Per.Enabled     = false;
                    //-

                    //+ Move Step
                    cb_Move_Step_Volt.Enabled       = false;
                    cb_Move_Step_Curr.Enabled       = false;
                    cb_Move_Step_Time.Enabled       = false;
                    cb_Move_Step_Capa.Enabled       = false;
                    cb_Move_Step_SOC_DOD.Enabled    = false;
                    cb_Move_Step_Watt.Enabled       = false;
                    cb_Move_Step_Power.Enabled      = false;
                    cb_Move_Step_CV_Time.Enabled    = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
                    chb_Chamber_Use.Enabled         = false;
                    nud_Chamber_Temp.Enabled        = false;
                    //nud_Chamber_Time.Enabled        = false;
                    chb_Chamber_Work.Enabled        = false;

                    chb_Chiller_Use.Enabled         = false;
                    nud_Chiller_Temp.Enabled        = false;
                    nud_Chiller_LPM.Enabled         = false;
                    //nud_Chiller_Time.Enabled        = false;
                    chb_Chiller_Work.Enabled        = false;
                    //nud_Chiller_Range.Enabled       = false;
                    //-

                    //+ 4. 시험 횟수 및 기록 조건 설정
                    //+ Use Check
                    chb_Cycle_Cnt.Enabled           = false;
                    chb_Logging_Time.Enabled        = false;
                    chb_Logging_Time_Volt.Enabled   = false;
                    chb_Logging_Time_Curr.Enabled   = false;
                    chb_Logging_Time_Temp.Enabled   = false;
                    //-

                    //+ Value
                    nud_Cycle_Cnt.Enabled           = false;
                    nud_Logging_Time.Enabled        = false;
                    nud_Logging_Time_Volt.Enabled   = false;
                    nud_Logging_Time_Curr.Enabled   = false;
                    nud_Logging_Time_Temp.Enabled   = false;
                    //-
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    // 5. Step 안전 조건
                    chb_Step_Safety_Volt.Enabled        = false;
                    nud_Step_Safety_Volt_Upper.Enabled  = false;
                    nud_Step_Safety_Volt_Lower.Enabled  = false;
                    chb_Step_Safety_Curr.Enabled        = false;
                    nud_Step_Safety_Curr_Upper.Enabled  = false;
                    nud_Step_Safety_Curr_Lower.Enabled  = false;
                    chb_Step_Safety_Capa.Enabled        = false;
                    nud_Step_Safety_Capa_Upper.Enabled  = false;
                    nud_Step_Safety_Capa_Lower.Enabled  = false;
                    chb_Step_Safety_Temp.Enabled        = false;
                    nud_Step_Safety_Temp_Upper.Enabled  = false;
                    nud_Step_Safety_Temp_Lower.Enabled  = false;
                    //-

                    //+ 6. AUX 및 CAN 사용 설정
                    chb_CAN_Use.Checked             = false;
                    chb_CAN_Use.Text                = "적용된 CAN 설정이 없습니다.";
                    chb_AUX_Use.Checked             = false;
                    chb_AUX_Use.Text                = "적용된 AUX 설정이 없습니다.";
                    bt_Ext_CAN.Enabled              = false;
                    bt_Ext_AUX.Enabled              = false;
                    //-

                    Initialize_Edit();

                    cb_Step_Type.Enabled = true;
                    cb_Step_Type.BackColor = Color.LightSteelBlue;

                    #endregion
                    break;
            }
        }


        // -----------------------------------------
        // ghbbb2
        //---------
        // STepMode
        // ------------------------------------------
        private void Ctrl_StepDetail_Mode_Enable(int n_Step_Mode)
        {
            nud_Work_CV.Enabled = false;
            nud_Work_CP.Enabled = false;
            nud_Work_CR.Enabled = false;
            nud_Work_CC.Enabled = false;

            lb_T_Work_CV.Enabled = false;
            lb_T_Work_CP.Enabled = false;
            lb_T_Work_CR.Enabled = false;
            lb_T_Work_CC.Enabled = false;

            chb_Cut_Curr.Checked = false;
            nud_Cut_Curr.Enabled = false;

            // Source Set
            chb_Source_Volt_BMS.Enabled     = false;
            chb_Source_Power_BMS.Enabled    = false;
            chb_Source_Current_BMS.Enabled  = false;
            chb_Source_Volt_AUX.Enabled     = false;

            chb_Source_Volt_BMS.BackColor     = Color.White;
            chb_Source_Power_BMS.BackColor    = Color.White;
            chb_Source_Current_BMS.BackColor  = Color.White;
            chb_Source_Volt_AUX.BackColor     = Color.White;

            nud_Work_CV.BackColor = Color.White;
            nud_Work_CP.BackColor = Color.White;
            nud_Work_CR.BackColor = Color.White;
            nud_Work_CC.BackColor = Color.White;

            switch ((STEP_MODE)n_Step_Mode)
            {
                case STEP_MODE.CCCV:
                    nud_Work_CV.Enabled = true;
                    nud_Work_CC.Enabled = true;
                    lb_T_Work_CV.Enabled = true;
                    lb_T_Work_CC.Enabled = true;

                    nud_Work_CP.Value = 0;
                    nud_Work_CR.Value = 0;

                    nud_Work_CV.BackColor = Color.LightSteelBlue;
                    nud_Work_CC.BackColor = Color.LightSteelBlue;

                    chb_Cut_Curr.Checked = true;
                    nud_Cut_Curr.Enabled = true;

                    // Source Set
                    chb_Source_Volt_BMS.Enabled     = true;
                    chb_Source_Current_BMS.Enabled  = true;
                    chb_Source_Volt_AUX.Enabled     = true;

                    chb_Source_Volt_BMS.BackColor     = Color.LightSteelBlue;
                    chb_Source_Current_BMS.BackColor  = Color.LightSteelBlue;
                    chb_Source_Volt_AUX.BackColor     = Color.LightSteelBlue;
                    break;
                case STEP_MODE.CV:
                    nud_Work_CV.Enabled = true;
                    lb_T_Work_CV.Enabled = true;

                    nud_Work_CC.Value = 0;
                    nud_Work_CP.Value = 0;
                    nud_Work_CR.Value = 0;

                    nud_Work_CV.BackColor = Color.LightSteelBlue;

                    chb_Cut_Curr.Checked = true;
                    nud_Cut_Curr.Enabled = true;

                    // Source Set
                    chb_Source_Volt_BMS.Enabled     = true;
                    chb_Source_Volt_AUX.Enabled     = true;

                    chb_Source_Volt_BMS.BackColor     = Color.LightSteelBlue;
                    chb_Source_Volt_AUX.BackColor     = Color.LightSteelBlue;
                    break;
                case STEP_MODE.CP:
                    nud_Work_CP.Enabled = true;
                    lb_T_Work_CP.Enabled = true;

                    nud_Work_CC.Value = 0;
                    nud_Work_CV.Value = 0;
                    nud_Work_CR.Value = 0;

                    nud_Work_CP.BackColor = Color.LightSteelBlue;

                    // Source Set
                    chb_Source_Power_BMS.Enabled        = true;
                    chb_Source_Power_BMS.BackColor      = Color.LightSteelBlue;

                    chb_Source_Current_BMS.Enabled      = true;
                    chb_Source_Current_BMS.BackColor    = Color.LightSteelBlue;
                    break;
                case STEP_MODE.CR:
                    nud_Work_CR.Enabled = true;
                    lb_T_Work_CR.Enabled = true;

                    nud_Work_CC.Value = 0;
                    nud_Work_CP.Value = 0;
                    nud_Work_CV.Value = 0;

                    nud_Work_CR.BackColor = Color.LightSteelBlue;
                    break;
                case STEP_MODE.CC:                  
                    nud_Work_CC.Enabled = true;
                    lb_T_Work_CC.Enabled = true;

                    nud_Work_CV.Value = 0;
                    nud_Work_CP.Value = 0;
                    nud_Work_CR.Value = 0;

                    nud_Work_CC.BackColor = Color.LightSteelBlue;

                    // Source Set
                    chb_Source_Current_BMS.Enabled  = true;
                    chb_Source_Current_BMS.BackColor  = Color.LightSteelBlue;
                    break;

                case STEP_MODE.CPCV:
                    nud_Work_CV.Enabled = true;
                    nud_Work_CP.Enabled = true;

                    lb_T_Work_CV.Enabled = true;
                    lb_T_Work_CP.Enabled = true;

                    nud_Work_CV.Value = 0;
                    nud_Work_CP.Value = 0;

                    nud_Work_CV.BackColor = Color.LightSteelBlue;
                    nud_Work_CP.BackColor = Color.LightSteelBlue;

                    // Source Set
                    chb_Source_Volt_BMS.Enabled     = true;
                    chb_Source_Power_BMS.Enabled    = true;
                    chb_Source_Volt_AUX.Enabled     = true;

                    chb_Source_Volt_BMS.BackColor     = Color.LightSteelBlue;
                    chb_Source_Power_BMS.BackColor    = Color.LightSteelBlue;
                    chb_Source_Volt_AUX.BackColor     = Color.LightSteelBlue;

                    //chb_Source_Current_BMS.Enabled = true;
                    //chb_Source_Current_BMS.BackColor = Color.LightSteelBlue;
                    break;

                default:
                    nud_Work_CV.Value = 0;
                    nud_Work_CP.Value = 0;
                    nud_Work_CC.Value = 0;
                    nud_Work_CR.Value = 0;
                    break;

            }
        }

        // -----------------------------------------
        // ghbbb2
        //---------
        // STepMode
        // ------------------------------------------
        //private void Ctrl_StepDetail_Forbid()
        #region
        //{
        //    //+ 1. 시험 항목 지정
        //    cb_Step_Type.Enabled                = false;
        //    //-

        //    //+ 2. 시험 모드/조건 설정
        //    //충방전 시험 조건 설정
        //    cb_Step_Mode.Enabled                = false;
        //    nud_Work_CV.Enabled                 = false;
        //    nud_Work_CP.Enabled                 = false;
        //    nud_Work_CR.Enabled                 = false;
        //    nud_Work_CC.Enabled                 = false;
        //    bt_Pattern_Load.Enabled             = false;

        //    //ACIA 측정 조건 설정
        //    chb_ACIA_Use.Enabled                = false;
        //    nud_MBT_Start_Freq.Enabled        = false;
        //    nud_MBT_End_Freq.Enabled          = false;
        //    cb_MBT_Range.Enabled                = false;
        //    cb_MBT_Density.Enabled              = false;
        //    cb_MBT_Delay.Enabled                = false;
        //    cb_MBT_SkipCycle.Enabled                = false;

        //    nud_MxZ_Start_Delay.Enabled         = false;
        //    cb_MxZ_Current.Enabled              = false;
        //    cb_MxZ_Density.Enabled              = false;
        //    cb_MxZ_Delay.Enabled                = false;
        //    cb_MxZ_Range_Freq.Enabled         = false;
        //    cb_MxZ_Single_Freq.Enabled        = false;

        //    //Insulate 측정 조건 설정
        //    //-

        //    //+ 3. 시험 종료 조건 설정
        //    //Use Check
        //    chb_Cut_Volt.Enabled                = false;
        //    chb_Cut_Curr.Enabled                = false;
        //    chb_Cut_Time.Enabled                = false;
        //    chb_Cut_Capacity.Enabled            = false;
        //    chb_Cut_SOC_DOD.Enabled             = false;
        //    //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
        //    chb_Cut_Watt.Enabled                = false;
        //    chb_Cut_Power.Enabled               = false;
        //    chb_Cut_CV_Time.Enabled             = false;
        //    //-

        //    //Value
        //    //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가 및 수정
        //    //nud_Cut_Volt.Enabled                = false;
        //    nud_Cut_Volt_Upper.Enabled          = false;
        //    nud_Cut_Volt_Lower.Enabled          = false;
        //    //-
        //    nud_Cut_Curr.Enabled                = false;
        //    nud_Cut_Time_Hour.Enabled           = false;
        //    nud_Cut_Time_Min.Enabled            = false;
        //    nud_Cut_Time_Sec.Enabled            = false;
        //    nud_Cut_Capacity.Enabled            = false;
        //    cb_Cut_SOC_DOD_Step.Enabled         = false;
        //    nud_Cut_SOC_DOD_Per.Enabled         = false;

        //    // Move Step
        //    cb_Move_Step_Volt.Enabled           = false;
        //    cb_Move_Step_Curr.Enabled           = false;
        //    cb_Move_Step_Time.Enabled           = false;
        //    cb_Move_Step_Capa.Enabled           = false;
        //    cb_Move_Step_SOC_DOD.Enabled        = false;
        //    //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
        //    cb_Move_Step_Watt.Enabled           = false;
        //    cb_Move_Step_Power.Enabled          = false;
        //    cb_Move_Step_CV_Time.Enabled        = false;
        //    //-
        //    //-

        //    //+ 4. 시험 횟수 및 기록 조건 설정
        //    //Use Check
        //    chb_Cycle_Cnt.Enabled               = false;
        //    chb_Logging_Time.Enabled            = false;

        //    chb_Logging_Time_Volt.Enabled       = false;
        //    nud_Logging_Time_Volt.Enabled       = false;

        //    chb_Logging_Time_Curr.Enabled       = false;
        //    nud_Logging_Time_Curr.Enabled       = false;

        //    chb_Logging_Time_Temp.Enabled       = false;
        //    nud_Logging_Time_Temp.Enabled       = false;

        //    //Value
        //    nud_Cycle_Cnt.Enabled               = false;
        //    nud_Logging_Time.Enabled            = false;
        //    //-

        //    chb_CAN_Use.Checked = false;
        //    chb_CAN_Use.Text = "적용된 CAN 설정이 없습니다.";

        //    chb_AUX_Use.Checked = false;
        //    chb_AUX_Use.Text = "적용된 AUX 설정이 없습니다.";

        //    //+ Add by LBG - 22.11.29 : CAN, AUX 사용 여부 적용
        //    bt_Ext_CAN.Enabled = false;
        //    bt_Ext_AUX.Enabled = false;
        //    //-
        //}
        #endregion
        private void Ctrl_StepDetail_Forbid()
        {
            //+ 1. 시험 항목 지정
            cb_Step_Type.Enabled = false;
            cb_Step_Type.BackColor = Color.Gainsboro;
            cb_Step_Type.SelectedIndex = -1;
            //-

            //+ 2. 시험 모드/조건 설정
            //충방전 시험 조건 설정
            lb_T_Work_Mode.Enabled = false;
            cb_Step_Mode.Enabled = false;
            cb_Step_Mode.BackColor = Color.Gainsboro;
            cb_Step_Mode.SelectedIndex = -1;

            nud_Work_CV.Enabled = false;
            nud_Work_CP.Enabled = false;
            nud_Work_CR.Enabled = false;
            nud_Work_CC.Enabled = false;
            bt_Pattern_Load.Enabled = false;
            lb_Work_Pattern.Text = "";
            lb_Work_Pattern.BackColor = Color.Gainsboro;

            //ACIA 측정 조건 설정
            chb_ACIA_Use.Enabled = false;
            rdb_MBT.Enabled = false;
            rdb_MxZ.Enabled = false;

            nud_MBT_Start_Freq.Enabled = false;
            nud_MBT_End_Freq.Enabled = false;
            cb_MBT_Range.Enabled = false;
            cb_MBT_Density.Enabled = false;
            cb_MBT_Delay.Enabled = false;
            cb_MBT_Skip_Cycle.Enabled = false;

            nud_MxZ_Start_Delay.Enabled = false;
            cb_MxZ_Current.Enabled = false;
            cb_MxZ_Density.Enabled = false;
            cb_MxZ_Delay.Enabled = false;
            cb_MxZ_Range_Freq.Enabled = false;
            cb_MxZ_Single_Freq.Enabled = false;


            // ghbbb
            lb_T_MBT_Start_Freq.Enabled = false;
            lb_T_MBT_End_Freq.Enabled = false;
            lb_T_MBT_Range.Enabled = false;
            lb_T_MBT_Density.Enabled = false;
            lb_T_MBT_Delay.Enabled = false;
            lb_T_MBT_SkipCycle.Enabled = false;

            lb_T_MxZ_Start_Delay.Enabled = false;
            lb_T_MxZ_Current.Enabled = false;
            lb_T_MxZ_Density.Enabled = false;
            lb_T_MxZ_Delay.Enabled = false;
            lb_T_MxZ_Range.Enabled = false;
            lb_T_MxZ_Single.Enabled = false;

            //Insulate 측정 조건 설정
            //-

            //+ 3. 시험 종료 조건 설정
            //Use Check
            chb_Cut_Volt.Enabled = false;
            chb_Cut_Curr.Enabled = false;
            chb_Cut_Time.Enabled = false;
            chb_Cut_Capacity.Enabled = false;
            chb_Cut_SOC_DOD.Enabled = false;
            //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
            chb_Cut_Watt.Enabled = false;
            chb_Cut_Power.Enabled = false;
            chb_Cut_CV_Time.Enabled = false;
            //-

            //Value
            //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가 및 수정
            //nud_Cut_Volt.Enabled                = false;
            nud_Cut_Volt_Upper.Enabled = false;
            nud_Cut_Volt_Lower.Enabled = false;
            //-
            nud_Cut_Curr.Enabled = false;
            nud_Cut_Time_Hour.Enabled = false;
            nud_Cut_Time_Min.Enabled = false;
            nud_Cut_Time_Sec.Enabled = false;
            nud_Cut_Capacity.Enabled = false;
            cb_Cut_SOC_DOD_Step.Enabled = false;
            nud_Cut_SOC_DOD_Per.Enabled = false;

            // Move Step
            cb_Move_Step_Volt.Enabled = false;
            cb_Move_Step_Curr.Enabled = false;
            cb_Move_Step_Time.Enabled = false;
            cb_Move_Step_Capa.Enabled = false;
            cb_Move_Step_SOC_DOD.Enabled = false;
            //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
            cb_Move_Step_Watt.Enabled = false;
            cb_Move_Step_Power.Enabled = false;
            cb_Move_Step_CV_Time.Enabled = false;
            //-
            //-

            //+ 4. 시험 횟수 및 기록 조건 설정
            //Use Check
            chb_Cycle_Cnt.Enabled = false;
            chb_Logging_Time.Enabled = false;

            chb_Logging_Time_Volt.Enabled = false;
            nud_Logging_Time_Volt.Enabled = false;

            chb_Logging_Time_Curr.Enabled = false;
            nud_Logging_Time_Curr.Enabled = false;

            chb_Logging_Time_Temp.Enabled = false;
            nud_Logging_Time_Temp.Enabled = false;

            //Value
            nud_Cycle_Cnt.Enabled = false;
            nud_Logging_Time.Enabled = false;
            //-

            chb_CAN_Use.Checked = false;
            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                chb_CAN_Use.Text = "적용된 CAN 설정이 없습니다.";
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                chb_CAN_Use.Text = "No CAN settings applied.";
            }
            //-

            chb_AUX_Use.Checked = false;
            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                chb_AUX_Use.Text = "적용된 AUX 설정이 없습니다.";
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                chb_AUX_Use.Text = "No AUX settings applied.";
            }
            //-

            //+ Add by LBG - 22.11.29 : CAN, AUX 사용 여부 적용
            bt_Ext_CAN.Enabled = false;
            bt_Ext_AUX.Enabled = false;
            //-
        }

        private void bt_Step_Set_Accept_Click(object sender, EventArgs e)
        {
            if (m_bRecipe_Load)
            {
                if (m_CurStepItem != null)
                {
                    int n_CurIndex = m_CurStepItem.Index;

                    if(n_CurIndex < 0)
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("먼저 수정하실 Step을 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("First, please select the step you want to modify and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                        return;
                    }

                    Step_Info n_Step_Info = m_CurRecipeData.Step_List[n_CurIndex];

                    n_Step_Info.Step_Type = (STEP_TYPE)cb_Step_Type.SelectedIndex;

                    if (n_Step_Info.Step_Type == STEP_TYPE.CHARGE || n_Step_Info.Step_Type == STEP_TYPE.DISCHARGE)
                    {
                        n_Step_Info.Step_Mode = cb_Step_Mode.SelectedIndex;
                    }
                    else
                    {
                        n_Step_Info.Step_Mode = -1;
                    }

                    if (n_Step_Info.Step_Type == STEP_TYPE.CHARGE || n_Step_Info.Step_Type == STEP_TYPE.DISCHARGE)
                    {
                        if(n_Step_Info.Step_Mode < 0)
                        {
                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("해당 Step의 시험 모드 및 조건 설정을 확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Please check the test mode and condition setting of the step before proceeding.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            //-
                            return;
                        }

                        switch ((STEP_MODE)n_Step_Info.Step_Mode)
                        {
                            case STEP_MODE.CC:
                                if (nud_Work_CC.Value <= 0)
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 작업 모드에 대한\nCC 조건 값이 입력되지 않았습니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("No CC condition value was entered for the working mode of that step.\n\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                                else
                                {
                                    if (nud_Work_CC.Value > (decimal)m_CurRecipeData.Curr_Max)
                                    {
                                        //+ Add by LBG - 230403 : 언어 변경 적용
                                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                        {
                                            MessageBox.Show("설정하신 전류 설정 값이 안전 조건 범위를 벗어납니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                        {
                                            MessageBox.Show("The current set value you set is outside the safety condition range.\n\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        //-
                                        return;
                                    }

                                    chb_Source_Volt_BMS.Checked = false;
                                    chb_Source_Power_BMS.Checked = false;

                                    chb_Source_Volt_AUX.Checked = false;
                                }
                                break;
                            case STEP_MODE.CCCV:
                                if (nud_Work_CC.Value <= 0 || nud_Work_CV.Value <= 0)
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 작업 모드에 대한\nCC/CV 조건 값이 입력되지 않았습니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("No CC/CV condition value was entered for the working mode of that step.\n\nPlease check and proceed", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                                else
                                {
                                    if (nud_Work_CC.Value > (decimal)m_CurRecipeData.Curr_Max)
                                    {
                                        //+ Add by LBG - 230403 : 언어 변경 적용
                                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                        {
                                            MessageBox.Show("설정하신 전류 설정 값이 안전 조건 범위를 벗어납니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                        {
                                            MessageBox.Show("The current set value you set is outside the safety condition range.\n\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        //-
                                        return;
                                    }

                                    if (nud_Work_CV.Value > (decimal)m_CurRecipeData.Volt_Max || nud_Work_CV.Value < (decimal)m_CurRecipeData.Volt_Min)
                                    {
                                        //+ Add by LBG - 230403 : 언어 변경 적용
                                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                        {
                                            MessageBox.Show("설정하신 전압 설정 값이 안전 조건 범위를 벗어납니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                        {
                                            MessageBox.Show("The voltage set value you set is outside the safety condition range.\n\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        //-
                                        return;
                                    }
                                    chb_Source_Power_BMS.Checked = false;
                                }
                                break;
                            case STEP_MODE.CP:
                                if (nud_Work_CP.Value <= 0)
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 작업 모드에 대한\nCP 조건 값이 입력되지 않았습니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("No CP condition value was entered for the working mode of that step.\n\nPlease check and proceed", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                                else
                                {
                                    chb_Source_Volt_BMS.Checked = false;
                                    //chb_Source_Current_BMS.Checked = false;

                                    chb_Source_Volt_AUX.Checked = false;
                                }
                                break;
                            case STEP_MODE.CR:
                                if (nud_Work_CR.Value <= 0)
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 작업 모드에 대한\nCR 조건 값이 입력되지 않았습니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("No CR condition value was entered for the working mode of that step.\n\nPlease check and proceed", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                                break;
                            case STEP_MODE.CV:
                                // if (nud_Work_CC.Value <= 0)
                                //if (nud_Work_CC.Value <= 0 || nud_Work_CV.Value <= 0)
                                if (nud_Work_CV.Value <= 0)                                
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 작업 모드에 대한\nCV 조건 값이 입력되지 않았습니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("No CV condition value was entered for the working mode of that step.\n\nPlease check and proceed", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                                else
                                {
                                    if (nud_Work_CV.Value > (decimal)m_CurRecipeData.Volt_Max || nud_Work_CV.Value < (decimal)m_CurRecipeData.Volt_Min)
                                    {
                                        //+ Add by LBG - 230403 : 언어 변경 적용
                                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                        {
                                            MessageBox.Show("설정하신 전압 설정 값이 안전 조건 범위를 벗어납니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                        {
                                            MessageBox.Show("The voltage set value you set is outside the safety condition range.\n\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        //-
                                        return;
                                    }

                                    chb_Source_Power_BMS.Checked = false;
                                    chb_Source_Current_BMS.Checked = false;
                                }
                                break;

                            case STEP_MODE.CPCV:
                                if (nud_Work_CP.Value <= 0 || nud_Work_CV.Value <= 0)
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 작업 모드에 대한\nCP/CV 조건 값이 입력되지 않았습니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("No CP/CV condition value was entered for the working mode of that step.\n\nPlease check and proceed", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                                else
                                {
                                    if (nud_Work_CV.Value > (decimal)m_CurRecipeData.Volt_Max || nud_Work_CV.Value < (decimal)m_CurRecipeData.Volt_Min)
                                    {
                                        //+ Add by LBG - 230403 : 언어 변경 적용
                                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                        {
                                            MessageBox.Show("설정하신 전압 설정 값이 안전 조건 범위를 벗어납니다.\n\n확인하시고 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                        {
                                            MessageBox.Show("The voltage set value you set is outside the safety condition range.\n\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        //-
                                        return;
                                    }

                                    chb_Source_Current_BMS.Checked = false;
                                }
                                break;
                        }
                    }

                    //if (nud_Work_CV.Value > 0) { n_Step_Info.Work_CV = (float)nud_Work_CV.Value; } else { n_Step_Info.Work_CV = -1; }
                    //if (nud_Work_CP.Value > 0) { n_Step_Info.Work_CP = (float)nud_Work_CP.Value; } else { n_Step_Info.Work_CP = -1; }
                    //if (nud_Work_CR.Value > 0) { n_Step_Info.Work_CR = (float)nud_Work_CP.Value; } else { n_Step_Info.Work_CR = -1; }
                    //if (nud_Work_CC.Value > 0) { n_Step_Info.Work_CC = (float)nud_Work_CC.Value; } else { n_Step_Info.Work_CC = -1; }
                    if (nud_Work_CV.Value > 0) { n_Step_Info.Work_CV = (float)nud_Work_CV.Value; } else { n_Step_Info.Work_CV = 0; }
                    if (nud_Work_CP.Value > 0) { n_Step_Info.Work_CP = (float)nud_Work_CP.Value; } else { n_Step_Info.Work_CP = 0; }
                    if (nud_Work_CR.Value > 0) { n_Step_Info.Work_CR = (float)nud_Work_CP.Value; } else { n_Step_Info.Work_CR = 0; }
                    if (nud_Work_CC.Value > 0) { n_Step_Info.Work_CC = (float)nud_Work_CC.Value; } else { n_Step_Info.Work_CC = 0; }


                    if (n_Step_Info.Step_Type == STEP_TYPE.PATTERN)
                    {
                        //+ Add by LBG - 23.03.08 : Pattern File 선택 경로 임시 저장 Buffer
                        if (m_sPattern_Path_Buff.Length > 0)
                        {
                            if (File.Exists(m_sPattern_Path_Buff))
                            {
                                n_Step_Info.Work_Pattern = m_sPattern_Path_Buff;
                            }
                            else
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("Pattern 설정 적용 중 해당 파일에 오류가 있습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("There was an error in the file while applying the pattern settings.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                //-
                                n_Step_Info.Work_Pattern = string.Empty;
                                m_sPattern_Path_Buff = string.Empty;
                            }
                        }
                        else
                        {
                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Pattern 설정 파일을 선택하지 않으셨습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Pattern settings file is not selected.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            //-
                            n_Step_Info.Work_Pattern = string.Empty;
                            m_sPattern_Path_Buff = string.Empty;
                        }
                        //-
                    }
                    else
                    {
                        n_Step_Info.Work_Pattern = string.Empty;
                        m_sPattern_Path_Buff = string.Empty;
                    }

                    //+ Add by LBG - 230425 : CAN 및 AUX 기준값 설정 사용 정의
                    // BMS Voltage
                    if(chb_Source_Volt_BMS.Checked)
                    {
                        n_Step_Info.BMS_Work_Info_V = m_BMS_Work_Info_V;
                        n_Step_Info.BMS_V_Use       = true;
                    }
                    else
                    {
                        n_Step_Info.BMS_Work_Info_V.Reset();
                        n_Step_Info.BMS_V_Use = false;
                    }

                    // BMS Power
                    if (chb_Source_Power_BMS.Checked)
                    {
                        n_Step_Info.BMS_Work_Info_P = m_BMS_Work_Info_P;
                        n_Step_Info.BMS_P_Use = true;
                    }
                    else
                    {
                        n_Step_Info.BMS_Work_Info_P.Reset();
                        n_Step_Info.BMS_P_Use = false;
                    }

                    // BMS Current
                    if (chb_Source_Current_BMS.Checked)
                    {
                        n_Step_Info.BMS_Work_Info_C = m_BMS_Work_Info_C;
                        n_Step_Info.BMS_C_Use = true;
                    }
                    else
                    {
                        n_Step_Info.BMS_Work_Info_C.Reset();
                        n_Step_Info.BMS_C_Use = false;
                    }

                    // AUX Voltage
                    if (chb_Source_Volt_AUX.Checked)
                    {
                        n_Step_Info.AUX_Work_Info_V = m_AUX_Work_Info_V;
                        n_Step_Info.AUX_V_Use = true;
                    }
                    else
                    {
                        n_Step_Info.AUX_Work_Info_V.Reset();
                        n_Step_Info.AUX_V_Use = false;
                    }
                    //-

                    //+ [Revision By LBG] 22.05.02 : ACIA의 MBT와 MxZ로 분리
                    // ACIA Type
                    n_Step_Info.ACIA_Use = chb_ACIA_Use.Checked;

                    if(n_Step_Info.ACIA_Use)
                    {
                        if(rdb_MBT.Checked)
                        {
                            n_Step_Info.ACIA_Type = 0;
                        }
                        else
                        {
                            n_Step_Info.ACIA_Type = 1;
                        }

                        //+ MBT
                        if (nud_MBT_Start_Freq.Value >= 0)        { double.TryParse(nud_MBT_Start_Freq.Value.ToString(),    out n_Step_Info.MBT_Start_Signal);  } else { n_Step_Info.MBT_Start_Signal = -1; }
                        if (nud_MBT_End_Freq.Value >= 0)          { double.TryParse(nud_MBT_End_Freq.Value.ToString(),      out n_Step_Info.MBT_End_Signal);    } else { n_Step_Info.MBT_End_Signal = -1;   }
                        if (cb_MBT_Range.SelectedIndex >= 0)        { double.TryParse(cb_MBT_Range.Text,                        out n_Step_Info.MBT_I_Range);       } else { n_Step_Info.MBT_I_Range = -1;      }
                        if (cb_MBT_Density.SelectedIndex >= 0)      { n_Step_Info.MBT_Density = cb_MBT_Density.SelectedIndex + 1;                                   } else { n_Step_Info.MBT_Density = -1;      }
                        if (cb_MBT_Delay.SelectedIndex >= 0)        { n_Step_Info.MBT_Delay = cb_MBT_Delay.SelectedIndex + 1;                                       } else { n_Step_Info.MBT_Delay = -1;        }
                        if (cb_MBT_Skip_Cycle.SelectedIndex >= 0)        { n_Step_Info.MBT_Skip_Cycle = cb_MBT_Skip_Cycle.SelectedIndex;                                      } else { n_Step_Info.MBT_Skip_Cycle = -1;   }
                        //-

                        //+ MxZ
                        if (nud_MxZ_Start_Delay.Value >= 0)             { int.TryParse(nud_MxZ_Start_Delay.Value.ToString(),    out n_Step_Info.MxZ_Start_Delay);   } else { n_Step_Info.MxZ_Start_Delay = -1;  }
                        if (cb_MxZ_Current.SelectedIndex >= 0)          { double.TryParse(cb_MxZ_Current.Text,                  out n_Step_Info.MxZ_Current);       } else { n_Step_Info.MxZ_Current = -1;      }
                        if (cb_MxZ_Density.SelectedIndex >= 0)          { int.TryParse(cb_MxZ_Density.Text,                     out n_Step_Info.MxZ_Density);       } else { n_Step_Info.MxZ_Density = -1;      }
                        if (cb_MxZ_Delay.SelectedIndex >= 0)            { int.TryParse(cb_MxZ_Delay.Text,                       out n_Step_Info.MxZ_Delay);         } else { n_Step_Info.MxZ_Delay = -1;        }
                        if (cb_MxZ_Range_Freq.SelectedIndex >= 0)     { n_Step_Info.MxZ_Range_Signal = cb_MxZ_Range_Freq.SelectedIndex;                         } else { n_Step_Info.MxZ_Delay = -1;        }
                        if (cb_MxZ_Single_Freq.SelectedIndex >= 0)    { double.TryParse(cb_MxZ_Single_Freq.Text,            out n_Step_Info.MxZ_Single_Signal); } else { n_Step_Info.MxZ_Single_Signal = -1;}

                        if(n_Step_Info.ACIA_Type == 0)
                        {
                            if(n_Step_Info.MBT_Start_Signal         <= -1
                                || n_Step_Info.MBT_End_Signal      <= -1
                                || n_Step_Info.MBT_I_Range         <= -1
                                || n_Step_Info.MBT_Density         <= -1
                                || n_Step_Info.MBT_Delay           <= -1
                                || n_Step_Info.MBT_Skip_Cycle      <= -1)
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("해당 Step의 시험 모드 및 조건 설정 중 ACIA 설정을 확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("Please check the ACIA setting during the test mode and condition setting of the step.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                //-
                                return;
                            }

                        }
                        else
                        {
                            if(    n_Step_Info.MxZ_Start_Delay      <= -1
                                || n_Step_Info.MxZ_Current          <= -1
                                || n_Step_Info.MxZ_Density          <= -1
                                || n_Step_Info.MxZ_Delay            <= -1
                                || n_Step_Info.MxZ_Range_Signal     <= -1)
                                //|| n_Step_Info.MxZ_Single_Signal    <= -1)
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("해당 Step의 시험 모드 및 조건 설정 중 ACIA 설정을 확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("Please check the ACIA setting during the test mode and condition setting of the step.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                //-
                                return;
                            }

                            if(n_Step_Info.MxZ_Range_Signal == 2)
                            {
                                if(n_Step_Info.MxZ_Single_Signal <= -1)
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 시험 모드 및 조건 설정 중 ACIA 설정을 확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("Please check the ACIA setting during the test mode and condition setting of the step.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        n_Step_Info.ACIA_Type           = -1;

                        n_Step_Info.MBT_Start_Signal    = -1;
                        n_Step_Info.MBT_End_Signal      = -1;
                        n_Step_Info.MBT_I_Range         = -1;
                        n_Step_Info.MBT_Density         = -1;
                        n_Step_Info.MBT_Delay           = -1;
                        n_Step_Info.MBT_Skip_Cycle      = -1;

                        n_Step_Info.MxZ_Start_Delay     = -1;
                        n_Step_Info.MxZ_Current         = -1;
                        n_Step_Info.MxZ_Density         = -1;
                        n_Step_Info.MxZ_Delay           = -1;
                        n_Step_Info.MxZ_Range_Signal    = -1;
                        n_Step_Info.MxZ_Single_Signal   = -1;
                    }
                    //-
                    //-


                    n_Step_Info.Cut_Volt_Use = chb_Cut_Volt.Checked;
                    if (n_Step_Info.Cut_Volt_Use)
                    {
                        //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가 및 수정
                        if (n_Step_Info.Step_Type == STEP_TYPE.CHARGE)
                        {
                            if (nud_Cut_Volt_Upper.Value > 0)
                            {
                                if (m_CurRecipeData.Volt_Min <= (float)nud_Cut_Volt_Upper.Value && m_CurRecipeData.Volt_Max >= (float)nud_Cut_Volt_Upper.Value)
                                {
                                    n_Step_Info.Cut_Volt_Upper = (float)nud_Cut_Volt_Upper.Value;
                                    n_Step_Info.Cut_Volt_Lower = -1;
                                }
                                else
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 시험 종료 조건 설정이 Safety 조건 범위를 벗어 납니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("The test termination condition setting in the corresponding step is outside the safety condition range.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                            }
                            else
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 'Upper End Voltage'가 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("'Upper End Voltage' was not entered during the test termination condition setting for this step.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                //-
                                return;
                            }
                        }
                        else if (n_Step_Info.Step_Type == STEP_TYPE.DISCHARGE)
                        {
                            if (nud_Cut_Volt_Lower.Value > 0)
                            {
                                if (m_CurRecipeData.Volt_Min <= (float)nud_Cut_Volt_Lower.Value && m_CurRecipeData.Volt_Max >= (float)nud_Cut_Volt_Lower.Value)
                                {
                                    n_Step_Info.Cut_Volt_Upper = -1;
                                    n_Step_Info.Cut_Volt_Lower = (float)nud_Cut_Volt_Lower.Value;
                                }
                                else
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 시험 종료 조건 설정이 Safety 조건 범위를 벗어 납니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("The test termination condition setting in the corresponding step is outside the safety condition range.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                            }
                            else
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 'Lower End Voltage'가 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("'Lower End Voltage' was not entered during the test termination condition setting for this step.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                //-
                                return;
                            }
                        }
                        else if (n_Step_Info.Step_Type == STEP_TYPE.PATTERN)
                        {
                            if (nud_Cut_Volt_Upper.Value > 0 && nud_Cut_Volt_Lower.Value > 0)
                            {
                                if (m_CurRecipeData.Volt_Min <= (float)nud_Cut_Volt_Lower.Value
                                    && m_CurRecipeData.Volt_Max >= (float)nud_Cut_Volt_Lower.Value
                                    && m_CurRecipeData.Volt_Min <= (float)nud_Cut_Volt_Upper.Value
                                    && m_CurRecipeData.Volt_Max >= (float)nud_Cut_Volt_Upper.Value
                                    && nud_Cut_Volt_Lower.Value < nud_Cut_Volt_Upper.Value)
                                {
                                    n_Step_Info.Cut_Volt_Upper = (float)nud_Cut_Volt_Upper.Value;
                                    n_Step_Info.Cut_Volt_Lower = (float)nud_Cut_Volt_Lower.Value;
                                }
                                else
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 'Upper End Voltage'와 'Lower End Voltage'가 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        MessageBox.Show("'Upper End Voltage' and 'Lower End Voltage' were not entered during the test termination condition setting in the step.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    //-
                                    return;
                                }
                            }
                            else
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 'Upper End Voltage'와 'Lower End Voltage'가 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("'Upper End Voltage' and 'Lower End Voltage' were not entered during the test termination condition setting in the step.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                //-
                                return;
                            }
                        }
                        //else
                        //{
                        //    MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 전압이 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //    return;
                        //}

                        string n_sMoveStep = cb_Move_Step_Volt.Text;
                        int n_iStepNo = -1;

                        n_sMoveStep = Regex.Replace(n_sMoveStep, @"\D", "");

                        if (int.TryParse(n_sMoveStep, out n_iStepNo))
                        {
                            n_iStepNo = n_iStepNo - 1;
                            n_Step_Info.Move_Step_Volt = n_iStepNo;
                        }
                        else
                        {
                            n_Step_Info.Move_Step_Volt = -1;
                        }
                        //if (nud_Cut_Volt.Value > 0)
                        //{
                        //    n_Step_Info.Cut_Volt = (float)nud_Cut_Volt.Value;
                            
                        //    string n_sMoveStep = cb_Move_Step_Volt.Text;
                        //    int n_iStepNo = -1;

                        //    n_sMoveStep = Regex.Replace(n_sMoveStep, @"\D", "");

                        //    if(int.TryParse(n_sMoveStep, out n_iStepNo))
                        //    {
                        //        n_iStepNo = n_iStepNo - 1;
                        //        n_Step_Info.Move_Step_Volt = n_iStepNo;
                        //    }
                        //    else
                        //    {
                        //        n_Step_Info.Move_Step_Volt = -1;
                        //    }
                        //}
                        //else
                        //{
                        //    MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 종지 전압이 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //    return;
                        //}
                        //-
                    }
                    else
                    {
                        //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
                        //n_Step_Info.Cut_Volt = -1;
                        n_Step_Info.Cut_Volt_Upper = -1;
                        n_Step_Info.Cut_Volt_Lower = -1;
                        //-
                        n_Step_Info.Move_Step_Volt = -1;
                    }

                    n_Step_Info.Cut_Curr_Use = chb_Cut_Curr.Checked;
                    if (n_Step_Info.Cut_Curr_Use)
                    {
                        if (nud_Cut_Curr.Value > 0)
                        {
                            n_Step_Info.Cut_Curr = (float)nud_Cut_Curr.Value;

                            if (n_Step_Info.Step_Mode == (int)STEP_MODE.CC || n_Step_Info.Step_Mode == (int)STEP_MODE.CCCV)
                            {
                                if (n_Step_Info.Cut_Curr > n_Step_Info.Work_CC)
                                {
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    //+ Add by LBG - 230403 : 언어 변경 적용
                                    string n_sMsgBox = string.Empty;
                                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                    {
                                        n_sMsgBox = string.Format("동작 설정 전류보다 종료 설정 전류가 더 큽니다.\n확인 후 진행하시길 바랍니다.\n\n동작 전류 : {0}\n종료 전류 : {1}", n_Step_Info.Work_CC, n_Step_Info.Cut_Curr);
                                    }
                                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                    {
                                        n_sMsgBox = string.Format("The end set current is greater than the action set current.\nPlease proceed after checking.\nPlease proceed after checking.\n\nWork Current : {0}\nCut-Off Current : {1}", n_Step_Info.Work_CC, n_Step_Info.Cut_Curr);
                                    }

                                    MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    //-

                                    return;
                                }
                                else
                                {
                                    n_Step_Info.Cut_Curr = (float)nud_Cut_Curr.Value;
                                }
                            }
                            else
                            {
                                n_Step_Info.Cut_Curr = (float)nud_Cut_Curr.Value;
                            }

                            string n_sMoveStep = cb_Move_Step_Curr.Text;
                            int n_iStepNo = -1;

                            n_sMoveStep = Regex.Replace(n_sMoveStep, @"\D", "");

                            if (int.TryParse(n_sMoveStep, out n_iStepNo))
                            {
                                n_iStepNo = n_iStepNo - 1;
                                n_Step_Info.Move_Step_Curr = n_iStepNo;
                            }
                            else
                            {
                                n_Step_Info.Move_Step_Curr = -1;
                            }
                        }
                        else
                        {
                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 종지 전류가 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("No end current was entered during the test termination condition setting for the corresponding step.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            //-
                            return;
                        }
                    }
                    else
                    {
                        n_Step_Info.Cut_Curr = -1;

                        n_Step_Info.Move_Step_Curr = -1;
                    }

                    n_Step_Info.Cut_Time_Use = chb_Cut_Time.Checked;
                    if (n_Step_Info.Cut_Time_Use)
                    {
                        if (nud_Cut_Time_Hour.Value >= 0)   { n_Step_Info.Cut_Time_Hour = (int)nud_Cut_Time_Hour.Value; } else { n_Step_Info.Cut_Time_Hour  = -1; }
                        if (nud_Cut_Time_Min.Value >= 0)    { n_Step_Info.Cut_Time_Min  = (int)nud_Cut_Time_Min.Value;  } else { n_Step_Info.Cut_Time_Min   = -1; }
                        if (nud_Cut_Time_Sec.Value >= 0)    { n_Step_Info.Cut_Time_Sec  = (int)nud_Cut_Time_Sec.Value;  } else { n_Step_Info.Cut_Time_Sec   = -1; }

                        if (n_Step_Info.Cut_Time_Hour > 0 || n_Step_Info.Cut_Time_Min > 0 || n_Step_Info.Cut_Time_Sec > 0)
                        {
                            n_Step_Info.Cut_Time = (n_Step_Info.Cut_Time_Hour * 3600) + (n_Step_Info.Cut_Time_Min * 60) + (n_Step_Info.Cut_Time_Sec);

                            string n_sMoveStep = cb_Move_Step_Time.Text;
                            int n_iStepNo = -1;

                            n_sMoveStep = Regex.Replace(n_sMoveStep, @"\D", "");

                            if (int.TryParse(n_sMoveStep, out n_iStepNo))
                            {
                                n_iStepNo = n_iStepNo - 1;
                                n_Step_Info.Move_Step_Time = n_iStepNo;
                            }
                            else
                            {
                                n_Step_Info.Move_Step_Time = -1;
                            }
                        }
                        else
                        {
                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 종료 시간이 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("No end time was entered during the test end condition setting for that step.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            //-
                            return;
                        }
                    }
                    else
                    {
                        n_Step_Info.Cut_Time_Hour = -1;
                        n_Step_Info.Cut_Time_Min = -1;
                        n_Step_Info.Cut_Time_Sec = -1;
                        n_Step_Info.Cut_Time = -1;

                        n_Step_Info.Move_Step_Time = -1;
                    }

                    n_Step_Info.Cut_Capacity_Use = chb_Cut_Capacity.Checked;
                    if (n_Step_Info.Cut_Capacity_Use)
                    {
                        if (lb_T_Cut_Capacity_Unit.Text.Equals("(Ah)")) { n_Step_Info.Cut_Capacity_Type = (int)CAPACITY_TYPE.CAPACITY; } else { n_Step_Info.Cut_Capacity_Type = (int)CAPACITY_TYPE.ENERGY; }

                        if (nud_Cut_Capacity.Value > 0)
                        {
                            n_Step_Info.Cut_Capacity = (float)nud_Cut_Capacity.Value;

                            string n_sMoveStep = cb_Move_Step_Capa.Text;
                            int n_iStepNo = -1;

                            n_sMoveStep = Regex.Replace(n_sMoveStep, @"\D", "");

                            if (int.TryParse(n_sMoveStep, out n_iStepNo))
                            {
                                n_iStepNo = n_iStepNo - 1;
                                n_Step_Info.Move_Step_Capa = n_iStepNo;
                            }
                            else
                            {
                                n_Step_Info.Move_Step_Capa = -1;
                            }
                        }
                        else
                        {
                            string n_Msg = string.Empty;
                            if(n_Step_Info.Cut_Capacity_Type == (int)CAPACITY_TYPE.CAPACITY)
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    n_Msg = "용량이";
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    n_Msg = "Capacity";
                                }
                                //-
                            }
                            else
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    n_Msg = "에너지가";
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    n_Msg = "Energy";
                                }
                                //-
                            }
                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 " + n_Msg + " 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("No set values were entered during the test termination condition " + n_Msg + " for that step.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            //-
                            return;
                        }
                    }
                    else
                    {
                        n_Step_Info.Cut_Capacity = -1;

                        n_Step_Info.Move_Step_Capa = -1;
                    }

                    if(rdb_DOD.Checked)
                    {
                        n_Step_Info.Cut_SOC_DOD_Type = 0;
                    }
                    else
                    {
                        n_Step_Info.Cut_SOC_DOD_Type = 1;
                    }

                    n_Step_Info.Cut_SOC_DOD_Use = chb_Cut_SOC_DOD.Checked;
                    if (n_Step_Info.Cut_SOC_DOD_Use)
                    {
                        if (cb_Cut_SOC_DOD_Step.SelectedIndex > 0 && nud_Cut_SOC_DOD_Per.Value > 0)
                        {
                            n_Step_Info.Cut_No_SOC_DOD = cb_Cut_SOC_DOD_Step.SelectedIndex;
                            n_Step_Info.Cut_Per_SOC_DOD = (int)nud_Cut_SOC_DOD_Per.Value;

                            string n_sMoveStep = cb_Move_Step_SOC_DOD.Text;
                            int n_iStepNo = -1;

                            n_sMoveStep = Regex.Replace(n_sMoveStep, @"\D", "");

                            if (int.TryParse(n_sMoveStep, out n_iStepNo))
                            {
                                n_iStepNo = n_iStepNo - 1;
                                n_Step_Info.Move_Step_SOC_DOD = n_iStepNo;
                            }
                            else
                            {
                                n_Step_Info.Move_Step_SOC_DOD = -1;
                            }
                        }
                        else
                        {
                            //+ Add by LBG - 230403 : 언어 변경 적용
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("해당 Step의 시험 종료 조건 설정 중 SOC 혹은 DOD가 입력되지 않았습니다.\n확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("SOC or DOD was not entered during the test termination condition setting of the step.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            //-
                            return;
                        }
                    }
                    else
                    {
                        n_Step_Info.Cut_No_SOC_DOD = -1;
                        n_Step_Info.Cut_Per_SOC_DOD = -1;

                        n_Step_Info.Move_Step_SOC_DOD = -1;
                    }


                    // 충/방전일 경우 종료 조건이 하나라도 설정되어 있는지 확인
                    if (n_Step_Info.Step_Type == STEP_TYPE.CHARGE
                        || n_Step_Info.Step_Type == STEP_TYPE.DISCHARGE
                        || n_Step_Info.Step_Type == STEP_TYPE.REST
                        || n_Step_Info.Step_Type == STEP_TYPE.OCV)
                    {
                        // if (n_Step_Info.Step_Type == STEP_TYPE.CHARGE || n_Step_Info.Step_Type == STEP_TYPE.DISCHARGE)
                        if (n_Step_Info.Step_Type == STEP_TYPE.CHARGE || n_Step_Info.Step_Type == STEP_TYPE.DISCHARGE)
                        {
                            if (n_Step_Info.Cut_Volt_Use || n_Step_Info.Cut_Curr_Use || n_Step_Info.Cut_Time_Use || n_Step_Info.Cut_Capacity_Use || n_Step_Info.Cut_SOC_DOD_Use)
                            {

                            }
                            else
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("해당 Step의 시험 종료 조건 설정을 확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("Please check the test termination condition setting of the step before proceeding.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                //-
                                return;
                            }
                        }
                        else
                        {
                            if(!n_Step_Info.Cut_Time_Use)
                            {
                                //+ Add by LBG - 230403 : 언어 변경 적용
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("해당 Step의 시험 종료 조건 설정을 확인하시고 진행 하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("Please check the test termination condition setting of the step before proceeding.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                //-
                                return;
                            }
                        }
                    }
                    //-

                    //+ Revision by LBG - 230410 : Chamber 온도 제어 설정 추가
                    if (chb_Chamber_Use.Checked)
                    {
                        //if (nud_Chamber_Temp.Value <= 0)
                        //{
                        //    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        //    {
                        //        MessageBox.Show("Chamber의 운영 조건을 입력하지 않으셨습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //    }
                        //    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        //    {
                        //        MessageBox.Show("You have not entered any operating conditions for Chamber.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //    }
                        //    return;
                        //}
                        //else
                        //{
                            if(m_CurRecipeData.Chamber_Min > (float)nud_Chamber_Temp.Value || m_CurRecipeData.Chamber_Max < (float)nud_Chamber_Temp.Value)
                            {
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("Chamber의 목표 온도를 잘못 입력하셨습니다.\n목표 온도는 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("You have entered the wrong target temperature for Chamber.\nThe target temperature must be within the safe condition range.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                return;
                            }

                            n_Step_Info.Chamber_Use = chb_Chamber_Use.Checked;
                            n_Step_Info.Chamber_Target_Temp = (float)nud_Chamber_Temp.Value;

                            n_Step_Info.Chamber_Maintain_Use = chb_Chamber_Work.Checked;

                            //if (nud_Chamber_Time.Value > 0)
                            //{
                            //    n_Step_Info.Chamber_Target_Time = (int)nud_Chamber_Time.Value;
                            //}
                            //else
                            //{
                            //    n_Step_Info.Chamber_Target_Time = -1;
                            //}

                            //n_Step_Info.Chamber_Maintain_Use = chb_Chamber_Work.Checked;
                        //}
                    }
                    else
                    {
                        n_Step_Info.Chamber_Use             = false;
                        n_Step_Info.Chamber_Target_Temp     = -1;
                        //n_Step_Info.Chamber_Target_Time     = -1;
                        n_Step_Info.Chamber_Maintain_Use    = false;
                    }
                    //-

                    //+ Revision by LBG - 230410 : Chiller 온도 제어 설정 추가
                    if (chb_Chiller_Use.Checked)
                    {
                        //if (nud_Chiller_Temp.Value <= 0)
                        //{
                        //    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        //    {
                        //        MessageBox.Show("Chiller의 운영 조건을 입력하지 않으셨습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //    }
                        //    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        //    {
                        //        MessageBox.Show("You have not entered any operating conditions for Chiller.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //    }
                        //    return;
                        //}
                        //else
                        //{
                            //if (m_CurRecipeData.Chiller_Min > (float)nud_Chiller_Temp.Value || m_CurRecipeData.Chiller_Max < (float)nud_Chiller_Temp.Value)
                            //{
                            //    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            //    {
                            //        MessageBox.Show("Chiller의 목표 온도를 잘못 입력하셨습니다.\n목표 온도는 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //    }
                            //    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            //    {
                            //        MessageBox.Show("You have entered the wrong target temperature for Chiller.\nThe target temperature must be within the safe condition range.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //    }
                            //    return;
                            //}

                            n_Step_Info.Chiller_Use = chb_Chiller_Use.Checked;
                            n_Step_Info.Chiller_Target_Temp = (float)nud_Chiller_Temp.Value;
                            n_Step_Info.Chiller_Target_LPM = (float)nud_Chiller_LPM.Value;

                            n_Step_Info.Chiller_Maintain_Use = chb_Chiller_Work.Checked;

                            //if (nud_Chiller_Time.Value > 0)
                            //{
                            //    n_Step_Info.Chiller_Target_Time = (int)nud_Chiller_Time.Value;
                            //}
                            //else
                            //{
                            //    n_Step_Info.Chiller_Target_Time = -1;
                            //}

                            //if (chb_Chiller_Work.Checked)
                            //{
                            //    if (nud_Chiller_Range.Value <= 0)
                            //    {
                            //        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            //        {
                            //            MessageBox.Show("Chiller의 유지 조건을 입력하지 않으셨습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //        }
                            //        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            //        {
                            //            MessageBox.Show("You have not entered a retention condition for Chiller.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //        }
                            //        return;
                            //    }

                            //    n_Step_Info.Chiller_Maintain_Use = chb_Chiller_Work.Checked;
                            //    n_Step_Info.Chiller_Maintain_Temp = (float)nud_Chiller_Range.Value;
                            //}
                        //}
                    }
                    else
                    {
                        n_Step_Info.Chiller_Use             = false;
                        n_Step_Info.Chiller_Target_Temp     = -1;
                        n_Step_Info.Chiller_Target_LPM      = -1;
                        //n_Step_Info.Chiller_Target_Time     = -1;
                        n_Step_Info.Chiller_Maintain_Use    = false;
                        //n_Step_Info.Chiller_Maintain_Temp   = -1;
                    }
                    //-

                    // Cycle 횟수 설정
                    // if(n_Step_Info.Step_Type == STEP_TYPE.CYCLE_END)
                    if (n_Step_Info.Step_Type == STEP_TYPE.CYCLE_END)
                    {
                        if ((int)nud_Cycle_Cnt.Value > 0)
                        {
                            if (chb_Cycle_Cnt.Checked)
                            {
                                n_Step_Info.Cycle_Cnt = (int)nud_Cycle_Cnt.Value;
                            }
                            else
                            {
                                chb_Cycle_Cnt.Checked = true;
                                n_Step_Info.Cycle_Cnt = (int)nud_Cycle_Cnt.Value;
                            }
                        }
                        else
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Cycle 회수를 입력하지 않으셨습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Cycle count is not entered.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }
                    }
                    else
                    {
                        n_Step_Info.Cycle_Cnt = -1;
                    }

                    // Logging Time 설정
                    n_Step_Info.Logging_Time_Use = chb_Logging_Time.Checked;
                    if (n_Step_Info.Logging_Time_Use)
                    {
                        if (nud_Logging_Time.Value >= 0)
                        {
                            n_Step_Info.Logging_Time = (int)nud_Logging_Time.Value;
                        }
                    }
                    else
                    {
                        // 사용자가 설정 안했을 경우 기본 1초로 설정
                        n_Step_Info.Logging_Time_Use = true;
                        n_Step_Info.Logging_Time = 1000;
                    }

                    // 전압 변위가 클 시 로깅 타입 설정
                    n_Step_Info.Logging_Time_Volt_Use = chb_Logging_Time_Volt.Checked;

                    if (n_Step_Info.Logging_Time_Volt_Use)
                    {
                        if (nud_Logging_Time_Volt.Value >= 0)
                        {
                            n_Step_Info.Logging_Time_Volt = (int)nud_Logging_Time_Volt.Value;
                        }
                        else
                        {
                            n_Step_Info.Logging_Time_Volt = -1;
                        }
                    }
                    else
                    {
                        n_Step_Info.Logging_Time_Volt = -1;
                    }

                    // 전류 변위가 클 시 로깅 타입 설정
                    n_Step_Info.Logging_Time_Curr_Use = chb_Logging_Time_Curr.Checked;
                    if (n_Step_Info.Logging_Time_Curr_Use)
                    {
                        if (nud_Logging_Time_Curr.Value >= 0)
                        {
                            n_Step_Info.Logging_Time_Curr = (int)nud_Logging_Time_Curr.Value;
                        }
                        else
                        {
                            n_Step_Info.Logging_Time_Curr = -1;
                        }
                    }
                    else
                    {
                        n_Step_Info.Logging_Time_Curr = -1;
                    }

                    // 온도 변위가 클 시 로깅 타입 설정
                    n_Step_Info.Logging_Time_Temp_Use = chb_Logging_Time_Temp.Checked;
                    if (n_Step_Info.Logging_Time_Temp_Use)
                    {
                        if (nud_Logging_Time_Temp.Value >= 0)
                        {
                            n_Step_Info.Logging_Time_Temp = (int)nud_Logging_Time_Temp.Value;
                        }
                        else
                        {
                            n_Step_Info.Logging_Time_Temp = -1;
                        }
                    }
                    else
                    {
                        n_Step_Info.Logging_Time_Temp = -1;
                    }

                    //+ Revision by LBG - 230410 : Step 안전 조건(Voltage) 추가
                    if (chb_Step_Safety_Volt.Checked)
                    {
                        if (m_CurRecipeData.Volt_Min > (float)nud_Step_Safety_Volt_Upper.Value || m_CurRecipeData.Volt_Max < (float)nud_Step_Safety_Volt_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 전압 최소 값을 잘못 입력 하셨습니다.\n전압 최소 값은 Main 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong minimum value for Voltage in the safety conditions.\nThe minimum voltage value must be within the main safety condition range.\nPlease proceed after checking.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        if (m_CurRecipeData.Volt_Min > (float)nud_Step_Safety_Volt_Upper.Value || m_CurRecipeData.Volt_Max < (float)nud_Step_Safety_Volt_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 전압 최대 값을 잘못 입력 하셨습니다.\n전압 최대 값은 Main 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong maximum value for Voltage in the safety conditions.\nThe minimum voltage value must be within the main safety condition range.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        if (nud_Step_Safety_Volt_Lower.Value >= nud_Step_Safety_Volt_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 전압 최대/최소 값을 잘못 입력 하셨습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong maximum/minimum value for Voltage in the safety conditions.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        n_Step_Info.Step_Safety_Volt_Use = chb_Step_Safety_Volt.Checked;
                        n_Step_Info.Step_Safety_Volt_Lower = (float)nud_Step_Safety_Volt_Lower.Value;
                        n_Step_Info.Step_Safety_Volt_Upper = (float)nud_Step_Safety_Volt_Upper.Value;
                    }
                    else
                    {
                        n_Step_Info.Step_Safety_Volt_Use = false;
                        n_Step_Info.Step_Safety_Volt_Lower = -1;
                        n_Step_Info.Step_Safety_Volt_Upper = -1;
                    }
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건(Current) 추가
                    if (chb_Step_Safety_Curr.Checked)
                    {
                        if (m_CurRecipeData.Curr_Min > (float)nud_Step_Safety_Curr_Upper.Value || m_CurRecipeData.Curr_Max < (float)nud_Step_Safety_Curr_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 전류 최소 값을 잘못 입력 하셨습니다.\n전류 최소 값은 Main 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong minimum value for current in the safety conditions.\nThe minimum current value must be within the main safety condition range.\nPlease proceed after checking.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        if (m_CurRecipeData.Curr_Min > (float)nud_Step_Safety_Curr_Upper.Value || m_CurRecipeData.Curr_Max < (float)nud_Step_Safety_Curr_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 전류 최대 값을 잘못 입력 하셨습니다.\n전류 최대 값은 Main 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong maximum value for current in the safety conditions.\nThe minimum current value must be within the main safety condition range.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        if (nud_Step_Safety_Curr_Lower.Value >= nud_Step_Safety_Curr_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 전류 최대/최소 값을 잘못 입력 하셨습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong maximum/minimum value for current in the safety conditions.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        n_Step_Info.Step_Safety_Curr_Use = chb_Step_Safety_Curr.Checked;
                        n_Step_Info.Step_Safety_Curr_Lower = (float)nud_Step_Safety_Curr_Lower.Value;
                        n_Step_Info.Step_Safety_Curr_Upper = (float)nud_Step_Safety_Curr_Upper.Value;
                    }
                    else
                    {
                        n_Step_Info.Step_Safety_Curr_Use = false;
                        n_Step_Info.Step_Safety_Curr_Lower = -1;
                        n_Step_Info.Step_Safety_Curr_Upper = -1;
                    }
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건(Capacity) 추가
                    if (chb_Step_Safety_Capa.Checked)
                    {
                        if (m_CurRecipeData.Capa_Min > (float)nud_Step_Safety_Capa_Upper.Value || m_CurRecipeData.Capa_Max < (float)nud_Step_Safety_Capa_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 용량 최소 값을 잘못 입력 하셨습니다.\n용량 최소 값은 Main 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong minimum value for capacity in the safety conditions.\nThe minimum capacity value must be within the main safety condition range.\nPlease proceed after checking.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        if (m_CurRecipeData.Capa_Min > (float)nud_Step_Safety_Capa_Upper.Value || m_CurRecipeData.Capa_Max < (float)nud_Step_Safety_Capa_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 용량 최대 값을 잘못 입력 하셨습니다.\n용량 최대 값은 Main 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong maximum value for capacity in the safety conditions.\nThe minimum capacity value must be within the main safety condition range.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        if (nud_Step_Safety_Capa_Lower.Value >= nud_Step_Safety_Capa_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 용량 최대/최소 값을 잘못 입력 하셨습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong maximum/minimum value for capacity in the safety conditions.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        n_Step_Info.Step_Safety_Capa_Use = chb_Step_Safety_Curr.Checked;
                        n_Step_Info.Step_Safety_Capa_Lower = (float)nud_Step_Safety_Capa_Lower.Value;
                        n_Step_Info.Step_Safety_Capa_Upper = (float)nud_Step_Safety_Capa_Upper.Value;
                    }
                    else
                    {
                        n_Step_Info.Step_Safety_Capa_Use = false;
                        n_Step_Info.Step_Safety_Capa_Lower = -1;
                        n_Step_Info.Step_Safety_Capa_Upper = -1;
                    }
                    //-

                    //+ Revision by LBG - 230410 : Step 안전 조건(Temperature) 추가
                    if (chb_Step_Safety_Temp.Checked)
                    {
                        if (m_CurRecipeData.Temp_Min > (float)nud_Step_Safety_Temp_Upper.Value || m_CurRecipeData.Temp_Max < (float)nud_Step_Safety_Temp_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 온도 최소 값을 잘못 입력 하셨습니다.\n온도 최소 값은 Main 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong minimum value for Temperature in the safety conditions.\nThe minimum Temperature value must be within the main safety condition range.\nPlease proceed after checking.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        if (m_CurRecipeData.Temp_Min > (float)nud_Step_Safety_Temp_Upper.Value || m_CurRecipeData.Temp_Max < (float)nud_Step_Safety_Temp_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 온도 최대 값을 잘못 입력 하셨습니다.\n온도 최대 값은 Main 안전 조건 범위에 있어야 합니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong maximum value for Temperature in the safety conditions.\nThe minimum Temperature value must be within the main safety condition range.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        if (nud_Step_Safety_Temp_Lower.Value >= nud_Step_Safety_Temp_Upper.Value)
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("Step 안전 조건 중 온도 최대/최소 값을 잘못 입력 하셨습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("Step You have entered the wrong maximum/minimum value for Temperature in the safety conditions.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }

                        n_Step_Info.Step_Safety_Temp_Use = chb_Step_Safety_Curr.Checked;
                        n_Step_Info.Step_Safety_Temp_Lower = (float)nud_Step_Safety_Temp_Lower.Value;
                        n_Step_Info.Step_Safety_Temp_Upper = (float)nud_Step_Safety_Temp_Upper.Value;
                    }
                    else
                    {
                        n_Step_Info.Step_Safety_Temp_Use = false;
                        n_Step_Info.Step_Safety_Temp_Lower = -1;
                        n_Step_Info.Step_Safety_Temp_Upper = -1;
                    }
                    //-

                    //+ CAN Use Set
                    if (chb_CAN_Use.Checked)
                    {
                        if (m_Cur_CAN != null && m_Cur_CAN.Count > 0)
                        {
                            n_Step_Info.CAN_USE = true;
                            n_Step_Info.CAN_File = m_Cur_CAN_File;
                        }
                        else
                        {
                            n_Step_Info.CAN_USE = false;
                            n_Step_Info.CAN_File = "";
                        }
                        //-

                        //+ CAN Use Index Set
                        if (m_Cur_CAN != null && m_Cur_CAN.Count > 0)
                        {
                            if (n_Step_Info.CAN_INDEX != null && n_Step_Info.CAN_INDEX.Count > 0)
                            {
                                n_Step_Info.CAN_INDEX.Clear();
                            }
                            else if (n_Step_Info.CAN_INDEX == null)
                            {
                                n_Step_Info.CAN_INDEX = new List<int>();
                            }


                            //for (int i = 0; i < m_Cur_CAN[n_CurIndex].Count; i++)
                            //{
                            //    if (m_Cur_CAN[n_CurIndex][i].CAN_Use)
                            //    {
                            //        if (!n_Step_Info.CAN_INDEX.Contains(i))
                            //        {
                            //            n_Step_Info.CAN_INDEX.Add(i);
                            //        }
                            //    }
                            //}

                            if (!n_Step_Info.CAN_INDEX.Contains(n_CurIndex))
                            {
                                n_Step_Info.CAN_INDEX.Add(n_CurIndex);
                            }

                            m_CurRecipeData.MDBC_List = m_Cur_CAN;
                        }
                        else
                        {
                            n_Step_Info.CAN_INDEX = null;
                        }
                    }
                    else
                    {
                        n_Step_Info.CAN_USE = false;
                        n_Step_Info.CAN_INDEX = null;
                    }
                    //-

                    //+ BMS Power Use Set
                    if (chb_CAN_Use.Checked && chb_PS_Use.Checked)
                    {
                        if (nud_CAN_Volt.Value > 0)
                        {
                            n_Step_Info.CAN_POWER_USE = true;
                            n_Step_Info.CAN_POWER_VOLT = (float)nud_CAN_Volt.Value;
                        }
                        else
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("BMS의 전원 설정 전압이 설정되지 않았습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("The BMS's power set voltage is not set.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            return;
                        }
                    }
                    else
                    {
                        n_Step_Info.CAN_POWER_USE = false;
                        n_Step_Info.CAN_POWER_VOLT = 0;
                    }
                    //-

                    if (chb_AUX_Use.Checked)
                    {
                        //+ Aux Use Set
                        if ((m_Cur_AUX_V_Val != null && m_Cur_AUX_V_Val.Count > 0) || (m_Cur_AUX_T_Val != null && m_Cur_AUX_T_Val.Count > 0))
                        {
                            n_Step_Info.AUX_USE = true;
                            n_Step_Info.AUX_File = m_Cur_AUX_File;
                        }
                        else
                        {
                            n_Step_Info.AUX_USE = false;
                            n_Step_Info.AUX_File = "";
                        }
                        //-

                        //+ Aux Voltage Use Index Set
                        if (m_Cur_AUX_V_Val != null && m_Cur_AUX_V_Val.Count > 0)
                        {
                            if (n_Step_Info.AUX_V_INDEX != null && n_Step_Info.AUX_V_INDEX.Count > 0)
                            {
                                n_Step_Info.AUX_V_INDEX.Clear();
                            }

                            for (int i = 0; i < m_Cur_AUX_V_Val[n_CurIndex].Count; i++)
                            {
                                if (m_Cur_AUX_V_Val[n_CurIndex][i].AUX_V_Recipe_Use)
                                {
                                    n_Step_Info.AUX_V_INDEX.Add(i);
                                }
                            }
                        }
                        else
                        {
                            n_Step_Info.AUX_V_INDEX = null;
                        }
                        //-

                        //+ Aux Temperature Use Index Set
                        if (m_Cur_AUX_T_Val != null && m_Cur_AUX_T_Val.Count > 0)
                        {
                            if (n_Step_Info.AUX_T_INDEX != null && n_Step_Info.AUX_T_INDEX.Count > 0)
                            {
                                n_Step_Info.AUX_T_INDEX.Clear();
                            }

                            for (int i = 0; i < m_Cur_AUX_T_Val[n_CurIndex].Count; i++)
                            {
                                if (m_Cur_AUX_T_Val[n_CurIndex][i].AUX_T_Recipe_Use)
                                {
                                    n_Step_Info.AUX_T_INDEX.Add(i);
                                }
                            }
                        }
                        else
                        {
                            n_Step_Info.AUX_T_INDEX = null;
                        }
                        //-
                    }
                    else
                    {
                        n_Step_Info.AUX_USE = false;
                        n_Step_Info.AUX_V_INDEX = null;
                        n_Step_Info.AUX_T_INDEX = null;
                    }

                    m_CurRecipeData.Step_List[n_CurIndex] = n_Step_Info;

                    //Ctrl_StepDetail_Forbid();

                    Display_Step(m_CurRecipeData);

                    Initialize_Edit();
                }
                else
                {
                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        MessageBox.Show("먼저 수정하실 Step 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        MessageBox.Show("First, please select the step you want to modify and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //-
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("먼저 수정하실 Schedule 선택 후 진행하여 주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("First, please select the schedule you want to modify and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void bt_Step_Det_Save_Click(object sender, EventArgs e)
        {
            if (m_bRecipe_Load)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                string n_sMsgBox = string.Empty;
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    n_sMsgBox = "수정하신 Step 정보를 저장 하시겠습니까?";
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    n_sMsgBox = "Do you want to save the modified Step information?";
                }
                //-

                if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string n_sSafty_Check_Msg = string.Empty;

                    if(!Check_Safty(out n_sSafty_Check_Msg))
                    {
                        MessageBox.Show(n_sSafty_Check_Msg, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int n_iStep_No = -1;
                    if (Check_Schedule(m_CurRecipeData, out n_iStep_No))
                    {
                        Recipe_Safety_Accept();

                        if(m_Cur_CAN_File != null && m_Cur_CAN_File.Length > 0)
                        {
                            m_CurRecipeData.MDBC_List = m_Cur_CAN;
                        }

                        //if (m_Cur_AUX_File != null && m_Cur_AUX_File.Length > 0)
                        //{
                        //    m_CurRecipeData.AUX_Volt_List = m_Cur_AUX_V_Val;
                        //    m_CurRecipeData.AUX_Temp_List = m_Cur_AUX_T_Val;
                        //}

                        if (m_Cur_AUX_V_Val != null && m_Cur_AUX_V_Val.Count > 0)
                        {
                            m_CurRecipeData.AUX_Volt_List = m_Cur_AUX_V_Val;
                        }

                        if (m_Cur_AUX_T_Val != null && m_Cur_AUX_T_Val.Count > 0)
                        {
                            m_CurRecipeData.AUX_Temp_List = m_Cur_AUX_T_Val;
                        }

                        m_CurRecipeData.Recipe_WriteVal(m_sLoadRecipe_Path);

                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("Schedule 저장이 완료되었습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("Saving Schedule is complete.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-
                    }
                    else
                    {
                        string n_sMSG = string.Empty;

                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            n_sMSG = "Cut-Off Move Step 정보가 잘못된 Step이 있습니다.\n"
                            + "확인 하시고 저장을 진행하여 주시길 바랍니다.\n\n"
                            + "확인 Step 번호 : " + n_iStep_No.ToString();
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            n_sMSG = "The Cut-Off Move Step information is incorrect.\n"
                            + "Please check and proceed with the save.\n\n"
                            + "Verification Step Number : " + n_iStep_No.ToString();
                        }
                        //-

                        MessageBox.Show(n_sMSG, "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private bool Check_Safty(out string n_sMsg)
        {
            n_sMsg = string.Empty;

            for (int i = 0; i < lv_Recipe_Safty.Items.Count; i++)
            {
                ListViewItem n_Item = lv_Recipe_Safty.Items[i];

                bool n_bUsed = n_Item.Checked;

                if (n_bUsed)
                {
                    double n_dVal_Min = 0f;
                    double n_dVal_Max = 0f;

                    double.TryParse(n_Item.SubItems[2].Text, out n_dVal_Min);
                    double.TryParse(n_Item.SubItems[4].Text, out n_dVal_Max);

                    if (n_dVal_Min >= n_dVal_Max)
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            n_sMsg = "Safty 조건 중 잘못 입력된 값이 있습니다.\n최대값 보다 최소값은 작아야 합니다.\n\n확인 후 진행하여 주시길 바랍니다.\n\n확인 필요 조건:" + n_Item.SubItems[1].Text;
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            n_sMsg = "The Safty condition contains an invalid value.\nThe minimum value must be less than the maximum value.\n\nPlease proceed after checking.\n\nCheck Requirements:" + n_Item.SubItems[1].Text;
                        }
                        //-
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Move Step 정보 저장 시 저장 할 정보가 정상적인지 확인 프로세스 돌림
        /// </summary>
        /// <param name="n_CurRecipeData">현재 저장 하려하는 Recipe 정보</param>
        /// <returns>Movve Step이 정상 여부</returns>
        private bool Check_Schedule(clsRecipeData n_CurRecipeData, out int n_iStep_No)
        {
            n_iStep_No = -1;

            for (int i = 0; i < n_CurRecipeData.Step_List.Count; i++)
            {
                // if(n_CurRecipeData.Step_List[i].Step_Type < 0)
                if (n_CurRecipeData.Step_List[i].Step_Type < STEP_TYPE.CYCLE_START)
                {                    
                    n_iStep_No = i + 1;
                    return false;
                }

                if((n_CurRecipeData.Step_List[i].Move_Step_Volt + 1) > n_CurRecipeData.Step_List.Count
                    || (n_CurRecipeData.Step_List[i].Move_Step_Curr + 1) > n_CurRecipeData.Step_List.Count
                    || (n_CurRecipeData.Step_List[i].Move_Step_Time + 1) > n_CurRecipeData.Step_List.Count
                    || (n_CurRecipeData.Step_List[i].Move_Step_Capa + 1) > n_CurRecipeData.Step_List.Count
                    || (n_CurRecipeData.Step_List[i].Move_Step_SOC_DOD + 1) > n_CurRecipeData.Step_List.Count)
                {
                    
                    n_iStep_No = i + 1;
                    return false;
                }
            }

            return true;
        }

        private void Recipe_Safety_Accept()
        {
            for (int i = 0; i < lv_Recipe_Safty.Items.Count; i++)
            {
                ListViewItem n_Item = lv_Recipe_Safty.Items[i];

                switch (i)
                {
                    case 0:     // Voltage
                        m_CurRecipeData.Volt_Use = n_Item.Checked;
                        float.TryParse( n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.Volt_Min );
                        float.TryParse( n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.Volt_Max );
                        break;
                    case 1:     // Current
                        m_CurRecipeData.Curr_Use = n_Item.Checked;
                        float.TryParse( n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.Curr_Min );
                        float.TryParse( n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.Curr_Max );
                        break;
                    case 2:     // Temp.
                        m_CurRecipeData.Temp_Use = n_Item.Checked;
                        float.TryParse(n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.Temp_Min);
                        float.TryParse(n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.Temp_Max);
                        break;
                    case 3:     // Chamber
                        m_CurRecipeData.Chamber_Use = n_Item.Checked;
                        float.TryParse(n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.Chamber_Min);
                        float.TryParse(n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.Chamber_Max);
                        break;
                    case 4:     // Chiller
                        m_CurRecipeData.Chiller_Use = n_Item.Checked;
                        float.TryParse(n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.Chiller_Min);
                        float.TryParse(n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.Chiller_Max);
                        break;
                    #region Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
                    //+ Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
                    //case 4:     // DAQ Voltage
                    //    m_CurRecipeData.DaqV_Use = n_Item.Checked;
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.DaqV_Min);
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.DaqV_Max);
                    //    break;
                    //case 5:     // DAQ Temp.
                    //    m_CurRecipeData.DaqT_Use = n_Item.Checked;
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.DaqT_Min);
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.DaqT_Max);
                    //    break;
                    //case 6:     // BMS SOC
                    //    m_CurRecipeData.BMSs_Use = n_Item.Checked;
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.BMSs_Min);
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.BMSs_Max);
                    //    break;
                    //case 7:     // BMS Voltage
                    //    m_CurRecipeData.BMSv_Use = n_Item.Checked;
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.BMSv_Min);
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.BMSv_Max);
                    //    break;
                    //case 8:     // BMS Temp.
                    //    m_CurRecipeData.BMSt_Use = n_Item.Checked;
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Min.Index].Text, out m_CurRecipeData.BMSt_Min);
                    //    float.TryParse(n_Item.SubItems[lv_Header_Safty_Max.Index].Text, out m_CurRecipeData.BMSt_Max);
                    //    break;
                    //-
                    #endregion
                }
            }
        }


        // -----------------------------------------
        // ghbbb2
        //---------
        // MBT
        // ------------------------------------------
        private void rdb_MBT_CheckedChanged(object sender, EventArgs e)
        {
            if(rdb_MBT.Checked)
            {
                tlp_Recipe_Step_Set_MBT.Visible = true;
                tlp_Recipe_Step_Set_MxZ.Visible = false;

                nud_MBT_Start_Freq.Enabled      = true;
                nud_MBT_End_Freq.Enabled        = true;
                cb_MBT_Range.Enabled            = true;
                cb_MBT_Density.Enabled          = true;
                cb_MBT_Delay.Enabled            = true;
                cb_MBT_Skip_Cycle.Enabled       = true;

                nud_MxZ_Start_Delay.Enabled     = false;
                cb_MxZ_Current.Enabled          = false;
                cb_MxZ_Density.Enabled          = false;
                cb_MxZ_Delay.Enabled            = false;
                cb_MxZ_Range_Freq.Enabled       = false;
                cb_MxZ_Single_Freq.Enabled      = false;
            }
        }


        // -----------------------------------------
        // ghbbb2
        //---------
        // MFZ
        // ------------------------------------------
        private void rdb_MxZ_CheckedChanged(object sender, EventArgs e)
        {
            if(rdb_MxZ.Checked)
            {
                tlp_Recipe_Step_Set_MBT.Visible = false;
                tlp_Recipe_Step_Set_MxZ.Visible = true;

                nud_MxZ_Start_Delay.Enabled     = true;
                cb_MxZ_Current.Enabled          = true;
                cb_MxZ_Density.Enabled          = true;
                cb_MxZ_Delay.Enabled            = true;
                cb_MxZ_Range_Freq.Enabled       = true;
                cb_MxZ_Single_Freq.Enabled      = false;

                nud_MBT_Start_Freq.Enabled      = false;
                nud_MBT_End_Freq.Enabled        = false;
                cb_MBT_Range.Enabled            = false;
                cb_MBT_Density.Enabled          = false;
                cb_MBT_Delay.Enabled            = false;
                cb_MBT_Skip_Cycle.Enabled       = false;
            }
        }

        /// <summary>
        /// [Add By LBG] 220503 : 안전 조건 설정 부분에서 전압과 전류 설정이 해지되지 않도록 수정
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lv_Recipe_Safty_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if(e.Item.Index == 0 || e.Item.Index == 1)
            {
                if(!e.Item.Checked)
                {
                    e.Item.Checked = true;
                }
            }
        }

        private void bt_Ext_CAN_Click(object sender, EventArgs e)
        {
            if (m_CurRecipeData != null)
            {
                int n_iCurStep_Idx = m_CurStepItem.Index;

                frmMDBC_CAN n_frmMDBC_CAN;

                if (m_CurRecipeData.CAN_SAFETY_INFO_LIST != null && m_CurRecipeData.CAN_SAFETY_INFO_LIST.Count > 0) // CAN 안전 조건이 설정되어 있는지 확인
                {
                    if (m_Cur_CAN.Count > 0)
                    {
                        if (m_Cur_CAN.ContainsKey(n_iCurStep_Idx))
                        {
                            if(m_CurRecipeData.Step_List[n_iCurStep_Idx].CAN_USE)
                            {
                                n_frmMDBC_CAN = new frmMDBC_CAN(m_MainFrame, m_Step_No, m_CurRecipeData, m_Cur_CAN, m_Cur_CAN_File, n_iCurStep_Idx);
                            }
                            else
                            {
                                m_Cur_CAN.Remove(n_iCurStep_Idx);
                                n_frmMDBC_CAN = new frmMDBC_CAN(m_MainFrame, m_Step_No, m_CurRecipeData, m_Cur_CAN, m_Cur_CAN_File, n_iCurStep_Idx, false);
                            }
                        }
                        else
                        {
                            n_frmMDBC_CAN = new frmMDBC_CAN(m_MainFrame, m_Step_No, m_CurRecipeData, m_Cur_CAN, m_Cur_CAN_File, n_iCurStep_Idx, false);
                        }
                    }
                    else
                    {
                        n_frmMDBC_CAN = new frmMDBC_CAN(m_MainFrame, m_Step_No, m_CurRecipeData, m_Cur_CAN, m_Cur_CAN_File, n_iCurStep_Idx, false);
                    }

                    n_frmMDBC_CAN.StartPosition = FormStartPosition.CenterParent;
                    DialogResult n_Dlg_Res = n_frmMDBC_CAN.ShowDialog();

                    if (n_Dlg_Res == DialogResult.OK)
                    {
                        m_Cur_CAN_File = n_frmMDBC_CAN.Get_CAN_File;

                        if (m_Cur_CAN.ContainsKey(n_iCurStep_Idx))
                        {
                            m_Cur_CAN[n_iCurStep_Idx] = n_frmMDBC_CAN.Get_CAN_Set;
                        }
                        else
                        {
                            m_Cur_CAN.Add(n_iCurStep_Idx, n_frmMDBC_CAN.Get_CAN_Set);
                        }

                        chb_CAN_Use.Checked = true;

                        //m_CurRecipeData.MDBC_List = m_Cur_CAN;
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        string n_sMsgBox = string.Empty;
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            chb_CAN_Use.Text = "적용된 CAN 설정이 있습니다.";
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            chb_CAN_Use.Text = "There are applied CAN settings.";
                        }
                        //-
                    }
                    else if (n_Dlg_Res == DialogResult.Cancel)
                    {
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            MessageBox.Show("CAN 정보 적용을 취소하셨습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            MessageBox.Show("You have cancelled the application of CAN information.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        //-

                        chb_CAN_Use.Checked = false;
                        chb_CAN_Use.Text = "적용된 CAN 설정이 없습니다.";
                        //+ Add by LBG - 230403 : 언어 변경 적용
                        string n_sMsgBox = string.Empty;
                        if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                        {
                            chb_CAN_Use.Text = "적용된 CAN 설정이 없습니다.";
                        }
                        else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                        {
                            chb_CAN_Use.Text = "No CAN settings applied.";
                        }

                        if (m_Cur_CAN.ContainsKey(n_iCurStep_Idx))
                        {
                            m_Cur_CAN.Remove(n_iCurStep_Idx);
                        }
                        //-
                    }
                }
                else
                {
                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        MessageBox.Show("설정된 CAN 안전 조건이 없습니다.\nCAN 안전 조건을 먼저 설정하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        MessageBox.Show("There are no CAN safety conditions set.\nPlease set the CAN safety conditions first.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //-
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("불러온 작업 정보가 없습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("No task information was retrieved.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void bt_Ext_AUX_Click(object sender, EventArgs e)
        {
            if (m_CurRecipeData != null)
            {
                int n_iCurStep_Idx = m_CurStepItem.Index;
                frmAUX_Use_Set n_frmAUX_Use_Set;

                if (m_CurRecipeData.AUX_Volt_List.Count > 0 || m_CurRecipeData.AUX_Temp_List.Count > 0)
                {
                    n_frmAUX_Use_Set = new frmAUX_Use_Set(m_MainFrame, m_Step_No, m_CurRecipeData, m_Cur_AUX_File, n_iCurStep_Idx);
                }
                else
                {
                    n_frmAUX_Use_Set = new frmAUX_Use_Set(m_MainFrame, m_Step_No, m_CurRecipeData, m_Cur_AUX_File, n_iCurStep_Idx, false);
                }

                n_frmAUX_Use_Set.CELL_BALANCE_VOLT_MIN          = m_CurRecipeData.Step_List[n_iCurStep_Idx].AUX_Balancing_Volt_Lower;
                n_frmAUX_Use_Set.CELL_BALANCE_VOLT_MAX          = m_CurRecipeData.Step_List[n_iCurStep_Idx].AUX_Balancing_Volt_Upper;
                n_frmAUX_Use_Set.CELL_BALANCE_VOLT_DEV_START    = m_CurRecipeData.Step_List[n_iCurStep_Idx].AUX_Balancing_Volt_Dev_Start;
                n_frmAUX_Use_Set.CELL_BALANCE_VOLT_DEV_END      = m_CurRecipeData.Step_List[n_iCurStep_Idx].AUX_Balancing_Volt_Dev_End;
                n_frmAUX_Use_Set.CELL_BALANCE_RESISTANCE        = (int)m_CurRecipeData.Step_List[n_iCurStep_Idx].AUX_Balancing_Volt_R_Type;

                DialogResult n_DlgRes = n_frmAUX_Use_Set.ShowDialog();

                if (n_DlgRes == DialogResult.OK)
                {
                    chb_AUX_Use.Checked = true;

                    m_Cur_AUX_File  = n_frmAUX_Use_Set.Get_AUX_File;

                    if(m_Cur_AUX_V_Val.ContainsKey(n_iCurStep_Idx))
                    {
                        m_Cur_AUX_V_Val[n_iCurStep_Idx] = n_frmAUX_Use_Set.Get_AUX_Volt;
                    }
                    else
                    {
                        m_Cur_AUX_V_Val.Add(n_iCurStep_Idx, n_frmAUX_Use_Set.Get_AUX_Volt);
                    }

                    Step_Info n_Info = m_CurRecipeData.Step_List[n_iCurStep_Idx];

                    n_Info.AUX_Balancing_Volt_Lower         = n_frmAUX_Use_Set.CELL_BALANCE_VOLT_MIN;
                    n_Info.AUX_Balancing_Volt_Upper         = n_frmAUX_Use_Set.CELL_BALANCE_VOLT_MAX;
                    n_Info.AUX_Balancing_Volt_Dev_Start     = n_frmAUX_Use_Set.CELL_BALANCE_VOLT_DEV_START;
                    n_Info.AUX_Balancing_Volt_Dev_End       = n_frmAUX_Use_Set.CELL_BALANCE_VOLT_DEV_END;
                    n_Info.AUX_Balancing_Volt_R_Type        = (BALANCING_RESISTER_TYPE)n_frmAUX_Use_Set.CELL_BALANCE_RESISTANCE;

                    m_CurRecipeData.Step_List[n_iCurStep_Idx] = n_Info;

                    if (m_Cur_AUX_T_Val.ContainsKey(n_iCurStep_Idx))
                    {
                        m_Cur_AUX_T_Val[n_iCurStep_Idx] = n_frmAUX_Use_Set.Get_AUX_Temp;
                    }
                    else
                    {
                        m_Cur_AUX_T_Val.Add(n_iCurStep_Idx, n_frmAUX_Use_Set.Get_AUX_Temp);
                    }
                }
                else if (n_DlgRes == DialogResult.Cancel)
                {
                    chb_AUX_Use.Checked = false;

                    m_Cur_AUX_File  = string.Empty;
                    m_Cur_AUX_V_Val.Remove(n_iCurStep_Idx);

                    Step_Info n_Info = m_CurRecipeData.Step_List[n_iCurStep_Idx];

                    n_Info.AUX_Balancing_Volt_Lower         = 0;
                    n_Info.AUX_Balancing_Volt_Upper         = 0;
                    n_Info.AUX_Balancing_Volt_Dev_Start     = 0;
                    n_Info.AUX_Balancing_Volt_Dev_End       = 0;
                    n_Info.AUX_Balancing_Volt_R_Type        = 0;

                    m_CurRecipeData.Step_List[n_iCurStep_Idx] = n_Info;

                    m_Cur_AUX_T_Val.Remove(n_iCurStep_Idx);
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("불러온 작업 정보가 없습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("No task information was retrieved.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }


        // -----------------------------------------
        // ghbbb2
        //---------
        // ACIA
        // ------------------------------------------
        private void ACIA_UI_Setting()
        {
            if (rdb_MBT.Checked)
            {
                nud_MBT_Start_Freq.Enabled      = true;
                nud_MBT_End_Freq.Enabled        = true;
                cb_MBT_Range.Enabled            = true;
                cb_MBT_Density.Enabled          = true;
                cb_MBT_Delay.Enabled            = true;
                cb_MBT_Skip_Cycle.Enabled       = true;

                lb_T_MBT_Start_Freq.Enabled     = true;
                lb_T_MBT_End_Freq.Enabled       = true;
                lb_T_MBT_Range.Enabled          = true;
                lb_T_MBT_Density.Enabled        = true;
                lb_T_MBT_Delay.Enabled          = true;
                lb_T_MBT_SkipCycle.Enabled      = true;
            }
            else
            {
                nud_MxZ_Start_Delay.Enabled     = true;
                cb_MxZ_Current.Enabled          = true;
                cb_MxZ_Density.Enabled          = true;
                cb_MxZ_Delay.Enabled            = true;
                cb_MxZ_Range_Freq.Enabled       = true;
                cb_MxZ_Single_Freq.Enabled      = false;

                lb_T_MxZ_Start_Delay.Enabled    = true;
                lb_T_MxZ_Current.Enabled        = true;
                lb_T_MxZ_Density.Enabled        = true;
                lb_T_MxZ_Delay.Enabled          = true;
                lb_T_MxZ_Range.Enabled          = true;
                lb_T_MxZ_Single.Enabled         = true;

            }
        }
        private void chb_ACIA_Use_CheckedChanged(object sender, EventArgs e)
        {
            ACIA_UI_Setting();
        }

        private void cb_MxZ_Range_Signal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cb_MxZ_Range_Freq.Text.Equals("Single"))
            {
                cb_MxZ_Single_Freq.Enabled        = true;
                cb_MxZ_Single_Freq.SelectedIndex  = 4;
            }
            else
            {
                cb_MxZ_Single_Freq.Enabled        = false;
                cb_MxZ_Single_Freq.SelectedIndex  = -1;
            }
        }

        private void bt_Pattern_Load_Click(object sender, EventArgs e)
        {
            OpenFileDialog n_dlg = new OpenFileDialog();
            n_dlg.Filter = "Pattern File (*.csv)|*.csv";

            if(n_dlg.ShowDialog() == DialogResult.OK)
            {
                //+ Add by LBG - 23.03.08 : Pattern File 선택 경로 임시 저장 Buffer
                //lb_Work_Pattern.Text = n_dlg.FileName;
                m_sPattern_Path_Buff = n_dlg.FileName;
                string[] n_sPattern_Splite = m_sPattern_Path_Buff.Split('\\');
                if(n_sPattern_Splite.Length > 0)
                {
                    lb_Work_Pattern.Text = n_sPattern_Splite[n_sPattern_Splite.Length - 1];
                }
                else
                {
                    lb_Work_Pattern.Text = m_sPattern_Path_Buff;
                }
                //-

                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("Pattern File 선택하셨습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("You have selected Pattern File.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("Pattern File 선택을 취소하셨습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("You have deselected the Pattern File.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                lb_Work_Pattern.Text = string.Empty;
                m_sPattern_Path_Buff = string.Empty;
            }
        }

        private void CheckedChanged(object sender, EventArgs e)
        {
            CheckBox n_CheckBox = (CheckBox)sender;

            int n_iStep_Index = m_CurStepItem.Index;

            if (n_CheckBox.Name.Equals(chb_Cut_Volt.Name))
            {
                if(n_CheckBox.Checked)
                {
                    nud_Cut_Volt_Upper.Value        = 0;
                    nud_Cut_Volt_Lower.Value        = 0;

                    int n_iStepType = cb_Step_Type.SelectedIndex;

                    if (n_iStepType == (int)STEP_TYPE.CHARGE)
                    {
                        nud_Cut_Volt_Upper.Enabled = true;
                        nud_Cut_Volt_Lower.Enabled = false;
                    }
                    else if(n_iStepType == (int)STEP_TYPE.DISCHARGE)
                    {
                        nud_Cut_Volt_Upper.Enabled = false;
                        nud_Cut_Volt_Lower.Enabled = true;
                    }
                    cb_Move_Step_Volt.Enabled = true;
                }
                else
                {
                    nud_Cut_Volt_Upper.Value        = 0;
                    nud_Cut_Volt_Lower.Value        = 0;
                    cb_Move_Step_Volt.SelectedIndex = -1;

                    nud_Cut_Volt_Upper.Enabled      = false;
                    nud_Cut_Volt_Lower.Enabled      = false;
                    cb_Move_Step_Volt.Enabled       = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Cut_Curr.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Cut_Curr.Value = 0;
                    
                    nud_Cut_Curr.Enabled = true;
                    cb_Move_Step_Curr.Enabled = true;
                }
                else
                {
                    nud_Cut_Curr.Value = 0;
                    cb_Move_Step_Curr.SelectedIndex = -1;

                    nud_Cut_Curr.Enabled = false;
                    cb_Move_Step_Curr.Enabled = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Cut_Time.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Cut_Time_Hour.Value         = 0;
                    nud_Cut_Time_Min.Value          = 0;
                    nud_Cut_Time_Sec.Value          = 0;

                    nud_Cut_Time_Hour.Enabled       = true;
                    nud_Cut_Time_Min.Enabled        = true;
                    nud_Cut_Time_Sec.Enabled        = true;

                    cb_Move_Step_Time.Enabled       = true;
                }
                else
                {
                    nud_Cut_Time_Hour.Value         = 0;
                    nud_Cut_Time_Min.Value          = 0;
                    nud_Cut_Time_Sec.Value          = 0;

                    cb_Move_Step_Time.SelectedIndex = -1;

                    nud_Cut_Time_Hour.Enabled       = false;
                    nud_Cut_Time_Min.Enabled        = false;
                    nud_Cut_Time_Sec.Enabled        = false;

                    cb_Move_Step_Time.Enabled       = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Cut_Capacity.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Cut_Capacity.Value          = 0;

                    nud_Cut_Capacity.Enabled        = true;
                    cb_Move_Step_Capa.Enabled       = true;
                }
                else
                {
                    nud_Cut_Capacity.Value          = 0;
                    cb_Move_Step_Capa.SelectedIndex = -1;

                    nud_Cut_Capacity.Enabled        = false;
                    cb_Move_Step_Capa.Enabled       = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Cut_SOC_DOD.Name))
            {
                if (n_CheckBox.Checked)
                {
                    cb_Cut_SOC_DOD_Step.SelectedIndex   = 0;
                    nud_Cut_SOC_DOD_Per.Value           = 0;
                    
                    cb_Cut_SOC_DOD_Step.Enabled         = true;
                    nud_Cut_SOC_DOD_Per.Enabled         = true;
                    cb_Move_Step_SOC_DOD.Enabled        = true;
                }
                else
                {
                    cb_Cut_SOC_DOD_Step.SelectedIndex   = -1;
                    nud_Cut_SOC_DOD_Per.Value           = 0;
                    cb_Move_Step_SOC_DOD.SelectedIndex  = -1;

                    cb_Cut_SOC_DOD_Step.Enabled         = false;
                    nud_Cut_SOC_DOD_Per.Enabled         = false;
                    cb_Move_Step_SOC_DOD.Enabled        = false;
                }
            }
            //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
            else if (n_CheckBox.Name.Equals(chb_Cut_Watt.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Cut_Watt.Value              = 0;

                    nud_Cut_Watt.Enabled            = true;
                    cb_Move_Step_Watt.Enabled       = true;
                }
                else
                {
                    nud_Cut_Watt.Value              = 0;
                    cb_Move_Step_Watt.SelectedIndex = -1;

                    nud_Cut_Watt.Enabled            = false;
                    cb_Move_Step_Watt.Enabled       = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Cut_Power.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Cut_Power.Value                 = 0;

                    nud_Cut_Power.Enabled               = true;
                    cb_Move_Step_Power.Enabled          = true;
                }
                else
                {
                    nud_Cut_Power.Value                 = 0;
                    cb_Move_Step_Power.SelectedIndex    = -1;

                    nud_Cut_Power.Enabled               = false;
                    cb_Move_Step_Power.Enabled          = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Cut_CV_Time.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Cut_CVTime_Hour.Value           = 0;
                    nud_Cut_CVTime_Min.Value            = 0;
                    nud_Cut_CVTime_Sec.Value            = 0;

                    nud_Cut_CVTime_Hour.Enabled         = true;
                    nud_Cut_CVTime_Min.Enabled          = true;
                    nud_Cut_CVTime_Sec.Enabled          = true;
                    cb_Move_Step_CV_Time.Enabled        = true;
                }
                else
                {
                    nud_Cut_CVTime_Hour.Value           = 0;
                    nud_Cut_CVTime_Min.Value            = 0;
                    nud_Cut_CVTime_Sec.Value            = 0;
                    cb_Move_Step_CV_Time.SelectedIndex  = -1;

                    nud_Cut_CVTime_Hour.Enabled         = false;
                    nud_Cut_CVTime_Min.Enabled          = false;
                    nud_Cut_CVTime_Sec.Enabled          = false;
                    cb_Move_Step_CV_Time.Enabled        = false;
                }
            }
            //+ Revision by LBG - 230410 : Step 안전 조건 추가
            else if (n_CheckBox.Name.Equals(chb_Step_Safety_Volt.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Step_Safety_Volt_Upper.Value        = 0;
                    nud_Step_Safety_Volt_Lower.Value        = 0;
                    nud_Step_Safety_Volt_Upper.BackColor    = Color.LightSteelBlue;
                    nud_Step_Safety_Volt_Lower.BackColor    = Color.LightSteelBlue;
                    nud_Step_Safety_Volt_Upper.Enabled      = true;
                    nud_Step_Safety_Volt_Lower.Enabled      = true;
                }
                else
                {
                    nud_Step_Safety_Volt_Upper.Value        = 0;
                    nud_Step_Safety_Volt_Lower.Value        = 0;
                    nud_Step_Safety_Volt_Upper.BackColor    = Color.White;
                    nud_Step_Safety_Volt_Lower.BackColor    = Color.White;
                    nud_Step_Safety_Volt_Upper.Enabled      = false;
                    nud_Step_Safety_Volt_Lower.Enabled      = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Step_Safety_Curr.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Step_Safety_Curr_Upper.Value        = 0;
                    nud_Step_Safety_Curr_Lower.Value        = 0;
                    nud_Step_Safety_Curr_Upper.BackColor    = Color.LightSteelBlue;
                    nud_Step_Safety_Curr_Lower.BackColor    = Color.LightSteelBlue;
                    nud_Step_Safety_Curr_Upper.Enabled      = true;
                    nud_Step_Safety_Curr_Lower.Enabled      = true;
                }
                else
                {
                    nud_Step_Safety_Curr_Upper.Value        = 0;
                    nud_Step_Safety_Curr_Lower.Value        = 0;
                    nud_Step_Safety_Curr_Upper.BackColor    = Color.White;
                    nud_Step_Safety_Curr_Lower.BackColor    = Color.White;
                    nud_Step_Safety_Curr_Upper.Enabled      = false;
                    nud_Step_Safety_Curr_Lower.Enabled      = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Step_Safety_Capa.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Step_Safety_Capa_Upper.Value        = 0;
                    nud_Step_Safety_Capa_Lower.Value        = 0;
                    nud_Step_Safety_Capa_Upper.BackColor    = Color.LightSteelBlue;
                    nud_Step_Safety_Capa_Lower.BackColor    = Color.LightSteelBlue;
                    nud_Step_Safety_Capa_Upper.Enabled      = true;
                    nud_Step_Safety_Capa_Lower.Enabled      = true;
                }
                else
                {
                    nud_Step_Safety_Capa_Upper.Value        = 0;
                    nud_Step_Safety_Capa_Lower.Value        = 0;
                    nud_Step_Safety_Capa_Upper.BackColor    = Color.White;
                    nud_Step_Safety_Capa_Lower.BackColor    = Color.White;
                    nud_Step_Safety_Capa_Upper.Enabled      = false;
                    nud_Step_Safety_Capa_Lower.Enabled      = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Step_Safety_Temp.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Step_Safety_Temp_Upper.Value        = 0;
                    nud_Step_Safety_Temp_Lower.Value        = 0;
                    nud_Step_Safety_Temp_Upper.BackColor    = Color.LightSteelBlue;
                    nud_Step_Safety_Temp_Lower.BackColor    = Color.LightSteelBlue;
                    nud_Step_Safety_Temp_Upper.Enabled      = true;
                    nud_Step_Safety_Temp_Lower.Enabled      = true;
                }
                else
                {
                    nud_Step_Safety_Temp_Upper.Value        = 0;
                    nud_Step_Safety_Temp_Lower.Value        = 0;
                    nud_Step_Safety_Temp_Upper.BackColor    = Color.White;
                    nud_Step_Safety_Temp_Lower.BackColor    = Color.White;
                    nud_Step_Safety_Temp_Upper.Enabled      = false;
                    nud_Step_Safety_Temp_Lower.Enabled      = false;
                }
            }
            //-

            //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
            else if (n_CheckBox.Name.Equals(chb_Chamber_Use.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Chamber_Temp.Value      = 0;
                    //nud_Chamber_Time.Value      = 0;

                    nud_Chamber_Temp.BackColor  = Color.LightSteelBlue;
                    //nud_Chamber_Time.BackColor  = Color.LightSteelBlue;
                    nud_Chamber_Temp.Enabled    = true;
                    //nud_Chamber_Time.Enabled    = true;

                    chb_Chamber_Work.BackColor  = Color.LightSteelBlue;
                    chb_Chamber_Work.Enabled    = true;

                    lb_T_Chamber_Temp.Enabled   = true;
                }
                else
                {
                    nud_Chamber_Temp.Value      = 0;
                    //nud_Chamber_Time.Value      = 0;

                    nud_Chamber_Temp.BackColor  = Color.White;
                    //nud_Chamber_Time.BackColor  = Color.White;
                    nud_Chamber_Temp.Enabled    = false;
                    //nud_Chamber_Time.Enabled    = false;

                    chb_Chamber_Work.BackColor  = Color.White;
                    chb_Chamber_Work.Enabled    = false;

                    lb_T_Chamber_Temp.Enabled   = false;
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Chiller_Use.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_Chiller_Temp.Value      = 0;
                    //nud_Chiller_Time.Value      = 0;
                    nud_Chiller_Temp.BackColor  = Color.LightSteelBlue;
                    nud_Chiller_LPM.BackColor   = Color.LightSteelBlue;
                    //nud_Chiller_Time.BackColor  = Color.LightSteelBlue;
                    nud_Chiller_Temp.Enabled    = true;
                    nud_Chiller_LPM.Enabled     = true;
                    //nud_Chiller_Time.Enabled    = true;

                    chb_Chiller_Work.BackColor  = Color.LightSteelBlue;
                    chb_Chiller_Work.Enabled    = true;

                    lb_T_Chiller_Temp.Enabled   = true;
                    lb_T_Chiller_LPM.Enabled    = true;
                }
                else
                {
                    nud_Chiller_Temp.Value      = 0;
                    //nud_Chiller_Time.Value      = 0;

                    nud_Chiller_Temp.BackColor  = Color.White;
                    nud_Chiller_LPM.BackColor   = Color.White;
                    //nud_Chiller_Time.BackColor  = Color.White;
                    nud_Chiller_Temp.Enabled    = false;
                    nud_Chiller_LPM.Enabled     = false;
                    //nud_Chiller_Time.Enabled    = false;

                    chb_Chiller_Work.BackColor  = Color.White;
                    chb_Chiller_Work.Enabled    = false;

                    lb_T_Chiller_Temp.Enabled   = false;
                    lb_T_Chiller_LPM.Enabled    = false;
                }
            }
            //else if (n_CheckBox.Name.Equals(chb_Chiller_Work.Name))
            //{
            //    if (n_CheckBox.Checked)
            //    {
            //        nud_Chiller_Range.Value     = 0;

            //        nud_Chiller_Range.BackColor = Color.LightSteelBlue;
            //        nud_Chiller_Range.Enabled   = true;
            //    }
            //    else
            //    {
            //        nud_Chiller_Range.Value     = 0;

            //        nud_Chiller_Range.BackColor = Color.White;
            //        nud_Chiller_Range.Enabled   = false;
            //    }
            //}
            else if (n_CheckBox.Name.Equals(chb_PS_Use.Name))
            {
                if (n_CheckBox.Checked)
                {
                    nud_CAN_Volt.Value          = 0;

                    lb_T_CAN_Volt.BackColor     = Color.LightSteelBlue;
                    nud_CAN_Volt.BackColor      = Color.LightSteelBlue;
                    lb_T_CAN_Volt.Enabled       = true;
                    nud_CAN_Volt.Enabled        = true;
                }
                else
                {
                    nud_CAN_Volt.Value          = 0;

                    lb_T_CAN_Volt.BackColor     = Color.White;
                    nud_CAN_Volt.BackColor      = Color.White;
                    lb_T_CAN_Volt.Enabled       = false;
                    nud_CAN_Volt.Enabled        = false;
                }
            }
            //-

            //+ Add by LBG - 230425 : CAN 및 AUX 기준값 설정 사용 정의
            // BMS V
            else if (n_CheckBox.Name.Equals(chb_Source_Volt_BMS.Name))
            {
                if (n_CheckBox.Checked)
                {
                    if (m_bDisp_BMS_V == false)
                    {
                        if (chb_Source_Volt_AUX.Checked)
                        {
                            string n_sMsg = string.Empty;

                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                n_sMsg = "AUX 기준으로 설정되어 있습니다.\nAUX 설정을 해제하고 BMS 정보로 변경하시겠습니까?";
                            }
                            else
                            {
                                n_sMsg = "It is set to AUX criteria.\nAre you sure you want to turn off AUX and change it to BMS information?";
                            }

                            if (MessageBox.Show(n_sMsg, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                            {
                                n_CheckBox.Checked = false;
                                return;
                            }
                            else
                            {
                                chb_Source_Volt_AUX.Checked = false;
                            }
                        }

                        if (m_CurRecipeData.CAN_SAFETY_INFO_LIST != null && m_CurRecipeData.CAN_SAFETY_INFO_LIST.Count > 0)
                        {
                            frmCAN_Source_Set n_SourSet = new frmCAN_Source_Set(m_MainFrame, m_CurRecipeData, 0);

                            if (n_SourSet.ShowDialog() == DialogResult.OK)
                            {
                                CAN_Safety_Info n_Info = n_SourSet.CAN_SIGNAL_SET;

                                m_BMS_Work_Info_V.BMS_Name = n_Info.Signal_Name;
                                m_BMS_Work_Info_V.BMS_Addr = n_Info.Signal_Addr;
                                m_BMS_Work_Info_V.BMS_SBit = n_Info.Signal_SBit;
                                m_BMS_Work_Info_V.BMS_Size = n_Info.Signal_Size;
                                m_BMS_Work_Info_V.BMS_ByteOrder = n_Info.Signal_ByteOrder;
                                m_BMS_Work_Info_V.BMS_Type = n_Info.Signal_Type;
                                m_BMS_Work_Info_V.BMS_Factor = n_Info.Signal_Factor;
                                m_BMS_Work_Info_V.BMS_Offset = n_Info.Signal_Offset;
                                m_BMS_Work_Info_V.BMS_Min = n_Info.Signal_Min;
                                m_BMS_Work_Info_V.BMS_Max = n_Info.Signal_Max;
                                m_BMS_Work_Info_V.BMS_Unit = n_Info.Signal_Unit;
                                m_BMS_Work_Info_V.BMS_Comment = n_Info.Signal_Comment;
                                m_BMS_Work_Info_V.BMS_Safty_Upper = n_Info.CAN_Safty_Upper;
                                m_BMS_Work_Info_V.BMS_Safty_Lower = n_Info.CAN_Safty_Lower;
                                m_BMS_Work_Info_V.BMS_Cut_Upper = n_Info.CAN_Cut_Upper;
                                m_BMS_Work_Info_V.BMS_Cut_Lower = n_Info.CAN_Cut_Lower;
                                m_BMS_Work_Info_V.BMS_CODE_NO = n_Info.CODE_NO;
                                m_BMS_Work_Info_V.BMS_CODE_Name = n_Info.CODE_Name;
                                m_BMS_Work_Info_V.BMS_CODE_Desc = n_Info.CODE_Desc;
                            }
                            else
                            {
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("설정 선택을 취소하셨습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("You have cleared the settings.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }

                                n_CheckBox.Checked = false;
                            }
                        }
                        else
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("설정된 CAN Safety 정보가 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("No CAN safety information set.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            n_CheckBox.Checked = false;
                        }
                    }
                    else
                    {
                        m_bDisp_BMS_V = false;
                    }
                }
                else
                {
                    m_BMS_Work_Info_V.Reset();
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Source_Power_BMS.Name))
            {
                if (n_CheckBox.Checked)
                {
                    if (m_bDisp_BMS_P == false)
                    {
                        if (m_CurRecipeData.CAN_SAFETY_INFO_LIST != null && m_CurRecipeData.CAN_SAFETY_INFO_LIST.Count > 0)
                        {
                            frmCAN_Source_Set n_SourSet = new frmCAN_Source_Set(m_MainFrame, m_CurRecipeData, 1);

                            if (n_SourSet.ShowDialog() == DialogResult.OK)
                            {
                                CAN_Safety_Info n_Info = n_SourSet.CAN_SIGNAL_SET;

                                m_BMS_Work_Info_P.BMS_Name = n_Info.Signal_Name;
                                m_BMS_Work_Info_P.BMS_Addr = n_Info.Signal_Addr;
                                m_BMS_Work_Info_P.BMS_SBit = n_Info.Signal_SBit;
                                m_BMS_Work_Info_P.BMS_Size = n_Info.Signal_Size;
                                m_BMS_Work_Info_P.BMS_ByteOrder = n_Info.Signal_ByteOrder;
                                m_BMS_Work_Info_P.BMS_Type = n_Info.Signal_Type;
                                m_BMS_Work_Info_P.BMS_Factor = n_Info.Signal_Factor;
                                m_BMS_Work_Info_P.BMS_Offset = n_Info.Signal_Offset;
                                m_BMS_Work_Info_P.BMS_Min = n_Info.Signal_Min;
                                m_BMS_Work_Info_P.BMS_Max = n_Info.Signal_Max;
                                m_BMS_Work_Info_P.BMS_Unit = n_Info.Signal_Unit;
                                m_BMS_Work_Info_P.BMS_Comment = n_Info.Signal_Comment;
                                m_BMS_Work_Info_P.BMS_Safty_Upper = n_Info.CAN_Safty_Upper;
                                m_BMS_Work_Info_P.BMS_Safty_Lower = n_Info.CAN_Safty_Lower;
                                m_BMS_Work_Info_P.BMS_Cut_Upper = n_Info.CAN_Cut_Upper;
                                m_BMS_Work_Info_P.BMS_Cut_Lower = n_Info.CAN_Cut_Lower;
                                m_BMS_Work_Info_P.BMS_CODE_NO = n_Info.CODE_NO;
                                m_BMS_Work_Info_P.BMS_CODE_Name = n_Info.CODE_Name;
                                m_BMS_Work_Info_P.BMS_CODE_Desc = n_Info.CODE_Desc;
                            }
                            else
                            {
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("설정 선택을 취소하셨습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("You have cleared the settings.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }

                                n_CheckBox.Checked = false;
                            }
                        }
                        else
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("설정된 CAN Safety 정보가 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("No CAN safety information set.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            n_CheckBox.Checked = false;
                        }
                    }
                    else
                    {
                        m_bDisp_BMS_P = false;
                    }
                }
                else
                {
                    m_BMS_Work_Info_P.Reset();
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Source_Current_BMS.Name))
            {
                if (n_CheckBox.Checked)
                {
                    if (m_bDisp_BMS_C == false)
                    {
                        if (m_CurRecipeData.CAN_SAFETY_INFO_LIST != null && m_CurRecipeData.CAN_SAFETY_INFO_LIST.Count > 0)
                        {
                            frmCAN_Source_Set n_SourSet = new frmCAN_Source_Set(m_MainFrame, m_CurRecipeData, 1);

                            if (n_SourSet.ShowDialog() == DialogResult.OK)
                            {
                                CAN_Safety_Info n_Info = n_SourSet.CAN_SIGNAL_SET;

                                m_BMS_Work_Info_C.BMS_Name = n_Info.Signal_Name;
                                m_BMS_Work_Info_C.BMS_Addr = n_Info.Signal_Addr;
                                m_BMS_Work_Info_C.BMS_SBit = n_Info.Signal_SBit;
                                m_BMS_Work_Info_C.BMS_Size = n_Info.Signal_Size;
                                m_BMS_Work_Info_C.BMS_ByteOrder = n_Info.Signal_ByteOrder;
                                m_BMS_Work_Info_C.BMS_Type = n_Info.Signal_Type;
                                m_BMS_Work_Info_C.BMS_Factor = n_Info.Signal_Factor;
                                m_BMS_Work_Info_C.BMS_Offset = n_Info.Signal_Offset;
                                m_BMS_Work_Info_C.BMS_Min = n_Info.Signal_Min;
                                m_BMS_Work_Info_C.BMS_Max = n_Info.Signal_Max;
                                m_BMS_Work_Info_C.BMS_Unit = n_Info.Signal_Unit;
                                m_BMS_Work_Info_C.BMS_Comment = n_Info.Signal_Comment;
                                m_BMS_Work_Info_C.BMS_Safty_Upper = n_Info.CAN_Safty_Upper;
                                m_BMS_Work_Info_C.BMS_Safty_Lower = n_Info.CAN_Safty_Lower;
                                m_BMS_Work_Info_C.BMS_Cut_Upper = n_Info.CAN_Cut_Upper;
                                m_BMS_Work_Info_C.BMS_Cut_Lower = n_Info.CAN_Cut_Lower;
                                m_BMS_Work_Info_C.BMS_CODE_NO = n_Info.CODE_NO;
                                m_BMS_Work_Info_C.BMS_CODE_Name = n_Info.CODE_Name;
                                m_BMS_Work_Info_C.BMS_CODE_Desc = n_Info.CODE_Desc;
                            }
                            else
                            {
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("설정 선택을 취소하셨습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("You have cleared the settings.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }

                                n_CheckBox.Checked = false;
                            }
                        }
                        else
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("설정된 CAN Safety 정보가 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("No CAN safety information set.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            n_CheckBox.Checked = false;
                        }
                    }
                    else
                    {
                        m_bDisp_BMS_C = false;
                    }
                }
                else
                {
                    m_BMS_Work_Info_C.Reset();
                }
            }
            else if (n_CheckBox.Name.Equals(chb_Source_Volt_AUX.Name))
            {
                if (n_CheckBox.Checked)
                {
                    if (m_bDisp_AUX_V == false)
                    {
                        if (chb_Source_Volt_BMS.Checked)
                        {
                            string n_sMsg = string.Empty;

                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                n_sMsg = "BMS 기준으로 설정되어 있습니다.\nBMS 설정을 해제하고 AUX 정보로 변경하시겠습니까?";
                            }
                            else
                            {
                                n_sMsg = "It is set to BMS criteria.\nAre you sure you want to turn off BMS and change it to AUX information?";
                            }

                            if (MessageBox.Show(n_sMsg, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                            {
                                n_CheckBox.Checked = false;
                                return;
                            }
                            else
                            {
                                chb_Source_Volt_BMS.Checked = false;
                            }
                        }

                        if (m_CurRecipeData.AUX_Volt_List.ContainsKey(n_iStep_Index)
                            && m_CurRecipeData.AUX_Volt_List[n_iStep_Index] != null
                            && m_CurRecipeData.AUX_Volt_List.Count > 0)
                        {
                            frmAUX_Source_Set n_SourSet = new frmAUX_Source_Set(m_MainFrame, m_CurRecipeData, n_iStep_Index);

                            if (n_SourSet.ShowDialog() == DialogResult.OK)
                            {
                                AUX_Volt_Recipe n_Info = n_SourSet.AUX_SOURCE_SET;

                                m_AUX_Work_Info_V.AUX_Idx = n_Info.AUX_V_Recipe_Idx;
                                m_AUX_Work_Info_V.AUX_Name = n_Info.AUX_V_Recipe_Name;
                                m_AUX_Work_Info_V.AUX_Upper = n_Info.AUX_V_Recipe_Upper;
                                m_AUX_Work_Info_V.AUX_Lower = n_Info.AUX_V_Recipe_Lower;
                            }
                            else
                            {
                                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                                {
                                    MessageBox.Show("설정 선택을 취소하셨습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                                {
                                    MessageBox.Show("You have cleared the settings.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }

                                n_CheckBox.Checked = false;
                            }
                        }
                        else
                        {
                            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                            {
                                MessageBox.Show("설정된 AUX 정보가 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                            {
                                MessageBox.Show("No AUX information set.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            n_CheckBox.Checked = false;
                        }
                    }
                    else
                    {
                        m_bDisp_AUX_V = false;
                    }
                }
                else
                {
                    m_AUX_Work_Info_V.Reset();
                }
            }
            else if (n_CheckBox.Name.Equals(chb_CAN_Use.Name))
            {
                if (n_CheckBox.Checked)
                {
                    chb_PS_Use.BackColor        = Color.LightSteelBlue;
                    chb_PS_Use.Enabled          = true;
                }
                else
                {
                    chb_PS_Use.BackColor        = Color.White;
                    chb_PS_Use.Enabled          = false;
                }
            }
            //-
        }

        private void rdb_DOD_CheckedChanged(object sender, EventArgs e)
        {
            if(rdb_DOD.Checked)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("DOD종료 :", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("DOD Stop :", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("SOC종료 :", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("SOC Stop :", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void cb_Step_Type_DrawItem(object sender, DrawItemEventArgs e)
        {
            bool disabled = false;

            if (e.Index >= 0)
            {
                if (disableItems != null)
                {
                    if (disableItems.Count > 0)
                    {
                        for (int i = 0; i < disableItems.Count; i++)
                        {
                            // if (e.Index == disableItems[i])
                            if (cb_Step_Type.Items[e.Index].ToString() == disableItems[i])
                            {
                                disabled = true;
                                break;
                            }
                        }

                        if (disabled)
                        {
                            e.Graphics.DrawString(cb_Step_Type.Items[e.Index].ToString(), dispFT, Brushes.AliceBlue, e.Bounds);
                        }
                        else
                        {
                            e.Graphics.DrawString(cb_Step_Type.Items[e.Index].ToString(), dispFT, Brushes.Gainsboro, e.Bounds);
                        }
                    }
                }

                if (!disabled)
                {
                    e.DrawBackground();
                    e.Graphics.DrawString(cb_Step_Type.Items[e.Index].ToString(), dispFT, Brushes.Black, e.Bounds);
                    e.DrawFocusRectangle();
                }
            }
        }

        private void bt_Logging_Set_Click(object sender, EventArgs e)
        {
            //+ Add by LBG - 230403 : 언어 변경 적용
            string n_sMsgBox = string.Empty;
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_sMsgBox = "전 Step에 현재 설정한 기록 시간을 적용하시겠습니까?";
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_sMsgBox = "Do you want to apply the current recording time to the previous step?";
            }
            //-

            if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                for (int i = 0; i < m_CurRecipeData.Step_List.Count; i++)
                {
                    Step_Info n_StepInfo = m_CurRecipeData.Step_List[i];
                    STEP_TYPE n_StepType = n_StepInfo.Step_Type;

                    if (n_StepType != STEP_TYPE.PAUSE
                        && n_StepType != STEP_TYPE.READY
                        && n_StepType != STEP_TYPE.NONE
                        && n_StepType != STEP_TYPE.ACIA
                        && n_StepType != STEP_TYPE.CYCLE_START
                        && n_StepType != STEP_TYPE.CYCLE_END
                        && n_StepType != STEP_TYPE.WORK_END)
                    {
                        if (nud_Logging_Time.Value > 0)
                        {
                            n_StepInfo.Logging_Time = (int)nud_Logging_Time.Value;
                            m_CurRecipeData.Step_List[i] = n_StepInfo;
                        }
                    }
                }
            }
        }

        private void bt_Safety_CAN_MDBC_Load_Click(object sender, EventArgs e)
        {
            if (m_CurRecipeData != null)
            {
                frmMDBC_CAN_Safety n_frmMDBC_CAN_Safety = new frmMDBC_CAN_Safety(m_MainFrame, m_CurRecipeData);

                n_frmMDBC_CAN_Safety.StartPosition = FormStartPosition.CenterParent;

                DialogResult n_DlgRes = n_frmMDBC_CAN_Safety.ShowDialog();

                if (n_DlgRes == DialogResult.OK)
                {
                    m_Cur_CAN_File = n_frmMDBC_CAN_Safety.Get_CAN_File;
                    m_CurRecipeData.CAN_SAFETY_INFO_LIST = n_frmMDBC_CAN_Safety.Get_CAN_Safety_Info;

                    lb_T_Safety_CAN_File.Enabled = true;
                    lb_T_Safety_CAN_File.BackColor = Color.LightSteelBlue;

                    lb_V_Safety_CAN_File.Enabled = true;
                    lb_V_Safety_CAN_File.BackColor = Color.White;
                    lb_V_Safety_CAN_File.Text = m_Cur_CAN_File;
                }
                else if(n_DlgRes == DialogResult.Cancel)
                {
                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        MessageBox.Show("CAN 정보 적용을 취소하셨습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        MessageBox.Show("You have cancelled the application of CAN information.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //-

                    lb_T_Safety_CAN_File.Enabled = false;
                    lb_T_Safety_CAN_File.BackColor = Color.White;

                    lb_V_Safety_CAN_File.Enabled = false;
                    lb_V_Safety_CAN_File.BackColor = Color.LightGray;
                    lb_V_Safety_CAN_File.Text = string.Empty;
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("불러온 작업 정보가 없습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("No task information was retrieved.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-

                lb_T_Safety_CAN_File.Enabled = false;
                lb_T_Safety_CAN_File.BackColor = Color.White;

                lb_V_Safety_CAN_File.Enabled = false;
                lb_V_Safety_CAN_File.BackColor = Color.LightGray;
                lb_V_Safety_CAN_File.Text = string.Empty;
            }
        }

        private void Initialize_Edit()
        {
            #region Initializer Color & Value
            // Step Type
            cb_Step_Type.BackColor                  = Color.Gainsboro;
            cb_Step_Type.Enabled                    = false;
            cb_Step_Type.SelectedIndex              = -1;

            // Step Mode
            cb_Step_Mode.SelectedIndex              = -1;

            // Cycler
            nud_Work_CV.Value                       = 0;
            nud_Work_CP.Value                       = 0;
            nud_Work_CR.Value                       = 0;
            nud_Work_CC.Value                       = 0;

            // BMS & AUX Source
            chb_Source_Volt_BMS.Checked             = false;
            chb_Source_Power_BMS.Checked            = false;
            chb_Source_Current_BMS.Checked          = false;
            chb_Source_Volt_AUX.Checked             = false;

            m_BMS_Work_Info_V.Reset();
            m_BMS_Work_Info_P.Reset();
            m_BMS_Work_Info_C.Reset();
            m_AUX_Work_Info_V.Reset();

            // ACIA
            chb_ACIA_Use.Checked                    = false;

            // MBT
            nud_MBT_Start_Freq.Value                = 0;
            nud_MBT_End_Freq.Value                  = 0;

            cb_MBT_Range.SelectedIndex              = -1;
            cb_MBT_Density.SelectedIndex            = -1;
            cb_MBT_Delay.SelectedIndex              = -1;
            cb_MBT_Skip_Cycle.SelectedIndex         = -1;

            // MxZ
            nud_MxZ_Start_Delay.Value               = 0;
            cb_MxZ_Current.SelectedIndex            = -1;
            cb_MxZ_Density.SelectedIndex            = -1;
            cb_MxZ_Delay.SelectedIndex              = -1;
            cb_MxZ_Range_Freq.SelectedIndex         = -1;
            cb_MxZ_Single_Freq.SelectedIndex        = -1;

            // Pattern
            lb_Work_Pattern.Text                    = string.Empty;

            // Cut-Off
            // Voltage
            nud_Cut_Volt_Upper.Value                = 0;
            nud_Cut_Volt_Lower.Value                = 0;
            cb_Move_Step_Volt.SelectedIndex         = -1;

            // Current
            nud_Cut_Curr.Value                      = 0;
            cb_Move_Step_Curr.SelectedIndex         = -1;

            // Time
            nud_Cut_Time_Hour.Value                 = 0;
            nud_Cut_Time_Min.Value                  = 0;
            nud_Cut_Time_Sec.Value                  = 0;
            cb_Move_Step_Time.SelectedIndex         = -1;

            // Capacity
            nud_Cut_Capacity.Value                  = 0;
            cb_Move_Step_Capa.SelectedIndex         = -1;

            // DOD
            cb_Cut_SOC_DOD_Step.SelectedIndex       = -1;
            nud_Cut_SOC_DOD_Per.Value               = 0;
            cb_Move_Step_SOC_DOD.SelectedIndex      = -1;

            // WattHour
            nud_Cut_Watt.Value                      = 0;
            cb_Move_Step_Watt.SelectedIndex         = -1;

            // Power
            nud_Cut_Power.Value                     = 0;
            cb_Move_Step_Power.SelectedIndex        = -1;

            // CV Time
            nud_Cut_CVTime_Hour.Value               = 0;
            nud_Cut_CVTime_Min.Value                = 0;
            nud_Cut_CVTime_Sec.Value                = 0;
            cb_Move_Step_CV_Time.SelectedIndex      = -1;

            //+ Revision by LBG - 230410 : Chamber & Chiller 동작 조건 추가
            chb_Chamber_Use.Checked                 = false;
            nud_Chamber_Temp.Value                  = 0;
            //nud_Chamber_Time.Value                  = 0;
            chb_Chamber_Work.Checked                = false;

            chb_Chiller_Use.Checked                 = false;
            nud_Chiller_Temp.Value                  = 0;
            nud_Chiller_LPM.Value                   = 0;
            //nud_Chiller_Time.Value                  = 0;
            chb_Chiller_Work.Checked                = false;
            //nud_Chiller_Range.Value                 = 0;
            //-

            // Logging
            nud_Logging_Time.Value                  = 1000;
            nud_Logging_Time_Volt.Value             = 0;
            nud_Logging_Time_Temp.Value             = 0;
            nud_Cycle_Cnt.Value                     = 0;
            nud_Logging_Time_Curr.Value             = 0;

            //+ Revision by LBG - 230410 : Step 안전 조건 추가
            // Step Safety
            chb_Step_Safety_Volt.Checked            = false;
            nud_Step_Safety_Volt_Upper.Value        = 0;
            nud_Step_Safety_Volt_Lower.Value        = 0;
            chb_Step_Safety_Curr.Checked            = false;
            nud_Step_Safety_Curr_Upper.Value        = 0;
            nud_Step_Safety_Curr_Lower.Value        = 0;
            chb_Step_Safety_Capa.Checked            = false;
            nud_Step_Safety_Capa_Upper.Value        = 0;
            nud_Step_Safety_Capa_Lower.Value        = 0;
            chb_Step_Safety_Temp.Checked            = false;
            nud_Step_Safety_Temp_Upper.Value        = 0;
            nud_Step_Safety_Temp_Lower.Value        = 0;
            //-
            #endregion

            chb_PS_Use.Checked                      = false;

            nud_CAN_Volt.Value                      = 0;
            nud_CAN_Volt.Enabled                    = false;
        }

        private void txt_Safty_Input_Leave(object sender, EventArgs e)
        {
            txt_Safty_Input.Text = "";
            txt_Safty_Input.Visible = false;
        }

        private void txt_Safty_Input_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
