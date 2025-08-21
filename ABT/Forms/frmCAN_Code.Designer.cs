
namespace ABT
{
    partial class frmCAN_Code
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
            this.bt_Close = new System.Windows.Forms.Button();
            this.lb_Notice = new System.Windows.Forms.Label();
            this.lv_Code_Info = new System.Windows.Forms.ListView();
            this.lv_Header_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Description = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Signal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_Base = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_Cmd.SuspendLayout();
            this.tlp_Base.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Cmd
            // 
            this.tlp_Cmd.ColumnCount = 3;
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Cmd.Controls.Add(this.bt_Close, 2, 0);
            this.tlp_Cmd.Controls.Add(this.lb_Notice, 0, 0);
            this.tlp_Cmd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Cmd.Location = new System.Drawing.Point(0, 0);
            this.tlp_Cmd.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Cmd.Name = "tlp_Cmd";
            this.tlp_Cmd.RowCount = 1;
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.Size = new System.Drawing.Size(1036, 38);
            this.tlp_Cmd.TabIndex = 0;
            // 
            // bt_Close
            // 
            this.bt_Close.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Close.Location = new System.Drawing.Point(889, 4);
            this.bt_Close.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.bt_Close.Name = "bt_Close";
            this.bt_Close.Size = new System.Drawing.Size(144, 30);
            this.bt_Close.TabIndex = 2;
            this.bt_Close.Text = "닫  기";
            this.bt_Close.UseVisualStyleBackColor = true;
            // 
            // lb_Notice
            // 
            this.lb_Notice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Notice.Location = new System.Drawing.Point(7, 7);
            this.lb_Notice.Margin = new System.Windows.Forms.Padding(7);
            this.lb_Notice.Name = "lb_Notice";
            this.lb_Notice.Size = new System.Drawing.Size(852, 24);
            this.lb_Notice.TabIndex = 3;
            this.lb_Notice.Text = "등록된 CAN Code를 표시합니다.";
            this.lb_Notice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lv_Code_Info
            // 
            this.lv_Code_Info.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Code_Info.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_No,
            this.lv_Header_Code,
            this.lv_Header_Name,
            this.lv_Header_Description,
            this.lv_Header_Signal});
            this.lv_Code_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Code_Info.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lv_Code_Info.FullRowSelect = true;
            this.lv_Code_Info.GridLines = true;
            this.lv_Code_Info.HideSelection = false;
            this.lv_Code_Info.Location = new System.Drawing.Point(3, 42);
            this.lv_Code_Info.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_Code_Info.MultiSelect = false;
            this.lv_Code_Info.Name = "lv_Code_Info";
            this.lv_Code_Info.Size = new System.Drawing.Size(1030, 660);
            this.lv_Code_Info.TabIndex = 4;
            this.lv_Code_Info.UseCompatibleStateImageBehavior = false;
            this.lv_Code_Info.View = System.Windows.Forms.View.Details;
            // 
            // lv_Header_No
            // 
            this.lv_Header_No.Text = "No";
            this.lv_Header_No.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_No.Width = 80;
            // 
            // lv_Header_Code
            // 
            this.lv_Header_Code.Text = "Code";
            this.lv_Header_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Code.Width = 100;
            // 
            // lv_Header_Name
            // 
            this.lv_Header_Name.Text = "Name";
            this.lv_Header_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Name.Width = 250;
            // 
            // lv_Header_Description
            // 
            this.lv_Header_Description.Text = "Description";
            this.lv_Header_Description.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Description.Width = 450;
            // 
            // lv_Header_Signal
            // 
            this.lv_Header_Signal.Text = "Signal Name";
            this.lv_Header_Signal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Signal.Width = 120;
            // 
            // tlp_Base
            // 
            this.tlp_Base.ColumnCount = 1;
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.Controls.Add(this.lv_Code_Info, 0, 1);
            this.tlp_Base.Controls.Add(this.tlp_Cmd, 0, 0);
            this.tlp_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Base.Location = new System.Drawing.Point(5, 6);
            this.tlp_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Base.Name = "tlp_Base";
            this.tlp_Base.RowCount = 2;
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Base.Size = new System.Drawing.Size(1036, 706);
            this.tlp_Base.TabIndex = 0;
            // 
            // frmCAN_Code
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1046, 718);
            this.Controls.Add(this.tlp_Base);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmCAN_Code";
            this.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Text = "ABT - CAN CODE";
            this.tlp_Cmd.ResumeLayout(false);
            this.tlp_Base.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Cmd;
        private System.Windows.Forms.Button bt_Close;
        private System.Windows.Forms.Label lb_Notice;
        private System.Windows.Forms.ListView lv_Code_Info;
        private System.Windows.Forms.ColumnHeader lv_Header_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Code;
        private System.Windows.Forms.ColumnHeader lv_Header_Name;
        private System.Windows.Forms.ColumnHeader lv_Header_Description;
        private System.Windows.Forms.TableLayoutPanel tlp_Base;
        private System.Windows.Forms.ColumnHeader lv_Header_Signal;
    }
}