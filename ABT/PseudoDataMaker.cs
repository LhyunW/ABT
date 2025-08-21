using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MinTech.ABTClass;
namespace ABT
{
    public partial class PseudoDataMaker : Form
    {
        Mainframe m_main;
        int ch = 0; 
        //public PseudoDataMaker()
        //{
        //    InitializeComponent();
        //}

        public PseudoDataMaker(int mch, Mainframe m_frm)
        {
            InitializeComponent();

            ch = mch;
            m_main = m_frm;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float fvalue = 0;

            float.TryParse(tb_chamber_pv.Text, out fvalue);
            if (fvalue > 0)
            {
                m_main.SetChamberPV(ch, fvalue);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            float fvalue = 0;
            if (rb_pv_chiller.Checked)
            {
                float.TryParse(tb_chiller_pv.Text, out fvalue);
                if (fvalue > 0)
                {
                    m_main.SetChillerPV(ch, fvalue);
                }
            }
            else
            if (rb_pv_chiller_lpm.Checked)
            {
                float.TryParse(tb_chiller_lpm_pv.Text, out fvalue);
                if (fvalue > 0)
                {
                    m_main.SetChillerLPMPV(ch, fvalue);
                }
            }
        }
    }
}
