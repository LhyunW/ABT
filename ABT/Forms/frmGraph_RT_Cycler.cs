using System;
using System.Windows.Forms;

using ScottPlot;
using ScottPlot.Plottable;
using ScottPlot.Renderable;

namespace ABT
{
    public partial class frmGraph_RT_Cycler : Form
    {
        Mainframe m_Mainframe;
        int m_iCh_No;

        public int graph_ChNo
        {
            get { return m_iCh_No; }
        }

        int m_iNextPos;

        double[] m_dValVolt;
        double[] m_dValCurr;
        double[] m_dValCapa;

        double[] m_dValTime;

        Plot m_Plot;

        SignalPlot m_SigVolt;
        SignalPlot m_SigCurr;
        SignalPlot m_SigCapa;

        Axis m_AxisVolt;
        Axis m_AxisCurr;
        Axis m_AxisCapa;

        private bool isFirstLoaded = true;
        public bool FirstTime
        {
            get { return isFirstLoaded; }
            set { isFirstLoaded = value; }
        }

        public frmGraph_RT_Cycler(Mainframe n_Mainframe, int n_iCh_No)
        {
            InitializeComponent();

            m_dValVolt  = new double[604800];
            m_dValCurr  = new double[604800];
            m_dValCapa  = new double[604800];

            m_dValTime  = new double[604800];

            m_iNextPos  = 0;

            m_Mainframe = n_Mainframe;
            m_iCh_No    = n_iCh_No;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_Mainframe, this, m_Mainframe.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
        }

        private void frmGraph_Realtime_Load(object sender, EventArgs e)
        {
            Init_Graph();

            //+ Add by LBG - 230403 : 언어 변경 적용
            if (m_Mainframe.SystemLanguage == LanguageType.KOREAN)
            {
                this.lb_Ch_No.Text = "CH : " + (m_iCh_No + 1).ToString("00") + ", Cycler 실시간 그래프";
            }
            else if (m_Mainframe.SystemLanguage == LanguageType.ENGLISH)
            {
                this.lb_Ch_No.Text = "CH : " + (m_iCh_No + 1).ToString("00") + ", Cycler Realtime Graph";
            }
            //-
            this.Text = "ABT - " + lb_Ch_No.Text;
        }

        private void Init_Graph()
        {
            m_Plot = new Plot(1000, 800);

            m_SigVolt = m_Plot.AddSignal(m_dValVolt);
            m_SigVolt.YAxisIndex = 0;
            m_Plot.YAxis.Label("Voltage");
            m_Plot.YAxis.Color(m_SigVolt.Color);
            m_AxisVolt = m_Plot.YAxis;

            // plot another set of data using an additional axis
            m_SigCurr = m_Plot.AddSignal(m_dValCurr);
            m_AxisCurr = m_Plot.AddAxis(ScottPlot.Renderable.Edge.Left,  2, "Current", m_SigCurr.Color);
            m_SigCurr.YAxisIndex = 2;
            

            m_SigCapa = m_Plot.AddSignal(m_dValCapa);
            m_AxisCapa = m_Plot.AddAxis(ScottPlot.Renderable.Edge.Right,  3, "Capacity", m_SigCapa.Color);
            m_SigCapa.YAxisIndex = 3;

            //m_Plot.SetAxisLimitsY(0, 500);                                                  // 전압 Y축 Data Range 설정
            //m_Plot.SetAxisLimits(yMin: 10, yMax: 50, yAxisIndex: m_AxisCurr.AxisIndex);     // 전류 Y축 Data Range 설정
            //m_Plot.SetAxisLimits(yMin: 2000, yMax: 3000, yAxisIndex: m_AxisCapa.AxisIndex);    // 용량 Y축 Data Range 설정

            Graph_Set_RealTime n_st_G_Set = m_Mainframe.m_clsAppSet.GRAPH_SET;

            m_Plot.YAxis.LockLimits(false);                                                                                     // 전압 Y축 Auto Scale X
            m_AxisCurr.LockLimits(false);                                                                                       // 전류 Y축 Auto Scale X
            m_AxisCapa.LockLimits(false);                                                                                       // 용량 Y축 Auto Scale X

            m_Plot.SetAxisLimitsY(n_st_G_Set.Volt_Min, n_st_G_Set.Volt_Max);                                                    // 전압 Y축 Data Range 설정
            m_Plot.SetAxisLimits(yMin: n_st_G_Set.Curr_Min, yMax: n_st_G_Set.Curr_Max, yAxisIndex: m_AxisCurr.AxisIndex);       // 전류 Y축 Data Range 설정
            m_Plot.SetAxisLimits(yMin: n_st_G_Set.Capa_Min, yMax: n_st_G_Set.Capa_Max, yAxisIndex: m_AxisCapa.AxisIndex);       // 용량 Y축 Data Range 설정

            m_Plot.YAxis.LockLimits();                                                                                          // 전압 Y축 Auto Scale X
            m_AxisCurr.LockLimits();                                                                                            // 전류 Y축 Auto Scale X
            m_AxisCapa.LockLimits();                                                                                            // 용량 Y축 Auto Scale X

            m_Plot.YAxis.Color(n_st_G_Set.Volt_Color);
            m_AxisCurr.Color(n_st_G_Set.Curr_Color);
            m_AxisCapa.Color(n_st_G_Set.Capa_Color);

            m_SigVolt.Color = n_st_G_Set.Volt_Color;
            m_SigCurr.Color = n_st_G_Set.Curr_Color;
            m_SigCapa.Color = n_st_G_Set.Capa_Color;

            m_Plot.Grid(n_st_G_Set.Grid_Use);

            chb_Volt.ForeColor = n_st_G_Set.Volt_Color;
            chb_Curr.ForeColor = n_st_G_Set.Curr_Color;
            chb_Capa.ForeColor = n_st_G_Set.Capa_Color;

            m_Plot.YAxis.LockLimits();                                                      // 전압 Y축 Auto Scale X
            m_AxisCurr.LockLimits();                                                        // 전류 Y축 Auto Scale X
            m_AxisCapa.LockLimits();                                                        // 용량 Y축 Auto Scale X

            this.Graph_RealTime.Reset(m_Plot);
            this.Graph_RealTime.Refresh();
        }

