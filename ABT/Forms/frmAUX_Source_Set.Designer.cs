
namespace ABT
{
    partial class frmAUX_Source_Set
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
            this.tlp_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Cancel = new System.Windows.Forms.Button();
            this.bt_OK = new System.Windows.Forms.Button();
            this.grb_AUX_List = new System.Windows.Forms.GroupBox();
            this.lv_AUX_Volt = new System.Windows.Forms.ListView();
            this.lv_V_Col_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_V_Col_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_V_Col_Lower = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_V_Col_Upper = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_Base.SuspendLayout();
            this.tlp_Cmd.SuspendLayout();
            this.grb_AUX_List.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Base
            // 
            this.tlp_Base.ColumnCount = 1;
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Base.Controls.Add(this.tlp_Cmd, 0, 1);
            this.tlp_Base.Controls.Add(this.grb_AUX_List, 0, 0);
            this.tlp_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Base.Name = "tlp_Base";
            this.tlp_Base.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_Base.RowCount = 2;
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlp_Base.Size = new System.Drawing.Size(484, 561);
            this.tlp_Base.TabIndex = 1;
            // 
            // tlp_Cmd
            // 
            this.tlp_Cmd.ColumnCount = 3;
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Cmd.Controls.Add(this.bt_Cancel, 2, 0);
            this.tlp_Cmd.Controls.Add(this.bt_OK, 1, 0);
            this.tlp_Cmd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Cmd.Location = new System.Drawing.Point(5, 511);
            this.tlp_Cmd.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Cmd.Name = "tlp_Cmd";
            this.tlp_Cmd.RowCount = 1;
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlp_Cmd.Size = new System.Drawing.Size(474, 45);
            this.tlp_Cmd.TabIndex = 7;
            // 
            // bt_Cancel
            // 
            this.bt_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Cancel.Location = new System.Drawing.Point(329, 5);
            this.bt_Cancel.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Cancel.Name = "bt_Cancel";
            this.bt_Cancel.Size = new System.Drawing.Size(140, 35);
            this.bt_Cancel.TabIndex = 0;
            this.bt_Cancel.Text = "취 소";
            this.bt_Cancel.UseVisualStyleBackColor = true;
            this.bt_Cancel.Click += new System.EventHandler(this.bt_Cancel_Click);
            // 
            // bt_OK
            // 
            this.bt_OK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_OK.Location = new System.Drawing.Point(179, 5);
            this.bt_OK.Margin = new System.Windows.Forms.Padding(5);
            this.bt_OK.Name = "bt_OK";
            this.bt_OK.Size = new System.Drawing.Size(140, 35);
            this.bt_OK.TabIndex = 1;
            this.bt_OK.Text = "적 용";
            this.bt_OK.UseVisualStyleBackColor = true;
            this.bt_OK.Click += new System.EventHandler(this.bt_Ok_Click);
            // 
            // grb_AUX_List
            // 
            this.grb_AUX_List.Controls.Add(this.lv_AUX_Volt);
            this.grb_AUX_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_AUX_List.Location = new System.Drawing.Point(5, 5);
            this.grb_AUX_List.Margin = new System.Windows.Forms.Padding(0);
            this.grb_AUX_List.Name = "grb_AUX_List";
            this.grb_AUX_List.Padding = new System.Windows.Forms.Padding(5);
            this.grb_AUX_List.Size = new System.Drawing.Size(474, 506);
            this.grb_AUX_List.TabIndex = 8;
            this.grb_AUX_List.TabStop = false;
            this.grb_AUX_List.Text = "AUX Source Set";
            // 
            // lv_AUX_Volt
            // 
            this.lv_AUX_Volt.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_AUX_Volt.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_V_Col_No,
            this.lv_V_Col_Name,
            this.lv_V_Col_Lower,
            this.lv_V_Col_Upper});
            this.lv_AUX_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_AUX_Volt.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lv_AUX_Volt.FullRowSelect = true;
            this.lv_AUX_Volt.GridLines = true;
            this.lv_AUX_Volt.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_AUX_Volt.HideSelection = false;
            this.lv_AUX_Volt.Location = new System.Drawing.Point(5, 19);
            this.lv_AUX_Volt.Margin = new System.Windows.Forms.Padding(5);
            this.lv_AUX_Volt.MultiSelect = false;
            this.lv_AUX_Volt.Name = "lv_AUX_Volt";
            this.lv_AUX_Volt.Size = new System.Drawing.Size(464, 482);
            this.lv_AUX_Volt.TabIndex = 1;
            this.lv_AUX_Volt.UseCompatibleStateImageBehavior = false;
            this.lv_AUX_Volt.View = System.Windows.Forms.View.Details;
            // 
            // lv_V_Col_No
            // 
            this.lv_V_Col_No.Tag = "lv_V_Col_No";
            this.lv_V_Col_No.Text = "No";
            this.lv_V_Col_No.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lv_V_Col_Name
            // 
            this.lv_V_Col_Name.Tag = "lv_V_Col_Name";
            this.lv_V_Col_Name.Text = "Name";
            this.lv_V_Col_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_V_Col_Name.Width = 240;
            // 
            // lv_V_Col_Lower
            // 
            this.lv_V_Col_Lower.Tag = "lv_V_Col_Lower";
            this.lv_V_Col_Lower.Text = "종료하한";
            this.lv_V_Col_Lower.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_V_Col_Lower.Width = 80;
            // 
            // lv_V_Col_Upper
            // 
            this.lv_V_Col_Upper.Tag = "lv_V_Col_Upper";
            this.lv_V_Col_Upper.Text = "종료상한";
            this.lv_V_Col_Upper.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_V_Col_Upper.Width = 80;
            // 
            // frmAUX_Source_Set
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 561);
            this.Controls.Add(this.tlp_Base);
            this.Name = "frmAUX_Source_Set";
            this.Text = "ABTProV2 - Seleted AUX Signal (Voltage)";
            this.Load += new System.EventHandler(this.frmAUX_Source_Set_Load);
            this.tlp_Base.ResumeLayout(false);
            this.tlp_Cmd.ResumeLayout(false);
            this.grb_AUX_List.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Base;
        private System.Windows.Forms.TableLayoutPanel tlp_Cmd;
        private System.Windows.Forms.Button bt_Cancel;
        private System.Windows.Forms.Button bt_OK;
        private System.Windows.Forms.GroupBox grb_AUX_List;
        private System.Windows.Forms.ListView lv_AUX_Volt;
        private System.Windows.Forms.ColumnHeader lv_V_Col_No;
        private System.Windows.Forms.ColumnHeader lv_V_Col_Name;
        private System.Windows.Forms.ColumnHeader lv_V_Col_Lower;
        private System.Windows.Forms.ColumnHeader lv_V_Col_Upper;
    }
}