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
    public partial class frmInput_Text : Form
    {
        string m_sTitle;
        Mainframe m_MainFrame;

        public string INPUT_TEXT
        {
            get
            {
                return txt_InputVal.Text;
            }
        }


        public frmInput_Text(string n_sTitleCaption, Mainframe n_MainFrame, string strDefault)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;
            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-

            m_sTitle = n_sTitleCaption;
            txt_InputVal.Text = strDefault;

        }

        public frmInput_Text(string n_sTitleCaption, Mainframe n_MainFrame)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;
            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-

            m_sTitle = n_sTitleCaption;
        }

        private void frmInput_Text_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterParent;

            lb_Title.Text = m_sTitle;

            this.ActiveControl = txt_InputVal;
            txt_InputVal.Focus();
        }

        private void txt_InputVal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        // --------------------------
        //
        // --------------------------
        private void txt_InputVal_Click(object sender, EventArgs e)
        {
            ((TextBox)sender).SelectAll();
        }
    }
}
