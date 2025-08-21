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
    public partial class frmAbout : Form
    {
        Mainframe m_MainFrame;

        public frmAbout(Mainframe n_MainFrame )
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Define_Language.xml");
        }

        private void frmAbout_Deactivate(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}