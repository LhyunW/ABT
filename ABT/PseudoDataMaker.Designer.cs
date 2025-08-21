namespace ABT
{
    partial class PseudoDataMaker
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.rb_PV = new System.Windows.Forms.RadioButton();
            this.tb_chamber_pv = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tb_chiller_lpm_pv = new System.Windows.Forms.TextBox();
            this.rb_pv_chiller_lpm = new System.Windows.Forms.RadioButton();
            this.button2 = new System.Windows.Forms.Button();
            this.tb_chiller_pv = new System.Windows.Forms.TextBox();
            this.rb_pv_chiller = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.rb_PV);
            this.groupBox1.Controls.Add(this.tb_chamber_pv);
            this.groupBox1.Location = new System.Drawing.Point(13, 14);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(451, 97);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chamber";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(310, 41);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(102, 30);
            this.button1.TabIndex = 5;
            this.button1.Text = "Apply";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // rb_PV
            // 
            this.rb_PV.AutoSize = true;
            this.rb_PV.Checked = true;
            this.rb_PV.Location = new System.Drawing.Point(29, 41);
            this.rb_PV.Name = "rb_PV";
            this.rb_PV.Size = new System.Drawing.Size(52, 27);
            this.rb_PV.TabIndex = 3;
            this.rb_PV.TabStop = true;
            this.rb_PV.Text = "PV";
            this.rb_PV.UseVisualStyleBackColor = true;
            // 
            // tb_chamber_pv
            // 
            this.tb_chamber_pv.Location = new System.Drawing.Point(158, 41);
            this.tb_chamber_pv.Name = "tb_chamber_pv";
            this.tb_chamber_pv.Size = new System.Drawing.Size(100, 30);
            this.tb_chamber_pv.TabIndex = 2;
            this.tb_chamber_pv.Text = "25";
            this.tb_chamber_pv.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tb_chiller_lpm_pv);
            this.groupBox2.Controls.Add(this.rb_pv_chiller_lpm);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.tb_chiller_pv);
            this.groupBox2.Controls.Add(this.rb_pv_chiller);
            this.groupBox2.Location = new System.Drawing.Point(13, 136);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(451, 129);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Chiller";
            // 
            // tb_chiller__lpm_pv
            // 
            this.tb_chiller_lpm_pv.Location = new System.Drawing.Point(158, 74);
            this.tb_chiller_lpm_pv.Name = "tb_chiller__lpm_pv";
            this.tb_chiller_lpm_pv.Size = new System.Drawing.Size(100, 30);
            this.tb_chiller_lpm_pv.TabIndex = 9;
            this.tb_chiller_lpm_pv.Text = "5";
            this.tb_chiller_lpm_pv.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // rb_pv_chiller_lpm
            // 
            this.rb_pv_chiller_lpm.AutoSize = true;
            this.rb_pv_chiller_lpm.Location = new System.Drawing.Point(29, 74);
            this.rb_pv_chiller_lpm.Name = "rb_pv_chiller_lpm";
            this.rb_pv_chiller_lpm.Size = new System.Drawing.Size(93, 27);
            this.rb_pv_chiller_lpm.TabIndex = 8;
            this.rb_pv_chiller_lpm.Text = "LPM_PV";
            this.rb_pv_chiller_lpm.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(310, 41);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(102, 63);
            this.button2.TabIndex = 5;
            this.button2.Text = "Apply";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // tb_chiller_pv
            // 
            this.tb_chiller_pv.Location = new System.Drawing.Point(158, 40);
            this.tb_chiller_pv.Name = "tb_chiller_pv";
            this.tb_chiller_pv.Size = new System.Drawing.Size(100, 30);
            this.tb_chiller_pv.TabIndex = 4;
            this.tb_chiller_pv.Text = "25";
            this.tb_chiller_pv.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // rb_pv_chiller
            // 
            this.rb_pv_chiller.AutoSize = true;
            this.rb_pv_chiller.Checked = true;
            this.rb_pv_chiller.Location = new System.Drawing.Point(29, 41);
            this.rb_pv_chiller.Name = "rb_pv_chiller";
            this.rb_pv_chiller.Size = new System.Drawing.Size(52, 27);
            this.rb_pv_chiller.TabIndex = 3;
            this.rb_pv_chiller.TabStop = true;
            this.rb_pv_chiller.Text = "PV";
            this.rb_pv_chiller.UseVisualStyleBackColor = true;
            // 
            // PseudoDataMaker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(485, 312);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("맑은 고딕", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "PseudoDataMaker";
            this.Text = "PseudoDataMaker";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox tb_chiller_lpm_pv;
        private System.Windows.Forms.RadioButton rb_pv_chiller_lpm;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox tb_chiller_pv;
        private System.Windows.Forms.RadioButton rb_pv_chiller;
        private System.Windows.Forms.RadioButton rb_PV;
        private System.Windows.Forms.TextBox tb_chamber_pv;
    }
}