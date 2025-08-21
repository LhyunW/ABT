
namespace ABT
{
    partial class frmError_Clear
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
            this.tlp_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Cancel = new System.Windows.Forms.Button();
            this.bt_Accept = new System.Windows.Forms.Button();
            this.pn_Icon = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lb_Text = new System.Windows.Forms.Label();
            this.lv_Alarm_Info = new System.Windows.Forms.ListView();
            this.lv_Header_Use = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_CH_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Description = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_Cmd.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Cmd
            // 
            this.tlp_Cmd.ColumnCount = 4;
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Cmd.Controls.Add(this.bt_Cancel, 3, 0);
            this.tlp_Cmd.Controls.Add(this.bt_Accept, 1, 0);
            this.tlp_Cmd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlp_Cmd.Location = new System.Drawing.Point(0, 479);
            this.tlp_Cmd.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Cmd.Name = "tlp_Cmd";
            this.tlp_Cmd.RowCount = 1;
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.Size = new System.Drawing.Size(809, 57);
            this.tlp_Cmd.TabIndex = 2;
            // 
            // bt_Cancel
            // 
            this.bt_Cancel.DialogResult = System.Windows.Forms.DialogResult.No;
            this.bt_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Cancel.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.bt_Cancel.Location = new System.Drawing.Point(662, 3);
            this.bt_Cancel.Name = "bt_Cancel";
            this.bt_Cancel.Size = new System.Drawing.Size(144, 51);
            this.bt_Cancel.TabIndex = 2;
            this.bt_Cancel.Text = "닫  기";
            this.bt_Cancel.UseVisualStyleBackColor = true;
            this.bt_Cancel.Click += new System.EventHandler(this.bt_Cancel_Click);
            // 
            // bt_Accept
            // 
            this.bt_Accept.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.bt_Accept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Accept.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.bt_Accept.Location = new System.Drawing.Point(502, 3);
            this.bt_Accept.Name = "bt_Accept";
            this.bt_Accept.Size = new System.Drawing.Size(144, 51);
            this.bt_Accept.TabIndex = 0;
            this.bt_Accept.Text = "알람 해지";
            this.bt_Accept.UseVisualStyleBackColor = true;
            this.bt_Accept.Click += new System.EventHandler(this.bt_Accept_Click);
            // 
            // pn_Icon
            // 
            this.pn_Icon.BackgroundImage = global::ABT.Properties.Resources.Emergency;
            this.pn_Icon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pn_Icon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pn_Icon.Location = new System.Drawing.Point(3, 3);
            this.pn_Icon.Name = "pn_Icon";
            this.pn_Icon.Size = new System.Drawing.Size(144, 144);
            this.pn_Icon.TabIndex = 3;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.lb_Text, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.pn_Icon, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(809, 150);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // lb_Text
            // 
            this.lb_Text.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Text.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold);
            this.lb_Text.ForeColor = System.Drawing.Color.IndianRed;
            this.lb_Text.Location = new System.Drawing.Point(150, 0);
            this.lb_Text.Margin = new System.Windows.Forms.Padding(0);
            this.lb_Text.Name = "lb_Text";
            this.lb_Text.Size = new System.Drawing.Size(659, 150);
            this.lb_Text.TabIndex = 4;
            this.lb_Text.Text = "Alarm을 초기화 할 채널을 선택하여 주세요.";
            this.lb_Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lv_Alarm_Info
            // 
            this.lv_Alarm_Info.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Alarm_Info.CheckBoxes = true;
            this.lv_Alarm_Info.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Use,
            this.lv_Header_CH_No,
            this.lv_Header_Code,
            this.lv_Header_Description});
            this.lv_Alarm_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Alarm_Info.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lv_Alarm_Info.FullRowSelect = true;
            this.lv_Alarm_Info.GridLines = true;
            this.lv_Alarm_Info.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Alarm_Info.HideSelection = false;
            this.lv_Alarm_Info.Location = new System.Drawing.Point(0, 150);
            this.lv_Alarm_Info.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Alarm_Info.MultiSelect = false;
            this.lv_Alarm_Info.Name = "lv_Alarm_Info";
            this.lv_Alarm_Info.Size = new System.Drawing.Size(809, 329);
            this.lv_Alarm_Info.TabIndex = 29;
            this.lv_Alarm_Info.Tag = "BD";
            this.lv_Alarm_Info.UseCompatibleStateImageBehavior = false;
            this.lv_Alarm_Info.View = System.Windows.Forms.View.Details;
            // 
            // lv_Header_Use
            // 
            this.lv_Header_Use.Text = "선택";
            this.lv_Header_Use.Width = 40;
            // 
            // lv_Header_CH_No
            // 
            this.lv_Header_CH_No.Text = "채널 번호";
            this.lv_Header_CH_No.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_CH_No.Width = 80;
            // 
            // lv_Header_Code
            // 
            this.lv_Header_Code.Text = "알람 코드";
            this.lv_Header_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Code.Width = 120;
            // 
            // lv_Header_Description
            // 
            this.lv_Header_Description.Text = "알람 내용";
            this.lv_Header_Description.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Description.Width = 500;
            // 
            // frmError_Clear
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(809, 536);
            this.Controls.Add(this.lv_Alarm_Info);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.tlp_Cmd);
            this.Name = "frmError_Clear";
            this.Text = "ABT - 오류 해제";
            this.tlp_Cmd.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Cmd;
        private System.Windows.Forms.Button bt_Cancel;
        private System.Windows.Forms.Button bt_Accept;
        private System.Windows.Forms.Panel pn_Icon;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lb_Text;
        private System.Windows.Forms.ListView lv_Alarm_Info;
        private System.Windows.Forms.ColumnHeader lv_Header_Use;
        private System.Windows.Forms.ColumnHeader lv_Header_CH_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Code;
        private System.Windows.Forms.ColumnHeader lv_Header_Description;
    }
}