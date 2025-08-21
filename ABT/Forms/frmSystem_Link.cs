using System;
using System.Windows.Forms;

using System.Data;

namespace ABT
{
    public partial class frmSystem_Link : Form
    {
        clsSystem_Setting m_Sys_Set = null;
        clsSystem_Link m_Sys_Link = null;

        DataTable m_CurTable_MUX;

        ListViewItem.ListViewSubItem m_CurSubItem;

        bool m_bIsEdit;

        Mainframe m_MainFrame;

        public frmSystem_Link(clsSystem_Link n_Sys_Link, clsSystem_Setting n_Sys_Set, Mainframe n_MainFrame)
        {
            InitializeComponent();

            m_Sys_Set = n_Sys_Set;
            m_Sys_Link = n_Sys_Link;

            m_CurTable_MUX = null;

            m_MainFrame = n_MainFrame;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
        }

        private void frmSystem_Link_Load(object sender, EventArgs e)
        {
            Init_Ctrl();

            m_bIsEdit = false;
        }

        private void Init_Ctrl()
        {
            if (m_Sys_Set.m_bUse_DAQ)
            {
                dgv_DAQ.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ];
                dgv_Info_DAQ.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ];
            }
            else
            {
                dgv_DAQ.Visible = false;
                dgv_Info_DAQ.Visible = false;
                lb_Desc_DAQ.Visible = true;
            }

