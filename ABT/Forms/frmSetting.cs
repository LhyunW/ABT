using System;
using System.Windows.Forms;

namespace ABT
{
    public partial class frmSystem_Setting : Form
    {
        // ------------------------------------------------------
        // Information Update Event
        // ------------------------------------------------------
        public delegate void RaiseBoardInfoUpdatedEventHandler();
        public RaiseBoardInfoUpdatedEventHandler OnBoardInfoUpdated = null;


        clsSystem_Setting m_System_Set = null;

        ListViewItem.ListViewSubItem m_CurSubItem_BD;
        ListViewItem.ListViewSubItem m_CurSubItem_DAQ;
        ListViewItem.ListViewSubItem m_CurSubItem_DMM;
        ListViewItem.ListViewSubItem m_CurSubItem_Ins;
        ListViewItem.ListViewSubItem m_CurSubItem_DAU;
        ListViewItem.ListViewSubItem m_CurSubItem_BMS;
        ListViewItem.ListViewSubItem m_CurSubItem_MCZ;
        ListViewItem.ListViewSubItem m_CurSubItem_MBT;
        ListViewItem.ListViewSubItem m_CurSubItem_MUX;

        //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
        ListViewItem.ListViewSubItem m_CurSubItem_Chamber;
        ListViewItem.ListViewSubItem m_CurSubItem_Chiller;
        //-

        bool m_bIsEdit;

        Mainframe m_MainFrame;

        public frmSystem_Setting(clsSystem_Setting n_System_Set, Mainframe n_MainFrame)
        {
            InitializeComponent();

            m_System_Set = n_System_Set;
            m_MainFrame = n_MainFrame;

            //+ Add by LBG - 230403 : 언어 변경 적용
            clsLang_Conv n_clsLang_Conv = new clsLang_Conv(m_MainFrame, this, m_MainFrame.Get_StartPath + "\\Language\\Define_Language.xml");
            //-
        }

        private void frmSetting_Load(object sender, EventArgs e)
        {
            Init_Ctrl();
            m_bIsEdit = false;
        }

        private void Init_Ctrl()
        {
            if (m_System_Set != null)
            {
                chb_BD.Checked          = m_System_Set.m_bUse_BD;
                chb_DAQ.Checked         = m_System_Set.m_bUse_DAQ;
                chb_DMM.Checked         = m_System_Set.m_bUse_DMM;
                chb_Insulate.Checked    = m_System_Set.m_bUse_Ins;
                chb_DAU.Checked         = m_System_Set.m_bUse_DAU;
                chb_BMS.Checked         = m_System_Set.m_bUse_BMS;
                chb_MCZ.Checked         = m_System_Set.m_bUse_MCZ;
                chb_MBT.Checked         = m_System_Set.m_bUse_MBT;
                chb_MUX.Checked         = m_System_Set.m_bUse_MUX;

                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                chb_Chamber.Checked     = m_System_Set.m_bUse_Chamber;
                chb_Chiller.Checked     = m_System_Set.m_bUse_Chiller;
                //-

                if (m_System_Set.m_bUse_BD) { Enabled_Ctrl(lv_BD.Tag, true); Display_System_Setting(lv_BD.Tag); } else { Enabled_Ctrl(lv_BD.Tag); }
                if (m_System_Set.m_bUse_DAQ) { Enabled_Ctrl(lv_DAQ.Tag, true); Display_System_Setting(lv_DAQ.Tag); } else { Enabled_Ctrl(lv_DAQ.Tag); }
                if (m_System_Set.m_bUse_DMM) { Enabled_Ctrl(lv_DMM.Tag, true); Display_System_Setting(lv_DMM.Tag); } else { Enabled_Ctrl(lv_DMM.Tag); }
                if (m_System_Set.m_bUse_Ins) { Enabled_Ctrl(lv_Ins.Tag, true); Display_System_Setting(lv_Ins.Tag); } else { Enabled_Ctrl(lv_Ins.Tag); }
                if (m_System_Set.m_bUse_DAU) { Enabled_Ctrl(lv_DAU.Tag, true); Display_System_Setting(lv_DAU.Tag); } else { Enabled_Ctrl(lv_DAU.Tag); }
                if (m_System_Set.m_bUse_BMS) { Enabled_Ctrl(lv_BMS.Tag, true); Display_System_Setting(lv_BMS.Tag); } else { Enabled_Ctrl(lv_BMS.Tag); }
                if (m_System_Set.m_bUse_MCZ) { Enabled_Ctrl(lv_MxZ.Tag, true); Display_System_Setting(lv_MxZ.Tag); } else { Enabled_Ctrl(lv_MxZ.Tag); }
                if (m_System_Set.m_bUse_MBT) { Enabled_Ctrl(lv_MBT.Tag, true); Display_System_Setting(lv_MBT.Tag); } else { Enabled_Ctrl(lv_MBT.Tag); }
                if (m_System_Set.m_bUse_MUX) { Enabled_Ctrl(lv_MUX.Tag, true); Display_System_Setting(lv_MUX.Tag); } else { Enabled_Ctrl(lv_MUX.Tag); }

                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                if (m_System_Set.m_bUse_Chamber) { Enabled_Ctrl(lv_Chamber.Tag, true); Display_System_Setting(lv_Chamber.Tag); } else { Enabled_Ctrl(lv_Chamber.Tag); }
                if (m_System_Set.m_bUse_Chiller) { Enabled_Ctrl(lv_Chiller.Tag, true); Display_System_Setting(lv_Chiller.Tag); } else { Enabled_Ctrl(lv_Chiller.Tag); }
                //-
            }
            else
            {
                Enabled_Ctrl(-1);
            }
        }

