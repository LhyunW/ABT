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
    public partial class frmGraph_RT_ACIA : Form
    {
        Mainframe m_Mainframe;
        int m_iCh_No;

        public int graph_ChNo
        {
            get { return m_iCh_No; }
        }

        // -------------------------------------
        // ghbaik
        // -------------------------------------
        public int nyqu_activeIndex
        {
            get { return nyqu.MtActiveGraphIndex; }
            set { nyqu.MtActiveGraphIndex = value; }
        }
        public int bodeZ_activeIndex
        {
            get { return bodeZ.MtActiveGraphIndex; }
            set { bodeZ.MtActiveGraphIndex = value; }
        }
        public int bodeT_activeIndex
        {
            get { return bodeT.MtActiveGraphIndex; }
            set { bodeT.MtActiveGraphIndex = value; }
        }

        public frmGraph_RT_ACIA(Mainframe n_Mainframe, int n_iCh_No)
        {
            InitializeComponent();

            m_Mainframe     = n_Mainframe;
            m_iCh_No = n_iCh_No;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_Mainframe, this, m_Mainframe.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
        }

        private void frmGraph_ACIA_RealTime_Load(object sender, EventArgs e)
        {
            if (m_Mainframe.SystemLanguage == LanguageType.KOREAN)
            {
                this.lb_Ch_No.Text = "CH : " + (m_iCh_No + 1).ToString("00") + ", ACIA 실시간 그래프";
            }
            else if (m_Mainframe.SystemLanguage == LanguageType.ENGLISH)
            {
                this.lb_Ch_No.Text = "CH : " + (m_iCh_No + 1).ToString("00") + ", ACIA Realtime Graph";
            }

            this.Text           = "ABT - " + lb_Ch_No.Text;

            nyqu_activeIndex    = 0;
            bodeZ_activeIndex   = 0;
            bodeT_activeIndex   = 0;

            // ghbaik
            clearNyquist();
            clearBodeZ();
            clearBodeT();
        }

        // ----------------------------------------------------------
        // ghbaik
        // ----------------------------------------------------------
        public void clearNyquist()
        {
            nyqu.ClearLists();
            nyqu.MtActiveGraphIndex = 0;
            nyqu.MtActivePointIndex = 0;
        }
        public void clearBodeZ()
        {
            bodeZ.ClearLists();
            bodeZ.MtActiveGraphIndex = 0;
            bodeZ.MtActivePointIndex = 0;
        }
        public void clearBodeT()
        {
            bodeT.ClearLists();
            bodeT.MtActiveGraphIndex = 0;
            bodeT.MtActivePointIndex = 0;
        }

        public void setNyquGraphIndex(int nidx)
        {
            if (nidx < 0) nidx = 0;
            nyqu.MtActiveGraphIndex = nidx;
        }
        public void setNyquPointIndex(int nidx)
        {
            if (nidx < 0) nidx = 0;
            nyqu.MtActivePointIndex = nidx;
        }

        public void setBodeZGraphIndex(int nidx)
        {
            if (nidx < 0) nidx = 0;
            bodeZ.MtActiveGraphIndex = nidx;
        }
        public void setBodeZPointIndex(int nidx)
        {
            if (nidx < 0) nidx = 0;
            bodeZ.MtActivePointIndex = nidx;
        }

        public void setBodeTGraphIndex(int nidx)
        {
            if (nidx < 0) nidx = 0;
            bodeT.MtActiveGraphIndex = nidx;
        }
        public void setBodeTPointIndex(int nidx)
        {
            if (nidx < 0) nidx = 0;
            bodeT.MtActivePointIndex = nidx;
        }

        public void Add_Value_Nyquist(double nq_re, double nq_im)
        {
            if (double.IsNaN(nq_re)) nq_re      = 0;
            if (double.IsNaN(nq_im)) nq_im      = 0;
            if (double.IsInfinity(nq_re)) nq_re = 0;
            if (double.IsInfinity(nq_im)) nq_im = 0;

            nyqu.AddList(nq_re, nq_im);
        }
        public void Add_Value_Bode(double freq, double mag, double phase)
        {
            if (double.IsNaN(freq)) freq        = 0;
            if (double.IsNaN(mag)) mag          = 0;
            if (double.IsNaN(phase)) phase      = 0;
            if (double.IsInfinity(freq)) freq   = 0;
            if (double.IsInfinity(mag)) mag     = 0;
            if (double.IsInfinity(phase)) phase = 0;

            bodeZ.AddList(freq, mag, phase);
            bodeT.AddList(freq, mag, phase);
        }

        // ----------------------------------------------------------
        // to here ghbaik
        // ----------------------------------------------------------

        private void bt_Close_Click(object sender, EventArgs e)
        {
            m_Mainframe.IS_Graph_RT_ACIA = false;

            this.Close();
        }

        private void frmGraph_RT_ACIA_FormClosed(object sender, FormClosedEventArgs e)
        {
            m_Mainframe.IS_Graph_RT_ACIA = false;
        }
    }
}
