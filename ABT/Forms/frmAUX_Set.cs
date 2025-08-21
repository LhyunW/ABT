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
    public partial class frmAUX_Set : Form
    {
        Mainframe m_MainFrame;

        string m_sAUX_Def_Path;
        string m_sAUX_Root_Path;

        string m_sAUX_Set_File;

        clsAUX_Mgr m_clsAUX_Mgr;

        ListViewItem.ListViewSubItem m_CurSubItem_V;
        ListViewItem.ListViewSubItem m_CurSubItem_T;

        bool m_bIsEdit;

        public frmAUX_Set(Mainframe n_MainFrame)
        {
            InitializeComponent();

            m_MainFrame         = n_MainFrame;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-

            m_sAUX_Def_Path     = m_MainFrame.Get_StartPath + "\\Define\\";
            m_sAUX_Root_Path    = m_MainFrame.Get_StartPath + "\\External\\";

            m_sAUX_Set_File     = string.Empty;

            m_clsAUX_Mgr        = new clsAUX_Mgr();

            m_bIsEdit           = false;
        }

        private void bt_AUX_Create_Click(object sender, EventArgs e)
        {
            frmInput_Text n_frmInput_Text = null;

            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_frmInput_Text = new frmInput_Text("신규로 생성하실 파일 이름을 입력하세요.", m_MainFrame);
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_frmInput_Text = new frmInput_Text("Enter the name of the file you want to create.", m_MainFrame);
            }
            //-

            n_frmInput_Text.StartPosition = FormStartPosition.CenterParent;

            if (n_frmInput_Text.ShowDialog() == DialogResult.OK)
            {
                string n_sDefine_File = m_sAUX_Def_Path + "Define_AUX_Set.xml";
                string n_sCreate_File = m_sAUX_Root_Path + "AUX_Set_" + n_frmInput_Text.INPUT_TEXT + ".xml";

                if(!Directory.Exists(m_sAUX_Root_Path))
                {
                    Directory.CreateDirectory(m_sAUX_Root_Path);
                }

                if (File.Exists(n_sDefine_File))
                {
                    if(File.Exists(n_sCreate_File))
                    {
                        if(MessageBox.Show("해당 이름으로된 파일이 이미 있습니다.\n덮어 쓰기 하시겠습니까?", "ABT System", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                        {
                            return;
                        }
                    }

                    File.Copy(n_sDefine_File, n_sCreate_File);

                    m_sAUX_Set_File = n_sCreate_File;

                    if (m_clsAUX_Mgr != null)
                    {
                        m_clsAUX_Mgr.m_AUX_V_Info.Clear();
                        m_clsAUX_Mgr.m_AUX_T_Info.Clear();

                        m_clsAUX_Mgr.Load_AUX_Set(n_sCreate_File);
                    }

                    lv_AUX_Volt.Enabled = true;
                    lv_AUX_Temp.Enabled = true;

                    lb_AUX_File_Name.Text = m_sAUX_Set_File;
                }
            }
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

                    Disp_AUX_Volt();
                    Disp_AUX_Temp();

                    lv_AUX_Volt.Enabled = true;
                    lv_AUX_Temp.Enabled = true;

                    lb_AUX_File_Name.Text = m_sAUX_Set_File;
                }
            }
        }

        private void Disp_AUX_Volt()
        {
            if(m_clsAUX_Mgr != null)
            {
                if(lv_AUX_Volt.Items.Count > 0)
                {
                    lv_AUX_Volt.Items.Clear();
                }

                if(m_clsAUX_Mgr.m_AUX_V_Info.Count > 0)
                {
                    List<ListViewItem> n_Item_List = new List<ListViewItem>();

                    for(int i = 0; i < m_clsAUX_Mgr.m_AUX_V_Info.Count; i++)
                    {
                        AUX_Info_Volt n_Info = m_clsAUX_Mgr.m_AUX_V_Info[i];

                        ListViewItem n_Item = new ListViewItem((n_Info.AUX_V_Idx + 1).ToString());
                        n_Item.SubItems.Add(n_Info.AUX_V_Name);
                        //n_Item.SubItems.Add(n_Info.AUX_V_Upper.ToString());
                        //n_Item.SubItems.Add(n_Info.AUX_V_Lower.ToString());
                        n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_V_Lower));
                        n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_V_Upper));

                        n_Item_List.Add(n_Item);
                    }

                    lv_AUX_Volt.Items.AddRange(n_Item_List.ToArray());
                }
            }
        }

        private void Disp_AUX_Temp()
        {
            if (m_clsAUX_Mgr != null)
            {
                if (lv_AUX_Temp.Items.Count > 0)
                {
                    lv_AUX_Temp.Items.Clear();
                }

                if (m_clsAUX_Mgr.m_AUX_T_Info.Count > 0)
                {
                    List<ListViewItem> n_Item_List = new List<ListViewItem>();

                    for (int i = 0; i < m_clsAUX_Mgr.m_AUX_T_Info.Count; i++)
                    {
                        AUX_Info_Temp n_Info = m_clsAUX_Mgr.m_AUX_T_Info[i];

                        ListViewItem n_Item = new ListViewItem((n_Info.AUX_T_Idx + 1).ToString());
                        n_Item.SubItems.Add(n_Info.AUX_T_Name);
                        //n_Item.SubItems.Add(n_Info.AUX_T_Upper.ToString());
                        //n_Item.SubItems.Add(n_Info.AUX_T_Lower.ToString());
                        n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_T_Lower));
                        n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_T_Upper));

                        n_Item_List.Add(n_Item);
                    }

                    lv_AUX_Temp.Items.AddRange(n_Item_List.ToArray());
                }
            }
        }

        private void bt_V_AUX_New_Click(object sender, EventArgs e)
        {
            ListViewItem n_Item = null;

            if (lv_AUX_Volt.Items.Count > 0)
            {
                n_Item = new ListViewItem((lv_AUX_Volt.Items.Count + 1).ToString());
            }
            else
            {
                n_Item = new ListViewItem("1");
            }

            n_Item.SubItems.Add("");
            n_Item.SubItems.Add("0.0");
            n_Item.SubItems.Add("0.0");

            lv_AUX_Volt.Items.Add(n_Item);

            m_bIsEdit = true;
        }

        private void bt_V_AUX_Del_Click(object sender, EventArgs e)
        {
            if (lv_AUX_Volt.Items.Count > 0)
            {
                lv_AUX_Volt.Items.RemoveAt(lv_AUX_Volt.Items.Count - 1);

                m_bIsEdit = true;
            }
        }

        private void bt_T_AUX_New_Click(object sender, EventArgs e)
        {
            ListViewItem n_Item = null;

            if (lv_AUX_Temp.Items.Count > 0)
            {
                n_Item = new ListViewItem((lv_AUX_Temp.Items.Count + 1).ToString());
            }
            else
            {
                n_Item = new ListViewItem("1");
            }

            n_Item.SubItems.Add("");
            n_Item.SubItems.Add("0.0");
            n_Item.SubItems.Add("0.0");

            lv_AUX_Temp.Items.Add(n_Item);

            m_bIsEdit = true;
        }

        private void bt_T_AUX_Del_Click(object sender, EventArgs e)
        {
            if (lv_AUX_Temp.Items.Count > 0)
            {
                lv_AUX_Temp.Items.RemoveAt(lv_AUX_Temp.Items.Count - 1);

                m_bIsEdit = true;
            }
        }

        private void lv_AUX_Volt_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewItem n_Item = lv_AUX_Volt.GetItemAt(e.X, e.Y);
            ListViewItem.ListViewSubItem n_ItemSub = n_Item.GetSubItemAt(e.X, e.Y);

            int n_idxSub    = n_Item.SubItems.IndexOf(n_ItemSub);
            int n_Posleft   = n_ItemSub.Bounds.Left + 2;
            int n_PosWidth  = n_ItemSub.Bounds.Width;

            if (n_idxSub == 1 || n_idxSub == 2 || n_idxSub == 3)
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

            m_CurSubItem_V = n_ItemSub;
        }

        private void txt_AUX_V_Input_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;
                    //m_CurSubItem_V.Text = txt_AUX_V_Input.Text;
                    // m_CurSubItem_V.Text = string.Format("{0:0.0}", float.Parse(txt_AUX_V_Input.Text));
                    float n_fInputVal = 0f;
                    if (float.TryParse(txt_AUX_V_Input.Text, out n_fInputVal))
                    {
                        m_CurSubItem_V.Text = string.Format("{0:0.0}", txt_AUX_V_Input.Text);
                    }
                    else
                    {
                        m_CurSubItem_V.Text = txt_AUX_V_Input.Text;
                    }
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

        private void txt_AUX_V_Input_Leave(object sender, EventArgs e)
        {
            txt_AUX_V_Input.Hide();
        }

        private void lv_AUX_Temp_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewItem n_Item = lv_AUX_Temp.GetItemAt(e.X, e.Y);
            ListViewItem.ListViewSubItem n_ItemSub = n_Item.GetSubItemAt(e.X, e.Y);

            int n_idxSub = n_Item.SubItems.IndexOf(n_ItemSub);
            int n_Posleft = n_ItemSub.Bounds.Left + 2;
            int n_PosWidth = n_ItemSub.Bounds.Width;

            if (n_idxSub == 1 || n_idxSub == 2 || n_idxSub == 3)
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

            m_CurSubItem_T = n_ItemSub;
        }

        private void txt_AUX_T_Input_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;
                    m_CurSubItem_T.Text = txt_AUX_T_Input.Text;
                    //m_CurSubItem_T.Text = string.Format("{0:0.0}", float.Parse(txt_AUX_T_Input.Text));
                    float n_fInputVal = 0f;
                    if (float.TryParse(txt_AUX_T_Input.Text, out n_fInputVal))
                    {
                        m_CurSubItem_T.Text = string.Format("{0:0.0}", txt_AUX_T_Input.Text);
                    }
                    else
                    {
                        m_CurSubItem_T.Text = txt_AUX_T_Input.Text;
                    }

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

        private void txt_AUX_T_Input_Leave(object sender, EventArgs e)
        {
            txt_AUX_T_Input.Hide();
        }

        private void bt_AUX_Save_Click(object sender, EventArgs e)
        {
            //+ AUX Voltage
            List<AUX_Info_Volt> n_AUX_V_List = new List<AUX_Info_Volt>();   // Dic Key : CH No, List : Data

            for(int i = 0; i < lv_AUX_Volt.Items.Count; i++)
            {
                AUX_Info_Volt n_AUX_V_Info = new AUX_Info_Volt();
                n_AUX_V_Info.Reset();

                ListViewItem n_Item         = lv_AUX_Volt.Items[i];

                n_AUX_V_Info.AUX_V_Idx      = int.Parse(n_Item.SubItems[0].Text) - 1;
                n_AUX_V_Info.AUX_V_Name     = n_Item.SubItems[1].Text;
                //n_AUX_V_Info.AUX_V_Upper    = float.Parse(n_Item.SubItems[2].Text);
                //n_AUX_V_Info.AUX_V_Lower    = float.Parse(n_Item.SubItems[3].Text);
                n_AUX_V_Info.AUX_V_Lower    = float.Parse(n_Item.SubItems[2].Text);
                n_AUX_V_Info.AUX_V_Upper    = float.Parse(n_Item.SubItems[3].Text);

                n_AUX_V_List.Add(n_AUX_V_Info);
            }
            //-

            //+ AUX Temperature
            List<AUX_Info_Temp> n_AUX_T_List = new List<AUX_Info_Temp>();   // Dic Key : CH No, List : Data

            for (int i = 0; i < lv_AUX_Temp.Items.Count; i++)
            {
                AUX_Info_Temp n_AUX_T_Info = new AUX_Info_Temp();
                n_AUX_T_Info.Reset();

                ListViewItem n_Item         = lv_AUX_Temp.Items[i];

                n_AUX_T_Info.AUX_T_Idx      = int.Parse(n_Item.SubItems[0].Text) - 1;
                n_AUX_T_Info.AUX_T_Name     = n_Item.SubItems[1].Text;
                //n_AUX_T_Info.AUX_T_Upper    = float.Parse(n_Item.SubItems[2].Text);
                //n_AUX_T_Info.AUX_T_Lower    = float.Parse(n_Item.SubItems[3].Text);
                n_AUX_T_Info.AUX_T_Lower    = float.Parse(n_Item.SubItems[2].Text); 
                n_AUX_T_Info.AUX_T_Upper    = float.Parse(n_Item.SubItems[3].Text);

                n_AUX_T_List.Add(n_AUX_T_Info);
            }
            //-

            m_clsAUX_Mgr.m_AUX_V_Info = n_AUX_V_List;
            m_clsAUX_Mgr.m_AUX_T_Info = n_AUX_T_List;

            m_clsAUX_Mgr.Save_AUX_Set(m_sAUX_Set_File);

            MessageBox.Show("수정하신 내용이 저장 되었습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);

            m_bIsEdit = false;
        }

        private void bt_AUX_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAUX_Set_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (m_bIsEdit)
            {
                if (MessageBox.Show("수정하시던 내용이 존재 합니다.\n종료 하시겠습니까?", "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
