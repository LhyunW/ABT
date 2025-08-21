
namespace ABT
{
    partial class frmInput_Text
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
            this.tlp_Base = new System.Windows.Forms.TableLayoutPanel();
            this.pn_Cmd = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.bt_Cancel = new System.Windows.Forms.Button();
            this.lb_Title = new System.Windows.Forms.Label();
            this.txt_InputVal = new System.Windows.Forms.TextBox();
            this.tlp_Base.SuspendLayout();
            this.pn_Cmd.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Base
            // 
            this.tlp_Base.ColumnCount = 1;
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Base.Controls.Add(this.pn_Cmd, 0, 2);
            this.tlp_Base.Controls.Add(this.lb_Title, 0, 0);
            this.tlp_Base.Controls.Add(this.txt_InputVal, 0, 1);
            this.tlp_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Base.Name = "tlp_Base";
            this.tlp_Base.RowCount = 3;
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Base.Size = new System.Drawing.Size(444, 144);
            this.tlp_Base.TabIndex = 0;
            // 
            // pn_Cmd
            // 
            this.pn_Cmd.Controls.Add(this.button2);
            this.pn_Cmd.Controls.Add(this.bt_Cancel);
            this.pn_Cmd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pn_Cmd.Location = new System.Drawing.Point(3, 97);
            this.pn_Cmd.Name = "pn_Cmd";
            this.pn_Cmd.Size = new System.Drawing.Size(438, 44);
            this.pn_Cmd.TabIndex = 0;
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.button2.Dock = System.Windows.Forms.DockStyle.Right;
            this.button2.Location = new System.Drawing.Point(198, 0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(120, 44);
            this.button2.TabIndex = 1;
            this.button2.Text = "확  인";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // bt_Cancel
            // 
            this.bt_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bt_Cancel.Dock = System.Windows.Forms.DockStyle.Right;
            this.bt_Cancel.Location = new System.Drawing.Point(318, 0);
            this.bt_Cancel.Name = "bt_Cancel";
            this.bt_Cancel.Size = new System.Drawing.Size(120, 44);
            this.bt_Cancel.TabIndex = 0;
            this.bt_Cancel.Text = "취  소";
            this.bt_Cancel.UseVisualStyleBackColor = true;
            // 
            // lb_Title
            // 
            this.lb_Title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Title.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Title.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lb_Title.Location = new System.Drawing.Point(3, 0);
            this.lb_Title.Name = "lb_Title";
            this.lb_Title.Size = new System.Drawing.Size(438, 47);
            this.lb_Title.TabIndex = 1;
            this.lb_Title.Text = "Title 입력 자리";
            this.lb_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_InputVal
            // 
            this.txt_InputVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_InputVal.Font = new System.Drawing.Font("굴림", 15F);
            this.txt_InputVal.Location = new System.Drawing.Point(10, 57);
            this.txt_InputVal.Margin = new System.Windows.Forms.Padding(10);
            this.txt_InputVal.Name = "txt_InputVal";
            this.txt_InputVal.Size = new System.Drawing.Size(424, 30);
            this.txt_InputVal.TabIndex = 2;
            this.txt_InputVal.Click += new System.EventHandler(this.txt_InputVal_Click);
            this.txt_InputVal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_InputVal_KeyDown);
            // 
            // frmInput_Text
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(444, 144);
            this.ControlBox = false;
            this.Controls.Add(this.tlp_Base);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmInput_Text";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmInput_Text_Load);
            this.tlp_Base.ResumeLayout(false);
            this.tlp_Base.PerformLayout();
            this.pn_Cmd.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Base;
        private System.Windows.Forms.Panel pn_Cmd;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button bt_Cancel;
        private System.Windows.Forms.Label lb_Title;
        private System.Windows.Forms.TextBox txt_InputVal;
    }
}