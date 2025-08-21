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
using System.Text.RegularExpressions;

namespace ABT
{
    public partial class frmAUX_Use_Set : Form
    {
        Mainframe m_MainFrame;

        List<string> m_Step_No;

        clsRecipeData m_CurRecipeData;

        bool m_bExist_AUX_Set_Recipe;

        string m_sAUX_Root_Path;
        string m_sAUX_Set_File;

        int m_iStep_Index;

        clsAUX_Mgr m_clsAUX_Mgr;

        ListViewItem.ListViewSubItem m_CurSubItem_V;
        ListViewItem.ListViewSubItem m_CurSubItem_T;

        bool m_bIsEdit;

        List<AUX_Volt_Recipe> m_Cur_AUX_V_Val;
        List<AUX_Temp_Recipe> m_Cur_AUX_T_Val;

        public List<AUX_Volt_Recipe> Get_AUX_Volt
        {
            get { return m_Cur_AUX_V_Val; }
        }

        public List<AUX_Temp_Recipe> Get_AUX_Temp
        {
            get { return m_Cur_AUX_T_Val; }
        }

        public string Get_AUX_File
        {
            get { return m_sAUX_Set_File; }
        }

        float m_Cell_Balance_Volt_Min       = 0;
        float m_Cell_Balance_Volt_Max       = 0;
        float m_Cell_Balance_Volt_Dev_Start = 0;
        float m_Cell_Balance_Volt_Dev_End   = 0;

        int m_Cell_Balance_Resistance       = 0;

        public float CELL_BALANCE_VOLT_MIN
        {
            set
            {
                m_Cell_Balance_Volt_Min = value;
            }
            get
            {
                return m_Cell_Balance_Volt_Min;
            }
        }

        public float CELL_BALANCE_VOLT_MAX
        {
            set
            {
                m_Cell_Balance_Volt_Max = value;
            }
            get
            {
                return m_Cell_Balance_Volt_Max;
            }
        }

        public float CELL_BALANCE_VOLT_DEV_START
        {
            set
            {
                m_Cell_Balance_Volt_Dev_Start = value;
            }
            get
            {
                return m_Cell_Balance_Volt_Dev_Start;
            }
        }

        public float CELL_BALANCE_VOLT_DEV_END
        {
            set
            {
                m_Cell_Balance_Volt_Dev_End = value;
            }
            get
            {
                return m_Cell_Balance_Volt_Dev_End;
            }
        }

        public int CELL_BALANCE_RESISTANCE
        {
            set
            {
                m_Cell_Balance_Resistance = value;
            }
            get
            {
                return m_Cell_Balance_Resistance;
            }
        }

        public frmAUX_Use_Set(Mainframe n_MainFrame, List<string> n_Step_No, clsRecipeData n_CurRecipeData, string n_sFileName, int n_iStep_Index, bool n_bExist_AUX_Set = true)
        {
            InitializeComponent();

            m_MainFrame             = n_MainFrame;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-

            m_Step_No = n_Step_No;
            m_CurRecipeData         = n_CurRecipeData;
            m_bExist_AUX_Set_Recipe = n_bExist_AUX_Set;

            m_sAUX_Root_Path        = m_MainFrame.Get_StartPath + "\\External\\";

            m_iStep_Index           = n_iStep_Index;

            if (n_sFileName != null)
            {
                m_sAUX_Set_File     = n_sFileName;
            }
            else
            {
                m_sAUX_Set_File     = string.Empty;
            }

            m_clsAUX_Mgr            = new clsAUX_Mgr();

            m_bIsEdit               = false;
        }

