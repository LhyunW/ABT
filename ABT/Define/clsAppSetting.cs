using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Data;
using System.Drawing;

namespace ABT
{
    public class clsAppSetting
    {
        Mainframe m_MainFrame;

        string m_sFilePath;

        DataSet m_App_Set;

        readonly string m_dt_Nm_Graph_Set_RealTime  = "Graph_Set_RealTime";
        readonly string m_dt_Nm_File_Path           = "App_Set_Path";
        readonly string m_dt_Nm_Func_Enable_Set     = "Func_Enable_Set";
        readonly string m_dt_Nm_Language            = "App_Set_Language";

        Graph_Set_RealTime m_st_G_Set;
        Func_Enable_Set m_st_Func_Enable_Set;

        public Graph_Set_RealTime GRAPH_SET
        {
            get
            {
                return m_st_G_Set;
            }
            set
            {
                m_st_G_Set = value;
            }
        }

        APP_Set_Path m_st_Path_Set;

        public APP_Set_Path SET_PATH
        {
            get
            {
                return m_st_Path_Set;
            }
        }

        public Func_Enable_Set Enable_Set
        {
            get
            {
                return m_st_Func_Enable_Set;
            }
        }

        LanguageType m_App_Language_Type = LanguageType.KOREAN;

        public LanguageType APP_LANGUAGE
        {
            get
            {
                return m_App_Language_Type;
            }
            set
            {
                m_App_Language_Type = value;
            }
        }

        public clsAppSetting(Mainframe n_MainFrame)
        {
            m_MainFrame = n_MainFrame;
            m_sFilePath = m_MainFrame.Get_StartPath + "\\App_Setting.xml";

            m_st_G_Set = new Graph_Set_RealTime();
            m_st_G_Set.Init_Val();

            m_st_Path_Set = new APP_Set_Path();
            m_st_Path_Set.Init_Val();

            m_st_Func_Enable_Set = new Func_Enable_Set();
            m_st_Func_Enable_Set.Reset();

            Read_App_Setting();
        }

        private void Read_App_Setting()
        {
            if (!File.Exists(m_sFilePath))   // 해당 설정 파일이 없을 경우
            {
                string n_Define_Path = m_MainFrame.Get_StartPath + "\\Define\\Define_App_Setting.xml";
                File.Copy(n_Define_Path, m_sFilePath);
            }

            if (m_App_Set == null)
            {
                m_App_Set = new DataSet();
            }

            m_App_Set.ReadXml(m_sFilePath);

            //+ Graph Setting
            DataTable n_dt_G_Set = m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].DefaultView.ToTable();

