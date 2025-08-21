using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Peak.Can.Basic;
//using MDBC.Basic;
using System.IO;

namespace ABT
{
    public class clsMDBCManager
    {
        public List<MDBC_Info> m_MDBC_Info = new List<MDBC_Info>();
        public List<CAN_Safety_Info> m_CAN_Safety_Info = new List<CAN_Safety_Info>();
        public List<CAN_CODE_INFO> m_CAN_Code_Info = new List<CAN_CODE_INFO>();

        public clsMDBCManager()
        {

        }

        public bool MDBCLoad(Mainframe n_MainFrame, string n_sFile_Name)
        {
            StreamReader n_Reader = new StreamReader(n_sFile_Name);

            try
            {
                if(m_MDBC_Info != null && m_MDBC_Info.Count > 0)
                {
                    m_MDBC_Info.Clear();
                }

                while (!n_Reader.EndOfStream)
                {
                    string n_sRead_Line         = n_Reader.ReadLine();
                    string[] n_sData_Split      = n_sRead_Line.Split(',');

                    if (n_sData_Split[0].ToUpper().Equals("SIGNAL"))
                    {
                        MDBC_Info n_MDBC_Buff = new MDBC_Info();
                        n_MDBC_Buff.Reset();

                        int n_iBuff = -1;
                        float n_fBuff = -1;

                        n_MDBC_Buff.Signal_Name         = n_sData_Split[1];
                        int.TryParse(n_sData_Split[2], out n_iBuff);
                        n_MDBC_Buff.Signal_Addr = n_iBuff;
                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[3], out n_iBuff);
                        n_MDBC_Buff.Signal_SBit         = n_iBuff;
                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[4], out n_iBuff);
                        n_MDBC_Buff.Signal_Size         = n_iBuff;
                        n_iBuff = -1;
                        n_MDBC_Buff.Signal_ByteOrder    = n_sData_Split[5];
                        n_MDBC_Buff.Signal_Type         = n_sData_Split[6];
                        int.TryParse(n_sData_Split[7], out n_iBuff);
                        n_MDBC_Buff.Signal_Factor       = n_iBuff;
                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[8], out n_iBuff);
                        n_MDBC_Buff.Signal_Offset       = n_iBuff;
                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[9], out n_iBuff);
                        n_MDBC_Buff.Signal_Min          = n_iBuff;
                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[10], out n_iBuff);
                        n_MDBC_Buff.Signal_Max          = n_iBuff;
                        n_iBuff = -1;
                        n_MDBC_Buff.Signal_Unit         = n_sData_Split[11];
                        n_MDBC_Buff.Signal_Comment      = n_sData_Split[12];

                        float.TryParse(n_sData_Split[13], out n_fBuff);
                        n_MDBC_Buff.CAN_Safty_Upper     = n_fBuff;
                        n_fBuff = -1;
                        float.TryParse(n_sData_Split[14], out n_fBuff);
                        n_MDBC_Buff.CAN_Safty_Lower     = n_fBuff;
                        n_fBuff = -1;
                        float.TryParse(n_sData_Split[15], out n_fBuff);
                        n_MDBC_Buff.CAN_Cut_Upper       = n_fBuff;
                        n_fBuff = -1;
                        float.TryParse(n_sData_Split[16], out n_fBuff);
                        n_MDBC_Buff.CAN_Cut_Lower       = n_fBuff;
                        n_fBuff = -1;

                        if(n_sData_Split[17].Length > 0)
                        {
                            string []n_sCode_Splite         = n_sData_Split[17].Split('/');

                            int.TryParse(n_sCode_Splite[0], out n_iBuff);
                            n_MDBC_Buff.CODE_NO             = n_iBuff;
                            n_iBuff = -1;
                            n_MDBC_Buff.CODE_Name           = n_sCode_Splite[1];
                            n_MDBC_Buff.CODE_Desc           = n_sCode_Splite[2];
                        }
                        else
                        {
                            n_MDBC_Buff.CODE_NO     = -1;
                            n_MDBC_Buff.CODE_Name   = string.Empty;
                            n_MDBC_Buff.CODE_Desc   = string.Empty;
                        }

