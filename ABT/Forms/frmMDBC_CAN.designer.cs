
namespace ABT
{
    partial class frmMDBC_CAN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMDBC_CAN));
            this.tlp_Command = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Close = new System.Windows.Forms.Button();
            this.bt_Cancel = new System.Windows.Forms.Button();
            this.bt_MDBC_Accept = new System.Windows.Forms.Button();
            this.lb_V_MDBC_File_Name = new System.Windows.Forms.Label();
            this.bt_T_MDBC_File_Name = new System.Windows.Forms.Label();
            this.pn_Line_01 = new System.Windows.Forms.Panel();
            this.lb_Line = new System.Windows.Forms.Label();
            this.pn_Line_02 = new System.Windows.Forms.Panel();
            this.gb_MDBC_List = new System.Windows.Forms.GroupBox();
            this.cb_CAN_Step = new System.Windows.Forms.ComboBox();
            this.chb_CAN = new System.Windows.Forms.CheckBox();
            this.lv_Code_Info = new System.Windows.Forms.ListView();
            this.lv_HD_Use = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Step_Move = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Signal_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Addr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Start_Bit = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Size = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Byte_Order = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Factor = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Offset = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Min = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Max = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Unit = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Desc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Value = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Safty_Upper = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_Safty_Lower = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_End_Upper = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_End_Lower = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_CAN_Code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_CAN_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HD_CAN_Desc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_Command.SuspendLayout();
            this.gb_MDBC_List.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Command
            // 
            this.tlp_Command.ColumnCount = 6;
            this.tlp_Command.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Command.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Command.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_Command.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Command.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Command.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Command.Controls.Add(this.bt_Close, 5, 0);
            this.tlp_Command.Controls.Add(this.bt_Cancel, 4, 0);
            this.tlp_Command.Controls.Add(this.bt_MDBC_Accept, 3, 0);
            this.tlp_Command.Controls.Add(this.lb_V_MDBC_File_Name, 1, 0);
            this.tlp_Command.Controls.Add(this.bt_T_MDBC_File_Name, 0, 0);
            this.tlp_Command.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_Command.Location = new System.Drawing.Point(5, 5);
            this.tlp_Command.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Command.Name = "tlp_Command";
            this.tlp_Command.RowCount = 1;
            this.tlp_Command.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Command.Size = new System.Drawing.Size(974, 40);
            this.tlp_Command.TabIndex = 0;
            // 
            // bt_Close
            // 
            this.bt_Close.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Close.Location = new System.Drawing.Point(859, 5);
            this.bt_Close.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Close.Name = "bt_Close";
            this.bt_Close.Size = new System.Drawing.Size(110, 30);
            this.bt_Close.TabIndex = 15;
            this.bt_Close.Text = "닫 기";
            this.bt_Close.UseVisualStyleBackColor = true;
            this.bt_Close.Click += new System.EventHandler(this.bt_Close_Click);
            // 
            // bt_Cancel
            // 
            this.bt_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Cancel.Location = new System.Drawing.Point(739, 5);
            this.bt_Cancel.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Cancel.Name = "bt_Cancel";
            this.bt_Cancel.Size = new System.Drawing.Size(110, 30);
            this.bt_Cancel.TabIndex = 2;
            this.bt_Cancel.Text = "설정 취소";
            this.bt_Cancel.UseVisualStyleBackColor = true;
            this.bt_Cancel.Click += new System.EventHandler(this.bt_Cancel_Click);
            // 
            // bt_MDBC_Accept
            // 
            this.bt_MDBC_Accept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_MDBC_Accept.Location = new System.Drawing.Point(619, 5);
            this.bt_MDBC_Accept.Margin = new System.Windows.Forms.Padding(5);
            this.bt_MDBC_Accept.Name = "bt_MDBC_Accept";
            this.bt_MDBC_Accept.Size = new System.Drawing.Size(110, 30);
            this.bt_MDBC_Accept.TabIndex = 2;
            this.bt_MDBC_Accept.Text = "설정 적용";
            this.bt_MDBC_Accept.UseVisualStyleBackColor = true;
            this.bt_MDBC_Accept.Click += new System.EventHandler(this.bt_MDBC_Accept_Click);
            // 
            // lb_V_MDBC_File_Name
            // 
            this.lb_V_MDBC_File_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_V_MDBC_File_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_MDBC_File_Name.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lb_V_MDBC_File_Name.Location = new System.Drawing.Point(155, 5);
            this.lb_V_MDBC_File_Name.Margin = new System.Windows.Forms.Padding(5);
            this.lb_V_MDBC_File_Name.Name = "lb_V_MDBC_File_Name";
            this.lb_V_MDBC_File_Name.Size = new System.Drawing.Size(444, 30);
            this.lb_V_MDBC_File_Name.TabIndex = 24;
            this.lb_V_MDBC_File_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bt_T_MDBC_File_Name
            // 
            this.bt_T_MDBC_File_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.bt_T_MDBC_File_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_T_MDBC_File_Name.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.bt_T_MDBC_File_Name.Location = new System.Drawing.Point(5, 5);
            this.bt_T_MDBC_File_Name.Margin = new System.Windows.Forms.Padding(5);
            this.bt_T_MDBC_File_Name.Name = "bt_T_MDBC_File_Name";
            this.bt_T_MDBC_File_Name.Size = new System.Drawing.Size(140, 30);
            this.bt_T_MDBC_File_Name.TabIndex = 23;
            this.bt_T_MDBC_File_Name.Text = "설정 파일";
            this.bt_T_MDBC_File_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pn_Line_01
            // 
            this.pn_Line_01.Dock = System.Windows.Forms.DockStyle.Top;
            this.pn_Line_01.Location = new System.Drawing.Point(5, 45);
            this.pn_Line_01.Margin = new System.Windows.Forms.Padding(0);
            this.pn_Line_01.Name = "pn_Line_01";
            this.pn_Line_01.Size = new System.Drawing.Size(974, 9);
            this.pn_Line_01.TabIndex = 5;
            // 
            // lb_Line
            // 
            this.lb_Line.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lb_Line.Dock = System.Windows.Forms.DockStyle.Top;
            this.lb_Line.Location = new System.Drawing.Point(5, 54);
            this.lb_Line.Margin = new System.Windows.Forms.Padding(0);
            this.lb_Line.Name = "lb_Line";
            this.lb_Line.Size = new System.Drawing.Size(974, 2);
            this.lb_Line.TabIndex = 6;
            // 
            // pn_Line_02
            // 
            this.pn_Line_02.Dock = System.Windows.Forms.DockStyle.Top;
            this.pn_Line_02.Location = new System.Drawing.Point(5, 56);
            this.pn_Line_02.Margin = new System.Windows.Forms.Padding(0);
            this.pn_Line_02.Name = "pn_Line_02";
            this.pn_Line_02.Size = new System.Drawing.Size(974, 9);
            this.pn_Line_02.TabIndex = 7;
            // 
            // gb_MDBC_List
            // 
            this.gb_MDBC_List.Controls.Add(this.cb_CAN_Step);
            this.gb_MDBC_List.Controls.Add(this.chb_CAN);
            this.gb_MDBC_List.Controls.Add(this.lv_Code_Info);
            this.gb_MDBC_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_MDBC_List.Location = new System.Drawing.Point(5, 65);
            this.gb_MDBC_List.Margin = new System.Windows.Forms.Padding(0);
            this.gb_MDBC_List.Name = "gb_MDBC_List";
            this.gb_MDBC_List.Padding = new System.Windows.Forms.Padding(0);
            this.gb_MDBC_List.Size = new System.Drawing.Size(974, 491);
            this.gb_MDBC_List.TabIndex = 8;
            this.gb_MDBC_List.TabStop = false;
            this.gb_MDBC_List.Text = "CAN Message List";
            // 
            // cb_CAN_Step
            // 
            this.cb_CAN_Step.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_CAN_Step.FormattingEnabled = true;
            this.cb_CAN_Step.Location = new System.Drawing.Point(5, 468);
            this.cb_CAN_Step.Name = "cb_CAN_Step";
            this.cb_CAN_Step.Size = new System.Drawing.Size(113, 20);
            this.cb_CAN_Step.TabIndex = 14;
            this.cb_CAN_Step.Tag = "MCZ_ComPort";
            this.cb_CAN_Step.Visible = false;
            this.cb_CAN_Step.Leave += new System.EventHandler(this.cb_CAN_Step_Leave);
            // 
            // chb_CAN
            // 
            this.chb_CAN.AutoSize = true;
            this.chb_CAN.Enabled = false;
            this.chb_CAN.Location = new System.Drawing.Point(31, 20);
            this.chb_CAN.Name = "chb_CAN";
            this.chb_CAN.Size = new System.Drawing.Size(15, 14);
            this.chb_CAN.TabIndex = 13;
            this.chb_CAN.UseVisualStyleBackColor = true;
            this.chb_CAN.CheckedChanged += new System.EventHandler(this.chb_CAN_CheckedChanged);
            // 
            // lv_Code_Info
            // 
            this.lv_Code_Info.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Code_Info.CheckBoxes = true;
            this.lv_Code_Info.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_HD_Use,
            this.lv_HD_Step_Move,
            this.lv_HD_No,
            this.lv_HD_Signal_Name,
            this.lv_HD_Addr,
            this.lv_HD_Start_Bit,
            this.lv_HD_Size,
            this.lv_HD_Byte_Order,
            this.lv_HD_Type,
            this.lv_HD_Factor,
            this.lv_HD_Offset,
            this.lv_HD_Min,
            this.lv_HD_Max,
            this.lv_HD_Unit,
            this.lv_HD_Desc,
            this.lv_HD_Value,
            this.lv_HD_Safty_Upper,
            this.lv_HD_Safty_Lower,
            this.lv_HD_End_Upper,
            this.lv_HD_End_Lower,
            this.lv_HD_CAN_Code,
            this.lv_HD_CAN_Name,
            this.lv_HD_CAN_Desc});
            this.lv_Code_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Code_Info.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lv_Code_Info.FullRowSelect = true;
            this.lv_Code_Info.GridLines = true;
            this.lv_Code_Info.HideSelection = false;
            this.lv_Code_Info.Location = new System.Drawing.Point(0, 14);
            this.lv_Code_Info.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_Code_Info.MultiSelect = false;
            this.lv_Code_Info.Name = "lv_Code_Info";
            this.lv_Code_Info.Size = new System.Drawing.Size(974, 477);
            this.lv_Code_Info.TabIndex = 5;
            this.lv_Code_Info.UseCompatibleStateImageBehavior = false;
            this.lv_Code_Info.View = System.Windows.Forms.View.Details;
            this.lv_Code_Info.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lv_Code_Info_MouseClick);
            // 
            // lv_HD_Use
            // 
            this.lv_HD_Use.Text = "Use";
            this.lv_HD_Use.Width = 50;
            // 
            // lv_HD_Step_Move
            // 
            this.lv_HD_Step_Move.Text = "분기";
            this.lv_HD_Step_Move.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lv_HD_No
            // 
            this.lv_HD_No.Text = "No";
            this.lv_HD_No.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_No.Width = 50;
            // 
            // lv_HD_Signal_Name
            // 
            this.lv_HD_Signal_Name.Text = "Signal";
            this.lv_HD_Signal_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Signal_Name.Width = 150;
            // 
            // lv_HD_Addr
            // 
            this.lv_HD_Addr.Text = "Address";
            this.lv_HD_Addr.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Addr.Width = 100;
            // 
            // lv_HD_Start_Bit
            // 
            this.lv_HD_Start_Bit.Text = "Start Bit";
            this.lv_HD_Start_Bit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lv_HD_Size
            // 
            this.lv_HD_Size.Text = "Size";
            this.lv_HD_Size.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lv_HD_Byte_Order
            // 
            this.lv_HD_Byte_Order.Text = "Order";
            this.lv_HD_Byte_Order.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lv_HD_Type
            // 
            this.lv_HD_Type.Text = "Type";
            this.lv_HD_Type.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lv_HD_Factor
            // 
            this.lv_HD_Factor.Text = "Factor";
            this.lv_HD_Factor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Factor.Width = 80;
            // 
            // lv_HD_Offset
            // 
            this.lv_HD_Offset.Text = "Offset";
            this.lv_HD_Offset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Offset.Width = 80;
            // 
            // lv_HD_Min
            // 
            this.lv_HD_Min.Text = "Min";
            this.lv_HD_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Min.Width = 80;
            // 
            // lv_HD_Max
            // 
            this.lv_HD_Max.Text = "Max";
            this.lv_HD_Max.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Max.Width = 80;
            // 
            // lv_HD_Unit
            // 
            this.lv_HD_Unit.Text = "Unit";
            this.lv_HD_Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Unit.Width = 80;
            // 
            // lv_HD_Desc
            // 
            this.lv_HD_Desc.Text = "Description";
            this.lv_HD_Desc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Desc.Width = 150;
            // 
            // lv_HD_Value
            // 
            this.lv_HD_Value.Text = "Value";
            this.lv_HD_Value.Width = 0;
            // 
            // lv_HD_Safty_Upper
            // 
            this.lv_HD_Safty_Upper.Text = "Safty Upper";
            this.lv_HD_Safty_Upper.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Safty_Upper.Width = 80;
            // 
            // lv_HD_Safty_Lower
            // 
            this.lv_HD_Safty_Lower.Text = "Safty Lower";
            this.lv_HD_Safty_Lower.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_Safty_Lower.Width = 80;
            // 
            // lv_HD_End_Upper
            // 
            this.lv_HD_End_Upper.Text = "End Upper";
            this.lv_HD_End_Upper.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_End_Upper.Width = 80;
            // 
            // lv_HD_End_Lower
            // 
            this.lv_HD_End_Lower.Text = "End Lower";
            this.lv_HD_End_Lower.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_End_Lower.Width = 80;
            // 
            // lv_HD_CAN_Code
            // 
            this.lv_HD_CAN_Code.Text = "CAN Code";
            this.lv_HD_CAN_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_CAN_Code.Width = 80;
            // 
            // lv_HD_CAN_Name
            // 
            this.lv_HD_CAN_Name.Text = "CAN Name";
            this.lv_HD_CAN_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_CAN_Name.Width = 80;
            // 
            // lv_HD_CAN_Desc
            // 
            this.lv_HD_CAN_Desc.Text = "CAN Description";
            this.lv_HD_CAN_Desc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HD_CAN_Desc.Width = 150;
            // 
            // frmMDBC_CAN
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.gb_MDBC_List);
            this.Controls.Add(this.pn_Line_02);
            this.Controls.Add(this.lb_Line);
            this.Controls.Add(this.pn_Line_01);
            this.Controls.Add(this.tlp_Command);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMDBC_CAN";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "ABTProV2 - CAN 외부 조건 설정";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMDBC_CAN_FormClosing);
            this.Load += new System.EventHandler(this.frmMDBC_CAN_Load);
            this.tlp_Command.ResumeLayout(false);
            this.gb_MDBC_List.ResumeLayout(false);
            this.gb_MDBC_List.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Command;
        private System.Windows.Forms.Label lb_V_MDBC_File_Name;
        private System.Windows.Forms.Label bt_T_MDBC_File_Name;
        private System.Windows.Forms.Button bt_Cancel;
        private System.Windows.Forms.Button bt_MDBC_Accept;
        private System.Windows.Forms.Panel pn_Line_01;
        private System.Windows.Forms.Label lb_Line;
        private System.Windows.Forms.Panel pn_Line_02;
        private System.Windows.Forms.GroupBox gb_MDBC_List;
        private System.Windows.Forms.ListView lv_Code_Info;
        private System.Windows.Forms.ColumnHeader lv_HD_No;
        private System.Windows.Forms.ColumnHeader lv_HD_Signal_Name;
        private System.Windows.Forms.ColumnHeader lv_HD_Addr;
        private System.Windows.Forms.ColumnHeader lv_HD_Start_Bit;
        private System.Windows.Forms.ColumnHeader lv_HD_Size;
        private System.Windows.Forms.ColumnHeader lv_HD_Byte_Order;
        private System.Windows.Forms.ColumnHeader lv_HD_Type;
        private System.Windows.Forms.ColumnHeader lv_HD_Factor;
        private System.Windows.Forms.ColumnHeader lv_HD_Offset;
        private System.Windows.Forms.ColumnHeader lv_HD_Min;
        private System.Windows.Forms.ColumnHeader lv_HD_Max;
        private System.Windows.Forms.ColumnHeader lv_HD_Unit;
        private System.Windows.Forms.ColumnHeader lv_HD_Desc;
        private System.Windows.Forms.ColumnHeader lv_HD_Safty_Upper;
        private System.Windows.Forms.ColumnHeader lv_HD_Safty_Lower;
        private System.Windows.Forms.ColumnHeader lv_HD_End_Upper;
        private System.Windows.Forms.ColumnHeader lv_HD_End_Lower;
        private System.Windows.Forms.ColumnHeader lv_HD_CAN_Code;
        private System.Windows.Forms.ColumnHeader lv_HD_CAN_Name;
        private System.Windows.Forms.ColumnHeader lv_HD_CAN_Desc;
        private System.Windows.Forms.ColumnHeader lv_HD_Value;
        private System.Windows.Forms.ColumnHeader lv_HD_Use;
        private System.Windows.Forms.CheckBox chb_CAN;
        private System.Windows.Forms.ColumnHeader lv_HD_Step_Move;
        private System.Windows.Forms.ComboBox cb_CAN_Step;
        private System.Windows.Forms.Button bt_Close;
    }
}