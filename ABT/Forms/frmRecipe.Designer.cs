namespace ABT
{
    partial class frmRecipe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "1. 전압 (V)",
            "0.000",
            "~",
            "0.000"}, -1);
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "2. 전류 (A)",
            "0.000",
            "~",
            "0.000"}, -1);
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "3. 용량 (Ah)",
            "0.000",
            "~",
            "0.000"}, -1);
            System.Windows.Forms.ListViewItem listViewItem4 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "4. 온도 (℃)",
            "0.0",
            "~",
            "0.0"}, -1);
            System.Windows.Forms.ListViewItem listViewItem5 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "5. Chamber 온도 (℃)",
            "0.0",
            "~",
            "0.0"}, -1);
            System.Windows.Forms.ListViewItem listViewItem6 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "6. Chiller 온도 (℃)",
            "0.0",
            "~",
            "0.0"}, -1);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRecipe));
            this.tlp_RecipeBase = new System.Windows.Forms.TableLayoutPanel();
            this.spc_Recipe = new System.Windows.Forms.SplitContainer();
            this.grb_Recipe_List = new System.Windows.Forms.GroupBox();
            this.tlp_ScheduleList = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Group_List = new System.Windows.Forms.GroupBox();
            this.txt_Group_Input = new System.Windows.Forms.TextBox();
            this.lv_Recipe_Group = new System.Windows.Forms.ListView();
            this.lv_Header_Grb_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Grb_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_Group_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Group_Copy = new System.Windows.Forms.Button();
            this.bt_Group_Del = new System.Windows.Forms.Button();
            this.bt_Group_Edit = new System.Windows.Forms.Button();
            this.bt_Group_New = new System.Windows.Forms.Button();
            this.grb_Schedule_List = new System.Windows.Forms.GroupBox();
            this.txt_Schedule_Input = new System.Windows.Forms.TextBox();
            this.lv_Recipe_Schedule = new System.Windows.Forms.ListView();
            this.lv_Header_Sch_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Sch_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pn_Company_CI = new System.Windows.Forms.Panel();
            this.tlp_Schedule_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Schedule_Copy = new System.Windows.Forms.Button();
            this.bt_Schedule_Edit = new System.Windows.Forms.Button();
            this.bt_Schedule_New = new System.Windows.Forms.Button();
            this.bt_Schedule_Del = new System.Windows.Forms.Button();
            this.grb_Recipe_Detail = new System.Windows.Forms.GroupBox();
            this.tlp_Recipe_Detail = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Recipe_Safty = new System.Windows.Forms.GroupBox();
            this.tlp_Recipe_Safety = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Recipe_Safty_CAN = new System.Windows.Forms.GroupBox();
            this.tlp_Recipe_Safety_CAN = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Safety_CAN_MDBC_Load = new System.Windows.Forms.Button();
            this.lb_T_Safety_CAN_File = new System.Windows.Forms.Label();
            this.lb_V_Safety_CAN_File = new System.Windows.Forms.Label();
            this.grb_Recipe_Safty_Main = new System.Windows.Forms.GroupBox();
            this.txt_Safty_Input = new System.Windows.Forms.TextBox();
            this.lv_Recipe_Safty = new System.Windows.Forms.ListView();
            this.lv_Header_Safty_Use = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Min = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Range = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Max = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_Recipe_Step_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Step_Det_Edit = new System.Windows.Forms.Button();
            this.bt_Step_Det_Init = new System.Windows.Forms.Button();
            this.bt_Step_Det_Save = new System.Windows.Forms.Button();
            this.grb_Recipe_Step = new System.Windows.Forms.GroupBox();
            this.lv_Recipe_Step = new System.Windows.Forms.ListView();
            this.lv_Header_Step_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Mode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Cond = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_CutOff = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Logging = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Move = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_Recipe_Step_Edit = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Step_Det_Dn = new System.Windows.Forms.Button();
            this.bt_Step_Det_Ins = new System.Windows.Forms.Button();
            this.bt_Step_Det_Del = new System.Windows.Forms.Button();
            this.bt_Step_Det_Up = new System.Windows.Forms.Button();
            this.grb_Recipe_Edit = new System.Windows.Forms.GroupBox();
            this.tlp_Recipe_Step_Set = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Recipe_Step_Safety = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.chb_Step_Safety_Temp = new System.Windows.Forms.CheckBox();
            this.chb_Step_Safety_Volt = new System.Windows.Forms.CheckBox();
            this.chb_Step_Safety_Capa = new System.Windows.Forms.CheckBox();
            this.lb_T_Step_Safety_Temp_Unit = new System.Windows.Forms.Label();
            this.nud_Step_Safety_Temp_Upper = new System.Windows.Forms.NumericUpDown();
            this.nud_Step_Safety_Temp_Lower = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Step_Safety_Capa_Unit = new System.Windows.Forms.Label();
            this.lb_T_Step_Safety_Volt_Unit = new System.Windows.Forms.Label();
            this.chb_Step_Safety_Curr = new System.Windows.Forms.CheckBox();
            this.lb_T_Step_Safety_Curr_Unit = new System.Windows.Forms.Label();
            this.lb_T_Step_Safety_Temp_Range = new System.Windows.Forms.Label();
            this.nud_Step_Safety_Capa_Upper = new System.Windows.Forms.NumericUpDown();
            this.nud_Step_Safety_Capa_Lower = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Step_Safety_Volt_Range = new System.Windows.Forms.Label();
            this.lb_T_Step_Safety_Capa_Range = new System.Windows.Forms.Label();
            this.lb_T_Step_Safety_Curr_Range = new System.Windows.Forms.Label();
            this.nud_Step_Safety_Volt_Lower = new System.Windows.Forms.NumericUpDown();
            this.nud_Step_Safety_Curr_Lower = new System.Windows.Forms.NumericUpDown();
            this.nud_Step_Safety_Volt_Upper = new System.Windows.Forms.NumericUpDown();
            this.nud_Step_Safety_Curr_Upper = new System.Windows.Forms.NumericUpDown();
            this.grb_Recipe_Step_Logging = new System.Windows.Forms.GroupBox();
            this.tlp_Recipe_Step_Cycle = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Logging_Set = new System.Windows.Forms.Button();
            this.chb_Logging_Time = new System.Windows.Forms.CheckBox();
            this.nud_Logging_Time = new System.Windows.Forms.NumericUpDown();
            this.lb_Logging_Time_Unit = new System.Windows.Forms.Label();
            this.chb_Cycle_Cnt = new System.Windows.Forms.CheckBox();
            this.nud_Cycle_Cnt = new System.Windows.Forms.NumericUpDown();
            this.lb_Cycle_Cnt_Unit = new System.Windows.Forms.Label();
            this.chb_Logging_Time_Temp = new System.Windows.Forms.CheckBox();
            this.nud_Logging_Time_Temp = new System.Windows.Forms.NumericUpDown();
            this.lb_Logging_Time_Temp_Unit = new System.Windows.Forms.Label();
            this.chb_Logging_Time_Volt = new System.Windows.Forms.CheckBox();
            this.nud_Logging_Time_Volt = new System.Windows.Forms.NumericUpDown();
            this.lb_Logging_Time_Volt_Unit = new System.Windows.Forms.Label();
            this.chb_Logging_Time_Curr = new System.Windows.Forms.CheckBox();
            this.nud_Logging_Time_Curr = new System.Windows.Forms.NumericUpDown();
            this.lb_Logging_Time_Curr_Unit = new System.Windows.Forms.Label();
            this.grb_Recipe_Step_Mode = new System.Windows.Forms.GroupBox();
            this.cb_Step_Type = new System.Windows.Forms.ComboBox();
            this.grb_Recipe_Step_Set = new System.Windows.Forms.GroupBox();
            this.tlp_Recipe_Step_Set_Pattern = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Pattern_Load = new System.Windows.Forms.Button();
            this.lb_Work_Pattern = new System.Windows.Forms.Label();
            this.lb_T_Work_Pattern = new System.Windows.Forms.Label();
            this.tlp_Recipe_Step_Set_Mode = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Recipe_Step_Set_Charger = new System.Windows.Forms.GroupBox();
            this.tlp_Recipe_Step_Set_Charger = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_Work_Layout_CC = new System.Windows.Forms.TableLayoutPanel();
            this.chb_Source_Current_BMS = new System.Windows.Forms.CheckBox();
            this.nud_Work_CC = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Work_CC_Unit = new System.Windows.Forms.Label();
            this.tlp_Work_Layout_CV = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.chb_Source_Volt_BMS = new System.Windows.Forms.CheckBox();
            this.chb_Source_Volt_AUX = new System.Windows.Forms.CheckBox();
            this.nud_Work_CV = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Work_CV_Unit = new System.Windows.Forms.Label();
            this.tlp_Work_Layout_CR = new System.Windows.Forms.TableLayoutPanel();
            this.nud_Work_CR = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Work_CR_Unit = new System.Windows.Forms.Label();
            this.lb_T_Work_CR = new System.Windows.Forms.Label();
            this.tlp_Work_Layout_CP = new System.Windows.Forms.TableLayoutPanel();
            this.chb_Source_Power_BMS = new System.Windows.Forms.CheckBox();
            this.nud_Work_CP = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Work_CP_Unit = new System.Windows.Forms.Label();
            this.lb_T_Work_CP = new System.Windows.Forms.Label();
            this.lb_T_Work_CC = new System.Windows.Forms.Label();
            this.lb_T_Work_CV = new System.Windows.Forms.Label();
            this.lb_T_Work_Mode = new System.Windows.Forms.Label();
            this.cb_Step_Mode = new System.Windows.Forms.ComboBox();
            this.grb_Recipe_Step_Set_ACIA = new System.Windows.Forms.GroupBox();
            this.tlp_ACIA_Base = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_Recipe_ACIA_Type = new System.Windows.Forms.TableLayoutPanel();
            this.rdb_MxZ = new System.Windows.Forms.RadioButton();
            this.rdb_MBT = new System.Windows.Forms.RadioButton();
            this.chb_ACIA_Use = new System.Windows.Forms.CheckBox();
            this.pn_ACIA_Set_Base = new System.Windows.Forms.Panel();
            this.tlp_Recipe_Step_Set_MxZ = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_MxZ_Single_Unit = new System.Windows.Forms.Label();
            this.lb_T_MxZ_Range_Unit = new System.Windows.Forms.Label();
            this.lb_T_MxZ_Delay_Unit = new System.Windows.Forms.Label();
            this.lb_T_MxZ_Current_Unit = new System.Windows.Forms.Label();
            this.nud_MxZ_Start_Delay = new System.Windows.Forms.NumericUpDown();
            this.lb_T_MxZ_Start_Delay_Unit = new System.Windows.Forms.Label();
            this.cb_MxZ_Single_Freq = new System.Windows.Forms.ComboBox();
            this.cb_MxZ_Current = new System.Windows.Forms.ComboBox();
            this.lb_T_MxZ_Single = new System.Windows.Forms.Label();
            this.lb_T_MxZ_Start_Delay = new System.Windows.Forms.Label();
            this.lb_T_MxZ_Current = new System.Windows.Forms.Label();
            this.cb_MxZ_Density = new System.Windows.Forms.ComboBox();
            this.lb_T_MxZ_Density = new System.Windows.Forms.Label();
            this.lb_T_MxZ_Delay = new System.Windows.Forms.Label();
            this.cb_MxZ_Delay = new System.Windows.Forms.ComboBox();
            this.lb_T_MxZ_Range = new System.Windows.Forms.Label();
            this.cb_MxZ_Range_Freq = new System.Windows.Forms.ComboBox();
            this.tlp_Recipe_Step_Set_MBT = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_MBT_Cycle_Unit = new System.Windows.Forms.Label();
            this.lb_T_MBT_Delay_Unit = new System.Windows.Forms.Label();
            this.lb_T_MBT_Range_Unit = new System.Windows.Forms.Label();
            this.nud_MBT_End_Freq = new System.Windows.Forms.NumericUpDown();
            this.cb_MBT_Skip_Cycle = new System.Windows.Forms.ComboBox();
            this.nud_MBT_Start_Freq = new System.Windows.Forms.NumericUpDown();
            this.lb_T_MBT_End_Signal_Unit = new System.Windows.Forms.Label();
            this.lb_T_MBT_SkipCycle = new System.Windows.Forms.Label();
            this.cb_MBT_Delay = new System.Windows.Forms.ComboBox();
            this.cb_MBT_Density = new System.Windows.Forms.ComboBox();
            this.lb_T_MBT_Start_Signal_Unit = new System.Windows.Forms.Label();
            this.cb_MBT_Range = new System.Windows.Forms.ComboBox();
            this.lb_T_MBT_Delay = new System.Windows.Forms.Label();
            this.lb_T_MBT_Density = new System.Windows.Forms.Label();
            this.lb_T_MBT_Range = new System.Windows.Forms.Label();
            this.lb_T_MBT_End_Freq = new System.Windows.Forms.Label();
            this.lb_T_MBT_Start_Freq = new System.Windows.Forms.Label();
            this.grb_Recipe_Step_AUX_CAN = new System.Windows.Forms.GroupBox();
            this.tlp_External_Base = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_External_AUX = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Ext_AUX = new System.Windows.Forms.Button();
            this.chb_AUX_Use = new System.Windows.Forms.CheckBox();
            this.tlp_External_CAN_Base = new System.Windows.Forms.TableLayoutPanel();
            this.chb_PS_Use = new System.Windows.Forms.CheckBox();
            this.tlp_External_CAN_Power = new System.Windows.Forms.TableLayoutPanel();
            this.nud_CAN_Volt = new System.Windows.Forms.NumericUpDown();
            this.lb_T_CAN_Volt_Unit = new System.Windows.Forms.Label();
            this.lb_T_CAN_Volt = new System.Windows.Forms.Label();
            this.bt_Ext_CAN = new System.Windows.Forms.Button();
            this.chb_CAN_Use = new System.Windows.Forms.CheckBox();
            this.tlp_Recipe_Edit_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Step_Set_Init = new System.Windows.Forms.Button();
            this.bt_Step_Set_Accept = new System.Windows.Forms.Button();
            this.tlp_Recipe_CutOff_Temp = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Recipe_Step_Cutoff = new System.Windows.Forms.GroupBox();
            this.tlp_Recipe_Step_Set_CutOff = new System.Windows.Forms.TableLayoutPanel();
            this.pn_Recipe_Step_Set_CutOff_ETC = new System.Windows.Forms.Panel();
            this.rdb_SOC = new System.Windows.Forms.RadioButton();
            this.rdb_DOD = new System.Windows.Forms.RadioButton();
            this.cb_Move_Step_CV_Time = new System.Windows.Forms.ComboBox();
            this.tlp_Recipe_Step_Set_CutOff_Power = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Cut_Power_Unit = new System.Windows.Forms.Label();
            this.nud_Cut_Power = new System.Windows.Forms.NumericUpDown();
            this.cb_Move_Step_Power = new System.Windows.Forms.ComboBox();
            this.chb_Cut_CV_Time = new System.Windows.Forms.CheckBox();
            this.cb_Move_Step_Watt = new System.Windows.Forms.ComboBox();
            this.tlp_Recipe_Step_Set_CutOff_Watt = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Cut_Watt_Unit = new System.Windows.Forms.Label();
            this.nud_Cut_Watt = new System.Windows.Forms.NumericUpDown();
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Cut_SOC_DOD_Per_Unit = new System.Windows.Forms.Label();
            this.nud_Cut_SOC_DOD_Per = new System.Windows.Forms.NumericUpDown();
            this.cb_Cut_SOC_DOD_Step = new System.Windows.Forms.ComboBox();
            this.lb_T_Cut_SOC_DOD_Step_Unit = new System.Windows.Forms.Label();
            this.chb_Cut_Power = new System.Windows.Forms.CheckBox();
            this.chb_Cut_Volt = new System.Windows.Forms.CheckBox();
            this.chb_Cut_Watt = new System.Windows.Forms.CheckBox();
            this.tlp_Recipe_Step_Set_CutOff_Capa = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Cut_Capacity_Unit = new System.Windows.Forms.Label();
            this.nud_Cut_Capacity = new System.Windows.Forms.NumericUpDown();
            this.cb_Move_Step_Volt = new System.Windows.Forms.ComboBox();
            this.tlp_Recipe_Step_Set_CutOff_Time = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Cut_Sec_Unit = new System.Windows.Forms.Label();
            this.nud_Cut_Time_Sec = new System.Windows.Forms.NumericUpDown();
            this.nud_Cut_Time_Hour = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Cut_Min_Unit = new System.Windows.Forms.Label();
            this.lb_T_Cut_Hour_Unit = new System.Windows.Forms.Label();
            this.nud_Cut_Time_Min = new System.Windows.Forms.NumericUpDown();
            this.chb_Cut_SOC_DOD = new System.Windows.Forms.CheckBox();
            this.tlp_Recipe_Step_Set_CutOff_Curr = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Cut_Curr_Unit = new System.Windows.Forms.Label();
            this.nud_Cut_Curr = new System.Windows.Forms.NumericUpDown();
            this.chb_Cut_Capacity = new System.Windows.Forms.CheckBox();
            this.tlp_Recipe_Step_Set_CutOff_Volt_High = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Cut_Volt_Unit_Lower_02 = new System.Windows.Forms.Label();
            this.nud_Cut_Volt_Lower = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Cut_Volt_Unit_Lower_01 = new System.Windows.Forms.Label();
            this.chb_Cut_Time = new System.Windows.Forms.CheckBox();
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Cut_Volt_Unit_Upper_02 = new System.Windows.Forms.Label();
            this.nud_Cut_Volt_Upper = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Cut_Volt_Unit_Upper_01 = new System.Windows.Forms.Label();
            this.cb_Move_Step_SOC_DOD = new System.Windows.Forms.ComboBox();
            this.chb_Cut_Curr = new System.Windows.Forms.CheckBox();
            this.cb_Move_Step_Capa = new System.Windows.Forms.ComboBox();
            this.cb_Move_Step_Curr = new System.Windows.Forms.ComboBox();
            this.cb_Move_Step_Time = new System.Windows.Forms.ComboBox();
            this.tlp_Recipe_Step_Set_CutOff_CVTime = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Cut_CVTime_Sec_Unit = new System.Windows.Forms.Label();
            this.nud_Cut_CVTime_Sec = new System.Windows.Forms.NumericUpDown();
            this.nud_Cut_CVTime_Hour = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Cut_CVTime_Min_Unit = new System.Windows.Forms.Label();
            this.lb_T_Cut_CVTime_Hour_Unit = new System.Windows.Forms.Label();
            this.nud_Cut_CVTime_Min = new System.Windows.Forms.NumericUpDown();
            this.grb_Recipe_Step_Temp = new System.Windows.Forms.GroupBox();
            this.tlp_Recipe_Step_Set_Temp = new System.Windows.Forms.TableLayoutPanel();
            this.chb_Chamber_Work = new System.Windows.Forms.CheckBox();
            this.chb_Chamber_Use = new System.Windows.Forms.CheckBox();
            this.tlp_Recipe_Step_Set_Chamber_Temp = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Chamber_Temp = new System.Windows.Forms.Label();
            this.nud_Chamber_Temp = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Chamber_Temp_Unit = new System.Windows.Forms.Label();
            this.chb_Chiller_Work = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Chiller_LPM_Unit = new System.Windows.Forms.Label();
            this.nud_Chiller_LPM = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Chiller_LPM = new System.Windows.Forms.Label();
            this.tlp_Recipe_Step_Set_Chiller_Temp = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Chiller_Temp_Unit = new System.Windows.Forms.Label();
            this.nud_Chiller_Temp = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Chiller_Temp = new System.Windows.Forms.Label();
            this.chb_Chiller_Use = new System.Windows.Forms.CheckBox();
            this.tlp_RecipeBase.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spc_Recipe)).BeginInit();
            this.spc_Recipe.Panel1.SuspendLayout();
            this.spc_Recipe.Panel2.SuspendLayout();
            this.spc_Recipe.SuspendLayout();
            this.grb_Recipe_List.SuspendLayout();
            this.tlp_ScheduleList.SuspendLayout();
            this.grb_Group_List.SuspendLayout();
            this.tlp_Group_Cmd.SuspendLayout();
            this.grb_Schedule_List.SuspendLayout();
            this.tlp_Schedule_Cmd.SuspendLayout();
            this.grb_Recipe_Detail.SuspendLayout();
            this.tlp_Recipe_Detail.SuspendLayout();
            this.grb_Recipe_Safty.SuspendLayout();
            this.tlp_Recipe_Safety.SuspendLayout();
            this.grb_Recipe_Safty_CAN.SuspendLayout();
            this.tlp_Recipe_Safety_CAN.SuspendLayout();
            this.grb_Recipe_Safty_Main.SuspendLayout();
            this.tlp_Recipe_Step_Cmd.SuspendLayout();
            this.grb_Recipe_Step.SuspendLayout();
            this.tlp_Recipe_Step_Edit.SuspendLayout();
            this.grb_Recipe_Edit.SuspendLayout();
            this.tlp_Recipe_Step_Set.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.grb_Recipe_Step_Safety.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Temp_Upper)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Temp_Lower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Capa_Upper)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Capa_Lower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Volt_Lower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Curr_Lower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Volt_Upper)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Curr_Upper)).BeginInit();
            this.grb_Recipe_Step_Logging.SuspendLayout();
            this.tlp_Recipe_Step_Cycle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Logging_Time)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cycle_Cnt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Logging_Time_Temp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Logging_Time_Volt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Logging_Time_Curr)).BeginInit();
            this.grb_Recipe_Step_Mode.SuspendLayout();
            this.grb_Recipe_Step_Set.SuspendLayout();
            this.tlp_Recipe_Step_Set_Pattern.SuspendLayout();
            this.tlp_Recipe_Step_Set_Mode.SuspendLayout();
            this.grb_Recipe_Step_Set_Charger.SuspendLayout();
            this.tlp_Recipe_Step_Set_Charger.SuspendLayout();
            this.tlp_Work_Layout_CC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Work_CC)).BeginInit();
            this.tlp_Work_Layout_CV.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Work_CV)).BeginInit();
            this.tlp_Work_Layout_CR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Work_CR)).BeginInit();
            this.tlp_Work_Layout_CP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Work_CP)).BeginInit();
            this.grb_Recipe_Step_Set_ACIA.SuspendLayout();
            this.tlp_ACIA_Base.SuspendLayout();
            this.tlp_Recipe_ACIA_Type.SuspendLayout();
            this.pn_ACIA_Set_Base.SuspendLayout();
            this.tlp_Recipe_Step_Set_MxZ.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_MxZ_Start_Delay)).BeginInit();
            this.tlp_Recipe_Step_Set_MBT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_MBT_End_Freq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_MBT_Start_Freq)).BeginInit();
            this.grb_Recipe_Step_AUX_CAN.SuspendLayout();
            this.tlp_External_Base.SuspendLayout();
            this.tlp_External_AUX.SuspendLayout();
            this.tlp_External_CAN_Base.SuspendLayout();
            this.tlp_External_CAN_Power.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_CAN_Volt)).BeginInit();
            this.tlp_Recipe_Edit_Cmd.SuspendLayout();
            this.tlp_Recipe_CutOff_Temp.SuspendLayout();
            this.grb_Recipe_Step_Cutoff.SuspendLayout();
            this.tlp_Recipe_Step_Set_CutOff.SuspendLayout();
            this.pn_Recipe_Step_Set_CutOff_ETC.SuspendLayout();
            this.tlp_Recipe_Step_Set_CutOff_Power.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Power)).BeginInit();
            this.tlp_Recipe_Step_Set_CutOff_Watt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Watt)).BeginInit();
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_SOC_DOD_Per)).BeginInit();
            this.tlp_Recipe_Step_Set_CutOff_Capa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Capacity)).BeginInit();
            this.tlp_Recipe_Step_Set_CutOff_Time.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Time_Sec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Time_Hour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Time_Min)).BeginInit();
            this.tlp_Recipe_Step_Set_CutOff_Curr.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Curr)).BeginInit();
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Volt_Lower)).BeginInit();
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Volt_Upper)).BeginInit();
            this.tlp_Recipe_Step_Set_CutOff_CVTime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_CVTime_Sec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_CVTime_Hour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_CVTime_Min)).BeginInit();
            this.grb_Recipe_Step_Temp.SuspendLayout();
            this.tlp_Recipe_Step_Set_Temp.SuspendLayout();
            this.tlp_Recipe_Step_Set_Chamber_Temp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Chamber_Temp)).BeginInit();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Chiller_LPM)).BeginInit();
            this.tlp_Recipe_Step_Set_Chiller_Temp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Chiller_Temp)).BeginInit();
            this.SuspendLayout();
            // 
            // tlp_RecipeBase
            // 
            this.tlp_RecipeBase.ColumnCount = 2;
            this.tlp_RecipeBase.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_RecipeBase.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 680F));
            this.tlp_RecipeBase.Controls.Add(this.spc_Recipe, 0, 0);
            this.tlp_RecipeBase.Controls.Add(this.grb_Recipe_Edit, 1, 0);
            this.tlp_RecipeBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_RecipeBase.Location = new System.Drawing.Point(5, 5);
            this.tlp_RecipeBase.Name = "tlp_RecipeBase";
            this.tlp_RecipeBase.RowCount = 1;
            this.tlp_RecipeBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_RecipeBase.Size = new System.Drawing.Size(1674, 1001);
            this.tlp_RecipeBase.TabIndex = 0;
            // 
            // spc_Recipe
            // 
            this.spc_Recipe.BackColor = System.Drawing.Color.White;
            this.spc_Recipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spc_Recipe.Location = new System.Drawing.Point(0, 0);
            this.spc_Recipe.Margin = new System.Windows.Forms.Padding(0);
            this.spc_Recipe.Name = "spc_Recipe";
            // 
            // spc_Recipe.Panel1
            // 
            this.spc_Recipe.Panel1.Controls.Add(this.grb_Recipe_List);
            this.spc_Recipe.Panel1MinSize = 250;
            // 
            // spc_Recipe.Panel2
            // 
            this.spc_Recipe.Panel2.Controls.Add(this.grb_Recipe_Detail);
            this.spc_Recipe.Panel2MinSize = 300;
            this.spc_Recipe.Size = new System.Drawing.Size(994, 1001);
            this.spc_Recipe.SplitterDistance = 262;
            this.spc_Recipe.TabIndex = 6;
            // 
            // grb_Recipe_List
            // 
            this.grb_Recipe_List.BackColor = System.Drawing.Color.White;
            this.grb_Recipe_List.Controls.Add(this.tlp_ScheduleList);
            this.grb_Recipe_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_List.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_List.Location = new System.Drawing.Point(0, 0);
            this.grb_Recipe_List.Margin = new System.Windows.Forms.Padding(0);
            this.grb_Recipe_List.Name = "grb_Recipe_List";
            this.grb_Recipe_List.Size = new System.Drawing.Size(262, 1001);
            this.grb_Recipe_List.TabIndex = 3;
            this.grb_Recipe_List.TabStop = false;
            this.grb_Recipe_List.Text = "1. Schedule 목록";
            // 
            // tlp_ScheduleList
            // 
            this.tlp_ScheduleList.ColumnCount = 1;
            this.tlp_ScheduleList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_ScheduleList.Controls.Add(this.grb_Group_List, 0, 0);
            this.tlp_ScheduleList.Controls.Add(this.grb_Schedule_List, 0, 2);
            this.tlp_ScheduleList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_ScheduleList.Location = new System.Drawing.Point(3, 21);
            this.tlp_ScheduleList.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_ScheduleList.Name = "tlp_ScheduleList";
            this.tlp_ScheduleList.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.tlp_ScheduleList.RowCount = 3;
            this.tlp_ScheduleList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.tlp_ScheduleList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_ScheduleList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_ScheduleList.Size = new System.Drawing.Size(256, 977);
            this.tlp_ScheduleList.TabIndex = 2;
            // 
            // grb_Group_List
            // 
            this.grb_Group_List.Controls.Add(this.txt_Group_Input);
            this.grb_Group_List.Controls.Add(this.lv_Recipe_Group);
            this.grb_Group_List.Controls.Add(this.tlp_Group_Cmd);
            this.grb_Group_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Group_List.Location = new System.Drawing.Point(3, 8);
            this.grb_Group_List.Name = "grb_Group_List";
            this.grb_Group_List.Size = new System.Drawing.Size(250, 344);
            this.grb_Group_List.TabIndex = 0;
            this.grb_Group_List.TabStop = false;
            this.grb_Group_List.Text = "1.1 Group 목록";
            // 
            // txt_Group_Input
            // 
            this.txt_Group_Input.Location = new System.Drawing.Point(6, 312);
            this.txt_Group_Input.Name = "txt_Group_Input";
            this.txt_Group_Input.Size = new System.Drawing.Size(135, 25);
            this.txt_Group_Input.TabIndex = 2;
            this.txt_Group_Input.Visible = false;
            this.txt_Group_Input.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Group_Input_KeyDown);
            this.txt_Group_Input.Leave += new System.EventHandler(this.txt_Group_Input_Leave);
            // 
            // lv_Recipe_Group
            // 
            this.lv_Recipe_Group.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Recipe_Group.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Grb_No,
            this.lv_Header_Grb_Name});
            this.lv_Recipe_Group.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Recipe_Group.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lv_Recipe_Group.FullRowSelect = true;
            this.lv_Recipe_Group.GridLines = true;
            this.lv_Recipe_Group.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Recipe_Group.HideSelection = false;
            this.lv_Recipe_Group.Location = new System.Drawing.Point(3, 56);
            this.lv_Recipe_Group.MultiSelect = false;
            this.lv_Recipe_Group.Name = "lv_Recipe_Group";
            this.lv_Recipe_Group.Size = new System.Drawing.Size(244, 285);
            this.lv_Recipe_Group.TabIndex = 1;
            this.lv_Recipe_Group.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Group.View = System.Windows.Forms.View.Details;
            this.lv_Recipe_Group.SelectedIndexChanged += new System.EventHandler(this.lv_Recipe_Group_SelectedIndexChanged);
            this.lv_Recipe_Group.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lv_Recipe_Group_MouseClick);
            // 
            // lv_Header_Grb_No
            // 
            this.lv_Header_Grb_No.Tag = "lv_Header_Grb_No";
            this.lv_Header_Grb_No.Text = "번호";
            // 
            // lv_Header_Grb_Name
            // 
            this.lv_Header_Grb_Name.Tag = "lv_Header_Grb_Name";
            this.lv_Header_Grb_Name.Text = "그룹 이름";
            this.lv_Header_Grb_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Grb_Name.Width = 180;
            // 
            // tlp_Group_Cmd
            // 
            this.tlp_Group_Cmd.ColumnCount = 4;
            this.tlp_Group_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Group_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Group_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Group_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Group_Cmd.Controls.Add(this.bt_Group_Copy, 3, 0);
            this.tlp_Group_Cmd.Controls.Add(this.bt_Group_Del, 1, 0);
            this.tlp_Group_Cmd.Controls.Add(this.bt_Group_Edit, 2, 0);
            this.tlp_Group_Cmd.Controls.Add(this.bt_Group_New, 0, 0);
            this.tlp_Group_Cmd.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_Group_Cmd.Location = new System.Drawing.Point(3, 21);
            this.tlp_Group_Cmd.Margin = new System.Windows.Forms.Padding(2);
            this.tlp_Group_Cmd.Name = "tlp_Group_Cmd";
            this.tlp_Group_Cmd.RowCount = 1;
            this.tlp_Group_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Group_Cmd.Size = new System.Drawing.Size(244, 35);
            this.tlp_Group_Cmd.TabIndex = 0;
            // 
            // bt_Group_Copy
            // 
            this.bt_Group_Copy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Group_Copy.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Group_Copy.Location = new System.Drawing.Point(184, 1);
            this.bt_Group_Copy.Margin = new System.Windows.Forms.Padding(1);
            this.bt_Group_Copy.Name = "bt_Group_Copy";
            this.bt_Group_Copy.Size = new System.Drawing.Size(59, 33);
            this.bt_Group_Copy.TabIndex = 4;
            this.bt_Group_Copy.Text = "복 사";
            this.bt_Group_Copy.UseVisualStyleBackColor = true;
            this.bt_Group_Copy.Click += new System.EventHandler(this.bt_Group_Copy_Click);
            // 
            // bt_Group_Del
            // 
            this.bt_Group_Del.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Group_Del.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Group_Del.Location = new System.Drawing.Point(62, 1);
            this.bt_Group_Del.Margin = new System.Windows.Forms.Padding(1);
            this.bt_Group_Del.Name = "bt_Group_Del";
            this.bt_Group_Del.Size = new System.Drawing.Size(59, 33);
            this.bt_Group_Del.TabIndex = 2;
            this.bt_Group_Del.Text = "삭 제";
            this.bt_Group_Del.UseVisualStyleBackColor = true;
            this.bt_Group_Del.Click += new System.EventHandler(this.bt_Group_Del_Click);
            // 
            // bt_Group_Edit
            // 
            this.bt_Group_Edit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Group_Edit.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Group_Edit.Location = new System.Drawing.Point(123, 1);
            this.bt_Group_Edit.Margin = new System.Windows.Forms.Padding(1);
            this.bt_Group_Edit.Name = "bt_Group_Edit";
            this.bt_Group_Edit.Size = new System.Drawing.Size(59, 33);
            this.bt_Group_Edit.TabIndex = 3;
            this.bt_Group_Edit.Text = "변 경";
            this.bt_Group_Edit.UseVisualStyleBackColor = true;
            this.bt_Group_Edit.Click += new System.EventHandler(this.bt_Group_Edit_Click);
            // 
            // bt_Group_New
            // 
            this.bt_Group_New.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Group_New.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Group_New.Location = new System.Drawing.Point(1, 1);
            this.bt_Group_New.Margin = new System.Windows.Forms.Padding(1);
            this.bt_Group_New.Name = "bt_Group_New";
            this.bt_Group_New.Size = new System.Drawing.Size(59, 33);
            this.bt_Group_New.TabIndex = 1;
            this.bt_Group_New.Text = "신 규";
            this.bt_Group_New.UseVisualStyleBackColor = true;
            this.bt_Group_New.Click += new System.EventHandler(this.bt_Group_New_Click);
            // 
            // grb_Schedule_List
            // 
            this.grb_Schedule_List.Controls.Add(this.txt_Schedule_Input);
            this.grb_Schedule_List.Controls.Add(this.lv_Recipe_Schedule);
            this.grb_Schedule_List.Controls.Add(this.pn_Company_CI);
            this.grb_Schedule_List.Controls.Add(this.tlp_Schedule_Cmd);
            this.grb_Schedule_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Schedule_List.Location = new System.Drawing.Point(3, 368);
            this.grb_Schedule_List.Name = "grb_Schedule_List";
            this.grb_Schedule_List.Size = new System.Drawing.Size(250, 606);
            this.grb_Schedule_List.TabIndex = 1;
            this.grb_Schedule_List.TabStop = false;
            this.grb_Schedule_List.Text = "1.2 Schedule 목록";
            // 
            // txt_Schedule_Input
            // 
            this.txt_Schedule_Input.Location = new System.Drawing.Point(6, 524);
            this.txt_Schedule_Input.Name = "txt_Schedule_Input";
            this.txt_Schedule_Input.Size = new System.Drawing.Size(135, 25);
            this.txt_Schedule_Input.TabIndex = 6;
            this.txt_Schedule_Input.Visible = false;
            this.txt_Schedule_Input.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Schedule_Input_KeyDown);
            this.txt_Schedule_Input.Leave += new System.EventHandler(this.txt_Schedule_Input_Leave);
            // 
            // lv_Recipe_Schedule
            // 
            this.lv_Recipe_Schedule.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Recipe_Schedule.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Sch_No,
            this.lv_Header_Sch_Name});
            this.lv_Recipe_Schedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Recipe_Schedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lv_Recipe_Schedule.FullRowSelect = true;
            this.lv_Recipe_Schedule.GridLines = true;
            this.lv_Recipe_Schedule.HideSelection = false;
            this.lv_Recipe_Schedule.Location = new System.Drawing.Point(3, 56);
            this.lv_Recipe_Schedule.MultiSelect = false;
            this.lv_Recipe_Schedule.Name = "lv_Recipe_Schedule";
            this.lv_Recipe_Schedule.Size = new System.Drawing.Size(244, 497);
            this.lv_Recipe_Schedule.TabIndex = 5;
            this.lv_Recipe_Schedule.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Schedule.View = System.Windows.Forms.View.Details;
            this.lv_Recipe_Schedule.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lv_Recipe_Schedule_MouseClick);
            // 
            // lv_Header_Sch_No
            // 
            this.lv_Header_Sch_No.Tag = "lv_Header_Sch_No";
            this.lv_Header_Sch_No.Text = "번호";
            // 
            // lv_Header_Sch_Name
            // 
            this.lv_Header_Sch_Name.Tag = "lv_Header_Sch_Name";
            this.lv_Header_Sch_Name.Text = "스케줄 이름";
            this.lv_Header_Sch_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Sch_Name.Width = 180;
            // 
            // pn_Company_CI
            // 
            this.pn_Company_CI.BackgroundImage = global::ABT.Properties.Resources.Mintech_CI;
            this.pn_Company_CI.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pn_Company_CI.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pn_Company_CI.Location = new System.Drawing.Point(3, 553);
            this.pn_Company_CI.Name = "pn_Company_CI";
            this.pn_Company_CI.Size = new System.Drawing.Size(244, 50);
            this.pn_Company_CI.TabIndex = 4;
            // 
            // tlp_Schedule_Cmd
            // 
            this.tlp_Schedule_Cmd.ColumnCount = 4;
            this.tlp_Schedule_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Schedule_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Schedule_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Schedule_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Schedule_Cmd.Controls.Add(this.bt_Schedule_Copy, 3, 0);
            this.tlp_Schedule_Cmd.Controls.Add(this.bt_Schedule_Edit, 2, 0);
            this.tlp_Schedule_Cmd.Controls.Add(this.bt_Schedule_New, 0, 0);
            this.tlp_Schedule_Cmd.Controls.Add(this.bt_Schedule_Del, 1, 0);
            this.tlp_Schedule_Cmd.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_Schedule_Cmd.Location = new System.Drawing.Point(3, 21);
            this.tlp_Schedule_Cmd.Name = "tlp_Schedule_Cmd";
            this.tlp_Schedule_Cmd.RowCount = 1;
            this.tlp_Schedule_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Cmd.Size = new System.Drawing.Size(244, 35);
            this.tlp_Schedule_Cmd.TabIndex = 0;
            // 
            // bt_Schedule_Copy
            // 
            this.bt_Schedule_Copy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Schedule_Copy.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Schedule_Copy.Location = new System.Drawing.Point(184, 1);
            this.bt_Schedule_Copy.Margin = new System.Windows.Forms.Padding(1);
            this.bt_Schedule_Copy.Name = "bt_Schedule_Copy";
            this.bt_Schedule_Copy.Size = new System.Drawing.Size(59, 33);
            this.bt_Schedule_Copy.TabIndex = 4;
            this.bt_Schedule_Copy.Text = "복 사";
            this.bt_Schedule_Copy.UseVisualStyleBackColor = true;
            this.bt_Schedule_Copy.Click += new System.EventHandler(this.bt_Schedule_Copy_Click);
            // 
            // bt_Schedule_Edit
            // 
            this.bt_Schedule_Edit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Schedule_Edit.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Schedule_Edit.Location = new System.Drawing.Point(123, 1);
            this.bt_Schedule_Edit.Margin = new System.Windows.Forms.Padding(1);
            this.bt_Schedule_Edit.Name = "bt_Schedule_Edit";
            this.bt_Schedule_Edit.Size = new System.Drawing.Size(59, 33);
            this.bt_Schedule_Edit.TabIndex = 3;
            this.bt_Schedule_Edit.Text = "변 경";
            this.bt_Schedule_Edit.UseVisualStyleBackColor = true;
            this.bt_Schedule_Edit.Click += new System.EventHandler(this.bt_Schedule_Edit_Click);
            // 
            // bt_Schedule_New
            // 
            this.bt_Schedule_New.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Schedule_New.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Schedule_New.Location = new System.Drawing.Point(1, 1);
            this.bt_Schedule_New.Margin = new System.Windows.Forms.Padding(1);
            this.bt_Schedule_New.Name = "bt_Schedule_New";
            this.bt_Schedule_New.Size = new System.Drawing.Size(59, 33);
            this.bt_Schedule_New.TabIndex = 1;
            this.bt_Schedule_New.Text = "신 규";
            this.bt_Schedule_New.UseVisualStyleBackColor = true;
            this.bt_Schedule_New.Click += new System.EventHandler(this.bt_Schedule_New_Click);
            // 
            // bt_Schedule_Del
            // 
            this.bt_Schedule_Del.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Schedule_Del.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Schedule_Del.Location = new System.Drawing.Point(62, 1);
            this.bt_Schedule_Del.Margin = new System.Windows.Forms.Padding(1);
            this.bt_Schedule_Del.Name = "bt_Schedule_Del";
            this.bt_Schedule_Del.Size = new System.Drawing.Size(59, 33);
            this.bt_Schedule_Del.TabIndex = 2;
            this.bt_Schedule_Del.Text = "삭 제";
            this.bt_Schedule_Del.UseVisualStyleBackColor = true;
            this.bt_Schedule_Del.Click += new System.EventHandler(this.bt_Schedule_Del_Click);
            // 
            // grb_Recipe_Detail
            // 
            this.grb_Recipe_Detail.BackColor = System.Drawing.Color.White;
            this.grb_Recipe_Detail.Controls.Add(this.tlp_Recipe_Detail);
            this.grb_Recipe_Detail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Detail.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Detail.Location = new System.Drawing.Point(0, 0);
            this.grb_Recipe_Detail.Name = "grb_Recipe_Detail";
            this.grb_Recipe_Detail.Size = new System.Drawing.Size(728, 1001);
            this.grb_Recipe_Detail.TabIndex = 4;
            this.grb_Recipe_Detail.TabStop = false;
            this.grb_Recipe_Detail.Text = "2. 안전(Safety) 조건 및 Step 정보";
            // 
            // tlp_Recipe_Detail
            // 
            this.tlp_Recipe_Detail.ColumnCount = 1;
            this.tlp_Recipe_Detail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Detail.Controls.Add(this.grb_Recipe_Safty, 0, 0);
            this.tlp_Recipe_Detail.Controls.Add(this.tlp_Recipe_Step_Cmd, 0, 4);
            this.tlp_Recipe_Detail.Controls.Add(this.grb_Recipe_Step, 0, 2);
            this.tlp_Recipe_Detail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Detail.Location = new System.Drawing.Point(3, 21);
            this.tlp_Recipe_Detail.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Detail.Name = "tlp_Recipe_Detail";
            this.tlp_Recipe_Detail.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.tlp_Recipe_Detail.RowCount = 5;
            this.tlp_Recipe_Detail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 320F));
            this.tlp_Recipe_Detail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tlp_Recipe_Detail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Detail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tlp_Recipe_Detail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlp_Recipe_Detail.Size = new System.Drawing.Size(722, 977);
            this.tlp_Recipe_Detail.TabIndex = 2;
            // 
            // grb_Recipe_Safty
            // 
            this.grb_Recipe_Safty.Controls.Add(this.tlp_Recipe_Safety);
            this.grb_Recipe_Safty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Safty.Location = new System.Drawing.Point(3, 8);
            this.grb_Recipe_Safty.Name = "grb_Recipe_Safty";
            this.grb_Recipe_Safty.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Safty.Size = new System.Drawing.Size(716, 314);
            this.grb_Recipe_Safty.TabIndex = 0;
            this.grb_Recipe_Safty.TabStop = false;
            this.grb_Recipe_Safty.Text = "2.1 안전(Safety) 조건";
            // 
            // tlp_Recipe_Safety
            // 
            this.tlp_Recipe_Safety.ColumnCount = 1;
            this.tlp_Recipe_Safety.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Safety.Controls.Add(this.grb_Recipe_Safty_CAN, 0, 2);
            this.tlp_Recipe_Safety.Controls.Add(this.grb_Recipe_Safty_Main, 0, 0);
            this.tlp_Recipe_Safety.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Safety.Location = new System.Drawing.Point(5, 23);
            this.tlp_Recipe_Safety.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Safety.Name = "tlp_Recipe_Safety";
            this.tlp_Recipe_Safety.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_Recipe_Safety.RowCount = 3;
            this.tlp_Recipe_Safety.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Safety.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_Recipe_Safety.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tlp_Recipe_Safety.Size = new System.Drawing.Size(706, 286);
            this.tlp_Recipe_Safety.TabIndex = 4;
            // 
            // grb_Recipe_Safty_CAN
            // 
            this.grb_Recipe_Safty_CAN.Controls.Add(this.tlp_Recipe_Safety_CAN);
            this.grb_Recipe_Safty_CAN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Safty_CAN.Location = new System.Drawing.Point(5, 216);
            this.grb_Recipe_Safty_CAN.Margin = new System.Windows.Forms.Padding(0);
            this.grb_Recipe_Safty_CAN.Name = "grb_Recipe_Safty_CAN";
            this.grb_Recipe_Safty_CAN.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Safty_CAN.Size = new System.Drawing.Size(696, 65);
            this.grb_Recipe_Safty_CAN.TabIndex = 2;
            this.grb_Recipe_Safty_CAN.TabStop = false;
            this.grb_Recipe_Safty_CAN.Text = "2.1.2 CAN 안전 조건";
            // 
            // tlp_Recipe_Safety_CAN
            // 
            this.tlp_Recipe_Safety_CAN.ColumnCount = 3;
            this.tlp_Recipe_Safety_CAN.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Recipe_Safety_CAN.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Safety_CAN.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Recipe_Safety_CAN.Controls.Add(this.bt_Safety_CAN_MDBC_Load, 2, 0);
            this.tlp_Recipe_Safety_CAN.Controls.Add(this.lb_T_Safety_CAN_File, 0, 0);
            this.tlp_Recipe_Safety_CAN.Controls.Add(this.lb_V_Safety_CAN_File, 1, 0);
            this.tlp_Recipe_Safety_CAN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Safety_CAN.Location = new System.Drawing.Point(5, 23);
            this.tlp_Recipe_Safety_CAN.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Safety_CAN.Name = "tlp_Recipe_Safety_CAN";
            this.tlp_Recipe_Safety_CAN.RowCount = 1;
            this.tlp_Recipe_Safety_CAN.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Safety_CAN.Size = new System.Drawing.Size(686, 37);
            this.tlp_Recipe_Safety_CAN.TabIndex = 0;
            // 
            // bt_Safety_CAN_MDBC_Load
            // 
            this.bt_Safety_CAN_MDBC_Load.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Safety_CAN_MDBC_Load.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.bt_Safety_CAN_MDBC_Load.Location = new System.Drawing.Point(571, 5);
            this.bt_Safety_CAN_MDBC_Load.Margin = new System.Windows.Forms.Padding(5, 5, 0, 5);
            this.bt_Safety_CAN_MDBC_Load.Name = "bt_Safety_CAN_MDBC_Load";
            this.bt_Safety_CAN_MDBC_Load.Size = new System.Drawing.Size(115, 27);
            this.bt_Safety_CAN_MDBC_Load.TabIndex = 4;
            this.bt_Safety_CAN_MDBC_Load.Text = "...";
            this.bt_Safety_CAN_MDBC_Load.UseVisualStyleBackColor = true;
            this.bt_Safety_CAN_MDBC_Load.Click += new System.EventHandler(this.bt_Safety_CAN_MDBC_Load_Click);
            // 
            // lb_T_Safety_CAN_File
            // 
            this.lb_T_Safety_CAN_File.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Safety_CAN_File.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Safety_CAN_File.Enabled = false;
            this.lb_T_Safety_CAN_File.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.lb_T_Safety_CAN_File.Location = new System.Drawing.Point(0, 5);
            this.lb_T_Safety_CAN_File.Margin = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.lb_T_Safety_CAN_File.Name = "lb_T_Safety_CAN_File";
            this.lb_T_Safety_CAN_File.Size = new System.Drawing.Size(145, 27);
            this.lb_T_Safety_CAN_File.TabIndex = 22;
            this.lb_T_Safety_CAN_File.Text = "적용 파일명";
            this.lb_T_Safety_CAN_File.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_V_Safety_CAN_File
            // 
            this.lb_V_Safety_CAN_File.BackColor = System.Drawing.Color.Gainsboro;
            this.lb_V_Safety_CAN_File.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_V_Safety_CAN_File.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_Safety_CAN_File.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lb_V_Safety_CAN_File.ForeColor = System.Drawing.Color.DimGray;
            this.lb_V_Safety_CAN_File.Location = new System.Drawing.Point(155, 5);
            this.lb_V_Safety_CAN_File.Margin = new System.Windows.Forms.Padding(5);
            this.lb_V_Safety_CAN_File.Name = "lb_V_Safety_CAN_File";
            this.lb_V_Safety_CAN_File.Size = new System.Drawing.Size(406, 27);
            this.lb_V_Safety_CAN_File.TabIndex = 11;
            this.lb_V_Safety_CAN_File.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grb_Recipe_Safty_Main
            // 
            this.grb_Recipe_Safty_Main.Controls.Add(this.txt_Safty_Input);
            this.grb_Recipe_Safty_Main.Controls.Add(this.lv_Recipe_Safty);
            this.grb_Recipe_Safty_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Safty_Main.Location = new System.Drawing.Point(5, 5);
            this.grb_Recipe_Safty_Main.Margin = new System.Windows.Forms.Padding(0);
            this.grb_Recipe_Safty_Main.Name = "grb_Recipe_Safty_Main";
            this.grb_Recipe_Safty_Main.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Safty_Main.Size = new System.Drawing.Size(696, 201);
            this.grb_Recipe_Safty_Main.TabIndex = 3;
            this.grb_Recipe_Safty_Main.TabStop = false;
            this.grb_Recipe_Safty_Main.Text = "2.1.1 운영 안전 조건";
            // 
            // txt_Safty_Input
            // 
            this.txt_Safty_Input.Location = new System.Drawing.Point(10, 160);
            this.txt_Safty_Input.Name = "txt_Safty_Input";
            this.txt_Safty_Input.Size = new System.Drawing.Size(135, 25);
            this.txt_Safty_Input.TabIndex = 1;
            this.txt_Safty_Input.Visible = false;
            this.txt_Safty_Input.TextChanged += new System.EventHandler(this.txt_Safty_Input_TextChanged);
            this.txt_Safty_Input.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Safty_Input_KeyDown);
            this.txt_Safty_Input.Leave += new System.EventHandler(this.txt_Safty_Input_Leave);
            // 
            // lv_Recipe_Safty
            // 
            this.lv_Recipe_Safty.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Recipe_Safty.CheckBoxes = true;
            this.lv_Recipe_Safty.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Safty_Use,
            this.lv_Header_Safty_Type,
            this.lv_Header_Safty_Min,
            this.lv_Header_Safty_Range,
            this.lv_Header_Safty_Max});
            this.lv_Recipe_Safty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Recipe_Safty.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lv_Recipe_Safty.FullRowSelect = true;
            this.lv_Recipe_Safty.GridLines = true;
            this.lv_Recipe_Safty.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Recipe_Safty.HideSelection = false;
            listViewItem1.Checked = true;
            listViewItem1.StateImageIndex = 1;
            listViewItem2.Checked = true;
            listViewItem2.StateImageIndex = 1;
            listViewItem3.StateImageIndex = 0;
            listViewItem4.StateImageIndex = 0;
            listViewItem5.StateImageIndex = 0;
            listViewItem6.StateImageIndex = 0;
            this.lv_Recipe_Safty.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3,
            listViewItem4,
            listViewItem5,
            listViewItem6});
            this.lv_Recipe_Safty.Location = new System.Drawing.Point(5, 23);
            this.lv_Recipe_Safty.MultiSelect = false;
            this.lv_Recipe_Safty.Name = "lv_Recipe_Safty";
            this.lv_Recipe_Safty.Size = new System.Drawing.Size(686, 173);
            this.lv_Recipe_Safty.TabIndex = 0;
            this.lv_Recipe_Safty.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Safty.View = System.Windows.Forms.View.Details;
            this.lv_Recipe_Safty.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lv_Recipe_Safty_ItemChecked);
            this.lv_Recipe_Safty.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lv_Recipe_Safty_MouseClick);
            // 
            // lv_Header_Safty_Use
            // 
            this.lv_Header_Safty_Use.Tag = "lv_Header_Safty_Use";
            this.lv_Header_Safty_Use.Text = "사용 유무";
            this.lv_Header_Safty_Use.Width = 70;
            // 
            // lv_Header_Safty_Type
            // 
            this.lv_Header_Safty_Type.Tag = "lv_Header_Safty_Type";
            this.lv_Header_Safty_Type.Text = "조건 종류";
            this.lv_Header_Safty_Type.Width = 180;
            // 
            // lv_Header_Safty_Min
            // 
            this.lv_Header_Safty_Min.Tag = "lv_Header_Safty_Min";
            this.lv_Header_Safty_Min.Text = "최소";
            this.lv_Header_Safty_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Min.Width = 80;
            // 
            // lv_Header_Safty_Range
            // 
            this.lv_Header_Safty_Range.Tag = "lv_Header_Safty_Range";
            this.lv_Header_Safty_Range.Text = "";
            this.lv_Header_Safty_Range.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Range.Width = 40;
            // 
            // lv_Header_Safty_Max
            // 
            this.lv_Header_Safty_Max.Tag = "lv_Header_Safty_Max";
            this.lv_Header_Safty_Max.Text = "최대";
            this.lv_Header_Safty_Max.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Max.Width = 80;
            // 
            // tlp_Recipe_Step_Cmd
            // 
            this.tlp_Recipe_Step_Cmd.ColumnCount = 3;
            this.tlp_Recipe_Step_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Recipe_Step_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Recipe_Step_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Recipe_Step_Cmd.Controls.Add(this.bt_Step_Det_Edit, 1, 0);
            this.tlp_Recipe_Step_Cmd.Controls.Add(this.bt_Step_Det_Init, 0, 0);
            this.tlp_Recipe_Step_Cmd.Controls.Add(this.bt_Step_Det_Save, 2, 0);
            this.tlp_Recipe_Step_Cmd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Cmd.Location = new System.Drawing.Point(3, 920);
            this.tlp_Recipe_Step_Cmd.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.tlp_Recipe_Step_Cmd.Name = "tlp_Recipe_Step_Cmd";
            this.tlp_Recipe_Step_Cmd.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.tlp_Recipe_Step_Cmd.RowCount = 1;
            this.tlp_Recipe_Step_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Cmd.Size = new System.Drawing.Size(716, 57);
            this.tlp_Recipe_Step_Cmd.TabIndex = 1;
            // 
            // bt_Step_Det_Edit
            // 
            this.bt_Step_Det_Edit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Step_Det_Edit.Location = new System.Drawing.Point(351, 6);
            this.bt_Step_Det_Edit.Name = "bt_Step_Det_Edit";
            this.bt_Step_Det_Edit.Size = new System.Drawing.Size(14, 48);
            this.bt_Step_Det_Edit.TabIndex = 2;
            this.bt_Step_Det_Edit.Text = "Schedule Modify";
            this.bt_Step_Det_Edit.UseVisualStyleBackColor = true;
            this.bt_Step_Det_Edit.Visible = false;
            this.bt_Step_Det_Edit.Click += new System.EventHandler(this.bt_Step_Det_Edit_Click);
            // 
            // bt_Step_Det_Init
            // 
            this.bt_Step_Det_Init.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Step_Det_Init.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Step_Det_Init.Location = new System.Drawing.Point(3, 6);
            this.bt_Step_Det_Init.Name = "bt_Step_Det_Init";
            this.bt_Step_Det_Init.Size = new System.Drawing.Size(342, 48);
            this.bt_Step_Det_Init.TabIndex = 0;
            this.bt_Step_Det_Init.Text = "스케줄 초기화";
            this.bt_Step_Det_Init.UseVisualStyleBackColor = true;
            this.bt_Step_Det_Init.Click += new System.EventHandler(this.bt_Step_Det_Init_Click);
            // 
            // bt_Step_Det_Save
            // 
            this.bt_Step_Det_Save.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Step_Det_Save.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Step_Det_Save.Location = new System.Drawing.Point(371, 6);
            this.bt_Step_Det_Save.Name = "bt_Step_Det_Save";
            this.bt_Step_Det_Save.Size = new System.Drawing.Size(342, 48);
            this.bt_Step_Det_Save.TabIndex = 1;
            this.bt_Step_Det_Save.Text = "스케줄 저장";
            this.bt_Step_Det_Save.UseVisualStyleBackColor = true;
            this.bt_Step_Det_Save.Click += new System.EventHandler(this.bt_Step_Det_Save_Click);
            // 
            // grb_Recipe_Step
            // 
            this.grb_Recipe_Step.Controls.Add(this.lv_Recipe_Step);
            this.grb_Recipe_Step.Controls.Add(this.tlp_Recipe_Step_Edit);
            this.grb_Recipe_Step.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step.Location = new System.Drawing.Point(3, 333);
            this.grb_Recipe_Step.Name = "grb_Recipe_Step";
            this.grb_Recipe_Step.Size = new System.Drawing.Size(716, 576);
            this.grb_Recipe_Step.TabIndex = 1;
            this.grb_Recipe_Step.TabStop = false;
            this.grb_Recipe_Step.Text = "2.2 Step 정보";
            // 
            // lv_Recipe_Step
            // 
            this.lv_Recipe_Step.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Recipe_Step.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Step_No,
            this.lv_Header_Step_Type,
            this.lv_Header_Step_Mode,
            this.lv_Header_Step_Cond,
            this.lv_Header_Step_CutOff,
            this.lv_Header_Step_Logging,
            this.lv_Header_Step_Move});
            this.lv_Recipe_Step.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Recipe_Step.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lv_Recipe_Step.FullRowSelect = true;
            this.lv_Recipe_Step.GridLines = true;
            this.lv_Recipe_Step.HideSelection = false;
            this.lv_Recipe_Step.Location = new System.Drawing.Point(3, 56);
            this.lv_Recipe_Step.MultiSelect = false;
            this.lv_Recipe_Step.Name = "lv_Recipe_Step";
            this.lv_Recipe_Step.Size = new System.Drawing.Size(710, 517);
            this.lv_Recipe_Step.TabIndex = 3;
            this.lv_Recipe_Step.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Step.View = System.Windows.Forms.View.Details;
            this.lv_Recipe_Step.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lv_Recipe_Step_MouseClick);
            // 
            // lv_Header_Step_No
            // 
            this.lv_Header_Step_No.Tag = "lv_Header_Step_No";
            this.lv_Header_Step_No.Text = "No";
            this.lv_Header_Step_No.Width = 40;
            // 
            // lv_Header_Step_Type
            // 
            this.lv_Header_Step_Type.Tag = "lv_Header_Step_Type";
            this.lv_Header_Step_Type.Text = "Type";
            this.lv_Header_Step_Type.Width = 85;
            // 
            // lv_Header_Step_Mode
            // 
            this.lv_Header_Step_Mode.Tag = "lv_Header_Step_Mode";
            this.lv_Header_Step_Mode.Text = "Mode";
            this.lv_Header_Step_Mode.Width = 70;
            // 
            // lv_Header_Step_Cond
            // 
            this.lv_Header_Step_Cond.Tag = "lv_Header_Step_Cond";
            this.lv_Header_Step_Cond.Text = "동작조건";
            this.lv_Header_Step_Cond.Width = 130;
            // 
            // lv_Header_Step_CutOff
            // 
            this.lv_Header_Step_CutOff.Tag = "lv_Header_Step_CutOff";
            this.lv_Header_Step_CutOff.Text = "종료조건";
            this.lv_Header_Step_CutOff.Width = 140;
            // 
            // lv_Header_Step_Logging
            // 
            this.lv_Header_Step_Logging.Tag = "lv_Header_Step_Logging";
            this.lv_Header_Step_Logging.Text = "기록조건";
            this.lv_Header_Step_Logging.Width = 100;
            // 
            // lv_Header_Step_Move
            // 
            this.lv_Header_Step_Move.Tag = "lv_Header_Step_Move";
            this.lv_Header_Step_Move.Text = "Step 이동";
            this.lv_Header_Step_Move.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Step_Move.Width = 110;
            // 
            // tlp_Recipe_Step_Edit
            // 
            this.tlp_Recipe_Step_Edit.ColumnCount = 4;
            this.tlp_Recipe_Step_Edit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Recipe_Step_Edit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Recipe_Step_Edit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Recipe_Step_Edit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_Recipe_Step_Edit.Controls.Add(this.bt_Step_Det_Dn, 3, 0);
            this.tlp_Recipe_Step_Edit.Controls.Add(this.bt_Step_Det_Ins, 0, 0);
            this.tlp_Recipe_Step_Edit.Controls.Add(this.bt_Step_Det_Del, 1, 0);
            this.tlp_Recipe_Step_Edit.Controls.Add(this.bt_Step_Det_Up, 2, 0);
            this.tlp_Recipe_Step_Edit.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_Recipe_Step_Edit.Location = new System.Drawing.Point(3, 21);
            this.tlp_Recipe_Step_Edit.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Edit.Name = "tlp_Recipe_Step_Edit";
            this.tlp_Recipe_Step_Edit.RowCount = 1;
            this.tlp_Recipe_Step_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Edit.Size = new System.Drawing.Size(710, 35);
            this.tlp_Recipe_Step_Edit.TabIndex = 2;
            // 
            // bt_Step_Det_Dn
            // 
            this.bt_Step_Det_Dn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Step_Det_Dn.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Step_Det_Dn.Location = new System.Drawing.Point(534, 3);
            this.bt_Step_Det_Dn.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.bt_Step_Det_Dn.Name = "bt_Step_Det_Dn";
            this.bt_Step_Det_Dn.Size = new System.Drawing.Size(176, 29);
            this.bt_Step_Det_Dn.TabIndex = 3;
            this.bt_Step_Det_Dn.Text = "아래로 이동 (↓)";
            this.bt_Step_Det_Dn.UseVisualStyleBackColor = true;
            this.bt_Step_Det_Dn.Click += new System.EventHandler(this.bt_Step_Det_Dn_Click);
            // 
            // bt_Step_Det_Ins
            // 
            this.bt_Step_Det_Ins.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Step_Det_Ins.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Step_Det_Ins.Location = new System.Drawing.Point(0, 3);
            this.bt_Step_Det_Ins.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.bt_Step_Det_Ins.Name = "bt_Step_Det_Ins";
            this.bt_Step_Det_Ins.Size = new System.Drawing.Size(174, 29);
            this.bt_Step_Det_Ins.TabIndex = 0;
            this.bt_Step_Det_Ins.Text = "신 규";
            this.bt_Step_Det_Ins.UseVisualStyleBackColor = true;
            this.bt_Step_Det_Ins.Click += new System.EventHandler(this.bt_Step_Det_Ins_Click);
            // 
            // bt_Step_Det_Del
            // 
            this.bt_Step_Det_Del.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Step_Det_Del.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Step_Det_Del.Location = new System.Drawing.Point(180, 3);
            this.bt_Step_Det_Del.Name = "bt_Step_Det_Del";
            this.bt_Step_Det_Del.Size = new System.Drawing.Size(171, 29);
            this.bt_Step_Det_Del.TabIndex = 2;
            this.bt_Step_Det_Del.Text = "삭 제";
            this.bt_Step_Det_Del.UseVisualStyleBackColor = true;
            this.bt_Step_Det_Del.Click += new System.EventHandler(this.bt_Step_Det_Del_Click);
            // 
            // bt_Step_Det_Up
            // 
            this.bt_Step_Det_Up.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Step_Det_Up.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Step_Det_Up.Location = new System.Drawing.Point(357, 3);
            this.bt_Step_Det_Up.Name = "bt_Step_Det_Up";
            this.bt_Step_Det_Up.Size = new System.Drawing.Size(171, 29);
            this.bt_Step_Det_Up.TabIndex = 1;
            this.bt_Step_Det_Up.Text = "위로 이동 (↑)";
            this.bt_Step_Det_Up.UseVisualStyleBackColor = true;
            this.bt_Step_Det_Up.Click += new System.EventHandler(this.bt_Step_Det_Up_Click);
            // 
            // grb_Recipe_Edit
            // 
            this.grb_Recipe_Edit.BackColor = System.Drawing.Color.White;
            this.grb_Recipe_Edit.Controls.Add(this.tlp_Recipe_Step_Set);
            this.grb_Recipe_Edit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Edit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Edit.Location = new System.Drawing.Point(995, 1);
            this.grb_Recipe_Edit.Margin = new System.Windows.Forms.Padding(1);
            this.grb_Recipe_Edit.Name = "grb_Recipe_Edit";
            this.grb_Recipe_Edit.Size = new System.Drawing.Size(678, 999);
            this.grb_Recipe_Edit.TabIndex = 5;
            this.grb_Recipe_Edit.TabStop = false;
            this.grb_Recipe_Edit.Text = "3. Step 상세 정보 및 조건";
            // 
            // tlp_Recipe_Step_Set
            // 
            this.tlp_Recipe_Step_Set.ColumnCount = 1;
            this.tlp_Recipe_Step_Set.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set.Controls.Add(this.tableLayoutPanel2, 0, 3);
            this.tlp_Recipe_Step_Set.Controls.Add(this.grb_Recipe_Step_Mode, 0, 0);
            this.tlp_Recipe_Step_Set.Controls.Add(this.grb_Recipe_Step_Set, 0, 1);
            this.tlp_Recipe_Step_Set.Controls.Add(this.grb_Recipe_Step_AUX_CAN, 0, 4);
            this.tlp_Recipe_Step_Set.Controls.Add(this.tlp_Recipe_Edit_Cmd, 0, 5);
            this.tlp_Recipe_Step_Set.Controls.Add(this.tlp_Recipe_CutOff_Temp, 0, 2);
            this.tlp_Recipe_Step_Set.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set.Location = new System.Drawing.Point(3, 23);
            this.tlp_Recipe_Step_Set.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set.Name = "tlp_Recipe_Step_Set";
            this.tlp_Recipe_Step_Set.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_Recipe_Step_Set.RowCount = 6;
            this.tlp_Recipe_Step_Set.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tlp_Recipe_Step_Set.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tlp_Recipe_Step_Set.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.tlp_Recipe_Step_Set.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlp_Recipe_Step_Set.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlp_Recipe_Step_Set.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set.Size = new System.Drawing.Size(672, 973);
            this.tlp_Recipe_Step_Set.TabIndex = 2;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.grb_Recipe_Step_Safety, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.grb_Recipe_Step_Logging, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(5, 650);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(662, 160);
            this.tableLayoutPanel2.TabIndex = 5;
            // 
            // grb_Recipe_Step_Safety
            // 
            this.grb_Recipe_Step_Safety.Controls.Add(this.tableLayoutPanel1);
            this.grb_Recipe_Step_Safety.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step_Safety.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Step_Safety.Location = new System.Drawing.Point(336, 5);
            this.grb_Recipe_Step_Safety.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Safety.Name = "grb_Recipe_Step_Safety";
            this.grb_Recipe_Step_Safety.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Safety.Size = new System.Drawing.Size(321, 150);
            this.grb_Recipe_Step_Safety.TabIndex = 4;
            this.grb_Recipe_Step_Safety.TabStop = false;
            this.grb_Recipe_Step_Safety.Text = "3.6 Step 안전 조건";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.Controls.Add(this.chb_Step_Safety_Temp, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.chb_Step_Safety_Volt, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.chb_Step_Safety_Capa, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lb_T_Step_Safety_Temp_Unit, 4, 3);
            this.tableLayoutPanel1.Controls.Add(this.nud_Step_Safety_Temp_Upper, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.nud_Step_Safety_Temp_Lower, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.lb_T_Step_Safety_Capa_Unit, 4, 2);
            this.tableLayoutPanel1.Controls.Add(this.lb_T_Step_Safety_Volt_Unit, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.chb_Step_Safety_Curr, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lb_T_Step_Safety_Curr_Unit, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.lb_T_Step_Safety_Temp_Range, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.nud_Step_Safety_Capa_Upper, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.nud_Step_Safety_Capa_Lower, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lb_T_Step_Safety_Volt_Range, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.lb_T_Step_Safety_Capa_Range, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.lb_T_Step_Safety_Curr_Range, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.nud_Step_Safety_Volt_Lower, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.nud_Step_Safety_Curr_Lower, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.nud_Step_Safety_Volt_Upper, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.nud_Step_Safety_Curr_Upper, 3, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(5, 25);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(311, 120);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // chb_Step_Safety_Temp
            // 
            this.chb_Step_Safety_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Step_Safety_Temp.Enabled = false;
            this.chb_Step_Safety_Temp.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Step_Safety_Temp.Location = new System.Drawing.Point(5, 91);
            this.chb_Step_Safety_Temp.Margin = new System.Windows.Forms.Padding(5, 1, 1, 1);
            this.chb_Step_Safety_Temp.Name = "chb_Step_Safety_Temp";
            this.chb_Step_Safety_Temp.Size = new System.Drawing.Size(89, 28);
            this.chb_Step_Safety_Temp.TabIndex = 50;
            this.chb_Step_Safety_Temp.Text = "온도 :";
            this.chb_Step_Safety_Temp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Step_Safety_Temp.UseVisualStyleBackColor = true;
            this.chb_Step_Safety_Temp.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chb_Step_Safety_Volt
            // 
            this.chb_Step_Safety_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Step_Safety_Volt.Enabled = false;
            this.chb_Step_Safety_Volt.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Step_Safety_Volt.Location = new System.Drawing.Point(5, 1);
            this.chb_Step_Safety_Volt.Margin = new System.Windows.Forms.Padding(5, 1, 1, 1);
            this.chb_Step_Safety_Volt.Name = "chb_Step_Safety_Volt";
            this.chb_Step_Safety_Volt.Size = new System.Drawing.Size(89, 28);
            this.chb_Step_Safety_Volt.TabIndex = 1;
            this.chb_Step_Safety_Volt.Text = "전압 :";
            this.chb_Step_Safety_Volt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Step_Safety_Volt.UseVisualStyleBackColor = true;
            this.chb_Step_Safety_Volt.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chb_Step_Safety_Capa
            // 
            this.chb_Step_Safety_Capa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Step_Safety_Capa.Enabled = false;
            this.chb_Step_Safety_Capa.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Step_Safety_Capa.Location = new System.Drawing.Point(5, 61);
            this.chb_Step_Safety_Capa.Margin = new System.Windows.Forms.Padding(5, 1, 1, 1);
            this.chb_Step_Safety_Capa.Name = "chb_Step_Safety_Capa";
            this.chb_Step_Safety_Capa.Size = new System.Drawing.Size(89, 28);
            this.chb_Step_Safety_Capa.TabIndex = 46;
            this.chb_Step_Safety_Capa.Text = "용량 :";
            this.chb_Step_Safety_Capa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Step_Safety_Capa.UseVisualStyleBackColor = true;
            this.chb_Step_Safety_Capa.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // lb_T_Step_Safety_Temp_Unit
            // 
            this.lb_T_Step_Safety_Temp_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Step_Safety_Temp_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Step_Safety_Temp_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Step_Safety_Temp_Unit.Location = new System.Drawing.Point(275, 90);
            this.lb_T_Step_Safety_Temp_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Step_Safety_Temp_Unit.Name = "lb_T_Step_Safety_Temp_Unit";
            this.lb_T_Step_Safety_Temp_Unit.Size = new System.Drawing.Size(36, 30);
            this.lb_T_Step_Safety_Temp_Unit.TabIndex = 51;
            this.lb_T_Step_Safety_Temp_Unit.Text = "(℃)";
            this.lb_T_Step_Safety_Temp_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Step_Safety_Temp_Upper
            // 
            this.nud_Step_Safety_Temp_Upper.BackColor = System.Drawing.Color.White;
            this.nud_Step_Safety_Temp_Upper.DecimalPlaces = 3;
            this.nud_Step_Safety_Temp_Upper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Step_Safety_Temp_Upper.Enabled = false;
            this.nud_Step_Safety_Temp_Upper.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.nud_Step_Safety_Temp_Upper.Location = new System.Drawing.Point(198, 93);
            this.nud_Step_Safety_Temp_Upper.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Step_Safety_Temp_Upper.Name = "nud_Step_Safety_Temp_Upper";
            this.nud_Step_Safety_Temp_Upper.Size = new System.Drawing.Size(74, 29);
            this.nud_Step_Safety_Temp_Upper.TabIndex = 53;
            this.nud_Step_Safety_Temp_Upper.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // nud_Step_Safety_Temp_Lower
            // 
            this.nud_Step_Safety_Temp_Lower.BackColor = System.Drawing.Color.White;
            this.nud_Step_Safety_Temp_Lower.DecimalPlaces = 3;
            this.nud_Step_Safety_Temp_Lower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Step_Safety_Temp_Lower.Enabled = false;
            this.nud_Step_Safety_Temp_Lower.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.nud_Step_Safety_Temp_Lower.Location = new System.Drawing.Point(98, 93);
            this.nud_Step_Safety_Temp_Lower.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Step_Safety_Temp_Lower.Name = "nud_Step_Safety_Temp_Lower";
            this.nud_Step_Safety_Temp_Lower.Size = new System.Drawing.Size(74, 29);
            this.nud_Step_Safety_Temp_Lower.TabIndex = 52;
            this.nud_Step_Safety_Temp_Lower.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Step_Safety_Capa_Unit
            // 
            this.lb_T_Step_Safety_Capa_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Step_Safety_Capa_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Step_Safety_Capa_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Step_Safety_Capa_Unit.Location = new System.Drawing.Point(275, 60);
            this.lb_T_Step_Safety_Capa_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Step_Safety_Capa_Unit.Name = "lb_T_Step_Safety_Capa_Unit";
            this.lb_T_Step_Safety_Capa_Unit.Size = new System.Drawing.Size(36, 30);
            this.lb_T_Step_Safety_Capa_Unit.TabIndex = 47;
            this.lb_T_Step_Safety_Capa_Unit.Text = "(Ah)";
            this.lb_T_Step_Safety_Capa_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Step_Safety_Volt_Unit
            // 
            this.lb_T_Step_Safety_Volt_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Step_Safety_Volt_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Step_Safety_Volt_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Step_Safety_Volt_Unit.Location = new System.Drawing.Point(275, 0);
            this.lb_T_Step_Safety_Volt_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Step_Safety_Volt_Unit.Name = "lb_T_Step_Safety_Volt_Unit";
            this.lb_T_Step_Safety_Volt_Unit.Size = new System.Drawing.Size(36, 30);
            this.lb_T_Step_Safety_Volt_Unit.TabIndex = 26;
            this.lb_T_Step_Safety_Volt_Unit.Text = "(V)";
            this.lb_T_Step_Safety_Volt_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chb_Step_Safety_Curr
            // 
            this.chb_Step_Safety_Curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Step_Safety_Curr.Enabled = false;
            this.chb_Step_Safety_Curr.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Step_Safety_Curr.Location = new System.Drawing.Point(5, 31);
            this.chb_Step_Safety_Curr.Margin = new System.Windows.Forms.Padding(5, 1, 1, 1);
            this.chb_Step_Safety_Curr.Name = "chb_Step_Safety_Curr";
            this.chb_Step_Safety_Curr.Size = new System.Drawing.Size(89, 28);
            this.chb_Step_Safety_Curr.TabIndex = 1;
            this.chb_Step_Safety_Curr.Text = "전류 :";
            this.chb_Step_Safety_Curr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Step_Safety_Curr.UseVisualStyleBackColor = true;
            this.chb_Step_Safety_Curr.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // lb_T_Step_Safety_Curr_Unit
            // 
            this.lb_T_Step_Safety_Curr_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Step_Safety_Curr_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Step_Safety_Curr_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Step_Safety_Curr_Unit.Location = new System.Drawing.Point(275, 30);
            this.lb_T_Step_Safety_Curr_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Step_Safety_Curr_Unit.Name = "lb_T_Step_Safety_Curr_Unit";
            this.lb_T_Step_Safety_Curr_Unit.Size = new System.Drawing.Size(36, 30);
            this.lb_T_Step_Safety_Curr_Unit.TabIndex = 25;
            this.lb_T_Step_Safety_Curr_Unit.Text = "(A)";
            this.lb_T_Step_Safety_Curr_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Step_Safety_Temp_Range
            // 
            this.lb_T_Step_Safety_Temp_Range.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Step_Safety_Temp_Range.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Step_Safety_Temp_Range.Location = new System.Drawing.Point(177, 92);
            this.lb_T_Step_Safety_Temp_Range.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Step_Safety_Temp_Range.Name = "lb_T_Step_Safety_Temp_Range";
            this.lb_T_Step_Safety_Temp_Range.Size = new System.Drawing.Size(16, 26);
            this.lb_T_Step_Safety_Temp_Range.TabIndex = 45;
            this.lb_T_Step_Safety_Temp_Range.Text = "~";
            this.lb_T_Step_Safety_Temp_Range.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Step_Safety_Capa_Upper
            // 
            this.nud_Step_Safety_Capa_Upper.BackColor = System.Drawing.Color.White;
            this.nud_Step_Safety_Capa_Upper.DecimalPlaces = 3;
            this.nud_Step_Safety_Capa_Upper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Step_Safety_Capa_Upper.Enabled = false;
            this.nud_Step_Safety_Capa_Upper.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.nud_Step_Safety_Capa_Upper.Location = new System.Drawing.Point(198, 63);
            this.nud_Step_Safety_Capa_Upper.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Step_Safety_Capa_Upper.Name = "nud_Step_Safety_Capa_Upper";
            this.nud_Step_Safety_Capa_Upper.Size = new System.Drawing.Size(74, 29);
            this.nud_Step_Safety_Capa_Upper.TabIndex = 49;
            this.nud_Step_Safety_Capa_Upper.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // nud_Step_Safety_Capa_Lower
            // 
            this.nud_Step_Safety_Capa_Lower.BackColor = System.Drawing.Color.White;
            this.nud_Step_Safety_Capa_Lower.DecimalPlaces = 3;
            this.nud_Step_Safety_Capa_Lower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Step_Safety_Capa_Lower.Enabled = false;
            this.nud_Step_Safety_Capa_Lower.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.nud_Step_Safety_Capa_Lower.Location = new System.Drawing.Point(98, 63);
            this.nud_Step_Safety_Capa_Lower.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Step_Safety_Capa_Lower.Name = "nud_Step_Safety_Capa_Lower";
            this.nud_Step_Safety_Capa_Lower.Size = new System.Drawing.Size(74, 29);
            this.nud_Step_Safety_Capa_Lower.TabIndex = 48;
            this.nud_Step_Safety_Capa_Lower.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Step_Safety_Volt_Range
            // 
            this.lb_T_Step_Safety_Volt_Range.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Step_Safety_Volt_Range.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Step_Safety_Volt_Range.Location = new System.Drawing.Point(177, 2);
            this.lb_T_Step_Safety_Volt_Range.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Step_Safety_Volt_Range.Name = "lb_T_Step_Safety_Volt_Range";
            this.lb_T_Step_Safety_Volt_Range.Size = new System.Drawing.Size(16, 26);
            this.lb_T_Step_Safety_Volt_Range.TabIndex = 42;
            this.lb_T_Step_Safety_Volt_Range.Text = "~";
            this.lb_T_Step_Safety_Volt_Range.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Step_Safety_Capa_Range
            // 
            this.lb_T_Step_Safety_Capa_Range.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Step_Safety_Capa_Range.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Step_Safety_Capa_Range.Location = new System.Drawing.Point(177, 62);
            this.lb_T_Step_Safety_Capa_Range.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Step_Safety_Capa_Range.Name = "lb_T_Step_Safety_Capa_Range";
            this.lb_T_Step_Safety_Capa_Range.Size = new System.Drawing.Size(16, 26);
            this.lb_T_Step_Safety_Capa_Range.TabIndex = 44;
            this.lb_T_Step_Safety_Capa_Range.Text = "~";
            this.lb_T_Step_Safety_Capa_Range.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Step_Safety_Curr_Range
            // 
            this.lb_T_Step_Safety_Curr_Range.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Step_Safety_Curr_Range.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Step_Safety_Curr_Range.Location = new System.Drawing.Point(177, 32);
            this.lb_T_Step_Safety_Curr_Range.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Step_Safety_Curr_Range.Name = "lb_T_Step_Safety_Curr_Range";
            this.lb_T_Step_Safety_Curr_Range.Size = new System.Drawing.Size(16, 26);
            this.lb_T_Step_Safety_Curr_Range.TabIndex = 43;
            this.lb_T_Step_Safety_Curr_Range.Text = "~";
            this.lb_T_Step_Safety_Curr_Range.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Step_Safety_Volt_Lower
            // 
            this.nud_Step_Safety_Volt_Lower.BackColor = System.Drawing.Color.White;
            this.nud_Step_Safety_Volt_Lower.DecimalPlaces = 3;
            this.nud_Step_Safety_Volt_Lower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Step_Safety_Volt_Lower.Enabled = false;
            this.nud_Step_Safety_Volt_Lower.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.nud_Step_Safety_Volt_Lower.Location = new System.Drawing.Point(98, 3);
            this.nud_Step_Safety_Volt_Lower.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Step_Safety_Volt_Lower.Name = "nud_Step_Safety_Volt_Lower";
            this.nud_Step_Safety_Volt_Lower.Size = new System.Drawing.Size(74, 29);
            this.nud_Step_Safety_Volt_Lower.TabIndex = 29;
            this.nud_Step_Safety_Volt_Lower.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // nud_Step_Safety_Curr_Lower
            // 
            this.nud_Step_Safety_Curr_Lower.BackColor = System.Drawing.Color.White;
            this.nud_Step_Safety_Curr_Lower.DecimalPlaces = 3;
            this.nud_Step_Safety_Curr_Lower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Step_Safety_Curr_Lower.Enabled = false;
            this.nud_Step_Safety_Curr_Lower.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.nud_Step_Safety_Curr_Lower.Location = new System.Drawing.Point(98, 33);
            this.nud_Step_Safety_Curr_Lower.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Step_Safety_Curr_Lower.Name = "nud_Step_Safety_Curr_Lower";
            this.nud_Step_Safety_Curr_Lower.Size = new System.Drawing.Size(74, 29);
            this.nud_Step_Safety_Curr_Lower.TabIndex = 28;
            this.nud_Step_Safety_Curr_Lower.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // nud_Step_Safety_Volt_Upper
            // 
            this.nud_Step_Safety_Volt_Upper.BackColor = System.Drawing.Color.White;
            this.nud_Step_Safety_Volt_Upper.DecimalPlaces = 3;
            this.nud_Step_Safety_Volt_Upper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Step_Safety_Volt_Upper.Enabled = false;
            this.nud_Step_Safety_Volt_Upper.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.nud_Step_Safety_Volt_Upper.Location = new System.Drawing.Point(198, 3);
            this.nud_Step_Safety_Volt_Upper.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Step_Safety_Volt_Upper.Name = "nud_Step_Safety_Volt_Upper";
            this.nud_Step_Safety_Volt_Upper.Size = new System.Drawing.Size(74, 29);
            this.nud_Step_Safety_Volt_Upper.TabIndex = 28;
            this.nud_Step_Safety_Volt_Upper.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // nud_Step_Safety_Curr_Upper
            // 
            this.nud_Step_Safety_Curr_Upper.BackColor = System.Drawing.Color.White;
            this.nud_Step_Safety_Curr_Upper.DecimalPlaces = 3;
            this.nud_Step_Safety_Curr_Upper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Step_Safety_Curr_Upper.Enabled = false;
            this.nud_Step_Safety_Curr_Upper.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.nud_Step_Safety_Curr_Upper.Location = new System.Drawing.Point(198, 33);
            this.nud_Step_Safety_Curr_Upper.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Step_Safety_Curr_Upper.Name = "nud_Step_Safety_Curr_Upper";
            this.nud_Step_Safety_Curr_Upper.Size = new System.Drawing.Size(74, 29);
            this.nud_Step_Safety_Curr_Upper.TabIndex = 27;
            this.nud_Step_Safety_Curr_Upper.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // grb_Recipe_Step_Logging
            // 
            this.grb_Recipe_Step_Logging.Controls.Add(this.tlp_Recipe_Step_Cycle);
            this.grb_Recipe_Step_Logging.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step_Logging.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Step_Logging.Location = new System.Drawing.Point(5, 5);
            this.grb_Recipe_Step_Logging.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Logging.Name = "grb_Recipe_Step_Logging";
            this.grb_Recipe_Step_Logging.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Logging.Size = new System.Drawing.Size(321, 150);
            this.grb_Recipe_Step_Logging.TabIndex = 2;
            this.grb_Recipe_Step_Logging.TabStop = false;
            this.grb_Recipe_Step_Logging.Text = "3.5 기록조건";
            // 
            // tlp_Recipe_Step_Cycle
            // 
            this.tlp_Recipe_Step_Cycle.ColumnCount = 4;
            this.tlp_Recipe_Step_Cycle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tlp_Recipe_Step_Cycle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Cycle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlp_Recipe_Step_Cycle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.bt_Logging_Set, 3, 0);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.chb_Logging_Time, 0, 0);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.nud_Logging_Time, 1, 0);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.lb_Logging_Time_Unit, 2, 0);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.chb_Cycle_Cnt, 0, 3);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.nud_Cycle_Cnt, 1, 3);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.lb_Cycle_Cnt_Unit, 2, 3);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.chb_Logging_Time_Temp, 0, 2);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.nud_Logging_Time_Temp, 1, 2);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.lb_Logging_Time_Temp_Unit, 2, 2);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.chb_Logging_Time_Volt, 0, 1);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.nud_Logging_Time_Volt, 1, 1);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.lb_Logging_Time_Volt_Unit, 2, 1);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.chb_Logging_Time_Curr, 0, 4);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.nud_Logging_Time_Curr, 1, 4);
            this.tlp_Recipe_Step_Cycle.Controls.Add(this.lb_Logging_Time_Curr_Unit, 2, 4);
            this.tlp_Recipe_Step_Cycle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Cycle.Location = new System.Drawing.Point(5, 25);
            this.tlp_Recipe_Step_Cycle.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Cycle.Name = "tlp_Recipe_Step_Cycle";
            this.tlp_Recipe_Step_Cycle.RowCount = 5;
            this.tlp_Recipe_Step_Cycle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Cycle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Cycle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Cycle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Cycle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Cycle.Size = new System.Drawing.Size(311, 120);
            this.tlp_Recipe_Step_Cycle.TabIndex = 0;
            // 
            // bt_Logging_Set
            // 
            this.bt_Logging_Set.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Logging_Set.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.bt_Logging_Set.Location = new System.Drawing.Point(232, 1);
            this.bt_Logging_Set.Margin = new System.Windows.Forms.Padding(1);
            this.bt_Logging_Set.Name = "bt_Logging_Set";
            this.bt_Logging_Set.Size = new System.Drawing.Size(78, 22);
            this.bt_Logging_Set.TabIndex = 9;
            this.bt_Logging_Set.Text = "전체 적용";
            this.bt_Logging_Set.UseVisualStyleBackColor = true;
            this.bt_Logging_Set.Click += new System.EventHandler(this.bt_Logging_Set_Click);
            // 
            // chb_Logging_Time
            // 
            this.chb_Logging_Time.Checked = true;
            this.chb_Logging_Time.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_Logging_Time.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Logging_Time.Enabled = false;
            this.chb_Logging_Time.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Logging_Time.Location = new System.Drawing.Point(5, 1);
            this.chb_Logging_Time.Margin = new System.Windows.Forms.Padding(5, 1, 1, 1);
            this.chb_Logging_Time.Name = "chb_Logging_Time";
            this.chb_Logging_Time.Size = new System.Drawing.Size(89, 22);
            this.chb_Logging_Time.TabIndex = 1;
            this.chb_Logging_Time.Text = "기록 주기 :";
            this.chb_Logging_Time.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Logging_Time.UseVisualStyleBackColor = true;
            // 
            // nud_Logging_Time
            // 
            this.nud_Logging_Time.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Logging_Time.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Logging_Time.Location = new System.Drawing.Point(96, 1);
            this.nud_Logging_Time.Margin = new System.Windows.Forms.Padding(1);
            this.nud_Logging_Time.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nud_Logging_Time.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nud_Logging_Time.Name = "nud_Logging_Time";
            this.nud_Logging_Time.Size = new System.Drawing.Size(89, 30);
            this.nud_Logging_Time.TabIndex = 31;
            this.nud_Logging_Time.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_Logging_Time.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // lb_Logging_Time_Unit
            // 
            this.lb_Logging_Time_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Logging_Time_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_Logging_Time_Unit.Location = new System.Drawing.Point(186, 0);
            this.lb_Logging_Time_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_Logging_Time_Unit.Name = "lb_Logging_Time_Unit";
            this.lb_Logging_Time_Unit.Size = new System.Drawing.Size(45, 24);
            this.lb_Logging_Time_Unit.TabIndex = 3;
            this.lb_Logging_Time_Unit.Text = "(㎳)";
            this.lb_Logging_Time_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chb_Cycle_Cnt
            // 
            this.chb_Cycle_Cnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Cycle_Cnt.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Cycle_Cnt.Location = new System.Drawing.Point(5, 73);
            this.chb_Cycle_Cnt.Margin = new System.Windows.Forms.Padding(5, 1, 1, 1);
            this.chb_Cycle_Cnt.Name = "chb_Cycle_Cnt";
            this.chb_Cycle_Cnt.Size = new System.Drawing.Size(89, 22);
            this.chb_Cycle_Cnt.TabIndex = 0;
            this.chb_Cycle_Cnt.Text = "반복 횟수 :";
            this.chb_Cycle_Cnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Cycle_Cnt.UseVisualStyleBackColor = true;
            // 
            // nud_Cycle_Cnt
            // 
            this.nud_Cycle_Cnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cycle_Cnt.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Cycle_Cnt.Location = new System.Drawing.Point(96, 73);
            this.nud_Cycle_Cnt.Margin = new System.Windows.Forms.Padding(1);
            this.nud_Cycle_Cnt.Maximum = new decimal(new int[] {
            4000,
            0,
            0,
            0});
            this.nud_Cycle_Cnt.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.nud_Cycle_Cnt.Name = "nud_Cycle_Cnt";
            this.nud_Cycle_Cnt.Size = new System.Drawing.Size(89, 30);
            this.nud_Cycle_Cnt.TabIndex = 31;
            this.nud_Cycle_Cnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_Cycle_Cnt.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lb_Cycle_Cnt_Unit
            // 
            this.lb_Cycle_Cnt_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Cycle_Cnt_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_Cycle_Cnt_Unit.Location = new System.Drawing.Point(186, 72);
            this.lb_Cycle_Cnt_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_Cycle_Cnt_Unit.Name = "lb_Cycle_Cnt_Unit";
            this.lb_Cycle_Cnt_Unit.Size = new System.Drawing.Size(45, 24);
            this.lb_Cycle_Cnt_Unit.TabIndex = 2;
            this.lb_Cycle_Cnt_Unit.Text = "(회)";
            this.lb_Cycle_Cnt_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Cycle_Cnt_Unit.Visible = false;
            // 
            // chb_Logging_Time_Temp
            // 
            this.chb_Logging_Time_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Logging_Time_Temp.Enabled = false;
            this.chb_Logging_Time_Temp.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Logging_Time_Temp.Location = new System.Drawing.Point(5, 49);
            this.chb_Logging_Time_Temp.Margin = new System.Windows.Forms.Padding(5, 1, 1, 1);
            this.chb_Logging_Time_Temp.Name = "chb_Logging_Time_Temp";
            this.chb_Logging_Time_Temp.Size = new System.Drawing.Size(89, 22);
            this.chb_Logging_Time_Temp.TabIndex = 2;
            this.chb_Logging_Time_Temp.Text = "온도 변위 :";
            this.chb_Logging_Time_Temp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Logging_Time_Temp.UseVisualStyleBackColor = true;
            // 
            // nud_Logging_Time_Temp
            // 
            this.nud_Logging_Time_Temp.DecimalPlaces = 1;
            this.nud_Logging_Time_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Logging_Time_Temp.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Logging_Time_Temp.Location = new System.Drawing.Point(96, 49);
            this.nud_Logging_Time_Temp.Margin = new System.Windows.Forms.Padding(1);
            this.nud_Logging_Time_Temp.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Logging_Time_Temp.Name = "nud_Logging_Time_Temp";
            this.nud_Logging_Time_Temp.Size = new System.Drawing.Size(89, 30);
            this.nud_Logging_Time_Temp.TabIndex = 32;
            this.nud_Logging_Time_Temp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_Logging_Time_Temp_Unit
            // 
            this.lb_Logging_Time_Temp_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Logging_Time_Temp_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_Logging_Time_Temp_Unit.Location = new System.Drawing.Point(186, 48);
            this.lb_Logging_Time_Temp_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_Logging_Time_Temp_Unit.Name = "lb_Logging_Time_Temp_Unit";
            this.lb_Logging_Time_Temp_Unit.Size = new System.Drawing.Size(45, 24);
            this.lb_Logging_Time_Temp_Unit.TabIndex = 32;
            this.lb_Logging_Time_Temp_Unit.Text = "(℃)";
            this.lb_Logging_Time_Temp_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chb_Logging_Time_Volt
            // 
            this.chb_Logging_Time_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Logging_Time_Volt.Enabled = false;
            this.chb_Logging_Time_Volt.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Logging_Time_Volt.Location = new System.Drawing.Point(5, 25);
            this.chb_Logging_Time_Volt.Margin = new System.Windows.Forms.Padding(5, 1, 1, 1);
            this.chb_Logging_Time_Volt.Name = "chb_Logging_Time_Volt";
            this.chb_Logging_Time_Volt.Size = new System.Drawing.Size(89, 22);
            this.chb_Logging_Time_Volt.TabIndex = 1;
            this.chb_Logging_Time_Volt.Text = "전압 변위 :";
            this.chb_Logging_Time_Volt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Logging_Time_Volt.UseVisualStyleBackColor = true;
            // 
            // nud_Logging_Time_Volt
            // 
            this.nud_Logging_Time_Volt.DecimalPlaces = 3;
            this.nud_Logging_Time_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Logging_Time_Volt.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Logging_Time_Volt.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nud_Logging_Time_Volt.Location = new System.Drawing.Point(96, 25);
            this.nud_Logging_Time_Volt.Margin = new System.Windows.Forms.Padding(1);
            this.nud_Logging_Time_Volt.Name = "nud_Logging_Time_Volt";
            this.nud_Logging_Time_Volt.Size = new System.Drawing.Size(89, 30);
            this.nud_Logging_Time_Volt.TabIndex = 31;
            this.nud_Logging_Time_Volt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_Logging_Time_Volt_Unit
            // 
            this.lb_Logging_Time_Volt_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Logging_Time_Volt_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_Logging_Time_Volt_Unit.Location = new System.Drawing.Point(186, 24);
            this.lb_Logging_Time_Volt_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_Logging_Time_Volt_Unit.Name = "lb_Logging_Time_Volt_Unit";
            this.lb_Logging_Time_Volt_Unit.Size = new System.Drawing.Size(45, 24);
            this.lb_Logging_Time_Volt_Unit.TabIndex = 3;
            this.lb_Logging_Time_Volt_Unit.Text = "(㎷)";
            this.lb_Logging_Time_Volt_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chb_Logging_Time_Curr
            // 
            this.chb_Logging_Time_Curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Logging_Time_Curr.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Logging_Time_Curr.Location = new System.Drawing.Point(5, 97);
            this.chb_Logging_Time_Curr.Margin = new System.Windows.Forms.Padding(5, 1, 1, 1);
            this.chb_Logging_Time_Curr.Name = "chb_Logging_Time_Curr";
            this.chb_Logging_Time_Curr.Size = new System.Drawing.Size(89, 22);
            this.chb_Logging_Time_Curr.TabIndex = 0;
            this.chb_Logging_Time_Curr.Text = "전류 변위 :";
            this.chb_Logging_Time_Curr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Logging_Time_Curr.UseVisualStyleBackColor = true;
            // 
            // nud_Logging_Time_Curr
            // 
            this.nud_Logging_Time_Curr.DecimalPlaces = 1;
            this.nud_Logging_Time_Curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Logging_Time_Curr.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Logging_Time_Curr.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nud_Logging_Time_Curr.Location = new System.Drawing.Point(96, 97);
            this.nud_Logging_Time_Curr.Margin = new System.Windows.Forms.Padding(1);
            this.nud_Logging_Time_Curr.Name = "nud_Logging_Time_Curr";
            this.nud_Logging_Time_Curr.Size = new System.Drawing.Size(89, 30);
            this.nud_Logging_Time_Curr.TabIndex = 31;
            this.nud_Logging_Time_Curr.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_Logging_Time_Curr_Unit
            // 
            this.lb_Logging_Time_Curr_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Logging_Time_Curr_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_Logging_Time_Curr_Unit.Location = new System.Drawing.Point(186, 96);
            this.lb_Logging_Time_Curr_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_Logging_Time_Curr_Unit.Name = "lb_Logging_Time_Curr_Unit";
            this.lb_Logging_Time_Curr_Unit.Size = new System.Drawing.Size(45, 24);
            this.lb_Logging_Time_Curr_Unit.TabIndex = 4;
            this.lb_Logging_Time_Curr_Unit.Text = "(㎃)";
            this.lb_Logging_Time_Curr_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grb_Recipe_Step_Mode
            // 
            this.grb_Recipe_Step_Mode.Controls.Add(this.cb_Step_Type);
            this.grb_Recipe_Step_Mode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step_Mode.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Step_Mode.Location = new System.Drawing.Point(10, 10);
            this.grb_Recipe_Step_Mode.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Mode.Name = "grb_Recipe_Step_Mode";
            this.grb_Recipe_Step_Mode.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Mode.Size = new System.Drawing.Size(652, 55);
            this.grb_Recipe_Step_Mode.TabIndex = 0;
            this.grb_Recipe_Step_Mode.TabStop = false;
            this.grb_Recipe_Step_Mode.Text = "3.1 Step Type";
            // 
            // cb_Step_Type
            // 
            this.cb_Step_Type.BackColor = System.Drawing.Color.White;
            this.cb_Step_Type.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Step_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_Step_Type.Enabled = false;
            this.cb_Step_Type.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_Step_Type.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_Step_Type.FormattingEnabled = true;
            this.cb_Step_Type.ItemHeight = 24;
            this.cb_Step_Type.Items.AddRange(new object[] {
            "CYCLE START",
            "CHARGE",
            "DISCHARGE",
            "PATTERN",
            "OCV",
            "REST",
            "ACIA",
            "INSULATION TEST",
            "CYCLE END"});
            this.cb_Step_Type.Location = new System.Drawing.Point(5, 25);
            this.cb_Step_Type.Margin = new System.Windows.Forms.Padding(300, 0, 0, 100);
            this.cb_Step_Type.Name = "cb_Step_Type";
            this.cb_Step_Type.Size = new System.Drawing.Size(642, 32);
            this.cb_Step_Type.TabIndex = 0;
            this.cb_Step_Type.SelectedIndexChanged += new System.EventHandler(this.cb_Step_Type_SelectedIndexChanged);
            // 
            // grb_Recipe_Step_Set
            // 
            this.grb_Recipe_Step_Set.Controls.Add(this.tlp_Recipe_Step_Set_Pattern);
            this.grb_Recipe_Step_Set.Controls.Add(this.tlp_Recipe_Step_Set_Mode);
            this.grb_Recipe_Step_Set.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step_Set.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Step_Set.Location = new System.Drawing.Point(10, 75);
            this.grb_Recipe_Step_Set.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Set.Name = "grb_Recipe_Step_Set";
            this.grb_Recipe_Step_Set.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Set.Size = new System.Drawing.Size(652, 290);
            this.grb_Recipe_Step_Set.TabIndex = 4;
            this.grb_Recipe_Step_Set.TabStop = false;
            this.grb_Recipe_Step_Set.Text = "3.2 동작조건";
            // 
            // tlp_Recipe_Step_Set_Pattern
            // 
            this.tlp_Recipe_Step_Set_Pattern.ColumnCount = 3;
            this.tlp_Recipe_Step_Set_Pattern.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlp_Recipe_Step_Set_Pattern.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_Pattern.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlp_Recipe_Step_Set_Pattern.Controls.Add(this.bt_Pattern_Load, 2, 0);
            this.tlp_Recipe_Step_Set_Pattern.Controls.Add(this.lb_Work_Pattern, 1, 0);
            this.tlp_Recipe_Step_Set_Pattern.Controls.Add(this.lb_T_Work_Pattern, 0, 0);
            this.tlp_Recipe_Step_Set_Pattern.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_Pattern.Location = new System.Drawing.Point(5, 251);
            this.tlp_Recipe_Step_Set_Pattern.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_Pattern.Name = "tlp_Recipe_Step_Set_Pattern";
            this.tlp_Recipe_Step_Set_Pattern.RowCount = 1;
            this.tlp_Recipe_Step_Set_Pattern.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_Pattern.Size = new System.Drawing.Size(642, 34);
            this.tlp_Recipe_Step_Set_Pattern.TabIndex = 1;
            // 
            // bt_Pattern_Load
            // 
            this.bt_Pattern_Load.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Pattern_Load.Location = new System.Drawing.Point(607, 3);
            this.bt_Pattern_Load.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.bt_Pattern_Load.Name = "bt_Pattern_Load";
            this.bt_Pattern_Load.Size = new System.Drawing.Size(30, 28);
            this.bt_Pattern_Load.TabIndex = 8;
            this.bt_Pattern_Load.Text = "...";
            this.bt_Pattern_Load.UseVisualStyleBackColor = true;
            this.bt_Pattern_Load.Click += new System.EventHandler(this.bt_Pattern_Load_Click);
            // 
            // lb_Work_Pattern
            // 
            this.lb_Work_Pattern.BackColor = System.Drawing.Color.Gainsboro;
            this.lb_Work_Pattern.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_Work_Pattern.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Work_Pattern.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Work_Pattern.ForeColor = System.Drawing.Color.DimGray;
            this.lb_Work_Pattern.Location = new System.Drawing.Point(95, 3);
            this.lb_Work_Pattern.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.lb_Work_Pattern.Name = "lb_Work_Pattern";
            this.lb_Work_Pattern.Size = new System.Drawing.Size(502, 28);
            this.lb_Work_Pattern.TabIndex = 10;
            this.lb_Work_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_T_Work_Pattern
            // 
            this.lb_T_Work_Pattern.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Work_Pattern.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_Pattern.Enabled = false;
            this.lb_T_Work_Pattern.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_Pattern.Location = new System.Drawing.Point(13, 3);
            this.lb_T_Work_Pattern.Margin = new System.Windows.Forms.Padding(13, 3, 3, 3);
            this.lb_T_Work_Pattern.Name = "lb_T_Work_Pattern";
            this.lb_T_Work_Pattern.Size = new System.Drawing.Size(74, 28);
            this.lb_T_Work_Pattern.TabIndex = 21;
            this.lb_T_Work_Pattern.Text = "Pattern :";
            this.lb_T_Work_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tlp_Recipe_Step_Set_Mode
            // 
            this.tlp_Recipe_Step_Set_Mode.ColumnCount = 2;
            this.tlp_Recipe_Step_Set_Mode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Recipe_Step_Set_Mode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Recipe_Step_Set_Mode.Controls.Add(this.grb_Recipe_Step_Set_Charger, 0, 0);
            this.tlp_Recipe_Step_Set_Mode.Controls.Add(this.grb_Recipe_Step_Set_ACIA, 1, 0);
            this.tlp_Recipe_Step_Set_Mode.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_Recipe_Step_Set_Mode.Location = new System.Drawing.Point(5, 25);
            this.tlp_Recipe_Step_Set_Mode.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_Mode.Name = "tlp_Recipe_Step_Set_Mode";
            this.tlp_Recipe_Step_Set_Mode.RowCount = 1;
            this.tlp_Recipe_Step_Set_Mode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_Mode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Recipe_Step_Set_Mode.Size = new System.Drawing.Size(642, 226);
            this.tlp_Recipe_Step_Set_Mode.TabIndex = 0;
            // 
            // grb_Recipe_Step_Set_Charger
            // 
            this.grb_Recipe_Step_Set_Charger.Controls.Add(this.tlp_Recipe_Step_Set_Charger);
            this.grb_Recipe_Step_Set_Charger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step_Set_Charger.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Step_Set_Charger.Location = new System.Drawing.Point(5, 5);
            this.grb_Recipe_Step_Set_Charger.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Set_Charger.Name = "grb_Recipe_Step_Set_Charger";
            this.grb_Recipe_Step_Set_Charger.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Set_Charger.Size = new System.Drawing.Size(311, 216);
            this.grb_Recipe_Step_Set_Charger.TabIndex = 0;
            this.grb_Recipe_Step_Set_Charger.TabStop = false;
            this.grb_Recipe_Step_Set_Charger.Text = " Cycler ";
            // 
            // tlp_Recipe_Step_Set_Charger
            // 
            this.tlp_Recipe_Step_Set_Charger.ColumnCount = 2;
            this.tlp_Recipe_Step_Set_Charger.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlp_Recipe_Step_Set_Charger.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.tlp_Work_Layout_CC, 1, 4);
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.tlp_Work_Layout_CV, 1, 1);
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.tlp_Work_Layout_CR, 1, 3);
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.lb_T_Work_CR, 0, 3);
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.tlp_Work_Layout_CP, 1, 2);
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.lb_T_Work_CP, 0, 2);
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.lb_T_Work_CC, 0, 4);
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.lb_T_Work_CV, 0, 1);
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.lb_T_Work_Mode, 0, 0);
            this.tlp_Recipe_Step_Set_Charger.Controls.Add(this.cb_Step_Mode, 1, 0);
            this.tlp_Recipe_Step_Set_Charger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_Charger.Location = new System.Drawing.Point(5, 25);
            this.tlp_Recipe_Step_Set_Charger.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_Charger.Name = "tlp_Recipe_Step_Set_Charger";
            this.tlp_Recipe_Step_Set_Charger.RowCount = 5;
            this.tlp_Recipe_Step_Set_Charger.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Set_Charger.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Set_Charger.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Set_Charger.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Set_Charger.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Recipe_Step_Set_Charger.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Recipe_Step_Set_Charger.Size = new System.Drawing.Size(301, 186);
            this.tlp_Recipe_Step_Set_Charger.TabIndex = 0;
            // 
            // tlp_Work_Layout_CC
            // 
            this.tlp_Work_Layout_CC.ColumnCount = 3;
            this.tlp_Work_Layout_CC.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_Layout_CC.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlp_Work_Layout_CC.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlp_Work_Layout_CC.Controls.Add(this.chb_Source_Current_BMS, 2, 0);
            this.tlp_Work_Layout_CC.Controls.Add(this.nud_Work_CC, 0, 0);
            this.tlp_Work_Layout_CC.Controls.Add(this.lb_T_Work_CC_Unit, 1, 0);
            this.tlp_Work_Layout_CC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Work_Layout_CC.Location = new System.Drawing.Point(80, 148);
            this.tlp_Work_Layout_CC.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Work_Layout_CC.Name = "tlp_Work_Layout_CC";
            this.tlp_Work_Layout_CC.RowCount = 1;
            this.tlp_Work_Layout_CC.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_Layout_CC.Size = new System.Drawing.Size(221, 38);
            this.tlp_Work_Layout_CC.TabIndex = 27;
            // 
            // chb_Source_Current_BMS
            // 
            this.chb_Source_Current_BMS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Source_Current_BMS.Enabled = false;
            this.chb_Source_Current_BMS.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Source_Current_BMS.Location = new System.Drawing.Point(151, 4);
            this.chb_Source_Current_BMS.Margin = new System.Windows.Forms.Padding(10, 4, 4, 4);
            this.chb_Source_Current_BMS.Name = "chb_Source_Current_BMS";
            this.chb_Source_Current_BMS.Size = new System.Drawing.Size(66, 30);
            this.chb_Source_Current_BMS.TabIndex = 7;
            this.chb_Source_Current_BMS.Text = "BMS C";
            this.chb_Source_Current_BMS.UseVisualStyleBackColor = true;
            this.chb_Source_Current_BMS.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // nud_Work_CC
            // 
            this.nud_Work_CC.BackColor = System.Drawing.Color.White;
            this.nud_Work_CC.DecimalPlaces = 3;
            this.nud_Work_CC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Work_CC.Enabled = false;
            this.nud_Work_CC.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.nud_Work_CC.Location = new System.Drawing.Point(4, 4);
            this.nud_Work_CC.Margin = new System.Windows.Forms.Padding(4);
            this.nud_Work_CC.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Work_CC.Name = "nud_Work_CC";
            this.nud_Work_CC.Size = new System.Drawing.Size(98, 34);
            this.nud_Work_CC.TabIndex = 24;
            this.nud_Work_CC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Work_CC_Unit
            // 
            this.lb_T_Work_CC_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_CC_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_CC_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Work_CC_Unit.Location = new System.Drawing.Point(106, 0);
            this.lb_T_Work_CC_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Work_CC_Unit.Name = "lb_T_Work_CC_Unit";
            this.lb_T_Work_CC_Unit.Size = new System.Drawing.Size(35, 38);
            this.lb_T_Work_CC_Unit.TabIndex = 22;
            this.lb_T_Work_CC_Unit.Text = "(A)";
            this.lb_T_Work_CC_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlp_Work_Layout_CV
            // 
            this.tlp_Work_Layout_CV.ColumnCount = 3;
            this.tlp_Work_Layout_CV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_Layout_CV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlp_Work_Layout_CV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlp_Work_Layout_CV.Controls.Add(this.tableLayoutPanel3, 2, 0);
            this.tlp_Work_Layout_CV.Controls.Add(this.nud_Work_CV, 0, 0);
            this.tlp_Work_Layout_CV.Controls.Add(this.lb_T_Work_CV_Unit, 1, 0);
            this.tlp_Work_Layout_CV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Work_Layout_CV.Location = new System.Drawing.Point(80, 37);
            this.tlp_Work_Layout_CV.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Work_Layout_CV.Name = "tlp_Work_Layout_CV";
            this.tlp_Work_Layout_CV.RowCount = 1;
            this.tlp_Work_Layout_CV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_Layout_CV.Size = new System.Drawing.Size(221, 37);
            this.tlp_Work_Layout_CV.TabIndex = 4;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Controls.Add(this.chb_Source_Volt_BMS, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.chb_Source_Volt_AUX, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(141, 0);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(80, 37);
            this.tableLayoutPanel3.TabIndex = 6;
            // 
            // chb_Source_Volt_BMS
            // 
            this.chb_Source_Volt_BMS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Source_Volt_BMS.Enabled = false;
            this.chb_Source_Volt_BMS.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Source_Volt_BMS.Location = new System.Drawing.Point(10, 1);
            this.chb_Source_Volt_BMS.Margin = new System.Windows.Forms.Padding(10, 1, 0, 0);
            this.chb_Source_Volt_BMS.Name = "chb_Source_Volt_BMS";
            this.chb_Source_Volt_BMS.Size = new System.Drawing.Size(70, 17);
            this.chb_Source_Volt_BMS.TabIndex = 4;
            this.chb_Source_Volt_BMS.Text = "BMS V";
            this.chb_Source_Volt_BMS.UseVisualStyleBackColor = true;
            this.chb_Source_Volt_BMS.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chb_Source_Volt_AUX
            // 
            this.chb_Source_Volt_AUX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Source_Volt_AUX.Enabled = false;
            this.chb_Source_Volt_AUX.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Source_Volt_AUX.Location = new System.Drawing.Point(10, 19);
            this.chb_Source_Volt_AUX.Margin = new System.Windows.Forms.Padding(10, 1, 0, 0);
            this.chb_Source_Volt_AUX.Name = "chb_Source_Volt_AUX";
            this.chb_Source_Volt_AUX.Size = new System.Drawing.Size(70, 18);
            this.chb_Source_Volt_AUX.TabIndex = 5;
            this.chb_Source_Volt_AUX.Text = "AUX V";
            this.chb_Source_Volt_AUX.UseVisualStyleBackColor = true;
            this.chb_Source_Volt_AUX.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // nud_Work_CV
            // 
            this.nud_Work_CV.BackColor = System.Drawing.Color.White;
            this.nud_Work_CV.DecimalPlaces = 3;
            this.nud_Work_CV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Work_CV.Enabled = false;
            this.nud_Work_CV.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.nud_Work_CV.Location = new System.Drawing.Point(4, 4);
            this.nud_Work_CV.Margin = new System.Windows.Forms.Padding(4);
            this.nud_Work_CV.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Work_CV.Name = "nud_Work_CV";
            this.nud_Work_CV.Size = new System.Drawing.Size(98, 34);
            this.nud_Work_CV.TabIndex = 23;
            this.nud_Work_CV.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Work_CV_Unit
            // 
            this.lb_T_Work_CV_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_CV_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_CV_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Work_CV_Unit.Location = new System.Drawing.Point(106, 0);
            this.lb_T_Work_CV_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Work_CV_Unit.Name = "lb_T_Work_CV_Unit";
            this.lb_T_Work_CV_Unit.Size = new System.Drawing.Size(35, 37);
            this.lb_T_Work_CV_Unit.TabIndex = 22;
            this.lb_T_Work_CV_Unit.Text = "(V)";
            this.lb_T_Work_CV_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlp_Work_Layout_CR
            // 
            this.tlp_Work_Layout_CR.ColumnCount = 3;
            this.tlp_Work_Layout_CR.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_Layout_CR.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlp_Work_Layout_CR.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlp_Work_Layout_CR.Controls.Add(this.nud_Work_CR, 0, 0);
            this.tlp_Work_Layout_CR.Controls.Add(this.lb_T_Work_CR_Unit, 1, 0);
            this.tlp_Work_Layout_CR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Work_Layout_CR.Location = new System.Drawing.Point(80, 111);
            this.tlp_Work_Layout_CR.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Work_Layout_CR.Name = "tlp_Work_Layout_CR";
            this.tlp_Work_Layout_CR.RowCount = 1;
            this.tlp_Work_Layout_CR.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_Layout_CR.Size = new System.Drawing.Size(221, 37);
            this.tlp_Work_Layout_CR.TabIndex = 26;
            // 
            // nud_Work_CR
            // 
            this.nud_Work_CR.BackColor = System.Drawing.Color.White;
            this.nud_Work_CR.DecimalPlaces = 3;
            this.nud_Work_CR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Work_CR.Enabled = false;
            this.nud_Work_CR.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.nud_Work_CR.Location = new System.Drawing.Point(4, 4);
            this.nud_Work_CR.Margin = new System.Windows.Forms.Padding(4);
            this.nud_Work_CR.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Work_CR.Name = "nud_Work_CR";
            this.nud_Work_CR.Size = new System.Drawing.Size(98, 34);
            this.nud_Work_CR.TabIndex = 24;
            this.nud_Work_CR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Work_CR_Unit
            // 
            this.lb_T_Work_CR_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_CR_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_CR_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Work_CR_Unit.Location = new System.Drawing.Point(106, 0);
            this.lb_T_Work_CR_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Work_CR_Unit.Name = "lb_T_Work_CR_Unit";
            this.lb_T_Work_CR_Unit.Size = new System.Drawing.Size(35, 37);
            this.lb_T_Work_CR_Unit.TabIndex = 22;
            this.lb_T_Work_CR_Unit.Text = "(Ω)";
            this.lb_T_Work_CR_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Work_CR
            // 
            this.lb_T_Work_CR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Work_CR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_CR.Enabled = false;
            this.lb_T_Work_CR.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_CR.Location = new System.Drawing.Point(3, 114);
            this.lb_T_Work_CR.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Work_CR.Name = "lb_T_Work_CR";
            this.lb_T_Work_CR.Size = new System.Drawing.Size(74, 31);
            this.lb_T_Work_CR.TabIndex = 22;
            this.lb_T_Work_CR.Text = "CR :";
            this.lb_T_Work_CR.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tlp_Work_Layout_CP
            // 
            this.tlp_Work_Layout_CP.ColumnCount = 3;
            this.tlp_Work_Layout_CP.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_Layout_CP.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlp_Work_Layout_CP.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlp_Work_Layout_CP.Controls.Add(this.chb_Source_Power_BMS, 2, 0);
            this.tlp_Work_Layout_CP.Controls.Add(this.nud_Work_CP, 0, 0);
            this.tlp_Work_Layout_CP.Controls.Add(this.lb_T_Work_CP_Unit, 1, 0);
            this.tlp_Work_Layout_CP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Work_Layout_CP.Location = new System.Drawing.Point(80, 74);
            this.tlp_Work_Layout_CP.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Work_Layout_CP.Name = "tlp_Work_Layout_CP";
            this.tlp_Work_Layout_CP.RowCount = 1;
            this.tlp_Work_Layout_CP.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_Layout_CP.Size = new System.Drawing.Size(221, 37);
            this.tlp_Work_Layout_CP.TabIndex = 25;
            // 
            // chb_Source_Power_BMS
            // 
            this.chb_Source_Power_BMS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Source_Power_BMS.Enabled = false;
            this.chb_Source_Power_BMS.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Source_Power_BMS.Location = new System.Drawing.Point(151, 4);
            this.chb_Source_Power_BMS.Margin = new System.Windows.Forms.Padding(10, 4, 4, 4);
            this.chb_Source_Power_BMS.Name = "chb_Source_Power_BMS";
            this.chb_Source_Power_BMS.Size = new System.Drawing.Size(66, 29);
            this.chb_Source_Power_BMS.TabIndex = 6;
            this.chb_Source_Power_BMS.Text = "BMS P";
            this.chb_Source_Power_BMS.UseVisualStyleBackColor = true;
            this.chb_Source_Power_BMS.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // nud_Work_CP
            // 
            this.nud_Work_CP.BackColor = System.Drawing.Color.White;
            this.nud_Work_CP.DecimalPlaces = 3;
            this.nud_Work_CP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Work_CP.Enabled = false;
            this.nud_Work_CP.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.nud_Work_CP.Location = new System.Drawing.Point(4, 4);
            this.nud_Work_CP.Margin = new System.Windows.Forms.Padding(4);
            this.nud_Work_CP.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nud_Work_CP.Name = "nud_Work_CP";
            this.nud_Work_CP.Size = new System.Drawing.Size(98, 34);
            this.nud_Work_CP.TabIndex = 24;
            this.nud_Work_CP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Work_CP_Unit
            // 
            this.lb_T_Work_CP_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_CP_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_CP_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Work_CP_Unit.Location = new System.Drawing.Point(106, 0);
            this.lb_T_Work_CP_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Work_CP_Unit.Name = "lb_T_Work_CP_Unit";
            this.lb_T_Work_CP_Unit.Size = new System.Drawing.Size(35, 37);
            this.lb_T_Work_CP_Unit.TabIndex = 22;
            this.lb_T_Work_CP_Unit.Text = "(W)";
            this.lb_T_Work_CP_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Work_CP
            // 
            this.lb_T_Work_CP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Work_CP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_CP.Enabled = false;
            this.lb_T_Work_CP.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_CP.Location = new System.Drawing.Point(3, 77);
            this.lb_T_Work_CP.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Work_CP.Name = "lb_T_Work_CP";
            this.lb_T_Work_CP.Size = new System.Drawing.Size(74, 31);
            this.lb_T_Work_CP.TabIndex = 22;
            this.lb_T_Work_CP.Text = "CP :";
            this.lb_T_Work_CP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_Work_CC
            // 
            this.lb_T_Work_CC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Work_CC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_CC.Enabled = false;
            this.lb_T_Work_CC.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_CC.Location = new System.Drawing.Point(3, 151);
            this.lb_T_Work_CC.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Work_CC.Name = "lb_T_Work_CC";
            this.lb_T_Work_CC.Size = new System.Drawing.Size(74, 32);
            this.lb_T_Work_CC.TabIndex = 21;
            this.lb_T_Work_CC.Text = "CC :";
            this.lb_T_Work_CC.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_Work_CV
            // 
            this.lb_T_Work_CV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Work_CV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_CV.Enabled = false;
            this.lb_T_Work_CV.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_CV.Location = new System.Drawing.Point(3, 40);
            this.lb_T_Work_CV.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Work_CV.Name = "lb_T_Work_CV";
            this.lb_T_Work_CV.Size = new System.Drawing.Size(74, 31);
            this.lb_T_Work_CV.TabIndex = 21;
            this.lb_T_Work_CV.Text = "CV :";
            this.lb_T_Work_CV.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_Work_Mode
            // 
            this.lb_T_Work_Mode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Work_Mode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Work_Mode.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Work_Mode.Location = new System.Drawing.Point(3, 3);
            this.lb_T_Work_Mode.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Work_Mode.Name = "lb_T_Work_Mode";
            this.lb_T_Work_Mode.Size = new System.Drawing.Size(74, 31);
            this.lb_T_Work_Mode.TabIndex = 20;
            this.lb_T_Work_Mode.Text = "Mode :";
            this.lb_T_Work_Mode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cb_Step_Mode
            // 
            this.cb_Step_Mode.BackColor = System.Drawing.Color.White;
            this.cb_Step_Mode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Step_Mode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_Step_Mode.Enabled = false;
            this.cb_Step_Mode.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_Step_Mode.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_Step_Mode.FormattingEnabled = true;
            this.cb_Step_Mode.ItemHeight = 28;
            this.cb_Step_Mode.Items.AddRange(new object[] {
            "CC/CV",
            "CC",
            "CP",
            "CR",
            "CV",
            "CP/CV"});
            this.cb_Step_Mode.Location = new System.Drawing.Point(85, 3);
            this.cb_Step_Mode.Margin = new System.Windows.Forms.Padding(5, 3, 5, 0);
            this.cb_Step_Mode.Name = "cb_Step_Mode";
            this.cb_Step_Mode.Size = new System.Drawing.Size(211, 36);
            this.cb_Step_Mode.TabIndex = 24;
            this.cb_Step_Mode.SelectedIndexChanged += new System.EventHandler(this.cb_Step_Mode_SelectedIndexChanged);
            // 
            // grb_Recipe_Step_Set_ACIA
            // 
            this.grb_Recipe_Step_Set_ACIA.Controls.Add(this.tlp_ACIA_Base);
            this.grb_Recipe_Step_Set_ACIA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step_Set_ACIA.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Step_Set_ACIA.Location = new System.Drawing.Point(326, 5);
            this.grb_Recipe_Step_Set_ACIA.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Set_ACIA.Name = "grb_Recipe_Step_Set_ACIA";
            this.grb_Recipe_Step_Set_ACIA.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Set_ACIA.Size = new System.Drawing.Size(311, 216);
            this.grb_Recipe_Step_Set_ACIA.TabIndex = 1;
            this.grb_Recipe_Step_Set_ACIA.TabStop = false;
            this.grb_Recipe_Step_Set_ACIA.Text = " ACIA ";
            // 
            // tlp_ACIA_Base
            // 
            this.tlp_ACIA_Base.ColumnCount = 1;
            this.tlp_ACIA_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_ACIA_Base.Controls.Add(this.tlp_Recipe_ACIA_Type, 0, 0);
            this.tlp_ACIA_Base.Controls.Add(this.pn_ACIA_Set_Base, 0, 1);
            this.tlp_ACIA_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_ACIA_Base.Location = new System.Drawing.Point(5, 25);
            this.tlp_ACIA_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_ACIA_Base.Name = "tlp_ACIA_Base";
            this.tlp_ACIA_Base.RowCount = 2;
            this.tlp_ACIA_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tlp_ACIA_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_ACIA_Base.Size = new System.Drawing.Size(301, 186);
            this.tlp_ACIA_Base.TabIndex = 0;
            // 
            // tlp_Recipe_ACIA_Type
            // 
            this.tlp_Recipe_ACIA_Type.ColumnCount = 3;
            this.tlp_Recipe_ACIA_Type.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Recipe_ACIA_Type.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Recipe_ACIA_Type.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Recipe_ACIA_Type.Controls.Add(this.rdb_MxZ, 2, 0);
            this.tlp_Recipe_ACIA_Type.Controls.Add(this.rdb_MBT, 1, 0);
            this.tlp_Recipe_ACIA_Type.Controls.Add(this.chb_ACIA_Use, 0, 0);
            this.tlp_Recipe_ACIA_Type.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_ACIA_Type.Location = new System.Drawing.Point(3, 3);
            this.tlp_Recipe_ACIA_Type.Name = "tlp_Recipe_ACIA_Type";
            this.tlp_Recipe_ACIA_Type.RowCount = 1;
            this.tlp_Recipe_ACIA_Type.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_ACIA_Type.Size = new System.Drawing.Size(295, 19);
            this.tlp_Recipe_ACIA_Type.TabIndex = 0;
            // 
            // rdb_MxZ
            // 
            this.rdb_MxZ.AutoSize = true;
            this.rdb_MxZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rdb_MxZ.Location = new System.Drawing.Point(206, 0);
            this.rdb_MxZ.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.rdb_MxZ.Name = "rdb_MxZ";
            this.rdb_MxZ.Size = new System.Drawing.Size(89, 19);
            this.rdb_MxZ.TabIndex = 28;
            this.rdb_MxZ.Text = "MxZ";
            this.rdb_MxZ.UseVisualStyleBackColor = true;
            this.rdb_MxZ.CheckedChanged += new System.EventHandler(this.rdb_MxZ_CheckedChanged);
            // 
            // rdb_MBT
            // 
            this.rdb_MBT.AutoSize = true;
            this.rdb_MBT.Checked = true;
            this.rdb_MBT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rdb_MBT.Location = new System.Drawing.Point(108, 0);
            this.rdb_MBT.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.rdb_MBT.Name = "rdb_MBT";
            this.rdb_MBT.Size = new System.Drawing.Size(88, 19);
            this.rdb_MBT.TabIndex = 27;
            this.rdb_MBT.TabStop = true;
            this.rdb_MBT.Text = "MBT";
            this.rdb_MBT.UseVisualStyleBackColor = true;
            this.rdb_MBT.CheckedChanged += new System.EventHandler(this.rdb_MBT_CheckedChanged);
            // 
            // chb_ACIA_Use
            // 
            this.chb_ACIA_Use.Checked = true;
            this.chb_ACIA_Use.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_ACIA_Use.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_ACIA_Use.Location = new System.Drawing.Point(10, 0);
            this.chb_ACIA_Use.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.chb_ACIA_Use.Name = "chb_ACIA_Use";
            this.chb_ACIA_Use.Size = new System.Drawing.Size(88, 19);
            this.chb_ACIA_Use.TabIndex = 29;
            this.chb_ACIA_Use.Text = "ACIA Use";
            this.chb_ACIA_Use.UseVisualStyleBackColor = true;
            this.chb_ACIA_Use.CheckedChanged += new System.EventHandler(this.chb_ACIA_Use_CheckedChanged);
            // 
            // pn_ACIA_Set_Base
            // 
            this.pn_ACIA_Set_Base.Controls.Add(this.tlp_Recipe_Step_Set_MxZ);
            this.pn_ACIA_Set_Base.Controls.Add(this.tlp_Recipe_Step_Set_MBT);
            this.pn_ACIA_Set_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pn_ACIA_Set_Base.ForeColor = System.Drawing.Color.White;
            this.pn_ACIA_Set_Base.Location = new System.Drawing.Point(0, 25);
            this.pn_ACIA_Set_Base.Margin = new System.Windows.Forms.Padding(0);
            this.pn_ACIA_Set_Base.Name = "pn_ACIA_Set_Base";
            this.pn_ACIA_Set_Base.Size = new System.Drawing.Size(301, 161);
            this.pn_ACIA_Set_Base.TabIndex = 1;
            // 
            // tlp_Recipe_Step_Set_MxZ
            // 
            this.tlp_Recipe_Step_Set_MxZ.ColumnCount = 3;
            this.tlp_Recipe_Step_Set_MxZ.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlp_Recipe_Step_Set_MxZ.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_MxZ.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Single_Unit, 2, 5);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Range_Unit, 2, 4);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Delay_Unit, 2, 3);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Current_Unit, 2, 1);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.nud_MxZ_Start_Delay, 1, 0);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Start_Delay_Unit, 2, 0);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.cb_MxZ_Single_Freq, 1, 5);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.cb_MxZ_Current, 1, 1);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Single, 0, 5);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Start_Delay, 0, 0);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Current, 0, 1);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.cb_MxZ_Density, 1, 2);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Density, 0, 2);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Delay, 0, 3);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.cb_MxZ_Delay, 1, 3);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.lb_T_MxZ_Range, 0, 4);
            this.tlp_Recipe_Step_Set_MxZ.Controls.Add(this.cb_MxZ_Range_Freq, 1, 4);
            this.tlp_Recipe_Step_Set_MxZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_MxZ.Location = new System.Drawing.Point(0, 0);
            this.tlp_Recipe_Step_Set_MxZ.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_MxZ.Name = "tlp_Recipe_Step_Set_MxZ";
            this.tlp_Recipe_Step_Set_MxZ.RowCount = 6;
            this.tlp_Recipe_Step_Set_MxZ.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66666F));
            this.tlp_Recipe_Step_Set_MxZ.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MxZ.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MxZ.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MxZ.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MxZ.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66666F));
            this.tlp_Recipe_Step_Set_MxZ.Size = new System.Drawing.Size(301, 161);
            this.tlp_Recipe_Step_Set_MxZ.TabIndex = 2;
            this.tlp_Recipe_Step_Set_MxZ.Visible = false;
            // 
            // lb_T_MxZ_Single_Unit
            // 
            this.lb_T_MxZ_Single_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Single_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MxZ_Single_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MxZ_Single_Unit.Location = new System.Drawing.Point(260, 130);
            this.lb_T_MxZ_Single_Unit.Name = "lb_T_MxZ_Single_Unit";
            this.lb_T_MxZ_Single_Unit.Size = new System.Drawing.Size(38, 31);
            this.lb_T_MxZ_Single_Unit.TabIndex = 26;
            this.lb_T_MxZ_Single_Unit.Text = "(㎐)";
            this.lb_T_MxZ_Single_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_MxZ_Range_Unit
            // 
            this.lb_T_MxZ_Range_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Range_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MxZ_Range_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MxZ_Range_Unit.Location = new System.Drawing.Point(260, 104);
            this.lb_T_MxZ_Range_Unit.Name = "lb_T_MxZ_Range_Unit";
            this.lb_T_MxZ_Range_Unit.Size = new System.Drawing.Size(38, 26);
            this.lb_T_MxZ_Range_Unit.TabIndex = 25;
            this.lb_T_MxZ_Range_Unit.Text = "(㎐)";
            this.lb_T_MxZ_Range_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_MxZ_Delay_Unit
            // 
            this.lb_T_MxZ_Delay_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Delay_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MxZ_Delay_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MxZ_Delay_Unit.Location = new System.Drawing.Point(260, 78);
            this.lb_T_MxZ_Delay_Unit.Name = "lb_T_MxZ_Delay_Unit";
            this.lb_T_MxZ_Delay_Unit.Size = new System.Drawing.Size(38, 26);
            this.lb_T_MxZ_Delay_Unit.TabIndex = 25;
            this.lb_T_MxZ_Delay_Unit.Text = "(Sec)";
            this.lb_T_MxZ_Delay_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_MxZ_Current_Unit
            // 
            this.lb_T_MxZ_Current_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Current_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MxZ_Current_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MxZ_Current_Unit.Location = new System.Drawing.Point(260, 26);
            this.lb_T_MxZ_Current_Unit.Name = "lb_T_MxZ_Current_Unit";
            this.lb_T_MxZ_Current_Unit.Size = new System.Drawing.Size(38, 26);
            this.lb_T_MxZ_Current_Unit.TabIndex = 24;
            this.lb_T_MxZ_Current_Unit.Text = "(A)";
            this.lb_T_MxZ_Current_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_MxZ_Start_Delay
            // 
            this.nud_MxZ_Start_Delay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_MxZ_Start_Delay.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_MxZ_Start_Delay.Location = new System.Drawing.Point(91, 1);
            this.nud_MxZ_Start_Delay.Margin = new System.Windows.Forms.Padding(1);
            this.nud_MxZ_Start_Delay.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_MxZ_Start_Delay.Name = "nud_MxZ_Start_Delay";
            this.nud_MxZ_Start_Delay.Size = new System.Drawing.Size(165, 30);
            this.nud_MxZ_Start_Delay.TabIndex = 30;
            this.nud_MxZ_Start_Delay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_MxZ_Start_Delay_Unit
            // 
            this.lb_T_MxZ_Start_Delay_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Start_Delay_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MxZ_Start_Delay_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MxZ_Start_Delay_Unit.Location = new System.Drawing.Point(260, 0);
            this.lb_T_MxZ_Start_Delay_Unit.Name = "lb_T_MxZ_Start_Delay_Unit";
            this.lb_T_MxZ_Start_Delay_Unit.Size = new System.Drawing.Size(38, 26);
            this.lb_T_MxZ_Start_Delay_Unit.TabIndex = 23;
            this.lb_T_MxZ_Start_Delay_Unit.Text = "(Sec)";
            this.lb_T_MxZ_Start_Delay_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cb_MxZ_Single_Freq
            // 
            this.cb_MxZ_Single_Freq.BackColor = System.Drawing.Color.White;
            this.cb_MxZ_Single_Freq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_MxZ_Single_Freq.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_MxZ_Single_Freq.Enabled = false;
            this.cb_MxZ_Single_Freq.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_MxZ_Single_Freq.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_MxZ_Single_Freq.FormattingEnabled = true;
            this.cb_MxZ_Single_Freq.Items.AddRange(new object[] {
            "4000",
            "3162.28",
            "2154.43",
            "1467.8",
            "1000",
            "681.292",
            "464.159",
            "316.228",
            "215.443",
            "146.78",
            "100",
            "68.1292",
            "46.4159",
            "31.6228",
            "21.5443",
            "14.678",
            "9",
            "10",
            "6.81292",
            "4.64159",
            "3.16228",
            "2.15443",
            "1.4678",
            "1",
            "0.681292",
            "0.464159",
            "0.316228",
            "0.215443",
            "0.14678",
            "0.1"});
            this.cb_MxZ_Single_Freq.Location = new System.Drawing.Point(91, 131);
            this.cb_MxZ_Single_Freq.Margin = new System.Windows.Forms.Padding(1);
            this.cb_MxZ_Single_Freq.Name = "cb_MxZ_Single_Freq";
            this.cb_MxZ_Single_Freq.Size = new System.Drawing.Size(165, 29);
            this.cb_MxZ_Single_Freq.TabIndex = 26;
            // 
            // cb_MxZ_Current
            // 
            this.cb_MxZ_Current.BackColor = System.Drawing.Color.White;
            this.cb_MxZ_Current.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_MxZ_Current.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_MxZ_Current.Enabled = false;
            this.cb_MxZ_Current.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_MxZ_Current.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_MxZ_Current.FormattingEnabled = true;
            this.cb_MxZ_Current.Items.AddRange(new object[] {
            "2",
            "0.4",
            "0.2"});
            this.cb_MxZ_Current.Location = new System.Drawing.Point(91, 27);
            this.cb_MxZ_Current.Margin = new System.Windows.Forms.Padding(1);
            this.cb_MxZ_Current.Name = "cb_MxZ_Current";
            this.cb_MxZ_Current.Size = new System.Drawing.Size(165, 29);
            this.cb_MxZ_Current.TabIndex = 26;
            // 
            // lb_T_MxZ_Single
            // 
            this.lb_T_MxZ_Single.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MxZ_Single.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Single.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MxZ_Single.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MxZ_Single.Location = new System.Drawing.Point(1, 131);
            this.lb_T_MxZ_Single.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MxZ_Single.Name = "lb_T_MxZ_Single";
            this.lb_T_MxZ_Single.Size = new System.Drawing.Size(88, 29);
            this.lb_T_MxZ_Single.TabIndex = 23;
            this.lb_T_MxZ_Single.Text = "Single Freq. :";
            this.lb_T_MxZ_Single.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_MxZ_Start_Delay
            // 
            this.lb_T_MxZ_Start_Delay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MxZ_Start_Delay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Start_Delay.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MxZ_Start_Delay.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MxZ_Start_Delay.Location = new System.Drawing.Point(1, 1);
            this.lb_T_MxZ_Start_Delay.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MxZ_Start_Delay.Name = "lb_T_MxZ_Start_Delay";
            this.lb_T_MxZ_Start_Delay.Size = new System.Drawing.Size(88, 24);
            this.lb_T_MxZ_Start_Delay.TabIndex = 22;
            this.lb_T_MxZ_Start_Delay.Text = "Start Delay :";
            this.lb_T_MxZ_Start_Delay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_MxZ_Current
            // 
            this.lb_T_MxZ_Current.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MxZ_Current.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Current.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MxZ_Current.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MxZ_Current.Location = new System.Drawing.Point(1, 27);
            this.lb_T_MxZ_Current.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MxZ_Current.Name = "lb_T_MxZ_Current";
            this.lb_T_MxZ_Current.Size = new System.Drawing.Size(88, 24);
            this.lb_T_MxZ_Current.TabIndex = 22;
            this.lb_T_MxZ_Current.Text = "Test Current :";
            this.lb_T_MxZ_Current.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cb_MxZ_Density
            // 
            this.cb_MxZ_Density.BackColor = System.Drawing.Color.White;
            this.cb_MxZ_Density.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_MxZ_Density.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_MxZ_Density.Enabled = false;
            this.cb_MxZ_Density.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_MxZ_Density.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_MxZ_Density.FormattingEnabled = true;
            this.cb_MxZ_Density.Items.AddRange(new object[] {
            "3",
            "6"});
            this.cb_MxZ_Density.Location = new System.Drawing.Point(91, 53);
            this.cb_MxZ_Density.Margin = new System.Windows.Forms.Padding(1);
            this.cb_MxZ_Density.Name = "cb_MxZ_Density";
            this.cb_MxZ_Density.Size = new System.Drawing.Size(165, 29);
            this.cb_MxZ_Density.TabIndex = 26;
            // 
            // lb_T_MxZ_Density
            // 
            this.lb_T_MxZ_Density.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MxZ_Density.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Density.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MxZ_Density.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MxZ_Density.Location = new System.Drawing.Point(1, 53);
            this.lb_T_MxZ_Density.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MxZ_Density.Name = "lb_T_MxZ_Density";
            this.lb_T_MxZ_Density.Size = new System.Drawing.Size(88, 24);
            this.lb_T_MxZ_Density.TabIndex = 22;
            this.lb_T_MxZ_Density.Text = "Density :";
            this.lb_T_MxZ_Density.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_MxZ_Delay
            // 
            this.lb_T_MxZ_Delay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MxZ_Delay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Delay.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MxZ_Delay.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MxZ_Delay.Location = new System.Drawing.Point(1, 79);
            this.lb_T_MxZ_Delay.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MxZ_Delay.Name = "lb_T_MxZ_Delay";
            this.lb_T_MxZ_Delay.Size = new System.Drawing.Size(88, 24);
            this.lb_T_MxZ_Delay.TabIndex = 22;
            this.lb_T_MxZ_Delay.Text = "Delay :";
            this.lb_T_MxZ_Delay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cb_MxZ_Delay
            // 
            this.cb_MxZ_Delay.BackColor = System.Drawing.Color.White;
            this.cb_MxZ_Delay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_MxZ_Delay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_MxZ_Delay.Enabled = false;
            this.cb_MxZ_Delay.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_MxZ_Delay.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_MxZ_Delay.FormattingEnabled = true;
            this.cb_MxZ_Delay.Items.AddRange(new object[] {
            "2",
            "4",
            "6",
            "8",
            "10",
            "12",
            "14",
            "16",
            "18"});
            this.cb_MxZ_Delay.Location = new System.Drawing.Point(91, 79);
            this.cb_MxZ_Delay.Margin = new System.Windows.Forms.Padding(1);
            this.cb_MxZ_Delay.Name = "cb_MxZ_Delay";
            this.cb_MxZ_Delay.Size = new System.Drawing.Size(165, 29);
            this.cb_MxZ_Delay.TabIndex = 26;
            // 
            // lb_T_MxZ_Range
            // 
            this.lb_T_MxZ_Range.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MxZ_Range.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MxZ_Range.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MxZ_Range.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MxZ_Range.Location = new System.Drawing.Point(1, 105);
            this.lb_T_MxZ_Range.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MxZ_Range.Name = "lb_T_MxZ_Range";
            this.lb_T_MxZ_Range.Size = new System.Drawing.Size(88, 24);
            this.lb_T_MxZ_Range.TabIndex = 22;
            this.lb_T_MxZ_Range.Text = "Range Freq. :";
            this.lb_T_MxZ_Range.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cb_MxZ_Range_Freq
            // 
            this.cb_MxZ_Range_Freq.BackColor = System.Drawing.Color.White;
            this.cb_MxZ_Range_Freq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_MxZ_Range_Freq.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_MxZ_Range_Freq.Enabled = false;
            this.cb_MxZ_Range_Freq.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_MxZ_Range_Freq.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_MxZ_Range_Freq.FormattingEnabled = true;
            this.cb_MxZ_Range_Freq.Items.AddRange(new object[] {
            "4000 ~ 1",
            "4000 ~ 0.1",
            "Single"});
            this.cb_MxZ_Range_Freq.Location = new System.Drawing.Point(91, 105);
            this.cb_MxZ_Range_Freq.Margin = new System.Windows.Forms.Padding(1);
            this.cb_MxZ_Range_Freq.Name = "cb_MxZ_Range_Freq";
            this.cb_MxZ_Range_Freq.Size = new System.Drawing.Size(165, 29);
            this.cb_MxZ_Range_Freq.TabIndex = 25;
            this.cb_MxZ_Range_Freq.SelectedIndexChanged += new System.EventHandler(this.cb_MxZ_Range_Signal_SelectedIndexChanged);
            // 
            // tlp_Recipe_Step_Set_MBT
            // 
            this.tlp_Recipe_Step_Set_MBT.ColumnCount = 3;
            this.tlp_Recipe_Step_Set_MBT.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlp_Recipe_Step_Set_MBT.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_MBT.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_Cycle_Unit, 2, 5);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_Delay_Unit, 2, 4);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_Range_Unit, 2, 2);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.nud_MBT_End_Freq, 1, 1);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.cb_MBT_Skip_Cycle, 1, 5);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.nud_MBT_Start_Freq, 1, 0);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_End_Signal_Unit, 2, 1);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_SkipCycle, 0, 5);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.cb_MBT_Delay, 1, 4);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.cb_MBT_Density, 1, 3);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_Start_Signal_Unit, 2, 0);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.cb_MBT_Range, 1, 2);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_Delay, 0, 4);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_Density, 0, 3);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_Range, 0, 2);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_End_Freq, 0, 1);
            this.tlp_Recipe_Step_Set_MBT.Controls.Add(this.lb_T_MBT_Start_Freq, 0, 0);
            this.tlp_Recipe_Step_Set_MBT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_MBT.Location = new System.Drawing.Point(0, 0);
            this.tlp_Recipe_Step_Set_MBT.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_MBT.Name = "tlp_Recipe_Step_Set_MBT";
            this.tlp_Recipe_Step_Set_MBT.RowCount = 6;
            this.tlp_Recipe_Step_Set_MBT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MBT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MBT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MBT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MBT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MBT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp_Recipe_Step_Set_MBT.Size = new System.Drawing.Size(301, 161);
            this.tlp_Recipe_Step_Set_MBT.TabIndex = 1;
            // 
            // lb_T_MBT_Cycle_Unit
            // 
            this.lb_T_MBT_Cycle_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_Cycle_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MBT_Cycle_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MBT_Cycle_Unit.Location = new System.Drawing.Point(266, 130);
            this.lb_T_MBT_Cycle_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_MBT_Cycle_Unit.Name = "lb_T_MBT_Cycle_Unit";
            this.lb_T_MBT_Cycle_Unit.Size = new System.Drawing.Size(35, 31);
            this.lb_T_MBT_Cycle_Unit.TabIndex = 24;
            this.lb_T_MBT_Cycle_Unit.Text = "w";
            this.lb_T_MBT_Cycle_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_MBT_Delay_Unit
            // 
            this.lb_T_MBT_Delay_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_Delay_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MBT_Delay_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MBT_Delay_Unit.Location = new System.Drawing.Point(266, 104);
            this.lb_T_MBT_Delay_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_MBT_Delay_Unit.Name = "lb_T_MBT_Delay_Unit";
            this.lb_T_MBT_Delay_Unit.Size = new System.Drawing.Size(35, 26);
            this.lb_T_MBT_Delay_Unit.TabIndex = 24;
            this.lb_T_MBT_Delay_Unit.Text = "(S)";
            this.lb_T_MBT_Delay_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_MBT_Range_Unit
            // 
            this.lb_T_MBT_Range_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_Range_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MBT_Range_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MBT_Range_Unit.Location = new System.Drawing.Point(266, 52);
            this.lb_T_MBT_Range_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_MBT_Range_Unit.Name = "lb_T_MBT_Range_Unit";
            this.lb_T_MBT_Range_Unit.Size = new System.Drawing.Size(35, 26);
            this.lb_T_MBT_Range_Unit.TabIndex = 24;
            this.lb_T_MBT_Range_Unit.Text = "(A)";
            this.lb_T_MBT_Range_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_MBT_End_Freq
            // 
            this.nud_MBT_End_Freq.DecimalPlaces = 6;
            this.nud_MBT_End_Freq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_MBT_End_Freq.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.nud_MBT_End_Freq.Location = new System.Drawing.Point(81, 27);
            this.nud_MBT_End_Freq.Margin = new System.Windows.Forms.Padding(1);
            this.nud_MBT_End_Freq.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_MBT_End_Freq.Name = "nud_MBT_End_Freq";
            this.nud_MBT_End_Freq.Size = new System.Drawing.Size(184, 29);
            this.nud_MBT_End_Freq.TabIndex = 30;
            this.nud_MBT_End_Freq.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_MBT_End_Freq.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            // 
            // cb_MBT_Skip_Cycle
            // 
            this.cb_MBT_Skip_Cycle.BackColor = System.Drawing.Color.White;
            this.cb_MBT_Skip_Cycle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_MBT_Skip_Cycle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_MBT_Skip_Cycle.Enabled = false;
            this.cb_MBT_Skip_Cycle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_MBT_Skip_Cycle.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_MBT_Skip_Cycle.FormattingEnabled = true;
            this.cb_MBT_Skip_Cycle.Items.AddRange(new object[] {
            "0 sec",
            "1 sec",
            "2 sec",
            "3 sec",
            "4 sec",
            "5 sec",
            "6 sec",
            "7 sec",
            "8 sec",
            "9 sec",
            "10 sec",
            "11 sec",
            "12 sec",
            "13 sec",
            "14 sec",
            "15 sec"});
            this.cb_MBT_Skip_Cycle.Location = new System.Drawing.Point(81, 131);
            this.cb_MBT_Skip_Cycle.Margin = new System.Windows.Forms.Padding(1, 1, 1, 0);
            this.cb_MBT_Skip_Cycle.Name = "cb_MBT_Skip_Cycle";
            this.cb_MBT_Skip_Cycle.Size = new System.Drawing.Size(184, 29);
            this.cb_MBT_Skip_Cycle.TabIndex = 27;
            // 
            // nud_MBT_Start_Freq
            // 
            this.nud_MBT_Start_Freq.DecimalPlaces = 6;
            this.nud_MBT_Start_Freq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_MBT_Start_Freq.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.nud_MBT_Start_Freq.Location = new System.Drawing.Point(81, 1);
            this.nud_MBT_Start_Freq.Margin = new System.Windows.Forms.Padding(1);
            this.nud_MBT_Start_Freq.Maximum = new decimal(new int[] {
            4000,
            0,
            0,
            0});
            this.nud_MBT_Start_Freq.Name = "nud_MBT_Start_Freq";
            this.nud_MBT_Start_Freq.Size = new System.Drawing.Size(184, 29);
            this.nud_MBT_Start_Freq.TabIndex = 30;
            this.nud_MBT_Start_Freq.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_MBT_Start_Freq.Value = new decimal(new int[] {
            4000,
            0,
            0,
            0});
            // 
            // lb_T_MBT_End_Signal_Unit
            // 
            this.lb_T_MBT_End_Signal_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_End_Signal_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MBT_End_Signal_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MBT_End_Signal_Unit.Location = new System.Drawing.Point(266, 26);
            this.lb_T_MBT_End_Signal_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_MBT_End_Signal_Unit.Name = "lb_T_MBT_End_Signal_Unit";
            this.lb_T_MBT_End_Signal_Unit.Size = new System.Drawing.Size(35, 26);
            this.lb_T_MBT_End_Signal_Unit.TabIndex = 23;
            this.lb_T_MBT_End_Signal_Unit.Text = "(㎐)";
            this.lb_T_MBT_End_Signal_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_MBT_SkipCycle
            // 
            this.lb_T_MBT_SkipCycle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MBT_SkipCycle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_SkipCycle.Enabled = false;
            this.lb_T_MBT_SkipCycle.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MBT_SkipCycle.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MBT_SkipCycle.Location = new System.Drawing.Point(1, 131);
            this.lb_T_MBT_SkipCycle.Margin = new System.Windows.Forms.Padding(1, 1, 1, 3);
            this.lb_T_MBT_SkipCycle.Name = "lb_T_MBT_SkipCycle";
            this.lb_T_MBT_SkipCycle.Size = new System.Drawing.Size(78, 27);
            this.lb_T_MBT_SkipCycle.TabIndex = 23;
            this.lb_T_MBT_SkipCycle.Text = "Skip Cycle :";
            this.lb_T_MBT_SkipCycle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cb_MBT_Delay
            // 
            this.cb_MBT_Delay.BackColor = System.Drawing.Color.White;
            this.cb_MBT_Delay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_MBT_Delay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_MBT_Delay.Enabled = false;
            this.cb_MBT_Delay.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_MBT_Delay.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_MBT_Delay.FormattingEnabled = true;
            this.cb_MBT_Delay.Items.AddRange(new object[] {
            "1 sec",
            "2 sec",
            "3 sec",
            "4 sec",
            "5 sec",
            "6 sec",
            "7 sec",
            "8 sec",
            "9 sec",
            "10 sec",
            "11 sec",
            "12 sec",
            "13 sec",
            "14 sec",
            "15 sec"});
            this.cb_MBT_Delay.Location = new System.Drawing.Point(81, 105);
            this.cb_MBT_Delay.Margin = new System.Windows.Forms.Padding(1);
            this.cb_MBT_Delay.Name = "cb_MBT_Delay";
            this.cb_MBT_Delay.Size = new System.Drawing.Size(184, 29);
            this.cb_MBT_Delay.TabIndex = 26;
            // 
            // cb_MBT_Density
            // 
            this.cb_MBT_Density.BackColor = System.Drawing.Color.White;
            this.cb_MBT_Density.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_MBT_Density.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_MBT_Density.Enabled = false;
            this.cb_MBT_Density.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_MBT_Density.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_MBT_Density.FormattingEnabled = true;
            this.cb_MBT_Density.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cb_MBT_Density.Location = new System.Drawing.Point(81, 79);
            this.cb_MBT_Density.Margin = new System.Windows.Forms.Padding(1);
            this.cb_MBT_Density.Name = "cb_MBT_Density";
            this.cb_MBT_Density.Size = new System.Drawing.Size(184, 29);
            this.cb_MBT_Density.TabIndex = 26;
            // 
            // lb_T_MBT_Start_Signal_Unit
            // 
            this.lb_T_MBT_Start_Signal_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_Start_Signal_Unit.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_MBT_Start_Signal_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_MBT_Start_Signal_Unit.Location = new System.Drawing.Point(266, 0);
            this.lb_T_MBT_Start_Signal_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_MBT_Start_Signal_Unit.Name = "lb_T_MBT_Start_Signal_Unit";
            this.lb_T_MBT_Start_Signal_Unit.Size = new System.Drawing.Size(35, 26);
            this.lb_T_MBT_Start_Signal_Unit.TabIndex = 23;
            this.lb_T_MBT_Start_Signal_Unit.Text = "(㎐)";
            this.lb_T_MBT_Start_Signal_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cb_MBT_Range
            // 
            this.cb_MBT_Range.BackColor = System.Drawing.Color.White;
            this.cb_MBT_Range.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_MBT_Range.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_MBT_Range.Enabled = false;
            this.cb_MBT_Range.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_MBT_Range.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_MBT_Range.FormattingEnabled = true;
            this.cb_MBT_Range.Items.AddRange(new object[] {
            "2",
            "0.4",
            "0.2",
            "0.04",
            "0.02",
            "0.004",
            "0.002"});
            this.cb_MBT_Range.Location = new System.Drawing.Point(81, 53);
            this.cb_MBT_Range.Margin = new System.Windows.Forms.Padding(1);
            this.cb_MBT_Range.Name = "cb_MBT_Range";
            this.cb_MBT_Range.Size = new System.Drawing.Size(184, 29);
            this.cb_MBT_Range.TabIndex = 25;
            // 
            // lb_T_MBT_Delay
            // 
            this.lb_T_MBT_Delay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MBT_Delay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_Delay.Enabled = false;
            this.lb_T_MBT_Delay.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MBT_Delay.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MBT_Delay.Location = new System.Drawing.Point(1, 105);
            this.lb_T_MBT_Delay.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MBT_Delay.Name = "lb_T_MBT_Delay";
            this.lb_T_MBT_Delay.Size = new System.Drawing.Size(78, 24);
            this.lb_T_MBT_Delay.TabIndex = 22;
            this.lb_T_MBT_Delay.Text = "Delay :";
            this.lb_T_MBT_Delay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_MBT_Density
            // 
            this.lb_T_MBT_Density.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MBT_Density.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_Density.Enabled = false;
            this.lb_T_MBT_Density.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MBT_Density.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MBT_Density.Location = new System.Drawing.Point(1, 79);
            this.lb_T_MBT_Density.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MBT_Density.Name = "lb_T_MBT_Density";
            this.lb_T_MBT_Density.Size = new System.Drawing.Size(78, 24);
            this.lb_T_MBT_Density.TabIndex = 22;
            this.lb_T_MBT_Density.Text = "Density :";
            this.lb_T_MBT_Density.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_MBT_Range
            // 
            this.lb_T_MBT_Range.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MBT_Range.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_Range.Enabled = false;
            this.lb_T_MBT_Range.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MBT_Range.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MBT_Range.Location = new System.Drawing.Point(1, 53);
            this.lb_T_MBT_Range.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MBT_Range.Name = "lb_T_MBT_Range";
            this.lb_T_MBT_Range.Size = new System.Drawing.Size(78, 24);
            this.lb_T_MBT_Range.TabIndex = 22;
            this.lb_T_MBT_Range.Text = "I-Range :";
            this.lb_T_MBT_Range.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_MBT_End_Freq
            // 
            this.lb_T_MBT_End_Freq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MBT_End_Freq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_End_Freq.Enabled = false;
            this.lb_T_MBT_End_Freq.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MBT_End_Freq.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MBT_End_Freq.Location = new System.Drawing.Point(1, 27);
            this.lb_T_MBT_End_Freq.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MBT_End_Freq.Name = "lb_T_MBT_End_Freq";
            this.lb_T_MBT_End_Freq.Size = new System.Drawing.Size(78, 24);
            this.lb_T_MBT_End_Freq.TabIndex = 22;
            this.lb_T_MBT_End_Freq.Text = "End Freq. :";
            this.lb_T_MBT_End_Freq.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_T_MBT_Start_Freq
            // 
            this.lb_T_MBT_Start_Freq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_MBT_Start_Freq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_MBT_Start_Freq.Enabled = false;
            this.lb_T_MBT_Start_Freq.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_T_MBT_Start_Freq.ForeColor = System.Drawing.Color.Black;
            this.lb_T_MBT_Start_Freq.Location = new System.Drawing.Point(1, 1);
            this.lb_T_MBT_Start_Freq.Margin = new System.Windows.Forms.Padding(1);
            this.lb_T_MBT_Start_Freq.Name = "lb_T_MBT_Start_Freq";
            this.lb_T_MBT_Start_Freq.Size = new System.Drawing.Size(78, 24);
            this.lb_T_MBT_Start_Freq.TabIndex = 22;
            this.lb_T_MBT_Start_Freq.Text = "Start Freq. :";
            this.lb_T_MBT_Start_Freq.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grb_Recipe_Step_AUX_CAN
            // 
            this.grb_Recipe_Step_AUX_CAN.Controls.Add(this.tlp_External_Base);
            this.grb_Recipe_Step_AUX_CAN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step_AUX_CAN.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Step_AUX_CAN.Location = new System.Drawing.Point(10, 815);
            this.grb_Recipe_Step_AUX_CAN.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_AUX_CAN.Name = "grb_Recipe_Step_AUX_CAN";
            this.grb_Recipe_Step_AUX_CAN.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_AUX_CAN.Size = new System.Drawing.Size(652, 90);
            this.grb_Recipe_Step_AUX_CAN.TabIndex = 5;
            this.grb_Recipe_Step_AUX_CAN.TabStop = false;
            this.grb_Recipe_Step_AUX_CAN.Text = "3.7 CAN && AUX 설정";
            // 
            // tlp_External_Base
            // 
            this.tlp_External_Base.ColumnCount = 2;
            this.tlp_External_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66F));
            this.tlp_External_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlp_External_Base.Controls.Add(this.tlp_External_AUX, 1, 0);
            this.tlp_External_Base.Controls.Add(this.tlp_External_CAN_Base, 0, 0);
            this.tlp_External_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_External_Base.Location = new System.Drawing.Point(5, 25);
            this.tlp_External_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_External_Base.Name = "tlp_External_Base";
            this.tlp_External_Base.RowCount = 1;
            this.tlp_External_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_External_Base.Size = new System.Drawing.Size(642, 60);
            this.tlp_External_Base.TabIndex = 0;
            // 
            // tlp_External_AUX
            // 
            this.tlp_External_AUX.ColumnCount = 1;
            this.tlp_External_AUX.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_External_AUX.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_External_AUX.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_External_AUX.Controls.Add(this.bt_Ext_AUX, 0, 0);
            this.tlp_External_AUX.Controls.Add(this.chb_AUX_Use, 0, 1);
            this.tlp_External_AUX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_External_AUX.Location = new System.Drawing.Point(423, 0);
            this.tlp_External_AUX.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_External_AUX.Name = "tlp_External_AUX";
            this.tlp_External_AUX.RowCount = 2;
            this.tlp_External_AUX.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_External_AUX.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_External_AUX.Size = new System.Drawing.Size(219, 60);
            this.tlp_External_AUX.TabIndex = 4;
            // 
            // bt_Ext_AUX
            // 
            this.bt_Ext_AUX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Ext_AUX.Location = new System.Drawing.Point(3, 3);
            this.bt_Ext_AUX.Name = "bt_Ext_AUX";
            this.bt_Ext_AUX.Size = new System.Drawing.Size(213, 24);
            this.bt_Ext_AUX.TabIndex = 1;
            this.bt_Ext_AUX.Text = "AUX  Setting";
            this.bt_Ext_AUX.UseVisualStyleBackColor = true;
            this.bt_Ext_AUX.Click += new System.EventHandler(this.bt_Ext_AUX_Click);
            // 
            // chb_AUX_Use
            // 
            this.chb_AUX_Use.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_AUX_Use.Enabled = false;
            this.chb_AUX_Use.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_AUX_Use.Location = new System.Drawing.Point(10, 32);
            this.chb_AUX_Use.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.chb_AUX_Use.Name = "chb_AUX_Use";
            this.chb_AUX_Use.Size = new System.Drawing.Size(207, 26);
            this.chb_AUX_Use.TabIndex = 3;
            this.chb_AUX_Use.Text = "적용된 AUX 설정이 없습니다.";
            this.chb_AUX_Use.UseVisualStyleBackColor = true;
            // 
            // tlp_External_CAN_Base
            // 
            this.tlp_External_CAN_Base.ColumnCount = 2;
            this.tlp_External_CAN_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlp_External_CAN_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlp_External_CAN_Base.Controls.Add(this.chb_PS_Use, 0, 1);
            this.tlp_External_CAN_Base.Controls.Add(this.tlp_External_CAN_Power, 1, 1);
            this.tlp_External_CAN_Base.Controls.Add(this.bt_Ext_CAN, 0, 0);
            this.tlp_External_CAN_Base.Controls.Add(this.chb_CAN_Use, 1, 0);
            this.tlp_External_CAN_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_External_CAN_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_External_CAN_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_External_CAN_Base.Name = "tlp_External_CAN_Base";
            this.tlp_External_CAN_Base.RowCount = 2;
            this.tlp_External_CAN_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_External_CAN_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_External_CAN_Base.Size = new System.Drawing.Size(423, 60);
            this.tlp_External_CAN_Base.TabIndex = 0;
            // 
            // chb_PS_Use
            // 
            this.chb_PS_Use.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_PS_Use.Enabled = false;
            this.chb_PS_Use.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_PS_Use.Location = new System.Drawing.Point(10, 32);
            this.chb_PS_Use.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.chb_PS_Use.Name = "chb_PS_Use";
            this.chb_PS_Use.Size = new System.Drawing.Size(136, 26);
            this.chb_PS_Use.TabIndex = 4;
            this.chb_PS_Use.Text = "Power Supply 사용";
            this.chb_PS_Use.UseVisualStyleBackColor = true;
            this.chb_PS_Use.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // tlp_External_CAN_Power
            // 
            this.tlp_External_CAN_Power.ColumnCount = 3;
            this.tlp_External_CAN_Power.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_External_CAN_Power.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_External_CAN_Power.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlp_External_CAN_Power.Controls.Add(this.nud_CAN_Volt, 1, 0);
            this.tlp_External_CAN_Power.Controls.Add(this.lb_T_CAN_Volt_Unit, 2, 0);
            this.tlp_External_CAN_Power.Controls.Add(this.lb_T_CAN_Volt, 0, 0);
            this.tlp_External_CAN_Power.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_External_CAN_Power.Location = new System.Drawing.Point(148, 30);
            this.tlp_External_CAN_Power.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_External_CAN_Power.Name = "tlp_External_CAN_Power";
            this.tlp_External_CAN_Power.RowCount = 1;
            this.tlp_External_CAN_Power.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_External_CAN_Power.Size = new System.Drawing.Size(275, 30);
            this.tlp_External_CAN_Power.TabIndex = 4;
            // 
            // nud_CAN_Volt
            // 
            this.nud_CAN_Volt.DecimalPlaces = 1;
            this.nud_CAN_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_CAN_Volt.Enabled = false;
            this.nud_CAN_Volt.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_CAN_Volt.Location = new System.Drawing.Point(125, 3);
            this.nud_CAN_Volt.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_CAN_Volt.Name = "nud_CAN_Volt";
            this.nud_CAN_Volt.Size = new System.Drawing.Size(116, 30);
            this.nud_CAN_Volt.TabIndex = 23;
            this.nud_CAN_Volt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_CAN_Volt_Unit
            // 
            this.lb_T_CAN_Volt_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_CAN_Volt_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_CAN_Volt_Unit.Location = new System.Drawing.Point(246, 2);
            this.lb_T_CAN_Volt_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_CAN_Volt_Unit.Name = "lb_T_CAN_Volt_Unit";
            this.lb_T_CAN_Volt_Unit.Size = new System.Drawing.Size(27, 23);
            this.lb_T_CAN_Volt_Unit.TabIndex = 39;
            this.lb_T_CAN_Volt_Unit.Text = "(V)";
            this.lb_T_CAN_Volt_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_CAN_Volt
            // 
            this.lb_T_CAN_Volt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_CAN_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_CAN_Volt.Enabled = false;
            this.lb_T_CAN_Volt.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_CAN_Volt.Location = new System.Drawing.Point(3, 3);
            this.lb_T_CAN_Volt.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_CAN_Volt.Name = "lb_T_CAN_Volt";
            this.lb_T_CAN_Volt.Size = new System.Drawing.Size(116, 24);
            this.lb_T_CAN_Volt.TabIndex = 22;
            this.lb_T_CAN_Volt.Text = "인가 전압";
            this.lb_T_CAN_Volt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bt_Ext_CAN
            // 
            this.bt_Ext_CAN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Ext_CAN.Location = new System.Drawing.Point(3, 3);
            this.bt_Ext_CAN.Name = "bt_Ext_CAN";
            this.bt_Ext_CAN.Size = new System.Drawing.Size(142, 24);
            this.bt_Ext_CAN.TabIndex = 0;
            this.bt_Ext_CAN.Text = "CAN Setting";
            this.bt_Ext_CAN.UseVisualStyleBackColor = true;
            this.bt_Ext_CAN.Click += new System.EventHandler(this.bt_Ext_CAN_Click);
            // 
            // chb_CAN_Use
            // 
            this.chb_CAN_Use.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_CAN_Use.Enabled = false;
            this.chb_CAN_Use.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_CAN_Use.Location = new System.Drawing.Point(158, 2);
            this.chb_CAN_Use.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.chb_CAN_Use.Name = "chb_CAN_Use";
            this.chb_CAN_Use.Size = new System.Drawing.Size(263, 26);
            this.chb_CAN_Use.TabIndex = 2;
            this.chb_CAN_Use.Text = "적용된 CAN 설정이 없습니다.";
            this.chb_CAN_Use.UseVisualStyleBackColor = true;
            this.chb_CAN_Use.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // tlp_Recipe_Edit_Cmd
            // 
            this.tlp_Recipe_Edit_Cmd.ColumnCount = 2;
            this.tlp_Recipe_Edit_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Recipe_Edit_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Recipe_Edit_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Recipe_Edit_Cmd.Controls.Add(this.bt_Step_Set_Init, 0, 0);
            this.tlp_Recipe_Edit_Cmd.Controls.Add(this.bt_Step_Set_Accept, 1, 0);
            this.tlp_Recipe_Edit_Cmd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Edit_Cmd.Location = new System.Drawing.Point(5, 910);
            this.tlp_Recipe_Edit_Cmd.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Edit_Cmd.Name = "tlp_Recipe_Edit_Cmd";
            this.tlp_Recipe_Edit_Cmd.RowCount = 1;
            this.tlp_Recipe_Edit_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Edit_Cmd.Size = new System.Drawing.Size(662, 58);
            this.tlp_Recipe_Edit_Cmd.TabIndex = 1;
            // 
            // bt_Step_Set_Init
            // 
            this.bt_Step_Set_Init.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Step_Set_Init.Location = new System.Drawing.Point(5, 5);
            this.bt_Step_Set_Init.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Step_Set_Init.Name = "bt_Step_Set_Init";
            this.bt_Step_Set_Init.Size = new System.Drawing.Size(321, 48);
            this.bt_Step_Set_Init.TabIndex = 2;
            this.bt_Step_Set_Init.Text = "Step 초기화";
            this.bt_Step_Set_Init.UseVisualStyleBackColor = true;
            this.bt_Step_Set_Init.Click += new System.EventHandler(this.bt_Step_Set_Init_Click);
            // 
            // bt_Step_Set_Accept
            // 
            this.bt_Step_Set_Accept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Step_Set_Accept.Location = new System.Drawing.Point(336, 5);
            this.bt_Step_Set_Accept.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Step_Set_Accept.Name = "bt_Step_Set_Accept";
            this.bt_Step_Set_Accept.Size = new System.Drawing.Size(321, 48);
            this.bt_Step_Set_Accept.TabIndex = 3;
            this.bt_Step_Set_Accept.Text = "Step 적용";
            this.bt_Step_Set_Accept.UseVisualStyleBackColor = true;
            this.bt_Step_Set_Accept.Click += new System.EventHandler(this.bt_Step_Set_Accept_Click);
            // 
            // tlp_Recipe_CutOff_Temp
            // 
            this.tlp_Recipe_CutOff_Temp.ColumnCount = 2;
            this.tlp_Recipe_CutOff_Temp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlp_Recipe_CutOff_Temp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlp_Recipe_CutOff_Temp.Controls.Add(this.grb_Recipe_Step_Cutoff, 0, 0);
            this.tlp_Recipe_CutOff_Temp.Controls.Add(this.grb_Recipe_Step_Temp, 1, 0);
            this.tlp_Recipe_CutOff_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_CutOff_Temp.Location = new System.Drawing.Point(5, 370);
            this.tlp_Recipe_CutOff_Temp.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_CutOff_Temp.Name = "tlp_Recipe_CutOff_Temp";
            this.tlp_Recipe_CutOff_Temp.RowCount = 1;
            this.tlp_Recipe_CutOff_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_CutOff_Temp.Size = new System.Drawing.Size(662, 280);
            this.tlp_Recipe_CutOff_Temp.TabIndex = 4;
            // 
            // grb_Recipe_Step_Cutoff
            // 
            this.grb_Recipe_Step_Cutoff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff);
            this.grb_Recipe_Step_Cutoff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step_Cutoff.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Step_Cutoff.Location = new System.Drawing.Point(5, 5);
            this.grb_Recipe_Step_Cutoff.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Cutoff.Name = "grb_Recipe_Step_Cutoff";
            this.grb_Recipe_Step_Cutoff.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Cutoff.Size = new System.Drawing.Size(387, 270);
            this.grb_Recipe_Step_Cutoff.TabIndex = 3;
            this.grb_Recipe_Step_Cutoff.TabStop = false;
            this.grb_Recipe_Step_Cutoff.Text = "3.3 종료조건";
            this.grb_Recipe_Step_Cutoff.UseCompatibleTextRendering = true;
            // 
            // tlp_Recipe_Step_Set_CutOff
            // 
            this.tlp_Recipe_Step_Set_CutOff.ColumnCount = 3;
            this.tlp_Recipe_Step_Set_CutOff.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tlp_Recipe_Step_Set_CutOff.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.pn_Recipe_Step_Set_CutOff_ETC, 0, 1);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.cb_Move_Step_CV_Time, 2, 8);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff_Power, 1, 7);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.cb_Move_Step_Power, 2, 7);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.chb_Cut_CV_Time, 0, 8);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.cb_Move_Step_Watt, 2, 6);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff_Watt, 1, 6);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff_DOD_SOC, 1, 5);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.chb_Cut_Power, 0, 7);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.chb_Cut_Volt, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.chb_Cut_Watt, 0, 6);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff_Capa, 1, 4);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.cb_Move_Step_Volt, 2, 1);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff_Time, 1, 3);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.chb_Cut_SOC_DOD, 0, 5);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff_Curr, 1, 2);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.chb_Cut_Capacity, 0, 4);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff_Volt_High, 1, 1);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.chb_Cut_Time, 0, 3);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff_Volt_Low, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.cb_Move_Step_SOC_DOD, 2, 5);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.chb_Cut_Curr, 0, 2);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.cb_Move_Step_Capa, 2, 4);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.cb_Move_Step_Curr, 2, 2);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.cb_Move_Step_Time, 2, 3);
            this.tlp_Recipe_Step_Set_CutOff.Controls.Add(this.tlp_Recipe_Step_Set_CutOff_CVTime, 1, 8);
            this.tlp_Recipe_Step_Set_CutOff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff.Location = new System.Drawing.Point(5, 25);
            this.tlp_Recipe_Step_Set_CutOff.Name = "tlp_Recipe_Step_Set_CutOff";
            this.tlp_Recipe_Step_Set_CutOff.RowCount = 9;
            this.tlp_Recipe_Step_Set_CutOff.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tlp_Recipe_Step_Set_CutOff.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tlp_Recipe_Step_Set_CutOff.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tlp_Recipe_Step_Set_CutOff.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tlp_Recipe_Step_Set_CutOff.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tlp_Recipe_Step_Set_CutOff.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tlp_Recipe_Step_Set_CutOff.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tlp_Recipe_Step_Set_CutOff.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tlp_Recipe_Step_Set_CutOff.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tlp_Recipe_Step_Set_CutOff.Size = new System.Drawing.Size(377, 240);
            this.tlp_Recipe_Step_Set_CutOff.TabIndex = 41;
            // 
            // pn_Recipe_Step_Set_CutOff_ETC
            // 
            this.pn_Recipe_Step_Set_CutOff_ETC.Controls.Add(this.rdb_SOC);
            this.pn_Recipe_Step_Set_CutOff_ETC.Controls.Add(this.rdb_DOD);
            this.pn_Recipe_Step_Set_CutOff_ETC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pn_Recipe_Step_Set_CutOff_ETC.Location = new System.Drawing.Point(0, 26);
            this.pn_Recipe_Step_Set_CutOff_ETC.Margin = new System.Windows.Forms.Padding(0);
            this.pn_Recipe_Step_Set_CutOff_ETC.Name = "pn_Recipe_Step_Set_CutOff_ETC";
            this.pn_Recipe_Step_Set_CutOff_ETC.Size = new System.Drawing.Size(95, 26);
            this.pn_Recipe_Step_Set_CutOff_ETC.TabIndex = 38;
            // 
            // rdb_SOC
            // 
            this.rdb_SOC.AutoSize = true;
            this.rdb_SOC.Location = new System.Drawing.Point(25, 10);
            this.rdb_SOC.Name = "rdb_SOC";
            this.rdb_SOC.Size = new System.Drawing.Size(60, 24);
            this.rdb_SOC.TabIndex = 37;
            this.rdb_SOC.Text = "SOC";
            this.rdb_SOC.UseVisualStyleBackColor = true;
            this.rdb_SOC.Visible = false;
            // 
            // rdb_DOD
            // 
            this.rdb_DOD.AutoSize = true;
            this.rdb_DOD.Checked = true;
            this.rdb_DOD.Location = new System.Drawing.Point(3, 0);
            this.rdb_DOD.Name = "rdb_DOD";
            this.rdb_DOD.Size = new System.Drawing.Size(64, 24);
            this.rdb_DOD.TabIndex = 36;
            this.rdb_DOD.TabStop = true;
            this.rdb_DOD.Text = "DOD";
            this.rdb_DOD.UseVisualStyleBackColor = true;
            this.rdb_DOD.Visible = false;
            this.rdb_DOD.CheckedChanged += new System.EventHandler(this.rdb_DOD_CheckedChanged);
            // 
            // cb_Move_Step_CV_Time
            // 
            this.cb_Move_Step_CV_Time.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Move_Step_CV_Time.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cb_Move_Step_CV_Time.FormattingEnabled = true;
            this.cb_Move_Step_CV_Time.Location = new System.Drawing.Point(319, 210);
            this.cb_Move_Step_CV_Time.Margin = new System.Windows.Forms.Padding(2);
            this.cb_Move_Step_CV_Time.Name = "cb_Move_Step_CV_Time";
            this.cb_Move_Step_CV_Time.Size = new System.Drawing.Size(56, 28);
            this.cb_Move_Step_CV_Time.TabIndex = 40;
            this.cb_Move_Step_CV_Time.Visible = false;
            // 
            // tlp_Recipe_Step_Set_CutOff_Power
            // 
            this.tlp_Recipe_Step_Set_CutOff_Power.ColumnCount = 2;
            this.tlp_Recipe_Step_Set_CutOff_Power.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Power.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_Power.Controls.Add(this.lb_T_Cut_Power_Unit, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff_Power.Controls.Add(this.nud_Cut_Power, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff_Power.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff_Power.Location = new System.Drawing.Point(95, 182);
            this.tlp_Recipe_Step_Set_CutOff_Power.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_CutOff_Power.Name = "tlp_Recipe_Step_Set_CutOff_Power";
            this.tlp_Recipe_Step_Set_CutOff_Power.RowCount = 1;
            this.tlp_Recipe_Step_Set_CutOff_Power.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Power.Size = new System.Drawing.Size(222, 26);
            this.tlp_Recipe_Step_Set_CutOff_Power.TabIndex = 44;
            // 
            // lb_T_Cut_Power_Unit
            // 
            this.lb_T_Cut_Power_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Power_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_Power_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_Power_Unit.Location = new System.Drawing.Point(192, 2);
            this.lb_T_Cut_Power_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_Power_Unit.Name = "lb_T_Cut_Power_Unit";
            this.lb_T_Cut_Power_Unit.Size = new System.Drawing.Size(28, 22);
            this.lb_T_Cut_Power_Unit.TabIndex = 14;
            this.lb_T_Cut_Power_Unit.Text = "(W)";
            this.lb_T_Cut_Power_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_T_Cut_Power_Unit.Visible = false;
            // 
            // nud_Cut_Power
            // 
            this.nud_Cut_Power.DecimalPlaces = 3;
            this.nud_Cut_Power.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_Power.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_Power.Location = new System.Drawing.Point(74, 2);
            this.nud_Cut_Power.Margin = new System.Windows.Forms.Padding(74, 2, 2, 2);
            this.nud_Cut_Power.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nud_Cut_Power.Name = "nud_Cut_Power";
            this.nud_Cut_Power.Size = new System.Drawing.Size(114, 27);
            this.nud_Cut_Power.TabIndex = 27;
            this.nud_Cut_Power.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_Cut_Power.Visible = false;
            // 
            // cb_Move_Step_Power
            // 
            this.cb_Move_Step_Power.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Move_Step_Power.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cb_Move_Step_Power.FormattingEnabled = true;
            this.cb_Move_Step_Power.Location = new System.Drawing.Point(319, 184);
            this.cb_Move_Step_Power.Margin = new System.Windows.Forms.Padding(2);
            this.cb_Move_Step_Power.Name = "cb_Move_Step_Power";
            this.cb_Move_Step_Power.Size = new System.Drawing.Size(56, 28);
            this.cb_Move_Step_Power.TabIndex = 39;
            this.cb_Move_Step_Power.Visible = false;
            // 
            // chb_Cut_CV_Time
            // 
            this.chb_Cut_CV_Time.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Cut_CV_Time.Enabled = false;
            this.chb_Cut_CV_Time.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Cut_CV_Time.Location = new System.Drawing.Point(5, 213);
            this.chb_Cut_CV_Time.Margin = new System.Windows.Forms.Padding(5);
            this.chb_Cut_CV_Time.Name = "chb_Cut_CV_Time";
            this.chb_Cut_CV_Time.Size = new System.Drawing.Size(85, 22);
            this.chb_Cut_CV_Time.TabIndex = 40;
            this.chb_Cut_CV_Time.Text = "CV Time :";
            this.chb_Cut_CV_Time.UseVisualStyleBackColor = true;
            this.chb_Cut_CV_Time.Visible = false;
            // 
            // cb_Move_Step_Watt
            // 
            this.cb_Move_Step_Watt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Move_Step_Watt.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cb_Move_Step_Watt.FormattingEnabled = true;
            this.cb_Move_Step_Watt.Location = new System.Drawing.Point(319, 158);
            this.cb_Move_Step_Watt.Margin = new System.Windows.Forms.Padding(2);
            this.cb_Move_Step_Watt.Name = "cb_Move_Step_Watt";
            this.cb_Move_Step_Watt.Size = new System.Drawing.Size(56, 28);
            this.cb_Move_Step_Watt.TabIndex = 38;
            this.cb_Move_Step_Watt.Visible = false;
            // 
            // tlp_Recipe_Step_Set_CutOff_Watt
            // 
            this.tlp_Recipe_Step_Set_CutOff_Watt.ColumnCount = 2;
            this.tlp_Recipe_Step_Set_CutOff_Watt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Watt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlp_Recipe_Step_Set_CutOff_Watt.Controls.Add(this.lb_T_Cut_Watt_Unit, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff_Watt.Controls.Add(this.nud_Cut_Watt, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff_Watt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff_Watt.Location = new System.Drawing.Point(95, 156);
            this.tlp_Recipe_Step_Set_CutOff_Watt.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_CutOff_Watt.Name = "tlp_Recipe_Step_Set_CutOff_Watt";
            this.tlp_Recipe_Step_Set_CutOff_Watt.RowCount = 1;
            this.tlp_Recipe_Step_Set_CutOff_Watt.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Watt.Size = new System.Drawing.Size(222, 26);
            this.tlp_Recipe_Step_Set_CutOff_Watt.TabIndex = 43;
            // 
            // lb_T_Cut_Watt_Unit
            // 
            this.lb_T_Cut_Watt_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Watt_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_Watt_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_Watt_Unit.Location = new System.Drawing.Point(184, 2);
            this.lb_T_Cut_Watt_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_Watt_Unit.Name = "lb_T_Cut_Watt_Unit";
            this.lb_T_Cut_Watt_Unit.Size = new System.Drawing.Size(36, 22);
            this.lb_T_Cut_Watt_Unit.TabIndex = 14;
            this.lb_T_Cut_Watt_Unit.Text = "(Wh)";
            this.lb_T_Cut_Watt_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_T_Cut_Watt_Unit.Visible = false;
            // 
            // nud_Cut_Watt
            // 
            this.nud_Cut_Watt.DecimalPlaces = 3;
            this.nud_Cut_Watt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_Watt.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_Watt.Location = new System.Drawing.Point(74, 2);
            this.nud_Cut_Watt.Margin = new System.Windows.Forms.Padding(74, 2, 2, 2);
            this.nud_Cut_Watt.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nud_Cut_Watt.Name = "nud_Cut_Watt";
            this.nud_Cut_Watt.Size = new System.Drawing.Size(106, 27);
            this.nud_Cut_Watt.TabIndex = 27;
            this.nud_Cut_Watt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_Cut_Watt.Visible = false;
            // 
            // tlp_Recipe_Step_Set_CutOff_DOD_SOC
            // 
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.ColumnCount = 4;
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.Controls.Add(this.lb_T_Cut_SOC_DOD_Per_Unit, 3, 0);
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.Controls.Add(this.nud_Cut_SOC_DOD_Per, 2, 0);
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.Controls.Add(this.cb_Cut_SOC_DOD_Step, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.Controls.Add(this.lb_T_Cut_SOC_DOD_Step_Unit, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.Location = new System.Drawing.Point(95, 130);
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.Name = "tlp_Recipe_Step_Set_CutOff_DOD_SOC";
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.RowCount = 1;
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.Size = new System.Drawing.Size(222, 26);
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.TabIndex = 43;
            // 
            // lb_T_Cut_SOC_DOD_Per_Unit
            // 
            this.lb_T_Cut_SOC_DOD_Per_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_SOC_DOD_Per_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_SOC_DOD_Per_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_SOC_DOD_Per_Unit.Location = new System.Drawing.Point(174, 2);
            this.lb_T_Cut_SOC_DOD_Per_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_SOC_DOD_Per_Unit.Name = "lb_T_Cut_SOC_DOD_Per_Unit";
            this.lb_T_Cut_SOC_DOD_Per_Unit.Size = new System.Drawing.Size(46, 22);
            this.lb_T_Cut_SOC_DOD_Per_Unit.TabIndex = 21;
            this.lb_T_Cut_SOC_DOD_Per_Unit.Text = "% 용량";
            this.lb_T_Cut_SOC_DOD_Per_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Cut_SOC_DOD_Per
            // 
            this.nud_Cut_SOC_DOD_Per.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_SOC_DOD_Per.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_SOC_DOD_Per.Location = new System.Drawing.Point(113, 2);
            this.nud_Cut_SOC_DOD_Per.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Cut_SOC_DOD_Per.Name = "nud_Cut_SOC_DOD_Per";
            this.nud_Cut_SOC_DOD_Per.Size = new System.Drawing.Size(57, 27);
            this.nud_Cut_SOC_DOD_Per.TabIndex = 29;
            this.nud_Cut_SOC_DOD_Per.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cb_Cut_SOC_DOD_Step
            // 
            this.cb_Cut_SOC_DOD_Step.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Cut_SOC_DOD_Step.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cb_Cut_SOC_DOD_Step.FormattingEnabled = true;
            this.cb_Cut_SOC_DOD_Step.Location = new System.Drawing.Point(2, 2);
            this.cb_Cut_SOC_DOD_Step.Margin = new System.Windows.Forms.Padding(2);
            this.cb_Cut_SOC_DOD_Step.Name = "cb_Cut_SOC_DOD_Step";
            this.cb_Cut_SOC_DOD_Step.Size = new System.Drawing.Size(57, 28);
            this.cb_Cut_SOC_DOD_Step.TabIndex = 30;
            // 
            // lb_T_Cut_SOC_DOD_Step_Unit
            // 
            this.lb_T_Cut_SOC_DOD_Step_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_SOC_DOD_Step_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_SOC_DOD_Step_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_SOC_DOD_Step_Unit.Location = new System.Drawing.Point(63, 2);
            this.lb_T_Cut_SOC_DOD_Step_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_SOC_DOD_Step_Unit.Name = "lb_T_Cut_SOC_DOD_Step_Unit";
            this.lb_T_Cut_SOC_DOD_Step_Unit.Size = new System.Drawing.Size(46, 22);
            this.lb_T_Cut_SOC_DOD_Step_Unit.TabIndex = 15;
            this.lb_T_Cut_SOC_DOD_Step_Unit.Text = "Step의";
            this.lb_T_Cut_SOC_DOD_Step_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chb_Cut_Power
            // 
            this.chb_Cut_Power.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Cut_Power.Enabled = false;
            this.chb_Cut_Power.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Cut_Power.Location = new System.Drawing.Point(5, 187);
            this.chb_Cut_Power.Margin = new System.Windows.Forms.Padding(5);
            this.chb_Cut_Power.Name = "chb_Cut_Power";
            this.chb_Cut_Power.Size = new System.Drawing.Size(85, 16);
            this.chb_Cut_Power.TabIndex = 39;
            this.chb_Cut_Power.Text = "Power :";
            this.chb_Cut_Power.UseVisualStyleBackColor = true;
            this.chb_Cut_Power.Visible = false;
            // 
            // chb_Cut_Volt
            // 
            this.chb_Cut_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Cut_Volt.Enabled = false;
            this.chb_Cut_Volt.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Cut_Volt.Location = new System.Drawing.Point(5, 5);
            this.chb_Cut_Volt.Margin = new System.Windows.Forms.Padding(5);
            this.chb_Cut_Volt.Name = "chb_Cut_Volt";
            this.chb_Cut_Volt.Size = new System.Drawing.Size(85, 16);
            this.chb_Cut_Volt.TabIndex = 1;
            this.chb_Cut_Volt.Text = "Voltage :";
            this.chb_Cut_Volt.UseVisualStyleBackColor = true;
            this.chb_Cut_Volt.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chb_Cut_Watt
            // 
            this.chb_Cut_Watt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Cut_Watt.Enabled = false;
            this.chb_Cut_Watt.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Cut_Watt.Location = new System.Drawing.Point(5, 161);
            this.chb_Cut_Watt.Margin = new System.Windows.Forms.Padding(5);
            this.chb_Cut_Watt.Name = "chb_Cut_Watt";
            this.chb_Cut_Watt.Size = new System.Drawing.Size(85, 16);
            this.chb_Cut_Watt.TabIndex = 38;
            this.chb_Cut_Watt.Text = "WattHour :";
            this.chb_Cut_Watt.UseVisualStyleBackColor = true;
            this.chb_Cut_Watt.Visible = false;
            // 
            // tlp_Recipe_Step_Set_CutOff_Capa
            // 
            this.tlp_Recipe_Step_Set_CutOff_Capa.ColumnCount = 2;
            this.tlp_Recipe_Step_Set_CutOff_Capa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Capa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlp_Recipe_Step_Set_CutOff_Capa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Recipe_Step_Set_CutOff_Capa.Controls.Add(this.lb_T_Cut_Capacity_Unit, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff_Capa.Controls.Add(this.nud_Cut_Capacity, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff_Capa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff_Capa.Location = new System.Drawing.Point(95, 104);
            this.tlp_Recipe_Step_Set_CutOff_Capa.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_CutOff_Capa.Name = "tlp_Recipe_Step_Set_CutOff_Capa";
            this.tlp_Recipe_Step_Set_CutOff_Capa.RowCount = 1;
            this.tlp_Recipe_Step_Set_CutOff_Capa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Capa.Size = new System.Drawing.Size(222, 26);
            this.tlp_Recipe_Step_Set_CutOff_Capa.TabIndex = 42;
            // 
            // lb_T_Cut_Capacity_Unit
            // 
            this.lb_T_Cut_Capacity_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Capacity_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_Capacity_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_Capacity_Unit.Location = new System.Drawing.Point(184, 2);
            this.lb_T_Cut_Capacity_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_Capacity_Unit.Name = "lb_T_Cut_Capacity_Unit";
            this.lb_T_Cut_Capacity_Unit.Size = new System.Drawing.Size(36, 22);
            this.lb_T_Cut_Capacity_Unit.TabIndex = 14;
            this.lb_T_Cut_Capacity_Unit.Text = "(Ah)";
            this.lb_T_Cut_Capacity_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Cut_Capacity
            // 
            this.nud_Cut_Capacity.DecimalPlaces = 3;
            this.nud_Cut_Capacity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_Capacity.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_Capacity.Location = new System.Drawing.Point(74, 2);
            this.nud_Cut_Capacity.Margin = new System.Windows.Forms.Padding(74, 2, 2, 2);
            this.nud_Cut_Capacity.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nud_Cut_Capacity.Name = "nud_Cut_Capacity";
            this.nud_Cut_Capacity.Size = new System.Drawing.Size(106, 27);
            this.nud_Cut_Capacity.TabIndex = 27;
            this.nud_Cut_Capacity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cb_Move_Step_Volt
            // 
            this.cb_Move_Step_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Move_Step_Volt.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cb_Move_Step_Volt.FormattingEnabled = true;
            this.cb_Move_Step_Volt.Location = new System.Drawing.Point(319, 28);
            this.cb_Move_Step_Volt.Margin = new System.Windows.Forms.Padding(2);
            this.cb_Move_Step_Volt.Name = "cb_Move_Step_Volt";
            this.cb_Move_Step_Volt.Size = new System.Drawing.Size(56, 28);
            this.cb_Move_Step_Volt.TabIndex = 31;
            // 
            // tlp_Recipe_Step_Set_CutOff_Time
            // 
            this.tlp_Recipe_Step_Set_CutOff_Time.ColumnCount = 6;
            this.tlp_Recipe_Step_Set_CutOff_Time.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33332F));
            this.tlp_Recipe_Step_Set_CutOff_Time.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_Time.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlp_Recipe_Step_Set_CutOff_Time.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_Time.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlp_Recipe_Step_Set_CutOff_Time.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_Time.Controls.Add(this.lb_T_Cut_Sec_Unit, 5, 0);
            this.tlp_Recipe_Step_Set_CutOff_Time.Controls.Add(this.nud_Cut_Time_Sec, 4, 0);
            this.tlp_Recipe_Step_Set_CutOff_Time.Controls.Add(this.nud_Cut_Time_Hour, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff_Time.Controls.Add(this.lb_T_Cut_Min_Unit, 3, 0);
            this.tlp_Recipe_Step_Set_CutOff_Time.Controls.Add(this.lb_T_Cut_Hour_Unit, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff_Time.Controls.Add(this.nud_Cut_Time_Min, 2, 0);
            this.tlp_Recipe_Step_Set_CutOff_Time.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff_Time.Location = new System.Drawing.Point(95, 78);
            this.tlp_Recipe_Step_Set_CutOff_Time.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_CutOff_Time.Name = "tlp_Recipe_Step_Set_CutOff_Time";
            this.tlp_Recipe_Step_Set_CutOff_Time.RowCount = 1;
            this.tlp_Recipe_Step_Set_CutOff_Time.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Time.Size = new System.Drawing.Size(222, 26);
            this.tlp_Recipe_Step_Set_CutOff_Time.TabIndex = 41;
            // 
            // lb_T_Cut_Sec_Unit
            // 
            this.lb_T_Cut_Sec_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Sec_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_Sec_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_Sec_Unit.Location = new System.Drawing.Point(191, 2);
            this.lb_T_Cut_Sec_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_Sec_Unit.Name = "lb_T_Cut_Sec_Unit";
            this.lb_T_Cut_Sec_Unit.Size = new System.Drawing.Size(29, 22);
            this.lb_T_Cut_Sec_Unit.TabIndex = 19;
            this.lb_T_Cut_Sec_Unit.Text = "(S)";
            this.lb_T_Cut_Sec_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Cut_Time_Sec
            // 
            this.nud_Cut_Time_Sec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_Time_Sec.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_Time_Sec.Location = new System.Drawing.Point(149, 2);
            this.nud_Cut_Time_Sec.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Cut_Time_Sec.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nud_Cut_Time_Sec.Name = "nud_Cut_Time_Sec";
            this.nud_Cut_Time_Sec.Size = new System.Drawing.Size(38, 27);
            this.nud_Cut_Time_Sec.TabIndex = 26;
            this.nud_Cut_Time_Sec.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // nud_Cut_Time_Hour
            // 
            this.nud_Cut_Time_Hour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_Time_Hour.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_Time_Hour.Location = new System.Drawing.Point(2, 2);
            this.nud_Cut_Time_Hour.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Cut_Time_Hour.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Cut_Time_Hour.Name = "nud_Cut_Time_Hour";
            this.nud_Cut_Time_Hour.Size = new System.Drawing.Size(37, 27);
            this.nud_Cut_Time_Hour.TabIndex = 24;
            this.nud_Cut_Time_Hour.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Cut_Min_Unit
            // 
            this.lb_T_Cut_Min_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Min_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_Min_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_Min_Unit.Location = new System.Drawing.Point(117, 2);
            this.lb_T_Cut_Min_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_Min_Unit.Name = "lb_T_Cut_Min_Unit";
            this.lb_T_Cut_Min_Unit.Size = new System.Drawing.Size(28, 22);
            this.lb_T_Cut_Min_Unit.TabIndex = 17;
            this.lb_T_Cut_Min_Unit.Text = "(M)";
            this.lb_T_Cut_Min_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_T_Cut_Hour_Unit
            // 
            this.lb_T_Cut_Hour_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Hour_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_Hour_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_Hour_Unit.Location = new System.Drawing.Point(43, 2);
            this.lb_T_Cut_Hour_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_Hour_Unit.Name = "lb_T_Cut_Hour_Unit";
            this.lb_T_Cut_Hour_Unit.Size = new System.Drawing.Size(28, 22);
            this.lb_T_Cut_Hour_Unit.TabIndex = 13;
            this.lb_T_Cut_Hour_Unit.Text = "(H)";
            this.lb_T_Cut_Hour_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nud_Cut_Time_Min
            // 
            this.nud_Cut_Time_Min.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_Time_Min.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_Time_Min.Location = new System.Drawing.Point(75, 2);
            this.nud_Cut_Time_Min.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Cut_Time_Min.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nud_Cut_Time_Min.Name = "nud_Cut_Time_Min";
            this.nud_Cut_Time_Min.Size = new System.Drawing.Size(38, 27);
            this.nud_Cut_Time_Min.TabIndex = 25;
            this.nud_Cut_Time_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chb_Cut_SOC_DOD
            // 
            this.chb_Cut_SOC_DOD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Cut_SOC_DOD.Enabled = false;
            this.chb_Cut_SOC_DOD.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Cut_SOC_DOD.Location = new System.Drawing.Point(5, 135);
            this.chb_Cut_SOC_DOD.Margin = new System.Windows.Forms.Padding(5);
            this.chb_Cut_SOC_DOD.Name = "chb_Cut_SOC_DOD";
            this.chb_Cut_SOC_DOD.Size = new System.Drawing.Size(85, 16);
            this.chb_Cut_SOC_DOD.TabIndex = 5;
            this.chb_Cut_SOC_DOD.Text = "DOD :";
            this.chb_Cut_SOC_DOD.UseVisualStyleBackColor = true;
            this.chb_Cut_SOC_DOD.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // tlp_Recipe_Step_Set_CutOff_Curr
            // 
            this.tlp_Recipe_Step_Set_CutOff_Curr.ColumnCount = 2;
            this.tlp_Recipe_Step_Set_CutOff_Curr.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Curr.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_Curr.Controls.Add(this.lb_T_Cut_Curr_Unit, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff_Curr.Controls.Add(this.nud_Cut_Curr, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff_Curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff_Curr.Location = new System.Drawing.Point(95, 52);
            this.tlp_Recipe_Step_Set_CutOff_Curr.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_CutOff_Curr.Name = "tlp_Recipe_Step_Set_CutOff_Curr";
            this.tlp_Recipe_Step_Set_CutOff_Curr.RowCount = 1;
            this.tlp_Recipe_Step_Set_CutOff_Curr.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Curr.Size = new System.Drawing.Size(222, 26);
            this.tlp_Recipe_Step_Set_CutOff_Curr.TabIndex = 40;
            // 
            // lb_T_Cut_Curr_Unit
            // 
            this.lb_T_Cut_Curr_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Curr_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_Curr_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_Curr_Unit.Location = new System.Drawing.Point(192, 2);
            this.lb_T_Cut_Curr_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_Curr_Unit.Name = "lb_T_Cut_Curr_Unit";
            this.lb_T_Cut_Curr_Unit.Size = new System.Drawing.Size(28, 22);
            this.lb_T_Cut_Curr_Unit.TabIndex = 12;
            this.lb_T_Cut_Curr_Unit.Text = "(A)";
            this.lb_T_Cut_Curr_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Cut_Curr
            // 
            this.nud_Cut_Curr.DecimalPlaces = 3;
            this.nud_Cut_Curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_Curr.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_Curr.Location = new System.Drawing.Point(74, 2);
            this.nud_Cut_Curr.Margin = new System.Windows.Forms.Padding(74, 2, 2, 2);
            this.nud_Cut_Curr.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Cut_Curr.Name = "nud_Cut_Curr";
            this.nud_Cut_Curr.Size = new System.Drawing.Size(114, 27);
            this.nud_Cut_Curr.TabIndex = 23;
            this.nud_Cut_Curr.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chb_Cut_Capacity
            // 
            this.chb_Cut_Capacity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Cut_Capacity.Enabled = false;
            this.chb_Cut_Capacity.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Cut_Capacity.Location = new System.Drawing.Point(5, 109);
            this.chb_Cut_Capacity.Margin = new System.Windows.Forms.Padding(5);
            this.chb_Cut_Capacity.Name = "chb_Cut_Capacity";
            this.chb_Cut_Capacity.Size = new System.Drawing.Size(85, 16);
            this.chb_Cut_Capacity.TabIndex = 4;
            this.chb_Cut_Capacity.Text = "Capacity :";
            this.chb_Cut_Capacity.UseVisualStyleBackColor = true;
            this.chb_Cut_Capacity.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // tlp_Recipe_Step_Set_CutOff_Volt_High
            // 
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.ColumnCount = 3;
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.Controls.Add(this.lb_T_Cut_Volt_Unit_Lower_02, 2, 0);
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.Controls.Add(this.nud_Cut_Volt_Lower, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.Controls.Add(this.lb_T_Cut_Volt_Unit_Lower_01, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.Location = new System.Drawing.Point(95, 26);
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.Name = "tlp_Recipe_Step_Set_CutOff_Volt_High";
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.RowCount = 1;
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.Size = new System.Drawing.Size(222, 26);
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.TabIndex = 39;
            // 
            // lb_T_Cut_Volt_Unit_Lower_02
            // 
            this.lb_T_Cut_Volt_Unit_Lower_02.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Volt_Unit_Lower_02.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_Volt_Unit_Lower_02.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_Volt_Unit_Lower_02.Location = new System.Drawing.Point(192, 2);
            this.lb_T_Cut_Volt_Unit_Lower_02.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_Volt_Unit_Lower_02.Name = "lb_T_Cut_Volt_Unit_Lower_02";
            this.lb_T_Cut_Volt_Unit_Lower_02.Size = new System.Drawing.Size(28, 22);
            this.lb_T_Cut_Volt_Unit_Lower_02.TabIndex = 38;
            this.lb_T_Cut_Volt_Unit_Lower_02.Text = "(V)";
            this.lb_T_Cut_Volt_Unit_Lower_02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Cut_Volt_Lower
            // 
            this.nud_Cut_Volt_Lower.DecimalPlaces = 3;
            this.nud_Cut_Volt_Lower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_Volt_Lower.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_Volt_Lower.Location = new System.Drawing.Point(74, 2);
            this.nud_Cut_Volt_Lower.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Cut_Volt_Lower.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Cut_Volt_Lower.Name = "nud_Cut_Volt_Lower";
            this.nud_Cut_Volt_Lower.Size = new System.Drawing.Size(114, 27);
            this.nud_Cut_Volt_Lower.TabIndex = 39;
            this.nud_Cut_Volt_Lower.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Cut_Volt_Unit_Lower_01
            // 
            this.lb_T_Cut_Volt_Unit_Lower_01.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Volt_Unit_Lower_01.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Cut_Volt_Unit_Lower_01.Location = new System.Drawing.Point(20, 2);
            this.lb_T_Cut_Volt_Unit_Lower_01.Margin = new System.Windows.Forms.Padding(20, 2, 2, 2);
            this.lb_T_Cut_Volt_Unit_Lower_01.Name = "lb_T_Cut_Volt_Unit_Lower_01";
            this.lb_T_Cut_Volt_Unit_Lower_01.Size = new System.Drawing.Size(50, 22);
            this.lb_T_Cut_Volt_Unit_Lower_01.TabIndex = 41;
            this.lb_T_Cut_Volt_Unit_Lower_01.Text = "Lower :";
            this.lb_T_Cut_Volt_Unit_Lower_01.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chb_Cut_Time
            // 
            this.chb_Cut_Time.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Cut_Time.Enabled = false;
            this.chb_Cut_Time.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Cut_Time.Location = new System.Drawing.Point(5, 83);
            this.chb_Cut_Time.Margin = new System.Windows.Forms.Padding(5);
            this.chb_Cut_Time.Name = "chb_Cut_Time";
            this.chb_Cut_Time.Size = new System.Drawing.Size(85, 16);
            this.chb_Cut_Time.TabIndex = 3;
            this.chb_Cut_Time.Text = "Time :";
            this.chb_Cut_Time.UseVisualStyleBackColor = true;
            this.chb_Cut_Time.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // tlp_Recipe_Step_Set_CutOff_Volt_Low
            // 
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.ColumnCount = 3;
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.Controls.Add(this.lb_T_Cut_Volt_Unit_Upper_02, 2, 0);
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.Controls.Add(this.nud_Cut_Volt_Upper, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.Controls.Add(this.lb_T_Cut_Volt_Unit_Upper_01, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.Location = new System.Drawing.Point(95, 0);
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.Name = "tlp_Recipe_Step_Set_CutOff_Volt_Low";
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.RowCount = 1;
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.Size = new System.Drawing.Size(222, 26);
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.TabIndex = 38;
            // 
            // lb_T_Cut_Volt_Unit_Upper_02
            // 
            this.lb_T_Cut_Volt_Unit_Upper_02.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Volt_Unit_Upper_02.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_Volt_Unit_Upper_02.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_Volt_Unit_Upper_02.Location = new System.Drawing.Point(192, 2);
            this.lb_T_Cut_Volt_Unit_Upper_02.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_Volt_Unit_Upper_02.Name = "lb_T_Cut_Volt_Unit_Upper_02";
            this.lb_T_Cut_Volt_Unit_Upper_02.Size = new System.Drawing.Size(28, 22);
            this.lb_T_Cut_Volt_Unit_Upper_02.TabIndex = 11;
            this.lb_T_Cut_Volt_Unit_Upper_02.Text = "(V)";
            this.lb_T_Cut_Volt_Unit_Upper_02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Cut_Volt_Upper
            // 
            this.nud_Cut_Volt_Upper.DecimalPlaces = 3;
            this.nud_Cut_Volt_Upper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_Volt_Upper.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_Volt_Upper.Location = new System.Drawing.Point(74, 2);
            this.nud_Cut_Volt_Upper.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Cut_Volt_Upper.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Cut_Volt_Upper.Name = "nud_Cut_Volt_Upper";
            this.nud_Cut_Volt_Upper.Size = new System.Drawing.Size(114, 27);
            this.nud_Cut_Volt_Upper.TabIndex = 22;
            this.nud_Cut_Volt_Upper.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Cut_Volt_Unit_Upper_01
            // 
            this.lb_T_Cut_Volt_Unit_Upper_01.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_Volt_Unit_Upper_01.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Cut_Volt_Unit_Upper_01.Location = new System.Drawing.Point(20, 2);
            this.lb_T_Cut_Volt_Unit_Upper_01.Margin = new System.Windows.Forms.Padding(20, 2, 2, 2);
            this.lb_T_Cut_Volt_Unit_Upper_01.Name = "lb_T_Cut_Volt_Unit_Upper_01";
            this.lb_T_Cut_Volt_Unit_Upper_01.Size = new System.Drawing.Size(50, 22);
            this.lb_T_Cut_Volt_Unit_Upper_01.TabIndex = 40;
            this.lb_T_Cut_Volt_Unit_Upper_01.Text = "Upper :";
            this.lb_T_Cut_Volt_Unit_Upper_01.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cb_Move_Step_SOC_DOD
            // 
            this.cb_Move_Step_SOC_DOD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Move_Step_SOC_DOD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cb_Move_Step_SOC_DOD.FormattingEnabled = true;
            this.cb_Move_Step_SOC_DOD.Location = new System.Drawing.Point(319, 132);
            this.cb_Move_Step_SOC_DOD.Margin = new System.Windows.Forms.Padding(2);
            this.cb_Move_Step_SOC_DOD.Name = "cb_Move_Step_SOC_DOD";
            this.cb_Move_Step_SOC_DOD.Size = new System.Drawing.Size(56, 28);
            this.cb_Move_Step_SOC_DOD.TabIndex = 35;
            // 
            // chb_Cut_Curr
            // 
            this.chb_Cut_Curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Cut_Curr.Enabled = false;
            this.chb_Cut_Curr.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Cut_Curr.Location = new System.Drawing.Point(5, 57);
            this.chb_Cut_Curr.Margin = new System.Windows.Forms.Padding(5);
            this.chb_Cut_Curr.Name = "chb_Cut_Curr";
            this.chb_Cut_Curr.Size = new System.Drawing.Size(85, 16);
            this.chb_Cut_Curr.TabIndex = 2;
            this.chb_Cut_Curr.Text = "Current :";
            this.chb_Cut_Curr.UseVisualStyleBackColor = true;
            this.chb_Cut_Curr.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // cb_Move_Step_Capa
            // 
            this.cb_Move_Step_Capa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Move_Step_Capa.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cb_Move_Step_Capa.FormattingEnabled = true;
            this.cb_Move_Step_Capa.Location = new System.Drawing.Point(319, 106);
            this.cb_Move_Step_Capa.Margin = new System.Windows.Forms.Padding(2);
            this.cb_Move_Step_Capa.Name = "cb_Move_Step_Capa";
            this.cb_Move_Step_Capa.Size = new System.Drawing.Size(56, 28);
            this.cb_Move_Step_Capa.TabIndex = 34;
            // 
            // cb_Move_Step_Curr
            // 
            this.cb_Move_Step_Curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Move_Step_Curr.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cb_Move_Step_Curr.FormattingEnabled = true;
            this.cb_Move_Step_Curr.Location = new System.Drawing.Point(319, 54);
            this.cb_Move_Step_Curr.Margin = new System.Windows.Forms.Padding(2);
            this.cb_Move_Step_Curr.Name = "cb_Move_Step_Curr";
            this.cb_Move_Step_Curr.Size = new System.Drawing.Size(56, 28);
            this.cb_Move_Step_Curr.TabIndex = 32;
            // 
            // cb_Move_Step_Time
            // 
            this.cb_Move_Step_Time.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_Move_Step_Time.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.cb_Move_Step_Time.FormattingEnabled = true;
            this.cb_Move_Step_Time.Location = new System.Drawing.Point(319, 80);
            this.cb_Move_Step_Time.Margin = new System.Windows.Forms.Padding(2);
            this.cb_Move_Step_Time.Name = "cb_Move_Step_Time";
            this.cb_Move_Step_Time.Size = new System.Drawing.Size(56, 28);
            this.cb_Move_Step_Time.TabIndex = 33;
            // 
            // tlp_Recipe_Step_Set_CutOff_CVTime
            // 
            this.tlp_Recipe_Step_Set_CutOff_CVTime.ColumnCount = 6;
            this.tlp_Recipe_Step_Set_CutOff_CVTime.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Recipe_Step_Set_CutOff_CVTime.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_CVTime.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlp_Recipe_Step_Set_CutOff_CVTime.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_CVTime.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlp_Recipe_Step_Set_CutOff_CVTime.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Controls.Add(this.lb_T_Cut_CVTime_Sec_Unit, 5, 0);
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Controls.Add(this.nud_Cut_CVTime_Sec, 4, 0);
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Controls.Add(this.nud_Cut_CVTime_Hour, 0, 0);
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Controls.Add(this.lb_T_Cut_CVTime_Min_Unit, 3, 0);
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Controls.Add(this.lb_T_Cut_CVTime_Hour_Unit, 1, 0);
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Controls.Add(this.nud_Cut_CVTime_Min, 2, 0);
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Location = new System.Drawing.Point(95, 208);
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Name = "tlp_Recipe_Step_Set_CutOff_CVTime";
            this.tlp_Recipe_Step_Set_CutOff_CVTime.RowCount = 1;
            this.tlp_Recipe_Step_Set_CutOff_CVTime.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_CutOff_CVTime.Size = new System.Drawing.Size(222, 32);
            this.tlp_Recipe_Step_Set_CutOff_CVTime.TabIndex = 42;
            // 
            // lb_T_Cut_CVTime_Sec_Unit
            // 
            this.lb_T_Cut_CVTime_Sec_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_CVTime_Sec_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_CVTime_Sec_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_CVTime_Sec_Unit.Location = new System.Drawing.Point(191, 2);
            this.lb_T_Cut_CVTime_Sec_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_CVTime_Sec_Unit.Name = "lb_T_Cut_CVTime_Sec_Unit";
            this.lb_T_Cut_CVTime_Sec_Unit.Size = new System.Drawing.Size(29, 28);
            this.lb_T_Cut_CVTime_Sec_Unit.TabIndex = 19;
            this.lb_T_Cut_CVTime_Sec_Unit.Text = "(S)";
            this.lb_T_Cut_CVTime_Sec_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_T_Cut_CVTime_Sec_Unit.Visible = false;
            // 
            // nud_Cut_CVTime_Sec
            // 
            this.nud_Cut_CVTime_Sec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_CVTime_Sec.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_CVTime_Sec.Location = new System.Drawing.Point(149, 2);
            this.nud_Cut_CVTime_Sec.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Cut_CVTime_Sec.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nud_Cut_CVTime_Sec.Name = "nud_Cut_CVTime_Sec";
            this.nud_Cut_CVTime_Sec.Size = new System.Drawing.Size(38, 27);
            this.nud_Cut_CVTime_Sec.TabIndex = 26;
            this.nud_Cut_CVTime_Sec.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_Cut_CVTime_Sec.Visible = false;
            // 
            // nud_Cut_CVTime_Hour
            // 
            this.nud_Cut_CVTime_Hour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_CVTime_Hour.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_CVTime_Hour.Location = new System.Drawing.Point(2, 2);
            this.nud_Cut_CVTime_Hour.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Cut_CVTime_Hour.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_Cut_CVTime_Hour.Name = "nud_Cut_CVTime_Hour";
            this.nud_Cut_CVTime_Hour.Size = new System.Drawing.Size(37, 27);
            this.nud_Cut_CVTime_Hour.TabIndex = 24;
            this.nud_Cut_CVTime_Hour.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_Cut_CVTime_Hour.Visible = false;
            // 
            // lb_T_Cut_CVTime_Min_Unit
            // 
            this.lb_T_Cut_CVTime_Min_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_CVTime_Min_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_CVTime_Min_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_CVTime_Min_Unit.Location = new System.Drawing.Point(117, 2);
            this.lb_T_Cut_CVTime_Min_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_CVTime_Min_Unit.Name = "lb_T_Cut_CVTime_Min_Unit";
            this.lb_T_Cut_CVTime_Min_Unit.Size = new System.Drawing.Size(28, 28);
            this.lb_T_Cut_CVTime_Min_Unit.TabIndex = 17;
            this.lb_T_Cut_CVTime_Min_Unit.Text = "(M)";
            this.lb_T_Cut_CVTime_Min_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_T_Cut_CVTime_Min_Unit.Visible = false;
            // 
            // lb_T_Cut_CVTime_Hour_Unit
            // 
            this.lb_T_Cut_CVTime_Hour_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Cut_CVTime_Hour_Unit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lb_T_Cut_CVTime_Hour_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Cut_CVTime_Hour_Unit.Location = new System.Drawing.Point(43, 2);
            this.lb_T_Cut_CVTime_Hour_Unit.Margin = new System.Windows.Forms.Padding(2);
            this.lb_T_Cut_CVTime_Hour_Unit.Name = "lb_T_Cut_CVTime_Hour_Unit";
            this.lb_T_Cut_CVTime_Hour_Unit.Size = new System.Drawing.Size(28, 28);
            this.lb_T_Cut_CVTime_Hour_Unit.TabIndex = 13;
            this.lb_T_Cut_CVTime_Hour_Unit.Text = "(H)";
            this.lb_T_Cut_CVTime_Hour_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_T_Cut_CVTime_Hour_Unit.Visible = false;
            // 
            // nud_Cut_CVTime_Min
            // 
            this.nud_Cut_CVTime_Min.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Cut_CVTime_Min.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.nud_Cut_CVTime_Min.Location = new System.Drawing.Point(75, 2);
            this.nud_Cut_CVTime_Min.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Cut_CVTime_Min.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nud_Cut_CVTime_Min.Name = "nud_Cut_CVTime_Min";
            this.nud_Cut_CVTime_Min.Size = new System.Drawing.Size(38, 27);
            this.nud_Cut_CVTime_Min.TabIndex = 25;
            this.nud_Cut_CVTime_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_Cut_CVTime_Min.Visible = false;
            // 
            // grb_Recipe_Step_Temp
            // 
            this.grb_Recipe_Step_Temp.Controls.Add(this.tlp_Recipe_Step_Set_Temp);
            this.grb_Recipe_Step_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Recipe_Step_Temp.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_Recipe_Step_Temp.Location = new System.Drawing.Point(402, 5);
            this.grb_Recipe_Step_Temp.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Temp.Name = "grb_Recipe_Step_Temp";
            this.grb_Recipe_Step_Temp.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Recipe_Step_Temp.Size = new System.Drawing.Size(255, 270);
            this.grb_Recipe_Step_Temp.TabIndex = 4;
            this.grb_Recipe_Step_Temp.TabStop = false;
            this.grb_Recipe_Step_Temp.Text = "3.4 온도 제어 설정";
            // 
            // tlp_Recipe_Step_Set_Temp
            // 
            this.tlp_Recipe_Step_Set_Temp.ColumnCount = 1;
            this.tlp_Recipe_Step_Set_Temp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_Temp.Controls.Add(this.chb_Chamber_Work, 0, 2);
            this.tlp_Recipe_Step_Set_Temp.Controls.Add(this.chb_Chamber_Use, 0, 0);
            this.tlp_Recipe_Step_Set_Temp.Controls.Add(this.tlp_Recipe_Step_Set_Chamber_Temp, 0, 1);
            this.tlp_Recipe_Step_Set_Temp.Controls.Add(this.chb_Chiller_Work, 0, 7);
            this.tlp_Recipe_Step_Set_Temp.Controls.Add(this.tableLayoutPanel4, 0, 6);
            this.tlp_Recipe_Step_Set_Temp.Controls.Add(this.tlp_Recipe_Step_Set_Chiller_Temp, 0, 5);
            this.tlp_Recipe_Step_Set_Temp.Controls.Add(this.chb_Chiller_Use, 0, 4);
            this.tlp_Recipe_Step_Set_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_Temp.Location = new System.Drawing.Point(5, 25);
            this.tlp_Recipe_Step_Set_Temp.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_Temp.Name = "tlp_Recipe_Step_Set_Temp";
            this.tlp_Recipe_Step_Set_Temp.RowCount = 8;
            this.tlp_Recipe_Step_Set_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlp_Recipe_Step_Set_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlp_Recipe_Step_Set_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlp_Recipe_Step_Set_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 9F));
            this.tlp_Recipe_Step_Set_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlp_Recipe_Step_Set_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlp_Recipe_Step_Set_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlp_Recipe_Step_Set_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlp_Recipe_Step_Set_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Recipe_Step_Set_Temp.Size = new System.Drawing.Size(245, 240);
            this.tlp_Recipe_Step_Set_Temp.TabIndex = 0;
            // 
            // chb_Chamber_Work
            // 
            this.chb_Chamber_Work.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Chamber_Work.Enabled = false;
            this.chb_Chamber_Work.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Chamber_Work.Location = new System.Drawing.Point(20, 65);
            this.chb_Chamber_Work.Margin = new System.Windows.Forms.Padding(20, 1, 1, 1);
            this.chb_Chamber_Work.Name = "chb_Chamber_Work";
            this.chb_Chamber_Work.Size = new System.Drawing.Size(224, 30);
            this.chb_Chamber_Work.TabIndex = 44;
            this.chb_Chamber_Work.Text = "Chamber 온도 동기화";
            this.chb_Chamber_Work.UseVisualStyleBackColor = true;
            this.chb_Chamber_Work.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // chb_Chamber_Use
            // 
            this.chb_Chamber_Use.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Chamber_Use.Enabled = false;
            this.chb_Chamber_Use.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Chamber_Use.Location = new System.Drawing.Point(5, 1);
            this.chb_Chamber_Use.Margin = new System.Windows.Forms.Padding(5, 1, 30, 1);
            this.chb_Chamber_Use.Name = "chb_Chamber_Use";
            this.chb_Chamber_Use.Size = new System.Drawing.Size(210, 30);
            this.chb_Chamber_Use.TabIndex = 1;
            this.chb_Chamber_Use.Text = "Chamber 동작 사용 설정";
            this.chb_Chamber_Use.UseVisualStyleBackColor = true;
            this.chb_Chamber_Use.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // tlp_Recipe_Step_Set_Chamber_Temp
            // 
            this.tlp_Recipe_Step_Set_Chamber_Temp.ColumnCount = 3;
            this.tlp_Recipe_Step_Set_Chamber_Temp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Recipe_Step_Set_Chamber_Temp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_Chamber_Temp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Recipe_Step_Set_Chamber_Temp.Controls.Add(this.lb_T_Chamber_Temp, 0, 0);
            this.tlp_Recipe_Step_Set_Chamber_Temp.Controls.Add(this.nud_Chamber_Temp, 1, 0);
            this.tlp_Recipe_Step_Set_Chamber_Temp.Controls.Add(this.lb_T_Chamber_Temp_Unit, 2, 0);
            this.tlp_Recipe_Step_Set_Chamber_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_Chamber_Temp.Location = new System.Drawing.Point(0, 32);
            this.tlp_Recipe_Step_Set_Chamber_Temp.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_Chamber_Temp.Name = "tlp_Recipe_Step_Set_Chamber_Temp";
            this.tlp_Recipe_Step_Set_Chamber_Temp.RowCount = 1;
            this.tlp_Recipe_Step_Set_Chamber_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_Chamber_Temp.Size = new System.Drawing.Size(245, 32);
            this.tlp_Recipe_Step_Set_Chamber_Temp.TabIndex = 34;
            // 
            // lb_T_Chamber_Temp
            // 
            this.lb_T_Chamber_Temp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Chamber_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Chamber_Temp.Enabled = false;
            this.lb_T_Chamber_Temp.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Chamber_Temp.Location = new System.Drawing.Point(20, 1);
            this.lb_T_Chamber_Temp.Margin = new System.Windows.Forms.Padding(20, 1, 1, 1);
            this.lb_T_Chamber_Temp.Name = "lb_T_Chamber_Temp";
            this.lb_T_Chamber_Temp.Size = new System.Drawing.Size(99, 30);
            this.lb_T_Chamber_Temp.TabIndex = 36;
            this.lb_T_Chamber_Temp.Text = "목표 온도 :";
            this.lb_T_Chamber_Temp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nud_Chamber_Temp
            // 
            this.nud_Chamber_Temp.DecimalPlaces = 1;
            this.nud_Chamber_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Chamber_Temp.Enabled = false;
            this.nud_Chamber_Temp.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.nud_Chamber_Temp.Location = new System.Drawing.Point(121, 1);
            this.nud_Chamber_Temp.Margin = new System.Windows.Forms.Padding(1);
            this.nud_Chamber_Temp.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nud_Chamber_Temp.Name = "nud_Chamber_Temp";
            this.nud_Chamber_Temp.Size = new System.Drawing.Size(73, 34);
            this.nud_Chamber_Temp.TabIndex = 31;
            this.nud_Chamber_Temp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Chamber_Temp_Unit
            // 
            this.lb_T_Chamber_Temp_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Chamber_Temp_Unit.Location = new System.Drawing.Point(195, 0);
            this.lb_T_Chamber_Temp_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Chamber_Temp_Unit.Name = "lb_T_Chamber_Temp_Unit";
            this.lb_T_Chamber_Temp_Unit.Size = new System.Drawing.Size(30, 24);
            this.lb_T_Chamber_Temp_Unit.TabIndex = 33;
            this.lb_T_Chamber_Temp_Unit.Text = "(℃)";
            this.lb_T_Chamber_Temp_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chb_Chiller_Work
            // 
            this.chb_Chiller_Work.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Chiller_Work.Enabled = false;
            this.chb_Chiller_Work.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Chiller_Work.Location = new System.Drawing.Point(20, 202);
            this.chb_Chiller_Work.Margin = new System.Windows.Forms.Padding(20, 1, 1, 1);
            this.chb_Chiller_Work.Name = "chb_Chiller_Work";
            this.chb_Chiller_Work.Size = new System.Drawing.Size(224, 37);
            this.chb_Chiller_Work.TabIndex = 45;
            this.chb_Chiller_Work.Text = "Chiller 온도 동기화";
            this.chb_Chiller_Work.UseVisualStyleBackColor = true;
            this.chb_Chiller_Work.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel4.Controls.Add(this.lb_T_Chiller_LPM_Unit, 2, 0);
            this.tableLayoutPanel4.Controls.Add(this.nud_Chiller_LPM, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.lb_T_Chiller_LPM, 0, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 169);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(245, 32);
            this.tableLayoutPanel4.TabIndex = 47;
            // 
            // lb_T_Chiller_LPM_Unit
            // 
            this.lb_T_Chiller_LPM_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Chiller_LPM_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Chiller_LPM_Unit.Location = new System.Drawing.Point(195, 0);
            this.lb_T_Chiller_LPM_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Chiller_LPM_Unit.Name = "lb_T_Chiller_LPM_Unit";
            this.lb_T_Chiller_LPM_Unit.Size = new System.Drawing.Size(50, 32);
            this.lb_T_Chiller_LPM_Unit.TabIndex = 5;
            this.lb_T_Chiller_LPM_Unit.Text = "(LPM)";
            this.lb_T_Chiller_LPM_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Chiller_LPM
            // 
            this.nud_Chiller_LPM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Chiller_LPM.Enabled = false;
            this.nud_Chiller_LPM.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.nud_Chiller_LPM.Location = new System.Drawing.Point(121, 1);
            this.nud_Chiller_LPM.Margin = new System.Windows.Forms.Padding(1);
            this.nud_Chiller_LPM.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nud_Chiller_LPM.Name = "nud_Chiller_LPM";
            this.nud_Chiller_LPM.Size = new System.Drawing.Size(73, 34);
            this.nud_Chiller_LPM.TabIndex = 33;
            this.nud_Chiller_LPM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Chiller_LPM
            // 
            this.lb_T_Chiller_LPM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Chiller_LPM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Chiller_LPM.Enabled = false;
            this.lb_T_Chiller_LPM.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Chiller_LPM.Location = new System.Drawing.Point(20, 1);
            this.lb_T_Chiller_LPM.Margin = new System.Windows.Forms.Padding(20, 1, 1, 1);
            this.lb_T_Chiller_LPM.Name = "lb_T_Chiller_LPM";
            this.lb_T_Chiller_LPM.Size = new System.Drawing.Size(99, 30);
            this.lb_T_Chiller_LPM.TabIndex = 41;
            this.lb_T_Chiller_LPM.Text = "목표 유량 :";
            this.lb_T_Chiller_LPM.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tlp_Recipe_Step_Set_Chiller_Temp
            // 
            this.tlp_Recipe_Step_Set_Chiller_Temp.ColumnCount = 3;
            this.tlp_Recipe_Step_Set_Chiller_Temp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Recipe_Step_Set_Chiller_Temp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_Chiller_Temp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Recipe_Step_Set_Chiller_Temp.Controls.Add(this.lb_T_Chiller_Temp_Unit, 2, 0);
            this.tlp_Recipe_Step_Set_Chiller_Temp.Controls.Add(this.nud_Chiller_Temp, 1, 0);
            this.tlp_Recipe_Step_Set_Chiller_Temp.Controls.Add(this.lb_T_Chiller_Temp, 0, 0);
            this.tlp_Recipe_Step_Set_Chiller_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Recipe_Step_Set_Chiller_Temp.Location = new System.Drawing.Point(0, 137);
            this.tlp_Recipe_Step_Set_Chiller_Temp.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Recipe_Step_Set_Chiller_Temp.Name = "tlp_Recipe_Step_Set_Chiller_Temp";
            this.tlp_Recipe_Step_Set_Chiller_Temp.RowCount = 1;
            this.tlp_Recipe_Step_Set_Chiller_Temp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Recipe_Step_Set_Chiller_Temp.Size = new System.Drawing.Size(245, 32);
            this.tlp_Recipe_Step_Set_Chiller_Temp.TabIndex = 43;
            // 
            // lb_T_Chiller_Temp_Unit
            // 
            this.lb_T_Chiller_Temp_Unit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Chiller_Temp_Unit.ForeColor = System.Drawing.Color.Gray;
            this.lb_T_Chiller_Temp_Unit.Location = new System.Drawing.Point(195, 0);
            this.lb_T_Chiller_Temp_Unit.Margin = new System.Windows.Forms.Padding(0);
            this.lb_T_Chiller_Temp_Unit.Name = "lb_T_Chiller_Temp_Unit";
            this.lb_T_Chiller_Temp_Unit.Size = new System.Drawing.Size(50, 32);
            this.lb_T_Chiller_Temp_Unit.TabIndex = 32;
            this.lb_T_Chiller_Temp_Unit.Text = "(℃)";
            this.lb_T_Chiller_Temp_Unit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_Chiller_Temp
            // 
            this.nud_Chiller_Temp.DecimalPlaces = 1;
            this.nud_Chiller_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Chiller_Temp.Enabled = false;
            this.nud_Chiller_Temp.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.nud_Chiller_Temp.Location = new System.Drawing.Point(121, 1);
            this.nud_Chiller_Temp.Margin = new System.Windows.Forms.Padding(1);
            this.nud_Chiller_Temp.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nud_Chiller_Temp.Name = "nud_Chiller_Temp";
            this.nud_Chiller_Temp.Size = new System.Drawing.Size(73, 34);
            this.nud_Chiller_Temp.TabIndex = 32;
            this.nud_Chiller_Temp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Chiller_Temp
            // 
            this.lb_T_Chiller_Temp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Chiller_Temp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Chiller_Temp.Enabled = false;
            this.lb_T_Chiller_Temp.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Chiller_Temp.Location = new System.Drawing.Point(20, 1);
            this.lb_T_Chiller_Temp.Margin = new System.Windows.Forms.Padding(20, 1, 1, 1);
            this.lb_T_Chiller_Temp.Name = "lb_T_Chiller_Temp";
            this.lb_T_Chiller_Temp.Size = new System.Drawing.Size(99, 30);
            this.lb_T_Chiller_Temp.TabIndex = 40;
            this.lb_T_Chiller_Temp.Text = "목표 온도 :";
            this.lb_T_Chiller_Temp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chb_Chiller_Use
            // 
            this.chb_Chiller_Use.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Chiller_Use.Enabled = false;
            this.chb_Chiller_Use.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Chiller_Use.Location = new System.Drawing.Point(5, 106);
            this.chb_Chiller_Use.Margin = new System.Windows.Forms.Padding(5, 1, 30, 1);
            this.chb_Chiller_Use.Name = "chb_Chiller_Use";
            this.chb_Chiller_Use.Size = new System.Drawing.Size(210, 30);
            this.chb_Chiller_Use.TabIndex = 2;
            this.chb_Chiller_Use.Text = "Chiller 온도 사용 설정";
            this.chb_Chiller_Use.UseVisualStyleBackColor = true;
            this.chb_Chiller_Use.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // frmRecipe
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1684, 1011);
            this.Controls.Add(this.tlp_RecipeBase);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1700, 1038);
            this.Name = "frmRecipe";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "ABTProV2 - Test Schedule Management";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmRecipe_Load);
            this.tlp_RecipeBase.ResumeLayout(false);
            this.spc_Recipe.Panel1.ResumeLayout(false);
            this.spc_Recipe.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spc_Recipe)).EndInit();
            this.spc_Recipe.ResumeLayout(false);
            this.grb_Recipe_List.ResumeLayout(false);
            this.tlp_ScheduleList.ResumeLayout(false);
            this.grb_Group_List.ResumeLayout(false);
            this.grb_Group_List.PerformLayout();
            this.tlp_Group_Cmd.ResumeLayout(false);
            this.grb_Schedule_List.ResumeLayout(false);
            this.grb_Schedule_List.PerformLayout();
            this.tlp_Schedule_Cmd.ResumeLayout(false);
            this.grb_Recipe_Detail.ResumeLayout(false);
            this.tlp_Recipe_Detail.ResumeLayout(false);
            this.grb_Recipe_Safty.ResumeLayout(false);
            this.tlp_Recipe_Safety.ResumeLayout(false);
            this.grb_Recipe_Safty_CAN.ResumeLayout(false);
            this.tlp_Recipe_Safety_CAN.ResumeLayout(false);
            this.grb_Recipe_Safty_Main.ResumeLayout(false);
            this.grb_Recipe_Safty_Main.PerformLayout();
            this.tlp_Recipe_Step_Cmd.ResumeLayout(false);
            this.grb_Recipe_Step.ResumeLayout(false);
            this.tlp_Recipe_Step_Edit.ResumeLayout(false);
            this.grb_Recipe_Edit.ResumeLayout(false);
            this.tlp_Recipe_Step_Set.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.grb_Recipe_Step_Safety.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Temp_Upper)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Temp_Lower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Capa_Upper)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Capa_Lower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Volt_Lower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Curr_Lower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Volt_Upper)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Step_Safety_Curr_Upper)).EndInit();
            this.grb_Recipe_Step_Logging.ResumeLayout(false);
            this.tlp_Recipe_Step_Cycle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Logging_Time)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cycle_Cnt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Logging_Time_Temp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Logging_Time_Volt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Logging_Time_Curr)).EndInit();
            this.grb_Recipe_Step_Mode.ResumeLayout(false);
            this.grb_Recipe_Step_Set.ResumeLayout(false);
            this.tlp_Recipe_Step_Set_Pattern.ResumeLayout(false);
            this.tlp_Recipe_Step_Set_Mode.ResumeLayout(false);
            this.grb_Recipe_Step_Set_Charger.ResumeLayout(false);
            this.tlp_Recipe_Step_Set_Charger.ResumeLayout(false);
            this.tlp_Work_Layout_CC.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Work_CC)).EndInit();
            this.tlp_Work_Layout_CV.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Work_CV)).EndInit();
            this.tlp_Work_Layout_CR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Work_CR)).EndInit();
            this.tlp_Work_Layout_CP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Work_CP)).EndInit();
            this.grb_Recipe_Step_Set_ACIA.ResumeLayout(false);
            this.tlp_ACIA_Base.ResumeLayout(false);
            this.tlp_Recipe_ACIA_Type.ResumeLayout(false);
            this.tlp_Recipe_ACIA_Type.PerformLayout();
            this.pn_ACIA_Set_Base.ResumeLayout(false);
            this.tlp_Recipe_Step_Set_MxZ.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_MxZ_Start_Delay)).EndInit();
            this.tlp_Recipe_Step_Set_MBT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_MBT_End_Freq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_MBT_Start_Freq)).EndInit();
            this.grb_Recipe_Step_AUX_CAN.ResumeLayout(false);
            this.tlp_External_Base.ResumeLayout(false);
            this.tlp_External_AUX.ResumeLayout(false);
            this.tlp_External_CAN_Base.ResumeLayout(false);
            this.tlp_External_CAN_Power.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_CAN_Volt)).EndInit();
            this.tlp_Recipe_Edit_Cmd.ResumeLayout(false);
            this.tlp_Recipe_CutOff_Temp.ResumeLayout(false);
            this.grb_Recipe_Step_Cutoff.ResumeLayout(false);
            this.tlp_Recipe_Step_Set_CutOff.ResumeLayout(false);
            this.pn_Recipe_Step_Set_CutOff_ETC.ResumeLayout(false);
            this.pn_Recipe_Step_Set_CutOff_ETC.PerformLayout();
            this.tlp_Recipe_Step_Set_CutOff_Power.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Power)).EndInit();
            this.tlp_Recipe_Step_Set_CutOff_Watt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Watt)).EndInit();
            this.tlp_Recipe_Step_Set_CutOff_DOD_SOC.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_SOC_DOD_Per)).EndInit();
            this.tlp_Recipe_Step_Set_CutOff_Capa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Capacity)).EndInit();
            this.tlp_Recipe_Step_Set_CutOff_Time.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Time_Sec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Time_Hour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Time_Min)).EndInit();
            this.tlp_Recipe_Step_Set_CutOff_Curr.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Curr)).EndInit();
            this.tlp_Recipe_Step_Set_CutOff_Volt_High.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Volt_Lower)).EndInit();
            this.tlp_Recipe_Step_Set_CutOff_Volt_Low.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_Volt_Upper)).EndInit();
            this.tlp_Recipe_Step_Set_CutOff_CVTime.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_CVTime_Sec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_CVTime_Hour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Cut_CVTime_Min)).EndInit();
            this.grb_Recipe_Step_Temp.ResumeLayout(false);
            this.tlp_Recipe_Step_Set_Temp.ResumeLayout(false);
            this.tlp_Recipe_Step_Set_Chamber_Temp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Chamber_Temp)).EndInit();
            this.tableLayoutPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Chiller_LPM)).EndInit();
            this.tlp_Recipe_Step_Set_Chiller_Temp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Chiller_Temp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_RecipeBase;
        private System.Windows.Forms.GroupBox grb_Schedule_List;
        private System.Windows.Forms.GroupBox grb_Group_List;
        private System.Windows.Forms.Button bt_Group_Edit;
        private System.Windows.Forms.Button bt_Group_Del;
        private System.Windows.Forms.Button bt_Group_New;
        private System.Windows.Forms.TableLayoutPanel tlp_Group_Cmd;
        private System.Windows.Forms.TableLayoutPanel tlp_Schedule_Cmd;
        private System.Windows.Forms.Button bt_Schedule_Edit;
        private System.Windows.Forms.Button bt_Schedule_New;
        private System.Windows.Forms.Button bt_Schedule_Del;
        private System.Windows.Forms.ListView lv_Recipe_Group;
        private System.Windows.Forms.ColumnHeader lv_Header_Grb_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Grb_Name;
        private System.Windows.Forms.GroupBox grb_Recipe_List;
        private System.Windows.Forms.GroupBox grb_Recipe_Detail;
        private System.Windows.Forms.GroupBox grb_Recipe_Edit;
        private System.Windows.Forms.GroupBox grb_Recipe_Step;
        private System.Windows.Forms.GroupBox grb_Recipe_Safty;
        private System.Windows.Forms.ListView lv_Recipe_Safty;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Type;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Min;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Range;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Max;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Use;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Edit;
        private System.Windows.Forms.Button bt_Step_Det_Del;
        private System.Windows.Forms.Button bt_Step_Det_Ins;
        private System.Windows.Forms.Button bt_Step_Det_Up;
        private System.Windows.Forms.Button bt_Step_Det_Dn;
        private System.Windows.Forms.ListView lv_Recipe_Step;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Type;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Mode;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Cond;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_CutOff;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Logging;
        private System.Windows.Forms.GroupBox grb_Recipe_Step_Set;
        private System.Windows.Forms.GroupBox grb_Recipe_Step_Cutoff;
        private System.Windows.Forms.GroupBox grb_Recipe_Step_Logging;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Edit_Cmd;
        private System.Windows.Forms.Button bt_Step_Set_Init;
        private System.Windows.Forms.Button bt_Step_Set_Accept;
        private System.Windows.Forms.GroupBox grb_Recipe_Step_Mode;
        private System.Windows.Forms.ListView lv_Recipe_Schedule;
        private System.Windows.Forms.ColumnHeader lv_Header_Sch_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Sch_Name;
        private System.Windows.Forms.Panel pn_Company_CI;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_Mode;
        private System.Windows.Forms.GroupBox grb_Recipe_Step_Set_Charger;
        private System.Windows.Forms.GroupBox grb_Recipe_Step_Set_ACIA;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Cycle;
        private System.Windows.Forms.CheckBox chb_Cycle_Cnt;
        private System.Windows.Forms.CheckBox chb_Logging_Time;
        private System.Windows.Forms.Label lb_Cycle_Cnt_Unit;
        private System.Windows.Forms.Label lb_Logging_Time_Unit;
        private System.Windows.Forms.Label lb_T_Cut_SOC_DOD_Step_Unit;
        private System.Windows.Forms.Label lb_T_Cut_Capacity_Unit;
        private System.Windows.Forms.Label lb_T_Cut_Hour_Unit;
        private System.Windows.Forms.Label lb_T_Cut_Curr_Unit;
        private System.Windows.Forms.Label lb_T_Cut_Volt_Unit_Upper_02;
        private System.Windows.Forms.CheckBox chb_Cut_SOC_DOD;
        private System.Windows.Forms.CheckBox chb_Cut_Capacity;
        private System.Windows.Forms.CheckBox chb_Cut_Time;
        private System.Windows.Forms.CheckBox chb_Cut_Curr;
        private System.Windows.Forms.CheckBox chb_Cut_Volt;
        private System.Windows.Forms.Label lb_T_Cut_Sec_Unit;
        private System.Windows.Forms.Label lb_T_Cut_Min_Unit;
        private System.Windows.Forms.Label lb_T_Cut_SOC_DOD_Per_Unit;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_Charger;
        private System.Windows.Forms.Label lb_T_Work_Pattern;
        private System.Windows.Forms.Label lb_T_Work_CC;
        private System.Windows.Forms.Label lb_T_Work_CV;
        private System.Windows.Forms.Label lb_T_Work_Mode;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_MBT;
        private System.Windows.Forms.Button bt_Pattern_Load;
        private System.Windows.Forms.Label lb_T_Work_CC_Unit;
        private System.Windows.Forms.Label lb_T_Work_CV_Unit;
        private System.Windows.Forms.ComboBox cb_Step_Mode;
        private System.Windows.Forms.ComboBox cb_MBT_Delay;
        private System.Windows.Forms.ComboBox cb_MBT_Density;
        private System.Windows.Forms.ComboBox cb_MBT_Range;
        private System.Windows.Forms.Label lb_T_MBT_Delay;
        private System.Windows.Forms.Label lb_T_MBT_Density;
        private System.Windows.Forms.Label lb_T_MBT_Range;
        private System.Windows.Forms.Label lb_T_MBT_End_Freq;
        private System.Windows.Forms.Label lb_T_MBT_Start_Freq;
        private System.Windows.Forms.Label lb_T_MBT_Start_Signal_Unit;
        private System.Windows.Forms.TextBox txt_Safty_Input;
        private System.Windows.Forms.TextBox txt_Group_Input;
        private System.Windows.Forms.TextBox txt_Schedule_Input;
        private System.Windows.Forms.SplitContainer spc_Recipe;
        private System.Windows.Forms.Label lb_T_Work_CR;
        private System.Windows.Forms.Label lb_T_Work_CP;
        private System.Windows.Forms.Label lb_T_Work_CR_Unit;
        private System.Windows.Forms.Label lb_T_Work_CP_Unit;
        private System.Windows.Forms.NumericUpDown nud_Work_CR;
        private System.Windows.Forms.NumericUpDown nud_Work_CP;
        private System.Windows.Forms.NumericUpDown nud_Work_CC;
        private System.Windows.Forms.NumericUpDown nud_Work_CV;
        private System.Windows.Forms.NumericUpDown nud_Cut_SOC_DOD_Per;
        private System.Windows.Forms.NumericUpDown nud_Cut_Capacity;
        private System.Windows.Forms.NumericUpDown nud_Cut_Time_Sec;
        private System.Windows.Forms.NumericUpDown nud_Cut_Time_Min;
        private System.Windows.Forms.NumericUpDown nud_Cut_Time_Hour;
        private System.Windows.Forms.NumericUpDown nud_Cut_Curr;
        private System.Windows.Forms.NumericUpDown nud_Cut_Volt_Upper;
        private System.Windows.Forms.NumericUpDown nud_MBT_Start_Freq;
        private System.Windows.Forms.NumericUpDown nud_Logging_Time;
        private System.Windows.Forms.NumericUpDown nud_Cycle_Cnt;
        private System.Windows.Forms.ComboBox cb_Cut_SOC_DOD_Step;
        private System.Windows.Forms.Button bt_Schedule_Copy;
        private System.Windows.Forms.Button bt_Group_Copy;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set;
        private System.Windows.Forms.Label lb_Work_Pattern;
        private System.Windows.Forms.RadioButton rdb_MxZ;
        private System.Windows.Forms.RadioButton rdb_MBT;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_ACIA_Type;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_MxZ;
        private System.Windows.Forms.ComboBox cb_MxZ_Delay;
        private System.Windows.Forms.ComboBox cb_MxZ_Density;
        private System.Windows.Forms.ComboBox cb_MxZ_Range_Freq;
        private System.Windows.Forms.ComboBox cb_MxZ_Current;
        private System.Windows.Forms.NumericUpDown nud_MxZ_Start_Delay;
        private System.Windows.Forms.Label lb_T_MxZ_Start_Delay_Unit;
        private System.Windows.Forms.Label lb_T_MxZ_Delay;
        private System.Windows.Forms.Label lb_T_MxZ_Density;
        private System.Windows.Forms.Label lb_T_MxZ_Range;
        private System.Windows.Forms.Label lb_T_MxZ_Current;
        private System.Windows.Forms.Label lb_T_MxZ_Start_Delay;
        private System.Windows.Forms.ComboBox cb_MBT_Skip_Cycle;
        private System.Windows.Forms.Label lb_T_MBT_SkipCycle;
        private System.Windows.Forms.NumericUpDown nud_MBT_End_Freq;
        private System.Windows.Forms.Label lb_T_MBT_End_Signal_Unit;
        private System.Windows.Forms.ComboBox cb_MxZ_Single_Freq;
        private System.Windows.Forms.Label lb_T_MxZ_Single;
        private System.Windows.Forms.Label lb_T_MxZ_Range_Unit;
        private System.Windows.Forms.Label lb_T_MxZ_Delay_Unit;
        private System.Windows.Forms.Label lb_T_MxZ_Current_Unit;
        private System.Windows.Forms.Label lb_T_MxZ_Single_Unit;
        private System.Windows.Forms.Label lb_T_MBT_Cycle_Unit;
        private System.Windows.Forms.Label lb_T_MBT_Delay_Unit;
        private System.Windows.Forms.Label lb_T_MBT_Range_Unit;
        private System.Windows.Forms.TableLayoutPanel tlp_ScheduleList;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Detail;
        private System.Windows.Forms.CheckBox chb_ACIA_Use;
        private System.Windows.Forms.NumericUpDown nud_Logging_Time_Volt;
        private System.Windows.Forms.CheckBox chb_Logging_Time_Volt;
        private System.Windows.Forms.Label lb_Logging_Time_Temp_Unit;
        private System.Windows.Forms.NumericUpDown nud_Logging_Time_Temp;
        private System.Windows.Forms.GroupBox grb_Recipe_Step_AUX_CAN;
        private System.Windows.Forms.TableLayoutPanel tlp_External_CAN_Base;
        private System.Windows.Forms.Button bt_Ext_CAN;
        private System.Windows.Forms.Button bt_Ext_AUX;
        private System.Windows.Forms.CheckBox chb_CAN_Use;
        private System.Windows.Forms.CheckBox chb_AUX_Use;
        private System.Windows.Forms.ComboBox cb_Move_Step_SOC_DOD;
        private System.Windows.Forms.ComboBox cb_Move_Step_Capa;
        private System.Windows.Forms.ComboBox cb_Move_Step_Time;
        private System.Windows.Forms.ComboBox cb_Move_Step_Curr;
        private System.Windows.Forms.ComboBox cb_Move_Step_Volt;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Move;
        private System.Windows.Forms.RadioButton rdb_SOC;
        private System.Windows.Forms.RadioButton rdb_DOD;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Cmd;
        private System.Windows.Forms.Button bt_Step_Det_Edit;
        private System.Windows.Forms.Button bt_Step_Det_Init;
        private System.Windows.Forms.Button bt_Step_Det_Save;
        private System.Windows.Forms.TableLayoutPanel tlp_ACIA_Base;
        private System.Windows.Forms.Panel pn_ACIA_Set_Base;
        private System.Windows.Forms.Label lb_Logging_Time_Curr_Unit;
        private System.Windows.Forms.CheckBox chb_Logging_Time_Curr;
        private System.Windows.Forms.Label lb_Logging_Time_Volt_Unit;
        private System.Windows.Forms.CheckBox chb_Logging_Time_Temp;
        private System.Windows.Forms.NumericUpDown nud_Logging_Time_Curr;
        private System.Windows.Forms.Label lb_T_Cut_Volt_Unit_Upper_01;
        private System.Windows.Forms.NumericUpDown nud_Cut_Volt_Lower;
        private System.Windows.Forms.Label lb_T_Cut_Volt_Unit_Lower_02;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff;
        private System.Windows.Forms.Label lb_T_Cut_Volt_Unit_Lower_01;
        private System.Windows.Forms.ComboBox cb_Move_Step_CV_Time;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff_Power;
        private System.Windows.Forms.Label lb_T_Cut_Power_Unit;
        private System.Windows.Forms.NumericUpDown nud_Cut_Power;
        private System.Windows.Forms.ComboBox cb_Move_Step_Power;
        private System.Windows.Forms.CheckBox chb_Cut_CV_Time;
        private System.Windows.Forms.ComboBox cb_Move_Step_Watt;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff_Watt;
        private System.Windows.Forms.Label lb_T_Cut_Watt_Unit;
        private System.Windows.Forms.NumericUpDown nud_Cut_Watt;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff_DOD_SOC;
        private System.Windows.Forms.CheckBox chb_Cut_Power;
        private System.Windows.Forms.CheckBox chb_Cut_Watt;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff_Capa;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff_Time;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff_Curr;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff_Volt_High;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff_Volt_Low;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_CutOff_CVTime;
        private System.Windows.Forms.Label lb_T_Cut_CVTime_Sec_Unit;
        private System.Windows.Forms.NumericUpDown nud_Cut_CVTime_Sec;
        private System.Windows.Forms.NumericUpDown nud_Cut_CVTime_Hour;
        private System.Windows.Forms.Label lb_T_Cut_CVTime_Min_Unit;
        private System.Windows.Forms.Label lb_T_Cut_CVTime_Hour_Unit;
        private System.Windows.Forms.NumericUpDown nud_Cut_CVTime_Min;
        private System.Windows.Forms.Panel pn_Recipe_Step_Set_CutOff_ETC;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_Pattern;
        private System.Windows.Forms.ComboBox cb_Step_Type;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_CutOff_Temp;
        private System.Windows.Forms.GroupBox grb_Recipe_Step_Temp;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_Temp;
        private System.Windows.Forms.Label lb_T_Chamber_Temp_Unit;
        private System.Windows.Forms.CheckBox chb_Chamber_Use;
        private System.Windows.Forms.NumericUpDown nud_Chamber_Temp;
        private System.Windows.Forms.CheckBox chb_Chiller_Use;
        private System.Windows.Forms.NumericUpDown nud_Chiller_Temp;
        private System.Windows.Forms.Label lb_T_Chiller_Temp_Unit;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_Chamber_Temp;
        private System.Windows.Forms.Label lb_T_Chamber_Temp;
        private System.Windows.Forms.CheckBox chb_Chiller_Work;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Step_Set_Chiller_Temp;
        private System.Windows.Forms.Label lb_T_Chiller_Temp;
        private System.Windows.Forms.CheckBox chb_Chamber_Work;
        private System.Windows.Forms.Button bt_Logging_Set;
        private System.Windows.Forms.TableLayoutPanel tlp_External_AUX;
        private System.Windows.Forms.TableLayoutPanel tlp_External_Base;
        private System.Windows.Forms.CheckBox chb_PS_Use;
        private System.Windows.Forms.TableLayoutPanel tlp_External_CAN_Power;
        private System.Windows.Forms.NumericUpDown nud_CAN_Volt;
        private System.Windows.Forms.Label lb_T_CAN_Volt_Unit;
        private System.Windows.Forms.Label lb_T_CAN_Volt;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox grb_Recipe_Step_Safety;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lb_T_Step_Safety_Curr_Unit;
        private System.Windows.Forms.CheckBox chb_Step_Safety_Volt;
        private System.Windows.Forms.Label lb_T_Step_Safety_Volt_Unit;
        private System.Windows.Forms.NumericUpDown nud_Step_Safety_Curr_Upper;
        private System.Windows.Forms.CheckBox chb_Step_Safety_Curr;
        private System.Windows.Forms.NumericUpDown nud_Step_Safety_Volt_Upper;
        private System.Windows.Forms.NumericUpDown nud_Step_Safety_Volt_Lower;
        private System.Windows.Forms.Label lb_T_Step_Safety_Temp_Range;
        private System.Windows.Forms.Label lb_T_Step_Safety_Capa_Range;
        private System.Windows.Forms.NumericUpDown nud_Step_Safety_Curr_Lower;
        private System.Windows.Forms.Label lb_T_Step_Safety_Curr_Range;
        private System.Windows.Forms.Label lb_T_Step_Safety_Volt_Range;
        private System.Windows.Forms.CheckBox chb_Step_Safety_Temp;
        private System.Windows.Forms.NumericUpDown nud_Step_Safety_Temp_Lower;
        private System.Windows.Forms.NumericUpDown nud_Step_Safety_Temp_Upper;
        private System.Windows.Forms.Label lb_T_Step_Safety_Temp_Unit;
        private System.Windows.Forms.CheckBox chb_Step_Safety_Capa;
        private System.Windows.Forms.NumericUpDown nud_Step_Safety_Capa_Lower;
        private System.Windows.Forms.NumericUpDown nud_Step_Safety_Capa_Upper;
        private System.Windows.Forms.Label lb_T_Step_Safety_Capa_Unit;
        private System.Windows.Forms.GroupBox grb_Recipe_Safty_Main;
        private System.Windows.Forms.GroupBox grb_Recipe_Safty_CAN;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Safety_CAN;
        private System.Windows.Forms.Button bt_Safety_CAN_MDBC_Load;
        private System.Windows.Forms.Label lb_V_Safety_CAN_File;
        private System.Windows.Forms.Label lb_T_Safety_CAN_File;
        private System.Windows.Forms.TableLayoutPanel tlp_Recipe_Safety;
        private System.Windows.Forms.TableLayoutPanel tlp_Work_Layout_CC;
        private System.Windows.Forms.TableLayoutPanel tlp_Work_Layout_CV;
        private System.Windows.Forms.TableLayoutPanel tlp_Work_Layout_CR;
        private System.Windows.Forms.TableLayoutPanel tlp_Work_Layout_CP;
        private System.Windows.Forms.CheckBox chb_Source_Volt_AUX;
        private System.Windows.Forms.CheckBox chb_Source_Volt_BMS;
        private System.Windows.Forms.CheckBox chb_Source_Current_BMS;
        private System.Windows.Forms.CheckBox chb_Source_Power_BMS;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label lb_T_Chiller_LPM_Unit;
        private System.Windows.Forms.NumericUpDown nud_Chiller_LPM;
        private System.Windows.Forms.Label lb_T_Chiller_LPM;
    }
}