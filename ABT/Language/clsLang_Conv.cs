using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

using System.Data;
using System.IO;

namespace ABT
{
    public class clsLang_Conv
    {
        Mainframe m_MainFrame;

        Form m_Form;
        UserControl m_UserCtrl;

        DataSet m_Ctrl_Info;

        string[] m_sCols = { "CtrlType", "CtrlName", "CtrlText", "CtrlKOR", "CtrlENG", "CtrlCHN" };

        public clsLang_Conv(Mainframe n_MainFrame, Form n_Form, string n_sFilePath)
        {
            if (File.Exists(n_sFilePath))
            {
                m_MainFrame = n_MainFrame;
                m_Form = n_Form;

                m_Ctrl_Info = new DataSet();
                m_Ctrl_Info.ReadXml(n_sFilePath);

                Lang_Conv(n_Form.Name, ContainerType.FORM, m_MainFrame.SystemLanguage);
            }
            else
            {
                return;
            }
        }

        public clsLang_Conv(Mainframe n_MainFrame, UserControl n_UserCtrl, string n_sFilePath)
        {
            if (File.Exists(n_sFilePath))
            {
                m_MainFrame = n_MainFrame;
                m_UserCtrl = n_UserCtrl;

                m_Ctrl_Info = new DataSet();
                m_Ctrl_Info.ReadXml(n_sFilePath);

                Lang_Conv(m_UserCtrl.Name, ContainerType.UserControl, m_MainFrame.SystemLanguage);
            }
            else
            {
                return;
            }
        }

        public bool Lang_Conv(string n_sContainerName, ContainerType n_ContainerType, LanguageType n_LangType)
        {
            if (m_Ctrl_Info.Tables.Contains(n_sContainerName))
            {
                DataTable n_DataTable = m_Ctrl_Info.Tables[n_sContainerName].DefaultView.ToTable();
                List<Control> n_Ctrl_List = null;

                if (n_ContainerType == ContainerType.FORM)
                {
                    n_Ctrl_List = Get_All_Controls(m_Form);
                }
                else
                {
                    n_Ctrl_List = Get_All_Controls(m_UserCtrl);
                    if(m_UserCtrl.ContextMenuStrip != null)
                    {
                        ContextMenuStrip n_MenuStrip = m_UserCtrl.ContextMenuStrip;

                        for (int i = 0; i < n_MenuStrip.Items.Count; i++)
                        {
                            DataRow[] n_Row = n_DataTable.Select("CtrlName='" + n_MenuStrip.Items[i].Name+ "'");
                            if (n_Row.Length > 0)
                            {
                                string n_sCtrlType = n_Row[0][m_sCols[0]].ToString();
                                string n_sCtrlName = n_Row[0][m_sCols[1]].ToString();
                                string n_sCtrlText = n_Row[0][m_sCols[2]].ToString();
                                string n_sCtrlKOR = n_Row[0][m_sCols[3]].ToString();
                                string n_sCtrlENG = n_Row[0][m_sCols[4]].ToString();
                                string n_sCtrlCHN = n_Row[0][m_sCols[5]].ToString();

                                string n_SetCtrlText = string.Empty;

                                switch (n_LangType)
                                {
                                    case LanguageType.KOREAN:
                                        n_SetCtrlText = n_sCtrlKOR;
                                        break;
                                    case LanguageType.ENGLISH:
                                        n_SetCtrlText = n_sCtrlENG;
                                        break;
                                    case LanguageType.CHINESE:
                                        n_SetCtrlText = n_sCtrlCHN;
                                        break;

                                }
                                n_MenuStrip.Items[i].Text = n_SetCtrlText;
                            }
                        }
                    }
                }

                for (int i = 0; i < n_Ctrl_List.Count; i++)
                {
                    if (n_Ctrl_List[i].GetType().Equals(typeof(ListView)))
                    {
                        ListView n_ListView = (ListView)n_Ctrl_List[i];

                        for (int k = 0; k < n_ListView.Columns.Count; k++)
                        {
                            DataRow[] n_Row = n_DataTable.Select("CtrlName='" + n_ListView.Columns[k].Tag + "'");
                            if (n_Row.Length > 0)
                            {
                                string n_sCtrlType  = n_Row[0][m_sCols[0]].ToString();
                                string n_sCtrlName  = n_Row[0][m_sCols[1]].ToString();
                                string n_sCtrlText  = n_Row[0][m_sCols[2]].ToString();
                                string n_sCtrlKOR   = n_Row[0][m_sCols[3]].ToString();
                                string n_sCtrlENG   = n_Row[0][m_sCols[4]].ToString();
                                string n_sCtrlCHN   = n_Row[0][m_sCols[5]].ToString();

                                string n_SetCtrlText = string.Empty;

                                switch (n_LangType)
                                {
                                    case LanguageType.KOREAN:
                                        n_SetCtrlText = n_sCtrlKOR;
                                        break;
                                    case LanguageType.ENGLISH:
                                        n_SetCtrlText = n_sCtrlENG;
                                        break;
                                    case LanguageType.CHINESE:
                                        n_SetCtrlText = n_sCtrlCHN;
                                        break;

                                }
                                n_ListView.Columns[k].Text = n_SetCtrlText;
                            }
                        }
                    }
                    else if (n_Ctrl_List[i].GetType().Equals(typeof(ContextMenuStrip)))
                    {

                    }
                    else
                    {
                        DataRow[] n_Row = n_DataTable.Select("CtrlName='" + n_Ctrl_List[i].Name + "'");

                        if(n_Row.Length > 0)
                        {
                            string n_sCtrlType  = n_Row[0][m_sCols[0]].ToString();
                            string n_sCtrlName  = n_Row[0][m_sCols[1]].ToString();
                            string n_sCtrlText  = n_Row[0][m_sCols[2]].ToString();
                            string n_sCtrlKOR   = n_Row[0][m_sCols[3]].ToString();
                            string n_sCtrlENG   = n_Row[0][m_sCols[4]].ToString();
                            string n_sCtrlCHN   = n_Row[0][m_sCols[5]].ToString();

                            string n_SetCtrlText = string.Empty;

                            switch (n_LangType)
                            {
                                case LanguageType.KOREAN:
                                    n_SetCtrlText = n_sCtrlKOR;
                                    break;
                                case LanguageType.ENGLISH:
                                    n_SetCtrlText = n_sCtrlENG;
                                    break;
                                case LanguageType.CHINESE:
                                    n_SetCtrlText = n_sCtrlCHN;
                                    break;

                            }

                            n_Ctrl_List[i].Text = n_SetCtrlText;
                        }
                    }
                }

                return true;
            }
            else
            {
                return false;
            }
        }

        public List<Control> Get_All_Controls(Control n_Container)
        {
            List<Control> n_Ret_List = new List<Control>();

            foreach(Control n_Ctrl in n_Container.Controls)
            {
                n_Ret_List.Add(n_Ctrl);

                if (n_Ctrl.Controls.Count > 0)
                {
                    n_Ret_List.AddRange(Get_All_Controls(n_Ctrl));
                }
            }

            return n_Ret_List;
        }
    }
}