        private void Enabled_Ctrl(object n_Tag, bool n_bEnabled = false)
        {
            switch (n_Tag)
            {
                case "BD":
                    //+ BD
                    lv_BD.Enabled = n_bEnabled;
                    bt_BD_New.Enabled = n_bEnabled;
                    bt_BD_Del.Enabled = n_bEnabled;
                    //-
                    break;
                case "DAQ":
                    //+ DAQ
                    lv_DAQ.Enabled = n_bEnabled;
                    bt_DAQ_New.Enabled = n_bEnabled;
                    bt_DAQ_Del.Enabled = n_bEnabled;
                    //-
                    break;
                case "DMM":
                    //+ DMM
                    lv_DMM.Enabled = n_bEnabled;
                    bt_DMM_New.Enabled = n_bEnabled;
                    bt_DMM_Del.Enabled = n_bEnabled;
                    //-
                    break;
                case "Ins":
                    //+ Insulate
                    lv_Ins.Enabled = n_bEnabled;
                    bt_Insulate_New.Enabled = n_bEnabled;
                    bt_Insulate_Del.Enabled = n_bEnabled;
                    //-
                    break;
                case "DAU":
                    //+ DAU
                    lv_DAU.Enabled = n_bEnabled;
                    bt_DAU_New.Enabled = n_bEnabled;
                    bt_DAU_Del.Enabled = n_bEnabled;
                    //-
                    break;
                case "BMS":
                    //+ BMS
                    lv_BMS.Enabled = n_bEnabled;
                    bt_BMS_New.Enabled = n_bEnabled;
                    bt_BMS_Del.Enabled = n_bEnabled;
                    //-
                    break;
                case "MCZ":
                    //+ MCZ
                    lv_MxZ.Enabled = n_bEnabled;
                    bt_MxZ_New.Enabled = n_bEnabled;
                    bt_MxZ_Del.Enabled = n_bEnabled;
                    //-
                    break;
                case "MBT":
                    //+ MBT
                    lv_MBT.Enabled = n_bEnabled;
                    bt_MBT_New.Enabled = n_bEnabled;
                    bt_MBT_Del.Enabled = n_bEnabled;
                    //-
                    break;
                case "MUX":
                    //+ MUX
                    lv_MUX.Enabled = n_bEnabled;
                    bt_MUX_New.Enabled = n_bEnabled;
                    bt_MUX_Del.Enabled = n_bEnabled;
                    //-
                    break;
                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                case "Chamber":
                    //+ Chamber
                    lv_Chamber.Enabled = n_bEnabled;
                    bt_Chamber_New.Enabled = n_bEnabled;
                    bt_Chamber_Del.Enabled = n_bEnabled;
                    //-
                    break;
                case "Chiller":
                    //+ Chiller
                    lv_Chiller.Enabled = n_bEnabled;
                    bt_Chiller_New.Enabled = n_bEnabled;
                    bt_Chiller_Del.Enabled = n_bEnabled;
                    //-
                    break;
                //-
                default:
                    //+ BD
                    lv_BD.Enabled = n_bEnabled;
                    bt_BD_New.Enabled = n_bEnabled;
                    bt_BD_Del.Enabled = n_bEnabled;
                    //-
                    //+ DAQ
                    lv_DAQ.Enabled = n_bEnabled;
                    bt_DAQ_New.Enabled = n_bEnabled;
                    bt_DAQ_Del.Enabled = n_bEnabled;
                    //-
                    //+ DMM
                    lv_DMM.Enabled = n_bEnabled;
                    bt_DMM_New.Enabled = n_bEnabled;
                    bt_DMM_Del.Enabled = n_bEnabled;
                    //-
                    //+ Insulate
                    lv_Ins.Enabled = n_bEnabled;
                    bt_Insulate_New.Enabled = n_bEnabled;
                    bt_Insulate_Del.Enabled = n_bEnabled;
                    //-
                    //+ DAU
                    lv_DAU.Enabled = n_bEnabled;
                    bt_DAU_New.Enabled = n_bEnabled;
                    bt_DAU_Del.Enabled = n_bEnabled;
                    //-
                    //+ BMS
                    lv_BMS.Enabled = n_bEnabled;
                    bt_BMS_New.Enabled = n_bEnabled;
                    bt_BMS_Del.Enabled = n_bEnabled;
                    //-
                    //+ MCZ
                    lv_MxZ.Enabled = n_bEnabled;
                    bt_MxZ_New.Enabled = n_bEnabled;
                    bt_MxZ_Del.Enabled = n_bEnabled;
                    //-
                    //+ MBT
                    lv_MBT.Enabled = n_bEnabled;
                    bt_MBT_New.Enabled = n_bEnabled;
                    bt_MBT_Del.Enabled = n_bEnabled;
                    //-
                    //+ MUX
                    lv_MUX.Enabled = n_bEnabled;
                    bt_MUX_New.Enabled = n_bEnabled;
                    bt_MUX_Del.Enabled = n_bEnabled;
                    //-
                    //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                    //+ Chamber
                    lv_Chamber.Enabled = n_bEnabled;
                    bt_Chamber_New.Enabled = n_bEnabled;
                    bt_Chamber_Del.Enabled = n_bEnabled;
                    //-
                    //+ Chiller
                    lv_Chiller.Enabled = n_bEnabled;
                    bt_Chiller_New.Enabled = n_bEnabled;
                    bt_Chiller_Del.Enabled = n_bEnabled;
                    //-
                    //-
                    break;
            }
        }

        private void Display_System_Setting(object n_Tag)
        {
            switch (n_Tag)
            {
                case "BD":
                    //+ BD
                    lv_BD.BeginUpdate();
                    if (lv_BD.Items.Count > 0)
                    {
                        lv_BD.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_BD.Count; i++)
                    {
                        if (m_System_Set.m_Sys_BD[i].BD_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_BD[i].BD_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_BD[i].BD_No.ToString());
                            if (m_System_Set.m_Sys_BD[i].BD_Type > -1)
                            {
                                n_Item.SubItems.Add(cb_BD_Type.Items[m_System_Set.m_Sys_BD[i].BD_Type].ToString());
                            }
                            else
                            {
                                n_Item.SubItems.Add("");
                            }
                            n_Item.SubItems.Add(m_System_Set.m_Sys_BD[i].BD_CH_Cnt.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_BD[i].BD_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_BD[i].BD_TCP_Port.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_BD[i].BD_COM_Port.ToString());

                            lv_BD.Items.Add(n_Item);
                        }
                    }
                    lv_BD.EndUpdate();
                    //-
                    break;
                case "DAQ":
                    //+ DAQ
                    lv_DAQ.BeginUpdate();
                    if (lv_DAQ.Items.Count > 0)
                    {
                        lv_DAQ.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_DAQ.Count; i++)
                    {
                        if (m_System_Set.m_Sys_DAQ[i].DAQ_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_DAQ[i].DAQ_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DAQ[i].DAQ_No.ToString());
                            if (m_System_Set.m_Sys_DAQ[i].DAQ_ComType > -1)
                            {
                                n_Item.SubItems.Add(cb_DAQ_ComType.Items[m_System_Set.m_Sys_DAQ[i].DAQ_ComType].ToString());
                            }
                            else
                            {
                                n_Item.SubItems.Add("");
                            }
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DAQ[i].DAQ_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DAQ[i].DAQ_TCP_Port.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DAQ[i].DAQ_COM_Port.ToString());

                            lv_DAQ.Items.Add(n_Item);
                        }
                    }
                    lv_DAQ.EndUpdate();
                    //-
                    break;
                case "DMM":
                    //+ DMM
                    lv_DMM.BeginUpdate();
                    if (lv_DMM.Items.Count > 0)
                    {
                        lv_DMM.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_DMM.Count; i++)
                    {
                        if (m_System_Set.m_Sys_DMM[i].DMM_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_DMM[i].DMM_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DMM[i].DMM_No.ToString());
                            if (m_System_Set.m_Sys_DMM[i].DMM_ComType > -1)
                            {
                                n_Item.SubItems.Add(cb_DMM_ComType.Items[m_System_Set.m_Sys_DMM[i].DMM_ComType].ToString());
                            }
                            else
                            {
                                n_Item.SubItems.Add("");
                            }
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DMM[i].DMM_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DMM[i].DMM_TCP_Port.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DMM[i].DMM_COM_Port.ToString());

