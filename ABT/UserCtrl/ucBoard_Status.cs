using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

using sysTimer = System.Threading.Timer;
using sysTimeout = System.Threading.Timeout;

namespace ABT
{
    public partial class ucBoard_Status : UserControl
    {
        int m_iBD_Cnt;
        List<Display_Board_Status> m_BD_Status;

        sysTimer m_tmr_Disp;

        Mainframe m_MainFrame;

        public ucBoard_Status(int n_iBD_Cnt, Mainframe n_MainFrame)
        {
            InitializeComponent();

            //+ Add by LBG - 230403 : 언어 변경 적용
            m_MainFrame = n_MainFrame;
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-

            m_iBD_Cnt = n_iBD_Cnt;
        }

        public void Set_Language()
        {
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
        }

        private void ucBoard_Status_Load(object sender, EventArgs e)
        {
            clsExctensions.DoubleBuffered(lv_BD_State, true);

            //+ Display용 Data 초기화
            m_BD_Status = new List<Display_Board_Status>();

            for (int i = 0; i < m_iBD_Cnt; i++)
            {
                Display_Board_Status n_Status = new Display_Board_Status();

                n_Status.bd_s_No            = (i + 1);
                n_Status.bd_s_Conected      = false;
                n_Status.bd_s_CH_Cnt        = 0;
                n_Status.bd_s_CH_Wait_Cnt   = 0;
                n_Status.bd_s_CH_Work_Cnt   = 0;
                n_Status.bd_s_IP_Addr       = "";
                n_Status.bd_s_Spec          = "";

                m_BD_Status.Add(n_Status);

                ListViewItem n_item = new ListViewItem(n_Status.bd_s_No.ToString());

                string n_BD_Connected = string.Empty;

                //+ Add by LBG - 230403 : 언어 변경 적용
                if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                {
                    if (n_Status.bd_s_Conected) { n_BD_Connected = "연결 성공"; } else { n_BD_Connected = "연결 끊김"; }
                }
                else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                {
                    if (n_Status.bd_s_Conected) { n_BD_Connected = "Connected"; } else { n_BD_Connected = "Disconnected"; }
                }
                //-

                n_item.SubItems.Add(n_BD_Connected);
                n_item.SubItems.Add(n_Status.bd_s_CH_Cnt.ToString("0"));
                n_item.SubItems.Add(n_Status.bd_s_CH_Wait_Cnt.ToString("0"));
                n_item.SubItems.Add(n_Status.bd_s_CH_Work_Cnt.ToString("0"));
                n_item.SubItems.Add(n_Status.bd_s_IP_Addr);
                n_item.SubItems.Add(n_Status.bd_s_Spec);

                lv_BD_State.Items.Add(n_item);
            }

            m_tmr_Disp = new sysTimer(tmr_Disp_Tick, null, 500, 1000);
            //-
        }

        private void ListView_Set_Height(ListView n_View, int n_iHeight)
        {
            ImageList n_ImgList = new ImageList();
            n_ImgList.Images.Clear();

            n_ImgList.ImageSize = new Size(1, n_iHeight);
            n_View.SmallImageList = n_ImgList;
        }

        public bool Set_Disp_BD_Status(int n_iBD_No, Display_Board_Status n_DispData)
        {
            if (m_BD_Status != null && n_iBD_No < m_BD_Status.Count)
            {
                m_BD_Status[n_iBD_No] = n_DispData;
                return true;
            }
            return false;
        }

        private void tmr_Disp_Tick(object n_State)
        {
            if (m_BD_Status.Count > 0)
            {
                try
                {
                    Display_Data();
                }
                catch { }
            }
        }

        private delegate void Delegate_Disp_Data();
        private void Display_Data()
        {
            if (this.InvokeRequired)
            {
                var d = new Delegate_Disp_Data(Display_Data);
                this.Invoke(d, new object[] { });
            }
            else
            {

                lv_BD_State.BeginUpdate();
                for (int i = 0; i < m_BD_Status.Count; i++)
                {
                    Display_Board_Status n_Status = m_BD_Status[i];

                    ListViewItem n_item = lv_BD_State.Items[i];

                    string n_BD_Connected = string.Empty;

                    //+ Add by LBG - 230403 : 언어 변경 적용
                    if (m_MainFrame.SystemLanguage == LanguageType.KOREAN)
                    {
                        if (n_Status.bd_s_Conected) { n_BD_Connected = "연결 성공"; } else { n_BD_Connected = "연결 끊김"; }
                    }
                    else if (m_MainFrame.SystemLanguage == LanguageType.ENGLISH)
                    {
                        if (n_Status.bd_s_Conected) { n_BD_Connected = "Connected"; } else { n_BD_Connected = "Disconnected"; }
                    }
                    //-

                    n_item.SubItems[1].Text = n_BD_Connected;
                    n_item.SubItems[2].Text = n_Status.bd_s_CH_Cnt.ToString("0");
                    n_item.SubItems[3].Text = n_Status.bd_s_CH_Wait_Cnt.ToString("0");
                    n_item.SubItems[4].Text = n_Status.bd_s_CH_Work_Cnt.ToString("0");
                    n_item.SubItems[5].Text = n_Status.bd_s_IP_Addr;
                    n_item.SubItems[6].Text = n_Status.bd_s_Spec;

                    //lv_BD_State.Items.Add(n_item);
                }
                lv_BD_State.EndUpdate();
            }
        }

        public int GetBoardCount()
        {
            return m_BD_Status.Count;
        }

        public Display_Board_Status GetBoardStatus(int idx)
        {
            return m_BD_Status[idx];
        }

        public bool GetBoardConnectivity(int idx)
        {
            if (idx >= 0)
            {
                if (m_BD_Status != null && idx < m_BD_Status.Count)
                {
                    return m_BD_Status[idx].bd_s_Conected;
                }
            }
            return false;
        }

        private void ucBoard_Status_Resize(object sender, EventArgs e)
        {
            lbl_sep1.Left = lv_BD_State.Left;

            if (m_iBD_Cnt > 4) lbl_sep1.Width = lv_BD_State.Width - 20;
            else lbl_sep1.Width = lv_BD_State.Width;
        }
    }
}