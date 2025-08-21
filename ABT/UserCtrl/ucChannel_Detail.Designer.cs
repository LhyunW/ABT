
namespace ABT
{
    partial class ucChannel_Detail
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "Step No",
            ""}, -1, System.Drawing.Color.Empty, System.Drawing.Color.Empty, new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold));
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem(new string[] {
            "Step Time",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem(new string[] {
            "Total Time",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem4 = new System.Windows.Forms.ListViewItem(new string[] {
            "State",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem5 = new System.Windows.Forms.ListViewItem(new string[] {
            "Voltage",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem6 = new System.Windows.Forms.ListViewItem(new string[] {
            "Current",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem7 = new System.Windows.Forms.ListViewItem(new string[] {
            "Capacity",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem8 = new System.Windows.Forms.ListViewItem(new string[] {
            "Charge Capacity",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem9 = new System.Windows.Forms.ListViewItem(new string[] {
            "Discharge Capacity",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem10 = new System.Windows.Forms.ListViewItem(new string[] {
            "Capacitance",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem11 = new System.Windows.Forms.ListViewItem(new string[] {
            "Impedance",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem12 = new System.Windows.Forms.ListViewItem(new string[] {
            "Power",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem13 = new System.Windows.Forms.ListViewItem(new string[] {
            "Current Cycle",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem14 = new System.Windows.Forms.ListViewItem(new string[] {
            "Total Cycle",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem15 = new System.Windows.Forms.ListViewItem(new string[] {
            "Test Name",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem16 = new System.Windows.Forms.ListViewItem(new string[] {
            "Schedule Name",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem17 = new System.Windows.Forms.ListViewItem(new string[] {
            "Code",
            ""}, -1);
            this.grb_DetailBase = new System.Windows.Forms.GroupBox();
            this.lv_Detail_List = new System.Windows.Forms.ListView();
            this.lv_HeaderItem = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_HeaderValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.bt_WorkGraph = new System.Windows.Forms.Button();
            this.bt_WorkNextStep = new System.Windows.Forms.Button();
            this.bt_WorkScheduleChange = new System.Windows.Forms.Button();
            this.bt_WorkOause = new System.Windows.Forms.Button();
            this.bt_WorkReserve = new System.Windows.Forms.Button();
            this.bt_WorkSchedule = new System.Windows.Forms.Button();
            this.bt_WorkEnd = new System.Windows.Forms.Button();
            this.bt_WorkStart = new System.Windows.Forms.Button();
            this.grb_DetailBase.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grb_DetailBase
            // 
            this.grb_DetailBase.Controls.Add(this.lv_Detail_List);
            this.grb_DetailBase.Controls.Add(this.tableLayoutPanel1);
            this.grb_DetailBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_DetailBase.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grb_DetailBase.Location = new System.Drawing.Point(0, 0);
            this.grb_DetailBase.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grb_DetailBase.Name = "grb_DetailBase";
            this.grb_DetailBase.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grb_DetailBase.Size = new System.Drawing.Size(300, 860);
            this.grb_DetailBase.TabIndex = 0;
            this.grb_DetailBase.TabStop = false;
            this.grb_DetailBase.Text = "Channel 상세 정보";
            // 
            // lv_Detail_List
            // 
            this.lv_Detail_List.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lv_Detail_List.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Detail_List.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_HeaderItem,
            this.lv_HeaderValue});
            this.lv_Detail_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Detail_List.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lv_Detail_List.FullRowSelect = true;
            this.lv_Detail_List.GridLines = true;
            this.lv_Detail_List.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Detail_List.HideSelection = false;
            this.lv_Detail_List.HoverSelection = true;
            listViewItem1.StateImageIndex = 0;
            this.lv_Detail_List.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3,
            listViewItem4,
            listViewItem5,
            listViewItem6,
            listViewItem7,
            listViewItem8,
            listViewItem9,
            listViewItem10,
            listViewItem11,
            listViewItem12,
            listViewItem13,
            listViewItem14,
            listViewItem15,
            listViewItem16,
            listViewItem17});
            this.lv_Detail_List.Location = new System.Drawing.Point(3, 22);
            this.lv_Detail_List.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_Detail_List.MultiSelect = false;
            this.lv_Detail_List.Name = "lv_Detail_List";
            this.lv_Detail_List.Size = new System.Drawing.Size(294, 728);
            this.lv_Detail_List.TabIndex = 1;
            this.lv_Detail_List.UseCompatibleStateImageBehavior = false;
            this.lv_Detail_List.View = System.Windows.Forms.View.Details;
            // 
            // lv_HeaderItem
            // 
            this.lv_HeaderItem.Text = "항목";
            this.lv_HeaderItem.Width = 170;
            // 
            // lv_HeaderValue
            // 
            this.lv_HeaderValue.Text = "Value";
            this.lv_HeaderValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_HeaderValue.Width = 110;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tableLayoutPanel1.Controls.Add(this.bt_WorkGraph, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.bt_WorkNextStep, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.bt_WorkScheduleChange, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.bt_WorkOause, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.bt_WorkReserve, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.bt_WorkSchedule, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.bt_WorkEnd, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.bt_WorkStart, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 750);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(294, 106);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // bt_WorkGraph
            // 
            this.bt_WorkGraph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_WorkGraph.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_WorkGraph.Location = new System.Drawing.Point(189, 71);
            this.bt_WorkGraph.Margin = new System.Windows.Forms.Padding(1);
            this.bt_WorkGraph.Name = "bt_WorkGraph";
            this.bt_WorkGraph.Size = new System.Drawing.Size(104, 34);
            this.bt_WorkGraph.TabIndex = 2;
            this.bt_WorkGraph.Text = "실시간 그래프";
            this.bt_WorkGraph.UseVisualStyleBackColor = true;
            this.bt_WorkGraph.Click += new System.EventHandler(this.bt_WorkGraph_Click);
            // 
            // bt_WorkNextStep
            // 
            this.bt_WorkNextStep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_WorkNextStep.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_WorkNextStep.Location = new System.Drawing.Point(1, 71);
            this.bt_WorkNextStep.Margin = new System.Windows.Forms.Padding(1);
            this.bt_WorkNextStep.Name = "bt_WorkNextStep";
            this.bt_WorkNextStep.Size = new System.Drawing.Size(92, 34);
            this.bt_WorkNextStep.TabIndex = 2;
            this.bt_WorkNextStep.Text = "다음 스텝";
            this.bt_WorkNextStep.UseVisualStyleBackColor = true;
            // 
            // bt_WorkScheduleChange
            // 
            this.bt_WorkScheduleChange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_WorkScheduleChange.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_WorkScheduleChange.Location = new System.Drawing.Point(189, 36);
            this.bt_WorkScheduleChange.Margin = new System.Windows.Forms.Padding(1);
            this.bt_WorkScheduleChange.Name = "bt_WorkScheduleChange";
            this.bt_WorkScheduleChange.Size = new System.Drawing.Size(104, 33);
            this.bt_WorkScheduleChange.TabIndex = 2;
            this.bt_WorkScheduleChange.Text = "스케줄 변경";
            this.bt_WorkScheduleChange.UseVisualStyleBackColor = true;
            // 
            // bt_WorkOause
            // 
            this.bt_WorkOause.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_WorkOause.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_WorkOause.Location = new System.Drawing.Point(95, 36);
            this.bt_WorkOause.Margin = new System.Windows.Forms.Padding(1);
            this.bt_WorkOause.Name = "bt_WorkOause";
            this.bt_WorkOause.Size = new System.Drawing.Size(92, 33);
            this.bt_WorkOause.TabIndex = 2;
            this.bt_WorkOause.Text = "일시 정지";
            this.bt_WorkOause.UseVisualStyleBackColor = true;
            // 
            // bt_WorkReserve
            // 
            this.bt_WorkReserve.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_WorkReserve.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_WorkReserve.Location = new System.Drawing.Point(1, 36);
            this.bt_WorkReserve.Margin = new System.Windows.Forms.Padding(1);
            this.bt_WorkReserve.Name = "bt_WorkReserve";
            this.bt_WorkReserve.Size = new System.Drawing.Size(92, 33);
            this.bt_WorkReserve.TabIndex = 2;
            this.bt_WorkReserve.Text = "작업 예약";
            this.bt_WorkReserve.UseVisualStyleBackColor = true;
            // 
            // bt_WorkSchedule
            // 
            this.bt_WorkSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_WorkSchedule.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_WorkSchedule.Location = new System.Drawing.Point(189, 1);
            this.bt_WorkSchedule.Margin = new System.Windows.Forms.Padding(1);
            this.bt_WorkSchedule.Name = "bt_WorkSchedule";
            this.bt_WorkSchedule.Size = new System.Drawing.Size(104, 33);
            this.bt_WorkSchedule.TabIndex = 2;
            this.bt_WorkSchedule.Text = "진행 스케쥴";
            this.bt_WorkSchedule.UseVisualStyleBackColor = true;
            // 
            // bt_WorkEnd
            // 
            this.bt_WorkEnd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_WorkEnd.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_WorkEnd.Location = new System.Drawing.Point(95, 1);
            this.bt_WorkEnd.Margin = new System.Windows.Forms.Padding(1);
            this.bt_WorkEnd.Name = "bt_WorkEnd";
            this.bt_WorkEnd.Size = new System.Drawing.Size(92, 33);
            this.bt_WorkEnd.TabIndex = 2;
            this.bt_WorkEnd.Text = "작업 종료";
            this.bt_WorkEnd.UseVisualStyleBackColor = true;
            // 
            // bt_WorkStart
            // 
            this.bt_WorkStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_WorkStart.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bt_WorkStart.Location = new System.Drawing.Point(1, 1);
            this.bt_WorkStart.Margin = new System.Windows.Forms.Padding(1);
            this.bt_WorkStart.Name = "bt_WorkStart";
            this.bt_WorkStart.Size = new System.Drawing.Size(92, 33);
            this.bt_WorkStart.TabIndex = 1;
            this.bt_WorkStart.Text = "작업 시작";
            this.bt_WorkStart.UseVisualStyleBackColor = true;
            this.bt_WorkStart.Click += new System.EventHandler(this.bt_WorkStart_Click);
            // 
            // ucChannel_Detail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grb_DetailBase);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ucChannel_Detail";
            this.Size = new System.Drawing.Size(300, 860);
            this.Load += new System.EventHandler(this.ucChannel_Detail_Load);
            this.grb_DetailBase.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grb_DetailBase;
        private System.Windows.Forms.ListView lv_Detail_List;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button bt_WorkGraph;
        private System.Windows.Forms.Button bt_WorkNextStep;
        private System.Windows.Forms.Button bt_WorkScheduleChange;
        private System.Windows.Forms.Button bt_WorkOause;
        private System.Windows.Forms.Button bt_WorkReserve;
        private System.Windows.Forms.Button bt_WorkSchedule;
        private System.Windows.Forms.Button bt_WorkEnd;
        private System.Windows.Forms.Button bt_WorkStart;
        private System.Windows.Forms.ColumnHeader lv_HeaderItem;
        private System.Windows.Forms.ColumnHeader lv_HeaderValue;
    }
}