            if (n_dt_G_Set != null && n_dt_G_Set.Rows.Count > 0)
            {
                bool.TryParse(n_dt_G_Set.Rows[0]["Grid_Use"].ToString(), out m_st_G_Set.Grid_Use);

                double.TryParse(n_dt_G_Set.Rows[0]["Volt_Min"].ToString(), out m_st_G_Set.Volt_Min);
                double.TryParse(n_dt_G_Set.Rows[0]["Volt_Max"].ToString(), out m_st_G_Set.Volt_Max);
                int.TryParse(n_dt_G_Set.Rows[0]["Volt_Color_R"].ToString(), out m_st_G_Set.Volt_Color_R);
                int.TryParse(n_dt_G_Set.Rows[0]["Volt_Color_G"].ToString(), out m_st_G_Set.Volt_Color_G);
                int.TryParse(n_dt_G_Set.Rows[0]["Volt_Color_B"].ToString(), out m_st_G_Set.Volt_Color_B);

                if (m_st_G_Set.Volt_Color_R >= 0 && m_st_G_Set.Volt_Color_G >= 0 && m_st_G_Set.Volt_Color_B >= 0)
                {
                    m_st_G_Set.Volt_Color = Color.FromArgb(m_st_G_Set.Volt_Color_R, m_st_G_Set.Volt_Color_G, m_st_G_Set.Volt_Color_B);
                }
                else
                {
                    m_st_G_Set.Volt_Color = Color.Transparent;
                }

                double.TryParse(n_dt_G_Set.Rows[0]["Curr_Min"].ToString(), out m_st_G_Set.Curr_Min);
                double.TryParse(n_dt_G_Set.Rows[0]["Curr_Max"].ToString(), out m_st_G_Set.Curr_Max);
                int.TryParse(n_dt_G_Set.Rows[0]["Curr_Color_R"].ToString(), out m_st_G_Set.Curr_Color_R);
                int.TryParse(n_dt_G_Set.Rows[0]["Curr_Color_G"].ToString(), out m_st_G_Set.Curr_Color_G);
                int.TryParse(n_dt_G_Set.Rows[0]["Curr_Color_B"].ToString(), out m_st_G_Set.Curr_Color_B);

                if (m_st_G_Set.Curr_Color_R >= 0 && m_st_G_Set.Curr_Color_G >= 0 && m_st_G_Set.Curr_Color_B >= 0)
                {
                    m_st_G_Set.Curr_Color = Color.FromArgb(m_st_G_Set.Curr_Color_R, m_st_G_Set.Curr_Color_G, m_st_G_Set.Curr_Color_B);
                }
                else
                {
                    m_st_G_Set.Curr_Color = Color.Transparent;
                }

                double.TryParse(n_dt_G_Set.Rows[0]["Capa_Min"].ToString(), out m_st_G_Set.Capa_Min);
                double.TryParse(n_dt_G_Set.Rows[0]["Capa_Max"].ToString(), out m_st_G_Set.Capa_Max);
                int.TryParse(n_dt_G_Set.Rows[0]["Capa_Color_R"].ToString(), out m_st_G_Set.Capa_Color_R);
                int.TryParse(n_dt_G_Set.Rows[0]["Capa_Color_G"].ToString(), out m_st_G_Set.Capa_Color_G);
                int.TryParse(n_dt_G_Set.Rows[0]["Capa_Color_B"].ToString(), out m_st_G_Set.Capa_Color_B);

                if (m_st_G_Set.Capa_Color_R >= 0 && m_st_G_Set.Capa_Color_G >= 0 && m_st_G_Set.Capa_Color_B >= 0)
                {
                    m_st_G_Set.Capa_Color = Color.FromArgb(m_st_G_Set.Capa_Color_R, m_st_G_Set.Capa_Color_G, m_st_G_Set.Capa_Color_B);
                }
                else
                {
                    m_st_G_Set.Capa_Color = Color.Transparent;
                }
            }
            //-

            //+ App Setting File Path
            DataTable n_dt_F_Set = m_App_Set.Tables[m_dt_Nm_File_Path].DefaultView.ToTable();

            if (n_dt_F_Set != null && n_dt_F_Set.Rows.Count > 0)
            {
                bool.TryParse(n_dt_F_Set.Rows[0]["MDBC_Use"].ToString(), out m_st_Path_Set.MDBC_Use);
                m_st_Path_Set.MDBC_Path = n_dt_F_Set.Rows[0]["MDBC_Path"].ToString();
            }
            //-

            //+ Func_Enable_Set
            DataTable n_dt_E_Set = m_App_Set.Tables[m_dt_Nm_Func_Enable_Set].DefaultView.ToTable();

