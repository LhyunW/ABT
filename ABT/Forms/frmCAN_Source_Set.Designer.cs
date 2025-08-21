
namespace ABT
{
    partial class frmCAN_Source_Set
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
            this.bt_Ok = new System.Windows.Forms.Button();
            this.grb_CAN_List = new System.Windows.Forms.GroupBox();
            this.lv_Code_Info = new System.Windows.Forms.ListView();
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
            this.tlp_Base.SuspendLayout();
            this.tlp_Cmd.SuspendLayout();
            this.grb_CAN_List.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Base
            // 
            this.tlp_Base.ColumnCount = 1;
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Base.Controls.Add(this.tlp_Cmd, 0, 1);
            this.tlp_Base.Controls.Add(this.grb_CAN_List, 0, 0);
            this.tlp_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Base.Location = new System.Drawing.Point(5, 5);
            this.tlp_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Base.Name = "tlp_Base";
            this.tlp_Base.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_Base.RowCount = 2;
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlp_Base.Size = new System.Drawing.Size(824, 551);
            this.tlp_Base.TabIndex = 0;
            // 
            // tlp_Cmd
            // 
            this.tlp_Cmd.ColumnCount = 3;
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Cmd.Controls.Add(this.bt_Cancel, 2, 0);
            this.tlp_Cmd.Controls.Add(this.bt_Ok, 1, 0);
            this.tlp_Cmd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Cmd.Location = new System.Drawing.Point(5, 501);
            this.tlp_Cmd.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Cmd.Name = "tlp_Cmd";
            this.tlp_Cmd.RowCount = 1;
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlp_Cmd.Size = new System.Drawing.Size(814, 45);
            this.tlp_Cmd.TabIndex = 7;
            // 
            // bt_Cancel
            // 
            this.bt_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Cancel.Location = new System.Drawing.Point(669, 5);
            this.bt_Cancel.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Cancel.Name = "bt_Cancel";
            this.bt_Cancel.Size = new System.Drawing.Size(140, 35);
            this.bt_Cancel.TabIndex = 0;
            this.bt_Cancel.Text = "취 소";
            this.bt_Cancel.UseVisualStyleBackColor = true;
            this.bt_Cancel.Click += new System.EventHandler(this.bt_Cancel_Click);
            // 
            // bt_Ok
            // 
            this.bt_Ok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Ok.Location = new System.Drawing.Point(519, 5);
            this.bt_Ok.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Ok.Name = "bt_Ok";
            this.bt_Ok.Size = new System.Drawing.Size(140, 35);
            this.bt_Ok.TabIndex = 1;
            this.bt_Ok.Text = "적 용";
            this.bt_Ok.UseVisualStyleBackColor = true;
            this.bt_Ok.Click += new System.EventHandler(this.bt_Ok_Click);
            // 
            // grb_CAN_List
            // 
            this.grb_CAN_List.Controls.Add(this.lv_Code_Info);
            this.grb_CAN_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_CAN_List.Location = new System.Drawing.Point(5, 5);
            this.grb_CAN_List.Margin = new System.Windows.Forms.Padding(0);
            this.grb_CAN_List.Name = "grb_CAN_List";
            this.grb_CAN_List.Padding = new System.Windows.Forms.Padding(5);
            this.grb_CAN_List.Size = new System.Drawing.Size(814, 496);
            this.grb_CAN_List.TabIndex = 8;
            this.grb_CAN_List.TabStop = false;
            this.grb_CAN_List.Text = "CAN Source Set";
            // 
            // lv_Code_Info
            // 
            this.lv_Code_Info.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Code_Info.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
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
            this.lv_Code_Info.Location = new System.Drawing.Point(5, 19);
            this.lv_Code_Info.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Code_Info.MultiSelect = false;
            this.lv_Code_Info.Name = "lv_Code_Info";
            this.lv_Code_Info.Size = new System.Drawing.Size(804, 472);
            this.lv_Code_Info.TabIndex = 6;
            this.lv_Code_Info.UseCompatibleStateImageBehavior = false;
            this.lv_Code_Info.View = System.Windows.Forms.View.Details;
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
            // frmCAN_Source_Set
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 561);
            this.Controls.Add(this.tlp_Base);
            this.Name = "frmCAN_Source_Set";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "frmCAN_Source_Set";
            this.Load += new System.EventHandler(this.frmCAN_Source_Set_Load);
            this.tlp_Base.ResumeLayout(false);
            this.tlp_Cmd.ResumeLayout(false);
            this.grb_CAN_List.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Base;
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
        private System.Windows.Forms.ColumnHeader lv_HD_Value;
        private System.Windows.Forms.ColumnHeader lv_HD_Safty_Upper;
        private System.Windows.Forms.ColumnHeader lv_HD_Safty_Lower;
        private System.Windows.Forms.ColumnHeader lv_HD_End_Upper;
        private System.Windows.Forms.ColumnHeader lv_HD_End_Lower;
        private System.Windows.Forms.ColumnHeader lv_HD_CAN_Code;
        private System.Windows.Forms.ColumnHeader lv_HD_CAN_Name;
        private System.Windows.Forms.ColumnHeader lv_HD_CAN_Desc;
        private System.Windows.Forms.TableLayoutPanel tlp_Cmd;
        private System.Windows.Forms.GroupBox grb_CAN_List;
        private System.Windows.Forms.Button bt_Cancel;
        private System.Windows.Forms.Button bt_Ok;
    }
}