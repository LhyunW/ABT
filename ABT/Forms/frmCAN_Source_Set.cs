using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABT
{
    public partial class frmCAN_Source_Set : Form
    {
        Mainframe m_MainFrame;

        clsRecipeData m_CurRecipe;

        string m_sTitle_Text;

        CAN_Safety_Info m_CAN_Safety_Info;

        public CAN_Safety_Info CAN_SIGNAL_SET
        {
            get
            {
                return m_CAN_Safety_Info;
            }
        }

        public frmCAN_Source_Set(Mainframe n_MainFrame, clsRecipeData n_clsRecipeData, int n_iSel_Type)
        {
            InitializeComponent();

            m_MainFrame     = n_MainFrame;
            m_CurRecipe     = n_clsRecipeData;

            switch(n_iSel_Type)
            {
                case 0:             // Voltage
                    m_sTitle_Text = "ABTProV2 - Seleted CAN Signal (Voltage)";
                    break;
                case 1:             // Power
                    m_sTitle_Text = "ABTProV2 - Seleted CAN Signal (Power)";
                    break;
                case 2:             // Current
                    m_sTitle_Text = "ABTProV2 - Seleted CAN Signal (Current)";
                    break;
            }
        }

        private void frmCAN_Source_Set_Load(object sender, EventArgs e)
        {
            this.Text = m_sTitle_Text;
            
            Disp_MDBC_List();
        }

        private bool Disp_MDBC_List()
        {
            if (lv_Code_Info.Items.Count > 0)
            {
                lv_Code_Info.Items.Clear();
            }

            if (m_CurRecipe.CAN_SAFETY_INFO_LIST != null && m_CurRecipe.CAN_SAFETY_INFO_LIST.Count > 0)
            {
                List<ListViewItem> n_Item_List = new List<ListViewItem>();

                for (int i = 0; i < m_CurRecipe.CAN_SAFETY_INFO_LIST.Count; i++)
                {
                    CAN_Safety_Info n_Info = m_CurRecipe.CAN_SAFETY_INFO_LIST[i];

                    ListViewItem n_Item = new ListViewItem((i + 1).ToString());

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
                    MessageBox.Show("CAN 정보가 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("No CAN information.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                return false;
            }
        }

        private void bt_Ok_Click(object sender, EventArgs e)
        {
            if(lv_Code_Info.SelectedItems.Count > 0)
            {
                ListViewItem n_item = lv_Code_Info.SelectedItems[0];

                m_CAN_Safety_Info = m_CurRecipe.CAN_SAFETY_INFO_LIST[n_item.Index];

                this.DialogResult = DialogResult.OK;
            }
            else
            {
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("선택된 CAN Signal이 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("No CAN Signal selected.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void bt_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
