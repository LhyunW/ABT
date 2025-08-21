
namespace ABT
{
    partial class frmRecipe_View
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRecipe_View));
            this.pn_Setting_Cmd = new System.Windows.Forms.Panel();
            this.bt_Close = new System.Windows.Forms.Button();
            this.pn_Company_CI = new System.Windows.Forms.Panel();
            this.grb_Schedule_Info = new System.Windows.Forms.GroupBox();
            this.tlp_Base = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Detail_Name = new System.Windows.Forms.GroupBox();
            this.lb_V_Scheduile_Name = new System.Windows.Forms.Label();
            this.lb_T_Scheduile_Name = new System.Windows.Forms.Label();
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
            this.pn_Setting_Cmd.SuspendLayout();
            this.grb_Schedule_Info.SuspendLayout();
            this.tlp_Base.SuspendLayout();
            this.grb_Detail_Name.SuspendLayout();
            this.grb_Detail_Safty.SuspendLayout();
            this.grb_Detail_Step.SuspendLayout();
            this.SuspendLayout();
            // 
            // pn_Setting_Cmd
            // 
            this.pn_Setting_Cmd.Controls.Add(this.bt_Close);
            this.pn_Setting_Cmd.Controls.Add(this.pn_Company_CI);
            this.pn_Setting_Cmd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pn_Setting_Cmd.Location = new System.Drawing.Point(10, 851);
            this.pn_Setting_Cmd.Margin = new System.Windows.Forms.Padding(0);
            this.pn_Setting_Cmd.Name = "pn_Setting_Cmd";
            this.pn_Setting_Cmd.Padding = new System.Windows.Forms.Padding(5);
            this.pn_Setting_Cmd.Size = new System.Drawing.Size(664, 50);
            this.pn_Setting_Cmd.TabIndex = 3;
            // 
            // bt_Close
            // 
            this.bt_Close.Dock = System.Windows.Forms.DockStyle.Right;
            this.bt_Close.Location = new System.Drawing.Point(509, 5);
            this.bt_Close.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Close.Name = "bt_Close";
            this.bt_Close.Size = new System.Drawing.Size(150, 40);
            this.bt_Close.TabIndex = 1;
            this.bt_Close.Text = "닫   기";
            this.bt_Close.UseVisualStyleBackColor = true;
            this.bt_Close.Click += new System.EventHandler(this.bt_Close_Click);
            // 
            // pn_Company_CI
            // 
            this.pn_Company_CI.BackgroundImage = global::ABT.Properties.Resources.Mintech_CI;
            this.pn_Company_CI.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pn_Company_CI.Dock = System.Windows.Forms.DockStyle.Left;
            this.pn_Company_CI.Location = new System.Drawing.Point(5, 5);
            this.pn_Company_CI.Name = "pn_Company_CI";
            this.pn_Company_CI.Size = new System.Drawing.Size(248, 40);
            this.pn_Company_CI.TabIndex = 0;
            // 
            // grb_Schedule_Info
            // 
            this.grb_Schedule_Info.Controls.Add(this.tlp_Base);
            this.grb_Schedule_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Schedule_Info.Location = new System.Drawing.Point(10, 10);
            this.grb_Schedule_Info.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Schedule_Info.Name = "grb_Schedule_Info";
            this.grb_Schedule_Info.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Schedule_Info.Size = new System.Drawing.Size(664, 841);
            this.grb_Schedule_Info.TabIndex = 7;
            this.grb_Schedule_Info.TabStop = false;
            this.grb_Schedule_Info.Text = "스케줄 상세 정보";
            // 
            // tlp_Base
            // 
            this.tlp_Base.ColumnCount = 1;
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.Controls.Add(this.grb_Detail_Name, 0, 0);
            this.tlp_Base.Controls.Add(this.grb_Detail_Safty, 0, 2);
            this.tlp_Base.Controls.Add(this.grb_Detail_Step, 0, 4);
            this.tlp_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Base.Location = new System.Drawing.Point(5, 20);
            this.tlp_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Base.Name = "tlp_Base";
            this.tlp_Base.RowCount = 5;
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlp_Base.Size = new System.Drawing.Size(654, 815);
            this.tlp_Base.TabIndex = 5;
            // 
            // grb_Detail_Name
            // 
            this.grb_Detail_Name.Controls.Add(this.lb_V_Scheduile_Name);
            this.grb_Detail_Name.Controls.Add(this.lb_T_Scheduile_Name);
            this.grb_Detail_Name.Location = new System.Drawing.Point(3, 4);
            this.grb_Detail_Name.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grb_Detail_Name.Name = "grb_Detail_Name";
            this.grb_Detail_Name.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grb_Detail_Name.Size = new System.Drawing.Size(648, 52);
            this.grb_Detail_Name.TabIndex = 8;
            this.grb_Detail_Name.TabStop = false;
            this.grb_Detail_Name.Text = "스케줄명";
            // 
            // lb_V_Scheduile_Name
            // 
            this.lb_V_Scheduile_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_V_Scheduile_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_Scheduile_Name.Enabled = false;
            this.lb_V_Scheduile_Name.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_V_Scheduile_Name.Location = new System.Drawing.Point(123, 18);
            this.lb_V_Scheduile_Name.Margin = new System.Windows.Forms.Padding(3);
            this.lb_V_Scheduile_Name.Name = "lb_V_Scheduile_Name";
            this.lb_V_Scheduile_Name.Size = new System.Drawing.Size(522, 30);
            this.lb_V_Scheduile_Name.TabIndex = 23;
            this.lb_V_Scheduile_Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_T_Scheduile_Name
            // 
            this.lb_T_Scheduile_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Scheduile_Name.Dock = System.Windows.Forms.DockStyle.Left;
            this.lb_T_Scheduile_Name.Enabled = false;
            this.lb_T_Scheduile_Name.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_T_Scheduile_Name.Location = new System.Drawing.Point(3, 18);
            this.lb_T_Scheduile_Name.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Scheduile_Name.Name = "lb_T_Scheduile_Name";
            this.lb_T_Scheduile_Name.Size = new System.Drawing.Size(120, 30);
            this.lb_T_Scheduile_Name.TabIndex = 22;
            this.lb_T_Scheduile_Name.Text = "스케줄명 :";
            this.lb_T_Scheduile_Name.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grb_Detail_Safty
            // 
            this.grb_Detail_Safty.Controls.Add(this.lv_Recipe_Safty);
            this.grb_Detail_Safty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Detail_Safty.Location = new System.Drawing.Point(3, 74);
            this.grb_Detail_Safty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grb_Detail_Safty.Name = "grb_Detail_Safty";
            this.grb_Detail_Safty.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grb_Detail_Safty.Size = new System.Drawing.Size(648, 249);
            this.grb_Detail_Safty.TabIndex = 6;
            this.grb_Detail_Safty.TabStop = false;
            this.grb_Detail_Safty.Text = "Safety";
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
            this.lv_Recipe_Safty.Location = new System.Drawing.Point(3, 18);
            this.lv_Recipe_Safty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_Recipe_Safty.MultiSelect = false;
            this.lv_Recipe_Safty.Name = "lv_Recipe_Safty";
            this.lv_Recipe_Safty.Size = new System.Drawing.Size(642, 227);
            this.lv_Recipe_Safty.TabIndex = 1;
            this.lv_Recipe_Safty.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Safty.View = System.Windows.Forms.View.Details;
            // 
            // lv_Header_Safty_Use
            // 
            this.lv_Header_Safty_Use.Text = "사용 유무";
            this.lv_Header_Safty_Use.Width = 70;
            // 
            // lv_Header_Safty_Type
            // 
            this.lv_Header_Safty_Type.Text = "조건 종류";
            this.lv_Header_Safty_Type.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Type.Width = 180;
            // 
            // lv_Header_Safty_Min
            // 
            this.lv_Header_Safty_Min.Text = "최소";
            this.lv_Header_Safty_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Min.Width = 80;
            // 
            // lv_Header_Safty_Range
            // 
            this.lv_Header_Safty_Range.Text = "";
            this.lv_Header_Safty_Range.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Range.Width = 40;
            // 
            // lv_Header_Safty_Max
            // 
            this.lv_Header_Safty_Max.Text = "최대";
            this.lv_Header_Safty_Max.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Max.Width = 80;
            // 
            // grb_Detail_Step
            // 
            this.grb_Detail_Step.Controls.Add(this.lv_Recipe_Step);
            this.grb_Detail_Step.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Detail_Step.Location = new System.Drawing.Point(3, 341);
            this.grb_Detail_Step.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grb_Detail_Step.Name = "grb_Detail_Step";
            this.grb_Detail_Step.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grb_Detail_Step.Size = new System.Drawing.Size(648, 470);
            this.grb_Detail_Step.TabIndex = 6;
            this.grb_Detail_Step.TabStop = false;
            this.grb_Detail_Step.Text = "Step Information";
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
            this.lv_Recipe_Step.Location = new System.Drawing.Point(3, 18);
            this.lv_Recipe_Step.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_Recipe_Step.MultiSelect = false;
            this.lv_Recipe_Step.Name = "lv_Recipe_Step";
            this.lv_Recipe_Step.Size = new System.Drawing.Size(642, 448);
            this.lv_Recipe_Step.TabIndex = 4;
            this.lv_Recipe_Step.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Step.View = System.Windows.Forms.View.Details;
            // 
            // lv_Header_Step_No
            // 
            this.lv_Header_Step_No.Text = "번호";
            this.lv_Header_Step_No.Width = 40;
            // 
            // lv_Header_Step_Type
            // 
            this.lv_Header_Step_Type.Text = "Type";
            this.lv_Header_Step_Type.Width = 80;
            // 
            // lv_Header_Step_Mode
            // 
            this.lv_Header_Step_Mode.Text = "Mode";
            // 
            // lv_Header_Step_Cond
            // 
            this.lv_Header_Step_Cond.Text = "공정 조건";
            this.lv_Header_Step_Cond.Width = 120;
            // 
            // lv_Header_Step_CutOff
            // 
            this.lv_Header_Step_CutOff.Text = "종료 조건";
            this.lv_Header_Step_CutOff.Width = 120;
            // 
            // lv_Header_Step_Logging
            // 
            this.lv_Header_Step_Logging.Text = "기록 조건";
            this.lv_Header_Step_Logging.Width = 70;
            // 
            // lv_Header_Step_Move
            // 
            this.lv_Header_Step_Move.Text = "Cut-Off Step Move";
            this.lv_Header_Step_Move.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Step_Move.Width = 120;
            // 
            // frmRecipe_View
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(684, 911);
            this.Controls.Add(this.grb_Schedule_Info);
            this.Controls.Add(this.pn_Setting_Cmd);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRecipe_View";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Text = "ABTProV2 - Testing Schedule Informtion";
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmRecipe_View_FormClosed);
            this.Load += new System.EventHandler(this.frmRecipe_View_Load);
            this.Shown += new System.EventHandler(this.frmRecipe_View_Shown);
            this.pn_Setting_Cmd.ResumeLayout(false);
            this.grb_Schedule_Info.ResumeLayout(false);
            this.tlp_Base.ResumeLayout(false);
            this.grb_Detail_Name.ResumeLayout(false);
            this.grb_Detail_Safty.ResumeLayout(false);
            this.grb_Detail_Step.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pn_Setting_Cmd;
        private System.Windows.Forms.Button bt_Close;
        private System.Windows.Forms.Panel pn_Company_CI;
        private System.Windows.Forms.GroupBox grb_Schedule_Info;
        private System.Windows.Forms.TableLayoutPanel tlp_Base;
        private System.Windows.Forms.GroupBox grb_Detail_Safty;
        private System.Windows.Forms.ListView lv_Recipe_Safty;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Use;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Type;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Min;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Range;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Max;
        private System.Windows.Forms.GroupBox grb_Detail_Step;
        private System.Windows.Forms.ListView lv_Recipe_Step;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Type;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Mode;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Cond;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_CutOff;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Logging;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Move;
        private System.Windows.Forms.GroupBox grb_Detail_Name;
        private System.Windows.Forms.Label lb_T_Scheduile_Name;
        private System.Windows.Forms.Label lb_V_Scheduile_Name;
    }
}