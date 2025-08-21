using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using sysTimer = System.Threading.Timer;
using sysTimeout = System.Threading.Timeout;

namespace ABT
{
    public partial class ucChannel_Detail : UserControl
    {
        int m_iCH_No;

        // clsRecipeData m_CurRecipeData;
        Display_CH_Data m_stDisp_Data;

        sysTimer m_tmrDisplay;

        public int CH_NO
        {
            get { return m_iCH_No; }
            set { m_iCH_No = value; }
        }


        // ------------------------------------------------------
        // Connect Event
        // ------------------------------------------------------
        public delegate void RaiseSelectStepEventHandler(int channelindex, string stepfilepath);
        public RaiseSelectStepEventHandler OnSelectStepinfo = null;



        public ucChannel_Detail()
        {
            InitializeComponent();

            //m_CurRecipeData = null;

            m_stDisp_Data = new Display_CH_Data();

            this.SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        }

        private void ucChannel_Detail_Load(object sender, EventArgs e)
        {
            grb_DetailBase.Text = "Channel " + (m_iCH_No + 1).ToString("00") + " 상세 정보";
            clsExctensions.DoubleBuffered(lv_Detail_List, true);

            Init_Display();

            ListView_Set_Height(lv_Detail_List, 22);

            m_tmrDisplay = new sysTimer(tmr_Display_Tick, null, 500, 1000);
        }

        private void ListView_Set_Height(ListView n_View, int n_iHeight)
        {
            ImageList n_ImgList = new ImageList();
            n_ImgList.Images.Clear();

            n_ImgList.ImageSize = new Size(1, n_iHeight);
            n_View.SmallImageList = n_ImgList;
        }

        private void Init_Display()
        {
            //lv_Detail_List.Items.Clear();

            int n_Items_Cnt = lv_Detail_List.Items.Count;

            List<string> n_sItems = new List<string>();
            List<string> n_sValues = new List<string>();

            for(int i = 0; i < n_Items_Cnt; i++)
            {
                n_sItems.Add(lv_Detail_List.Items[i].Text);
                n_sValues.Add(lv_Detail_List.Items[i].SubItems[0].Text);
            }
        }

        // -----------------------------
        // ghbaik
        // -----------------------------
        //public void Set_Disp_CH_Data(Display_CH_Data n_DispData)
        //{
        //    m_stDisp_Data = n_DispData;
        //}

        private void tmr_Display_Tick(object n_obStatus)
        {
            Display_Data();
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
                lv_Detail_List.BeginUpdate();
                lv_Detail_List.Items[0].SubItems[1].Text = m_stDisp_Data.ch_No.ToString();
                lv_Detail_List.Items[1].SubItems[1].Text = m_stDisp_Data.ch_Time;
                lv_Detail_List.Items[2].SubItems[1].Text = m_stDisp_Data.ch_Time_Total;
                lv_Detail_List.Items[3].SubItems[1].Text = m_stDisp_Data.ch_State;
                lv_Detail_List.Items[4].SubItems[1].Text = m_stDisp_Data.ch_Volt.ToString("0.000");

                lv_Detail_List.Items[5].SubItems[1].Text = m_stDisp_Data.ch_Curr.ToString("0.000");
                lv_Detail_List.Items[6].SubItems[1].Text = m_stDisp_Data.ch_Capa.ToString("0.000");
                lv_Detail_List.Items[7].SubItems[1].Text = m_stDisp_Data.ch_Char_Capa.ToString("0.000");
                lv_Detail_List.Items[8].SubItems[1].Text = m_stDisp_Data.ch_Disc_Capa.ToString("0.000");
                lv_Detail_List.Items[9].SubItems[1].Text = m_stDisp_Data.ch_Capatitance.ToString("0.000");

                lv_Detail_List.Items[10].SubItems[1].Text = m_stDisp_Data.ch_Impedance.ToString("0.000");
                lv_Detail_List.Items[11].SubItems[1].Text = m_stDisp_Data.ch_Power.ToString("0.000");
                lv_Detail_List.Items[12].SubItems[1].Text = m_stDisp_Data.ch_Cycle_Cur.ToString();
                lv_Detail_List.Items[13].SubItems[1].Text = m_stDisp_Data.ch_Cycle_Total.ToString();
                lv_Detail_List.Items[14].SubItems[1].Text = m_stDisp_Data.ch_Test_Name;

                lv_Detail_List.Items[15].SubItems[1].Text = m_stDisp_Data.ch_Schedule_Name;
                lv_Detail_List.Items[16].SubItems[1].Text = m_stDisp_Data.ch_Code;
                lv_Detail_List.EndUpdate();
            }
        }

        private void bt_WorkStart_Click(object sender, EventArgs e)
        {
            frmInput_Text n_frmInput_Text = new frmInput_Text("작업 이름을 입력하세요.");
            n_frmInput_Text.StartPosition = FormStartPosition.CenterParent;

            if (n_frmInput_Text.ShowDialog() == DialogResult.OK)
            {
                frmRecipe_List n_frmRecipe_List = new frmRecipe_List();
                n_frmRecipe_List.StartPosition = FormStartPosition.CenterParent;

                n_frmRecipe_List.WORK_NAME = n_frmInput_Text.INPUT_TEXT;

                if (n_frmRecipe_List.ShowDialog() == DialogResult.OK)
                {
                    string n_sRecipe_Path = n_frmRecipe_List.RECIPE_PATH;

                    if (n_sRecipe_Path.Length > 0)
                    {
                        //if (m_CurRecipeData != null)
                        //{
                        //    m_CurRecipeData = null;
                        //}

                        //m_CurRecipeData = new clsRecipeData(n_sRecipe_Path);
                        OnSelectStepinfo?.Invoke(m_iCH_No, n_sRecipe_Path);
                    }
                }
            }
        }

        private void bt_WorkGraph_Click(object sender, EventArgs e)
        {
            //frmGraph_Realtime n_Graph = new frmGraph_Realtime(, m_iCH_No);

            //n_Graph.Show();
        }
    }
}
