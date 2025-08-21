using System.Collections.Generic;

using System.Data;
using System.IO;

namespace ABT
{
    public class clsSystem_Setting
    {
        string m_App_Start_Path;
        string m_Set_File_Path;

        public DataSet m_CurDataSet;

        public bool m_bUse_BD;
        public bool m_bUse_DAQ;
        public bool m_bUse_DMM;
        public bool m_bUse_Ins;
        public bool m_bUse_DAU;
        public bool m_bUse_BMS;
        public bool m_bUse_MCZ;
        public bool m_bUse_MBT;
        public bool m_bUse_MUX;

        //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
        public bool m_bUse_Chamber;
        public bool m_bUse_Chiller;
        //-

        public List<Sys_Set_BD>        m_Sys_BD;
        public List<Sys_Set_DAQ>       m_Sys_DAQ;
        public List<Sys_Set_DMM>       m_Sys_DMM;
        public List<Sys_Set_Insulate>  m_Sys_Ins;
        public List<Sys_Set_DAU>       m_Sys_DAU;
        public List<Sys_Set_BMS>       m_Sys_BMS;
        public List<Sys_Set_MCZ>       m_Sys_MCZ;
        public List<Sys_Set_MBT>       m_Sys_MBT;
        public List<Sys_Set_MUX>       m_Sys_MUX;

        //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
        public List<Sys_Set_Chamber>   m_Sys_Chamber;
        public List<Sys_Set_Chiller>   m_Sys_Chiller;
        //-

        public string FILE_PATH
        {
            get { return m_Set_File_Path; }
            set { m_Set_File_Path = value; }
        }

        public clsSystem_Setting(string n_sApp_Start_Path)
        {
            m_App_Start_Path = n_sApp_Start_Path;
            m_Set_File_Path = n_sApp_Start_Path + "\\System_Setting.xml";

            m_bUse_BD   = false;
            m_bUse_DAQ  = false;
            m_bUse_DMM  = false;
            m_bUse_Ins  = false;
            m_bUse_DAU  = false;
            m_bUse_BMS  = false;
            m_bUse_MCZ  = false;
            m_bUse_MBT  = false;
            m_bUse_MUX  = false;

            //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
            m_bUse_Chamber  = false;
            m_bUse_Chiller  = false;
            //-

            m_Sys_BD    = new List<Sys_Set_BD>();
            m_Sys_DAQ   = new List<Sys_Set_DAQ>();
            m_Sys_DMM   = new List<Sys_Set_DMM>();
            m_Sys_Ins   = new List<Sys_Set_Insulate>();
            m_Sys_DAU   = new List<Sys_Set_DAU>();
            m_Sys_BMS   = new List<Sys_Set_BMS>();
            m_Sys_MCZ   = new List<Sys_Set_MCZ>();
            m_Sys_MBT   = new List<Sys_Set_MBT>();
            m_Sys_MUX   = new List<Sys_Set_MUX>();

            //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
            m_Sys_Chamber   = new List<Sys_Set_Chamber>();
            m_Sys_Chiller   = new List<Sys_Set_Chiller>();
            //-

            Load_System_Setting();
        }