            if (n_dt_E_Set != null && n_dt_E_Set.Rows.Count > 0)
            {
                if (n_dt_E_Set.Columns.Contains("Enable_Engneer"))
                {
                    bool.TryParse(n_dt_E_Set.Rows[0]["Enable_Engneer"].ToString(), out m_st_Func_Enable_Set.Enable_Engneer);
                }
                else
                {
                    m_st_Func_Enable_Set.Enable_Engneer = false;
                }

                if (n_dt_E_Set.Columns.Contains("Enable_CAN"))
                {
                    bool.TryParse(n_dt_E_Set.Rows[0]["Enable_CAN"].ToString(), out m_st_Func_Enable_Set.Enable_CAN);
                }
                else
                {
                    m_st_Func_Enable_Set.Enable_CAN = false;
                }

                if (n_dt_E_Set.Columns.Contains("Enable_AUX"))
                {
                    bool.TryParse(n_dt_E_Set.Rows[0]["Enable_AUX"].ToString(), out m_st_Func_Enable_Set.Enable_AUX);
                }
                else
                {
                    m_st_Func_Enable_Set.Enable_AUX = false;
                }

                if (n_dt_E_Set.Columns.Contains("Enable_Insulate"))
                {
                    bool.TryParse(n_dt_E_Set.Rows[0]["Enable_Insulate"].ToString(), out m_st_Func_Enable_Set.Enable_Insulate);
                }
                else
                {
                    m_st_Func_Enable_Set.Enable_Insulate = false;
                }

                if (n_dt_E_Set.Columns.Contains("Enable_ACIR"))
                {
                    bool.TryParse(n_dt_E_Set.Rows[0]["Enable_ACIR"].ToString(), out m_st_Func_Enable_Set.Enable_ACIR);
                }
                else
                {
                    m_st_Func_Enable_Set.Enable_ACIR = false;
                }

                if (n_dt_E_Set.Columns.Contains("ACIR_Type"))
                {
                    int n_ACIA_Type = -1;
                    int.TryParse(n_dt_E_Set.Rows[0]["ACIR_Type"].ToString(), out n_ACIA_Type);
                    m_st_Func_Enable_Set.ACIR_Use_Type = (ACIR_Type)n_ACIA_Type;
                }
                else
                {
                    m_st_Func_Enable_Set.ACIR_Use_Type = ACIR_Type.None;
                }

                if (n_dt_E_Set.Columns.Contains("Safety_Volt_Min"))
                {
                    float.TryParse(n_dt_E_Set.Rows[0]["Safety_Volt_Min"].ToString(), out m_st_Func_Enable_Set.Safety_Volt_Min);
                }
                else
                {
                    m_st_Func_Enable_Set.Safety_Volt_Min = -1;
                }

                if (n_dt_E_Set.Columns.Contains("Safety_Volt_Max"))
                {
                    float.TryParse(n_dt_E_Set.Rows[0]["Safety_Volt_Max"].ToString(), out m_st_Func_Enable_Set.Safety_Volt_Max);
                }
                else
                {
                    m_st_Func_Enable_Set.Safety_Volt_Max = -1;
                }

                if (n_dt_E_Set.Columns.Contains("Safety_Curr_Min"))
                {
                    float.TryParse(n_dt_E_Set.Rows[0]["Safety_Curr_Min"].ToString(), out m_st_Func_Enable_Set.Safety_Curr_Min);
                }
                else
                {
                    m_st_Func_Enable_Set.Safety_Curr_Min = -1;
                }

                if (n_dt_E_Set.Columns.Contains("Safety_Curr_Max"))
                {
                    float.TryParse(n_dt_E_Set.Rows[0]["Safety_Curr_Max"].ToString(), out m_st_Func_Enable_Set.Safety_Curr_Max);
                }
                else
                {
                    m_st_Func_Enable_Set.Safety_Curr_Max = -1;
                }

                if (n_dt_E_Set.Columns.Contains("Safety_Capa_Min"))
                {
                    float.TryParse(n_dt_E_Set.Rows[0]["Safety_Capa_Min"].ToString(), out m_st_Func_Enable_Set.Safety_Capa_Min);
                }
                else
                {
                    m_st_Func_Enable_Set.Safety_Capa_Min = -1;
                }

                if (n_dt_E_Set.Columns.Contains("Safety_Capa_Max"))
                {
                    float.TryParse(n_dt_E_Set.Rows[0]["Safety_Capa_Max"].ToString(), out m_st_Func_Enable_Set.Safety_Capa_Max);
                }
                else
                {
                    m_st_Func_Enable_Set.Safety_Capa_Max = -1;
                }

                if (n_dt_E_Set.Columns.Contains("Safety_Temp_Min"))
                {
                    float.TryParse(n_dt_E_Set.Rows[0]["Safety_Temp_Min"].ToString(), out m_st_Func_Enable_Set.Safety_Temp_Min);
                }
                else
                {
                    m_st_Func_Enable_Set.Safety_Temp_Min = -1;
                }

                if (n_dt_E_Set.Columns.Contains("Safety_Temp_Max"))
                {
                    float.TryParse(n_dt_E_Set.Rows[0]["Safety_Temp_Max"].ToString(), out m_st_Func_Enable_Set.Safety_Temp_Max);
                }
                else
                {
                    m_st_Func_Enable_Set.Safety_Temp_Max = -1;
                }
            }
            //-

