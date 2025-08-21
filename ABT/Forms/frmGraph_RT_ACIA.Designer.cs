
namespace ABT
{
    partial class frmGraph_RT_ACIA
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGraph_RT_ACIA));
            this.lb_Ch_No = new System.Windows.Forms.Label();
            this.tlp_ACIA_Base = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_AC_Imp = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_Bode_theta = new System.Windows.Forms.TableLayoutPanel();
            this.bodeT = new ABT.ucBodePLot();
            this.nyqu = new ABT.ucNyquistPlot();
            this.tlp_Bode_Z = new System.Windows.Forms.TableLayoutPanel();
            this.bodeZ = new ABT.ucBodePLot();
            this.bt_Close = new System.Windows.Forms.Button();
            this.tlp_ACIA_Base.SuspendLayout();
            this.tlp_AC_Imp.SuspendLayout();
            this.tlp_Bode_theta.SuspendLayout();
            this.tlp_Bode_Z.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_Ch_No
            // 
            this.lb_Ch_No.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_Ch_No.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Ch_No.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Ch_No.Location = new System.Drawing.Point(10, 10);
            this.lb_Ch_No.Margin = new System.Windows.Forms.Padding(5);
            this.lb_Ch_No.Name = "lb_Ch_No";
            this.lb_Ch_No.Size = new System.Drawing.Size(1154, 35);
            this.lb_Ch_No.TabIndex = 0;
            this.lb_Ch_No.Text = "CH : 0 ACIA 실시간 그래프";
            this.lb_Ch_No.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlp_ACIA_Base
            // 
            this.tlp_ACIA_Base.ColumnCount = 1;
            this.tlp_ACIA_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_ACIA_Base.Controls.Add(this.tlp_AC_Imp, 0, 1);
            this.tlp_ACIA_Base.Controls.Add(this.lb_Ch_No, 0, 0);
            this.tlp_ACIA_Base.Controls.Add(this.bt_Close, 0, 2);
            this.tlp_ACIA_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_ACIA_Base.Location = new System.Drawing.Point(5, 5);
            this.tlp_ACIA_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_ACIA_Base.Name = "tlp_ACIA_Base";
            this.tlp_ACIA_Base.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_ACIA_Base.RowCount = 3;
            this.tlp_ACIA_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlp_ACIA_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_ACIA_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_ACIA_Base.Size = new System.Drawing.Size(1174, 501);
            this.tlp_ACIA_Base.TabIndex = 1;
            // 
            // tlp_AC_Imp
            // 
            this.tlp_AC_Imp.BackColor = System.Drawing.Color.White;
            this.tlp_AC_Imp.ColumnCount = 5;
            this.tlp_AC_Imp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_AC_Imp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 450F));
            this.tlp_AC_Imp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.tlp_AC_Imp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.tlp_AC_Imp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_AC_Imp.Controls.Add(this.tlp_Bode_theta, 3, 0);
            this.tlp_AC_Imp.Controls.Add(this.nyqu, 1, 0);
            this.tlp_AC_Imp.Controls.Add(this.tlp_Bode_Z, 2, 0);
            this.tlp_AC_Imp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_AC_Imp.Location = new System.Drawing.Point(5, 50);
            this.tlp_AC_Imp.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_AC_Imp.Name = "tlp_AC_Imp";
            this.tlp_AC_Imp.RowCount = 1;
            this.tlp_AC_Imp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_AC_Imp.Size = new System.Drawing.Size(1164, 396);
            this.tlp_AC_Imp.TabIndex = 1;
            // 
            // tlp_Bode_theta
            // 
            this.tlp_Bode_theta.ColumnCount = 1;
            this.tlp_Bode_theta.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Bode_theta.Controls.Add(this.bodeT, 0, 1);
            this.tlp_Bode_theta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Bode_theta.Location = new System.Drawing.Point(807, 0);
            this.tlp_Bode_theta.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Bode_theta.Name = "tlp_Bode_theta";
            this.tlp_Bode_theta.RowCount = 3;
            this.tlp_Bode_theta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Bode_theta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlp_Bode_theta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Bode_theta.Size = new System.Drawing.Size(350, 396);
            this.tlp_Bode_theta.TabIndex = 2;
            // 
            // bodeT
            // 
            this.bodeT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodeT.Location = new System.Drawing.Point(0, 73);
            this.bodeT.Margin = new System.Windows.Forms.Padding(0);
            this.bodeT.MtActiveGraphIndex = 0;
            this.bodeT.MtActivePointIndex = 0;
            this.bodeT.mtBodeType = ABT.ucBodePLot.BODETYPE.Theta;
            this.bodeT.mtCoordThetaMaxY = 25D;
            this.bodeT.mtCoordThetaMinY = 0D;
            this.bodeT.mtCoordZImpMaxY = 0.1D;
            this.bodeT.mtCoordZImpMinY = 0.001D;
            this.bodeT.mtEnableAutoScaling = false;
            this.bodeT.mtGraphBackgroundColor = System.Drawing.Color.Transparent;
            this.bodeT.mtMaxFrequency = 4000D;
            this.bodeT.Name = "bodeT";
            this.bodeT.Size = new System.Drawing.Size(350, 250);
            this.bodeT.TabIndex = 0;
            // 
            // nyqu
            // 
            this.nyqu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nyqu.Location = new System.Drawing.Point(7, 0);
            this.nyqu.Margin = new System.Windows.Forms.Padding(0);
            this.nyqu.MtActiveGraphIndex = 0;
            this.nyqu.MtActivePointIndex = 0;
            this.nyqu.mtEnableAutoScaling = true;
            this.nyqu.mtGraphBackgroundColor = System.Drawing.Color.Transparent;
            this.nyqu.mtMaxFrequency = 4000D;
            this.nyqu.mtZoomingEnable = true;
            this.nyqu.Name = "nyqu";
            this.nyqu.Size = new System.Drawing.Size(450, 396);
            this.nyqu.TabIndex = 0;
            // 
            // tlp_Bode_Z
            // 
            this.tlp_Bode_Z.ColumnCount = 1;
            this.tlp_Bode_Z.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Bode_Z.Controls.Add(this.bodeZ, 0, 1);
            this.tlp_Bode_Z.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Bode_Z.Location = new System.Drawing.Point(457, 0);
            this.tlp_Bode_Z.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Bode_Z.Name = "tlp_Bode_Z";
            this.tlp_Bode_Z.RowCount = 3;
            this.tlp_Bode_Z.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Bode_Z.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlp_Bode_Z.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Bode_Z.Size = new System.Drawing.Size(350, 396);
            this.tlp_Bode_Z.TabIndex = 1;
            // 
            // bodeZ
            // 
            this.bodeZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodeZ.Location = new System.Drawing.Point(0, 73);
            this.bodeZ.Margin = new System.Windows.Forms.Padding(0);
            this.bodeZ.MtActiveGraphIndex = 0;
            this.bodeZ.MtActivePointIndex = 0;
            this.bodeZ.mtBodeType = ABT.ucBodePLot.BODETYPE.Z_Impedance;
            this.bodeZ.mtCoordThetaMaxY = 25D;
            this.bodeZ.mtCoordThetaMinY = 0D;
            this.bodeZ.mtCoordZImpMaxY = 0.1D;
            this.bodeZ.mtCoordZImpMinY = 0.001D;
            this.bodeZ.mtEnableAutoScaling = false;
            this.bodeZ.mtGraphBackgroundColor = System.Drawing.Color.Transparent;
            this.bodeZ.mtMaxFrequency = 4000D;
            this.bodeZ.Name = "bodeZ";
            this.bodeZ.Size = new System.Drawing.Size(350, 250);
            this.bodeZ.TabIndex = 0;
            // 
            // bt_Close
            // 
            this.bt_Close.Dock = System.Windows.Forms.DockStyle.Right;
            this.bt_Close.Location = new System.Drawing.Point(1014, 451);
            this.bt_Close.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Close.Name = "bt_Close";
            this.bt_Close.Size = new System.Drawing.Size(150, 40);
            this.bt_Close.TabIndex = 2;
            this.bt_Close.Text = "Close";
            this.bt_Close.UseVisualStyleBackColor = true;
            this.bt_Close.Click += new System.EventHandler(this.bt_Close_Click);
            // 
            // frmGraph_RT_ACIA
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1184, 511);
            this.Controls.Add(this.tlp_ACIA_Base);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmGraph_RT_ACIA";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "ABTProV2 - Realtime Trend Graph (ACIA)";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmGraph_RT_ACIA_FormClosed);
            this.Load += new System.EventHandler(this.frmGraph_ACIA_RealTime_Load);
            this.tlp_ACIA_Base.ResumeLayout(false);
            this.tlp_AC_Imp.ResumeLayout(false);
            this.tlp_Bode_theta.ResumeLayout(false);
            this.tlp_Bode_Z.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lb_Ch_No;
        private System.Windows.Forms.TableLayoutPanel tlp_ACIA_Base;
        private System.Windows.Forms.TableLayoutPanel tlp_AC_Imp;
        private System.Windows.Forms.TableLayoutPanel tlp_Bode_theta;
        private ucBodePLot bodeT;
        private ucNyquistPlot nyqu;
        private System.Windows.Forms.TableLayoutPanel tlp_Bode_Z;
        private ucBodePLot bodeZ;
        private System.Windows.Forms.Button bt_Close;
    }
}