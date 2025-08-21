
namespace ABT
{
    partial class frmCH_Status_Popup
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
            this.tlp_Popup_Base = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Cancel = new System.Windows.Forms.Button();
            this.bt_Work_NextStep = new System.Windows.Forms.Button();
            this.bt_Work_Continuous = new System.Windows.Forms.Button();
            this.bt_Alarm_Clear = new System.Windows.Forms.Button();
            this.bt_Work_Stop = new System.Windows.Forms.Button();
            this.tlp_Popup_Base.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Popup_Base
            // 
            this.tlp_Popup_Base.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tlp_Popup_Base.ColumnCount = 1;
            this.tlp_Popup_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Popup_Base.Controls.Add(this.bt_Cancel, 0, 4);
            this.tlp_Popup_Base.Controls.Add(this.bt_Work_NextStep, 0, 2);
            this.tlp_Popup_Base.Controls.Add(this.bt_Work_Continuous, 0, 1);
            this.tlp_Popup_Base.Controls.Add(this.bt_Alarm_Clear, 0, 0);
            this.tlp_Popup_Base.Controls.Add(this.bt_Work_Stop, 0, 3);
            this.tlp_Popup_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Popup_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Popup_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Popup_Base.Name = "tlp_Popup_Base";
            this.tlp_Popup_Base.RowCount = 5;
            this.tlp_Popup_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Popup_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Popup_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Popup_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Popup_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlp_Popup_Base.Size = new System.Drawing.Size(175, 218);
            this.tlp_Popup_Base.TabIndex = 0;
            // 
            // bt_Cancel
            // 
            this.bt_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bt_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Cancel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Cancel.Location = new System.Drawing.Point(6, 178);
            this.bt_Cancel.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Cancel.Name = "bt_Cancel";
            this.bt_Cancel.Size = new System.Drawing.Size(163, 34);
            this.bt_Cancel.TabIndex = 4;
            this.bt_Cancel.Text = "취 소";
            this.bt_Cancel.UseVisualStyleBackColor = true;
            this.bt_Cancel.Click += new System.EventHandler(this.bt_Cancel_Click);
            // 
            // bt_Work_NextStep
            // 
            this.bt_Work_NextStep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Work_NextStep.Enabled = false;
            this.bt_Work_NextStep.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Work_NextStep.Location = new System.Drawing.Point(6, 92);
            this.bt_Work_NextStep.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Work_NextStep.Name = "bt_Work_NextStep";
            this.bt_Work_NextStep.Size = new System.Drawing.Size(163, 32);
            this.bt_Work_NextStep.TabIndex = 2;
            this.bt_Work_NextStep.Text = "다음 Step";
            this.bt_Work_NextStep.UseVisualStyleBackColor = true;
            this.bt_Work_NextStep.Click += new System.EventHandler(this.bt_Work_NextStep_Click);
            // 
            // bt_Work_Continuous
            // 
            this.bt_Work_Continuous.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Work_Continuous.Enabled = false;
            this.bt_Work_Continuous.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Work_Continuous.Location = new System.Drawing.Point(6, 49);
            this.bt_Work_Continuous.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Work_Continuous.Name = "bt_Work_Continuous";
            this.bt_Work_Continuous.Size = new System.Drawing.Size(163, 32);
            this.bt_Work_Continuous.TabIndex = 1;
            this.bt_Work_Continuous.Text = "작업 계속";
            this.bt_Work_Continuous.UseVisualStyleBackColor = true;
            this.bt_Work_Continuous.Click += new System.EventHandler(this.bt_Work_Continuous_Click);
            // 
            // bt_Alarm_Clear
            // 
            this.bt_Alarm_Clear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Alarm_Clear.Enabled = false;
            this.bt_Alarm_Clear.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Alarm_Clear.Location = new System.Drawing.Point(6, 6);
            this.bt_Alarm_Clear.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Alarm_Clear.Name = "bt_Alarm_Clear";
            this.bt_Alarm_Clear.Size = new System.Drawing.Size(163, 32);
            this.bt_Alarm_Clear.TabIndex = 0;
            this.bt_Alarm_Clear.Text = "알람 해지";
            this.bt_Alarm_Clear.UseVisualStyleBackColor = true;
            this.bt_Alarm_Clear.Click += new System.EventHandler(this.bt_Alarm_Clear_Click);
            // 
            // bt_Work_Stop
            // 
            this.bt_Work_Stop.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bt_Work_Stop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Work_Stop.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Work_Stop.Location = new System.Drawing.Point(6, 135);
            this.bt_Work_Stop.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Work_Stop.Name = "bt_Work_Stop";
            this.bt_Work_Stop.Size = new System.Drawing.Size(163, 32);
            this.bt_Work_Stop.TabIndex = 3;
            this.bt_Work_Stop.Text = "작업 중지";
            this.bt_Work_Stop.UseVisualStyleBackColor = true;
            this.bt_Work_Stop.Click += new System.EventHandler(this.bt_Work_Stop_Click);
            // 
            // frmCH_Status_Popup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(175, 218);
            this.Controls.Add(this.tlp_Popup_Base);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmCH_Status_Popup";
            this.Text = "frmCH_Status_Popup";
            this.Load += new System.EventHandler(this.frmCH_Status_Popup_Load);
            this.tlp_Popup_Base.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Popup_Base;
        private System.Windows.Forms.Button bt_Work_Continuous;
        private System.Windows.Forms.Button bt_Alarm_Clear;
        private System.Windows.Forms.Button bt_Cancel;
        private System.Windows.Forms.Button bt_Work_NextStep;
        private System.Windows.Forms.Button bt_Work_Stop;
    }
}