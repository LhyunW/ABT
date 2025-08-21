using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;

namespace ABT
{
    public class clsRecipeData
    {
        Mainframe m_MainFrame;

        const string m_sTable_NM_Basic      = "Basic_Info";
        const string m_sTable_NM_Safety     = "Safety_Info";
        const string m_sTable_NM_Safety_CAN = "CAN_Safety_Info";
        const string m_sTable_NM_Step       = "Step_Info";
        const string m_sTable_NM_CAN        = "CAN_Info";
        const string m_sTable_NM_MDBC       = "MDBC_Info";

        const string m_sTable_NM_AUX_V      = "AUX_Info_Volt";
        const string m_sTable_NM_AUX_T      = "AUX_Info_Temp";

        DataSet m_dsRecipe;

        //+ 기본 정보 : Info_Table
        public string Group_Name;
        public string Scheduler_Name;
        //-

        //+ Safety 정보 : Safety_Table
        public bool     Volt_Use;
        public float    Volt_Min;
        public float    Volt_Max;

        public bool     Curr_Use;
        public float    Curr_Min;
        public float    Curr_Max;

        public bool     Capa_Use;
        public float    Capa_Min;
        public float    Capa_Max;

        public bool     Temp_Use;
        public float    Temp_Min;
        public float    Temp_Max;

        //+ Revision by LBG - 230410 : Chamber & Chiller 안전 조건 추가
        public bool     Chamber_Use;
        public float    Chamber_Min;
        public float    Chamber_Max;

        public bool     Chiller_Use;
        public float    Chiller_Min;
        public float    Chiller_Max;
        //-

        #region Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
        //+ Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
        //public bool     DaqV_Use;
        //public float    DaqV_Min;
        //public float    DaqV_Max;

        //public bool     DaqT_Use;
        //public float    DaqT_Min;
        //public float    DaqT_Max;

        //public bool     BMSs_Use;
        //public float    BMSs_Min;
        //public float    BMSs_Max;

        //public bool     BMSv_Use;
        //public float    BMSv_Min;
        //public float    BMSv_Max;

        //public bool     BMSt_Use;
        //public float    BMSt_Min;
        //public float    BMSt_Max;
        //-
        #endregion

        //+ CAN Safety Info
        public List<CAN_Safety_Info> CAN_SAFETY_INFO_LIST = null; 
        //-

        //+ Step 정보 : Step_Table
        public List<Step_Info> Step_List = null;
        //-

        //+ MDBC 정보 : MDBC_Info
        public Dictionary<int, List<MDBC_Info>> MDBC_List = null;
        //-

        //+ AUX 정보(Voltage) : AUX_Info_Volt
        public Dictionary<int, List<AUX_Volt_Recipe>> AUX_Volt_List = null;
        //-

        //+ AUX 정보(Temp) : AUX_Info_Temp
        public Dictionary<int, List<AUX_Temp_Recipe>> AUX_Temp_List = null;
        //-

        public clsRecipeData(Mainframe n_MainFrame, string n_Recipe_Path)
        {
            m_MainFrame = n_MainFrame;

            m_dsRecipe = new DataSet();
            m_dsRecipe.ReadXml(n_Recipe_Path);

            Recipe_ReadVal();
        }

        private void Recipe_ReadVal()
        {
            //+ Basic Info
            if (m_dsRecipe.Tables[m_sTable_NM_Basic].Rows.Count > 0)
            {
                if (m_dsRecipe.Tables[m_sTable_NM_Basic].Columns.Contains("Group_Name"))
                {
                    Group_Name = m_dsRecipe.Tables[m_sTable_NM_Basic].Rows[0]["Group_Name"].ToString();
                }
                else
                {
                    Group_Name = "";
                }

                if (m_dsRecipe.Tables[m_sTable_NM_Basic].Columns.Contains("Schedule_Name"))
                {
                    Scheduler_Name = m_dsRecipe.Tables[m_sTable_NM_Basic].Rows[0]["Schedule_Name"].ToString();
                }
                else
                {
                    Scheduler_Name = "";
                }
            }
            //-

            //+ Safety Info
            if (m_dsRecipe.Tables[m_sTable_NM_Safety].Rows.Count > 0)
            {
                bool    n_bSafety_ReadVal = false;
                float   n_fSafety_ReadVal = -1;

                //Volt_Use
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Volt_Use"))
                {
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Use"].ToString(), out n_bSafety_ReadVal);
                    Volt_Use = n_bSafety_ReadVal;
                }
                else
                {
                    Volt_Use = false;
                }
                n_bSafety_ReadVal = false;

                //Volt_Min
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Volt_Min"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Min"].ToString(), out n_fSafety_ReadVal);
                    Volt_Min = n_fSafety_ReadVal;
                }
                else
                {
                    Volt_Min = -1;
                }
                n_fSafety_ReadVal = -1;