            if (m_Sys_Set.m_bUse_DMM)
            {
                dgv_DMM.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM];
                dgv_Info_DMM.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM];
            }
            else
            {
                dgv_DMM.Visible = false;
                dgv_Info_DMM.Visible = false;
                lb_Desc_DMM.Visible = true;
            }

            if (m_Sys_Set.m_bUse_Ins)
            {
                dgv_Ins.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins];
                dgv_Info_Ins.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins];
            }
            else
            {
                dgv_Ins.Visible = false;
                dgv_Info_Ins.Visible = false;
                lb_Desc_Ins.Visible = true;
            }

            if (m_Sys_Set.m_bUse_DAU)
            {
                dgv_DAU.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU];
                dgv_Info_DAU.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU];
            }
            else
            {
                dgv_DAU.Visible = false;
                dgv_Info_DAU.Visible = false;
                lb_Desc_DAU.Visible = true;
            }

            if (m_Sys_Set.m_bUse_BMS)
            {
                dgv_BMS.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS];
                dgv_Info_BMS.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS];
            }
            else
            {
                dgv_BMS.Visible = false;
                dgv_Info_BMS.Visible = false;
                lb_Desc_BMS.Visible = true;
            }

            if (m_Sys_Set.m_bUse_MCZ)
            {
                dgv_MxZ.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ];
                dgv_Info_MxZ.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ];
            }
            else
            {
                dgv_MxZ.Visible = false;
                dgv_Info_MxZ.Visible = false;
                lb_Desc_MxZ.Visible = true;
            }

            if (m_Sys_Set.m_bUse_MBT)
            {
                dgv_MBT.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT];
                dgv_Info_MBT.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT];
            }
            else
            {
                dgv_MBT.Visible = false;
                dgv_Info_MBT.Visible = false;
                lb_Desc_MBT.Visible = true;
            }

            if (m_Sys_Set.m_bUse_MUX)
            {
                if (m_CurTable_MUX == null)
                {
                    m_CurTable_MUX = new DataTable("MUX_INFO");
                }
                else
                {
                    m_CurTable_MUX.Rows.Clear();
                    m_CurTable_MUX.AcceptChanges();
                }

                if (m_CurTable_MUX.Columns.Count <= 0)
                {
                    for (int i = 0; i < m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Columns.Count; i++)
                    {
                        string n_sCol_Name = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Columns[i].ColumnName;

                        m_CurTable_MUX.Columns.Add(n_sCol_Name);
                        m_CurTable_MUX.AcceptChanges();
                    }
                }

                for (int i = 0; i < m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows.Count; i++)
                {
                    int n_iMUX_CH_Cnt = -1;

                    if(int.TryParse(m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i].ItemArray[4].ToString(), out n_iMUX_CH_Cnt))
                    {
                        for(int k = 0; k < n_iMUX_CH_Cnt; k++)
                        {
                            DataRow n_Row = m_CurTable_MUX.NewRow();

                            n_Row["MUX_Use"]  = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i]["MUX_Use"].ToString();
                            n_Row["MUX_No"]   = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i]["MUX_No"].ToString();
                            n_Row["MUX_IP"]   = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i]["MUX_IP"].ToString();
                            n_Row["MUX_Port"] = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i]["MUX_Port"].ToString();

                            n_Row["MUX_CH"]   = (i + 1).ToString() + "-" + (k + 1).ToString();

                            m_CurTable_MUX.Rows.Add(n_Row);
                            m_CurTable_MUX.AcceptChanges();
                        }
                    }
                }
                
                dgv_MUX.DataSource = m_CurTable_MUX;
                dgv_Info_MUX.DataSource = m_CurTable_MUX;
            }
            else
            {
                dgv_MUX.Visible = false;
                dgv_Info_MUX.Visible = false;
                lb_Desc_MUX.Visible = true;
            }

            //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
            if (m_Sys_Set.m_bUse_Chamber)
            {
                dgv_Chamber.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber];
                dgv_Info_Chamber.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber];
            }
            else
            {
                dgv_Chamber.Visible = false;
                dgv_Info_Chamber.Visible = false;
                lb_Desc_Chamber.Visible = true;
            }

            if (m_Sys_Set.m_bUse_Chiller)
            {
                dgv_Chiller.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller];
                dgv_Info_Chiller.DataSource = m_Sys_Set.m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller];
            }
            else
            {
                dgv_Chiller.Visible = false;
                dgv_Info_Chiller.Visible = false;
                lb_Desc_Chiller.Visible = true;
            }
            //-

            lv_Link_Info.BeginUpdate();
            if (lv_Link_Info.Items.Count > 0)
            {
                lv_Link_Info.Items.Clear();
            }

            for (int i = 0; i < m_Sys_Link.m_Link_Info.Count; i++)
            {
                ListViewItem n_Item = new ListViewItem("");
                n_Item.Checked = m_Sys_Link.m_Link_Info[i].Use;

                if (m_Sys_Link.m_Link_Info[i].No == -1) { n_Item.SubItems.Add(""); }     else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].No + 1).ToString()); }
                if (m_Sys_Link.m_Link_Info[i].BD_No == -1) { n_Item.SubItems.Add(""); }  else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].BD_No + 1).ToString()); }
                if (m_Sys_Link.m_Link_Info[i].BD_CH == -1) { n_Item.SubItems.Add(""); }  else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].BD_CH + 1).ToString()); }

                if (m_Sys_Set.m_bUse_DAQ) { if (m_Sys_Link.m_Link_Info[i].DAQ_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].DAQ_No + 1).ToString()); } } else { n_Item.SubItems.Add(""); }
                if (m_Sys_Set.m_bUse_DMM) { if (m_Sys_Link.m_Link_Info[i].DMM_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].DMM_No + 1).ToString()); } } else { n_Item.SubItems.Add(""); }
                if (m_Sys_Set.m_bUse_Ins) { if (m_Sys_Link.m_Link_Info[i].Ins_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].Ins_No + 1).ToString()); } } else { n_Item.SubItems.Add(""); }
                if (m_Sys_Set.m_bUse_DAU) { if (m_Sys_Link.m_Link_Info[i].DAU_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].DAU_No + 1).ToString()); } } else { n_Item.SubItems.Add(""); }
                if (m_Sys_Set.m_bUse_BMS) { if (m_Sys_Link.m_Link_Info[i].BMS_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].BMS_No + 1).ToString()); } } else { n_Item.SubItems.Add(""); }
                if (m_Sys_Set.m_bUse_MCZ) { if (m_Sys_Link.m_Link_Info[i].MCZ_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].MCZ_No + 1).ToString()); } } else { n_Item.SubItems.Add(""); }
                if (m_Sys_Set.m_bUse_MBT) { if (m_Sys_Link.m_Link_Info[i].MBT_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].MBT_No + 1).ToString()); } } else { n_Item.SubItems.Add(""); }
                if (m_Sys_Set.m_bUse_MUX) { if (m_Sys_Link.m_Link_Info[i].MUX_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].MUX_No + 1).ToString() + "-" + (m_Sys_Link.m_Link_Info[i].MUX_CH + 1).ToString()); } } else { n_Item.SubItems.Add(""); }

                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                if (m_Sys_Set.m_bUse_Chamber) { if (m_Sys_Link.m_Link_Info[i].Chamber_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].Chamber_No + 1).ToString()); } } else { n_Item.SubItems.Add(""); }
                if (m_Sys_Set.m_bUse_Chiller) { if (m_Sys_Link.m_Link_Info[i].Chiller_No == -1) { n_Item.SubItems.Add(""); } else { n_Item.SubItems.Add((m_Sys_Link.m_Link_Info[i].Chiller_No + 1).ToString()); } } else { n_Item.SubItems.Add(""); }
                //-

                lv_Link_Info.Items.Add(n_Item);
            }
            lv_Link_Info.EndUpdate();
        }

        private void lv_Link_Info_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewItem n_Item = lv_Link_Info.GetItemAt(e.X, e.Y);
            m_CurSubItem = n_Item.GetSubItemAt(e.X, e.Y);

            int n_idxSub = n_Item.SubItems.IndexOf(m_CurSubItem);

            int n_Posleft = m_CurSubItem.Bounds.Left + 2;
            int n_PosWidth = m_CurSubItem.Bounds.Width;

            if (n_idxSub >= 0 && n_idxSub <= 3)
            {
                return;
            }

            try
            {
                if (n_idxSub == 4)
                {
                    if (m_Sys_Set.m_bUse_DAQ)
                    {
                        dgv_DAQ.SetBounds(n_Posleft + lv_Link_Info.Left, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_DAQ.Visible = true;
                        dgv_DAQ.Focus();
                    }
                }
                else if (n_idxSub == 5)
                {
                    if (m_Sys_Set.m_bUse_DMM)
                    {
                        dgv_DMM.SetBounds(n_Posleft + lv_Link_Info.Left, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_DMM.Visible = true;
                        dgv_DMM.Focus();
                    }
                }
                else if (n_idxSub == 6)
                {
                    if (m_Sys_Set.m_bUse_Ins)
                    {
                        dgv_Ins.SetBounds(n_Posleft + lv_Link_Info.Left, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_Ins.Visible = true;
                        dgv_Ins.Focus();
                    }
                }
                else if (n_idxSub == 7)
                {
                    if (m_Sys_Set.m_bUse_DAU)
                    {
                        dgv_DAU.SetBounds(n_Posleft + lv_Link_Info.Left, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_DAU.Visible = true;
                        dgv_DAU.Focus();
                    }
                }
                else if (n_idxSub == 8)
                {
                    if (m_Sys_Set.m_bUse_BMS)
                    {
                        dgv_BMS.SetBounds(n_Posleft + lv_Link_Info.Left, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_BMS.Visible = true;
                        dgv_BMS.Focus();
                    }
                }
                else if (n_idxSub == 9)
                {
                    if (m_Sys_Set.m_bUse_MCZ)
                    {
                        dgv_MxZ.SetBounds(n_Posleft + lv_Link_Info.Left, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_MxZ.Visible = true;
                        dgv_MxZ.Focus();
                    }
                }
                else if (n_idxSub == 10)
                {
                    if (m_Sys_Set.m_bUse_MBT)
                    {
                        dgv_MBT.SetBounds(n_Posleft + lv_Link_Info.Left, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_MBT.Visible = true;
                        dgv_MBT.Focus();
                    }
                }
                else if (n_idxSub == 11)
                {
                    if (m_Sys_Set.m_bUse_MUX)
                    {
                        dgv_MUX.SetBounds(n_Posleft + lv_Link_Info.Left, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_MUX.Visible = true;
                        dgv_MUX.Focus();
                    }
                }
                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                else if (n_idxSub == 12)
                {
                    if (m_Sys_Set.m_bUse_Chamber)
                    {
                        dgv_Chamber.SetBounds(n_Posleft + lv_Link_Info.Left - 200, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_Chamber.Visible = true;
                        dgv_Chamber.Focus();
                    }
                }
                else if (n_idxSub == 13)
                {
                    if (m_Sys_Set.m_bUse_Chiller)
                    {
                        dgv_Chiller.SetBounds(n_Posleft + lv_Link_Info.Left - 200, m_CurSubItem.Bounds.Top + lv_Link_Info.Top, n_PosWidth + 300, m_CurSubItem.Bounds.Height + 150);
                        dgv_Chiller.Visible = true;
                        dgv_Chiller.Focus();
                    }
                }
                //-
            }
            catch { }
        }

        private void lv_Link_Info_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            m_bIsEdit = true;
        }

        private void DataGridView_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridView n_GridView = (DataGridView)sender;

            string n_Selected_Text = string.Empty;

            if (n_GridView.Tag.Equals("MUX"))
            {
                n_Selected_Text = n_GridView.Rows[n_GridView.CurrentCell.RowIndex].Cells["MUX_CH"].Value.ToString();
            }
            else
            {
                n_Selected_Text = (n_GridView.CurrentCell.RowIndex + 1).ToString();
            }
            n_GridView.Hide();

            if (m_CurSubItem != null)
            {
                m_CurSubItem.Text = n_Selected_Text;
                m_bIsEdit = true;
            }
        }

        private void DataGridView_KeyDown(object sender, KeyEventArgs e)
        {
            DataGridView n_GridView = (DataGridView)sender;

            string n_Selected_Text = (n_GridView.CurrentCell.RowIndex + 1).ToString();
            n_GridView.Hide();

            switch(e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;
                    m_CurSubItem.Text = n_Selected_Text;
                    m_bIsEdit = true;
                    break;
                case Keys.Escape:
                    e.Handled = true;
                    break;
                default:
                    return;
            }
        }

        private void DataGridView_Leave(object sender, EventArgs e)
        {
            DataGridView n_GridView = (DataGridView)sender;
            n_GridView.Hide();
        }

        private void bt_Init_Click(object sender, EventArgs e)
        {
            //+ Add by LBG - 230403 : 언어 변경 적용
            string n_sMsgBox = string.Empty;
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_sMsgBox = "전체 설정 값을 초기화 하시겠습니까?\n(수정하시던 내용은 저장되지 않습니다.)";
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_sMsgBox = "Are you sure you want to reset the overall settings?\n(Your modifications will not be saved.)";
            }
            //-

            if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Init_Ctrl();
            }
        }

        private void bt_Ok_Click(object sender, EventArgs e)
        {
            //+ Add by LBG - 230403 : 언어 변경 적용
            string n_sMsgBox = string.Empty;
            if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
            {
                n_sMsgBox = "현재 수정한 내용을 저장 하시겠습니까?";
            }
            else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
            {
                n_sMsgBox = "Do you want to save the current modifications?";
            }
            //-
            if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Save_System_Link();
                m_Sys_Link.Save_System_Link();
                m_bIsEdit = false;
                //MessageBox.Show("저장을 완료하였습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("저장을 완료하였습니다.\n\n해당 내용을 적용하시려면 ABTProV2 프로그램을\n종료 후 재시작 해주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("The save has been successfully saved.\n\nTo apply this, exit and restart the ABTProV2 program.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
            }
        }

        private void Save_System_Link()
        {
            if(m_Sys_Link.m_Link_Info.Count > 0)
            {
                m_Sys_Link.m_Link_Info.Clear();
            }

            for(int i = 0; i < lv_Link_Info.Items.Count; i++)
            {
                ListViewItem n_Item = lv_Link_Info.Items[i];

                Sys_Link n_Link_Info = new Sys_Link();

                n_Link_Info.Use = n_Item.Checked;

                int n_iVal_Temp = -1;

                int.TryParse(n_Item.SubItems[1].Text, out n_iVal_Temp);
                n_Link_Info.No = n_iVal_Temp - 1;
                n_iVal_Temp = -1;
                int.TryParse(n_Item.SubItems[2].Text, out n_iVal_Temp);
                n_Link_Info.BD_No = n_iVal_Temp - 1;
                n_iVal_Temp = -1;
                int.TryParse(n_Item.SubItems[3].Text, out n_iVal_Temp);
                n_Link_Info.BD_CH = n_iVal_Temp - 1;
                n_iVal_Temp = -1;

                if (n_Item.SubItems[4].Text.Length > 0)
                {
                    int.TryParse(n_Item.SubItems[4].Text, out n_iVal_Temp);
                    n_Link_Info.DAQ_No = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.DAQ_No = -1;
                }
                n_iVal_Temp = -1;

                if (n_Item.SubItems[5].Text.Length > 0)
                {
                    int.TryParse(n_Item.SubItems[5].Text, out n_iVal_Temp);
                    n_Link_Info.DMM_No = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.DMM_No = -1;
                }
                n_iVal_Temp = -1;

                if (n_Item.SubItems[6].Text.Length > 0)
                {
                    int.TryParse(n_Item.SubItems[6].Text, out n_iVal_Temp);
                    n_Link_Info.Ins_No = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.Ins_No = -1;
                }
                n_iVal_Temp = -1;

                if (n_Item.SubItems[7].Text.Length > 0)
                {
                    int.TryParse(n_Item.SubItems[7].Text, out n_iVal_Temp);
                    n_Link_Info.DAU_No = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.DAU_No = -1;
                }
                n_iVal_Temp = -1;

                if (n_Item.SubItems[8].Text.Length > 0)
                {
                    int.TryParse(n_Item.SubItems[8].Text, out n_iVal_Temp);
                    n_Link_Info.BMS_No = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.BMS_No = -1;
                }
                n_iVal_Temp = -1;

                if (n_Item.SubItems[9].Text.Length > 0)
                {
                    int.TryParse(n_Item.SubItems[9].Text, out n_iVal_Temp);
                    n_Link_Info.MCZ_No = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.MCZ_No = -1;
                }
                n_iVal_Temp = -1;

                if (n_Item.SubItems[10].Text.Length > 0)
                {
                    int.TryParse(n_Item.SubItems[10].Text, out n_iVal_Temp);
                    n_Link_Info.MBT_No = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.MBT_No = -1;
                }
                n_iVal_Temp = -1;

                if (n_Item.SubItems[11].Text.Length > 0)
                {
                    string[] n_sMUX_Splite = n_Item.SubItems[11].Text.Split('-');

                    int.TryParse(n_sMUX_Splite[0], out n_iVal_Temp);
                    n_Link_Info.MUX_No = n_iVal_Temp - 1;
                    n_iVal_Temp = -1;
                    int.TryParse(n_sMUX_Splite[1], out n_iVal_Temp);
                    n_Link_Info.MUX_CH = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.MUX_No = -1;
                    n_Link_Info.MUX_CH = -1;
                }
                n_iVal_Temp = -1;

                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                if (n_Item.SubItems[12].Text.Length > 0)
                {
                    int.TryParse(n_Item.SubItems[12].Text, out n_iVal_Temp);
                    n_Link_Info.Chamber_No = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.Chamber_No = -1;
                }
                n_iVal_Temp = -1;

                if (n_Item.SubItems[13].Text.Length > 0)
                {
                    int.TryParse(n_Item.SubItems[13].Text, out n_iVal_Temp);
                    n_Link_Info.Chiller_No = n_iVal_Temp - 1;
                }
                else
                {
                    n_Link_Info.Chiller_No = -1;
                }
                //-

                m_Sys_Link.m_Link_Info.Add(i, n_Link_Info);
            }
        }

        private void bt_Cancel_Click(object sender, EventArgs e)
        {
            if (m_bIsEdit)
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                string n_sMsgBox = string.Empty;
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    n_sMsgBox = "현재 수정 작업을 취소 하시겠습니까?\n(수정하시던 내용은 저장되지 않습니다.)";
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    n_sMsgBox = "Are you sure you want to cancel the current modification?\n(Your modifications will not be saved.)";
                }
                //-

                if (MessageBox.Show(n_sMsgBox, "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }
    }
}
