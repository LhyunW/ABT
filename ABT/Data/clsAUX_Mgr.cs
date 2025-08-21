using System.Collections.Generic;

using System.Data;
using System.IO;

namespace ABT
{
    class clsAUX_Mgr
    {
        string m_App_Start_Path;
        string m_Set_File_Path;

        DataSet m_CurDataSet;

        public List<AUX_Info_Volt> m_AUX_V_Info;   // Dic Key : CH No, List : Data
        public List<AUX_Info_Temp> m_AUX_T_Info;   // Dic Key : CH No, List : Data

        public clsAUX_Mgr()
        {
            m_AUX_V_Info = new List<AUX_Info_Volt>();
            m_AUX_T_Info = new List<AUX_Info_Temp>();

            m_App_Start_Path = string.Empty;
            m_Set_File_Path = string.Empty;
        }

        public void Load_AUX_Set(string n_sFile_Path)
        {
            m_Set_File_Path = n_sFile_Path;
            //+ 설정 파일 읽기
            if (!File.Exists(n_sFile_Path))
            {
                // 설정 파일이 없을 경우 해당 경로에 Define된 초기 파일 복사
                string n_Define_Path = m_App_Start_Path + "\\Define\\Define_AUX_Set.xml";
                File.Copy(n_Define_Path, m_Set_File_Path);
            }

            m_CurDataSet = new DataSet();
            m_CurDataSet.ReadXml(m_Set_File_Path);
            //-

            int n_iRead_VAl = -1;
            float n_fRead_VAl = -1;

            if (m_CurDataSet != null && m_CurDataSet.Tables.Count > 0)
            {
                //+ AUX Voltage Load
                if (m_CurDataSet.Tables.Contains(AUX_Set_Table.m_tb_Name_Volt))
                {
                    int n_iRow_Cnt = m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].Rows.Count;

                    if (n_iRow_Cnt > 0)
                    {
                         for (int i = 0; i < n_iRow_Cnt; i++)
                        {
                            AUX_Info_Volt n_Info = new AUX_Info_Volt();
                            n_Info.Reset();

                            int.TryParse(m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].Rows[i][0].ToString(), out n_iRead_VAl);
                            n_Info.AUX_V_Idx = n_iRead_VAl;
                            n_iRead_VAl = -1;
                            n_Info.AUX_V_Name = m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].Rows[i][1].ToString();
                            float.TryParse(m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].Rows[i][2].ToString(), out n_fRead_VAl);
                            n_Info.AUX_V_Upper = n_fRead_VAl;
                            n_fRead_VAl = -1;
                            float.TryParse(m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].Rows[i][3].ToString(), out n_fRead_VAl);
                            n_Info.AUX_V_Lower = n_fRead_VAl;
                            n_fRead_VAl = -1;

                            m_AUX_V_Info.Add(n_Info);
                        }
                    }
                }
                //-

                //+ AUX Temperature Load
                if (m_CurDataSet.Tables.Contains(AUX_Set_Table.m_tb_Name_Temp))
                {
                    if (m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].Rows.Count > 0)
                    {
                        int n_iRow_Cnt = m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].Rows.Count;

                        if (n_iRow_Cnt > 0)
                        {
                            for (int i = 0; i < n_iRow_Cnt; i++)
                            {
                                AUX_Info_Temp n_Info = new AUX_Info_Temp();
                                n_Info.Reset();

                                int.TryParse(m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].Rows[i][0].ToString(), out n_iRead_VAl);
                                n_Info.AUX_T_Idx = n_iRead_VAl;
                                n_iRead_VAl = -1;
                                n_Info.AUX_T_Name = m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].Rows[i][1].ToString();
                                float.TryParse(m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].Rows[i][2].ToString(), out n_fRead_VAl);
                                n_Info.AUX_T_Upper = n_fRead_VAl;
                                n_fRead_VAl = -1;
                                float.TryParse(m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].Rows[i][3].ToString(), out n_fRead_VAl);
                                n_Info.AUX_T_Lower = n_fRead_VAl;
                                n_fRead_VAl = -1;

                                m_AUX_T_Info.Add(n_Info);
                            }
                        }
                    }
                }
                //-
            }
        }

        public void Save_AUX_Set(string n_sFile_Path)
        {
            if (m_CurDataSet != null && m_CurDataSet.Tables.Count > 0)
            {
                //+ AUX Voltage Load
                if (m_CurDataSet.Tables.Contains(AUX_Set_Table.m_tb_Name_Volt))
                {
                    if (m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].Rows.Clear();
                        m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].AcceptChanges();
                    }

                    for (int i = 0; i < m_AUX_V_Info.Count; i++)
                    {
                        AUX_Info_Volt n_Info = m_AUX_V_Info[i];

                        DataRow n_Row = m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].NewRow();

                        n_Row[0] = n_Info.AUX_V_Idx.ToString();
                        n_Row[1] = n_Info.AUX_V_Name;
                        n_Row[2] = n_Info.AUX_V_Upper.ToString();
                        n_Row[3] = n_Info.AUX_V_Lower.ToString();

                        m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].Rows.Add(n_Row);
                        m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Volt].AcceptChanges();
                    }
                }
                //-

                //+ AUX Temperature Load
                if (m_CurDataSet.Tables.Contains(AUX_Set_Table.m_tb_Name_Temp))
                {
                    if (m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].Rows.Clear();
                        m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].AcceptChanges();
                    }

                    for (int i = 0; i < m_AUX_T_Info.Count; i++)
                    {
                        AUX_Info_Temp n_Info = m_AUX_T_Info[i];

                        DataRow n_Row = m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].NewRow();

                        n_Row[0] = n_Info.AUX_T_Idx.ToString();
                        n_Row[1] = n_Info.AUX_T_Name;
                        n_Row[2] = n_Info.AUX_T_Upper.ToString();
                        n_Row[3] = n_Info.AUX_T_Lower.ToString();

                        m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].Rows.Add(n_Row);
                        m_CurDataSet.Tables[AUX_Set_Table.m_tb_Name_Temp].AcceptChanges();
                    }
                }
                //-

                m_CurDataSet.WriteXml(m_Set_File_Path);
            }
        }
    }
}
