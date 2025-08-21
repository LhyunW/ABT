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
    public partial class frmMDBC_CAN : Form
    {
        Mainframe m_MainFrame;
        List<string> m_Step_No;
        clsRecipeData m_clsRecipeData;
        string m_sMDBC_Path;

        int m_iStep_Index;
        bool m_bExist_CAN_Set;

        List<MDBC_Info> m_MDBC_Info;

        bool m_bIs_Load;

        ListViewItem.ListViewSubItem m_CurSubItem_CAN;

        public List<MDBC_Info> Get_CAN_Set
        {
            get { return m_MDBC_Info; }
        }

        public string Get_CAN_File
        {
            get { return m_sMDBC_Path; }
        }

        public frmMDBC_CAN(Mainframe n_MainFrame, List<string> n_Step_No, clsRecipeData n_clsRecipeData, Dictionary<int, List<MDBC_Info>> m_Cur_CAN, string n_sMDBC_Path, int n_iStep_Index, bool n_bExist_CAN_Set = true)
        {
            InitializeComponent();

            m_MainFrame         = n_MainFrame;
            m_Step_No           = n_Step_No;
            m_clsRecipeData     = n_clsRecipeData;
            m_sMDBC_Path        = n_sMDBC_Path;
            m_iStep_Index       = n_iStep_Index;
            m_bExist_CAN_Set    = n_bExist_CAN_Set;

            if (n_clsRecipeData.CAN_SAFETY_INFO_LIST != null && m_Cur_CAN.ContainsKey(n_iStep_Index))
            {
                if (n_clsRecipeData.CAN_SAFETY_INFO_LIST[0].File_Name.Equals(m_Cur_CAN[n_iStep_Index][0].File_Name))
                {
                    lb_V_MDBC_File_Name.Text = m_Cur_CAN[n_iStep_Index][0].File_Name;
                    m_MDBC_Info = m_Cur_CAN[n_iStep_Index];
                }
                else
                {
                    lb_V_MDBC_File_Name.Text = m_sMDBC_Path;
                    m_bIs_Load = Laod_MDBC(m_sMDBC_Path);
                }

                m_bIs_Load = true;
            }
            else if (n_clsRecipeData.CAN_SAFETY_INFO_LIST != null && n_clsRecipeData.CAN_SAFETY_INFO_LIST.Count > 0)
            {
                lb_V_MDBC_File_Name.Text = m_sMDBC_Path;
                m_bIs_Load = Laod_MDBC(m_sMDBC_Path);

                m_bIs_Load = true;
            }
            else
            {
                m_bIs_Load = false;
            }

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
        }

        private void frmMDBC_CAN_Load(object sender, EventArgs e)
        {
            Set_Step_No();

            if (m_bExist_CAN_Set)
            {
                m_bIs_Load = Disp_MDBC_Info(0);
            }
            else
            {
                m_bIs_Load = Laod_MDBC(m_sMDBC_Path);
                m_bIs_Load = Disp_MDBC_Info(1);
            }
        }

        private void Set_Step_No()
        {
            if (m_Step_No != null && m_Step_No.Count > 0)
            {
                cb_CAN_Step.Items.AddRange(m_Step_No.ToArray());
            }
        }

        private void bt_MDBC_Sel_Click(object sender, EventArgs e)
        {
            OpenFileDialog n_Dlg = new OpenFileDialog();

            n_Dlg.Filter = "MDBC File (*.mdbc)|*.mdbc";

            if(n_Dlg.ShowDialog() == DialogResult.OK)
            {
                if (Laod_MDBC(n_Dlg.FileName))
                {
                    m_bIs_Load = Disp_MDBC_Info(1);

                    if (m_bIs_Load)
                    {
                        m_sMDBC_Path                = n_Dlg.FileName;
                        lb_V_MDBC_File_Name.Text    = m_sMDBC_Path;
                    }
                }
                else
                {
                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        MessageBox.Show("MDBC 파일을 불러오던 중 문제가 발생하였습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        MessageBox.Show("There was a problem loading the MDBC file.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //-
                }
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("MDBC 파일 선택을 취소하셨습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("You have deselected the MDBC file.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                m_sMDBC_Path = string.Empty;
            }
        }

        public bool Laod_MDBC(string n_sMDBC_Path)
        {
            if(File.Exists(n_sMDBC_Path))
            {
                try
                {
                    clsMDBCManager n_MDBC_Mgr = new clsMDBCManager();

                    if (n_MDBC_Mgr.MDBCLoad(m_MainFrame, n_sMDBC_Path))
                    {
                        m_MDBC_Info = n_MDBC_Mgr.m_MDBC_Info;
                        return true;
                    }
                    return false;
                }
                catch(Exception ex)
                {
                    string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                    m_MainFrame.Write_Log("clsMDBCManager.MDBCLoad", n_sDebugMsg);

                    return false;
                }
            }
            return false;
        }

        public bool Disp_MDBC_Info(int n_iData_Root)
        {
            if (lv_Code_Info.Items.Count > 0)
            {
                lv_Code_Info.Items.Clear();
            }

            if (m_MDBC_Info != null && m_MDBC_Info.Count > 0)
            {
                chb_CAN.Enabled = true;

                List<ListViewItem> n_Item_List = new List<ListViewItem>();

                for(int i = 0; i < m_MDBC_Info.Count; i++)
                {
                    MDBC_Info n_Info = m_MDBC_Info[i];

                    ListViewItem n_Item = new ListViewItem();

                    if(n_iData_Root == 0)                       // Recipe에서 가져 왔을 경우
                    {
                        n_Item.Checked = n_Info.CAN_Use;
                        n_Item.SubItems.Add((n_Info.Step_Index + 1).ToString());
                    }
                    else                                        // 파일에서 가져 왔을 경우
                    {
                        n_Item.Checked = false;
                        n_Item.SubItems.Add("");
                    }

                    n_Item.SubItems.Add((i + 1).ToString());
                    n_Item.SubItems.Add(n_Info.Signal_Name);
                    n_Item.SubItems.Add(n_Info.Signal_Addr.ToString());
                    n_Item.SubItems.Add(n_Info.Signal_SBit.ToString());
                    n_Item.SubItems.Add(n_Info.Signal_Size.ToString());
                    n_Item.SubItems.Add(n_Info.Signal_ByteOrder);
                    n_Item.SubItems.Add(n_Info.Signal_Type);
                    n_Item.SubItems.Add(n_Info.Signal_Factor.ToString());
                    n_Item.SubItems.Add(n_Info.Signal_Offset.ToString());
                    n_Item.SubItems.Add(n_Info.Signal_Min.ToString());
                    n_Item.SubItems.Add(n_Info.Signal_Max.ToString());
                    n_Item.SubItems.Add(n_Info.Signal_Unit);
                    n_Item.SubItems.Add(n_Info.Signal_Comment);
                    n_Item.SubItems.Add(n_Info.Signal_Value);

                    n_Item.SubItems.Add(n_Info.CAN_Safty_Upper.ToString());
                    n_Item.SubItems.Add(n_Info.CAN_Safty_Lower.ToString());
                    n_Item.SubItems.Add(n_Info.CAN_Cut_Upper.ToString());
                    n_Item.SubItems.Add(n_Info.CAN_Cut_Lower.ToString());

                    if (n_Info.CODE_NO > -1)
                    {
                        n_Item.SubItems.Add(n_Info.CODE_NO.ToString());
                        n_Item.SubItems.Add(n_Info.CODE_Name);
                        n_Item.SubItems.Add(n_Info.CODE_Desc);
                    }
                    else
                    {
                        n_Item.SubItems.Add("");
                        n_Item.SubItems.Add("");
                        n_Item.SubItems.Add("");
                    }

                    n_Item_List.Add(n_Item);
                    
                }

                lv_Code_Info.Items.AddRange(n_Item_List.ToArray());

                return true;
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("선택된 MDBC 파일에 Signal이 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("The selected MDBC file does not have a Signal.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                return false;
            }
        }

        private void bt_MDBC_Accept_Click(object sender, EventArgs e)
        {
            if(m_bIs_Load)
            {
                for(int i = 0; i <  lv_Code_Info.Items.Count; i++)
                {
                    MDBC_Info n_Info = m_MDBC_Info[i];

                    ListViewItem n_Item = lv_Code_Info.Items[i];
                    n_Info.CAN_Use      = n_Item.Checked;
                    n_Info.File_Name    = m_sMDBC_Path;
                    n_Info.Step_Index   = m_iStep_Index;

                    m_MDBC_Info[i] = n_Info;
                }
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("수정하신 내용이 적용 되었습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("The revised content has been applied.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("선택하신 MDBC 정보가 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("No MDBC information selected.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void bt_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmMDBC_CAN_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (m_bIs_Load)
            {
                if (this.DialogResult != DialogResult.OK || this.DialogResult == DialogResult.Cancel)
                {
                    string n_sMsgBox = string.Empty;

                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        n_sMsgBox = "선택하신 MDBC 정보가 있습니다.\n적용하지 않고 닫으시겠습니까?";
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        n_sMsgBox = "You have selected MDBC information.\nAre you sure you want to close it without applying it?";
                    }
                    //-

                    if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) != DialogResult.OK)
                    {
                        e.Cancel = true;
                    }
                }
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void lv_Code_Info_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewItem n_Item = lv_Code_Info.GetItemAt(e.X, e.Y);
            ListViewItem.ListViewSubItem n_ItemSub = n_Item.GetSubItemAt(e.X, e.Y);

            int n_idxSub    = n_Item.SubItems.IndexOf(n_ItemSub);
            int n_Posleft   = n_ItemSub.Bounds.Left + 2;
            int n_PosWidth  = n_ItemSub.Bounds.Width;

            if (n_idxSub == 1)
            {
                cb_CAN_Step.SetBounds(n_Posleft + lv_Code_Info.Left, n_ItemSub.Bounds.Top + lv_Code_Info.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_CAN_Step.Items.Count; i++)
                    {
                        if (cb_CAN_Step.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_CAN_Step.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_CAN_Step.Show();
                cb_CAN_Step.Focus();
            }

            m_CurSubItem_CAN = n_ItemSub;
        }

        private void cb_CAN_Step_Leave(object sender, EventArgs e)
        {
            cb_CAN_Step.Hide();
        }

        private void chb_CAN_CheckedChanged(object sender, EventArgs e)
        {
            if (lv_Code_Info.Items.Count > 0)
            {
                for (int i = 0; i < lv_Code_Info.Items.Count; i++)
                {
                    if (chb_CAN.Checked)
                    {
                        lv_Code_Info.Items[i].Checked = chb_CAN.Checked;
                    }
                }
            }
        }

        private void bt_Close_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Abort;
            this.Close();
        }
    }
}
