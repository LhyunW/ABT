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
    public partial class frmCAN_Code : Form
    {
        Mainframe m_MainFrame;

        public frmCAN_Code(Mainframe n_MainFrame)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;
        }

        private void Disp_Info(Dictionary<int, MDBC_Info> n_MDBC_Info, Dictionary<int, CAN_CODE_INFO> n_CAN_Code_Info)
        {
            if(n_MDBC_Info != null && n_MDBC_Info.Count > 0)
            {
                if(lv_Code_Info.Items.Count > 0)
                {
                    lv_Code_Info.Items.Clear();
                }

                for(int i = 0; i < n_CAN_Code_Info.Count; i++)
                {
                    string n_sSignal_Name = string.Empty;

                    CAN_CODE_INFO n_CAN_Info = n_CAN_Code_Info[i];

                    ListViewItem n_Item = new ListViewItem((i + 1).ToString());

                    for (int k = 0; k < n_MDBC_Info.Count; k++)
                    {
                        MDBC_Info n_Info = n_MDBC_Info[i];

                        if (n_Info.CODE_NO.Equals(n_CAN_Code_Info[i].Code_No))
                        {
                            n_sSignal_Name = n_Info.CODE_Name;
                        }
                    }

                    n_Item.SubItems.Add(n_CAN_Info.Code_No.ToString()   );
                    n_Item.SubItems.Add(n_CAN_Info.Code_Name.ToString() );
                    n_Item.SubItems.Add(n_CAN_Info.Code_Desc.ToString() );
                    n_Item.SubItems.Add(n_sSignal_Name);

                    lv_Code_Info.Items.Add(n_Item);
                }
            }
        }
    }
}