                //Volt_Max
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Volt_Max"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Max"].ToString(), out n_fSafety_ReadVal);
                    Volt_Max = n_fSafety_ReadVal;
                }
                else
                {
                    Volt_Max = -1;
                }
                n_fSafety_ReadVal = -1;

                //Curr_Use
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Curr_Use"))
                {
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Curr_Use"].ToString(), out n_bSafety_ReadVal);
                    Curr_Use = n_bSafety_ReadVal;
                }
                else
                {
                    Curr_Use = false;
                }
                n_bSafety_ReadVal = false;

                //Curr_Min
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Curr_Min"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Curr_Min"].ToString(), out n_fSafety_ReadVal);
                    Curr_Min = n_fSafety_ReadVal;
                }
                else
                {
                    Curr_Min = -1;
                }
                n_fSafety_ReadVal = -1;

                //Cruu_Max
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Cruu_Max"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Cruu_Max"].ToString(), out n_fSafety_ReadVal);
                    Curr_Max = n_fSafety_ReadVal;
                }
                else
                {
                    Curr_Max = -1;
                }
                n_fSafety_ReadVal = -1;

                //Capa_Use
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Capa_Use"))
                {
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Capa_Use"].ToString(), out n_bSafety_ReadVal);
                    Capa_Use = n_bSafety_ReadVal;
                }
                else
                {
                    Capa_Use = false;
                }
                n_bSafety_ReadVal = false;

                //Capa_Min
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Capa_Min"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Capa_Min"].ToString(), out n_fSafety_ReadVal);
                    Capa_Min = n_fSafety_ReadVal;
                }
                else
                {
                    Capa_Min = -1;
                }
                n_fSafety_ReadVal = -1;

                //Capa_Max
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Capa_Max"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Capa_Max"].ToString(), out n_fSafety_ReadVal);
                    Capa_Max = n_fSafety_ReadVal;
                }
                else
                {
                    Capa_Max = -1;
                }
                n_fSafety_ReadVal = -1;

                //Temp_Use
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Temp_Use"))
                {
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Use"].ToString(), out n_bSafety_ReadVal);
                    Temp_Use = n_bSafety_ReadVal;
                }
                else
                {
                    Temp_Use = false;
                }
                n_bSafety_ReadVal = false;

                //Temp_Min
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Temp_Min"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Min"].ToString(), out n_fSafety_ReadVal);
                    Temp_Min = n_fSafety_ReadVal;
                }
                else
                {
                    Temp_Min = -1;
                }
                n_fSafety_ReadVal = -1;

                //Temp_Max
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Temp_Max"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Max"].ToString(), out n_fSafety_ReadVal);
                    Temp_Max = n_fSafety_ReadVal;
                }
                else
                {
                    Temp_Max = -1;
                }
                n_fSafety_ReadVal = -1;

                //+ Revision by LBG - 230410 : Chamber 안전 조건 추가
                //Chamber_Use
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chamber_Use"))
                {
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chamber_Use"].ToString(), out n_bSafety_ReadVal);
                    Chamber_Use = n_bSafety_ReadVal;
                }
                else
                {
                    Chamber_Use = false;
                }
                n_bSafety_ReadVal = false;

                //Chamber_Min
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chamber_Min"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chamber_Min"].ToString(), out n_fSafety_ReadVal);
                    Chamber_Min = n_fSafety_ReadVal;
                }
                else
                {
                    Chamber_Min = -1;
                }
                n_fSafety_ReadVal = -1;

                //Chamber_Max
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chamber_Max"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chamber_Max"].ToString(), out n_fSafety_ReadVal);
                    Chamber_Max = n_fSafety_ReadVal;
                }
                else
                {
                    Chamber_Max = -1;
                }
                n_fSafety_ReadVal = -1;
                //-

                //+ Revision by LBG - 230410 : Chiller 안전 조건 추가
                //Chiller_Use
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chiller_Use"))
                {
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chiller_Use"].ToString(), out n_bSafety_ReadVal);
                    Chiller_Use = n_bSafety_ReadVal;
                }
                else
                {
                    Chiller_Use = false;
                }
                n_bSafety_ReadVal = false;

                //Chiller_Min
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chiller_Min"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chiller_Min"].ToString(), out n_fSafety_ReadVal);
                    Chiller_Min = n_fSafety_ReadVal;
                }
                else
                {
                    Chiller_Min = -1;
                }
                n_fSafety_ReadVal = -1;

                //Chiller_Max
                if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chiller_Max"))
                {
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chiller_Max"].ToString(), out n_fSafety_ReadVal);
                    Chiller_Max = n_fSafety_ReadVal;
                }
                else
                {
                    Chiller_Max = -1;
                }
                n_fSafety_ReadVal = -1;
                //-

                #region Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
                //+ Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
                ////DaqV_Use
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqV_Use"))
                //{
                //    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Use"].ToString(), out n_bSafety_ReadVal);
                //    DaqV_Use = n_bSafety_ReadVal;
                //}
                //else
                //{
                //    DaqV_Use = false;
                //}
                //n_bSafety_ReadVal = false;

                ////DaqV_Min
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqV_Min"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Min"].ToString(), out n_fSafety_ReadVal);
                //    DaqV_Min = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    DaqV_Min = -1;
                //}
                //n_fSafety_ReadVal = -1;

                ////DaqV_Max
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqV_Max"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Max"].ToString(), out n_fSafety_ReadVal);
                //    DaqV_Max = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    DaqV_Max = -1;
                //}
                //n_fSafety_ReadVal = -1;

                ////DaqT_Use
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqT_Use"))
                //{
                //    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Use"].ToString(), out n_bSafety_ReadVal);
                //    DaqT_Use = n_bSafety_ReadVal;
                //}
                //else
                //{
                //    DaqT_Use = false;
                //}
                //n_bSafety_ReadVal = false;

                ////DaqT_Min
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqT_Min"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Min"].ToString(), out n_fSafety_ReadVal);
                //    DaqT_Min = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    DaqT_Min = -1;
                //}
                //n_fSafety_ReadVal = -1;

                ////DaqT_Max
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqT_Max"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Max"].ToString(), out n_fSafety_ReadVal);
                //    DaqT_Max = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    DaqT_Max = -1;
                //}
                //n_fSafety_ReadVal = -1;

                ////BMSs_Use
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSs_Use"))
                //{
                //    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Use"].ToString(), out n_bSafety_ReadVal);
                //    BMSs_Use = n_bSafety_ReadVal;
                //}
                //else
                //{
                //    BMSs_Use = false;
                //}
                //n_bSafety_ReadVal = false;

                ////BMSs_Min
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSs_Min"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Min"].ToString(), out n_fSafety_ReadVal);
                //    BMSs_Min = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    BMSs_Min = -1;
                //}
                //n_fSafety_ReadVal = -1;

                ////BMSs_Max
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSs_Max"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Max"].ToString(), out n_fSafety_ReadVal);
                //    BMSs_Max = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    BMSs_Max = -1;
                //}
                //n_fSafety_ReadVal = -1;

                ////BMSv_Use
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSv_Use"))
                //{
                //    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Use"].ToString(), out n_bSafety_ReadVal);
                //    BMSv_Use = n_bSafety_ReadVal;
                //}
                //else
                //{
                //    BMSv_Use = false;
                //}
                //n_bSafety_ReadVal = false;

                ////BMSv_Min
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSv_Min"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Min"].ToString(), out n_fSafety_ReadVal);
                //    BMSv_Min = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    BMSv_Min = -1;
                //}
                //n_fSafety_ReadVal = -1;

                ////BMSv_Max
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSv_Max"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Max"].ToString(), out n_fSafety_ReadVal);
                //    BMSv_Max = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    BMSv_Max = -1;
                //}
                //n_fSafety_ReadVal = -1;

                ////BMSt_Use
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSt_Use"))
                //{
                //    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Use"].ToString(), out n_bSafety_ReadVal);
                //    BMSt_Use = n_bSafety_ReadVal;
                //}
                //else
                //{
                //    BMSt_Use = false;
                //}
                //n_bSafety_ReadVal = false;

                ////BMSt_Min
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSt_Min"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Min"].ToString(), out n_fSafety_ReadVal);
                //    BMSt_Min = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    BMSt_Min = -1;
                //}
                //n_fSafety_ReadVal = -1;

                ////BMSt_Max
                //if (m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSt_Max"))
                //{
                //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Max"].ToString(), out n_fSafety_ReadVal);
                //    BMSt_Max = n_fSafety_ReadVal;
                //}
                //else
                //{
                //    BMSt_Max = -1;
                //}
                //n_fSafety_ReadVal = -1;
                //-
                #endregion

                // CAN Safety Info
                if (m_dsRecipe.Tables.Contains(m_sTable_NM_Safety_CAN))
                {
                    if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows.Count > 0)
                    {
                        bool n_bCAN_Safety_ReadVal = false;
                        float n_fCAN_Safety_ReadVal = -1;
                        int n_iCAN_Safety_ReadVal = -1;

                        if (CAN_SAFETY_INFO_LIST == null)
                        {
                            CAN_SAFETY_INFO_LIST = new List<CAN_Safety_Info>();
                        }
                        else
                        {
                            CAN_SAFETY_INFO_LIST.Clear();
                        }

                        for (int i = 0; i < m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows.Count; i++)
                        {
                            CAN_Safety_Info n_Info = new CAN_Safety_Info();
                            n_Info.Reset();

                            // File_Name
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("File_Name"))
                            {
                                n_Info.File_Name = m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["File_Name"].ToString();
                            }
                            else
                            {
                                n_Info.File_Name = "";
                            }

                            // CAN_Use
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("CAN_Use"))
                            {
                                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["CAN_Use"].ToString(), out n_bCAN_Safety_ReadVal);
                                n_Info.CAN_Use = n_bCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Use = false;
                            }
                            n_bCAN_Safety_ReadVal = false;

                            // Signal_Name
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Name"))
                            {
                                n_Info.Signal_Name = m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Name"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_Name = "";
                            }

                            // Signal_Addr
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Addr"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Addr"].ToString(), out n_iCAN_Safety_ReadVal);
                                n_Info.Signal_Addr = n_iCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Addr = -1;
                            }
                            n_iCAN_Safety_ReadVal = -1;

                            // Signal_SBit
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_SBit"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_SBit"].ToString(), out n_iCAN_Safety_ReadVal);
                                n_Info.Signal_SBit = n_iCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_SBit = -1;
                            }
                            n_iCAN_Safety_ReadVal = -1;

                            // Signal_Size
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Size"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Size"].ToString(), out n_iCAN_Safety_ReadVal);
                                n_Info.Signal_Size = n_iCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Size = -1;
                            }
                            n_iCAN_Safety_ReadVal = -1;

                            // Signal_ByteOrder
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_ByteOrder"))
                            {
                                n_Info.Signal_ByteOrder = m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_ByteOrder"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_ByteOrder = "";
                            }

                            // Signal_Type
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Type"))
                            {
                                n_Info.Signal_Type = m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Type"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_Type = "";
                            }

                            // Signal_Factor
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Factor"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Factor"].ToString(), out n_fCAN_Safety_ReadVal);
                                n_Info.Signal_Factor = n_fCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Factor = -1;
                            }
                            n_iCAN_Safety_ReadVal = -1;

                            // Signal_Offset
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Offset"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Offset"].ToString(), out n_iCAN_Safety_ReadVal);
                                n_Info.Signal_Offset = n_iCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Offset = -1;
                            }
                            n_iCAN_Safety_ReadVal = -1;

                            // Signal_Min
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Min"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Min"].ToString(), out n_iCAN_Safety_ReadVal);
                                n_Info.Signal_Min = n_iCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Min = -1;
                            }
                            n_iCAN_Safety_ReadVal = -1;

                            // Signal_Max
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Max"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Max"].ToString(), out n_iCAN_Safety_ReadVal);
                                n_Info.Signal_Max = n_iCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Max = -1;
                            }
                            n_iCAN_Safety_ReadVal = -1;

                            // Signal_Unit
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Unit"))
                            {
                                n_Info.Signal_Unit = m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Unit"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_Unit = "";
                            }

                            // Signal_Comment
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("Signal_Comment"))
                            {
                                n_Info.Signal_Comment = m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["Signal_Comment"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_Comment = "";
                            }

                            //CAN_Safty_Upper
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("CAN_Safty_Upper"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["CAN_Safty_Upper"].ToString(), out n_fCAN_Safety_ReadVal);
                                n_Info.CAN_Safty_Upper = n_fCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Safty_Upper = -1;
                            }
                            n_fCAN_Safety_ReadVal = -1;

                            //CAN_Safty_Lower
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("CAN_Safty_Lower"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["CAN_Safty_Lower"].ToString(), out n_fCAN_Safety_ReadVal);
                                n_Info.CAN_Safty_Lower = n_fCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Safty_Lower = -1;
                            }
                            n_fCAN_Safety_ReadVal = -1;

                            //CAN_Cut_Upper
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("CAN_Cut_Upper"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["CAN_Cut_Upper"].ToString(), out n_fCAN_Safety_ReadVal);
                                n_Info.CAN_Cut_Upper = n_fCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Cut_Upper = -1;
                            }
                            n_fCAN_Safety_ReadVal = -1;

                            //CAN_Cut_Lower
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("CAN_Cut_Lower"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["CAN_Cut_Lower"].ToString(), out n_fCAN_Safety_ReadVal);
                                n_Info.CAN_Cut_Lower = n_fCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Cut_Lower = -1;
                            }
                            n_fCAN_Safety_ReadVal = -1;

                            //CODE_NO
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("CODE_NO"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["CODE_NO"].ToString(), out n_iCAN_Safety_ReadVal);
                                n_Info.CODE_NO = n_iCAN_Safety_ReadVal;
                            }
                            else
                            {
                                n_Info.CODE_NO = -1;
                            }
                            n_iCAN_Safety_ReadVal = -1;

                            //CODE_Name
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("CODE_Name"))
                            {
                                n_Info.CODE_Name = m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["CODE_Name"].ToString();
                            }
                            else
                            {
                                n_Info.CODE_Name = "";
                            }

                            //CODE_Desc
                            if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Columns.Contains("CODE_Desc"))
                            {
                                n_Info.CODE_Desc = m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows[i]["CODE_Desc"].ToString();
                            }
                            else
                            {
                                n_Info.CODE_Desc = "";
                            }

                            CAN_SAFETY_INFO_LIST.Add(n_Info);
                        }
                    }
                }
                else
                {
                    if (CAN_SAFETY_INFO_LIST == null)
                    {
                        CAN_SAFETY_INFO_LIST = new List<CAN_Safety_Info>();
                    }
                    else
                    {
                        CAN_SAFETY_INFO_LIST.Clear();
                    }
                }
            }
            //-

            //+ Step Info
            if (m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Count > 0)
            {
                if(Step_List == null)
                {
                    Step_List = new List<Step_Info>();
                }
                else
                {
                    Step_List.Clear();
                }

                for(int i = 0; i < m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Count; i++)
                {
                    int n_iStep_Val     = -1;
                    float n_fStep_Val   = -1;
                    double n_dStep_Val = -1;
                    bool n_bStep_Val    = false;
                    Step_Info n_StepVal = new Step_Info();
                    n_StepVal.Reset();

                    #region Work Set
                    //Step_No
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_No"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_No"].ToString(), out n_iStep_Val);
                        n_StepVal.Step_No = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_No = -1;
                    }
                    n_iStep_Val = -1;

                    //Step_Type
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Type"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Type"].ToString(), out n_iStep_Val);
                        n_StepVal.Step_Type = (STEP_TYPE)n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Type = STEP_TYPE.NONE;
                    }
                    n_iStep_Val = -1;

                    //Step_Mode
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Mode"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Mode"].ToString(), out n_iStep_Val);
                        n_StepVal.Step_Mode = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Mode = -1;
                    }
                    n_iStep_Val = -1;

                    //Work_CV
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_CV"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_CV"].ToString(), out n_fStep_Val);
                        n_StepVal.Work_CV = n_fStep_Val;  // ghbaik
                    }
                    else
                    {
                        n_StepVal.Work_CV = -1;
                    }
                    n_fStep_Val = -1;

                    //Work_CC
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_CC"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_CC"].ToString(), out n_fStep_Val);
                        n_StepVal.Work_CC = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Work_CC = -1;
                    }
                    n_fStep_Val = -1;

                    //Work_CP
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_CP"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_CP"].ToString(), out n_fStep_Val);
                        n_StepVal.Work_CP = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Work_CP = -1;
                    }
                    n_fStep_Val = -1;

                    //Work_CR
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_CR"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_CR"].ToString(), out n_fStep_Val);
                        n_StepVal.Work_CR = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Work_CR = -1;
                    }
                    n_fStep_Val = -1;

                    //Work_Pattern
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_Pattern"))
                    {
                        n_StepVal.Work_Pattern = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_Pattern"].ToString();
                    }
                    else
                    {
                        n_StepVal.Work_Pattern = "";
                    }
                    #endregion

                    #region BMS & AUX Set
                    //+ Add by LBG - 230425 : CAN 기준값 설정 사용 정의
                    //+ BMS/AUX Use
                    // BMS_V_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.BMS_V_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_V_Use = false;
                    }
                    n_bStep_Val = false;

                    // BMS_P_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.BMS_P_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_P_Use = false;
                    }
                    n_bStep_Val = false;

                    // BMS_C_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.BMS_C_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_C_Use = false;
                    }
                    n_bStep_Val = false;

                    // AUX_V_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_V_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_V_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.AUX_V_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.AUX_V_Use = false;
                    }
                    n_bStep_Val = false;
                    //-

                    #region BMS_V_Value
                    // BMS_V_Name
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Name"))
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Name = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Name"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Name = "";
                    }

                    // BMS_V_Addr
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Addr"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Addr"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Addr = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Addr = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_V_SBit
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_SBit"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_SBit"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_SBit = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_SBit = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_V_Size
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Size"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Size"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Size = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Size = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_V_ByteOrder
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_ByteOrder"))
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_ByteOrder = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_ByteOrder"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_ByteOrder = "";
                    }

                    // BMS_V_Type
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Type"))
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Type = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Type"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Type = "";
                    }

                    // BMS_V_Factor
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Factor"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Factor"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Factor = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Factor = -1;
                    }
                    n_fStep_Val = -1;

                    // BMS_V_Offset
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Offset"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Offset"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Offset = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Offset = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_V_Min
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Min"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Min"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Min = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Min = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_V_Max
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Max"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Max"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Max = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Max = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_V_Unit
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Unit"))
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Unit = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Unit"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Unit = "";
                    }

                    // BMS_V_Comment
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Comment"))
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Comment = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Comment"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Comment = "";
                    }

                    //BMS_V_Safty_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Safty_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Safty_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Safty_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Safty_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_V_Safty_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Safty_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Safty_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Safty_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Safty_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_V_Cut_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Cut_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Cut_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Cut_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Cut_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_V_Cut_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Cut_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_Cut_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_Cut_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_Cut_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_V_CODE_NO
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_CODE_NO"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_CODE_NO"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_V.BMS_CODE_NO = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_CODE_NO = -1;
                    }
                    n_iStep_Val = -1;

                    //BMS_V_CODE_Name
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_CODE_Name"))
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_CODE_Name = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_CODE_Name"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_CODE_Name = "";
                    }

                    //BMS_V_CODE_Desc
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_CODE_Desc"))
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_CODE_Desc = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_V_CODE_Desc"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_V.BMS_CODE_Desc = "";
                    }
                    #endregion

                    #region BMS_P_Value
                    // BMS_P_Name
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Name"))
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Name = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Name"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Name = "";
                    }

                    // BMS_P_Addr
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Addr"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Addr"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Addr = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Addr = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_P_SBit
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_SBit"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_SBit"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_SBit = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_SBit = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_P_Size
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Size"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Size"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Size = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Size = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_P_ByteOrder
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_ByteOrder"))
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_ByteOrder = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_ByteOrder"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_ByteOrder = "";
                    }

                    // BMS_P_Type
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Type"))
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Type = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Type"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Type = "";
                    }

                    // BMS_P_Factor
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Factor"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Factor"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Factor = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Factor = -1;
                    }
                    n_fStep_Val = -1;

                    // BMS_P_Offset
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Offset"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Offset"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Offset = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Offset = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_P_Min
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Min"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Min"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Min = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Min = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_P_Max
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Max"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Max"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Max = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Max = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_P_Unit
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Unit"))
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Unit = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Unit"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Unit = "";
                    }

                    // BMS_P_Comment
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Comment"))
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Comment = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Comment"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Comment = "";
                    }

                    //BMS_P_Safty_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Safty_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Safty_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Safty_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Safty_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_P_Safty_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Safty_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Safty_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Safty_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Safty_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_P_Cut_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Cut_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Cut_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Cut_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Cut_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_P_Cut_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Cut_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_Cut_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_Cut_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_Cut_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_P_CODE_NO
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_CODE_NO"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_CODE_NO"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_P.BMS_CODE_NO = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_CODE_NO = -1;
                    }
                    n_iStep_Val = -1;

                    //BMS_P_CODE_Name
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_CODE_Name"))
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_CODE_Name = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_CODE_Name"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_CODE_Name = "";
                    }

                    //BMS_P_CODE_Desc
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_CODE_Desc"))
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_CODE_Desc = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_P_CODE_Desc"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_P.BMS_CODE_Desc = "";
                    }
                    #endregion

                    #region BMS_C_Value
                    // BMS_C_Name
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Name"))
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Name = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Name"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Name = "";
                    }

                    // BMS_C_Addr
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Addr"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Addr"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Addr = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Addr = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_C_SBit
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_SBit"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_SBit"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_SBit = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_SBit = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_C_Size
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Size"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Size"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Size = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Size = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_C_ByteOrder
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_ByteOrder"))
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_ByteOrder = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_ByteOrder"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_ByteOrder = "";
                    }

                    // BMS_C_Type
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Type"))
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Type = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Type"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Type = "";
                    }

                    // BMS_C_Factor
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Factor"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Factor"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Factor = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Factor = -1;
                    }
                    n_fStep_Val = -1;

                    // BMS_C_Offset
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Offset"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Offset"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Offset = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Offset = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_C_Min
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Min"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Min"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Min = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Min = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_C_Max
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Max"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Max"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Max = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Max = -1;
                    }
                    n_iStep_Val = -1;

                    // BMS_C_Unit
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Unit"))
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Unit = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Unit"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Unit = "";
                    }

                    // BMS_C_Comment
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Comment"))
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Comment = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Comment"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Comment = "";
                    }

                    //BMS_C_Safty_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Safty_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Safty_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Safty_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Safty_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_C_Safty_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Safty_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Safty_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Safty_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Safty_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_C_Cut_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Cut_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Cut_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Cut_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Cut_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_C_Cut_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Cut_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_Cut_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_Cut_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_Cut_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //BMS_C_CODE_NO
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_CODE_NO"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_CODE_NO"].ToString(), out n_iStep_Val);
                        n_StepVal.BMS_Work_Info_C.BMS_CODE_NO = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_CODE_NO = -1;
                    }
                    n_iStep_Val = -1;

                    //BMS_C_CODE_Name
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_CODE_Name"))
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_CODE_Name = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_CODE_Name"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_CODE_Name = "";
                    }

                    //BMS_C_CODE_Desc
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_CODE_Desc"))
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_CODE_Desc = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["BMS_C_CODE_Desc"].ToString();
                    }
                    else
                    {
                        n_StepVal.BMS_Work_Info_C.BMS_CODE_Desc = "";
                    }
                    #endregion

                    #region AUX Value
                    // AUX_Index
                    if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_Index"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_Index"].ToString(), out n_iStep_Val);
                        n_StepVal.AUX_Work_Info_V.AUX_Idx = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.AUX_Work_Info_V.AUX_Idx = -1;
                    }
                    n_iStep_Val = -1;

                    // AUX_Name
                    if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_Name"))
                    {
                        n_StepVal.AUX_Work_Info_V.AUX_Name = m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_Name"].ToString();
                    }
                    else
                    {
                        n_StepVal.AUX_Work_Info_V.AUX_Name = "";
                    }

                    // AUX_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.AUX_Work_Info_V.AUX_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.AUX_Work_Info_V.AUX_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    // AUX_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.AUX_Work_Info_V.AUX_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.AUX_Work_Info_V.AUX_Lower = -1;
                    }
                    n_fStep_Val = -1;
                    #endregion
                    #endregion

                    #region ACIA
                    //+ [Revision By LBG] 22.05.02 : ACIA의 MBT와 MxZ로 분리
                    //ACIA Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("ACIA_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["ACIA_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.ACIA_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.ACIA_Use = false;
                    }
                    n_bStep_Val = false;

                    //ACIA Type
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("ACIA_Type"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["ACIA_Type"].ToString(), out n_iStep_Val);
                        n_StepVal.ACIA_Type = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.ACIA_Type = -1;
                    }
                    n_iStep_Val = -1;

                    //+ MBT
                    //MBT_Start_Signal
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_Start_Signal"))
                    {
                        double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_Start_Signal"].ToString(), out n_dStep_Val);
                        n_StepVal.MBT_Start_Signal = n_dStep_Val;
                    }
                    else
                    {
                        n_StepVal.MBT_Start_Signal = -1;
                    }
                    n_dStep_Val = -1;

                    //MBT_End_Signal
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_End_Signal"))
                    {
                        double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_End_Signal"].ToString(), out n_dStep_Val);
                        n_StepVal.MBT_End_Signal = n_dStep_Val;
                    }
                    else
                    {
                        n_StepVal.MBT_End_Signal = -1;
                    }
                    n_dStep_Val = -1;

                    //MBT_I_Range
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_I_Range"))
                    {
                        double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_I_Range"].ToString(), out n_dStep_Val);
                        n_StepVal.MBT_I_Range = n_dStep_Val;
                    }
                    else
                    {
                        n_StepVal.MBT_I_Range = -1;
                    }
                    n_dStep_Val = -1;

                    //MBT_Density
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_Density"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_Density"].ToString(), out n_iStep_Val);
                        n_StepVal.MBT_Density = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.MBT_Density = -1;
                    }
                    n_iStep_Val = -1;

                    //MBT_Delay
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_Delay"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_Delay"].ToString(), out n_iStep_Val);
                        n_StepVal.MBT_Delay = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.MBT_Delay = -1;
                    }
                    n_iStep_Val = -1;
                    //-

                    //MBT_Skip_Cycle
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_Skip_Cycle"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_Skip_Cycle"].ToString(), out n_iStep_Val);
                        n_StepVal.MBT_Skip_Cycle = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.MBT_Skip_Cycle = -1;
                    }
                    n_iStep_Val = -1;

                    //+ MxZ
                    //MxZ_Start_Delay
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Start_Delay"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Start_Delay"].ToString(), out n_iStep_Val);
                        n_StepVal.MxZ_Start_Delay = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.MxZ_Start_Delay = -1;
                    }
                    n_iStep_Val = -1;

                    //MxZ_Current
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Current"))
                    {
                        double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Current"].ToString(), out n_dStep_Val);
                        n_StepVal.MxZ_Current = n_dStep_Val;
                    }
                    else
                    {
                        n_StepVal.MxZ_Current = -1;
                    }
                    n_dStep_Val = -1;

                    //MxZ_Density
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Density"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Density"].ToString(), out n_iStep_Val);
                        n_StepVal.MxZ_Density = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.MxZ_Density = -1;
                    }
                    n_iStep_Val = -1;

                    //MxZ_Delay
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Delay"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Delay"].ToString(), out n_iStep_Val);
                        n_StepVal.MxZ_Delay = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.MxZ_Delay = -1;
                    }
                    n_iStep_Val = -1;

                    //MxZ_Range_Signal
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Range_Signal"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Range_Signal"].ToString(), out n_iStep_Val);
                        n_StepVal.MxZ_Range_Signal = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.MxZ_Range_Signal = -1;
                    }
                    n_iStep_Val = -1;

                    //MxZ_Single_Signal
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Single_Signal"))
                    {
                        double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Single_Signal"].ToString(), out n_dStep_Val);
                        n_StepVal.MxZ_Single_Signal = n_dStep_Val;
                    }
                    else
                    {
                        n_StepVal.MxZ_Single_Signal = -1;
                    }
                    n_dStep_Val = -1;
                    //-
                    //-
                    #endregion

                    #region Cut-Off
                    //Cut_Volt_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Volt_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Volt_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Cut_Volt_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Volt_Use = false;
                    }
                    n_bStep_Val = false;

                    //Cut_Volt_Upper
                    //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
                    //float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Volt_Upper"].ToString(), out n_fStep_Val);
                    //n_StepVal.Cut_Volt = n_fStep_Val;
                    //n_fStep_Val = -1;
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Volt_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Volt_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.Cut_Volt_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Volt_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //Cut_Volt_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Volt_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Volt_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.Cut_Volt_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Volt_Lower = -1;
                    }
                    n_fStep_Val = -1;
                    //-

                    //Cut_Curr_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Curr_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Curr_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Cut_Curr_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Curr_Use = false;
                    }
                    n_bStep_Val = false;

                    //Cut_Curr
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Curr"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Curr"].ToString(), out n_fStep_Val);
                        n_StepVal.Cut_Curr = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Curr = -1;
                    }
                    n_fStep_Val = -1;

                    //Cut_Time_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Time_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Time_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Cut_Time_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Time_Use = false;
                    }
                    n_bStep_Val = false;

                    //Cut_Time_Hour
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Time_Hour"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Time_Hour"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_Time_Hour = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Time_Hour = 0;
                    }
                    n_iStep_Val = -1;

                    //Cut_Time_Min
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Time_Min"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Time_Min"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_Time_Min = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Time_Min = 0;
                    }
                    n_iStep_Val = -1;

                    //Cut_Time_Sec
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Time_Sec"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Time_Sec"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_Time_Sec = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Time_Sec = 0;
                    }
                    n_iStep_Val = -1;

                    //Cut_Time
                    n_StepVal.Cut_Time = (n_StepVal.Cut_Time_Hour * 3600) + (n_StepVal.Cut_Time_Min * 60) + n_StepVal.Cut_Time_Sec;

                    //Cut_Capacity_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Capacity_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Capacity_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Cut_Capacity_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Capacity_Use = false;
                    }
                    n_bStep_Val = false;

                    //Cut_Capacity_Type
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Capacity_Type"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Capacity_Type"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_Capacity_Type = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Capacity_Type = -1;
                    }
                    n_iStep_Val = -1;

                    //Cut_Capacity
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Capacity"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Capacity"].ToString(), out n_fStep_Val);
                        n_StepVal.Cut_Capacity = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Capacity = -1;
                    }
                    n_iStep_Val = -1;

                    //Cut_SOC_DOD_Type
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_SOC_DOD_Type"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_SOC_DOD_Type"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_SOC_DOD_Type = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_SOC_DOD_Type = -1;
                    }
                    n_iStep_Val = -1;

                    //Cut_SOC_DOD_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_SOC_DOD_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_SOC_DOD_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Cut_SOC_DOD_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_SOC_DOD_Use = false;
                    }
                    n_bStep_Val = false;

                    //Cut_No_SOC_DOD
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_No_SOC_DOD"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_No_SOC_DOD"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_No_SOC_DOD = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_No_SOC_DOD = -1;
                    }
                    n_iStep_Val = -1;

                    //Cut_Per_SOC_DOD
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_No"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Per_SOC_DOD"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_Per_SOC_DOD = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Per_SOC_DOD = -1;
                    }
                    n_iStep_Val = -1;

                    //+ Revision by LBG - 23.02.16 : Cut-Off 조건 추가
                    //Cut_Watt_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Watt_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Watt_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Cut_Watt_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Watt_Use = false;
                    }
                    n_bStep_Val = false;

                    //Cut_Watt
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Watt"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Watt"].ToString(), out n_fStep_Val);
                        n_StepVal.Cut_Watt = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Watt = -1;
                    }
                    n_fStep_Val = -1;

                    //Cut_Power_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Power_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Power_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Cut_Power_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Power_Use = false;
                    }
                    n_bStep_Val = false;

                    //Cut_Power
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Power"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Power"].ToString(), out n_fStep_Val);
                        n_StepVal.Cut_Power = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_Power = -1;
                    }
                    n_fStep_Val = -1;

                    //Cut_CV_Time_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_CV_Time_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_CV_Time_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Cut_CV_Time_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_CV_Time_Use = false;
                    }
                    n_bStep_Val = false;

                    //Cut_CV_Time_Hour
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_CV_Time_Hour"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_CV_Time_Hour"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_CV_Time_Hour = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_CV_Time_Hour = 0;
                    }
                    n_iStep_Val = -1;

                    //Cut_CV_Time_Min
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_CV_Time_Min"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_CV_Time_Min"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_CV_Time_Min = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_CV_Time_Min = 0;
                    }
                    n_iStep_Val = -1;

                    //Cut_CV_Time_Sec
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_CV_Time_Sec"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_CV_Time_Sec"].ToString(), out n_iStep_Val);
                        n_StepVal.Cut_CV_Time_Sec = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cut_CV_Time_Sec = 0;
                    }
                    n_iStep_Val = -1;

                    //Cut_CV_Time
                    n_StepVal.Cut_CV_Time = (n_StepVal.Cut_CV_Time_Hour * 3600) + (n_StepVal.Cut_CV_Time_Min * 60) + n_StepVal.Cut_CV_Time_Sec;
                    //-
                    #endregion

                    #region Chamber & Chiller
                    //+ Revision by LBG - 230410 : Chamber 설정 조건 추가
                    //Chamber_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chamber_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chamber_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Chamber_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Chamber_Use = false;
                    }
                    n_bStep_Val = false;

                    //Chamber_Target_Temp
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chamber_Target_Temp"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chamber_Target_Temp"].ToString(), out n_fStep_Val);
                        n_StepVal.Chamber_Target_Temp = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Chamber_Target_Temp = -1;
                    }
                    n_fStep_Val = -1;

                    ////Chamber_Target_Time
                    //if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chamber_Target_Time"))
                    //{
                    //    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chamber_Target_Time"].ToString(), out n_iStep_Val);
                    //    n_StepVal.Chamber_Target_Time = n_iStep_Val;
                    //}
                    //else
                    //{
                    //    n_StepVal.Chamber_Target_Time = 0;
                    //}
                    //n_iStep_Val = -1;

                    //Chamber_Maintain_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chamber_Maintain_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chamber_Maintain_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Chamber_Maintain_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Chamber_Maintain_Use = false;
                    }
                    n_bStep_Val = false;
                    //-

                    //+ Revision by LBG - 230410 : Chiller 설정 조건 추가
                    //Chiller_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chiller_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Chiller_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Chiller_Use = false;
                    }
                    n_bStep_Val = false;

                    //Chiller_Target_Temp
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Target_Temp"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chiller_Target_Temp"].ToString(), out n_fStep_Val);
                        n_StepVal.Chiller_Target_Temp = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Chiller_Target_Temp = -1;
                    }
                    n_fStep_Val = -1;

                    //Chiller_Target_LPM
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Target_LPM"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chiller_Target_LPM"].ToString(), out n_fStep_Val);
                        n_StepVal.Chiller_Target_LPM = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Chiller_Target_LPM = -1;
                    }
                    n_fStep_Val = -1;

                    ////Chiller_Target_Time
                    //if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Target_Time"))
                    //{
                    //    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chiller_Target_Time"].ToString(), out n_iStep_Val);
                    //    n_StepVal.Chiller_Target_Time = n_iStep_Val;
                    //}
                    //else
                    //{
                    //    n_StepVal.Chiller_Target_Time = 0;
                    //}
                    //n_iStep_Val = -1;

                    //Chiller_Maintain_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Maintain_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chiller_Maintain_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Chiller_Maintain_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Chiller_Maintain_Use = false;
                    }
                    n_bStep_Val = false;

                    ////Chiller_Maintain_Temp
                    //if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Maintain_Temp"))
                    //{
                    //    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Chiller_Maintain_Temp"].ToString(), out n_fStep_Val);
                    //    n_StepVal.Chiller_Maintain_Temp = n_fStep_Val;
                    //}
                    //else
                    //{
                    //    n_StepVal.Chiller_Maintain_Temp = -1;
                    //}
                    //n_fStep_Val = -1;
                    //-
                    #endregion

                    #region Logging Set
                    //Cycle_Cnt
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cycle_Cnt"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cycle_Cnt"].ToString(), out n_iStep_Val);
                        n_StepVal.Cycle_Cnt = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Cycle_Cnt = -1;
                    }
                    n_iStep_Val = -1;

                    //Logging_Time_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Logging_Time_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Logging_Time_Use = false;
                    }
                    n_bStep_Val = false;

                    //Logging_Time
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time"].ToString(), out n_iStep_Val);
                        n_StepVal.Logging_Time = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Logging_Time = 0;
                    }
                    n_iStep_Val = -1;

                    //Logging_Time_Volt_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Volt_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Volt_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Logging_Time_Volt_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Logging_Time_Volt_Use = false;
                    }
                    n_bStep_Val = false;

                    //Logging_Time_Volt
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Volt"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Volt"].ToString(), out n_iStep_Val);
                        n_StepVal.Logging_Time_Volt = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Logging_Time_Volt = 0;
                    }
                    n_iStep_Val = -1;

                    //Logging_Time_Curr_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Curr_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Curr_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Logging_Time_Curr_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Logging_Time_Curr_Use = false;
                    }
                    n_bStep_Val = false;

                    //Logging_Time_Curr
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Curr"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Curr"].ToString(), out n_iStep_Val);
                        n_StepVal.Logging_Time_Curr = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Logging_Time_Curr = 0;
                    }
                    n_iStep_Val = -1;

                    //Logging_Time_Temp_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Temp_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Temp_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Logging_Time_Temp_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Logging_Time_Temp_Use = false;
                    }
                    n_bStep_Val = false;

                    //Logging_Time_Temp
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Temp"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Temp"].ToString(), out n_iStep_Val);
                        n_StepVal.Logging_Time_Temp = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Logging_Time_Temp = 0;
                    }
                    n_iStep_Val = -1;
                    #endregion

                    #region Step Safety
                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    //Step_Safety_Volt_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Volt_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Volt_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Step_Safety_Volt_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Volt_Use = false;
                    }
                    n_bStep_Val = false;

                    //Step_Safety_Volt_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Volt_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Volt_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.Step_Safety_Volt_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Volt_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //Step_Safety_Volt_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Volt_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Volt_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.Step_Safety_Volt_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Volt_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //Step_Safety_Curr_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Curr_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Curr_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Step_Safety_Curr_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Curr_Use = false;
                    }
                    n_bStep_Val = false;

                    //Step_Safety_Curr_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Curr_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Curr_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.Step_Safety_Curr_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Curr_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //Step_Safety_Curr_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Curr_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Curr_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.Step_Safety_Curr_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Curr_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //Step_Safety_Capa_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Capa_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Capa_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Step_Safety_Capa_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Capa_Use = false;
                    }
                    n_bStep_Val = false;

                    //Step_Safety_Capa_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Capa_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Capa_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.Step_Safety_Capa_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Capa_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //Step_Safety_Capa_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Capa_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Capa_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.Step_Safety_Capa_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Capa_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    //Step_Safety_Temp_Use
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Temp_Use"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Temp_Use"].ToString(), out n_bStep_Val);
                        n_StepVal.Step_Safety_Temp_Use = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Temp_Use = false;
                    }
                    n_bStep_Val = false;

                    //Step_Safety_Temp_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Temp_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Temp_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.Step_Safety_Temp_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Temp_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    //Step_Safety_Temp_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Temp_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Safety_Temp_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.Step_Safety_Temp_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.Step_Safety_Temp_Upper = -1;
                    }
                    n_fStep_Val = -1;
                    //-
                    #endregion

                    #region Move Step Set
                    //+ Move Step 추가
                    // Move Step Voltage
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move_Step_Volt"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Volt"].ToString(), out n_iStep_Val);
                        n_StepVal.Move_Step_Volt = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Move_Step_Volt = -1;
                    }
                    n_iStep_Val = -1;

                    // Move Step Current
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move_Step_Curr"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Curr"].ToString(), out n_iStep_Val);
                        n_StepVal.Move_Step_Curr = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Move_Step_Curr = -1;
                    }
                    n_iStep_Val = -1;

                    // Move Step Time
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move_Step_Time"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Time"].ToString(), out n_iStep_Val);
                        n_StepVal.Move_Step_Time = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Move_Step_Time = -1;
                    }
                    n_iStep_Val = -1;

                    // Move Step Capacity
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move_Step_Capa"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Capa"].ToString(), out n_iStep_Val);
                        n_StepVal.Move_Step_Capa = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Move_Step_Capa = -1;
                    }
                    n_iStep_Val = -1;

                    // Move Step SOC_DOD
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move_Step_SOC_DOD"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_SOC_DOD"].ToString(), out n_iStep_Val);
                        n_StepVal.Move_Step_SOC_DOD = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Move_Step_SOC_DOD = -1;
                    }
                    n_iStep_Val = -1;

                    //+ Add by LBG - 23.02.16 : 종료 조건 추가로 인한 Next Step 정보 추가
                    //Move_Step_Watt
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move_Step_Watt"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Watt"].ToString(), out n_iStep_Val);
                        n_StepVal.Move_Step_Watt = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Move_Step_Watt = -1;
                    }
                    n_iStep_Val = -1;

                    //Move_Step_Power
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move_Step_Power"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Power"].ToString(), out n_iStep_Val);
                        n_StepVal.Move_Step_Power = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Move_Step_Power = -1;
                    }
                    n_iStep_Val = -1;

                    //Move_Step_CV_Time
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move_Step_CV_Time"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_CV_Time"].ToString(), out n_iStep_Val);
                        n_StepVal.Move_Step_CV_Time = n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.Move_Step_CV_Time = -1;
                    }
                    n_iStep_Val = -1;
                    //-
                    //-
                    #endregion

                    #region Cell Balancing Set
                    //+ Cell Balancing 정보 추가
                    // AUX_Balancing_Volt_Lower
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Volt_Lower"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_Balancing_Volt_Lower"].ToString(), out n_fStep_Val);
                        n_StepVal.AUX_Balancing_Volt_Lower = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.AUX_Balancing_Volt_Lower = -1;
                    }
                    n_fStep_Val = -1;

                    // AUX_Balancing_Volt_Upper
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Volt_Upper"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_Balancing_Volt_Upper"].ToString(), out n_fStep_Val);
                        n_StepVal.AUX_Balancing_Volt_Upper = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.AUX_Balancing_Volt_Upper = -1;
                    }
                    n_fStep_Val = -1;

                    // AUX_Balancing_Volt_Dev_Start
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Volt_Dev_Start"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_Balancing_Volt_Dev_Start"].ToString(), out n_fStep_Val);
                        n_StepVal.AUX_Balancing_Volt_Dev_Start = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.AUX_Balancing_Volt_Dev_Start = -1;
                    }
                    n_fStep_Val = -1;

                    // AUX_Balancing_Volt_Dev_End
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Volt_Dev_End"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_Balancing_Volt_Dev_End"].ToString(), out n_fStep_Val);
                        n_StepVal.AUX_Balancing_Volt_Dev_End = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.AUX_Balancing_Volt_Dev_End = -1;
                    }
                    n_fStep_Val = -1;

                    // AUX_Balancing_Resistance
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Resistance"))
                    {
                        int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_Balancing_Resistance"].ToString(), out n_iStep_Val);
                        n_StepVal.AUX_Balancing_Volt_R_Type = (BALANCING_RESISTER_TYPE)n_iStep_Val;
                    }
                    else
                    {
                        n_StepVal.AUX_Balancing_Volt_R_Type = 0;
                    }
                    n_iStep_Val = -1;
                    #endregion

                    try
                    {
                        //+ CAN Use Set
                        if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_USE"))
                        {
                            bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["CAN_USE"].ToString(), out n_bStep_Val);
                            n_StepVal.CAN_USE = n_bStep_Val;
                        }
                        else
                        {
                            n_StepVal.CAN_USE = false;
                        }
                        n_bStep_Val = false;

                        if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_File"))
                        {
                            n_StepVal.CAN_File = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["CAN_File"].ToString();
                        }
                        else
                        {
                            n_StepVal.CAN_File = "";
                        }

                        if (n_StepVal.CAN_USE)
                        {
                            string n_sCAN_Idx = "";

                            if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_INDEX"))
                            {
                                n_sCAN_Idx = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["CAN_INDEX"].ToString();
                            }
                            else
                            {
                                n_sCAN_Idx = "";
                            }

                            string[] n_sParseVal = n_sCAN_Idx.Split(',');

                            for (int k = 0; k < n_sParseVal.Length; k++)
                            {
                                int n_iCAN_Idx = -1;
                                int.TryParse(n_sParseVal[k], out n_iCAN_Idx);
                                n_StepVal.CAN_INDEX.Add(n_iCAN_Idx);
                            }
                        }
                        //-
                    }
                    catch { }

                    // CAN_POWER_USE
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_POWER_USE"))
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["CAN_POWER_USE"].ToString(), out n_bStep_Val);
                        n_StepVal.CAN_POWER_USE = n_bStep_Val;
                    }
                    else
                    {
                        n_StepVal.CAN_POWER_USE = false;
                    }
                    n_bStep_Val = false;

                    // CAN_POWER_VOLT
                    if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_POWER_VOLT"))
                    {
                        float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["CAN_POWER_VOLT"].ToString(), out n_fStep_Val);
                        n_StepVal.CAN_POWER_VOLT = n_fStep_Val;
                    }
                    else
                    {
                        n_StepVal.CAN_POWER_VOLT = 0;
                    }
                    n_fStep_Val = -1;

                    //+ AUX Use Set
                    try
                    {
                        if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_USE"))
                        {
                            bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_USE"].ToString(), out n_bStep_Val);
                            n_StepVal.AUX_USE = n_bStep_Val;
                        }
                        else
                        {
                            n_StepVal.AUX_USE = false; ;
                        }
                        n_bStep_Val = false;

                        if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_File"))
                        {
                            n_StepVal.AUX_File = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_File"].ToString();
                        }
                        else
                        {
                            n_StepVal.AUX_File = "";
                        }

                        if (n_StepVal.AUX_USE)
                        {
                            string n_sAUX_V_Idx = "";
                            string n_sAUX_T_Idx = "";

                            if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_V_INDEX"))
                            {
                                n_sAUX_V_Idx = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_V_INDEX"].ToString();
                            }
                            else
                            {
                                n_sAUX_V_Idx = "";
                            }

                            if (m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_T_INDEX"))
                            {
                                n_sAUX_T_Idx = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_T_INDEX"].ToString();
                            }
                            else
                            {
                                n_sAUX_T_Idx = "";
                            }

                            string[] n_sParseVal_V = n_sAUX_V_Idx.Split(',');
                            string[] n_sParseVal_T = n_sAUX_T_Idx.Split(',');

                            for (int k = 0; k < n_sParseVal_V.Length; k++)
                            {
                                int n_iAUX_Idx = -1;
                                int.TryParse(n_sParseVal_V[k], out n_iAUX_Idx);
                                n_StepVal.AUX_V_INDEX.Add(n_iAUX_Idx);
                            }

                            for (int k = 0; k < n_sParseVal_T.Length; k++)
                            {
                                int n_iAUX_Idx = -1;
                                int.TryParse(n_sParseVal_T[k], out n_iAUX_Idx);
                                n_StepVal.AUX_T_INDEX.Add(n_iAUX_Idx);
                            }
                        }
                    }
                    catch { }
                    //-

                    Step_List.Add(n_StepVal);
                }
            }
            //-

            //+ MDBC Info
            try
            {
                if (m_dsRecipe.Tables.Contains(m_sTable_NM_MDBC))
                {
                    if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Count > 0)
                    {
                        bool n_bMDBC_ReadVal = false;
                        float n_fMDBC_ReadVal = -1;
                        int n_iMDBC_ReadVal = -1;

                        if (MDBC_List == null)
                        {
                            MDBC_List = new Dictionary<int, List<MDBC_Info>>();
                        }
                        else
                        {
                            MDBC_List.Clear();
                        }

                        for (int i = 0; i < m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Count; i++)
                        {
                            MDBC_Info n_Info = new MDBC_Info();
                            n_Info.Reset();

                            // File_Name
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("File_Name"))
                            {
                                n_Info.File_Name = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["File_Name"].ToString();
                            }
                            else
                            {
                                n_Info.File_Name = "";
                            }

                            // Step_Index
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Step_Index"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Step_Index"].ToString(), out n_iMDBC_ReadVal);
                                n_Info.Step_Index = n_iMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.Step_Index = -1;
                            }
                            n_iMDBC_ReadVal = -1;

                            // CAN_Use
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CAN_Use"))
                            {
                                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Use"].ToString(), out n_bMDBC_ReadVal);
                                n_Info.CAN_Use = n_bMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Use = false;
                            }
                            n_bMDBC_ReadVal = false;

                            // Signal_Name
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Name"))
                            {
                                n_Info.Signal_Name = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Name"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_Name = "";
                            }

                            // Signal_Addr
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Addr"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Addr"].ToString(), out n_iMDBC_ReadVal);
                                n_Info.Signal_Addr = n_iMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Addr = -1;
                            }
                            n_iMDBC_ReadVal = -1;

                            // Signal_SBit
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_SBit"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_SBit"].ToString(), out n_iMDBC_ReadVal);
                                n_Info.Signal_SBit = n_iMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_SBit = -1;
                            }
                            n_iMDBC_ReadVal = -1;

                            // Signal_Size
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Size"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Size"].ToString(), out n_iMDBC_ReadVal);
                                n_Info.Signal_Size = n_iMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Size = -1;
                            }
                            n_iMDBC_ReadVal = -1;

                            // Signal_ByteOrder
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_ByteOrder"))
                            {
                                n_Info.Signal_ByteOrder = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_ByteOrder"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_ByteOrder = "";
                            }

                            // Signal_Type
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Type"))
                            {
                                n_Info.Signal_Type = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Type"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_Type = "";
                            }

                            // Signal_Factor
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Factor"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Factor"].ToString(), out n_iMDBC_ReadVal);
                                n_Info.Signal_Factor = n_iMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Factor = -1;
                            }
                            n_iMDBC_ReadVal = -1;

                            // Signal_Offset
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Offset"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Offset"].ToString(), out n_iMDBC_ReadVal);
                                n_Info.Signal_Offset = n_iMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Offset = -1;
                            }
                            n_iMDBC_ReadVal = -1;

                            // Signal_Min
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Min"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Min"].ToString(), out n_iMDBC_ReadVal);
                                n_Info.Signal_Min = n_iMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Min = -1;
                            }
                            n_iMDBC_ReadVal = -1;

                            // Signal_Max
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Max"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Max"].ToString(), out n_iMDBC_ReadVal);
                                n_Info.Signal_Max = n_iMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.Signal_Max = -1;
                            }
                            n_iMDBC_ReadVal = -1;

                            // Signal_Unit
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Unit"))
                            {
                                n_Info.Signal_Unit = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Unit"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_Unit = "";
                            }

                            // Signal_Comment
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Comment"))
                            {
                                n_Info.Signal_Comment = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Comment"].ToString();
                            }
                            else
                            {
                                n_Info.Signal_Comment = "";
                            }

                            //CAN_Safty_Upper
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CAN_Safty_Upper"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Safty_Upper"].ToString(), out n_fMDBC_ReadVal);
                                n_Info.CAN_Safty_Upper = n_fMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Safty_Upper = -1;
                            }
                            n_fMDBC_ReadVal = -1;

                            //CAN_Safty_Lower
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CAN_Safty_Lower"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Safty_Lower"].ToString(), out n_fMDBC_ReadVal);
                                n_Info.CAN_Safty_Lower = n_fMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Safty_Lower = -1;
                            }
                            n_fMDBC_ReadVal = -1;

                            //CAN_Cut_Upper
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CAN_Cut_Upper"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Cut_Upper"].ToString(), out n_fMDBC_ReadVal);
                                n_Info.CAN_Cut_Upper = n_fMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Cut_Upper = -1;
                            }
                            n_fMDBC_ReadVal = -1;

                            //CAN_Cut_Lower
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CAN_Cut_Lower"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Cut_Lower"].ToString(), out n_fMDBC_ReadVal);
                                n_Info.CAN_Cut_Lower = n_fMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.CAN_Cut_Lower = -1;
                            }
                            n_fMDBC_ReadVal = -1;

                            //CODE_NO
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CODE_NO"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CODE_NO"].ToString(), out n_iMDBC_ReadVal);
                                n_Info.CODE_NO = n_iMDBC_ReadVal;
                            }
                            else
                            {
                                n_Info.CODE_NO = -1;
                            }
                            n_iMDBC_ReadVal = -1;

                            //CODE_Name
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CODE_Name"))
                            {
                                n_Info.CODE_Name = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CODE_Name"].ToString();
                            }
                            else
                            {
                                n_Info.CODE_Name = "";
                            }

                            //CODE_Desc
                            if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CODE_Desc"))
                            {
                                n_Info.CODE_Desc = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CODE_Desc"].ToString();
                            }
                            else
                            {
                                n_Info.CODE_Desc = "";
                            }

                            if (MDBC_List.ContainsKey(n_Info.Step_Index))
                            {
                                List<MDBC_Info> n_Item_List = MDBC_List[n_Info.Step_Index];
                                n_Item_List.Add(n_Info);
                                MDBC_List[n_Info.Step_Index] = n_Item_List;
                            }
                            else
                            {
                                List<MDBC_Info> n_Item_List = new List<MDBC_Info>();
                                n_Item_List.Add(n_Info);
                                MDBC_List.Add(n_Info.Step_Index, n_Item_List);
                            }
                        }
                    }
                }
                else
                {
                    if (MDBC_List == null)
                    {
                        MDBC_List = new Dictionary<int, List<MDBC_Info>>();
                    }
                    else
                    {
                        MDBC_List.Clear();
                    }
                }
            }
            catch(Exception ex)
            {
                if (MDBC_List == null)
                {
                    MDBC_List = new Dictionary<int, List<MDBC_Info>>();
                }
                else
                {
                    MDBC_List.Clear();
                }

                string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                m_MainFrame.Write_Log("clsRecipeData.Recipe_ReadVal(MDBC)", n_sDebugMsg);
            }
            //-

            //+ AUX_Info_Volt
            try
            {
                if (m_dsRecipe.Tables.Contains(m_sTable_NM_AUX_V))
                {
                    if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Count > 0)
                    {
                        bool    n_bAUX_ReadVal = false;
                        float   n_fAUX_ReadVal = -1;
                        int     n_iAUX_ReadVal = -1;

                        if (AUX_Volt_List == null)
                        {
                            AUX_Volt_List = new Dictionary<int, List<AUX_Volt_Recipe>>();
                        }
                        else
                        {
                            AUX_Volt_List.Clear();
                        }

                        for (int i = 0; i < m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Count; i++)
                        {
                            AUX_Volt_Recipe n_Info = new AUX_Volt_Recipe();
                            n_Info.Reset();

                            // AUX_V_Use
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Use"))
                            {
                                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Use"].ToString(), out n_bAUX_ReadVal);
                                n_Info.AUX_V_Recipe_Use = n_bAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_V_Recipe_Use = false;
                            }
                            n_bAUX_ReadVal = false;

                            // AUX_V_File
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_File"))
                            {
                                n_Info.AUX_V_Recipe_File = m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_File"].ToString();
                            }
                            else
                            {
                                n_Info.AUX_V_Recipe_File = "";
                            }

                            // AUX_V_Step_Index
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Step_Index"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Step_Index"].ToString(), out n_iAUX_ReadVal);
                                n_Info.AUX_V_Recipe_Step_Index = n_iAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_V_Recipe_Step_Index = -1;
                            }
                            n_iAUX_ReadVal = -1;

                            // AUX_V_Index
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Index"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Index"].ToString(), out n_iAUX_ReadVal);
                                n_Info.AUX_V_Recipe_Idx = n_iAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_V_Recipe_Idx = -1;
                            }
                            n_iAUX_ReadVal = -1;

                            // AUX_V_Name
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Name"))
                            {
                                n_Info.AUX_V_Recipe_Name = m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Name"].ToString();
                            }
                            else
                            {
                                n_Info.AUX_V_Recipe_Name = "";
                            }

                            // AUX_V_Upper
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Upper"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Upper"].ToString(), out n_fAUX_ReadVal);
                                n_Info.AUX_V_Recipe_Upper = n_fAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_V_Recipe_Upper = -1;
                            }
                            n_fAUX_ReadVal = -1;

                            // AUX_V_Lower
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Lower"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Lower"].ToString(), out n_fAUX_ReadVal);
                                n_Info.AUX_V_Recipe_Lower = n_fAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_V_Recipe_Lower = -1;
                            }
                            n_fAUX_ReadVal = -1;

                            // AUX_V_Step
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Step"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Step"].ToString(), out n_iAUX_ReadVal);
                                n_Info.AUX_V_Recipe_Step = n_iAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_V_Recipe_Step = -1;
                            }
                            n_iAUX_ReadVal = -1;

                            // AUX_V_Balance
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Balance"))
                            {
                                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Balance"].ToString(), out n_bAUX_ReadVal);
                                n_Info.AUX_V_Recipe_Balance = n_bAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_V_Recipe_Balance = false;
                            }
                            n_bAUX_ReadVal = false;

                            if (AUX_Volt_List.ContainsKey(n_Info.AUX_V_Recipe_Step_Index))
                            {
                                List<AUX_Volt_Recipe> n_Item_List = AUX_Volt_List[n_Info.AUX_V_Recipe_Step_Index];
                                n_Item_List.Add(n_Info);
                                AUX_Volt_List[n_Info.AUX_V_Recipe_Step_Index] = n_Item_List;
                            }
                            else
                            {
                                List<AUX_Volt_Recipe> n_Item_List = new List<AUX_Volt_Recipe>();
                                n_Item_List.Add(n_Info);
                                AUX_Volt_List.Add(n_Info.AUX_V_Recipe_Step_Index, n_Item_List);
                            }
                        }
                    }
                }
                else
                {
                    DataTable n_dt_AUX_V = new DataTable(m_sTable_NM_AUX_V);

                    DataColumn[] n_sCols = {    new DataColumn("AUX_V_Use"  , typeof(string))
                                            ,   new DataColumn("AUX_V_Index", typeof(string))
                                            ,   new DataColumn("AUX_V_Use"  , typeof(string))
                                            ,   new DataColumn("AUX_V_Name" , typeof(string))
                                            ,   new DataColumn("AUX_V_Upper", typeof(string))
                                            ,   new DataColumn("AUX_V_Lower", typeof(string))
                                            ,   new DataColumn("AUX_V_Step" , typeof(string)) };

                    n_dt_AUX_V.Columns.AddRange(n_sCols);
                    n_dt_AUX_V.AcceptChanges();


                    m_dsRecipe.Tables.Add(n_dt_AUX_V);
                    m_dsRecipe.AcceptChanges();

                    if (AUX_Volt_List == null)
                    {
                        AUX_Volt_List = new Dictionary<int, List<AUX_Volt_Recipe>>();
                    }
                    else
                    {
                        AUX_Volt_List.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                if (AUX_Volt_List == null)
                {
                    AUX_Volt_List = new Dictionary<int, List<AUX_Volt_Recipe>>();
                }
                else
                {
                    AUX_Volt_List.Clear();
                }

                string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                m_MainFrame.Write_Log("clsRecipeData.Recipe_ReadVal(AUX_Voltage)", n_sDebugMsg);
            }
            //-

            //+ AUX_Info_Temp
            try
            {
                if (m_dsRecipe.Tables.Contains(m_sTable_NM_AUX_T))
                {
                    if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Count > 0)
                    {
                        bool    n_bAUX_ReadVal = false;
                        float   n_fAUX_ReadVal = -1;
                        int     n_iAUX_ReadVal = -1;

                        if (AUX_Temp_List == null)
                        {
                            AUX_Temp_List = new Dictionary<int, List<AUX_Temp_Recipe>>();
                        }
                        else
                        {
                            AUX_Temp_List.Clear();
                        }

                        for (int i = 0; i < m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Count; i++)
                        {
                            AUX_Temp_Recipe n_Info = new AUX_Temp_Recipe();
                            n_Info.Reset();

                            // AUX_T_Step_Index
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Step_Index"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Step_Index"].ToString(), out n_iAUX_ReadVal);
                                n_Info.AUX_T_Recipe_Step_Index = n_iAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_T_Recipe_Step_Index = -1;
                            }
                            n_iAUX_ReadVal = -1;

                            // AUX_T_Use
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Use"))
                            {
                                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Use"].ToString(), out n_bAUX_ReadVal);
                                n_Info.AUX_T_Recipe_Use = n_bAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_T_Recipe_Use = false;
                            }
                            n_bAUX_ReadVal = false;

                            // AUX_T_File
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_File"))
                            {
                                n_Info.AUX_T_Recipe_File = m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_File"].ToString();
                            }
                            else
                            {
                                n_Info.AUX_T_Recipe_File = "";
                            }

                            // AUX_T_Idx
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Index"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Index"].ToString(), out n_iAUX_ReadVal);
                                n_Info.AUX_T_Recipe_Idx = n_iAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_T_Recipe_Idx = -1;
                            }
                            n_iAUX_ReadVal = -1;

                            // AUX_T_Name
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Name"))
                            {
                                n_Info.AUX_T_Recipe_Name = m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Name"].ToString();
                            }
                            else
                            {
                                n_Info.AUX_T_Recipe_Name = "";
                            }

                            // AUX_T_Upper
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Upper"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Upper"].ToString(), out n_fAUX_ReadVal);
                                n_Info.AUX_T_Recipe_Upper = n_fAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_T_Recipe_Upper = -1;
                            }
                            n_fAUX_ReadVal = -1;

                            // AUX_T_Lower
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Lower"))
                            {
                                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Lower"].ToString(), out n_fAUX_ReadVal);
                                n_Info.AUX_T_Recipe_Lower = n_fAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_T_Recipe_Lower = -1;
                            }
                            n_fAUX_ReadVal = -1;

                            // AUX_T_Step
                            if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Step"))
                            {
                                int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Step"].ToString(), out n_iAUX_ReadVal);
                                n_Info.AUX_T_Recipe_Step = n_iAUX_ReadVal;
                            }
                            else
                            {
                                n_Info.AUX_T_Recipe_Step = -1;
                            }
                            n_iAUX_ReadVal = -1;

                            if (AUX_Temp_List.ContainsKey(n_Info.AUX_T_Recipe_Step_Index))
                            {
                                List<AUX_Temp_Recipe> n_Item_List = AUX_Temp_List[n_Info.AUX_T_Recipe_Step_Index];
                                n_Item_List.Add(n_Info);
                                AUX_Temp_List[n_Info.AUX_T_Recipe_Step_Index] = n_Item_List;
                            }
                            else
                            {
                                List<AUX_Temp_Recipe> n_Item_List = new List<AUX_Temp_Recipe>();
                                n_Item_List.Add(n_Info);
                                AUX_Temp_List.Add(n_Info.AUX_T_Recipe_Step_Index, n_Item_List);
                            }
                        }
                    }
                }
                else
                {
                    DataTable n_dt_AUX_T = new DataTable(m_sTable_NM_AUX_T);

                    DataColumn[] n_sCols = {    new DataColumn("AUX_T_Use"  , typeof(string))
                                            ,   new DataColumn("AUX_T_Index", typeof(string))
                                            ,   new DataColumn("AUX_T_Use"  , typeof(string))
                                            ,   new DataColumn("AUX_T_Name" , typeof(string))
                                            ,   new DataColumn("AUX_T_Upper", typeof(string))
                                            ,   new DataColumn("AUX_T_Lower", typeof(string))
                                            ,   new DataColumn("AUX_T_Step" , typeof(string)) };

                    n_dt_AUX_T.Columns.AddRange(n_sCols);
                    n_dt_AUX_T.AcceptChanges();

                    m_dsRecipe.Tables.Add(n_dt_AUX_T);
                    m_dsRecipe.AcceptChanges();

                    if (AUX_Temp_List == null)
                    {
                        AUX_Temp_List = new Dictionary<int, List<AUX_Temp_Recipe>>();
                    }
                    else
                    {
                        AUX_Temp_List.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                if (AUX_Temp_List == null)
                {
                    AUX_Temp_List = new Dictionary<int, List<AUX_Temp_Recipe>>();
                }
                else
                {
                    AUX_Temp_List.Clear();
                }

                string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                m_MainFrame.Write_Log("clsRecipeData.Recipe_ReadVal(AUX_Temperature)", n_sDebugMsg);
            }
            //-
        }

        public void Recipe_WriteVal(string n_sFile_Path)
        {
            //+ Basic Info
            if (m_dsRecipe.Tables[m_sTable_NM_Basic].Rows.Count > 0)
            {
                m_dsRecipe.Tables[m_sTable_NM_Basic].Rows[0]["Group_Name"] = Group_Name;
                m_dsRecipe.Tables[m_sTable_NM_Basic].Rows[0]["Schedule_Name"] = Scheduler_Name;

                m_dsRecipe.Tables[m_sTable_NM_Basic].AcceptChanges();
            }
            //-

            //+ Safety Info
            //+ Add by LBG - 23.02.16 : 저장하려는 설정 값에 대한 Column이 없을 경우 추가 생성
            #region Safty Table Column Check
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Volt_Use"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Volt_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Volt_Min"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Volt_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Volt_Max"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Volt_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Curr_Use"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Curr_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Curr_Min"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Curr_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Curr_Max"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Curr_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Capa_Use"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Capa_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Capa_Min"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Capa_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Capa_Max"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Capa_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Temp_Use"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Temp_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Temp_Min"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Temp_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Temp_Max"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Temp_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chamber_Use")) {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Chamber_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chamber_Min")) {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Chamber_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chamber_Max")) {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Chamber_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chiller_Use")) {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Chiller_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chiller_Min")) {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Chiller_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("Chiller_Max")) {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("Chiller_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqV_Use"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("DaqV_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqV_Min"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("DaqV_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqV_Max"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("DaqV_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqT_Use"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("DaqT_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqT_Min"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("DaqT_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("DaqT_Max"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("DaqT_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSs_Use"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("BMSs_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSs_Min"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("BMSs_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSs_Max"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("BMSs_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSv_Use"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("BMSv_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSv_Min"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("BMSv_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSv_Max"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("BMSv_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSt_Use"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("BMSt_Use");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSt_Min"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("BMSt_Min");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            if (!m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Contains("BMSt_Max"))    {   m_dsRecipe.Tables[m_sTable_NM_Safety].Columns.Add("BMSt_Max");  m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();  }
            #endregion
            //-

            if (m_dsRecipe.Tables[m_sTable_NM_Safety].Rows.Count > 0)
            {
                //Volt_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Use"] = Volt_Use.ToString();

                //Volt_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Min"] = Volt_Min.ToString();

                //Volt_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Max"] = Volt_Max.ToString();

                //Curr_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Curr_Use"] = Curr_Use.ToString();

                //Curr_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Curr_Min"] = Curr_Min.ToString();

                //Cruu_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Cruu_Max"] = Curr_Max.ToString();

                //Capa_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Capa_Use"] = Capa_Use.ToString();

                //Capa_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Capa_Min"] = Capa_Min.ToString();

                //Capa_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Capa_Max"] = Capa_Max.ToString();

                //Temp_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Use"] = Temp_Use.ToString();

                //Temp_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Min"] = Temp_Min.ToString();

                //Temp_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Max"] = Temp_Max.ToString();

                //+ Revision by LBG - 230410 : Chamber 안전 조건 추가
                //Chamber_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chamber_Use"] = Chamber_Use.ToString();

                //Chamber_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chamber_Min"] = Chamber_Min.ToString();

                //Chamber_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chamber_Max"] = Chamber_Max.ToString();
                //-

                //+ Revision by LBG - 230410 : Chiller 안전 조건 추가
                //Chiller_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chiller_Use"] = Chiller_Use.ToString();

                //Chiller_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chiller_Min"] = Chiller_Min.ToString();

                //Chiller_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Chiller_Max"] = Chiller_Max.ToString();
                //-

                #region Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
                //+ Revision by LBG - 230411 : Safety 조건 변경 ( DAQ 사용 안함, BMS 별도 셋팅)
                ////DaqV_Use
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Use"] = DaqV_Use.ToString();

                ////DaqV_Min
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Min"] = DaqV_Min.ToString();

                ////DaqV_Max
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Max"] = DaqV_Max.ToString();

                ////DaqT_Use
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Use"] = DaqT_Use.ToString();

                ////DaqT_Min
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Min"] = DaqT_Min.ToString();

                ////DaqT_Max
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Max"] = DaqT_Max.ToString();

                ////BMSs_Use
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Use"] = BMSs_Use.ToString();

                ////BMSs_Min
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Min"] = BMSs_Min.ToString();

                ////BMSs_Max
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Max"] = BMSs_Max.ToString();

                ////BMSv_Use
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Use"] = BMSv_Use.ToString();

                ////BMSv_Min
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Min"] = BMSv_Min.ToString();

                ////BMSv_Max
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Max"] = BMSv_Max.ToString();

                ////BMSt_Use
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Use"] = BMSt_Use.ToString();

                ////BMSt_Min
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Min"] = BMSt_Min.ToString();

                ////BMSt_Max
                //m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Max"] = BMSt_Max.ToString();
                //-
                #endregion

                m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();
            }
            //-

            //+ CAN_SAFETY_INFO_LIST
            if (CAN_SAFETY_INFO_LIST != null && CAN_SAFETY_INFO_LIST.Count > 0)
            {
                if (!m_dsRecipe.Tables.Contains(m_sTable_NM_Safety_CAN))
                {
                    DataTable n_dtCAN_Safety_Info = new DataTable(m_sTable_NM_Safety_CAN);

                    DataColumn[] n_Cols =
                    {
                          new DataColumn("File_Name")
                        , new DataColumn("CAN_Use")
                        , new DataColumn("Signal_Name")
                        , new DataColumn("Signal_Addr")
                        , new DataColumn("Signal_SBit")
                        , new DataColumn("Signal_Size")
                        , new DataColumn("Signal_ByteOrder")
                        , new DataColumn("Signal_Type")
                        , new DataColumn("Signal_Factor")
                        , new DataColumn("Signal_Offset")
                        , new DataColumn("Signal_Min")
                        , new DataColumn("Signal_Max")
                        , new DataColumn("Signal_Unit")
                        , new DataColumn("Signal_Comment")
                        , new DataColumn("CAN_Safty_Upper")
                        , new DataColumn("CAN_Safty_Lower")
                        , new DataColumn("CAN_Cut_Upper")
                        , new DataColumn("CAN_Cut_Lower")
                        , new DataColumn("CODE_NO")
                        , new DataColumn("CODE_Name")
                        , new DataColumn("CODE_Desc")
                    };

                    n_dtCAN_Safety_Info.Columns.AddRange(n_Cols);
                    n_dtCAN_Safety_Info.AcceptChanges();

                    m_dsRecipe.Tables.Add(n_dtCAN_Safety_Info);
                    m_dsRecipe.AcceptChanges();
                }

                if (m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows.Count > 0)
                {
                    m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows.Clear();
                    m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].AcceptChanges();
                }

                for (int i = 0; i < CAN_SAFETY_INFO_LIST.Count; i++)
                {
                    CAN_Safety_Info n_MDBCVal = CAN_SAFETY_INFO_LIST[i];

                    DataRow n_RowNew = m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].NewRow();

                    n_RowNew["File_Name"]           = n_MDBCVal.File_Name;                      // File_Name
                    n_RowNew["CAN_Use"]             = n_MDBCVal.CAN_Use;                        // CAN_Use
                    n_RowNew["Signal_Name"]         = n_MDBCVal.Signal_Name;                    // Signal_Name
                    n_RowNew["Signal_Addr"]         = n_MDBCVal.Signal_Addr;                    // Signal_Addr
                    n_RowNew["Signal_SBit"]         = n_MDBCVal.Signal_SBit.ToString();         // Signal_SBit
                    n_RowNew["Signal_Size"]         = n_MDBCVal.Signal_Size.ToString();         // Signal_Size
                    n_RowNew["Signal_ByteOrder"]    = n_MDBCVal.Signal_ByteOrder;               // Signal_ByteOrder
                    n_RowNew["Signal_Type"]         = n_MDBCVal.Signal_Type;                    // Signal_Type
                    n_RowNew["Signal_Factor"]       = n_MDBCVal.Signal_Factor.ToString();       // Signal_Factor
                    n_RowNew["Signal_Offset"]       = n_MDBCVal.Signal_Offset.ToString();       // Signal_Offset
                    n_RowNew["Signal_Min"]          = n_MDBCVal.Signal_Min.ToString();          // Signal_Min
                    n_RowNew["Signal_Max"]          = n_MDBCVal.Signal_Max.ToString();          // Signal_Max
                    n_RowNew["Signal_Unit"]         = n_MDBCVal.Signal_Unit.ToString();         // Signal_Unit
                    n_RowNew["Signal_Comment"]      = n_MDBCVal.Signal_Comment;                 // Signal_Comment

                    n_RowNew["CAN_Safty_Upper"]     = n_MDBCVal.CAN_Safty_Upper.ToString();     // CAN_Safty_Upper
                    n_RowNew["CAN_Safty_Lower"]     = n_MDBCVal.CAN_Safty_Lower.ToString();     // CAN_Safty_Lower
                    n_RowNew["CAN_Cut_Upper"]       = n_MDBCVal.CAN_Cut_Upper.ToString();       // CAN_Cut_Upper
                    n_RowNew["CAN_Cut_Lower"]       = n_MDBCVal.CAN_Cut_Lower.ToString();       // CAN_Cut_Lower

                    n_RowNew["CODE_NO"]             = n_MDBCVal.CODE_NO.ToString();             // CODE_NO
                    n_RowNew["CODE_Name"]           = n_MDBCVal.CODE_Name;                      // CODE_Name
                    n_RowNew["CODE_Desc"]           = n_MDBCVal.CODE_Desc;                      // CODE_Desc

                    m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].Rows.Add(n_RowNew);
                    m_dsRecipe.Tables[m_sTable_NM_Safety_CAN].AcceptChanges();
                }
            }
            //-

            //+ Step Info
            if (Step_List != null && Step_List.Count > 0)
            {
                if(m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Count > 0)
                {
                    m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Clear();
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                //+ CAN 설정 관련 Column이 없을 경우 생성
                #region Step Table Column Check for CAN
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_USE"))
                {
                    DataColumn n_Col = new DataColumn("CAN_USE");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_File"))
                {
                    DataColumn n_Col = new DataColumn("CAN_File");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_INDEX"))
                {
                    DataColumn n_Col = new DataColumn("CAN_INDEX");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }
                #endregion
                //-

                //+ AUX 설정 관련 Column이 없을 경우 생성
                #region Step Table Column Check for AUX
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_USE"))
                {
                    DataColumn n_Col = new DataColumn("AUX_USE");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_File"))
                {
                    DataColumn n_Col = new DataColumn("AUX_File");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_V_INDEX"))
                {
                    DataColumn n_Col = new DataColumn("AUX_V_INDEX");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_T_INDEX"))
                {
                    DataColumn n_Col = new DataColumn("AUX_T_INDEX");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }
                #endregion
                //-

                //+ Step 설정 관련 Column이 없을 경우 생성
                #region Step Table Column Check
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_No"))                   {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_No");                     m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Type"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Type");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Mode"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Mode");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_CV"))                   {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Work_CV");                     m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_CC"))                   {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Work_CC");                     m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_CP"))                   {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Work_CP");                     m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_CR"))                   {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Work_CR");                     m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Work_Pattern"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Work_Pattern");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                //+ Add by LBG - 230425 : CAN 및 AUX 기준값 설정 사용 정의
                // Use 정보
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_USE"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_USE");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_USE"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_USE");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_USE"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_USE");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_V_USE"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_V_USE");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                // BMS Voltage
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Name"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Name");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Addr"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Addr");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_SBit"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_SBit");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Size"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Size");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_ByteOrder"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_ByteOrder");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Type"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Type");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Factor"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Factor");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Offset"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Offset");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Min"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Min");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Max"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Max");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Unit"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Unit");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Comment"))             {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Comment");               m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Safty_Upper"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Safty_Upper");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Safty_Lower"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Safty_Lower");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Cut_Upper"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Cut_Upper");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_Cut_Lower"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_Cut_Lower");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_CODE_NO"))             {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_CODE_NO");               m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_CODE_Name"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_CODE_Name");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_V_CODE_Desc"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_V_CODE_Desc");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                // BMS Power
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Name"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Name");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Addr"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Addr");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_SBit"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_SBit");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Size"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Size");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_ByteOrder"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_ByteOrder");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Type"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Type");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Factor"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Factor");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Offset"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Offset");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Min"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Min");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Max"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Max");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Unit"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Unit");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Comment"))             {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Comment");               m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Safty_Upper"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Safty_Upper");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Safty_Lower"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Safty_Lower");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Cut_Upper"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Cut_Upper");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_Cut_Lower"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_Cut_Lower");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_CODE_NO"))             {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_CODE_NO");               m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_CODE_Name"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_CODE_Name");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_P_CODE_Desc"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_P_CODE_Desc");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                // BMS Current
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Name"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Name");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Addr"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Addr");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_SBit"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_SBit");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Size"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Size");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_ByteOrder"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_ByteOrder");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Type"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Type");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Factor"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Factor");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Offset"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Offset");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Min"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Min");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Max"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Max");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Unit"))                {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Unit");                  m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Comment"))             {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Comment");               m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Safty_Upper"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Safty_Upper");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Safty_Lower"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Safty_Lower");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Cut_Upper"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Cut_Upper");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_Cut_Lower"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_Cut_Lower");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_CODE_NO"))             {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_CODE_NO");               m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_CODE_Name"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_CODE_Name");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("BMS_C_CODE_Desc"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("BMS_C_CODE_Desc");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                // AUX Voltage
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Index"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_Index");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Name"))                  {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_Name");                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Upper"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_Upper");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Lower"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_Lower");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //-

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("ACIA Use"))                  {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("ACIA Use");                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("ACIA Type"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("ACIA Type");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_Start_Signal"))          {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MBT_Start_Signal");            m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_End_Signal"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MBT_End_Signal");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_I_Range"))               {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MBT_I_Range");                 m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("ACIA_Density"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("ACIA_Density");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_Density"))               {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MBT_Density");                 m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MBT_Skip_Cycle"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MBT_Skip_Cycle");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Start_Delay"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MxZ_Start_Delay");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Current"))               {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MxZ_Current");                 m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Density"))               {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MxZ_Density");                 m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Delay"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MxZ_Delay");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Range_Signal"))          {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MxZ_Range_Signal");            m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("MxZ_Single_Signal"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("MxZ_Single_Signal");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Volt_Use"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Volt_Use");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Volt_Upper"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Volt_Upper");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Volt_Lower"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Volt_Lower");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Curr_Use"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Curr_Use");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Curr"))                  {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Curr");                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Time_Use"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Time_Use");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Time_Hour"))             {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Time_Hour");               m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Time_Min"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Time_Min");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Time_Sec"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Time_Sec");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Capacity_Use"))          {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Capacity_Use");            m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Capacity_Q"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Capacity_Q");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Capacity_E"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Capacity_E");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_SOC_DOD_Type"))          {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_SOC_DOD_Type");            m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_SOC_DOD_Use"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_SOC_DOD_Use");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_No_SOC_DOD"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_No_SOC_DOD");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Per_SOC_DOD"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Per_SOC_DOD");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Watt_Use"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Watt_Use");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Watt"))                  {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Watt");                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Power_Use"))             {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Power_Use");               m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_Power"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_Power");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_CV_Time_Use"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_CV_Time_Use");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_CV_Time_Hour"))          {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_CV_Time_Hour");            m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_CV_Time_Min"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_CV_Time_Min");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cut_CV_Time_Sec"))           {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cut_CV_Time_Sec");             m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Cycle_Cnt"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Cycle_Cnt");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                //+ Revision by LBG - 230410 : Chamber 제어 조건 추가
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chamber_Use"))               {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chamber_Use");                 m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chamber_Target_Temp"))       {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chamber_Target_Temp");         m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chamber_Target_Time"))       {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chamber_Target_Time");         m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chamber_Maintain_Use"))      {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chamber_Maintain_Use");        m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chamber_Maintain_Temp"))     {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chamber_Maintain_Temp");       m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //-
                //+ Revision by LBG - 230410 : Chiller 제어 조건 추가
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Use"))               {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chiller_Use");                 m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Target_Temp"))       {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chiller_Target_Temp");         m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Target_LPM"))        {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chiller_Target_LPM");          m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Target_Time"))       {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chiller_Target_Time");         m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Maintain_Use"))      {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chiller_Maintain_Use");        m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Chiller_Maintain_Temp"))     {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Chiller_Maintain_Temp");       m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //-
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Use"))          {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Logging_Time_Use");            m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time"))              {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Logging_Time");                m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Volt_Use"))     {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Logging_Time_Volt_Use");       m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Volt"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Logging_Time_Volt");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Curr_Use"))     {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Logging_Time_Curr_Use");       m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Curr"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Logging_Time_Curr");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Temp_Use"))     {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Logging_Time_Temp_Use");       m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Logging_Time_Temp"))         {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Logging_Time_Temp");           m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //+ Revision by LBG - 230410 : Step 안전 조건 추가
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Volt_Use"))      {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Volt_Use");        m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Volt_Lower"))    {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Volt_Lower");      m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Volt_Upper"))    {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Volt_Upper");      m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Curr_Use"))      {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Curr_Use");        m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Curr_Lower"))    {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Curr_Lower");      m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Curr_Upper"))    {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Curr_Upper");      m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Capa_Use"))      {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Capa_Use");        m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Capa_Lower"))    {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Capa_Lower");      m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Capa_Upper"))    {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Capa_Upper");      m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Temp_Use"))      {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Temp_Use");        m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Temp_Lower"))    {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Temp_Lower");      m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Step_Safety_Temp_Upper"))    {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Step_Safety_Temp_Upper");      m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //-
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move Step Volt"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Move Step Volt");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move Step Curr"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Move Step Curr");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move Step Time"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Move Step Time");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move Step Capa"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Move Step Capa");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("Move Step Volt"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("Move Step Volt");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                //+ Add by LBG - 230426 : Cell Balance 설정 조건 추가
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Volt_Lower"))      {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_Balancing_Volt_Lower");        m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Volt_Upper"))      {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_Balancing_Volt_Upper");        m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Volt_Dev_Start"))  {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_Balancing_Volt_Dev_Start");    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Volt_Dev_End"))    {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_Balancing_Volt_Dev_End");      m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_Balancing_Resistance"))      {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_Balancing_Resistance");        m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                //-

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_USE"))                   {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("CAN_USE");                     m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_File"))                  {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("CAN_File");                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_INDEX"))                 {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("CAN_INDEX");                   m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_POWER_USE"))             {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("CAN_POWER_USE");               m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_POWER_VOLT"))            {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("CAN_POWER_VOLT");              m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_USE"))                   {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_USE");                     m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_File"))                  {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_File");                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_V_INDEX"))               {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_V_INDEX");                 m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_T_INDEX"))               {   m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add("AUX_T_INDEX");                 m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();  }
                #endregion
                //-

                for (int i = 0; i < Step_List.Count; i++)
                {
                    Step_Info n_StepVal = Step_List[i];

                    DataRow n_RowNew                = m_dsRecipe.Tables[m_sTable_NM_Step].NewRow();

                    //Step_No
                    n_RowNew["Step_No"]             = n_StepVal.Step_No.ToString();

                    //Step_Type
                    //n_RowNew["Step_Type"]           = n_StepVal.Step_Type.ToString();
                    n_RowNew["Step_Type"] = ((int)n_StepVal.Step_Type).ToString();

                    //Step_Mode
                    n_RowNew["Step_Mode"]           = n_StepVal.Step_Mode.ToString();

                    //Work_CV
                    n_RowNew["Work_CV"]             = n_StepVal.Work_CV.ToString();

                    //Work_CC
                    n_RowNew["Work_CC"]             = n_StepVal.Work_CC.ToString();

                    //Work_CP
                    n_RowNew["Work_CP"]             = n_StepVal.Work_CP.ToString();

                    //Work_CR
                    n_RowNew["Work_CR"]             = n_StepVal.Work_CR.ToString();

                    //Work_Pattern
                    n_RowNew["Work_Pattern"]        = n_StepVal.Work_Pattern;

                    //+ Add by LBG - 230425 : CAN 및 AUX 기준값 설정 사용 정의
                    n_RowNew["BMS_V_USE"]           = n_StepVal.BMS_V_Use.ToString();
                    n_RowNew["BMS_P_USE"]           = n_StepVal.BMS_P_Use.ToString();
                    n_RowNew["BMS_C_USE"]           = n_StepVal.BMS_C_Use.ToString();
                    n_RowNew["AUX_V_USE"]           = n_StepVal.AUX_V_Use.ToString();
                    // BMS Voltage
                    n_RowNew["BMS_V_Name"]          = n_StepVal.BMS_Work_Info_V.BMS_Name;
                    n_RowNew["BMS_V_Addr"]          = n_StepVal.BMS_Work_Info_V.BMS_Addr.ToString();
                    n_RowNew["BMS_V_SBit"]          = n_StepVal.BMS_Work_Info_V.BMS_SBit.ToString();
                    n_RowNew["BMS_V_Size"]          = n_StepVal.BMS_Work_Info_V.BMS_Size.ToString();
                    n_RowNew["BMS_V_ByteOrder"]     = n_StepVal.BMS_Work_Info_V.BMS_ByteOrder;
                    n_RowNew["BMS_V_Type"]          = n_StepVal.BMS_Work_Info_V.BMS_Type;
                    n_RowNew["BMS_V_Factor"]        = n_StepVal.BMS_Work_Info_V.BMS_Factor.ToString();
                    n_RowNew["BMS_V_Offset"]        = n_StepVal.BMS_Work_Info_V.BMS_Offset.ToString();
                    n_RowNew["BMS_V_Min"]           = n_StepVal.BMS_Work_Info_V.BMS_Min.ToString();
                    n_RowNew["BMS_V_Max"]           = n_StepVal.BMS_Work_Info_V.BMS_Max.ToString();
                    n_RowNew["BMS_V_Unit"]          = n_StepVal.BMS_Work_Info_V.BMS_Unit;
                    n_RowNew["BMS_V_Comment"]       = n_StepVal.BMS_Work_Info_V.BMS_Comment;
                    n_RowNew["BMS_V_Safty_Upper"]   = n_StepVal.BMS_Work_Info_V.BMS_Safty_Upper.ToString();
                    n_RowNew["BMS_V_Safty_Lower"]   = n_StepVal.BMS_Work_Info_V.BMS_Safty_Lower.ToString();
                    n_RowNew["BMS_V_Cut_Upper"]     = n_StepVal.BMS_Work_Info_V.BMS_Cut_Upper.ToString();
                    n_RowNew["BMS_V_Cut_Lower"]     = n_StepVal.BMS_Work_Info_V.BMS_Cut_Lower.ToString();
                    n_RowNew["BMS_V_CODE_NO"]       = n_StepVal.BMS_Work_Info_V.BMS_CODE_NO.ToString();
                    n_RowNew["BMS_V_CODE_Name"]     = n_StepVal.BMS_Work_Info_V.BMS_CODE_Name;
                    n_RowNew["BMS_V_CODE_Desc"]     = n_StepVal.BMS_Work_Info_V.BMS_CODE_Desc;

                    // BMS Power
                    n_RowNew["BMS_P_Name"]          = n_StepVal.BMS_Work_Info_P.BMS_Name;
                    n_RowNew["BMS_P_Addr"]          = n_StepVal.BMS_Work_Info_P.BMS_Addr.ToString();
                    n_RowNew["BMS_P_SBit"]          = n_StepVal.BMS_Work_Info_P.BMS_SBit.ToString();
                    n_RowNew["BMS_P_Size"]          = n_StepVal.BMS_Work_Info_P.BMS_Size.ToString();
                    n_RowNew["BMS_P_ByteOrder"]     = n_StepVal.BMS_Work_Info_P.BMS_ByteOrder;
                    n_RowNew["BMS_P_Type"]          = n_StepVal.BMS_Work_Info_P.BMS_Type;
                    n_RowNew["BMS_P_Factor"]        = n_StepVal.BMS_Work_Info_P.BMS_Factor.ToString();
                    n_RowNew["BMS_P_Offset"]        = n_StepVal.BMS_Work_Info_P.BMS_Offset.ToString();
                    n_RowNew["BMS_P_Min"]           = n_StepVal.BMS_Work_Info_P.BMS_Min.ToString();
                    n_RowNew["BMS_P_Max"]           = n_StepVal.BMS_Work_Info_P.BMS_Max.ToString();
                    n_RowNew["BMS_P_Unit"]          = n_StepVal.BMS_Work_Info_P.BMS_Unit;
                    n_RowNew["BMS_P_Comment"]       = n_StepVal.BMS_Work_Info_P.BMS_Comment;
                    n_RowNew["BMS_P_Safty_Upper"]   = n_StepVal.BMS_Work_Info_P.BMS_Safty_Upper.ToString();
                    n_RowNew["BMS_P_Safty_Lower"]   = n_StepVal.BMS_Work_Info_P.BMS_Safty_Lower.ToString();
                    n_RowNew["BMS_P_Cut_Upper"]     = n_StepVal.BMS_Work_Info_P.BMS_Cut_Upper.ToString();
                    n_RowNew["BMS_P_Cut_Lower"]     = n_StepVal.BMS_Work_Info_P.BMS_Cut_Lower.ToString();
                    n_RowNew["BMS_P_CODE_NO"]       = n_StepVal.BMS_Work_Info_P.BMS_CODE_NO.ToString();
                    n_RowNew["BMS_P_CODE_Name"]     = n_StepVal.BMS_Work_Info_P.BMS_CODE_Name;
                    n_RowNew["BMS_P_CODE_Desc"]     = n_StepVal.BMS_Work_Info_P.BMS_CODE_Desc;

                    // BMS Current
                    n_RowNew["BMS_C_Name"]          = n_StepVal.BMS_Work_Info_C.BMS_Name;
                    n_RowNew["BMS_C_Addr"]          = n_StepVal.BMS_Work_Info_C.BMS_Addr.ToString();
                    n_RowNew["BMS_C_SBit"]          = n_StepVal.BMS_Work_Info_C.BMS_SBit.ToString();
                    n_RowNew["BMS_C_Size"]          = n_StepVal.BMS_Work_Info_C.BMS_Size.ToString();
                    n_RowNew["BMS_C_ByteOrder"]     = n_StepVal.BMS_Work_Info_C.BMS_ByteOrder;
                    n_RowNew["BMS_C_Type"]          = n_StepVal.BMS_Work_Info_C.BMS_Type;
                    n_RowNew["BMS_C_Factor"]        = n_StepVal.BMS_Work_Info_C.BMS_Factor.ToString();
                    n_RowNew["BMS_C_Offset"]        = n_StepVal.BMS_Work_Info_C.BMS_Offset.ToString();
                    n_RowNew["BMS_C_Min"]           = n_StepVal.BMS_Work_Info_C.BMS_Min.ToString();
                    n_RowNew["BMS_C_Max"]           = n_StepVal.BMS_Work_Info_C.BMS_Max.ToString();
                    n_RowNew["BMS_C_Unit"]          = n_StepVal.BMS_Work_Info_C.BMS_Unit;
                    n_RowNew["BMS_C_Comment"]       = n_StepVal.BMS_Work_Info_C.BMS_Comment;
                    n_RowNew["BMS_C_Safty_Upper"]   = n_StepVal.BMS_Work_Info_C.BMS_Safty_Upper.ToString();
                    n_RowNew["BMS_C_Safty_Lower"]   = n_StepVal.BMS_Work_Info_C.BMS_Safty_Lower.ToString();
                    n_RowNew["BMS_C_Cut_Upper"]     = n_StepVal.BMS_Work_Info_C.BMS_Cut_Upper.ToString();
                    n_RowNew["BMS_C_Cut_Lower"]     = n_StepVal.BMS_Work_Info_C.BMS_Cut_Lower.ToString();
                    n_RowNew["BMS_C_CODE_NO"]       = n_StepVal.BMS_Work_Info_C.BMS_CODE_NO.ToString();
                    n_RowNew["BMS_C_CODE_Name"]     = n_StepVal.BMS_Work_Info_C.BMS_CODE_Name;
                    n_RowNew["BMS_C_CODE_Desc"]     = n_StepVal.BMS_Work_Info_C.BMS_CODE_Desc;

                    // AUX Voltage
                    n_RowNew["AUX_Index"]           = n_StepVal.AUX_Work_Info_V.AUX_Idx.ToString();
                    n_RowNew["AUX_Name"]            = n_StepVal.AUX_Work_Info_V.AUX_Name;
                    n_RowNew["AUX_Upper"]           = n_StepVal.AUX_Work_Info_V.AUX_Upper.ToString();
                    n_RowNew["AUX_Lower"]           = n_StepVal.AUX_Work_Info_V.AUX_Lower.ToString();
                    //-

                    //+ [Revision By LBG] 22.05.02 : ACIA의 MBT와 MxZ로 분리
                    // ACIA Use
                    n_RowNew["ACIA_Use"]            = n_StepVal.ACIA_Use.ToString();

                    // ACIA Type
                    n_RowNew["ACIA_Type"]           = n_StepVal.ACIA_Type.ToString();

                    //+ MBT
                    //ACIA_Start_Delay
                    n_RowNew["MBT_Start_Signal"]    = n_StepVal.MBT_Start_Signal.ToString();

                    //ACIA_Current
                    n_RowNew["MBT_End_Signal"]      = n_StepVal.MBT_End_Signal.ToString();

                    //ACIA_Range
                    n_RowNew["MBT_I_Range"]         = n_StepVal.MBT_I_Range.ToString();

                    //ACIA_Density
                    n_RowNew["MBT_Density"]         = n_StepVal.MBT_Density.ToString();

                    //ACIA_Delay
                    n_RowNew["MBT_Delay"]           = n_StepVal.MBT_Delay.ToString();

                    //ACIA_Delay
                    n_RowNew["MBT_Skip_Cycle"]      = n_StepVal.MBT_Skip_Cycle.ToString();
                    //-

                    //+ MxZ
                    //ACIA_Delay
                    n_RowNew["MxZ_Start_Delay"]     = n_StepVal.MxZ_Start_Delay.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Current"]         = n_StepVal.MxZ_Current.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Density"]         = n_StepVal.MxZ_Density.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Delay"]           = n_StepVal.MxZ_Delay.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Range_Signal"]    = n_StepVal.MxZ_Range_Signal.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Single_Signal"]   = n_StepVal.MxZ_Single_Signal.ToString();
                    //-
                    //-

                    //Cut_Volt_Use
                    n_RowNew["Cut_Volt_Use"]        = n_StepVal.Cut_Volt_Use.ToString();

                    //+ Revision by LBG - 23.02.16 : Pattern 모드로 인한 전압 Cut-Off 상하한 설정 추가
                    ////Cut_Volt
                    //n_RowNew["Cut_Volt_Upper"] = n_StepVal.Cut_Volt.ToString();

                    //Cut_Volt
                    n_RowNew["Cut_Volt_Upper"]      = n_StepVal.Cut_Volt_Upper.ToString();

                    //Cut_Volt_Lower
                    n_RowNew["Cut_Volt_Lower"]      = n_StepVal.Cut_Volt_Lower.ToString();
                    //-

                    //Cut_Curr_Use
                    n_RowNew["Cut_Curr_Use"]        = n_StepVal.Cut_Curr_Use.ToString();

                    //Cut_Curr
                    n_RowNew["Cut_Curr"]            = n_StepVal.Cut_Curr.ToString();

                    //Cut_Time_Use
                    n_RowNew["Cut_Time_Use"]        = n_StepVal.Cut_Time_Use.ToString();

                    //Cut_Time_Hour
                    n_RowNew["Cut_Time_Hour"]       = n_StepVal.Cut_Time_Hour.ToString();

                    //Cut_Time_Min
                    n_RowNew["Cut_Time_Min"]        = n_StepVal.Cut_Time_Min.ToString();

                    //Cut_Time_Sec
                    n_RowNew["Cut_Time_Sec"]        = n_StepVal.Cut_Time_Sec.ToString();

                    //Cut_Capacity_Use
                    n_RowNew["Cut_Capacity_Use"]    = n_StepVal.Cut_Capacity_Use.ToString();

                    //Cut_Capacity_Q
                    n_RowNew["Cut_Capacity_Type"]   = n_StepVal.Cut_Capacity_Type.ToString();

                    //Cut_Capacity_E
                    n_RowNew["Cut_Capacity"]            = n_StepVal.Cut_Capacity.ToString();

                    //Cut_SOC_DOD_Type
                    n_RowNew["Cut_SOC_DOD_Type"]        = n_StepVal.Cut_SOC_DOD_Type.ToString();

                    //Cut_SOC_DOD_Use
                    n_RowNew["Cut_SOC_DOD_Use"]         = n_StepVal.Cut_SOC_DOD_Use.ToString();

                    //Cut_No_SOC_DOD
                    n_RowNew["Cut_No_SOC_DOD"]          = n_StepVal.Cut_No_SOC_DOD.ToString();

                    //Cut_Per_SOC_DOD
                    n_RowNew["Cut_Per_SOC_DOD"]         = n_StepVal.Cut_Per_SOC_DOD.ToString();

                    //+ Revision by LBG - 23.02.16 : Cut-Off 조건 추가
                    //Cut_Watt_Use
                    n_RowNew["Cut_Watt_Use"]            = n_StepVal.Cut_Watt_Use.ToString();

                    //Cut_Watt
                    n_RowNew["Cut_Watt"]                = n_StepVal.Cut_Watt.ToString();

                    //Cut_Power_Use
                    n_RowNew["Cut_Power_Use"]           = n_StepVal.Cut_Power_Use.ToString();

                    //Cut_Power
                    n_RowNew["Cut_Power"]               = n_StepVal.Cut_Power.ToString();

                    //Cut_CV_Time_Use
                    n_RowNew["Cut_CV_Time_Use"]         = n_StepVal.Cut_CV_Time_Use.ToString();

                    //Cut_CV_Time_Hour
                    n_RowNew["Cut_CV_Time_Hour"]        = n_StepVal.Cut_CV_Time_Hour.ToString();

                    //Cut_CV_Time_Min
                    n_RowNew["Cut_CV_Time_Min"]         = n_StepVal.Cut_CV_Time_Min.ToString();

                    //Cut_CV_Time_Sec
                    n_RowNew["Cut_CV_Time_Sec"]         = n_StepVal.Cut_CV_Time_Sec.ToString();
                    //-

                    //+ Revision by LBG - 230410 : Chamber 제어 조건 추가
                    //Chamber_Use
                    n_RowNew["Chamber_Use"]             = n_StepVal.Chamber_Use.ToString();

                    //Chamber_Target_Temp
                    n_RowNew["Chamber_Target_Temp"]     = n_StepVal.Chamber_Target_Temp.ToString();

                    ////Chamber_Target_Time
                    //n_RowNew["Chamber_Target_Time"]     = n_StepVal.Chamber_Target_Time.ToString();

                    //Chamber_Maintain_Use
                    n_RowNew["Chamber_Maintain_Use"]    = n_StepVal.Chamber_Maintain_Use.ToString();
                    //-

                    //+ Revision by LBG - 230410 : Chiller 제어 조건 추가
                    //Chiller_Use
                    n_RowNew["Chiller_Use"]             = n_StepVal.Chiller_Use.ToString();

                    //Chiller_Target_Temp
                    n_RowNew["Chiller_Target_Temp"]     = n_StepVal.Chiller_Target_Temp.ToString();

                    //Chiller_Target_LPM
                    n_RowNew["Chiller_Target_LPM"]      = n_StepVal.Chiller_Target_LPM.ToString();

                    ////Chiller_Target_Time
                    //n_RowNew["Chiller_Target_Time"]     = n_StepVal.Chiller_Target_Time.ToString();

                    //Chiller_Maintain_Use
                    n_RowNew["Chiller_Maintain_Use"]    = n_StepVal.Chiller_Maintain_Use.ToString();

                    ////Chiller_Maintain_Temp
                    //n_RowNew["Chiller_Maintain_Temp"]   = n_StepVal.Chiller_Maintain_Temp.ToString();
                    //-

                    //Cycle_Cnt
                    n_RowNew["Cycle_Cnt"]               = n_StepVal.Cycle_Cnt.ToString();

                    //Logging_Time_Use
                    n_RowNew["Logging_Time_Use"]        = n_StepVal.Logging_Time_Use.ToString();

                    //Logging_Time
                    n_RowNew["Logging_Time"]            = n_StepVal.Logging_Time.ToString();

                    //Logging_Time_Volt_Use
                    n_RowNew["Logging_Time_Volt_Use"]   = n_StepVal.Logging_Time_Volt_Use.ToString();

                    //Logging_Time_Volt
                    n_RowNew["Logging_Time_Volt"]       = n_StepVal.Logging_Time_Volt.ToString();

                    //Logging_Time_Curr_Use
                    n_RowNew["Logging_Time_Curr_Use"]   = n_StepVal.Logging_Time_Curr_Use.ToString();

                    //Logging_Time_Curr
                    n_RowNew["Logging_Time_Curr"]       = n_StepVal.Logging_Time_Curr.ToString();

                    //Logging_Time_Temp_Use
                    n_RowNew["Logging_Time_Temp_Use"]   = n_StepVal.Logging_Time_Temp_Use.ToString();

                    //Logging_Time_Temp
                    n_RowNew["Logging_Time_Temp"]       = n_StepVal.Logging_Time_Temp.ToString();

                    //+ Revision by LBG - 230410 : Step 안전 조건 추가
                    //Step_Safety_Volt_Use
                    n_RowNew["Step_Safety_Volt_Use"]    = n_StepVal.Step_Safety_Volt_Use.ToString();

                    //Step_Safety_Volt_Lower
                    n_RowNew["Step_Safety_Volt_Lower"]  = n_StepVal.Step_Safety_Volt_Lower.ToString();

                    //Step_Safety_Volt_Upper
                    n_RowNew["Step_Safety_Volt_Upper"]  = n_StepVal.Step_Safety_Volt_Upper.ToString();

                    //Step_Safety_Curr_Use
                    n_RowNew["Step_Safety_Curr_Use"]    = n_StepVal.Step_Safety_Curr_Use.ToString();

                    //Step_Safety_Curr_Lower
                    n_RowNew["Step_Safety_Curr_Lower"]  = n_StepVal.Step_Safety_Curr_Lower.ToString();

                    //Step_Safety_Curr_Upper
                    n_RowNew["Step_Safety_Curr_Upper"]  = n_StepVal.Step_Safety_Curr_Upper.ToString();

                    //Step_Safety_Capa_Use
                    n_RowNew["Step_Safety_Capa_Use"]    = n_StepVal.Step_Safety_Capa_Use.ToString();

                    //Step_Safety_Capa_Lower
                    n_RowNew["Step_Safety_Capa_Lower"]  = n_StepVal.Step_Safety_Capa_Lower.ToString();

                    //Step_Safety_Capa_Upper
                    n_RowNew["Step_Safety_Capa_Upper"]  = n_StepVal.Step_Safety_Capa_Upper.ToString();

                    //Step_Safety_Temp_Use
                    n_RowNew["Step_Safety_Temp_Use"]    = n_StepVal.Step_Safety_Temp_Use.ToString();

                    //Step_Safety_Temp_Lower
                    n_RowNew["Step_Safety_Temp_Lower"]  = n_StepVal.Step_Safety_Temp_Lower.ToString();

                    //Step_Safety_Temp_Upper
                    n_RowNew["Step_Safety_Temp_Upper"]  = n_StepVal.Step_Safety_Temp_Upper.ToString();
                    //-

                    //+ Move Step
                    // Move Step Volt
                    n_RowNew["Move_Step_Volt"]          = n_StepVal.Move_Step_Volt.ToString();

                    // Move Step Curr
                    n_RowNew["Move_Step_Curr"]          = n_StepVal.Move_Step_Curr.ToString();

                    // Move Step Time
                    n_RowNew["Move_Step_Time"]          = n_StepVal.Move_Step_Time.ToString();

                    // Move Step Capa
                    n_RowNew["Move_Step_Capa"]          = n_StepVal.Move_Step_Capa.ToString();

                    // Move Step Volt
                    n_RowNew["Move_Step_SOC_DOD"]       = n_StepVal.Move_Step_SOC_DOD.ToString();

                    //+ Add by LBG - 23.02.16 : 종료 조건 추가로 인한 Next Step 정보 추가
                    //Move_Step_Watt
                    //n_RowNew["Move_Step_Watt"]          = n_StepVal.Move_Step_Watt.ToString();

                    ////Move_Step_Power
                    //n_RowNew["Move_Step_Power"]         = n_StepVal.Move_Step_Power.ToString();

                    ////Move_Step_CV_Time
                    //n_RowNew["Move_Step_CV_Time"]       = n_StepVal.Move_Step_CV_Time.ToString();
                    //-
                    //-

                    //+ Add by LBG - 230426 : Cell Balance 설정 조건 추가
                    // AUX_Balancing_Volt_Lower
                    n_RowNew["AUX_Balancing_Volt_Lower"]        = n_StepVal.AUX_Balancing_Volt_Lower.ToString();
                    // AUX_Balancing_Volt_Upper
                    n_RowNew["AUX_Balancing_Volt_Upper"]        = n_StepVal.AUX_Balancing_Volt_Upper.ToString();
                    // AUX_Balancing_Volt_Dev_Start
                    n_RowNew["AUX_Balancing_Volt_Dev_Start"]    = n_StepVal.AUX_Balancing_Volt_Dev_Start.ToString();
                    // AUX_Balancing_Volt_Dev_End
                    n_RowNew["AUX_Balancing_Volt_Dev_End"]      = n_StepVal.AUX_Balancing_Volt_Dev_End.ToString();
                    // AUX_Balancing_Resistance
                    int n_iCell_Balancing_R_Type                = (int)n_StepVal.AUX_Balancing_Volt_R_Type;
                    n_RowNew["AUX_Balancing_Resistance"]        = n_iCell_Balancing_R_Type.ToString();
                    //-

                    //+ CAN Use
                    // CAN_USE
                    n_RowNew["CAN_USE"]                         = n_StepVal.CAN_USE.ToString();
                    n_RowNew["CAN_File"]                        = n_StepVal.CAN_File;

                    // CAN_INDEX
                    if (n_StepVal.CAN_INDEX != null && n_StepVal.CAN_INDEX.Count > 0)
                    {
                        n_RowNew["CAN_INDEX"] = string.Join(",", n_StepVal.CAN_INDEX.ConvertAll<string>(x => x.ToString()).ToArray());
                    }
                    else
                    {
                        n_RowNew["CAN_INDEX"] = "";
                    }
                    //-
                    // CAN_POWER_USE
                    n_RowNew["CAN_POWER_USE"] = n_StepVal.CAN_POWER_USE.ToString();

                    // CAN_POWER_VOLT
                    n_RowNew["CAN_POWER_VOLT"] = n_StepVal.CAN_POWER_VOLT.ToString();

                    //+ AUX Use
                    // AUX_USE
                    n_RowNew["AUX_USE"]                 = n_StepVal.AUX_USE.ToString();
                    n_RowNew["AUX_File"]                = n_StepVal.AUX_File;

                    // AUX_V_INDEX
                    if (n_StepVal.AUX_V_INDEX != null && n_StepVal.AUX_V_INDEX.Count > 0)
                    {
                        n_RowNew["AUX_V_INDEX"] = string.Join(",", n_StepVal.AUX_V_INDEX.ConvertAll<string>(x => x.ToString()).ToArray());
                    }
                    else
                    {
                        n_RowNew["AUX_V_INDEX"] = "";
                    }

                    // AUX_T_INDEX
                    if (n_StepVal.AUX_T_INDEX != null && n_StepVal.AUX_T_INDEX.Count > 0)
                    {
                        n_RowNew["AUX_T_INDEX"] = string.Join(",", n_StepVal.AUX_T_INDEX.ConvertAll<string>(x => x.ToString()).ToArray());
                    }
                    else
                    {
                        n_RowNew["AUX_T_INDEX"] = "";
                    }
                    //-

                    m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Add(n_RowNew);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }
            }
            //-

            //+ MDBC_Info
            if (MDBC_List != null && MDBC_List.Count > 0)
            {
                if(!m_dsRecipe.Tables.Contains(m_sTable_NM_MDBC))
                {
                    DataTable n_dtMDBC_Info = new DataTable(m_sTable_NM_MDBC);

                    DataColumn[] n_Cols =
                    {
                          new DataColumn("File_Name")
                        , new DataColumn("Step_Index")
                        , new DataColumn("Signal_Name")
                        , new DataColumn("Signal_Addr")
                        , new DataColumn("Signal_SBit")
                        , new DataColumn("Signal_Size")
                        , new DataColumn("Signal_ByteOrder")
                        , new DataColumn("Signal_Type")
                        , new DataColumn("Signal_Factor")
                        , new DataColumn("Signal_Offset")
                        , new DataColumn("Signal_Min")
                        , new DataColumn("Signal_Max")
                        , new DataColumn("Signal_Unit")
                        , new DataColumn("Signal_Comment")
                        , new DataColumn("CAN_Safty_Upper")
                        , new DataColumn("CAN_Safty_Lower")
                        , new DataColumn("CAN_Cut_Upper")
                        , new DataColumn("CAN_Cut_Lower")
                        , new DataColumn("CODE_NO")
                        , new DataColumn("CODE_Name")
                        , new DataColumn("CODE_Desc")
                    };

                    n_dtMDBC_Info.Columns.AddRange(n_Cols);
                    n_dtMDBC_Info.AcceptChanges();

                    m_dsRecipe.Tables.Add(n_dtMDBC_Info);
                    m_dsRecipe.AcceptChanges();
                }
                else
                {
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("File_Name"))         {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("File_Name");           }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Step_Index"))        {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Step_Index");          }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Name"))       {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Name");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Addr"))       {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Addr");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_SBit"))       {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_SBit");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Size"))       {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Size");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_ByteOrder"))  {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_ByteOrder");    }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Type"))       {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Type");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Factor"))     {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Factor");       }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Offset"))     {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Offset");       }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Min"))        {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Min");          }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Max"))        {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Max");          }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Unit"))       {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Unit");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("Signal_Comment"))    {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("Signal_Comment");      }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CAN_Safty_Upper"))   {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("CAN_Safty_Upper");     }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CAN_Safty_Lower"))   {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("CAN_Safty_Lower");     }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CAN_Cut_Upper"))     {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("CAN_Cut_Upper");       }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CAN_Cut_Lower"))     {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("CAN_Cut_Lower");       }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CODE_NO"))           {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("CODE_NO");             }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CODE_Name"))         {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("CODE_Name");           }
                    if (!m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Contains("CODE_Desc"))         {   m_dsRecipe.Tables[m_sTable_NM_MDBC].Columns.Add("CODE_Desc");           }
                }

                if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Count > 0)
                {
                    m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Clear();
                    m_dsRecipe.Tables[m_sTable_NM_MDBC].AcceptChanges();
                }

                List<int> n_iKeys = MDBC_List.Keys.ToList();

                for (int i = 0; i < n_iKeys.Count; i++)
                {
                    for (int k = 0; k < MDBC_List[n_iKeys[i]].Count; k++)
                    {
                        MDBC_Info n_MDBCVal = MDBC_List[n_iKeys[i]][k];

                        DataRow n_RowNew = m_dsRecipe.Tables[m_sTable_NM_MDBC].NewRow();

                        n_RowNew["File_Name"]           = n_MDBCVal.File_Name;                      // File_Name
                        n_RowNew["Step_Index"]          = n_MDBCVal.Step_Index;                     // Step_Index
                        n_RowNew["CAN_Use"]             = n_MDBCVal.CAN_Use;                        // CAN_Use
                        n_RowNew["Signal_Name"]         = n_MDBCVal.Signal_Name;                    // Signal_Name
                        n_RowNew["Signal_Addr"]         = n_MDBCVal.Signal_Addr;                    // Signal_Addr
                        n_RowNew["Signal_SBit"]         = n_MDBCVal.Signal_SBit.ToString();         // Signal_SBit
                        n_RowNew["Signal_Size"]         = n_MDBCVal.Signal_Size.ToString();         // Signal_Size
                        n_RowNew["Signal_ByteOrder"]    = n_MDBCVal.Signal_ByteOrder;               // Signal_ByteOrder
                        n_RowNew["Signal_Type"]         = n_MDBCVal.Signal_Type;                    // Signal_Type
                        n_RowNew["Signal_Factor"]       = n_MDBCVal.Signal_Factor.ToString();       // Signal_Factor
                        n_RowNew["Signal_Offset"]       = n_MDBCVal.Signal_Offset.ToString();       // Signal_Offset
                        n_RowNew["Signal_Min"]          = n_MDBCVal.Signal_Min.ToString();          // Signal_Min
                        n_RowNew["Signal_Max"]          = n_MDBCVal.Signal_Max.ToString();          // Signal_Max
                        n_RowNew["Signal_Unit"]         = n_MDBCVal.Signal_Unit.ToString();         // Signal_Unit
                        n_RowNew["Signal_Comment"]      = n_MDBCVal.Signal_Comment;                 // Signal_Comment

                        n_RowNew["CAN_Safty_Upper"]     = n_MDBCVal.CAN_Safty_Upper.ToString();     // CAN_Safty_Upper
                        n_RowNew["CAN_Safty_Lower"]     = n_MDBCVal.CAN_Safty_Lower.ToString();     // CAN_Safty_Lower
                        n_RowNew["CAN_Cut_Upper"]       = n_MDBCVal.CAN_Cut_Upper.ToString();       // CAN_Cut_Upper
                        n_RowNew["CAN_Cut_Lower"]       = n_MDBCVal.CAN_Cut_Lower.ToString();       // CAN_Cut_Lower

                        n_RowNew["CODE_NO"]             = n_MDBCVal.CODE_NO.ToString();             // CODE_NO
                        n_RowNew["CODE_Name"]           = n_MDBCVal.CODE_Name;                      // CODE_Name
                        n_RowNew["CODE_Desc"]           = n_MDBCVal.CODE_Desc;                      // CODE_Desc

                        m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Add(n_RowNew);
                        m_dsRecipe.Tables[m_sTable_NM_MDBC].AcceptChanges();
                    }
                }
            }
            //-

            //+ AUX Voltage Info
            if (AUX_Volt_List != null && AUX_Volt_List.Count > 0)
            {
                if(!m_dsRecipe.Tables.Contains(m_sTable_NM_AUX_V))
                {
                    DataTable n_dtAUX_V_Info = new DataTable(m_sTable_NM_AUX_V);

                    DataColumn[] n_Cols =
                    {
                          new DataColumn("AUX_V_Use")
                        , new DataColumn("AUX_V_File")
                        , new DataColumn("AUX_V_Step_Index")
                        , new DataColumn("AUX_V_Index")
                        , new DataColumn("AUX_V_Name")
                        , new DataColumn("AUX_V_Upper")
                        , new DataColumn("AUX_V_Lower")
                        , new DataColumn("AUX_V_Step")
                        , new DataColumn("AUX_V_Balance")
                    };

                    n_dtAUX_V_Info.Columns.AddRange(n_Cols);
                    n_dtAUX_V_Info.AcceptChanges();

                    m_dsRecipe.Tables.Add(n_dtAUX_V_Info);
                    m_dsRecipe.AcceptChanges();
                }
                else
                {
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Use"))         {   m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Add("AUX_V_Use");           }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_File"))        {   m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Add("AUX_V_File");          }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Step_Index"))  {   m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Add("AUX_V_Step_Index");    }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Index"))       {   m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Add("AUX_V_Index");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Name"))        {   m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Add("AUX_V_Name");          }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Upper"))       {   m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Add("AUX_V_Upper");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Lower"))       {   m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Add("AUX_V_Lower");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Step"))        {   m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Add("AUX_V_Step");          }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Contains("AUX_V_Balance"))     {   m_dsRecipe.Tables[m_sTable_NM_AUX_V].Columns.Add("AUX_V_Balance");       }

                    m_dsRecipe.Tables[m_sTable_NM_AUX_V].AcceptChanges();
                }

                if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Count > 0)
                {
                    m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Clear();
                    m_dsRecipe.Tables[m_sTable_NM_AUX_V].AcceptChanges();
                }

                List<int>n_Keys_List = AUX_Volt_List.Keys.ToList();
                for (int i = 0; i < n_Keys_List.Count; i++)
                {
                    for(int k = 0; k < AUX_Volt_List[n_Keys_List[i]].Count; k++)
                    {
                        AUX_Volt_Recipe n_AUX_V_Info = AUX_Volt_List[n_Keys_List[i]][k];

                        DataRow n_RowNew = m_dsRecipe.Tables[m_sTable_NM_AUX_V].NewRow();

                        n_RowNew["AUX_V_Use"]           = n_AUX_V_Info.AUX_V_Recipe_Use.ToString();
                        n_RowNew["AUX_V_File"]          = n_AUX_V_Info.AUX_V_Recipe_File;
                        n_RowNew["AUX_V_Step_Index"]    = n_AUX_V_Info.AUX_V_Recipe_Step_Index.ToString();
                        n_RowNew["AUX_V_Index"]         = n_AUX_V_Info.AUX_V_Recipe_Idx.ToString();
                        n_RowNew["AUX_V_Name"]          = n_AUX_V_Info.AUX_V_Recipe_Name;
                        n_RowNew["AUX_V_Upper"]         = n_AUX_V_Info.AUX_V_Recipe_Upper.ToString();
                        n_RowNew["AUX_V_Lower"]         = n_AUX_V_Info.AUX_V_Recipe_Lower.ToString();
                        n_RowNew["AUX_V_Step"]          = n_AUX_V_Info.AUX_V_Recipe_Step.ToString();
                        n_RowNew["AUX_V_Balance"]       = n_AUX_V_Info.AUX_V_Recipe_Balance.ToString();

                        m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Add(n_RowNew);
                        m_dsRecipe.Tables[m_sTable_NM_AUX_V].AcceptChanges();
                    }
                }
            }
            //-

            //+ AUX Temperature Info
            if (AUX_Temp_List != null && AUX_Temp_List.Count > 0)
            {
                if(!m_dsRecipe.Tables.Contains(m_sTable_NM_AUX_T))
                {
                    DataTable n_dtAUX_T_Info = new DataTable(m_sTable_NM_AUX_T);

                    DataColumn[] n_Cols =
                    {
                          new DataColumn("AUX_T_Use")
                        , new DataColumn("AUX_T_File")
                        , new DataColumn("AUX_T_Step_Index")
                        , new DataColumn("AUX_T_Index")
                        , new DataColumn("AUX_T_Name")
                        , new DataColumn("AUX_T_Upper")
                        , new DataColumn("AUX_T_Lower")
                        , new DataColumn("AUX_T_Step")
                    };

                    n_dtAUX_T_Info.Columns.AddRange(n_Cols);
                    n_dtAUX_T_Info.AcceptChanges();

                    m_dsRecipe.Tables.Add(n_dtAUX_T_Info);
                    m_dsRecipe.AcceptChanges();
                }
                else
                {
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Use"))         {   m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Add("AUX_T_Use");           }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_File"))        {   m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Add("AUX_T_File");          }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Step_Index"))  {   m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Add("AUX_T_Step_Index");    }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Index"))       {   m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Add("AUX_T_Index");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Name"))        {   m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Add("AUX_T_Name");          }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Upper"))       {   m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Add("AUX_T_Upper");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Lower"))       {   m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Add("AUX_T_Lower");         }
                    if (!m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Contains("AUX_T_Step"))        {   m_dsRecipe.Tables[m_sTable_NM_AUX_T].Columns.Add("AUX_T_Step");          }

                    m_dsRecipe.Tables[m_sTable_NM_AUX_T].AcceptChanges();
                }

                if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Count > 0)
                {
                    m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Clear();
                    m_dsRecipe.Tables[m_sTable_NM_AUX_T].AcceptChanges();
                }

                List<int> n_Keys_List = AUX_Temp_List.Keys.ToList();
                for (int i = 0; i < n_Keys_List.Count; i++)
                {
                    for(int k = 0; k < AUX_Temp_List[n_Keys_List[i]].Count; k++)
                    {
                        AUX_Temp_Recipe n_AUX_T_Info = AUX_Temp_List[n_Keys_List[i]][k];

                        DataRow n_RowNew = m_dsRecipe.Tables[m_sTable_NM_AUX_T].NewRow();

                        n_RowNew["AUX_T_Use"]           = n_AUX_T_Info.AUX_T_Recipe_Use.ToString();
                        n_RowNew["AUX_T_File"]          = n_AUX_T_Info.AUX_T_Recipe_File;
                        n_RowNew["AUX_T_Step_Index"]    = n_AUX_T_Info.AUX_T_Recipe_Step_Index.ToString();
                        n_RowNew["AUX_T_Index"]         = n_AUX_T_Info.AUX_T_Recipe_Idx.ToString();
                        n_RowNew["AUX_T_Name"]          = n_AUX_T_Info.AUX_T_Recipe_Name;
                        n_RowNew["AUX_T_Upper"]         = n_AUX_T_Info.AUX_T_Recipe_Upper.ToString();
                        n_RowNew["AUX_T_Lower"]         = n_AUX_T_Info.AUX_T_Recipe_Lower.ToString();
                        n_RowNew["AUX_T_Step"]          = n_AUX_T_Info.AUX_T_Recipe_Step.ToString();

                        m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Add(n_RowNew);
                        m_dsRecipe.Tables[m_sTable_NM_AUX_T].AcceptChanges();
                    }
                }
            }
            //-
            m_dsRecipe.WriteXml(n_sFile_Path);
        }

        //+ 사용 안함
        private void Init_Table()
        {
            //+ Basic Info
            DataTable n_Basic_Info = new DataTable("Basic_Info");
            DataColumn[] n_Basic_Col = new DataColumn[]
            {
                new DataColumn("Group_Name", typeof(string)),
                new DataColumn("Schedule_Name", typeof(string)),
                new DataColumn("Cycle_Count", typeof(string)),
            };
            n_Basic_Info.Columns.AddRange(n_Basic_Col);
            n_Basic_Info.AcceptChanges();
            //-

            //+ Safety_Info
            DataTable n_Safety_Info = new DataTable("Safety_Info");
            DataColumn[] n_Safety_Col = new DataColumn[]
            {
                new DataColumn("Volt_Min", typeof(string)),
                new DataColumn("Volt_Max", typeof(string)),
                new DataColumn("Curr_Min", typeof(string)),
                new DataColumn("Cruu_Max", typeof(string)),
                new DataColumn("Temp_Min", typeof(string)),
                new DataColumn("Temp_Max", typeof(string)),
                new DataColumn("DaqV_Min", typeof(string)),
                new DataColumn("DaqV_Max", typeof(string)),
                new DataColumn("DaqT_Min", typeof(string)),
                new DataColumn("DaqT_Max", typeof(string)),
                new DataColumn("BMSs_Min", typeof(string)),
                new DataColumn("BMSs_Max", typeof(string)),
                new DataColumn("BMSv_Min", typeof(string)),
                new DataColumn("BMSv_Max", typeof(string)),
                new DataColumn("BMSt_Min", typeof(string)),
                new DataColumn("BMSt_Max", typeof(string))
            };
            n_Safety_Info.Columns.AddRange(n_Safety_Col);
            n_Safety_Info.AcceptChanges();
            //-

            //+ Step_Info
            DataTable n_Step_Info = new DataTable("Step_Info");
            DataColumn[] n_Step_Col = new DataColumn[]
            {
                new DataColumn("Step_No",           typeof(string)),
                new DataColumn("Step_Type",         typeof(string)),
                new DataColumn("Step_Mode",         typeof(string)),
                new DataColumn("Work_CV",           typeof(string)),
                new DataColumn("Work_CC",           typeof(string)),
                new DataColumn("Work_Pattern",      typeof(string)),
                new DataColumn("ACIA_Start_Delay",  typeof(string)),
                new DataColumn("ACIA_Current",      typeof(string)),
                new DataColumn("ACIA_Range",        typeof(string)),
                new DataColumn("ACIA_Density",      typeof(string)),
                new DataColumn("ACIA_Delay",        typeof(string)),
                new DataColumn("Cut_Volt_Upper",          typeof(string)),
                new DataColumn("Cut_Curr",          typeof(string)),
                new DataColumn("Cut_Time_Hour",     typeof(string)),
                new DataColumn("Cut_Time_Min",      typeof(string)),
                new DataColumn("Cut_Time_Sec",      typeof(string)),
                new DataColumn("Cut_Capacity",      typeof(string)),
                new DataColumn("Cut_No_SOC_DOD",    typeof(string)),
                new DataColumn("Cut_Per_SOC_DOD",   typeof(string)),
                new DataColumn("Cycle_Log_Time",    typeof(string))
            };
            n_Step_Info.Columns.AddRange(n_Step_Col);
            n_Step_Info.AcceptChanges();
            //-

            //+ Safety_Info
            DataTable n_MDBC_Info = new DataTable("MDBC_Info");
            DataColumn[] n_MDBC_Col = new DataColumn[]
            {
                new DataColumn("CAN_USE",           typeof(string)),
                new DataColumn("CAN_MDBC_Path",     typeof(string)),
                new DataColumn("CAN_Safty_Upper",   typeof(string)),
                new DataColumn("CAN_Safty_Lower",   typeof(string)),
                new DataColumn("CAN_Cut_Upper",     typeof(string)),
                new DataColumn("CAN_Cut_Lower",     typeof(string)),
                new DataColumn("CODE_NO",           typeof(string)),
                new DataColumn("CODE_Name",         typeof(string)),
                new DataColumn("CODE_Desc",         typeof(string))
            };
            n_MDBC_Info.Columns.AddRange(n_MDBC_Col);
            n_MDBC_Info.AcceptChanges();
            //-

            m_dsRecipe = new DataSet("Recipe_Data");

            m_dsRecipe.Tables.Add(n_Basic_Info);
            m_dsRecipe.Tables.Add(n_Safety_Info);
            m_dsRecipe.Tables.Add(n_Step_Info);
            m_dsRecipe.Tables.Add(n_MDBC_Info);

            m_dsRecipe.AcceptChanges();
        }
        //-
    }
}