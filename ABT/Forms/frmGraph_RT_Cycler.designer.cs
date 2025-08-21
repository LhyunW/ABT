
namespace ABT
{
    partial class frmGraph_RT_Cycler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGraph_RT_Cycler));
            this.bt_Close = new System.Windows.Forms.Button();
            this.bt_ImgSave = new System.Windows.Forms.Button();
            this.tlp_Cmd_Bottom = new System.Windows.Forms.TableLayoutPanel();
            this.bt_RangeSet = new System.Windows.Forms.Button();
            this.pn_Cmd = new System.Windows.Forms.Panel();
            this.tlp_Cmd_Top = new System.Windows.Forms.TableLayoutPanel();
            this.chb_AutoFit = new System.Windows.Forms.CheckBox();
            this.lb_Ch_No = new System.Windows.Forms.Label();
            this.chb_Volt = new System.Windows.Forms.CheckBox();
            this.chb_Curr = new System.Windows.Forms.CheckBox();
            this.chb_Capa = new System.Windows.Forms.CheckBox();
            this.Graph_RealTime = new ScottPlot.FormsPlot();
            this.tlp_Cmd_Bottom.SuspendLayout();
            this.pn_Cmd.SuspendLayout();
            this.tlp_Cmd_Top.SuspendLayout();
            this.SuspendLayout();
            // 
            // bt_Close
            // 
            this.bt_Close.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Close.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Close.Location = new System.Drawing.Point(637, 3);
            this.bt_Close.Name = "bt_Close";
            this.bt_Close.Size = new System.Drawing.Size(144, 44);
            this.bt_Close.TabIndex = 1;
            this.bt_Close.Text = "Close";
            this.bt_Close.UseVisualStyleBackColor = true;
            this.bt_Close.Click += new System.EventHandler(this.bt_Close_Click);
            // 
            // bt_ImgSave
            // 
            this.bt_ImgSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_ImgSave.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_ImgSave.Location = new System.Drawing.Point(447, 3);
            this.bt_ImgSave.Name = "bt_ImgSave";
            this.bt_ImgSave.Size = new System.Drawing.Size(174, 44);
            this.bt_ImgSave.TabIndex = 2;
            this.bt_ImgSave.Text = "Save Trend Graph";
            this.bt_ImgSave.UseVisualStyleBackColor = true;
            this.bt_ImgSave.Click += new System.EventHandler(this.bt_ImgSave_Click);
            // 
            // tlp_Cmd_Bottom
            // 
            this.tlp_Cmd_Bottom.ColumnCount = 5;
            this.tlp_Cmd_Bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tlp_Cmd_Bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd_Bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlp_Cmd_Bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlp_Cmd_Bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Cmd_Bottom.Controls.Add(this.bt_RangeSet, 0, 0);
            this.tlp_Cmd_Bottom.Controls.Add(this.bt_ImgSave, 2, 0);
            this.tlp_Cmd_Bottom.Controls.Add(this.bt_Close, 4, 0);
            this.tlp_Cmd_Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlp_Cmd_Bottom.Location = new System.Drawing.Point(0, 411);
            this.tlp_Cmd_Bottom.Name = "tlp_Cmd_Bottom";
            this.tlp_Cmd_Bottom.RowCount = 1;
            this.tlp_Cmd_Bottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd_Bottom.Size = new System.Drawing.Size(784, 50);
            this.tlp_Cmd_Bottom.TabIndex = 7;
            // 
            // bt_RangeSet
            // 
            this.bt_RangeSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_RangeSet.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_RangeSet.Location = new System.Drawing.Point(3, 3);
            this.bt_RangeSet.Name = "bt_RangeSet";
            this.bt_RangeSet.Size = new System.Drawing.Size(194, 44);
            this.bt_RangeSet.TabIndex = 11;
            this.bt_RangeSet.Text = "Trend Graph Setting";
            this.bt_RangeSet.UseVisualStyleBackColor = true;
            this.bt_RangeSet.Click += new System.EventHandler(this.bt_RangeSet_Click);
            // 
            // pn_Cmd
            // 
            this.pn_Cmd.Controls.Add(this.tlp_Cmd_Top);
            this.pn_Cmd.Dock = System.Windows.Forms.DockStyle.Top;
            this.pn_Cmd.Location = new System.Drawing.Point(0, 0);
            this.pn_Cmd.Name = "pn_Cmd";
            this.pn_Cmd.Padding = new System.Windows.Forms.Padding(10);
            this.pn_Cmd.Size = new System.Drawing.Size(784, 45);
            this.pn_Cmd.TabIndex = 9;
            // 
            // tlp_Cmd_Top
            // 
            this.tlp_Cmd_Top.ColumnCount = 7;
            this.tlp_Cmd_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlp_Cmd_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlp_Cmd_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd_Top.Controls.Add(this.chb_AutoFit, 2, 0);
            this.tlp_Cmd_Top.Controls.Add(this.lb_Ch_No, 0, 0);
            this.tlp_Cmd_Top.Controls.Add(this.chb_Volt, 4, 0);
            this.tlp_Cmd_Top.Controls.Add(this.chb_Curr, 5, 0);
            this.tlp_Cmd_Top.Controls.Add(this.chb_Capa, 6, 0);
            this.tlp_Cmd_Top.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Cmd_Top.Location = new System.Drawing.Point(10, 10);
            this.tlp_Cmd_Top.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Cmd_Top.Name = "tlp_Cmd_Top";
            this.tlp_Cmd_Top.RowCount = 1;
            this.tlp_Cmd_Top.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd_Top.Size = new System.Drawing.Size(764, 25);
            this.tlp_Cmd_Top.TabIndex = 2;
            // 
            // chb_AutoFit
            // 
            this.chb_AutoFit.AutoSize = true;
            this.chb_AutoFit.Checked = true;
            this.chb_AutoFit.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_AutoFit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_AutoFit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_AutoFit.Location = new System.Drawing.Point(234, 0);
            this.chb_AutoFit.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.chb_AutoFit.Name = "chb_AutoFit";
            this.chb_AutoFit.Size = new System.Drawing.Size(110, 25);
            this.chb_AutoFit.TabIndex = 11;
            this.chb_AutoFit.Text = "Auto Fit";
            this.chb_AutoFit.UseVisualStyleBackColor = true;
            // 
            // lb_Ch_No
            // 
            this.lb_Ch_No.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Ch_No.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Ch_No.Location = new System.Drawing.Point(5, 0);
            this.lb_Ch_No.Margin = new System.Windows.Forms.Padding(5, 0, 3, 0);
            this.lb_Ch_No.Name = "lb_Ch_No";
            this.lb_Ch_No.Size = new System.Drawing.Size(242, 25);
            this.lb_Ch_No.TabIndex = 0;
            this.lb_Ch_No.Text = "CH : 0 Cycler 실시간 그래프";
            this.lb_Ch_No.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chb_Volt
            // 
            this.chb_Volt.AutoSize = true;
            this.chb_Volt.Checked = true;
            this.chb_Volt.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Volt.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Volt.Location = new System.Drawing.Point(414, 0);
            this.chb_Volt.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.chb_Volt.Name = "chb_Volt";
            this.chb_Volt.Size = new System.Drawing.Size(110, 25);
            this.chb_Volt.TabIndex = 1;
            this.chb_Volt.Text = "Voltage";
            this.chb_Volt.UseVisualStyleBackColor = true;
            this.chb_Volt.CheckedChanged += new System.EventHandler(this.chb_Volt_CheckedChanged);
            // 
            // chb_Curr
            // 
            this.chb_Curr.AutoSize = true;
            this.chb_Curr.Checked = true;
            this.chb_Curr.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_Curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Curr.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Curr.Location = new System.Drawing.Point(534, 0);
            this.chb_Curr.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.chb_Curr.Name = "chb_Curr";
            this.chb_Curr.Size = new System.Drawing.Size(110, 25);
            this.chb_Curr.TabIndex = 2;
            this.chb_Curr.Text = "Current";
            this.chb_Curr.UseVisualStyleBackColor = true;
            this.chb_Curr.CheckedChanged += new System.EventHandler(this.chb_Curr_CheckedChanged);
            // 
            // chb_Capa
            // 
            this.chb_Capa.AutoSize = true;
            this.chb_Capa.Checked = true;
            this.chb_Capa.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_Capa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Capa.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Capa.Location = new System.Drawing.Point(654, 0);
            this.chb_Capa.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.chb_Capa.Name = "chb_Capa";
            this.chb_Capa.Size = new System.Drawing.Size(110, 25);
            this.chb_Capa.TabIndex = 3;
            this.chb_Capa.Text = "Capacity";
            this.chb_Capa.UseVisualStyleBackColor = true;
            this.chb_Capa.CheckedChanged += new System.EventHandler(this.chb_Capa_CheckedChanged);
            // 
            // Graph_RealTime
            // 
            this.Graph_RealTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Graph_RealTime.Location = new System.Drawing.Point(0, 45);
            this.Graph_RealTime.Margin = new System.Windows.Forms.Padding(0);
            this.Graph_RealTime.Name = "Graph_RealTime";
            this.Graph_RealTime.Size = new System.Drawing.Size(784, 366);
            this.Graph_RealTime.TabIndex = 11;
            // 
            // frmGraph_RT_Cycler
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.Graph_RealTime);
            this.Controls.Add(this.pn_Cmd);
            this.Controls.Add(this.tlp_Cmd_Bottom);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmGraph_RT_Cycler";
            this.Text = "ABTProV2 - Realtime Trend Graph (Cycler)";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmGraph_RT_Cycler_FormClosed);
            this.Load += new System.EventHandler(this.frmGraph_Realtime_Load);
            this.tlp_Cmd_Bottom.ResumeLayout(false);
            this.pn_Cmd.ResumeLayout(false);
            this.tlp_Cmd_Top.ResumeLayout(false);
            this.tlp_Cmd_Top.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button bt_ImgSave;
        private System.Windows.Forms.Button bt_Close;
        private System.Windows.Forms.TableLayoutPanel tlp_Cmd_Bottom;
        private System.Windows.Forms.Panel pn_Cmd;
        private System.Windows.Forms.TableLayoutPanel tlp_Cmd_Top;
        private System.Windows.Forms.Label lb_Ch_No;
        private System.Windows.Forms.CheckBox chb_Volt;
        private System.Windows.Forms.CheckBox chb_Curr;
        private System.Windows.Forms.CheckBox chb_Capa;
        private System.Windows.Forms.CheckBox chb_AutoFit;
        private System.Windows.Forms.Button bt_RangeSet;
        private ScottPlot.FormsPlot Graph_RealTime;
    }
}