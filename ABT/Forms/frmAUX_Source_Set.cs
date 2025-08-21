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
    public partial class frmAUX_Source_Set : Form
    {
        Mainframe m_MainFrame;
        clsRecipeData m_CurRecipe;

        int m_iStep_idx;

        AUX_Volt_Recipe m_AUX_Voltage_Info;
        public AUX_Volt_Recipe AUX_SOURCE_SET
        {
            get
            {
                return m_AUX_Voltage_Info;
            }
        }

        public frmAUX_Source_Set(Mainframe n_MainFrame, clsRecipeData n_clsRecipeData, int n_iStep_Index)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;
            m_CurRecipe = n_clsRecipeData;
            m_iStep_idx = n_iStep_Index;

            m_AUX_Voltage_Info = new AUX_Volt_Recipe();
        }

        private void frmAUX_Source_Set_Load(object sender, EventArgs e)
        {
            Disp_AUX();
        }

        private bool Disp_AUX()
        {
            if (lv_AUX_Volt.Items.Count > 0)
            {
                lv_AUX_Volt.Items.Clear();
            }

            if (m_CurRecipe.AUX_Volt_List.ContainsKey(m_iStep_idx) 
                && m_CurRecipe.AUX_Volt_List[m_iStep_idx] != null
                && m_CurRecipe.AUX_Volt_List[m_iStep_idx].Count > 0)
            {
                List<ListViewItem> n_Item_List = new List<ListViewItem>();

                for (int i = 0; i < m_CurRecipe.AUX_Volt_List[m_iStep_idx].Count; i++)
                {
                    AUX_Volt_Recipe n_Info = m_CurRecipe.AUX_Volt_List[m_iStep_idx][i];

                    ListViewItem n_Item = new ListViewItem((n_Info.AUX_V_Recipe_Idx + 1).ToString());
                    n_Item.SubItems.Add(n_Info.AUX_V_Recipe_Name);
                    n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_V_Recipe_Lower));
                    n_Item.SubItems.Add(string.Format("{0:0.0}", n_Info.AUX_V_Recipe_Upper));

                    n_Item_List.Add(n_Item);
                }

                lv_AUX_Volt.Items.AddRange(n_Item_List.ToArray());

                return true;
            }
            else
            {
                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("AUX 정보가 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("No AUX information.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //-
                return false;
            }
        }

        private void bt_Ok_Click(object sender, EventArgs e)
        {
            if (lv_AUX_Volt.SelectedItems.Count > 0)
            {
                ListViewItem n_item = lv_AUX_Volt.SelectedItems[0];

                m_AUX_Voltage_Info = m_CurRecipe.AUX_Volt_List[m_iStep_idx][n_item.Index];

                this.DialogResult = DialogResult.OK;
            }
            else
            {
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    MessageBox.Show("선택된 AUX Signal이 없습니다.\n확인 후 진행하여 주시길 바랍니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    MessageBox.Show("No AUX Signal selected.\nPlease check and proceed.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void bt_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}