                            lv_DMM.Items.Add(n_Item);
                        }
                    }
                    lv_DMM.EndUpdate();
                    //-
                    break;
                case "Ins":
                    //+ Insulate
                    lv_Ins.BeginUpdate();
                    if (lv_Ins.Items.Count > 0)
                    {
                        lv_Ins.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_Ins.Count; i++)
                    {
                        if (m_System_Set.m_Sys_Ins[i].Ins_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_Ins[i].Ins_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Ins[i].Ins_No.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Ins[i].Ins_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Ins[i].Ins_TCP_Port.ToString());

                            lv_Ins.Items.Add(n_Item);
                        }
                    }
                    lv_Ins.EndUpdate();
                    //-
                    break;
                case "DAU":
                    //+ DAU
                    lv_DAU.BeginUpdate();
                    if (lv_DAU.Items.Count > 0)
                    {
                        lv_DAU.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_DAU.Count; i++)
                    {
                        if (m_System_Set.m_Sys_DAU[i].DAU_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_DAU[i].DAU_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DAU[i].DAU_No.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DAU[i].DAU_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_DAU[i].DAU_TCP_Port.ToString());

                            lv_DAU.Items.Add(n_Item);
                        }
                    }
                    lv_DAU.EndUpdate();
                    //-
                    break;
                case "BMS":
                    //+ BMS
                    lv_BMS.BeginUpdate();
                    if (lv_BMS.Items.Count > 0)
                    {
                        lv_BMS.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_BMS.Count; i++)
                    {
                        if (m_System_Set.m_Sys_BMS[i].BMS_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_BMS[i].BMS_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_BMS[i].BMS_No.ToString());
                            if (m_System_Set.m_Sys_BMS[i].BMS_Protocol > -1)
                            {
                                n_Item.SubItems.Add(cb_BMS_Protocol.Items[m_System_Set.m_Sys_BMS[i].BMS_Protocol].ToString());
                            }
                            else
                            {
                                n_Item.SubItems.Add("");
                            }
                            if (m_System_Set.m_Sys_BMS[i].BMS_ComType > -1)
                            {
                                n_Item.SubItems.Add(cb_BMS_ComType.Items[m_System_Set.m_Sys_BMS[i].BMS_ComType].ToString());
                            }
                            else
                            {
                                n_Item.SubItems.Add("");
                            }
                            n_Item.SubItems.Add(m_System_Set.m_Sys_BMS[i].BMS_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_BMS[i].BMS_TCP_Port.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_BMS[i].BMS_COM_Port.ToString());

                            lv_BMS.Items.Add(n_Item);
                        }
                    }
                    lv_BMS.EndUpdate();
                    //-
                    break;
                case "MCZ":
                    //+ MCZ
                    lv_MxZ.BeginUpdate();
                    if (lv_MxZ.Items.Count > 0)
                    {
                        lv_MxZ.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_MCZ.Count; i++)
                    {
                        if (m_System_Set.m_Sys_MCZ[i].MCZ_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_MCZ[i].MCZ_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_MCZ[i].MCZ_No.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_MCZ[i].MCZ_COM_Port.ToString());

                            lv_MxZ.Items.Add(n_Item);
                        }
                    }
                    lv_MxZ.EndUpdate();
                    //-
                    break;
                case "MBT":
                    //+ MBT
                    lv_MBT.BeginUpdate();
                    if (lv_MBT.Items.Count > 0)
                    {
                        lv_MBT.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_MBT.Count; i++)
                    {
                        if (m_System_Set.m_Sys_MBT[i].MBT_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_MBT[i].MBT_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_MBT[i].MBT_No.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_MBT[i].MBT_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_MBT[i].MBT_TCP_Port.ToString());

                            lv_MBT.Items.Add(n_Item);
                        }
                    }
                    lv_MBT.EndUpdate();
                    //-
                    break;
                case "MUX":
                    //+ MUX
                    lv_MUX.BeginUpdate();
                    if (lv_MUX.Items.Count > 0)
                    {
                        lv_MUX.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_MUX.Count; i++)
                    {
                        if (m_System_Set.m_Sys_MUX[i].MUX_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_MUX[i].MUX_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_MUX[i].MUX_No.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_MUX[i].MUX_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_MUX[i].MUX_TCP_Port.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_MUX[i].MUX_CH_Cnt.ToString());

                            lv_MUX.Items.Add(n_Item);
                        }
                    }
                    lv_MUX.EndUpdate();
                    //-
                    break;
                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                case "Chamber":
                    //+ Chamber
                    lv_Chamber.BeginUpdate();
                    if (lv_Chamber.Items.Count > 0)
                    {
                        lv_Chamber.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_Chamber.Count; i++)
                    {
                        if (m_System_Set.m_Sys_Chamber[i].Chamber_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_Chamber[i].Chamber_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Chamber[i].Chamber_No.ToString());
                            if (m_System_Set.m_Sys_Chamber[i].Chamber_ComType > -1)
                            {
                                n_Item.SubItems.Add(cb_Chamber_ComType.Items[m_System_Set.m_Sys_Chamber[i].Chamber_ComType].ToString());
                            }
                            else
                            {
                                n_Item.SubItems.Add("");
                            }
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Chamber[i].Chamber_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Chamber[i].Chamber_TCP_Port.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Chamber[i].Chamber_COM_Port.ToString());

                            lv_Chamber.Items.Add(n_Item);
                        }
                    }
                    lv_Chamber.EndUpdate();
                    //-
                    break;
                case "Chiller":
                    //+ Chiller
                    lv_Chiller.BeginUpdate();
                    if (lv_Chiller.Items.Count > 0)
                    {
                        lv_Chiller.Items.Clear();
                    }

                    for (int i = 0; i < m_System_Set.m_Sys_Chiller.Count; i++)
                    {
                        if (m_System_Set.m_Sys_Chiller[i].Chiller_No > 0)
                        {
                            ListViewItem n_Item = new ListViewItem("");
                            n_Item.Checked = m_System_Set.m_Sys_Chiller[i].Chiller_Use;
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Chiller[i].Chiller_No.ToString());
                            if (m_System_Set.m_Sys_Chiller[i].Chiller_ComType > -1)
                            {
                                n_Item.SubItems.Add(cb_DAQ_ComType.Items[m_System_Set.m_Sys_Chiller[i].Chiller_ComType].ToString());
                            }
                            else
                            {
                                n_Item.SubItems.Add("");
                            }
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Chiller[i].Chiller_IP);
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Chiller[i].Chiller_TCP_Port.ToString());
                            n_Item.SubItems.Add(m_System_Set.m_Sys_Chiller[i].Chiller_COM_Port.ToString());

                            lv_Chiller.Items.Add(n_Item);
                        }
                    }
                    lv_Chiller.EndUpdate();
                    //-
                    break;
                //-
            }
        }

        private void ckb_Use_MouseClick(object sender, MouseEventArgs e)
        {
            CheckBox n_chb_Sender = (CheckBox)sender;
            Enabled_Ctrl(n_chb_Sender.Tag, n_chb_Sender.Checked);

            if (n_chb_Sender.Checked)
            {
                Display_System_Setting(n_chb_Sender.Tag);
            }
        }

        private void bt_New_Click(object sender, EventArgs e)
        {
            Button n_Btn = (Button)sender;
            ListView_Add(n_Btn.Tag);
        }

        private void ListView_Add(object n_tag)
        {
            ListViewItem n_Item = new ListViewItem("");
            n_Item.Checked = false;

            switch (n_tag)
            {
                case "BD":
                    if (lv_BD.Items.Count > 0) { n_Item.SubItems.Add((lv_BD.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_BD.Items.Add(n_Item);
                    break;
                case "DAQ":
                    if (lv_DAQ.Items.Count > 0) { n_Item.SubItems.Add((lv_DAQ.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_DAQ.Items.Add(n_Item);
                    break;
                case "DMM":
                    if (lv_DMM.Items.Count > 0) { n_Item.SubItems.Add((lv_DMM.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_DMM.Items.Add(n_Item);
                    break;
                case "Ins":
                    if (lv_Ins.Items.Count > 0) { n_Item.SubItems.Add((lv_Ins.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_Ins.Items.Add(n_Item);
                    break;
                case "DAU":
                    if (lv_DAU.Items.Count > 0) { n_Item.SubItems.Add((lv_DAU.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_DAU.Items.Add(n_Item);
                    break;
                case "BMS":
                    if (lv_BMS.Items.Count > 0) { n_Item.SubItems.Add((lv_BMS.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_BMS.Items.Add(n_Item);
                    break;
                case "MCZ":
                    if (lv_MxZ.Items.Count > 0) { n_Item.SubItems.Add((lv_MxZ.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");

                    lv_MxZ.Items.Add(n_Item);
                    break;
                case "MBT":
                    if (lv_MBT.Items.Count > 0) { n_Item.SubItems.Add((lv_MBT.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_MBT.Items.Add(n_Item);
                    break;
                case "MUX":
                    if (lv_MUX.Items.Count > 0) { n_Item.SubItems.Add((lv_MUX.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_MUX.Items.Add(n_Item);
                    break;
                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                case "Chamber":
                    if (lv_Chamber.Items.Count > 0) { n_Item.SubItems.Add((lv_Chamber.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_Chamber.Items.Add(n_Item);
                    break;
                case "Chiller":
                    if (lv_Chiller.Items.Count > 0) { n_Item.SubItems.Add((lv_Chiller.Items.Count + 1).ToString()); } else { n_Item.SubItems.Add("1"); }
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");
                    n_Item.SubItems.Add("");

                    lv_Chiller.Items.Add(n_Item);
                    break;
                //-
            }
        }

        private void bt_Del_Click(object sender, EventArgs e)
        {
            Button n_Btn = (Button)sender;
            ListView_Del(n_Btn.Tag);
        }

        private void ListView_Del(object n_tag)
        {
            switch (n_tag)
            {
                case "BD":
                    if (lv_BD.Items.Count > 0) { lv_BD.Items.RemoveAt(lv_BD.Items.Count - 1); }
                    break;
                case "DAQ":
                    if (lv_DAQ.Items.Count > 0) { lv_DAQ.Items.RemoveAt(lv_DAQ.Items.Count - 1); }
                    break;
                case "DMM":
                    if (lv_DMM.Items.Count > 0) { lv_DMM.Items.RemoveAt(lv_DMM.Items.Count - 1); }
                    break;
                case "Ins":
                    if (lv_Ins.Items.Count > 0) { lv_Ins.Items.RemoveAt(lv_Ins.Items.Count - 1); }
                    break;
                case "DAU":
                    if (lv_DAU.Items.Count > 0) { lv_DAU.Items.RemoveAt(lv_DAU.Items.Count - 1); }
                    break;
                case "BMS":
                    if (lv_BMS.Items.Count > 0) { lv_BMS.Items.RemoveAt(lv_BMS.Items.Count - 1); }
                    break;
                case "MCZ":
                    if (lv_MxZ.Items.Count > 0) { lv_MxZ.Items.RemoveAt(lv_MxZ.Items.Count - 1); }
                    break;
                case "MBT":
                    if (lv_MBT.Items.Count > 0) { lv_MBT.Items.RemoveAt(lv_MBT.Items.Count - 1); }
                    break;
                case "MUX":
                    if (lv_MUX.Items.Count > 0) { lv_MUX.Items.RemoveAt(lv_MUX.Items.Count - 1); }
                    break;
                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                case "Chamber":
                    if (lv_Chamber.Items.Count > 0) { lv_Chamber.Items.RemoveAt(lv_Chamber.Items.Count - 1); }
                    break;
                case "Chiller":
                    if (lv_Chiller.Items.Count > 0) { lv_Chiller.Items.RemoveAt(lv_Chiller.Items.Count - 1); }
                    break;
                //-
            }
        }

        private void ListView_MouseClick(object sender, MouseEventArgs e)
        {
            ListView n_ListView = (ListView)sender;

            ListViewItem n_Item = n_ListView.GetItemAt(e.X, e.Y);
            ListViewItem.ListViewSubItem n_ItemSub = n_Item.GetSubItemAt(e.X, e.Y);

            if (n_Item != null && n_ItemSub != null)
            {
                ListView_Edit(n_ListView.Tag, n_Item, n_ItemSub);
            }
        }

        private void ListView_Edit(object n_tag, ListViewItem n_Item, ListViewItem.ListViewSubItem n_ItemSub)
        {
            int n_idxSub = n_Item.SubItems.IndexOf(n_ItemSub);

            int n_Posleft = n_ItemSub.Bounds.Left + 2;
            int n_PosWidth = n_ItemSub.Bounds.Width;

            if (n_idxSub == 0 && n_idxSub == 1)
            {
                return;
            }

            switch (n_tag)
            {
                case "BD":
                    ListView_Edit_BD(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                case "DAQ":
                    ListView_Edit_DAQ(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                case "DMM":
                    ListView_Edit_DMM(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                case "Ins":
                    ListView_Edit_Ins(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                case "DAU":
                    ListView_Edit_DAU(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                case "BMS":
                    ListView_Edit_BMS(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                case "MCZ":
                    ListView_Edit_MCZ(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                case "MBT":
                    ListView_Edit_MBT(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                case "MUX":
                    ListView_Edit_MUX(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                case "Chamber":
                    ListView_Edit_Chamber(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                case "Chiller":
                    ListView_Edit_Chiller(n_ItemSub, n_idxSub, n_Posleft, n_PosWidth);
                    break;
                //-
            }
        }

        private void ListView_Edit_BD(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2)
            {
                cb_BD_Type.SetBounds(n_Posleft + lv_BD.Left, n_ItemSub.Bounds.Top + lv_BD.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_BD_Type.Items.Count; i++)
                    {
                        if (cb_BD_Type.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_BD_Type.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_BD_Type.Show();
                cb_BD_Type.Focus();
            }
            else if (n_idxSub == 3 || n_idxSub == 4 || n_idxSub == 5)
            {
                txt_BD_Input.SetBounds(n_Posleft + lv_BD.Left, n_ItemSub.Bounds.Top + lv_BD.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_BD_Input.Text = "";
                }
                else
                {
                    txt_BD_Input.Text = n_ItemSub.Text;
                }

                txt_BD_Input.Show();
                txt_BD_Input.Focus();
                txt_BD_Input.SelectAll();
            }
            else if (n_idxSub == 6)
            {
                cb_BD_ComPort.SetBounds(n_Posleft + lv_BD.Left, n_ItemSub.Bounds.Top + lv_BD.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_BD_ComPort.Items.Count; i++)
                    {
                        if (cb_BD_ComPort.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_BD_ComPort.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_BD_ComPort.Show();
                cb_BD_ComPort.Focus();
            }
            m_CurSubItem_BD = n_ItemSub;
        }

        private void ListView_Edit_DAQ(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2)
            {
                cb_DAQ_ComType.SetBounds(n_Posleft + lv_DAQ.Left, n_ItemSub.Bounds.Top + lv_DAQ.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_DAQ_ComType.Items.Count; i++)
                    {
                        if (cb_DAQ_ComType.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_DAQ_ComType.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_DAQ_ComType.Show();
                cb_DAQ_ComType.Focus();
            }
            else if (n_idxSub == 3 || n_idxSub == 4)
            {
                txt_DAQ_Input.SetBounds(n_Posleft + lv_DAQ.Left, n_ItemSub.Bounds.Top + lv_DAQ.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_DAQ_Input.Text = "";
                }
                else
                {
                    txt_DAQ_Input.Text = n_ItemSub.Text;
                }

                txt_DAQ_Input.Show();
                txt_DAQ_Input.Focus();
                txt_DAQ_Input.SelectAll();
            }
            else if (n_idxSub == 5)
            {
                cb_DAQ_ComPort.SetBounds(n_Posleft + lv_DAQ.Left, n_ItemSub.Bounds.Top + lv_DAQ.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_DAQ_ComPort.Items.Count; i++)
                    {
                        if (cb_DAQ_ComPort.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_DAQ_ComPort.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_DAQ_ComPort.Show();
                cb_DAQ_ComPort.Focus();
            }

            m_CurSubItem_DAQ = n_ItemSub;
        }

        private void ListView_Edit_DMM(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2)
            {
                cb_DMM_ComType.SetBounds(n_Posleft + lv_DMM.Left, n_ItemSub.Bounds.Top + lv_DMM.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_DMM_ComType.Items.Count; i++)
                    {
                        if (cb_DMM_ComType.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_DMM_ComType.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_DMM_ComType.Show();
                cb_DMM_ComType.Focus();
            }
            else if (n_idxSub == 3 || n_idxSub == 4)
            {
                txt_DMM_Input.SetBounds(n_Posleft + lv_DMM.Left, n_ItemSub.Bounds.Top + lv_DMM.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_DMM_Input.Text = "";
                }
                else
                {
                    txt_DMM_Input.Text = n_ItemSub.Text;
                }

                txt_DMM_Input.Show();
                txt_DMM_Input.Focus();
                txt_DMM_Input.SelectAll();
            }
            else if (n_idxSub == 5)
            {
                cb_DMM_ComPort.SetBounds(n_Posleft + lv_DMM.Left, n_ItemSub.Bounds.Top + lv_DMM.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_DMM_ComPort.Items.Count; i++)
                    {
                        if (cb_DMM_ComPort.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_DMM_ComPort.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_DMM_ComPort.Show();
                cb_DMM_ComPort.Focus();
            }

            m_CurSubItem_DMM = n_ItemSub;
        }

        private void ListView_Edit_Ins(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2 || n_idxSub == 3)
            {
                txt_insulate_Input.SetBounds(n_Posleft + lv_Ins.Left, n_ItemSub.Bounds.Top + lv_Ins.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_insulate_Input.Text = "";
                }
                else
                {
                    txt_insulate_Input.Text = n_ItemSub.Text;
                }

                txt_insulate_Input.Show();
                txt_insulate_Input.Focus();
                txt_insulate_Input.SelectAll();
            }
            m_CurSubItem_Ins = n_ItemSub;
        }

        private void ListView_Edit_DAU(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2 || n_idxSub == 3)
            {
                txt_DAU_Input.SetBounds(n_Posleft + lv_DAU.Left, n_ItemSub.Bounds.Top + lv_DAU.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_DAU_Input.Text = "";
                }
                else
                {
                    txt_DAU_Input.Text = n_ItemSub.Text;
                }

                txt_DAU_Input.Show();
                txt_DAU_Input.Focus();
                txt_DAU_Input.SelectAll();
            }
            m_CurSubItem_DAU = n_ItemSub;
        }

        private void ListView_Edit_BMS(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2)
            {
                cb_BMS_Protocol.SetBounds(n_Posleft + lv_BMS.Left, n_ItemSub.Bounds.Top + lv_BMS.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_BMS_Protocol.Items.Count; i++)
                    {
                        if (cb_BMS_Protocol.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_BMS_Protocol.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_BMS_Protocol.Show();
                cb_BMS_Protocol.Focus();
            }
            else if (n_idxSub == 3)
            {
                cb_BMS_ComType.SetBounds(n_Posleft + lv_BMS.Left, n_ItemSub.Bounds.Top + lv_BMS.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_BMS_ComType.Items.Count; i++)
                    {
                        if (cb_BMS_ComType.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_BMS_ComType.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_BMS_ComType.Show();
                cb_BMS_ComType.Focus();
            }
            else if (n_idxSub == 4 || n_idxSub == 5)
            {
                txt_BMS_Input.SetBounds(n_Posleft + lv_BMS.Left, n_ItemSub.Bounds.Top + lv_BMS.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_BMS_Input.Text = "";
                }
                else
                {
                    txt_BMS_Input.Text = n_ItemSub.Text;
                }

                txt_BMS_Input.Show();
                txt_BMS_Input.Focus();
                txt_BMS_Input.SelectAll();
            }
            else if (n_idxSub == 6)
            {
                cb_BMS_ComPort.SetBounds(n_Posleft + lv_BMS.Left, n_ItemSub.Bounds.Top + lv_BMS.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_BMS_ComPort.Items.Count; i++)
                    {
                        if (cb_BMS_ComPort.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_BMS_ComPort.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_BMS_ComPort.Show();
                cb_BMS_ComPort.Focus();
            }

            m_CurSubItem_BMS = n_ItemSub;
        }

        private void ListView_Edit_MCZ(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2)
            {
                cb_MxZ_ComPort.SetBounds(n_Posleft + lv_MxZ.Left, n_ItemSub.Bounds.Top + lv_MxZ.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_MxZ_ComPort.Items.Count; i++)
                    {
                        if (cb_MxZ_ComPort.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_MxZ_ComPort.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_MxZ_ComPort.Show();
                cb_MxZ_ComPort.Focus();
            }

            m_CurSubItem_MCZ = n_ItemSub;
        }

        private void ListView_Edit_MBT(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2 || n_idxSub == 3)
            {
                txt_MBT_Input.SetBounds(n_Posleft + lv_MBT.Left, n_ItemSub.Bounds.Top + lv_MBT.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_MBT_Input.Text = "";
                }
                else
                {
                    txt_MBT_Input.Text = n_ItemSub.Text;
                }

                txt_MBT_Input.Show();
                txt_MBT_Input.Focus();
                txt_MBT_Input.SelectAll();
            }
            m_CurSubItem_MBT = n_ItemSub;
        }

        private void ListView_Edit_MUX(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (2 <= n_idxSub && n_idxSub <= 4)
            {
                txt_MUX_Input.SetBounds(n_Posleft + lv_MUX.Left, n_ItemSub.Bounds.Top + lv_MUX.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_MUX_Input.Text = "";
                }
                else
                {
                    txt_MUX_Input.Text = n_ItemSub.Text;
                }

                txt_MUX_Input.Show();
                txt_MUX_Input.Focus();
                txt_MUX_Input.SelectAll();
            }
            m_CurSubItem_MUX = n_ItemSub;
        }

        //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
        private void ListView_Edit_Chamber(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2)
            {
                cb_Chamber_ComType.SetBounds(n_Posleft + lv_Chamber.Left, n_ItemSub.Bounds.Top + lv_Chamber.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_Chamber_ComType.Items.Count; i++)
                    {
                        if (cb_Chamber_ComType.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_Chamber_ComType.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_Chamber_ComType.Show();
                cb_Chamber_ComType.Focus();
            }
            else if (n_idxSub == 3 || n_idxSub == 4)
            {
                txt_Chamber_Input.SetBounds(n_Posleft + lv_Chamber.Left, n_ItemSub.Bounds.Top + lv_Chamber.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_Chamber_Input.Text = "";
                }
                else
                {
                    txt_Chamber_Input.Text = n_ItemSub.Text;
                }

                txt_Chamber_Input.Show();
                txt_Chamber_Input.Focus();
                txt_Chamber_Input.SelectAll();
            }
            else if (n_idxSub == 5)
            {
                cb_Chamber_ComPort.SetBounds(n_Posleft + lv_Chamber.Left, n_ItemSub.Bounds.Top + lv_Chamber.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_Chamber_ComPort.Items.Count; i++)
                    {
                        if (cb_Chamber_ComPort.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_Chamber_ComPort.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_Chamber_ComPort.Show();
                cb_Chamber_ComPort.Focus();
            }

            m_CurSubItem_Chamber = n_ItemSub;
        }

        private void ListView_Edit_Chiller(ListViewItem.ListViewSubItem n_ItemSub, int n_idxSub, int n_Posleft, int n_PosWidth)
        {
            if (n_idxSub == 2)
            {
                cb_Chiller_ComType.SetBounds(n_Posleft + lv_Chiller.Left, n_ItemSub.Bounds.Top + lv_Chiller.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_Chiller_ComType.Items.Count; i++)
                    {
                        if (cb_Chiller_ComType.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_Chiller_ComType.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_Chiller_ComType.Show();
                cb_Chiller_ComType.Focus();
            }
            else if (n_idxSub == 3 || n_idxSub == 4)
            {
                txt_Chiller_Input.SetBounds(n_Posleft + lv_Chiller.Left, n_ItemSub.Bounds.Top + lv_Chiller.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    txt_Chiller_Input.Text = "";
                }
                else
                {
                    txt_Chiller_Input.Text = n_ItemSub.Text;
                }

                txt_Chiller_Input.Show();
                txt_Chiller_Input.Focus();
                txt_Chiller_Input.SelectAll();
            }
            else if (n_idxSub == 5)
            {
                cb_Chiller_ComPort.SetBounds(n_Posleft + lv_Chiller.Left, n_ItemSub.Bounds.Top + lv_Chiller.Top, n_PosWidth, n_ItemSub.Bounds.Height);

                if (!string.IsNullOrEmpty(n_ItemSub.Text))
                {
                    for (int i = 0; i < cb_Chiller_ComPort.Items.Count; i++)
                    {
                        if (cb_Chiller_ComPort.Items[i].Equals(n_ItemSub.Text))
                        {
                            cb_Chiller_ComPort.SelectedIndex = i;
                            break;
                        }
                    }
                }

                cb_Chiller_ComPort.Show();
                cb_Chiller_ComPort.Focus();
            }

            m_CurSubItem_Chiller = n_ItemSub;
        }
        //-

        private void ComboBox_Leave(object sender, EventArgs e)
        {
            ComboBox n_ComboBox = (ComboBox)sender;
            string n_Selected_Text = n_ComboBox.Text;
            n_ComboBox.Hide();

            m_bIsEdit = true;

            switch (n_ComboBox.Tag)
            {
                case "BD_Type":
                case "BD_ComPort":
                    m_CurSubItem_BD.Text = n_Selected_Text;
                    break;
                case "DAQ_ComType":
                case "DAQ_ComPort":
                    m_CurSubItem_DAQ.Text = n_Selected_Text;
                    break;
                case "DMM_ComType":
                case "DMM_ComPort":
                    m_CurSubItem_DMM.Text = n_Selected_Text;
                    break;
                case "BMS_Protocol":
                case "BMS_ComType":
                case "BMS_ComPort":
                    m_CurSubItem_BMS.Text = n_Selected_Text;
                    break;
                case "MCZ_ComPort":
                    m_CurSubItem_MCZ.Text = n_Selected_Text;
                    break;
                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                case "Chamber_ComType":
                case "Chamber_ComPort":
                    m_CurSubItem_Chamber.Text = n_Selected_Text;
                    break;
                case "Chiller_ComType":
                case "Chiller_ComPort":
                    m_CurSubItem_Chiller.Text = n_Selected_Text;
                    break;
                //-
            }
        }

        private void txt_Input_KeyDown(object sender, KeyEventArgs e)
        {
            TextBox n_TextBox = (TextBox)sender;
            m_bIsEdit = true;


            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;
                    Set_Input_Text(n_TextBox.Tag, n_TextBox.Text);
                    n_TextBox.Hide();
                    break;
                case Keys.Escape:
                    e.Handled = true;
                    n_TextBox.Hide();
                    break;
                default:
                    return;
            }
        }

        private void Set_Input_Text(object n_tag, string n_InputText)
        {
            switch (n_tag)
            {
                case "BD":
                    m_CurSubItem_BD.Text = n_InputText;
                    lv_BD.Focus();
                    break;
                case "DAQ":
                    m_CurSubItem_DAQ.Text = n_InputText;
                    lv_DAQ.Focus();
                    break;
                case "DMM":
                    m_CurSubItem_DMM.Text = n_InputText;
                    lv_DMM.Focus();
                    break;
                case "Ins":
                    m_CurSubItem_Ins.Text = n_InputText;
                    lv_Ins.Focus();
                    break;
                case "DAU":
                    m_CurSubItem_DAU.Text = n_InputText;
                    lv_DAU.Focus();
                    break;
                case "BMS":
                    m_CurSubItem_BMS.Text = n_InputText;
                    lv_BMS.Focus();
                    break;
                case "MCZ":
                    m_CurSubItem_MCZ.Text = n_InputText;
                    lv_MxZ.Focus();
                    break;
                case "MBT":
                    m_CurSubItem_MBT.Text = n_InputText;
                    lv_MBT.Focus();
                    break;
                case "MUX":
                    m_CurSubItem_MUX.Text = n_InputText;
                    lv_MUX.Focus();
                    break;
                //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
                case "Chamber":
                    m_CurSubItem_Chamber.Text = n_InputText;
                    lv_Chamber.Focus();
                    break;
                case "Chiller":
                    m_CurSubItem_Chiller.Text = n_InputText;
                    lv_Chiller.Focus();
                    break;
                //-
            }
        }

        private void txt_Input_Leave(object sender, EventArgs e)
        {
            TextBox n_TextBox = (TextBox)sender;
            n_TextBox.Hide();
        }

        private void bt_Init_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("전체 설정 값을 초기화 하시겠습니까?\n(수정하시던 내용은 저장되지 않습니다.)", "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Init_Ctrl();
            }
        }

        private void bt_Ok_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("현재 수정한 내용을 저장 하시겠습니까?", "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Save_System_Setting();
                m_System_Set.Save_System_Setting();

                OnBoardInfoUpdated?.Invoke();

                m_bIsEdit = false;

                //var d = MessageBox.Show("저장을 완료하였습니다.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                var d = MessageBox.Show("저장을 완료하였습니다.\n\n해당 내용을 적용하시려면 ABTProV2 프로그램을\n종료 후 재시작 해주세요.", "ABT System", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Save_System_Setting()
        {
            m_System_Set.m_bUse_BD = chb_BD.Checked;
            m_System_Set.m_bUse_DAQ = chb_DAQ.Checked;
            m_System_Set.m_bUse_DMM = chb_DMM.Checked;
            m_System_Set.m_bUse_Ins = chb_Insulate.Checked;
            m_System_Set.m_bUse_DAU = chb_DAU.Checked;
            m_System_Set.m_bUse_BMS = chb_BMS.Checked;
            m_System_Set.m_bUse_MCZ = chb_MCZ.Checked;
            m_System_Set.m_bUse_MBT = chb_MBT.Checked;
            m_System_Set.m_bUse_MUX = chb_MUX.Checked;

            //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
            m_System_Set.m_bUse_Chamber = chb_Chamber.Checked;
            m_System_Set.m_bUse_Chiller = chb_Chiller.Checked;
            //-

            //+ BD
            if (lv_BD.Items.Count > 0)
            {
                if(m_System_Set.m_Sys_BD.Count > 0)
                {
                    m_System_Set.m_Sys_BD.Clear();
                }

                for (int i = 0; i < lv_BD.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_BD.Items[i];

                    Sys_Set_BD n_Data = new Sys_Set_BD();

                    n_Data.BD_Use = n_Item.Checked;
                    n_Data.BD_No = int.Parse(n_Item.SubItems[1].Text);

                    for(int k = 0; k < cb_BD_Type.Items.Count; k++)
                    {
                        if(cb_BD_Type.Items[k].Equals(n_Item.SubItems[2].Text))
                        {
                            n_Data.BD_Type = k;
                            break;
                        }
                    }
                    if (!int.TryParse(n_Item.SubItems[3].Text, out n_Data.BD_CH_Cnt))
                    {
                        n_Data.BD_CH_Cnt = -1;
                    }
                    n_Data.BD_IP = n_Item.SubItems[4].Text;
                    if(!int.TryParse(n_Item.SubItems[5].Text, out n_Data.BD_TCP_Port))
                    {
                        n_Data.BD_TCP_Port = -1;
                    }
                    n_Data.BD_COM_Port = n_Item.SubItems[6].Text;

                    m_System_Set.m_Sys_BD.Add(n_Data);
                }
            }
            //-
            //+ DAQ
            if (lv_DAQ.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_DAQ.Count > 0)
                {
                    m_System_Set.m_Sys_DAQ.Clear();
                }

                for (int i = 0; i < lv_DAQ.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_DAQ.Items[i];

                    Sys_Set_DAQ n_Data = new Sys_Set_DAQ();

                    n_Data.DAQ_Use = n_Item.Checked;
                    n_Data.DAQ_No = int.Parse(n_Item.SubItems[1].Text);

                    for (int k = 0; k < cb_DAQ_ComType.Items.Count; k++)
                    {
                        if (cb_DAQ_ComType.Items[k].Equals(n_Item.SubItems[2].Text))
                        {
                            n_Data.DAQ_ComType = k;
                            break;
                        }
                    }
                    n_Data.DAQ_IP = n_Item.SubItems[3].Text;
                    if (!int.TryParse(n_Item.SubItems[4].Text, out n_Data.DAQ_TCP_Port))
                    {
                        n_Data.DAQ_TCP_Port = -1;
                    }
                    n_Data.DAQ_COM_Port = n_Item.SubItems[5].Text;

                    m_System_Set.m_Sys_DAQ.Add(n_Data);
                }
            }
            //-
            //+ DMM
            if (lv_DMM.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_DMM.Count > 0)
                {
                    m_System_Set.m_Sys_DMM.Clear();
                }

                for (int i = 0; i < lv_DMM.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_DMM.Items[i];

                    Sys_Set_DMM n_Data = new Sys_Set_DMM();

                    n_Data.DMM_Use = n_Item.Checked;
                    n_Data.DMM_No = int.Parse(n_Item.SubItems[1].Text);

                    for (int k = 0; k < cb_DMM_ComType.Items.Count; k++)
                    {
                        if (cb_DMM_ComType.Items[k].Equals(n_Item.SubItems[2].Text))
                        {
                            n_Data.DMM_ComType = k;
                            break;
                        }
                    }
                    n_Data.DMM_IP = n_Item.SubItems[3].Text;
                    if (!int.TryParse(n_Item.SubItems[4].Text, out n_Data.DMM_TCP_Port))
                    {
                        n_Data.DMM_TCP_Port = -1;
                    }
                    n_Data.DMM_COM_Port = n_Item.SubItems[5].Text;

                    m_System_Set.m_Sys_DMM.Add(n_Data);
                }
            }
            //-
            //+ Insulate
            if (lv_Ins.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_Ins.Count > 0)
                {
                    m_System_Set.m_Sys_Ins.Clear();
                }

                for (int i = 0; i < lv_Ins.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_Ins.Items[i];

                    Sys_Set_Insulate n_Data = new Sys_Set_Insulate();

                    n_Data.Ins_Use = n_Item.Checked;
                    n_Data.Ins_No = int.Parse(n_Item.SubItems[1].Text);
                    n_Data.Ins_IP = n_Item.SubItems[2].Text;
                    if (!int.TryParse(n_Item.SubItems[3].Text, out n_Data.Ins_TCP_Port))
                    {
                        n_Data.Ins_TCP_Port = -1;
                    }

                    m_System_Set.m_Sys_Ins.Add(n_Data);
                }
            }
            //-
            //+ DAU
            if (lv_DAU.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_DAU.Count > 0)
                {
                    m_System_Set.m_Sys_DAU.Clear();
                }

                for (int i = 0; i < lv_DAU.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_DAU.Items[i];

                    Sys_Set_DAU n_Data = new Sys_Set_DAU();

                    n_Data.DAU_Use = n_Item.Checked;
                    n_Data.DAU_No = int.Parse(n_Item.SubItems[1].Text);
                    n_Data.DAU_IP = n_Item.SubItems[2].Text;
                    if (!int.TryParse(n_Item.SubItems[3].Text, out n_Data.DAU_TCP_Port))
                    {
                        n_Data.DAU_TCP_Port = -1;
                    }

                    m_System_Set.m_Sys_DAU.Add(n_Data);
                }
            }
            //-
            //+ BMS
            if (lv_BMS.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_BMS.Count > 0)
                {
                    m_System_Set.m_Sys_BMS.Clear();
                }

                for (int i = 0; i < lv_BMS.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_BMS.Items[i];

                    Sys_Set_BMS n_Data = new Sys_Set_BMS();

                    n_Data.BMS_Use = n_Item.Checked;
                    n_Data.BMS_No = int.Parse(n_Item.SubItems[1].Text);

                    for (int k = 0; k < cb_BMS_Protocol.Items.Count; k++)
                    {
                        if (cb_BMS_Protocol.Items[k].Equals(n_Item.SubItems[2].Text))
                        {
                            n_Data.BMS_ComType = k;
                            break;
                        }
                    }
                    for (int k = 0; k < cb_BMS_ComType.Items.Count; k++)
                    {
                        if (cb_BMS_ComType.Items[k].Equals(n_Item.SubItems[3].Text))
                        {
                            n_Data.BMS_ComType = k;
                            break;
                        }
                    }
                    n_Data.BMS_IP = n_Item.SubItems[4].Text;
                    if (!int.TryParse(n_Item.SubItems[5].Text, out n_Data.BMS_TCP_Port))
                    {
                        n_Data.BMS_TCP_Port = -1;
                    }
                    n_Data.BMS_COM_Port = n_Item.SubItems[6].Text;

                    m_System_Set.m_Sys_BMS.Add(n_Data);
                }
            }
            //-
            //+ MCZ
            if (lv_MxZ.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_MCZ.Count > 0)
                {
                    m_System_Set.m_Sys_MCZ.Clear();
                }

                for (int i = 0; i < lv_MxZ.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_MxZ.Items[i];

                    Sys_Set_MCZ n_Data = new Sys_Set_MCZ();

                    n_Data.MCZ_Use = n_Item.Checked;
                    n_Data.MCZ_No = int.Parse(n_Item.SubItems[1].Text);
                    n_Data.MCZ_COM_Port = n_Item.SubItems[2].Text;

                    m_System_Set.m_Sys_MCZ.Add(n_Data);
                }
            }
            //-
            //+ MBT
            if (lv_MBT.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_MBT.Count > 0)
                {
                    m_System_Set.m_Sys_MBT.Clear();
                }

                for (int i = 0; i < lv_MBT.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_MBT.Items[i];

                    Sys_Set_MBT n_Data = new Sys_Set_MBT();

                    n_Data.MBT_Use = n_Item.Checked;
                    n_Data.MBT_No = int.Parse(n_Item.SubItems[1].Text);
                    n_Data.MBT_IP = n_Item.SubItems[2].Text;
                    if (!int.TryParse(n_Item.SubItems[3].Text, out n_Data.MBT_TCP_Port))
                    {
                        n_Data.MBT_TCP_Port = -1;
                    }

                    m_System_Set.m_Sys_MBT.Add(n_Data);
                }
            }
            //-
            //+ MUX
            if (lv_MUX.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_MUX.Count > 0)
                {
                    m_System_Set.m_Sys_MUX.Clear();
                }

                for (int i = 0; i < lv_MUX.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_MUX.Items[i];

                    Sys_Set_MUX n_Data = new Sys_Set_MUX();

                    n_Data.MUX_Use = n_Item.Checked;
                    n_Data.MUX_No = int.Parse(n_Item.SubItems[1].Text);
                    n_Data.MUX_IP = n_Item.SubItems[2].Text;

                    if (!int.TryParse(n_Item.SubItems[3].Text, out n_Data.MUX_TCP_Port))
                    {
                        n_Data.MUX_TCP_Port = -1;
                    }
                    if (!int.TryParse(n_Item.SubItems[4].Text, out n_Data.MUX_CH_Cnt))
                    {
                        n_Data.MUX_CH_Cnt = -1;
                    }


                    m_System_Set.m_Sys_MUX.Add(n_Data);
                }
            }
            //-
            //+ Add by LBG - 23.03.20 : 온도 관련 Device 정보 추가
            //+ Chamber
            if (lv_Chamber.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_Chamber.Count > 0)
                {
                    m_System_Set.m_Sys_Chamber.Clear();
                }

                for (int i = 0; i < lv_Chamber.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_Chamber.Items[i];

                    Sys_Set_Chamber n_Data = new Sys_Set_Chamber();

                    n_Data.Chamber_Use = n_Item.Checked;
                    n_Data.Chamber_No = int.Parse(n_Item.SubItems[1].Text);

                    for (int k = 0; k < cb_Chamber_ComType.Items.Count; k++)
                    {
                        if (cb_Chamber_ComType.Items[k].Equals(n_Item.SubItems[2].Text))
                        {
                            n_Data.Chamber_ComType = k;
                            break;
                        }
                    }
                    n_Data.Chamber_IP = n_Item.SubItems[3].Text;
                    if (!int.TryParse(n_Item.SubItems[4].Text, out n_Data.Chamber_TCP_Port))
                    {
                        n_Data.Chamber_TCP_Port = -1;
                    }
                    n_Data.Chamber_COM_Port = n_Item.SubItems[5].Text;

                    m_System_Set.m_Sys_Chamber.Add(n_Data);
                }
            }
            //-
            //+ Chiller
            if (lv_Chiller.Items.Count > 0)
            {
                if (m_System_Set.m_Sys_Chiller.Count > 0)
                {
                    m_System_Set.m_Sys_Chiller.Clear();
                }

                for (int i = 0; i < lv_Chiller.Items.Count; i++)
                {
                    ListViewItem n_Item = lv_Chiller.Items[i];

                    Sys_Set_Chiller n_Data = new Sys_Set_Chiller();

                    n_Data.Chiller_Use = n_Item.Checked;
                    n_Data.Chiller_No = int.Parse(n_Item.SubItems[1].Text);

                    for (int k = 0; k < cb_Chiller_ComType.Items.Count; k++)
                    {
                        if (cb_Chiller_ComType.Items[k].Equals(n_Item.SubItems[2].Text))
                        {
                            n_Data.Chiller_ComType = k;
                            break;
                        }
                    }
                    n_Data.Chiller_IP = n_Item.SubItems[3].Text;
                    if (!int.TryParse(n_Item.SubItems[4].Text, out n_Data.Chiller_TCP_Port))
                    {
                        n_Data.Chiller_TCP_Port = -1;
                    }
                    n_Data.Chiller_COM_Port = n_Item.SubItems[5].Text;

                    m_System_Set.m_Sys_Chiller.Add(n_Data);
                }
            }
            //-
            //-
        }

        private void bt_Cancel_Click(object sender, EventArgs e)
        {
            if (m_bIsEdit)
            {
                if (MessageBox.Show("현재 수정 작업을 취소 하시겠습니까?\n(수정하시던 내용은 저장되지 않습니다.)", "ABT System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }
    }
}