            //+ App Setting File Path
            DataTable n_dt_L_Set = m_App_Set.Tables[m_dt_Nm_Language].DefaultView.ToTable();

            if (n_dt_L_Set != null && n_dt_L_Set.Rows.Count > 0)
            {
                int n_iLang_Type = 0;
                int.TryParse (n_dt_L_Set.Rows[0]["Language"].ToString(), out n_iLang_Type);
                m_App_Language_Type = (LanguageType)n_iLang_Type;
            }
            //-
        }

        public void Save_App_Setting()
        {
            if (m_App_Set != null)
            {
                //+ 설비 사용 유무 Set
                if (m_App_Set.Tables.Contains(m_dt_Nm_Graph_Set_RealTime))
                {
                    if (m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].Rows.Count > 0)
                    {
                        m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].Rows.Clear();
                        m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].AcceptChanges();
                    }

                    DataRow n_Row = m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].NewRow();

                    n_Row["Grid_Use"]       = m_st_G_Set.Grid_Use.ToString();
                    n_Row["Volt_Min"]       = m_st_G_Set.Volt_Min.ToString();
                    n_Row["Volt_Max"]       = m_st_G_Set.Volt_Max.ToString();
                    n_Row["Volt_Color_R"]   = m_st_G_Set.Volt_Color_R.ToString();
                    n_Row["Volt_Color_G"]   = m_st_G_Set.Volt_Color_G.ToString();
                    n_Row["Volt_Color_B"]   = m_st_G_Set.Volt_Color_B.ToString();

                    n_Row["Curr_Min"]       = m_st_G_Set.Curr_Min.ToString();
                    n_Row["Curr_Max"]       = m_st_G_Set.Curr_Max.ToString();
                    n_Row["Curr_Color_R"]   = m_st_G_Set.Curr_Color_R.ToString();
                    n_Row["Curr_Color_G"]   = m_st_G_Set.Curr_Color_G.ToString();
                    n_Row["Curr_Color_B"]   = m_st_G_Set.Curr_Color_B.ToString();

                    n_Row["Capa_Min"]       = m_st_G_Set.Capa_Min.ToString();
                    n_Row["Capa_Max"]       = m_st_G_Set.Capa_Max.ToString();
                    n_Row["Capa_Color_R"]   = m_st_G_Set.Capa_Color_R.ToString();
                    n_Row["Capa_Color_G"]   = m_st_G_Set.Capa_Color_G.ToString();
                    n_Row["Capa_Color_B"]   = m_st_G_Set.Capa_Color_B.ToString();

                    m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].Rows.Add(n_Row);
                    m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].AcceptChanges();
                }
                //-

                //+ 언어 설정 저장
                if (m_App_Set.Tables.Contains(m_dt_Nm_Language))
                {
                    if (m_App_Set.Tables[m_dt_Nm_Language].Rows.Count > 0)
                    {
                        m_App_Set.Tables[m_dt_Nm_Language].Rows.Clear();
                        m_App_Set.Tables[m_dt_Nm_Language].AcceptChanges();
                    }

                    DataRow n_Row = m_App_Set.Tables[m_dt_Nm_Language].NewRow();

                    n_Row["Language"] = ((int)m_App_Language_Type).ToString();

                    m_App_Set.Tables[m_dt_Nm_Language].Rows.Add(n_Row);
                    m_App_Set.Tables[m_dt_Nm_Language].AcceptChanges();
                }
                //-

                m_App_Set.WriteXml(m_sFilePath);
            }
        }
    }

    public struct Graph_Set_RealTime
    {
		public bool Grid_Use;
		public double Volt_Min;
		public double Volt_Max;
		public int Volt_Color_R;
		public int Volt_Color_G;
		public int Volt_Color_B;
        public Color Volt_Color;
		public double Curr_Min;
		public double Curr_Max;
		public int Curr_Color_R;
		public int Curr_Color_G;
		public int Curr_Color_B;
        public Color Curr_Color;
        public double Capa_Min;
		public double Capa_Max;
		public int Capa_Color_R;
		public int Capa_Color_G;
		public int Capa_Color_B;
        public Color Capa_Color;

        public void Init_Val()
        {
            Grid_Use        = false;
            Volt_Min        = -1;
            Volt_Max        = -1;
            Volt_Color_R    = -1;
            Volt_Color_G    = -1;
            Volt_Color_B    = -1;
            Volt_Color      = Color.Transparent;
            Curr_Min        = -1;
            Curr_Max        = -1;
            Curr_Color_R    = -1;
            Curr_Color_G    = -1;
            Curr_Color_B    = -1;
            Curr_Color      = Color.Transparent;
            Capa_Min        = -1;
            Capa_Max        = -1;
            Capa_Color_R    = -1;
            Capa_Color_G    = -1;
            Capa_Color_B    = -1;
            Capa_Color      = Color.Transparent;
        }
    }

    public struct APP_Set_Path
    {
        public bool MDBC_Use;
        public string MDBC_Path;

        public void Init_Val()
        {
            MDBC_Use    = false;
            MDBC_Path   = string.Empty;
        }
    }

    public enum ACIR_Type
    {
        None    = 0,
        MBT     = 1,
        MXZ     = 2
    }

    /// <summary>
    /// 각 기능 및 메뉴와 관련하여 표시 여부 설정 정의
    /// </summary>
    public struct Func_Enable_Set
    {
        public bool Enable_Engneer;         // System Set, Device Mapping 사용 유무 설정
        public bool Enable_CAN;             // CAN 사용 유무
        public bool Enable_AUX;             // AUX 사용 유무
        public bool Enable_Insulate;        // Insulate 사용 유무
        public bool Enable_ACIR;            // ACIR 사용 유무

        public ACIR_Type ACIR_Use_Type;     // ACIR 사용일 경우 해당 Device Type

        public float Safety_Volt_Min;       // Cycler의 최소 운영 전압 값
        public float Safety_Volt_Max;       // Cycler의 최대 운영 전압 값

        public float Safety_Curr_Min;       // Cycler의 최소 운영 전류 값
        public float Safety_Curr_Max;       // Cycler의 최대 운영 전류 값

        //+ Add by LBG - 230421 : Step 안전 조건 추가
        public float Safety_Capa_Min;       // Cycler의 최소 운영 전압 값
        public float Safety_Capa_Max;       // Cycler의 최대 운영 전압 값

        public float Safety_Temp_Min;       // Cycler의 최소 운영 전압 값
        public float Safety_Temp_Max;       // Cycler의 최대 운영 전압 값
        //-

        public void Reset()
        {
            Enable_CAN      = false;
            Enable_AUX      = false;
            Enable_Insulate = false;
            Enable_ACIR     = false;

            ACIR_Use_Type   = ACIR_Type.None;

            Safety_Volt_Min = -1;
            Safety_Volt_Max = -1;

            Safety_Curr_Min = -1;
            Safety_Curr_Max = -1;

            Safety_Capa_Min = -1;
            Safety_Capa_Max = -1;

            Safety_Temp_Min = -1;
            Safety_Temp_Max = -1;
        }
    }
}