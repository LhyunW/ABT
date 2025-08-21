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
    public partial class frmError_Clear : Form
    {
        List<Alarm_Info> m_Alarm_List;

        List<int> m_Ret_Ch;

        Mainframe m_MainFrame;

        public List<int> RESET_LIST
        {
            get
            {
                return m_Ret_Ch;
            }
        }

        public frmError_Clear(Mainframe n_MainFrame, List<Alarm_Info> n_Aalarm_List = null)
        {
            InitializeComponent();

            //+ Add by LBG - 230403 : 언어 변경 적용
            m_MainFrame = n_MainFrame;
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-

            if (n_Aalarm_List != null)
            {
                m_Alarm_List = n_Aalarm_List;
            }
            else
            {
                m_Alarm_List = new List<Alarm_Info>();
            }
        }

        public void Add_AlarmList(Alarm_Info n_AlarmList)
        {
            m_Alarm_List.Add(n_AlarmList);
        }

        public void Add_AlarmList(List<Alarm_Info> n_AlarmList)
        {
            if (n_AlarmList != null && n_AlarmList.Count > 0)
            {
                foreach (Alarm_Info n_info in n_AlarmList)
                {
                    m_Alarm_List.Add(n_info);
                }
            }
        }

        private delegate void delegate_Disp_Info();
        private void Disp_Info()
        {
            if (this.InvokeRequired)
            {
                var d = new delegate_Disp_Info(Disp_Info);
                this.Invoke(d, new object[] { });
            }
            else
            {
                List<int> n_Ch_No = new List<int>();

                if (m_Alarm_List != null && m_Alarm_List.Count > 0)
                {
                    foreach (Alarm_Info n_Info in m_Alarm_List)
                    {
                        bool n_Exist_CH = false;

                        if (n_Ch_No.Count > 0)
                        {
                            for (int i = 0; i < n_Ch_No.Count; i++)
                            {

                            }
                        }

                        if (!n_Exist_CH)
                        {
                            ListViewItem n_Item = new ListViewItem();

                            n_Item.Checked = false;

                            n_Item.SubItems.Add(n_Info.CH_NO.ToString("CH 00"));
                            n_Item.SubItems.Add(n_Info.Alarm_Code);
                            n_Item.SubItems.Add(n_Info.Alarm_Description);

                            lv_Alarm_Info.Items.Add(n_Item);
                        }
                    }
                }
            }
        }

        private void bt_Accept_Click(object sender, EventArgs e)
        {
            if(lv_Alarm_Info.Items.Count > 0)
            {
                m_Ret_Ch = new List<int>();

                foreach (ListViewItem n_Item in lv_Alarm_Info.Items)
                {
                    if(n_Item.Checked)
                    {
                        int n_Ch_No = -1;
                        int.TryParse(n_Item.SubItems[1].ToString(), out n_Ch_No);

                        if (n_Ch_No != -1)
                        {
                            m_Ret_Ch.Add(n_Ch_No);
                        }
                    }
                }
            }
            else
            {
                m_Ret_Ch = null;
            }
        }

        private void bt_Cancel_Click(object sender, EventArgs e)
        {
            m_Ret_Ch = null;
        }
    }
}