        private void Load_System_Setting()
        {
            //+ 설정 파일 읽기
            if(!File.Exists( m_Set_File_Path))
            {
                // 설정 파일이 없을 경우 해당 경로에 Define된 초기 파일 복사
                string n_Define_Path = m_App_Start_Path + "\\Define\\Define_System_Setting.xml";
                File.Copy(n_Define_Path, m_Set_File_Path);
            }

            m_CurDataSet = new DataSet();
            m_CurDataSet.ReadXml(m_Set_File_Path);
            //-

            if (m_CurDataSet != null && m_CurDataSet.Tables.Count > 0)
            {
                //+ 설비 사용 유무 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_Use))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows.Count > 0)
                    {
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][0].ToString(), out m_bUse_BD);
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][1].ToString(), out m_bUse_DAQ);
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][2].ToString(), out m_bUse_DMM);
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][3].ToString(), out m_bUse_Ins);
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][4].ToString(), out m_bUse_DAU);
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][5].ToString(), out m_bUse_BMS);
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][6].ToString(), out m_bUse_MCZ);
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][7].ToString(), out m_bUse_MBT);
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][8].ToString(), out m_bUse_MUX);

                        //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][9].ToString(), out m_bUse_Chamber);
                        bool.TryParse(m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows[0][10].ToString(), out m_bUse_Chiller);
                        //-
                    }
                }
                //-

                //+ Board 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_BD))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows.Count; i++)
                        {
                            Sys_Set_BD n_Sys_Set_BD = new Sys_Set_BD();

                            if (!bool.TryParse(             m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_BD.BD_Use)) { n_Sys_Set_BD.BD_Use = false; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_BD.BD_No)) { n_Sys_Set_BD.BD_No = -1; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows[i].ItemArray[2].ToString(), out n_Sys_Set_BD.BD_Type)) { n_Sys_Set_BD.BD_Type = -1; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows[i].ItemArray[3].ToString(), out n_Sys_Set_BD.BD_CH_Cnt)) { n_Sys_Set_BD.BD_CH_Cnt = -1; }
                            n_Sys_Set_BD.BD_IP =            m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows[i].ItemArray[4].ToString();
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows[i].ItemArray[5].ToString(), out n_Sys_Set_BD.BD_TCP_Port)) { n_Sys_Set_BD.BD_TCP_Port = -1; }
                            n_Sys_Set_BD.BD_COM_Port =      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows[i].ItemArray[6].ToString();

                            m_Sys_BD.Add(n_Sys_Set_BD);
                        }
                    }
                }
                //-

                //+ DAQ 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_DAQ))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows.Count; i++)
                        {
                            Sys_Set_DAQ n_Sys_Set_DAQ = new Sys_Set_DAQ();

                            if (!bool.TryParse(             m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_DAQ.DAQ_Use)) { n_Sys_Set_DAQ.DAQ_Use = false; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_DAQ.DAQ_No)) { n_Sys_Set_DAQ.DAQ_No = -1; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows[i].ItemArray[2].ToString(), out n_Sys_Set_DAQ.DAQ_ComType)) { n_Sys_Set_DAQ.DAQ_ComType = -1; }
                            n_Sys_Set_DAQ.DAQ_IP =          m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows[i].ItemArray[3].ToString();
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows[i].ItemArray[4].ToString(), out n_Sys_Set_DAQ.DAQ_TCP_Port)) { n_Sys_Set_DAQ.DAQ_TCP_Port = -1; }
                            n_Sys_Set_DAQ.DAQ_COM_Port =    m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows[i].ItemArray[5].ToString();

                            m_Sys_DAQ.Add(n_Sys_Set_DAQ);
                        }
                    }
                }
                //-

                //+ DMM 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_DMM))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows.Count; i++)
                        {
                            Sys_Set_DMM n_Sys_Set_DMM = new Sys_Set_DMM();

                            if (!bool.TryParse(             m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_DMM.DMM_Use)) { n_Sys_Set_DMM.DMM_Use = false; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_DMM.DMM_No)) { n_Sys_Set_DMM.DMM_No = -1; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows[i].ItemArray[2].ToString(), out n_Sys_Set_DMM.DMM_ComType)) { n_Sys_Set_DMM.DMM_ComType = -1; }
                            n_Sys_Set_DMM.DMM_IP =          m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows[i].ItemArray[3].ToString();
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows[i].ItemArray[4].ToString(), out n_Sys_Set_DMM.DMM_TCP_Port)) { n_Sys_Set_DMM.DMM_TCP_Port = -1; }
                            n_Sys_Set_DMM.DMM_COM_Port =    m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows[i].ItemArray[5].ToString();

                            m_Sys_DMM.Add(n_Sys_Set_DMM);
                        }
                    }
                }
                //-

                //+ Insulate 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_Ins))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].Rows.Count; i++)
                        {
                            Sys_Set_Insulate n_Sys_Set_Ins = new Sys_Set_Insulate();

                            if (!bool.TryParse(             m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_Ins.Ins_Use)) { n_Sys_Set_Ins.Ins_Use = false; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_Ins.Ins_No)) { n_Sys_Set_Ins.Ins_No = -1; }
                            n_Sys_Set_Ins.Ins_IP =          m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].Rows[i].ItemArray[2].ToString();
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].Rows[i].ItemArray[3].ToString(), out n_Sys_Set_Ins.Ins_TCP_Port)) { n_Sys_Set_Ins.Ins_TCP_Port = -1; }

                            m_Sys_Ins.Add(n_Sys_Set_Ins);
                        }
                    }
                }
                //-

                //+ DAU 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_DAU))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].Rows.Count; i++)
                        {
                            Sys_Set_DAU n_Sys_Set_DAU = new Sys_Set_DAU();

                            if (!bool.TryParse(             m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_DAU.DAU_Use)) { n_Sys_Set_DAU.DAU_Use = false; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_DAU.DAU_No)) { n_Sys_Set_DAU.DAU_No = -1; }
                            n_Sys_Set_DAU.DAU_IP =          m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].Rows[i].ItemArray[2].ToString();
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].Rows[i].ItemArray[3].ToString(), out n_Sys_Set_DAU.DAU_TCP_Port)) { n_Sys_Set_DAU.DAU_TCP_Port = -1; }

                            m_Sys_DAU.Add(n_Sys_Set_DAU);
                        }
                    }
                }
                //-

                //+ BMS 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_BMS))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows.Count; i++)
                        {
                            Sys_Set_BMS n_Sys_Set_BMS = new Sys_Set_BMS();

                            if (!bool.TryParse(             m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_BMS.BMS_Use))         { n_Sys_Set_BMS.BMS_Use = false; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_BMS.BMS_No))          { n_Sys_Set_BMS.BMS_No = -1; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows[i].ItemArray[2].ToString(), out n_Sys_Set_BMS.BMS_Protocol))    { n_Sys_Set_BMS.BMS_Protocol = -1; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows[i].ItemArray[3].ToString(), out n_Sys_Set_BMS.BMS_ComType))     { n_Sys_Set_BMS.BMS_ComType = -1; }
                            n_Sys_Set_BMS.BMS_IP =          m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows[i].ItemArray[4].ToString();
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows[i].ItemArray[5].ToString(), out n_Sys_Set_BMS.BMS_TCP_Port))    { n_Sys_Set_BMS.BMS_TCP_Port = -1; }
                            n_Sys_Set_BMS.BMS_COM_Port =    m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows[i].ItemArray[6].ToString();

                            m_Sys_BMS.Add(n_Sys_Set_BMS);
                        }
                    }
                }
                //-

                //+ MCZ 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_MCZ))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].Rows.Count; i++)
                        {
                            Sys_Set_MCZ n_Sys_Set_MCZ = new Sys_Set_MCZ();

                            if (!bool.TryParse(             m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_MCZ.MCZ_Use)) { n_Sys_Set_MCZ.MCZ_Use = false; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_MCZ.MCZ_No)) { n_Sys_Set_MCZ.MCZ_No = -1; }
                            n_Sys_Set_MCZ.MCZ_COM_Port =    m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].Rows[i].ItemArray[2].ToString();

                            m_Sys_MCZ.Add(n_Sys_Set_MCZ);
                        }
                    }
                }
                //-

                //+ MBT 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_MBT))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].Rows.Count; i++)
                        {
                            Sys_Set_MBT n_Sys_Set_MBT = new Sys_Set_MBT();

                            if (!bool.TryParse(             m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_MBT.MBT_Use)) { n_Sys_Set_MBT.MBT_Use = false; }
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_MBT.MBT_No)) { n_Sys_Set_MBT.MBT_No = -1; }
                            n_Sys_Set_MBT.MBT_IP =          m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].Rows[i].ItemArray[2].ToString();
                            if (!int.TryParse(              m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].Rows[i].ItemArray[3].ToString(), out n_Sys_Set_MBT.MBT_TCP_Port)) { n_Sys_Set_MBT.MBT_TCP_Port = -1; }

                            m_Sys_MBT.Add(n_Sys_Set_MBT);
                        }
                    }
                }
                //-

                //+ MUX 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_MUX))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows.Count; i++)
                        {
                            Sys_Set_MUX n_Sys_Set_MUX = new Sys_Set_MUX();

                            if (!bool.TryParse(     m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_MUX.MUX_Use))        { n_Sys_Set_MUX.MUX_Use         = false;    }
                            if (!int.TryParse(      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_MUX.MUX_No))         { n_Sys_Set_MUX.MUX_No          = -1;       }
                            n_Sys_Set_MUX.MUX_IP =  m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i].ItemArray[2].ToString();
                            if (!int.TryParse(      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i].ItemArray[3].ToString(), out n_Sys_Set_MUX.MUX_TCP_Port))   { n_Sys_Set_MUX.MUX_TCP_Port    = -1;       }
                            if (!int.TryParse(      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows[i].ItemArray[4].ToString(), out n_Sys_Set_MUX.MUX_CH_Cnt))     { n_Sys_Set_MUX.MUX_CH_Cnt      = -1;       }

                            m_Sys_MUX.Add(n_Sys_Set_MUX);
                        }
                    }
                }
                //-

                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                //+ Chamber 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_Chamber))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows.Count; i++)
                        {
                            Sys_Set_Chamber n_Sys_Set_Chamber = new Sys_Set_Chamber();

                            if (!bool.TryParse(                     m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_Chamber.Chamber_Use))        {   n_Sys_Set_Chamber.Chamber_Use       = false;    }
                            if (!int.TryParse(                      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_Chamber.Chamber_No))         {   n_Sys_Set_Chamber.Chamber_No        = -1;       }
                            if (!int.TryParse(                      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows[i].ItemArray[2].ToString(), out n_Sys_Set_Chamber.Chamber_ComType))    {   n_Sys_Set_Chamber.Chamber_ComType   = -1;       }
                            n_Sys_Set_Chamber.Chamber_IP =          m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows[i].ItemArray[3].ToString();
                            if (!int.TryParse(                      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows[i].ItemArray[4].ToString(), out n_Sys_Set_Chamber.Chamber_TCP_Port))   {   n_Sys_Set_Chamber.Chamber_TCP_Port  = -1;       }
                            n_Sys_Set_Chamber.Chamber_COM_Port =    m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows[i].ItemArray[5].ToString();

                            m_Sys_Chamber.Add(n_Sys_Set_Chamber);
                        }
                    }
                }
                //-

                //+ Chiller 설정 Load
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_Chiller))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows.Count > 0)
                    {
                        for (int i = 0; i < m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows.Count; i++)
                        {
                            Sys_Set_Chiller n_Sys_Set_Chiller = new Sys_Set_Chiller();

                            if (!bool.TryParse(                     m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows[i].ItemArray[0].ToString(), out n_Sys_Set_Chiller.Chiller_Use))        {   n_Sys_Set_Chiller.Chiller_Use       = false;    }
                            if (!int.TryParse(                      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows[i].ItemArray[1].ToString(), out n_Sys_Set_Chiller.Chiller_No))         {   n_Sys_Set_Chiller.Chiller_No        = -1;       }
                            if (!int.TryParse(                      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows[i].ItemArray[2].ToString(), out n_Sys_Set_Chiller.Chiller_ComType))    {   n_Sys_Set_Chiller.Chiller_ComType   = -1;       }
                            n_Sys_Set_Chiller.Chiller_IP =          m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows[i].ItemArray[3].ToString();
                            if (!int.TryParse(                      m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows[i].ItemArray[4].ToString(), out n_Sys_Set_Chiller.Chiller_TCP_Port))   {   n_Sys_Set_Chiller.Chiller_TCP_Port  = -1;       }
                            n_Sys_Set_Chiller.Chiller_COM_Port =    m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows[i].ItemArray[5].ToString();

                            m_Sys_Chiller.Add(n_Sys_Set_Chiller);
                        }
                    }
                }
                //-
                //-
            }
        }

        public void Save_System_Setting()
        {
            if (m_CurDataSet != null && m_CurDataSet.Tables.Count > 0)
            {
                //+ 설비 사용 유무 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_Use))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows.Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].AcceptChanges();
                    }

                    DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].NewRow();

                    n_Row[0] = m_bUse_BD.ToString();
                    n_Row[1] = m_bUse_DAQ.ToString();
                    n_Row[2] = m_bUse_DMM.ToString();
                    n_Row[3] = m_bUse_Ins.ToString();
                    n_Row[4] = m_bUse_DAU.ToString();
                    n_Row[5] = m_bUse_BMS.ToString();
                    n_Row[6] = m_bUse_MCZ.ToString();
                    n_Row[7] = m_bUse_MBT.ToString();
                    n_Row[8] = m_bUse_MUX.ToString();

                    //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                    n_Row[9] = m_bUse_Chamber.ToString();
                    n_Row[10] = m_bUse_Chiller.ToString();
                    //-

                    m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].Rows.Add(n_Row);
                    m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Use].AcceptChanges();
                }
                //-

                //+ Board 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_BD))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows.Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_BD.Count; i++)
                    {
                        Sys_Set_BD n_Sys_Set_BD = m_Sys_BD[i];

                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].NewRow();

                        n_Row[0] = n_Sys_Set_BD.BD_Use.ToString();
                        n_Row[1] = n_Sys_Set_BD.BD_No.ToString();
                        n_Row[2] = n_Sys_Set_BD.BD_Type.ToString();
                        n_Row[3] = n_Sys_Set_BD.BD_CH_Cnt.ToString();
                        n_Row[4] = n_Sys_Set_BD.BD_IP;
                        n_Row[5] = n_Sys_Set_BD.BD_TCP_Port.ToString();
                        n_Row[6] = n_Sys_Set_BD.BD_COM_Port;

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BD].AcceptChanges();
                    }
                }
                //-

                //+ DAQ 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_DAQ))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows.Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_DAQ.Count; i++)
                    {
                        Sys_Set_DAQ n_Sys_Set_DAQ = m_Sys_DAQ[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].NewRow();

                        n_Row[0] = n_Sys_Set_DAQ.DAQ_Use.ToString();
                        n_Row[1] = n_Sys_Set_DAQ.DAQ_No.ToString();
                        n_Row[2] = n_Sys_Set_DAQ.DAQ_ComType.ToString();
                        n_Row[3] = n_Sys_Set_DAQ.DAQ_IP;
                        n_Row[4] = n_Sys_Set_DAQ.DAQ_TCP_Port.ToString();
                        n_Row[5] = n_Sys_Set_DAQ.DAQ_COM_Port;

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAQ].AcceptChanges();
                    }
                }
                //-

                //+ DMM 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_DMM))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_DMM.Count; i++)
                    {
                        Sys_Set_DMM n_Sys_Set_DMM = m_Sys_DMM[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].NewRow();

                        n_Row[0] = n_Sys_Set_DMM.DMM_Use.ToString();
                        n_Row[1] = n_Sys_Set_DMM.DMM_No.ToString();
                        n_Row[2] = n_Sys_Set_DMM.DMM_ComType.ToString();
                        n_Row[3] = n_Sys_Set_DMM.DMM_IP;
                        n_Row[4] = n_Sys_Set_DMM.DMM_TCP_Port.ToString();
                        n_Row[5] = n_Sys_Set_DMM.DMM_COM_Port;

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DMM].AcceptChanges();
                    }
                }
                //-

                //+ Insulate 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_Ins))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].Rows.Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_Ins.Count; i++)
                    {
                        Sys_Set_Insulate n_Sys_Set_Ins = m_Sys_Ins[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].NewRow();

                        n_Row[0] = n_Sys_Set_Ins.Ins_Use.ToString();
                        n_Row[1] = n_Sys_Set_Ins.Ins_No.ToString();
                        n_Row[2] = n_Sys_Set_Ins.Ins_IP;
                        n_Row[3] = n_Sys_Set_Ins.Ins_TCP_Port.ToString();

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Ins].AcceptChanges();
                    }

                }
                //-

                //+ DAU 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_DAU))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].Rows.Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_DAU.Count; i++)
                    {
                        Sys_Set_DAU n_Sys_Set_DAU = m_Sys_DAU[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].NewRow();

                        n_Row[0] = n_Sys_Set_DAU.DAU_Use.ToString();
                        n_Row[1] = n_Sys_Set_DAU.DAU_No.ToString();
                        n_Row[2] = n_Sys_Set_DAU.DAU_IP;
                        n_Row[3] = n_Sys_Set_DAU.DAU_TCP_Port.ToString();

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_DAU].AcceptChanges();
                    }
                }
                //-

                //+ BMS 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_BMS))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows.Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].AcceptChanges();
                    }
                    for (int i = 0; i < m_Sys_BMS.Count; i++)
                    {
                        Sys_Set_BMS n_Sys_Set_BMS = m_Sys_BMS[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].NewRow();

                        n_Row[0] = n_Sys_Set_BMS.BMS_Use.ToString();
                        n_Row[1] = n_Sys_Set_BMS.BMS_No.ToString();
                        n_Row[2] = n_Sys_Set_BMS.BMS_Protocol.ToString();
                        n_Row[3] = n_Sys_Set_BMS.BMS_ComType.ToString();
                        n_Row[4] = n_Sys_Set_BMS.BMS_IP;
                        n_Row[5] = n_Sys_Set_BMS.BMS_TCP_Port.ToString();
                        n_Row[6] = n_Sys_Set_BMS.BMS_COM_Port;

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_BMS].AcceptChanges();
                    }
                }
                //-

                //+ MCZ 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_MCZ))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].Rows.Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_MCZ.Count; i++)
                    {
                        Sys_Set_MCZ n_Sys_Set_MCZ = m_Sys_MCZ[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].NewRow();

                        n_Row[0] = n_Sys_Set_MCZ.MCZ_Use.ToString();
                        n_Row[1] = n_Sys_Set_MCZ.MCZ_No.ToString();
                        n_Row[2] = n_Sys_Set_MCZ.MCZ_COM_Port;

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MCZ].AcceptChanges();
                    }
                }
                //-

                //+ MBT 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_MBT))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].Rows.Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_MBT.Count; i++)
                    {
                        Sys_Set_MBT n_Sys_Set_MBT = m_Sys_MBT[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].NewRow();

                        n_Row[0] = n_Sys_Set_MBT.MBT_Use.ToString();
                        n_Row[1] = n_Sys_Set_MBT.MBT_No.ToString();
                        n_Row[2] = n_Sys_Set_MBT.MBT_IP;
                        n_Row[3] = n_Sys_Set_MBT.MBT_TCP_Port.ToString();

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MBT].AcceptChanges();
                    }
                }
                //-

                //+ MUX 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_MUX))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows.Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_MUX.Count; i++)
                    {
                        Sys_Set_MUX n_Sys_Set_MUX = m_Sys_MUX[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].NewRow();

                        n_Row[0] = n_Sys_Set_MUX.MUX_Use.ToString();
                        n_Row[1] = n_Sys_Set_MUX.MUX_No.ToString();
                        n_Row[2] = n_Sys_Set_MUX.MUX_IP;
                        n_Row[3] = n_Sys_Set_MUX.MUX_TCP_Port.ToString();
                        n_Row[4] = n_Sys_Set_MUX.MUX_CH_Cnt.ToString();

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_MUX].AcceptChanges();
                    }
                }
                //-

                //+ Chamber 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_Chamber))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_Chamber.Count; i++)
                    {
                        Sys_Set_Chamber n_Sys_Set_Chamber = m_Sys_Chamber[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].NewRow();

                        n_Row[0] = n_Sys_Set_Chamber.Chamber_Use.ToString();
                        n_Row[1] = n_Sys_Set_Chamber.Chamber_No.ToString();
                        n_Row[2] = n_Sys_Set_Chamber.Chamber_ComType.ToString();
                        n_Row[3] = n_Sys_Set_Chamber.Chamber_IP;
                        n_Row[4] = n_Sys_Set_Chamber.Chamber_TCP_Port.ToString();
                        n_Row[5] = n_Sys_Set_Chamber.Chamber_COM_Port;

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chamber].AcceptChanges();
                    }
                }
                //-

                //+ Chiller 설정 Set
                if (m_CurDataSet.Tables.Contains(SysSet_Table.m_tb_Name_Chiller))
                {
                    if (m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows.Count > 0)
                    {
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Clear();
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].AcceptChanges();
                    }

                    for (int i = 0; i < m_Sys_Chiller.Count; i++)
                    {
                        Sys_Set_Chiller n_Sys_Set_Chiller = m_Sys_Chiller[i];
                        DataRow n_Row = m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].NewRow();

                        n_Row[0] = n_Sys_Set_Chiller.Chiller_Use.ToString();
                        n_Row[1] = n_Sys_Set_Chiller.Chiller_No.ToString();
                        n_Row[2] = n_Sys_Set_Chiller.Chiller_ComType.ToString();
                        n_Row[3] = n_Sys_Set_Chiller.Chiller_IP;
                        n_Row[4] = n_Sys_Set_Chiller.Chiller_TCP_Port.ToString();
                        n_Row[5] = n_Sys_Set_Chiller.Chiller_COM_Port;

                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].Rows.Add(n_Row);
                        m_CurDataSet.Tables[SysSet_Table.m_tb_Name_Chiller].AcceptChanges();
                    }
                }
                //-

                m_CurDataSet.WriteXml(m_Set_File_Path);
            }
        }
    }
}
