namespace ABT
{
    partial class frmRecipe_List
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRecipe_List));
            this.tlp_Base = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_Schedule_Info = new System.Windows.Forms.TableLayoutPanel();
            this.lb_Sel_Recipe_Name = new System.Windows.Forms.Label();
            this.bt_Sel_Cancel = new System.Windows.Forms.Button();
            this.lb_Sel_Schedule_Title = new System.Windows.Forms.Label();
            this.bt_Sel_Ok = new System.Windows.Forms.Button();
            this.lb_Splite = new System.Windows.Forms.Label();
            this.tlp_List_Area = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Detail = new System.Windows.Forms.GroupBox();
            this.tlp_Schedule_Info_Det = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Detail_Safty = new System.Windows.Forms.GroupBox();
            this.lv_Recipe_Safty = new System.Windows.Forms.ListView();
            this.lv_Header_Safty_Use = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Min = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Range = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Max = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grb_Detail_Step = new System.Windows.Forms.GroupBox();
            this.lv_Recipe_Step = new System.Windows.Forms.ListView();
            this.lv_Header_Step_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Mode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Cond = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_CutOff = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Logging = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Move = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grb_Schedule = new System.Windows.Forms.GroupBox();
            this.lv_Recipe_Schedule = new System.Windows.Forms.ListView();
            this.lv_Header_Sch_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Sch_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grb_Group = new System.Windows.Forms.GroupBox();
            this.lv_Recipe_Group = new System.Windows.Forms.ListView();
            this.lv_Header_Grb_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Grb_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_WorkInfo_File = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_WorkInfo_Check = new System.Windows.Forms.TableLayoutPanel();
            this.chb_File_Use_Sche = new System.Windows.Forms.CheckBox();
            this.chb_File_Use_Time = new System.Windows.Forms.CheckBox();
            this.chb_File_Use_Work = new System.Windows.Forms.CheckBox();
            this.chb_File_Use_UserInput = new System.Windows.Forms.CheckBox();
            this.tlp_WorkInfo_FileName = new System.Windows.Forms.TableLayoutPanel();
            this.txt_User_Input = new System.Windows.Forms.TextBox();
            this.lb_User_Input_Title = new System.Windows.Forms.Label();
            this.lb_File_Set_Info = new System.Windows.Forms.Label();
            this.tlp_WorkInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lb_Sel_Recipe_Title = new System.Windows.Forms.Label();
            this.lb_Work_Name = new System.Windows.Forms.Label();
            this.tlp_Base.SuspendLayout();
            this.tlp_Schedule_Info.SuspendLayout();
            this.tlp_List_Area.SuspendLayout();
            this.grb_Detail.SuspendLayout();
            this.tlp_Schedule_Info_Det.SuspendLayout();
            this.grb_Detail_Safty.SuspendLayout();
            this.grb_Detail_Step.SuspendLayout();
            this.grb_Schedule.SuspendLayout();
            this.grb_Group.SuspendLayout();
            this.tlp_WorkInfo_File.SuspendLayout();
            this.tlp_WorkInfo_Check.SuspendLayout();
            this.tlp_WorkInfo_FileName.SuspendLayout();
            this.tlp_WorkInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Base
            // 
            this.tlp_Base.ColumnCount = 1;
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.Controls.Add(this.tlp_Schedule_Info, 0, 1);
            this.tlp_Base.Controls.Add(this.lb_Splite, 0, 3);
            this.tlp_Base.Controls.Add(this.tlp_List_Area, 0, 5);
            this.tlp_Base.Controls.Add(this.tlp_WorkInfo_File, 0, 0);
            this.tlp_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Base.Name = "tlp_Base";
            this.tlp_Base.RowCount = 6;
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 2F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Base.Size = new System.Drawing.Size(1224, 798);
            this.tlp_Base.TabIndex = 4;
            // 
            // tlp_Schedule_Info
            // 
            this.tlp_Schedule_Info.ColumnCount = 4;
            this.tlp_Schedule_Info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Schedule_Info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Schedule_Info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Schedule_Info.Controls.Add(this.lb_Sel_Recipe_Name, 1, 0);
            this.tlp_Schedule_Info.Controls.Add(this.bt_Sel_Cancel, 3, 0);
            this.tlp_Schedule_Info.Controls.Add(this.lb_Sel_Schedule_Title, 0, 0);
            this.tlp_Schedule_Info.Controls.Add(this.bt_Sel_Ok, 2, 0);
            this.tlp_Schedule_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Schedule_Info.Location = new System.Drawing.Point(0, 80);
            this.tlp_Schedule_Info.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Schedule_Info.Name = "tlp_Schedule_Info";
            this.tlp_Schedule_Info.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_Schedule_Info.RowCount = 1;
            this.tlp_Schedule_Info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Info.Size = new System.Drawing.Size(1224, 40);
            this.tlp_Schedule_Info.TabIndex = 6;
            // 
            // lb_Sel_Recipe_Name
            // 
            this.lb_Sel_Recipe_Name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lb_Sel_Recipe_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_Sel_Recipe_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Sel_Recipe_Name.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Sel_Recipe_Name.Location = new System.Drawing.Point(130, 5);
            this.lb_Sel_Recipe_Name.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lb_Sel_Recipe_Name.Name = "lb_Sel_Recipe_Name";
            this.lb_Sel_Recipe_Name.Size = new System.Drawing.Size(849, 30);
            this.lb_Sel_Recipe_Name.TabIndex = 5;
            this.lb_Sel_Recipe_Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bt_Sel_Cancel
            // 
            this.bt_Sel_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bt_Sel_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Sel_Cancel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Sel_Cancel.Image = global::ABT.Properties.Resources.Cancel_16x16;
            this.bt_Sel_Cancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bt_Sel_Cancel.Location = new System.Drawing.Point(1104, 5);
            this.bt_Sel_Cancel.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.bt_Sel_Cancel.Name = "bt_Sel_Cancel";
            this.bt_Sel_Cancel.Size = new System.Drawing.Size(115, 30);
            this.bt_Sel_Cancel.TabIndex = 6;
            this.bt_Sel_Cancel.Text = "  닫기";
            this.bt_Sel_Cancel.UseVisualStyleBackColor = true;
            this.bt_Sel_Cancel.Click += new System.EventHandler(this.bt_Sel_Cancel_Click);
            // 
            // lb_Sel_Schedule_Title
            // 
            this.lb_Sel_Schedule_Title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Sel_Schedule_Title.Image = global::ABT.Properties.Resources.CheckBox_16x16;
            this.lb_Sel_Schedule_Title.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_Sel_Schedule_Title.Location = new System.Drawing.Point(10, 5);
            this.lb_Sel_Schedule_Title.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lb_Sel_Schedule_Title.Name = "lb_Sel_Schedule_Title";
            this.lb_Sel_Schedule_Title.Size = new System.Drawing.Size(115, 30);
            this.lb_Sel_Schedule_Title.TabIndex = 5;
            this.lb_Sel_Schedule_Title.Text = "     선택 스케줄";
            this.lb_Sel_Schedule_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bt_Sel_Ok
            // 
            this.bt_Sel_Ok.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bt_Sel_Ok.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_Sel_Ok.Image = global::ABT.Properties.Resources.Apply_16x16;
            this.bt_Sel_Ok.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bt_Sel_Ok.Location = new System.Drawing.Point(984, 5);
            this.bt_Sel_Ok.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.bt_Sel_Ok.Name = "bt_Sel_Ok";
            this.bt_Sel_Ok.Size = new System.Drawing.Size(115, 30);
            this.bt_Sel_Ok.TabIndex = 5;
            this.bt_Sel_Ok.Text = "  확인";
            this.bt_Sel_Ok.UseVisualStyleBackColor = true;
            this.bt_Sel_Ok.Click += new System.EventHandler(this.bt_Sel_Ok_Click);
            // 
            // lb_Splite
            // 
            this.lb_Splite.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lb_Splite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Splite.Location = new System.Drawing.Point(3, 130);
            this.lb_Splite.Name = "lb_Splite";
            this.lb_Splite.Size = new System.Drawing.Size(1218, 2);
            this.lb_Splite.TabIndex = 3;
            // 
            // tlp_List_Area
            // 
            this.tlp_List_Area.ColumnCount = 3;
            this.tlp_List_Area.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 265F));
            this.tlp_List_Area.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 265F));
            this.tlp_List_Area.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_List_Area.Controls.Add(this.grb_Detail, 2, 0);
            this.tlp_List_Area.Controls.Add(this.grb_Schedule, 1, 0);
            this.tlp_List_Area.Controls.Add(this.grb_Group, 0, 0);
            this.tlp_List_Area.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_List_Area.Location = new System.Drawing.Point(0, 142);
            this.tlp_List_Area.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_List_Area.Name = "tlp_List_Area";
            this.tlp_List_Area.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_List_Area.RowCount = 1;
            this.tlp_List_Area.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_List_Area.Size = new System.Drawing.Size(1224, 656);
            this.tlp_List_Area.TabIndex = 6;
            // 
            // grb_Detail
            // 
            this.grb_Detail.Controls.Add(this.tlp_Schedule_Info_Det);
            this.grb_Detail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Detail.Location = new System.Drawing.Point(535, 5);
            this.grb_Detail.Margin = new System.Windows.Forms.Padding(0);
            this.grb_Detail.Name = "grb_Detail";
            this.grb_Detail.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Detail.Size = new System.Drawing.Size(684, 646);
            this.grb_Detail.TabIndex = 6;
            this.grb_Detail.TabStop = false;
            this.grb_Detail.Text = "스케줄 상세 정보";
            // 
            // tlp_Schedule_Info_Det
            // 
            this.tlp_Schedule_Info_Det.ColumnCount = 1;
            this.tlp_Schedule_Info_Det.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Info_Det.Controls.Add(this.grb_Detail_Safty, 0, 0);
            this.tlp_Schedule_Info_Det.Controls.Add(this.grb_Detail_Step, 0, 2);
            this.tlp_Schedule_Info_Det.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Schedule_Info_Det.Location = new System.Drawing.Point(5, 21);
            this.tlp_Schedule_Info_Det.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Schedule_Info_Det.Name = "tlp_Schedule_Info_Det";
            this.tlp_Schedule_Info_Det.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_Schedule_Info_Det.RowCount = 3;
            this.tlp_Schedule_Info_Det.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlp_Schedule_Info_Det.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_Schedule_Info_Det.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlp_Schedule_Info_Det.Size = new System.Drawing.Size(674, 620);
            this.tlp_Schedule_Info_Det.TabIndex = 5;
            // 
            // grb_Detail_Safty
            // 
            this.grb_Detail_Safty.Controls.Add(this.lv_Recipe_Safty);
            this.grb_Detail_Safty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Detail_Safty.Location = new System.Drawing.Point(5, 5);
            this.grb_Detail_Safty.Margin = new System.Windows.Forms.Padding(0);
            this.grb_Detail_Safty.Name = "grb_Detail_Safty";
            this.grb_Detail_Safty.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Detail_Safty.Size = new System.Drawing.Size(664, 210);
            this.grb_Detail_Safty.TabIndex = 6;
            this.grb_Detail_Safty.TabStop = false;
            this.grb_Detail_Safty.Text = "안전 조건";
            // 
            // lv_Recipe_Safty
            // 
            this.lv_Recipe_Safty.BackColor = System.Drawing.Color.Lavender;
            this.lv_Recipe_Safty.CheckBoxes = true;
            this.lv_Recipe_Safty.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Safty_Use,
            this.lv_Header_Safty_Type,
            this.lv_Header_Safty_Min,
            this.lv_Header_Safty_Range,
            this.lv_Header_Safty_Max});
            this.lv_Recipe_Safty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Recipe_Safty.Enabled = false;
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
            this.lv_Recipe_Safty.Location = new System.Drawing.Point(5, 21);
            this.lv_Recipe_Safty.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Recipe_Safty.MultiSelect = false;
            this.lv_Recipe_Safty.Name = "lv_Recipe_Safty";
            this.lv_Recipe_Safty.Size = new System.Drawing.Size(654, 184);
            this.lv_Recipe_Safty.TabIndex = 1;
            this.lv_Recipe_Safty.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Safty.View = System.Windows.Forms.View.Details;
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
            // grb_Detail_Step
            // 
            this.grb_Detail_Step.Controls.Add(this.lv_Recipe_Step);
            this.grb_Detail_Step.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Detail_Step.Location = new System.Drawing.Point(5, 225);
            this.grb_Detail_Step.Margin = new System.Windows.Forms.Padding(0);
            this.grb_Detail_Step.Name = "grb_Detail_Step";
            this.grb_Detail_Step.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Detail_Step.Size = new System.Drawing.Size(664, 390);
            this.grb_Detail_Step.TabIndex = 6;
            this.grb_Detail_Step.TabStop = false;
            this.grb_Detail_Step.Text = "시험 Step 정보";
            // 
            // lv_Recipe_Step
            // 
            this.lv_Recipe_Step.BackColor = System.Drawing.Color.Lavender;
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
            this.lv_Recipe_Step.Location = new System.Drawing.Point(5, 21);
            this.lv_Recipe_Step.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Recipe_Step.MultiSelect = false;
            this.lv_Recipe_Step.Name = "lv_Recipe_Step";
            this.lv_Recipe_Step.Size = new System.Drawing.Size(654, 364);
            this.lv_Recipe_Step.TabIndex = 4;
            this.lv_Recipe_Step.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Step.View = System.Windows.Forms.View.Details;
            // 
            // lv_Header_Step_No
            // 
            this.lv_Header_Step_No.Tag = "lv_Header_Step_No";
            this.lv_Header_Step_No.Text = "번호";
            this.lv_Header_Step_No.Width = 40;
            // 
            // lv_Header_Step_Type
            // 
            this.lv_Header_Step_Type.Tag = "lv_Header_Step_Type";
            this.lv_Header_Step_Type.Text = "Type";
            this.lv_Header_Step_Type.Width = 80;
            // 
            // lv_Header_Step_Mode
            // 
            this.lv_Header_Step_Mode.Tag = "lv_Header_Step_Mode";
            this.lv_Header_Step_Mode.Text = "Mode";
            // 
            // lv_Header_Step_Cond
            // 
            this.lv_Header_Step_Cond.Tag = "lv_Header_Step_Cond";
            this.lv_Header_Step_Cond.Text = "공정 조건";
            this.lv_Header_Step_Cond.Width = 120;
            // 
            // lv_Header_Step_CutOff
            // 
            this.lv_Header_Step_CutOff.Tag = "lv_Header_Step_CutOff";
            this.lv_Header_Step_CutOff.Text = "종료 조건";
            this.lv_Header_Step_CutOff.Width = 120;
            // 
            // lv_Header_Step_Logging
            // 
            this.lv_Header_Step_Logging.Tag = "lv_Header_Step_Logging";
            this.lv_Header_Step_Logging.Text = "기록 조건";
            this.lv_Header_Step_Logging.Width = 70;
            // 
            // lv_Header_Step_Move
            // 
            this.lv_Header_Step_Move.Tag = "lv_Header_Step_Move";
            this.lv_Header_Step_Move.Text = "Cut-Off Move Step";
            this.lv_Header_Step_Move.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Step_Move.Width = 120;
            // 
            // grb_Schedule
            // 
            this.grb_Schedule.Controls.Add(this.lv_Recipe_Schedule);
            this.grb_Schedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Schedule.Location = new System.Drawing.Point(270, 5);
            this.grb_Schedule.Margin = new System.Windows.Forms.Padding(0);
            this.grb_Schedule.Name = "grb_Schedule";
            this.grb_Schedule.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Schedule.Size = new System.Drawing.Size(265, 646);
            this.grb_Schedule.TabIndex = 5;
            this.grb_Schedule.TabStop = false;
            this.grb_Schedule.Text = "스케줄 목록";
            // 
            // lv_Recipe_Schedule
            // 
            this.lv_Recipe_Schedule.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Recipe_Schedule.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Sch_No,
            this.lv_Header_Sch_Name});
            this.lv_Recipe_Schedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Recipe_Schedule.FullRowSelect = true;
            this.lv_Recipe_Schedule.GridLines = true;
            this.lv_Recipe_Schedule.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Recipe_Schedule.HideSelection = false;
            this.lv_Recipe_Schedule.Location = new System.Drawing.Point(5, 21);
            this.lv_Recipe_Schedule.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Recipe_Schedule.MultiSelect = false;
            this.lv_Recipe_Schedule.Name = "lv_Recipe_Schedule";
            this.lv_Recipe_Schedule.Size = new System.Drawing.Size(255, 620);
            this.lv_Recipe_Schedule.TabIndex = 6;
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
            // grb_Group
            // 
            this.grb_Group.Controls.Add(this.lv_Recipe_Group);
            this.grb_Group.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Group.Location = new System.Drawing.Point(5, 5);
            this.grb_Group.Margin = new System.Windows.Forms.Padding(0);
            this.grb_Group.Name = "grb_Group";
            this.grb_Group.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Group.Size = new System.Drawing.Size(265, 646);
            this.grb_Group.TabIndex = 4;
            this.grb_Group.TabStop = false;
            this.grb_Group.Text = "그룹 목록";
            // 
            // lv_Recipe_Group
            // 
            this.lv_Recipe_Group.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Recipe_Group.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Grb_No,
            this.lv_Header_Grb_Name});
            this.lv_Recipe_Group.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Recipe_Group.FullRowSelect = true;
            this.lv_Recipe_Group.GridLines = true;
            this.lv_Recipe_Group.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Recipe_Group.HideSelection = false;
            this.lv_Recipe_Group.Location = new System.Drawing.Point(5, 21);
            this.lv_Recipe_Group.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Recipe_Group.MultiSelect = false;
            this.lv_Recipe_Group.Name = "lv_Recipe_Group";
            this.lv_Recipe_Group.Size = new System.Drawing.Size(255, 620);
            this.lv_Recipe_Group.TabIndex = 2;
            this.lv_Recipe_Group.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Group.View = System.Windows.Forms.View.Details;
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
            // tlp_WorkInfo_File
            // 
            this.tlp_WorkInfo_File.ColumnCount = 2;
            this.tlp_WorkInfo_File.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_WorkInfo_File.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 390F));
            this.tlp_WorkInfo_File.Controls.Add(this.tlp_WorkInfo_Check, 1, 1);
            this.tlp_WorkInfo_File.Controls.Add(this.tlp_WorkInfo_FileName, 0, 1);
            this.tlp_WorkInfo_File.Controls.Add(this.lb_File_Set_Info, 1, 0);
            this.tlp_WorkInfo_File.Controls.Add(this.tlp_WorkInfo, 0, 0);
            this.tlp_WorkInfo_File.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_WorkInfo_File.Location = new System.Drawing.Point(0, 0);
            this.tlp_WorkInfo_File.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_WorkInfo_File.Name = "tlp_WorkInfo_File";
            this.tlp_WorkInfo_File.RowCount = 2;
            this.tlp_WorkInfo_File.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_WorkInfo_File.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_WorkInfo_File.Size = new System.Drawing.Size(1224, 80);
            this.tlp_WorkInfo_File.TabIndex = 7;
            // 
            // tlp_WorkInfo_Check
            // 
            this.tlp_WorkInfo_Check.ColumnCount = 4;
            this.tlp_WorkInfo_Check.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_WorkInfo_Check.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlp_WorkInfo_Check.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_WorkInfo_Check.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlp_WorkInfo_Check.Controls.Add(this.chb_File_Use_Sche, 0, 0);
            this.tlp_WorkInfo_Check.Controls.Add(this.chb_File_Use_Time, 2, 0);
            this.tlp_WorkInfo_Check.Controls.Add(this.chb_File_Use_Work, 0, 0);
            this.tlp_WorkInfo_Check.Controls.Add(this.chb_File_Use_UserInput, 1, 0);
            this.tlp_WorkInfo_Check.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_WorkInfo_Check.Location = new System.Drawing.Point(837, 43);
            this.tlp_WorkInfo_Check.Name = "tlp_WorkInfo_Check";
            this.tlp_WorkInfo_Check.RowCount = 1;
            this.tlp_WorkInfo_Check.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_WorkInfo_Check.Size = new System.Drawing.Size(384, 34);
            this.tlp_WorkInfo_Check.TabIndex = 7;
            // 
            // chb_File_Use_Sche
            // 
            this.chb_File_Use_Sche.AutoSize = true;
            this.chb_File_Use_Sche.Checked = true;
            this.chb_File_Use_Sche.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_File_Use_Sche.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_File_Use_Sche.Location = new System.Drawing.Point(76, 0);
            this.chb_File_Use_Sche.Margin = new System.Windows.Forms.Padding(0);
            this.chb_File_Use_Sche.Name = "chb_File_Use_Sche";
            this.chb_File_Use_Sche.Size = new System.Drawing.Size(84, 34);
            this.chb_File_Use_Sche.TabIndex = 6;
            this.chb_File_Use_Sche.Text = "스케줄명";
            this.chb_File_Use_Sche.UseVisualStyleBackColor = true;
            // 
            // chb_File_Use_Time
            // 
            this.chb_File_Use_Time.AutoSize = true;
            this.chb_File_Use_Time.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_File_Use_Time.Location = new System.Drawing.Point(256, 0);
            this.chb_File_Use_Time.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chb_File_Use_Time.Name = "chb_File_Use_Time";
            this.chb_File_Use_Time.Size = new System.Drawing.Size(118, 34);
            this.chb_File_Use_Time.TabIndex = 5;
            this.chb_File_Use_Time.Text = "시작 시간";
            this.chb_File_Use_Time.UseVisualStyleBackColor = true;
            // 
            // chb_File_Use_Work
            // 
            this.chb_File_Use_Work.AutoSize = true;
            this.chb_File_Use_Work.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_File_Use_Work.Location = new System.Drawing.Point(5, 0);
            this.chb_File_Use_Work.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.chb_File_Use_Work.Name = "chb_File_Use_Work";
            this.chb_File_Use_Work.Size = new System.Drawing.Size(71, 34);
            this.chb_File_Use_Work.TabIndex = 3;
            this.chb_File_Use_Work.Text = "작업명";
            this.chb_File_Use_Work.UseVisualStyleBackColor = true;
            // 
            // chb_File_Use_UserInput
            // 
            this.chb_File_Use_UserInput.AutoSize = true;
            this.chb_File_Use_UserInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_File_Use_UserInput.Location = new System.Drawing.Point(160, 0);
            this.chb_File_Use_UserInput.Margin = new System.Windows.Forms.Padding(0);
            this.chb_File_Use_UserInput.Name = "chb_File_Use_UserInput";
            this.chb_File_Use_UserInput.Size = new System.Drawing.Size(96, 34);
            this.chb_File_Use_UserInput.TabIndex = 4;
            this.chb_File_Use_UserInput.Text = "사용자 입력";
            this.chb_File_Use_UserInput.UseVisualStyleBackColor = true;
            this.chb_File_Use_UserInput.CheckedChanged += new System.EventHandler(this.chb_File_Use_UserInput_CheckedChanged);
            // 
            // tlp_WorkInfo_FileName
            // 
            this.tlp_WorkInfo_FileName.ColumnCount = 2;
            this.tlp_WorkInfo_FileName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_WorkInfo_FileName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_WorkInfo_FileName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_WorkInfo_FileName.Controls.Add(this.txt_User_Input, 1, 0);
            this.tlp_WorkInfo_FileName.Controls.Add(this.lb_User_Input_Title, 0, 0);
            this.tlp_WorkInfo_FileName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_WorkInfo_FileName.Location = new System.Drawing.Point(0, 40);
            this.tlp_WorkInfo_FileName.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_WorkInfo_FileName.Name = "tlp_WorkInfo_FileName";
            this.tlp_WorkInfo_FileName.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_WorkInfo_FileName.RowCount = 1;
            this.tlp_WorkInfo_FileName.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_WorkInfo_FileName.Size = new System.Drawing.Size(834, 40);
            this.tlp_WorkInfo_FileName.TabIndex = 6;
            // 
            // txt_User_Input
            // 
            this.txt_User_Input.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_User_Input.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_User_Input.Enabled = false;
            this.txt_User_Input.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_User_Input.Location = new System.Drawing.Point(130, 5);
            this.txt_User_Input.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.txt_User_Input.MaxLength = 150;
            this.txt_User_Input.Multiline = true;
            this.txt_User_Input.Name = "txt_User_Input";
            this.txt_User_Input.Size = new System.Drawing.Size(699, 30);
            this.txt_User_Input.TabIndex = 7;
            // 
            // lb_User_Input_Title
            // 
            this.lb_User_Input_Title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_User_Input_Title.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lb_User_Input_Title.Image = global::ABT.Properties.Resources.CheckBox_16x16;
            this.lb_User_Input_Title.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_User_Input_Title.Location = new System.Drawing.Point(10, 5);
            this.lb_User_Input_Title.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lb_User_Input_Title.Name = "lb_User_Input_Title";
            this.lb_User_Input_Title.Size = new System.Drawing.Size(115, 30);
            this.lb_User_Input_Title.TabIndex = 5;
            this.lb_User_Input_Title.Text = "     사용자 입력";
            this.lb_User_Input_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_File_Set_Info
            // 
            this.lb_File_Set_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_File_Set_Info.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lb_File_Set_Info.Image = global::ABT.Properties.Resources.CheckBox_16x16;
            this.lb_File_Set_Info.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_File_Set_Info.Location = new System.Drawing.Point(840, 10);
            this.lb_File_Set_Info.Margin = new System.Windows.Forms.Padding(6, 10, 5, 0);
            this.lb_File_Set_Info.Name = "lb_File_Set_Info";
            this.lb_File_Set_Info.Size = new System.Drawing.Size(379, 30);
            this.lb_File_Set_Info.TabIndex = 7;
            this.lb_File_Set_Info.Text = "     로그 파일명 생성 규칙 설정";
            this.lb_File_Set_Info.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlp_WorkInfo
            // 
            this.tlp_WorkInfo.ColumnCount = 2;
            this.tlp_WorkInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_WorkInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_WorkInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_WorkInfo.Controls.Add(this.lb_Sel_Recipe_Title, 0, 0);
            this.tlp_WorkInfo.Controls.Add(this.lb_Work_Name, 1, 0);
            this.tlp_WorkInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_WorkInfo.Location = new System.Drawing.Point(0, 0);
            this.tlp_WorkInfo.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_WorkInfo.Name = "tlp_WorkInfo";
            this.tlp_WorkInfo.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_WorkInfo.RowCount = 1;
            this.tlp_WorkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_WorkInfo.Size = new System.Drawing.Size(834, 40);
            this.tlp_WorkInfo.TabIndex = 5;
            // 
            // lb_Sel_Recipe_Title
            // 
            this.lb_Sel_Recipe_Title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Sel_Recipe_Title.Image = global::ABT.Properties.Resources.CheckBox_16x16;
            this.lb_Sel_Recipe_Title.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_Sel_Recipe_Title.Location = new System.Drawing.Point(10, 5);
            this.lb_Sel_Recipe_Title.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lb_Sel_Recipe_Title.Name = "lb_Sel_Recipe_Title";
            this.lb_Sel_Recipe_Title.Size = new System.Drawing.Size(115, 30);
            this.lb_Sel_Recipe_Title.TabIndex = 5;
            this.lb_Sel_Recipe_Title.Text = "     작업명";
            this.lb_Sel_Recipe_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_Work_Name
            // 
            this.lb_Work_Name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lb_Work_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_Work_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Work_Name.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Work_Name.Location = new System.Drawing.Point(130, 5);
            this.lb_Work_Name.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lb_Work_Name.Name = "lb_Work_Name";
            this.lb_Work_Name.Size = new System.Drawing.Size(699, 30);
            this.lb_Work_Name.TabIndex = 5;
            this.lb_Work_Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmRecipe_List
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1224, 798);
            this.Controls.Add(this.tlp_Base);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRecipe_List";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ABTProV2 - 공정 진행 Recipe 선택";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmRecipe_List_FormClosing);
            this.Load += new System.EventHandler(this.frmRecipe_List_Load);
            this.tlp_Base.ResumeLayout(false);
            this.tlp_Schedule_Info.ResumeLayout(false);
            this.tlp_List_Area.ResumeLayout(false);
            this.grb_Detail.ResumeLayout(false);
            this.tlp_Schedule_Info_Det.ResumeLayout(false);
            this.grb_Detail_Safty.ResumeLayout(false);
            this.grb_Detail_Step.ResumeLayout(false);
            this.grb_Schedule.ResumeLayout(false);
            this.grb_Group.ResumeLayout(false);
            this.tlp_WorkInfo_File.ResumeLayout(false);
            this.tlp_WorkInfo_Check.ResumeLayout(false);
            this.tlp_WorkInfo_Check.PerformLayout();
            this.tlp_WorkInfo_FileName.ResumeLayout(false);
            this.tlp_WorkInfo_FileName.PerformLayout();
            this.tlp_WorkInfo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tlp_Base;
        private System.Windows.Forms.TableLayoutPanel tlp_WorkInfo;
        private System.Windows.Forms.Label lb_Sel_Recipe_Name;
        private System.Windows.Forms.Label lb_Sel_Recipe_Title;
        private System.Windows.Forms.Button bt_Sel_Cancel;
        private System.Windows.Forms.Button bt_Sel_Ok;
        private System.Windows.Forms.TableLayoutPanel tlp_List_Area;
        private System.Windows.Forms.GroupBox grb_Schedule;
        private System.Windows.Forms.GroupBox grb_Group;
        private System.Windows.Forms.ListView lv_Recipe_Group;
        private System.Windows.Forms.ColumnHeader lv_Header_Grb_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Grb_Name;
        private System.Windows.Forms.TableLayoutPanel tlp_Schedule_Info;
        private System.Windows.Forms.Label lb_Work_Name;
        private System.Windows.Forms.Label lb_Sel_Schedule_Title;
        private System.Windows.Forms.GroupBox grb_Detail;
        private System.Windows.Forms.ListView lv_Recipe_Schedule;
        private System.Windows.Forms.ColumnHeader lv_Header_Sch_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Sch_Name;
        private System.Windows.Forms.ListView lv_Recipe_Step;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Type;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Mode;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Cond;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_CutOff;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Logging;
        private System.Windows.Forms.GroupBox grb_Detail_Safty;
        private System.Windows.Forms.TableLayoutPanel tlp_Schedule_Info_Det;
        private System.Windows.Forms.GroupBox grb_Detail_Step;
        private System.Windows.Forms.ListView lv_Recipe_Safty;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Use;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Type;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Min;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Range;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Max;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Move;
        private System.Windows.Forms.TableLayoutPanel tlp_WorkInfo_FileName;
        private System.Windows.Forms.Label lb_User_Input_Title;
        private System.Windows.Forms.Label lb_Splite;
        private System.Windows.Forms.TableLayoutPanel tlp_WorkInfo_File;
        private System.Windows.Forms.TableLayoutPanel tlp_WorkInfo_Check;
        private System.Windows.Forms.CheckBox chb_File_Use_Time;
        private System.Windows.Forms.CheckBox chb_File_Use_Work;
        private System.Windows.Forms.CheckBox chb_File_Use_UserInput;
        private System.Windows.Forms.TextBox txt_User_Input;
        private System.Windows.Forms.Label lb_File_Set_Info;
        private System.Windows.Forms.CheckBox chb_File_Use_Sche;
    }
}