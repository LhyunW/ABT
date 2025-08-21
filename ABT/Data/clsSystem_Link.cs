using System.Collections.Generic;

using System.Data;
using System.IO;

namespace ABT
{
    public class clsSystem_Link
    {
        string m_App_Start_Path;
        string m_Set_File_Path;

        clsSystem_Setting m_SysSet;

        DataSet m_CurDataSet;

        const string m_tb_Sys_Link = "Link_Info";

        public string FILE_PATH
        {
            get { return m_Set_File_Path; }
            set { m_Set_File_Path = value; }
        }

        public Dictionary<int, Sys_Link> m_Link_Info;

        bool m_bFile_New;

        public clsSystem_Link(string n_sApp_Start_Path, clsSystem_Setting n_SysSet)
        {
            m_App_Start_Path = n_sApp_Start_Path;
            m_Set_File_Path = n_sApp_Start_Path + "\\System_Link.xml";

            m_bFile_New = false;

            m_SysSet = n_SysSet;

            m_Link_Info = new Dictionary<int, Sys_Link>();

            Load_System_Link();
        }

        private void Load_System_Link()
        {
            //+ 설정 파일 읽기
            if (!File.Exists(m_Set_File_Path))
            {
                // 설정 파일이 없을 경우 해당 경로에 Define된 초기 파일 복사
                string n_Define_Path = m_App_Start_Path + "\\Define\\Define_System_Link.xml";
                File.Copy(n_Define_Path, m_Set_File_Path);

                m_bFile_New = true;
            }

            m_CurDataSet = new DataSet();
            m_CurDataSet.ReadXml(m_Set_File_Path);
            //-

            int n_iCH_Cnt = 0;

            for (int i = 0; i < m_SysSet.m_Sys_BD.Count; i++)
            {
                n_iCH_Cnt += m_SysSet.m_Sys_BD[i].BD_CH_Cnt;
            }

            if (m_CurDataSet.Tables.Contains(m_tb_Sys_Link) && m_CurDataSet.Tables[m_tb_Sys_Link].Rows.Count == n_iCH_Cnt && !m_bFile_New)
            {
                //+ Link 설정 Load
                for (int i = 0; i < m_CurDataSet.Tables[m_tb_Sys_Link].Rows.Count; i++)
                {
                    Sys_Link n_Sys_Link = new Sys_Link();

                    if (!bool.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[0].ToString(), out n_Sys_Link.Use))     { n_Sys_Link.Use    = false; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[1].ToString(), out n_Sys_Link.No))       { n_Sys_Link.No     = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[2].ToString(), out n_Sys_Link.BD_No))    { n_Sys_Link.BD_No  = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[3].ToString(), out n_Sys_Link.BD_CH))    { n_Sys_Link.BD_CH  = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[4].ToString(), out n_Sys_Link.DAQ_No))   { n_Sys_Link.DAQ_No = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[5].ToString(), out n_Sys_Link.DMM_No))   { n_Sys_Link.DMM_No = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[6].ToString(), out n_Sys_Link.Ins_No))   { n_Sys_Link.Ins_No = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[7].ToString(), out n_Sys_Link.DAU_No))   { n_Sys_Link.DAU_No = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[8].ToString(), out n_Sys_Link.BMS_No))   { n_Sys_Link.BMS_No = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[9].ToString(), out n_Sys_Link.MCZ_No))   { n_Sys_Link.MCZ_No = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[10].ToString(), out n_Sys_Link.MBT_No))  { n_Sys_Link.MBT_No = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[11].ToString(), out n_Sys_Link.MUX_No))  { n_Sys_Link.MUX_No = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[12].ToString(), out n_Sys_Link.MUX_CH))  { n_Sys_Link.MUX_CH = -1; }

                    //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[13].ToString(), out n_Sys_Link.Chamber_No)) { n_Sys_Link.Chamber_No = -1; }
                    if (!int.TryParse(m_CurDataSet.Tables[m_tb_Sys_Link].Rows[i].ItemArray[14].ToString(), out n_Sys_Link.Chiller_No)) { n_Sys_Link.Chiller_No = -1; }
                    //-

                    m_Link_Info.Add(i, n_Sys_Link);
                }
                //-
            }
            else
            {
                New_System_Link();
            }
        }

        private void New_System_Link()
        {
            int n_iNo = 0;

            for (int i = 0; i < m_SysSet.m_Sys_BD.Count; i++)
            {
                for(int k = 0; k < m_SysSet.m_Sys_BD[i].BD_CH_Cnt; k++)
                {
                    Sys_Link n_Sys_Link = new Sys_Link();
                    n_Sys_Link.No = n_iNo;
                    n_Sys_Link.BD_No = i;
                    n_Sys_Link.BD_CH = k;

                    m_Link_Info.Add(n_iNo, n_Sys_Link);
                    n_iNo++;
                }
            }
        }

        public void Save_System_Link()
        {
            if (m_CurDataSet.Tables[m_tb_Sys_Link] != null)
            {
                if (m_CurDataSet.Tables[m_tb_Sys_Link].Rows.Count > 0)
                {
                    m_CurDataSet.Tables[m_tb_Sys_Link].Rows.Clear();
                    m_CurDataSet.Tables[m_tb_Sys_Link].AcceptChanges();
                }

                for (int i = 0; i < m_Link_Info.Count; i++)
                {
                    Sys_Link n_Sys_Link = m_Link_Info[i];

                    DataRow n_Row = m_CurDataSet.Tables[m_tb_Sys_Link].NewRow();

                    n_Row[0] =  n_Sys_Link.Use.ToString();
                    n_Row[1] =  n_Sys_Link.No.ToString();
                    n_Row[2] =  n_Sys_Link.BD_No.ToString();
                    n_Row[3] =  n_Sys_Link.BD_CH.ToString();
                    n_Row[4] =  n_Sys_Link.DAQ_No.ToString();
                    n_Row[5] =  n_Sys_Link.DMM_No.ToString();
                    n_Row[6] =  n_Sys_Link.Ins_No.ToString();
                    n_Row[7] =  n_Sys_Link.DAU_No.ToString();
                    n_Row[8] =  n_Sys_Link.BMS_No.ToString();
                    n_Row[9] =  n_Sys_Link.MCZ_No.ToString();
                    n_Row[10] = n_Sys_Link.MBT_No.ToString();
                    n_Row[11] = n_Sys_Link.MUX_No.ToString();
                    n_Row[12] = n_Sys_Link.MUX_CH.ToString();

                    //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                    n_Row[13] = n_Sys_Link.Chamber_No.ToString();
                    n_Row[14] = n_Sys_Link.Chiller_No.ToString();
                    //-

                    m_CurDataSet.Tables[m_tb_Sys_Link].Rows.Add(n_Row);
                    m_CurDataSet.Tables[m_tb_Sys_Link].AcceptChanges();
                }

                m_CurDataSet.WriteXml(m_Set_File_Path);
            }
        }

        public int Get_MUX_Index(int n_iCH_No, out int n_iMUX_CH)
        {
            int n_iRet_Idx = -1;
            n_iMUX_CH = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].MUX_No;
                    n_iMUX_CH = m_Link_Info[n_iCH_No].MUX_CH;
                }
            }
            catch { }

            return n_iRet_Idx;
        }

        public int Get_MBT_Index(int n_iCH_No)
        {
            int n_iRet_Idx = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].MBT_No;
                }
            }
            catch { }

            return n_iRet_Idx;
        }

        public int Get_MxZ_Index(int n_iCH_No)
        {
            int n_iRet_Idx = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].MCZ_No;
                }
            }
            catch { }

            return n_iRet_Idx;
        }

        public int Get_DAU_Index(int n_iCH_No)
        {
            int n_iRet_Idx = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].DAU_No;
                }
            }
            catch { }

            return n_iRet_Idx;
        }

        public int Get_DAQ_Index(int n_iCH_No)
        {
            int n_iRet_Idx = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].DAQ_No;
                }
            }
            catch { }

            return n_iRet_Idx;
        }

        public int Get_DMM_Index(int n_iCH_No)
        {
            int n_iRet_Idx = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].DMM_No;
                }
            }
            catch { }

            return n_iRet_Idx;
        }

        public int Get_BMS_Index(int n_iCH_No)
        {
            int n_iRet_Idx = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].BMS_No;
                }
            }
            catch { }

            return n_iRet_Idx;
        }

        public int Get_Ins_Index(int n_iCH_No)
        {
            int n_iRet_Idx = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].Ins_No;
                }
            }
            catch { }

            return n_iRet_Idx;
        }

        //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
        public int Get_Chamber_Index(int n_iCH_No)
        {
            int n_iRet_Idx = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].Chamber_No;
                }
            }
            catch { }

            return n_iRet_Idx;
        }

        public int Get_Chiller_Index(int n_iCH_No)
        {
            int n_iRet_Idx = -1;

            try
            {
                if (m_Link_Info != null && m_Link_Info.Count > 0)
                {
                    n_iRet_Idx = m_Link_Info[n_iCH_No].Chiller_No;
                }
            }
            catch { }

            return n_iRet_Idx;
        }
        //-
    }
}