        /// <summary>
        /// LBG : 그래프의 데이터를 집어 넣을 때 사용
        /// </summary>
        /// <param name="n_dVolt">전압</param>
        /// <param name="n_dCurr">전류</param>
        /// <param name="n_dCapa">용량</param>
        public void Add_Value(double n_dVolt, double n_dCurr, double n_dCapa)
        {
            if (m_dValVolt != null)
            {
                try
                {
                    if (m_dValVolt.Length == m_iNextPos)
                    {
                        m_iNextPos = 0;
                        Array.Clear(m_dValVolt, 0, m_dValVolt.Length);
                        Array.Clear(m_dValCurr, 0, m_dValCurr.Length);
                        Array.Clear(m_dValCapa, 0, m_dValCapa.Length);

                        Graph_RealTime.Plot.SetAxisLimits(xMax: 0);
                    }

                    double n_CurrentRightEdge = Graph_RealTime.Plot.GetAxisLimits().XMax;

                    if (m_iNextPos > n_CurrentRightEdge)
                    {
                        Graph_RealTime.Plot.SetAxisLimits(xMax: n_CurrentRightEdge + 1);
                    }

                    Graph_RealTime.Render();

                    m_dValVolt[m_iNextPos] = n_dVolt;
                    m_SigVolt.MaxRenderIndex = m_iNextPos;

                    m_dValCurr[m_iNextPos] = n_dCurr;
                    m_SigCurr.MaxRenderIndex = m_iNextPos;

                    m_dValCapa[m_iNextPos] = n_dCapa;
                    m_SigCapa.MaxRenderIndex = m_iNextPos;

                    m_dValTime[m_iNextPos] = DateTime.Now.ToOADate();

                    m_iNextPos += 1;

                    if(chb_AutoFit.Checked)
                    {
                        //Graph_RealTime.plt.AxisAutoX();
                        // ghbaik
                        Graph_RealTime.Plot.AxisAutoX();
                    }

                    //+ Range가 너무 많이 벗어 날 경우 그래프 Range 조정
                    Graph_Set_RealTime n_st_G_Set = m_Mainframe.m_clsAppSet.GRAPH_SET;
                    double n_dGap_Val = 0f;
                    if (n_st_G_Set.Volt_Min > n_dVolt || n_st_G_Set.Volt_Max < n_dVolt)
                    {
                        n_dGap_Val = n_dVolt / 2;

                        n_st_G_Set.Volt_Min = n_dVolt - n_dGap_Val;
                        n_st_G_Set.Volt_Max = n_dVolt + n_dGap_Val;
                    }

                    if (n_st_G_Set.Curr_Min > n_dCurr || n_st_G_Set.Curr_Max < n_dCurr)
                    {
                        n_dGap_Val = n_dCurr / 2;

                        n_st_G_Set.Curr_Min = n_dCurr - n_dGap_Val;
                        n_st_G_Set.Curr_Max = n_dCurr + n_dGap_Val;
                    }

                    if (n_st_G_Set.Capa_Min > n_dCapa|| n_st_G_Set.Capa_Max < n_dCapa)
                    {
                        n_dGap_Val = n_dCapa / 2;

                        n_st_G_Set.Capa_Min = n_dCapa - n_dGap_Val;
                        n_st_G_Set.Capa_Max = n_dCapa + n_dGap_Val;
                    }
                    m_Mainframe.m_clsAppSet.GRAPH_SET = n_st_G_Set;
                    m_Mainframe.m_clsAppSet.Save_App_Setting();

                    Graph_RealTime.Render();
                    //-
                }
                catch
                {
                    m_Mainframe.IS_Graph_RT_Cycler = false;
                    this.DialogResult = DialogResult.Abort;
                    this.Close();
                }
            }
        }
        