                        m_MDBC_Info.Add(n_MDBC_Buff);
                    }
                }
            }
            catch(Exception ex)
            {
                string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                n_MainFrame.Write_Log("clsMDBCManager.MDBCLoad", n_sDebugMsg);

                return false;
            }

            return true;
        }

        public bool MDBCLoad_Safety(Mainframe n_MainFrame, string n_sFile_Name)
        {
            StreamReader n_Reader = new StreamReader(n_sFile_Name);

            try
            {
                if(m_CAN_Safety_Info != null && m_CAN_Safety_Info.Count > 0)
                {
                    m_CAN_Safety_Info.Clear();
                }

                while (!n_Reader.EndOfStream)
                {
                    string n_sRead_Line         = n_Reader.ReadLine();
                    string[] n_sData_Split      = n_sRead_Line.Split(',');

                    if (n_sData_Split[0].ToUpper().Equals("SIGNAL"))
                    {
                        CAN_Safety_Info n_CAN_Safety_Info = new CAN_Safety_Info();
                        n_CAN_Safety_Info.Reset();

                        int n_iBuff = -1;
                        float n_fBuff = -1;

                        n_CAN_Safety_Info.Signal_Name         = n_sData_Split[1];
                        int.TryParse(n_sData_Split[2], out n_iBuff);
                        n_CAN_Safety_Info.Signal_Addr = n_iBuff;
                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[3], out n_iBuff);
                        n_CAN_Safety_Info.Signal_SBit         = n_iBuff;
                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[4], out n_iBuff);
                        n_CAN_Safety_Info.Signal_Size         = n_iBuff;
                        n_iBuff = -1;
                        n_CAN_Safety_Info.Signal_ByteOrder    = n_sData_Split[5];
                        n_CAN_Safety_Info.Signal_Type         = n_sData_Split[6];
                        //int.TryParse(n_sData_Split[7], out n_iBuff);
                        //n_CAN_Safety_Info.Signal_Factor       = n_iBuff;
                        n_fBuff = -1;
                        float.TryParse(n_sData_Split[7], out n_fBuff);
                        n_CAN_Safety_Info.Signal_Factor = n_fBuff;

                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[8], out n_iBuff);
                        n_CAN_Safety_Info.Signal_Offset       = n_iBuff;
                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[9], out n_iBuff);
                        n_CAN_Safety_Info.Signal_Min          = n_iBuff;
                        n_iBuff = -1;
                        int.TryParse(n_sData_Split[10], out n_iBuff);
                        n_CAN_Safety_Info.Signal_Max          = n_iBuff;
                        n_iBuff = -1;
                        n_CAN_Safety_Info.Signal_Unit         = n_sData_Split[11];
                        n_CAN_Safety_Info.Signal_Comment      = n_sData_Split[12];

                        float.TryParse(n_sData_Split[13], out n_fBuff);
                        n_CAN_Safety_Info.CAN_Safty_Upper     = n_fBuff;
                        n_fBuff = -1;
                        float.TryParse(n_sData_Split[14], out n_fBuff);
                        n_CAN_Safety_Info.CAN_Safty_Lower     = n_fBuff;
                        n_fBuff = -1;
                        float.TryParse(n_sData_Split[15], out n_fBuff);
                        n_CAN_Safety_Info.CAN_Cut_Upper       = n_fBuff;
                        n_fBuff = -1;
                        float.TryParse(n_sData_Split[16], out n_fBuff);
                        n_CAN_Safety_Info.CAN_Cut_Lower       = n_fBuff;
                        n_fBuff = -1;

                        if(n_sData_Split[17].Length > 0)
                        {
                            string []n_sCode_Splite         = n_sData_Split[17].Split('/');

                            int.TryParse(n_sCode_Splite[0], out n_iBuff);
                            n_CAN_Safety_Info.CODE_NO             = n_iBuff;
                            n_iBuff = -1;
                            n_CAN_Safety_Info.CODE_Name           = n_sCode_Splite[1];
                            n_CAN_Safety_Info.CODE_Desc           = n_sCode_Splite[2];
                        }
                        else
                        {
                            n_CAN_Safety_Info.CODE_NO     = -1;
                            n_CAN_Safety_Info.CODE_Name   = string.Empty;
                            n_CAN_Safety_Info.CODE_Desc   = string.Empty;
                        }

                        m_CAN_Safety_Info.Add(n_CAN_Safety_Info);
                    }
                }
            }
            catch(Exception ex)
            {
                string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                n_MainFrame.Write_Log("clsMDBCManager.MDBCLoad_Safety", n_sDebugMsg);

                return false;
            }

            return true;
        }

        public bool CAN_Code_Load(Mainframe n_MainFrame, string n_sFileName)
        {
            try
            {
                if (File.Exists(n_sFileName))
                {
                    StreamReader n_Reader = new StreamReader(n_sFileName);

                    while (!n_Reader.EndOfStream)
                    {
                        CAN_CODE_INFO n_Data = new CAN_CODE_INFO();
                        n_Data.Reset();

                        string n_sRead_Line = n_Reader.ReadLine();

                        string[] n_sSplite  = n_sRead_Line.Split(',');

                        n_Data.Code_No      = n_sSplite[0];
                        n_Data.Code_Name    = n_sSplite[1];
                        n_Data.Code_Desc    = n_sSplite[2];

                        m_CAN_Code_Info.Add(n_Data);
                    }
                }
                return true;
            }
            catch(Exception ex)
            {
                string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                n_MainFrame.Write_Log("clsMDBCManager.MDBCLoad", n_sDebugMsg);
                return false;
            }
        }

        public MDBC_Info[] MDBCConvert(TPCANMsgFD msg, MDBC_Info[] info)
        {
            for (int i = 0; i < info.Length; i++)
            {
                if (msg.ID == Convert.ToUInt32(Convert.ToString(Convert.ToInt32(info[i].Signal_Addr), 16), 16))
                {
                    string value;
                    double valueDouble = 0;

                    string byte0 = Convert.ToString(msg.DATA[0], 2).PadLeft(8, '0');
                    string byte1 = Convert.ToString(msg.DATA[1], 2).PadLeft(8, '0');
                    string byte2 = Convert.ToString(msg.DATA[2], 2).PadLeft(8, '0');
                    string byte3 = Convert.ToString(msg.DATA[3], 2).PadLeft(8, '0');
                    string byte4 = Convert.ToString(msg.DATA[4], 2).PadLeft(8, '0');
                    string byte5 = Convert.ToString(msg.DATA[5], 2).PadLeft(8, '0');
                    string byte6 = Convert.ToString(msg.DATA[6], 2).PadLeft(8, '0');
                    string byte7 = Convert.ToString(msg.DATA[7], 2).PadLeft(8, '0');
                    string byteTotal = "";

                    int startBit = Convert.ToInt32(info[i].Signal_SBit);
                    int length = Convert.ToInt32(info[i].Signal_Size);

                    switch (startBit / 8)
                    {
                        case 0:
                            if (length > 8 * 7)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte0 + byte1 + byte2 + byte3 + byte4 + byte5 + byte6 + byte7;
                                }
                                else
                                {
                                    byteTotal = byte7 + byte6 + byte5 + byte4 + byte3 + byte2 + byte1 + byte0;
                                }
                            }
                            else if (length > 8 * 6)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte0 + byte1 + byte2 + byte3 + byte4 + byte5 + byte6;
                                }
                                else
                                {
                                    byteTotal = byte6 + byte5 + byte4 + byte3 + byte2 + byte1 + byte0;
                                }
                            }
                            else if (length > 8 * 5)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte0 + byte1 + byte2 + byte3 + byte4 + byte5;
                                }
                                else
                                {
                                    byteTotal = byte5 + byte4 + byte3 + byte2 + byte1 + byte0;
                                }
                            }
                            else if (length > 8 * 4)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte0 + byte1 + byte2 + byte3 + byte4;
                                }
                                else
                                {
                                    byteTotal = byte4 + byte3 + byte2 + byte1 + byte0;
                                }
                            }
                            else if (length > 8 * 3)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte0 + byte1 + byte2 + byte3;
                                }
                                else
                                {
                                    byteTotal = byte3 + byte2 + byte1 + byte0;
                                }
                            }
                            else if (length > 8 * 2)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte0 + byte1 + byte2;
                                }
                                else
                                {
                                    byteTotal = byte2 + byte1 + byte0;
                                }
                            }
                            else if (length > 8 * 1)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte0 + byte1;
                                }
                                else
                                {
                                    byteTotal = byte1 + byte0;
                                }
                            }
                            else
                            {
                                byteTotal = byte0;
                            }
                            break;
                        case 1:
                            if (length > 8 * 6)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte1 + byte2 + byte3 + byte4 + byte5 + byte6 + byte7;
                                }
                                else
                                {
                                    byteTotal = byte7 + byte6 + byte5 + byte4 + byte3 + byte2 + byte1;
                                }
                            }
                            else if (length > 8 * 5)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte1 + byte2 + byte3 + byte4 + byte5 + byte6;
                                }
                                else
                                {
                                    byteTotal = byte6 + byte5 + byte4 + byte3 + byte2 + byte1;
                                }
                            }
                            else if (length > 8 * 4)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte1 + byte2 + byte3 + byte4 + byte5;
                                }
                                else
                                {
                                    byteTotal = byte5 + byte4 + byte3 + byte2 + byte1;
                                }
                            }
                            else if (length > 8 * 3)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte1 + byte2 + byte3 + byte4;
                                }
                                else
                                {
                                    byteTotal = byte4 + byte3 + byte2 + byte1;
                                }
                            }
                            else if (length > 8 * 2)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte1 + byte2 + byte3;
                                }
                                else
                                {
                                    byteTotal = byte3 + byte2 + byte1;
                                }
                            }
                            else if (length > 8 * 1)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte1 + byte2;
                                }
                                else
                                {
                                    byteTotal = byte2 + byte1;
                                }
                            }
                            else
                            {
                                byteTotal = byte1;
                            }
                            break;
                        case 2:
                            if (length > 8 * 5)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte2 + byte3 + byte4 + byte5 + byte6 + byte7;
                                }
                                else
                                {
                                    byteTotal = byte7 + byte6 + byte5 + byte4 + byte3 + byte2;
                                }
                            }
                            else if (length > 8 * 4)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte2 + byte3 + byte4 + byte5 + byte6;
                                }
                                else
                                {
                                    byteTotal = byte6 + byte5 + byte4 + byte3 + byte2;
                                }
                            }
                            else if (length > 8 * 3)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte2 + byte3 + byte4 + byte5;
                                }
                                else
                                {
                                    byteTotal = byte5 + byte4 + byte3 + byte2;
                                }
                            }
                            else if (length > 8 * 2)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte2 + byte3 + byte4;
                                }
                                else
                                {
                                    byteTotal = byte4 + byte3 + byte2;
                                }
                            }
                            else if (length > 8 * 1)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte2 + byte3;
                                }
                                else
                                {
                                    byteTotal = byte3 + byte2;
                                }
                            }
                            else
                            {
                                byteTotal = byte2;
                            }
                            break;
                        case 3:
                            if (length > 8 * 4)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte3 + byte4 + byte5 + byte6 + byte7;
                                }
                                else
                                {
                                    byteTotal = byte7 + byte6 + byte5 + byte4 + byte3;
                                }
                            }
                            else if (length > 8 * 3)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte3 + byte4 + byte5 + byte6;
                                }
                                else
                                {
                                    byteTotal = byte6 + byte5 + byte4 + byte3;
                                }
                            }
                            else if (length > 8 * 2)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte3 + byte4 + byte5;
                                }
                                else
                                {
                                    byteTotal = byte5 + byte4 + byte3;
                                }
                            }
                            else if (length > 8 * 1)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte3 + byte4;
                                }
                                else
                                {
                                    byteTotal = byte4 + byte3;
                                }
                            }
                            else
                            {
                                byteTotal = byte3;
                            }
                            break;
                        case 4:
                            if (length > 8 * 3)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte4 + byte5 + byte6 + byte7;
                                }
                                else
                                {
                                    byteTotal = byte7 + byte6 + byte5 + byte4;
                                }
                            }
                            else if (length > 8 * 2)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte4 + byte5 + byte6;
                                }
                                else
                                {
                                    byteTotal = byte6 + byte5 + byte4;
                                }
                            }
                            else if (length > 8 * 1)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte4 + byte5;
                                }
                                else
                                {
                                    byteTotal = byte5 + byte4;
                                }
                            }
                            else
                            {
                                byteTotal = byte4;
                            }
                            break;
                        case 5:
                            if (length > 8 * 2)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte5 + byte6 + byte7;
                                }
                                else
                                {
                                    byteTotal = byte7 + byte6 + byte5;
                                }
                            }
                            else if (length > 8 * 1)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte5 + byte6;
                                }
                                else
                                {
                                    byteTotal = byte6 + byte5;
                                }
                            }
                            else
                            {
                                byteTotal = byte5;
                            }
                            break;
                        case 6:
                            if (length > 8 * 1)
                            {
                                if (info[i].Signal_ByteOrder.Equals("B"))
                                {
                                    byteTotal = byte6 + byte7;
                                }
                                else
                                {
                                    byteTotal = byte7 + byte6;
                                }
                            }
                            else
                            {
                                byteTotal = byte6;
                            }
                            break;
                        case 7:
                            byteTotal = byte7;
                            break;
                    }

                    value = byteTotal.Substring(startBit % 8, length);

                    if (length == 1)
                    {
                        valueDouble += Convert.ToInt32(value);
                    }
                    else
                    {
                        for (int k = length - 1; k >= 0; k--)
                        {
                            if (k == 0 && info[i].Signal_Type.Equals("U"))
                            {
                                if (Convert.ToInt32(value.Substring(k, 1)) == 1)
                                {
                                    valueDouble = valueDouble * -1;
                                }
                            }
                            else
                            {
                                valueDouble += Convert.ToInt32(value.Substring(k, 1)) * Math.Pow(2, length - 1 - k);
                            }
                        }
                    }

                    valueDouble = valueDouble * Convert.ToDouble(info[i].Signal_Factor) + Convert.ToDouble(info[i].Signal_Offset);

                    info[i].Signal_Value = Convert.ToString(valueDouble);
                }
            }

            return info;
        }
    }
}