        private void frmAUX_Use_Set_Load(object sender, EventArgs e)
        {
            Set_Step_No();

            if (m_CurRecipeData.Step_List[m_iStep_Index].AUX_USE)
            {
                if (m_bExist_AUX_Set_Recipe)
                {
                    if (m_sAUX_Set_File != null && m_sAUX_Set_File.Length > 0)
                    {
                        lb_AUX_File_Name.Text = m_sAUX_Set_File;
                    }

                    if (m_CurRecipeData != null && m_CurRecipeData.AUX_Volt_List.Count > 0)
                    {
                        Disp_AUX_Volt_Recipe();
                    }

                    if (m_CurRecipeData != null && m_CurRecipeData.AUX_Temp_List.Count > 0)
                    {
                        Disp_AUX_Temp_Recipe();
                    }

                    lv_AUX_Volt.Enabled = true;
                    lv_AUX_Temp.Enabled = true;

                    chb_AUX_V.Enabled = true;
                    chb_AUX_T.Enabled = true;

                    Disp_Cell_Balance_Value();
                }
            }
        }

        private void Set_Step_No()
        {
            if(m_Step_No != null && m_Step_No.Count > 0)
            {
                cb_AUX_V_Step.Items.AddRange(m_Step_No.ToArray());
                cb_AUX_T_Step.Items.AddRange(m_Step_No.ToArray());
            }
        }

