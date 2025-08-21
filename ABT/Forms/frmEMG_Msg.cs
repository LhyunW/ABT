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
    public partial class frmEMG_Msg : Form
    {
        Mainframe m_MainFrame;

        public frmEMG_Msg(Mainframe n_MainFrame)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
        }
    }
}