        private void bt_ImgSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog n_dlg = new SaveFileDialog();
            n_dlg.Filter = "Image File (*.png)|*.png";

            if(n_dlg.ShowDialog() == DialogResult.OK)
            {
                m_Plot.SaveFig(n_dlg.FileName);
            }
        }

        private void bt_Close_Click(object sender, EventArgs e)
        {
            m_Mainframe.IS_Graph_RT_Cycler = false;

            this.Close();
        }

        private void chb_Volt_CheckedChanged(object sender, EventArgs e)
        {
            m_SigVolt.IsVisible = chb_Volt.Checked;
            this.Graph_RealTime.Refresh();
        }

        private void chb_Curr_CheckedChanged(object sender, EventArgs e)
        {
            m_SigCurr.IsVisible = chb_Curr.Checked;
            this.Graph_RealTime.Refresh();
        }

        private void chb_Capa_CheckedChanged(object sender, EventArgs e)
        {
            m_SigCapa.IsVisible = chb_Capa.Checked;
            this.Graph_RealTime.Refresh();
        }

        private void bt_RangeSet_Click(object sender, EventArgs e)
        {
            frmGraph_RT_Cycler_Set n_frmGraph_Set = new frmGraph_RT_Cycler_Set(m_Mainframe);
            n_frmGraph_Set.StartPosition = FormStartPosition.CenterParent;

            if(n_frmGraph_Set.ShowDialog() == DialogResult.OK)
            {
                Graph_Set_RealTime n_st_G_Set = m_Mainframe.m_clsAppSet.GRAPH_SET;

                m_Plot.YAxis.LockLimits(false);                                                                                     // 전압 Y축 Auto Scale X
                m_AxisCurr.LockLimits(false);                                                                                       // 전류 Y축 Auto Scale X
                m_AxisCapa.LockLimits(false);                                                                                       // 용량 Y축 Auto Scale X

                m_Plot.SetAxisLimitsY(n_st_G_Set.Volt_Min, n_st_G_Set.Volt_Max);                                                    // 전압 Y축 Data Range 설정
                m_Plot.SetAxisLimits(yMin: n_st_G_Set.Curr_Min, yMax: n_st_G_Set.Curr_Max, yAxisIndex: m_AxisCurr.AxisIndex);       // 전류 Y축 Data Range 설정
                m_Plot.SetAxisLimits(yMin: n_st_G_Set.Capa_Min, yMax: n_st_G_Set.Capa_Max, yAxisIndex: m_AxisCapa.AxisIndex);       // 용량 Y축 Data Range 설정

                m_Plot.YAxis.LockLimits();                                                                                          // 전압 Y축 Auto Scale X
                m_AxisCurr.LockLimits();                                                                                            // 전류 Y축 Auto Scale X
                m_AxisCapa.LockLimits();                                                                                            // 용량 Y축 Auto Scale X

                m_Plot.YAxis.Color(n_st_G_Set.Volt_Color);
                m_AxisCurr.Color(n_st_G_Set.Curr_Color);
                m_AxisCapa.Color(n_st_G_Set.Capa_Color);

                m_SigVolt.Color = n_st_G_Set.Volt_Color;
                m_SigCurr.Color = n_st_G_Set.Curr_Color;
                m_SigCapa.Color = n_st_G_Set.Capa_Color;

                m_Plot.Grid(n_st_G_Set.Grid_Use);

                chb_Volt.ForeColor = n_st_G_Set.Volt_Color;
                chb_Curr.ForeColor = n_st_G_Set.Curr_Color;
                chb_Capa.ForeColor = n_st_G_Set.Capa_Color;

                m_Mainframe.m_clsAppSet.Save_App_Setting();

                Graph_RealTime.Render();
            }
        }

        private void frmGraph_RT_Cycler_FormClosed(object sender, FormClosedEventArgs e)
        {
            m_Mainframe.IS_Graph_RT_Cycler = false;
        }
    }
}