        private void Disp_AUX_Volt_Recipe()
        {
            if(lv_AUX_Volt.Items.Count > 0)
            {
                lv_AUX_Volt.Items.Clear();
            }

            List<ListViewItem> n_Item_List = new List<ListViewItem>();

            for (int i = 0; i < m_CurRecipeData.AUX_Volt_List[m_iStep_Index].Count; i++)
            {
                AUX_Volt_Recipe n_Info = m_CurRecipeData.AUX_Volt_List[m_iStep_Index][i];

                ListViewItem n_Item = new ListViewItem();

                n_Item.Checked = n_Info.AUX_V_Recipe_Use;
                n_Item.SubItems.Add((n_Info.AUX_V_Recipe_Idx + 1).ToString());
                n_Item.SubItems.Add(n_Info.AUX_V_Recipe_Name);
                
                n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_V_Recipe_Lower));
                n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_V_Recipe_Upper));

                string n_sMoveStep = string.Empty;

                if(n_Info.AUX_V_Recipe_Step == -1)
                {
                    n_sMoveStep = m_Step_No[0];
                }
                else
                {
                    for (int k = 0; k < m_Step_No.Count; k++)
                    {
                        int n_iStep_Val = -1;

                        int.TryParse(Regex.Replace(m_Step_No[k], @"\D", ""), out n_iStep_Val);

                        if((n_iStep_Val - 1) == n_Info.AUX_V_Recipe_Step)
                        {
                            n_sMoveStep = m_Step_No[k];
                            break;
                        }
                    }
                }

                n_Item.SubItems.Add(n_sMoveStep);

                if(n_Info.AUX_V_Recipe_Balance)
                {
                    n_Item.SubItems.Add("O");
                }
                else
                {
                    n_Item.SubItems.Add("X");
                }
                //n_Item.SubItems.Add("None");

                n_Item_List.Add(n_Item);
            }

            lv_AUX_Volt.Items.AddRange(n_Item_List.ToArray());
        }

        private void Disp_AUX_Temp_Recipe()
        {
            if (lv_AUX_Temp.Items.Count > 0)
            {
                lv_AUX_Temp.Items.Clear();
            }

            List<ListViewItem> n_Item_List = new List<ListViewItem>();

            for (int i = 0; i < m_CurRecipeData.AUX_Temp_List[m_iStep_Index].Count; i++)
            {
                AUX_Temp_Recipe n_Info = m_CurRecipeData.AUX_Temp_List[m_iStep_Index][i];

                ListViewItem n_Item = new ListViewItem();

                n_Item.Checked = n_Info.AUX_T_Recipe_Use;
                n_Item.SubItems.Add((n_Info.AUX_T_Recipe_Idx + 1).ToString());
                n_Item.SubItems.Add(n_Info.AUX_T_Recipe_Name);
                //n_Item.SubItems.Add(n_Info.AUX_T_Recipe_Upper.ToString());
                //n_Item.SubItems.Add(n_Info.AUX_T_Recipe_Lower.ToString());
                n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_T_Recipe_Lower));
                n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_T_Recipe_Upper));

                string n_sMoveStep = string.Empty;

                if (n_Info.AUX_T_Recipe_Step == -1)
                {
                    n_sMoveStep = m_Step_No[0];
                }
                else
                {
                    for (int k = 0; k < m_Step_No.Count; k++)
                    {
                        int n_iStep_Val = -1;

                        int.TryParse(Regex.Replace(m_Step_No[k], @"\D", ""), out n_iStep_Val);

                        if ((n_iStep_Val - 1) == n_Info.AUX_T_Recipe_Step)
                        {
                            n_sMoveStep = m_Step_No[k];
                            break;
                        }
                    }
                }

                n_Item.SubItems.Add(n_sMoveStep);

                n_Item_List.Add(n_Item);
            }

            lv_AUX_Temp.Items.AddRange(n_Item_List.ToArray());
        }

        private void Disp_AUX_Volt_Load()
        {
            if (lv_AUX_Volt.Items.Count > 0)
            {
                lv_AUX_Volt.Items.Clear();
            }

            List<ListViewItem> n_Item_List = new List<ListViewItem>();

            for (int i = 0; i < m_clsAUX_Mgr.m_AUX_V_Info.Count; i++)
            {
                AUX_Info_Volt n_Info = m_clsAUX_Mgr.m_AUX_V_Info[i];

                ListViewItem n_Item = new ListViewItem();

                n_Item.Checked = false;
                n_Item.SubItems.Add((n_Info.AUX_V_Idx + 1).ToString());
                n_Item.SubItems.Add(n_Info.AUX_V_Name);
                //n_Item.SubItems.Add(n_Info.AUX_V_Upper.ToString());
                //n_Item.SubItems.Add(n_Info.AUX_V_Lower.ToString());
                n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_V_Lower));
                n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_V_Upper));
                n_Item.SubItems.Add("0:Next Step");

                n_Item.SubItems.Add("None");

                n_Item_List.Add(n_Item);
            }

            lv_AUX_Volt.Items.AddRange(n_Item_List.ToArray());
        }

        private void Disp_AUX_Temp_Load()
        {
            if (lv_AUX_Temp.Items.Count > 0)
            {
                lv_AUX_Temp.Items.Clear();
            }

            List<ListViewItem> n_Item_List = new List<ListViewItem>();

            for (int i = 0; i < m_clsAUX_Mgr.m_AUX_T_Info.Count; i++)
            {
                AUX_Info_Temp n_Info = m_clsAUX_Mgr.m_AUX_T_Info[i];

                ListViewItem n_Item = new ListViewItem();

                n_Item.Checked = false;
                n_Item.SubItems.Add((n_Info.AUX_T_Idx + 1).ToString()); 
                n_Item.SubItems.Add(n_Info.AUX_T_Name);
                //n_Item.SubItems.Add(n_Info.AUX_T_Upper.ToString());
                //n_Item.SubItems.Add(n_Info.AUX_T_Lower.ToString());
                n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_T_Lower));
                n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_T_Upper));
                n_Item.SubItems.Add("");

                n_Item_List.Add(n_Item);
            }

            lv_AUX_Temp.Items.AddRange(n_Item_List.ToArray());
        }

        private void bt_AUX_Load_Click(object sender, EventArgs e)
        {
            OpenFileDialog n_Dlg = new OpenFileDialog();
            n_Dlg.Multiselect = false;
            n_Dlg.InitialDirectory = m_sAUX_Root_Path;
            n_Dlg.Filter = "AUX Setting File (AUX_*.xml)|AUX_*.xml";

            if (n_Dlg.ShowDialog() == DialogResult.OK)
            {
                if (m_clsAUX_Mgr != null)
                {
                    m_sAUX_Set_File = n_Dlg.FileName;

                    m_clsAUX_Mgr.m_AUX_V_Info.Clear();
                    m_clsAUX_Mgr.m_AUX_T_Info.Clear();

                    m_clsAUX_Mgr.Load_AUX_Set(m_sAUX_Set_File);

                    Disp_AUX_Volt_Load();
                    Disp_AUX_Temp_Load();

                    lv_AUX_Volt.Enabled = true;
                    lv_AUX_Temp.Enabled = true;

                    chb_AUX_V.Enabled = true;
                    chb_AUX_T.Enabled = true;

                    lb_AUX_File_Name.Text = m_sAUX_Set_File;
                }
            }
        }

        private void lv_AUX_Volt_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewItem n_Item = lv_AUX_Volt.GetItemAt(e.X, e.Y);
            ListViewItem.ListViewSubItem n_ItemSub = n_Item.GetSubItemAt(e.X, e.Y);

            int n_idxSub = n_Item.SubItems.IndexOf(n_ItemSub);
            int n_Posleft = n_ItemSub.Bounds.Left + 2;
            int n_PosWidth = n_ItemSub.Bounds.Width;

            if (n_idxSub == 3 || n_idxSub == 4)
            {
                txt_AUX_V_Input.SetBounds(n_Posleft + lv_AUX_Volt.Left, n_ItemSub.Bounds.Top + lv_AUX_Volt.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_AUX_V_Input.Text = "";
                }
                else
                {
                    txt_AUX_V_Input.Text = n_ItemSub.Text;
                }

                txt_AUX_V_Input.Show();
                txt_AUX_V_Input.Focus();
                txt_AUX_V_Input.SelectAll();
            }
            else if (n_idxSub == 5)
            {
                cb_AUX_V_Step.SetBounds(n_Posleft + lv_AUX_Volt.Left, n_ItemSub.Bounds.Top + lv_AUX_Volt.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_AUX_V_Step.Items.Count; i++)
                    {
                        if (cb_AUX_V_Step.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_AUX_V_Step.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_AUX_V_Step.Show();
                cb_AUX_V_Step.Focus();
            }
            else if (n_idxSub == 6)
            {
                cb_AUX_V_Cell_Balance.SetBounds(n_Posleft + lv_AUX_Volt.Left, n_ItemSub.Bounds.Top + lv_AUX_Volt.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                cb_AUX_V_Cell_Balance.Show();
                cb_AUX_V_Cell_Balance.Focus();
            }

            m_CurSubItem_V = n_ItemSub;
        }

        private void lv_AUX_Temp_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewItem n_Item = lv_AUX_Temp.GetItemAt(e.X, e.Y);
            ListViewItem.ListViewSubItem n_ItemSub = n_Item.GetSubItemAt(e.X, e.Y);

            int n_idxSub = n_Item.SubItems.IndexOf(n_ItemSub);
            int n_Posleft = n_ItemSub.Bounds.Left + 2;
            int n_PosWidth = n_ItemSub.Bounds.Width;

            if (n_idxSub == 3 || n_idxSub == 4)
            {
                txt_AUX_T_Input.SetBounds(n_Posleft + lv_AUX_Temp.Left, n_ItemSub.Bounds.Top + lv_AUX_Temp.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_AUX_T_Input.Text = "";
                }
                else
                {
                    txt_AUX_T_Input.Text = n_ItemSub.Text;
                }

                txt_AUX_T_Input.Show();
                txt_AUX_T_Input.Focus();
                txt_AUX_T_Input.SelectAll();
            }
            else if (n_idxSub == 5)
            {
                cb_AUX_T_Step.SetBounds(n_Posleft + lv_AUX_Temp.Left, n_ItemSub.Bounds.Top + lv_AUX_Temp.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_AUX_T_Step.Items.Count; i++)
                    {
                        if (cb_AUX_T_Step.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_AUX_T_Step.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_AUX_T_Step.Show();
                cb_AUX_T_Step.Focus();
            }

            m_CurSubItem_T = n_ItemSub;
        }

        private void txt_AUX_V_Input_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;
                    //m_CurSubItem_V.Text = txt_AUX_V_Input.Text;
                    m_CurSubItem_V.Text = string.Format("{0:0.0}", txt_AUX_V_Input.Text);
                    txt_AUX_V_Input.Hide();

                    m_bIsEdit = true;
                    break;
                case Keys.Escape:
                    e.Handled = true;
                    txt_AUX_V_Input.Hide();
                    break;
                default:
                    return;
            }
        }

        private void txt_AUX_T_Input_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;
                    //m_CurSubItem_T.Text = txt_AUX_T_Input.Text;
                    m_CurSubItem_T.Text = string.Format("{0:0.0}", txt_AUX_T_Input.Text);
                    txt_AUX_T_Input.Hide();

                    m_bIsEdit = true;
                    break;
                case Keys.Escape:
                    e.Handled = true;
                    txt_AUX_T_Input.Hide();
                    break;
                default:
                    return;
            }
        }

        private void txt_AUX_V_Input_Leave(object sender, EventArgs e)
        {
            txt_AUX_V_Input.Hide();
        }

        private void txt_AUX_T_Input_Leave(object sender, EventArgs e)
        {
            txt_AUX_T_Input.Hide();
        }

        private void cb_AUX_V_Step_Leave(object sender, EventArgs e)
        {
            string n_Selected_Text = cb_AUX_V_Step.Text;
            cb_AUX_V_Step.Hide();
            
            m_CurSubItem_V.Text = cb_AUX_V_Step.Text;

            m_bIsEdit = true;
        }

        private void cb_AUX_T_Step_Leave(object sender, EventArgs e)
        {
            string n_Selected_Text = cb_AUX_T_Step.Text;
            cb_AUX_T_Step.Hide();
            
            m_CurSubItem_T.Text = cb_AUX_T_Step.Text;

            m_bIsEdit = true;
        }

        private void chb_AUX_V_CheckedChanged(object sender, EventArgs e)
        {
            if(lv_AUX_Volt.Items.Count > 0)
            {
                for (int i = 0; i < lv_AUX_Volt.Items.Count; i++)
                {
                    lv_AUX_Volt.Items[i].Checked = chb_AUX_V.Checked;
                }
            }
        }

        private void chb_AUX_T_CheckedChanged(object sender, EventArgs e)
        {
            if (lv_AUX_Temp.Items.Count > 0)
            {
                for (int i = 0; i < lv_AUX_Temp.Items.Count; i++)
                {
                    lv_AUX_Temp.Items[i].Checked = chb_AUX_T.Checked;
                }
            }
        }

        private void bt_AUX_OK_Click(object sender, EventArgs e)
        {
            // Balancing 전압 값 최소/최대 확인
            if (nud_AUX_Balancing_Volt_Min.Value > nud_AUX_Balancing_Volt_Max.Value)
            {
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("설정하신 Balancing 전압 값이 잘못 입력되었습니다.\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("The Balancing voltage value you set is entered incorrectly.\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            // 안전 조건 안으로 최소값이 설정 되었는지 확인
            if ( m_CurRecipeData.Volt_Min <= (float)nud_AUX_Balancing_Volt_Min.Value && m_CurRecipeData.Volt_Min > (float)nud_AUX_Balancing_Volt_Max.Value)
            {
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("설정하신 최소 Balancing 전압 값이 잘못 입력되었습니다.\n최소 Balancing 전압 값이 Safety 조건 범위를 벗어납니다.\n\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("The minimum balancing voltage value you set is incorrect.\nMinimum Balancing voltage value is out of the Safety condition range.\n\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            // 안전 조건 안으로 최대값이 설정 되었는지 확인
            if (m_CurRecipeData.Volt_Max < (float)nud_AUX_Balancing_Volt_Max.Value && m_CurRecipeData.Volt_Max >= (float)nud_AUX_Balancing_Volt_Max.Value)
            {
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("설정하신 최대 Balancing 전압 값이 잘못 입력되었습니다.\n최대 Balancing 전압 값이 Safety 조건 범위를 벗어납니다.\n\n확인 후 진행하시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("The maximum balancing voltage value you set is incorrect.\nMaximum Balancing voltage value is out of the Safety condition range.\n\nPlease proceed after checking.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            //+ AUX Voltage
            if (lv_AUX_Volt.Items.Count > 0)
            {
                List<AUX_Volt_Recipe> n_AUX_V_List = new List<AUX_Volt_Recipe>();   // Dic Key : CH No, List : Data

                for (int i = 0; i < lv_AUX_Volt.Items.Count; i++)
                {
                    AUX_Volt_Recipe n_Info = new AUX_Volt_Recipe();
                    n_Info.Reset();

                    ListViewItem n_Item             = lv_AUX_Volt.Items[i];

                    n_Info.AUX_V_Recipe_Use         = n_Item.Checked;
                    n_Info.AUX_V_Recipe_File        = m_sAUX_Set_File;
                    n_Info.AUX_V_Recipe_Step_Index  = m_iStep_Index;
                    n_Info.AUX_V_Recipe_Idx         = int.Parse(n_Item.SubItems[1].Text) - 1;
                    n_Info.AUX_V_Recipe_Name        = n_Item.SubItems[2].Text;
                    n_Info.AUX_V_Recipe_Lower       = float.Parse(n_Item.SubItems[3].Text);
                    n_Info.AUX_V_Recipe_Upper       = float.Parse(n_Item.SubItems[4].Text);

                    string n_sMoveStep = n_Item.SubItems[5].Text;

                    int n_iStepNo = -1;

                    n_sMoveStep = Regex.Replace(n_sMoveStep, @"\D", "");

                    if (int.TryParse(n_sMoveStep, out n_iStepNo))
                    {
                        n_iStepNo = n_iStepNo - 1;
                        n_Info.AUX_V_Recipe_Step = n_iStepNo;
                    }
                    else
                    {
                        n_Info.AUX_V_Recipe_Step = -1;
                    }

                    if (n_Item.SubItems[6].Text.Equals("O"))
                    {
                        n_Info.AUX_V_Recipe_Balance = true;
                    }
                    else
                    {
                        n_Info.AUX_V_Recipe_Balance = false;
                    }

                    n_AUX_V_List.Add(n_Info);
                }

                m_Cur_AUX_V_Val = n_AUX_V_List;

                m_Cell_Balance_Volt_Min         = (float)nud_AUX_Balancing_Volt_Min.Value;
                m_Cell_Balance_Volt_Max         = (float)nud_AUX_Balancing_Volt_Max.Value;
                m_Cell_Balance_Volt_Dev_Start   = (float)nud_AUX_Balancing_Dev_Start.Value;
                m_Cell_Balance_Volt_Dev_End     = (float)nud_AUX_Balancing_Dev_End.Value;

                switch (cb_AUX_Balancing_Resistance.SelectedIndex)
                {
                    case 0:
                        m_Cell_Balance_Resistance = 0;
                        break;
                    case 1:
                        m_Cell_Balance_Resistance = 1;
                        break;
                    case 2:
                        m_Cell_Balance_Resistance = 2;
                        break;
                    default:
                        m_Cell_Balance_Resistance = 0;
                        break;
                }
            }
            //-

            //+ AUX Temperature
            if (lv_AUX_Volt.Items.Count > 0)
            {
                List<AUX_Temp_Recipe> n_AUX_T_List = new List<AUX_Temp_Recipe>();   // Dic Key : CH No, List : Data

                for (int i = 0; i < lv_AUX_Temp.Items.Count; i++)
                {
                    AUX_Temp_Recipe n_Info = new AUX_Temp_Recipe();
                    n_Info.Reset();

                    ListViewItem n_Item             = lv_AUX_Temp.Items[i];

                    n_Info.AUX_T_Recipe_Use         = n_Item.Checked;
                    n_Info.AUX_T_Recipe_File        = m_sAUX_Set_File;
                    n_Info.AUX_T_Recipe_Step_Index  = m_iStep_Index;
                    n_Info.AUX_T_Recipe_Idx         = int.Parse(n_Item.SubItems[1].Text) - 1;
                    n_Info.AUX_T_Recipe_Name        = n_Item.SubItems[2].Text;
                    n_Info.AUX_T_Recipe_Lower       = float.Parse(n_Item.SubItems[3].Text);
                    n_Info.AUX_T_Recipe_Upper       = float.Parse(n_Item.SubItems[4].Text);

                    string n_sMoveStep              = n_Item.SubItems[5].Text;
                    int n_iStepNo = -1;

                    n_sMoveStep = Regex.Replace(n_sMoveStep, @"\D", "");

                    if (int.TryParse(n_sMoveStep, out n_iStepNo))
                    {
                        n_iStepNo = n_iStepNo - 1;
                        n_Info.AUX_T_Recipe_Step = n_iStepNo;
                    }
                    else
                    {
                        n_Info.AUX_T_Recipe_Step = -1;
                    }

                    n_AUX_T_List.Add(n_Info);
                }

                m_Cur_AUX_T_Val = n_AUX_T_List;
                //-
            }

            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                MessageBox.Show("수정하신 내용이 적용 되었습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The revised content has been applied.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            m_bIsEdit = false;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void bt_AUX_Cancel_Click(object sender, EventArgs e)
        {
            string n_sMsg = string.Empty;

            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_sMsg = "AUX 설정을 취소 하시겠습니까?\n(기존 설정 내용을 삭제합니다.)";
            }
            else
            {
                n_sMsg = "Are you sure you want to cancel the AUX setting?\n(Delete the existing settings.)";
            }

            if (MessageBox.Show(n_sMsg, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                m_bIsEdit = false;

                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void bt_AUX_Close_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Abort;
            m_bIsEdit = false;
            this.Close();
        }

        private void frmAUX_Use_Set_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (m_bIsEdit)
            {
                string n_sMsg = string.Empty;

                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    n_sMsg = "수정하시던 내용이 존재 합니다.\n종료 하시겠습니까?";
                }
                else
                {
                    n_sMsg = "The content you were modifying exists.\nAre you sure you want to exit?";
                }

                if (MessageBox.Show(n_sMsg, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }

        private void cb_AUX_V_Cell_Balance_Leave(object sender, EventArgs e)
        {
            string n_Selected_Text = cb_AUX_V_Cell_Balance.Text;
            cb_AUX_V_Cell_Balance.Hide();

            m_CurSubItem_V.Text = cb_AUX_V_Cell_Balance.Text;

            m_bIsEdit = true;
        }

        private delegate void delegate_Disp_Cell_Balance_Value();
        private void Disp_Cell_Balance_Value()
        {
            if (this.InvokeRequired)
            {
                var d = new delegate_Disp_Cell_Balance_Value(Disp_Cell_Balance_Value);
                this.Invoke(d, new object[] { });
            }
            else
            {
                nud_AUX_Balancing_Volt_Min.Value    = (decimal)m_Cell_Balance_Volt_Min;
                nud_AUX_Balancing_Volt_Max.Value    = (decimal)m_Cell_Balance_Volt_Max;
                nud_AUX_Balancing_Dev_Start.Value   = (decimal)m_Cell_Balance_Volt_Dev_Start;
                nud_AUX_Balancing_Dev_End.Value     = (decimal)m_Cell_Balance_Volt_Dev_End;

                cb_AUX_Balancing_Resistance.SelectedIndex = m_Cell_Balance_Resistance;
            }
        }
    }
}