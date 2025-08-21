
namespace ABT
{
    partial class frmEMG_Msg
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
            this.bt_Accept = new System.Windows.Forms.Button();
            this.tlp_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Cancel = new System.Windows.Forms.Button();
            this.pn_Icon = new System.Windows.Forms.Panel();
            this.lb_Text = new System.Windows.Forms.Label();
            this.tlp_Cmd.SuspendLayout();
            this.SuspendLayout();
            // 
            // bt_Accept
            // 
            this.bt_Accept.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bt_Accept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Accept.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.bt_Accept.Location = new System.Drawing.Point(110, 3);
            this.bt_Accept.Name = "bt_Accept";
            this.bt_Accept.Size = new System.Drawing.Size(244, 51);
            this.bt_Accept.TabIndex = 0;
            this.bt_Accept.Text = "비상 정지";
            this.bt_Accept.UseVisualStyleBackColor = true;
            // 
            // tlp_Cmd
            // 
            this.tlp_Cmd.ColumnCount = 5;
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Cmd.Controls.Add(this.bt_Cancel, 3, 0);
            this.tlp_Cmd.Controls.Add(this.bt_Accept, 1, 0);
            this.tlp_Cmd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlp_Cmd.Location = new System.Drawing.Point(0, 154);
            this.tlp_Cmd.Name = "tlp_Cmd";
            this.tlp_Cmd.RowCount = 1;
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.Size = new System.Drawing.Size(734, 57);
            this.tlp_Cmd.TabIndex = 1;
            // 
            // bt_Cancel
            // 
            this.bt_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bt_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Cancel.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.bt_Cancel.Location = new System.Drawing.Point(380, 3);
            this.bt_Cancel.Name = "bt_Cancel";
            this.bt_Cancel.Size = new System.Drawing.Size(244, 51);
            this.bt_Cancel.TabIndex = 2;
            this.bt_Cancel.Text = "취  소";
            this.bt_Cancel.UseVisualStyleBackColor = true;
            // 
            // pn_Icon
            // 
            this.pn_Icon.BackgroundImage = global::ABT.Properties.Resources.Emergency;
            this.pn_Icon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pn_Icon.Dock = System.Windows.Forms.DockStyle.Left;
            this.pn_Icon.Location = new System.Drawing.Point(0, 0);
            this.pn_Icon.Name = "pn_Icon";
            this.pn_Icon.Size = new System.Drawing.Size(154, 154);
            this.pn_Icon.TabIndex = 2;
            // 
            // lb_Text
            // 
            this.lb_Text.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Text.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold);
            this.lb_Text.ForeColor = System.Drawing.Color.IndianRed;
            this.lb_Text.Location = new System.Drawing.Point(154, 0);
            this.lb_Text.Name = "lb_Text";
            this.lb_Text.Size = new System.Drawing.Size(580, 154);
            this.lb_Text.TabIndex = 3;
            this.lb_Text.Text = "비상정지(Emergency)를 진행 하시겠습니까?";
            this.lb_Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmEMG_Msg
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(734, 211);
            this.ControlBox = false;
            this.Controls.Add(this.lb_Text);
            this.Controls.Add(this.pn_Icon);
            this.Controls.Add(this.tlp_Cmd);
            this.Name = "frmEMG_Msg";
            this.Text = "ABT - 비상 정지 작업 확인";
            this.tlp_Cmd.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bt_Accept;
        private System.Windows.Forms.TableLayoutPanel tlp_Cmd;
        private System.Windows.Forms.Button bt_Cancel;
        private System.Windows.Forms.Panel pn_Icon;
        private System.Windows.Forms.Label lb_Text;
    }
}