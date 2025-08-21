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
    public partial class frmCH_Status_Popup : Form
    {
        bool m_bAlarm;

        CH_Status_Popup_Ret m_Ret_Val;

        Mainframe m_MainFrame;

        public CH_Status_Popup_Ret Popup_Menu_Ret
        {
            get
            {
                return m_Ret_Val;
            }
        }


        public frmCH_Status_Popup(bool n_bAlarm, Mainframe n_MainFrame)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-

            m_bAlarm = n_bAlarm;

            m_Ret_Val = CH_Status_Popup_Ret.None;
        }

        private void frmCH_Status_Popup_Load(object sender, EventArgs e)
        {
            if(m_bAlarm)
            {
                bt_Alarm_Clear.Enabled      = true;                
                bt_Work_Continuous.Enabled  = true;
                bt_Work_NextStep.Enabled    = true;  // ghbaik
                bt_Work_Stop.Enabled        = true;
            }
            else
            {
                bt_Alarm_Clear.Enabled      = true;
            }
        }

        private void bt_Alarm_Clear_Click(object sender, EventArgs e)
        {
            m_Ret_Val = CH_Status_Popup_Ret.AlarmClear;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void bt_Work_Continuous_Click(object sender, EventArgs e)
        {
            m_Ret_Val = CH_Status_Popup_Ret.ContinueStart;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void bt_Work_Stop_Click(object sender, EventArgs e)
        {
            m_Ret_Val = CH_Status_Popup_Ret.WorkStop;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void bt_Cancel_Click(object sender, EventArgs e)
        {
            // 취소
        }

        private void bt_Work_NextStep_Click(object sender, EventArgs e)
        {
            m_Ret_Val = CH_Status_Popup_Ret.NextStep;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
