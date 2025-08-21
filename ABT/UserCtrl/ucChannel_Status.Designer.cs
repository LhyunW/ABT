
namespace ABT
{
    partial class ucChannel_Status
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
            this.components = new System.ComponentModel.Container();
            this.gb_ChannelStatus = new System.Windows.Forms.GroupBox();
            this.lbl_sep1 = new System.Windows.Forms.Label();
            this.lv_CH_State = new System.Windows.Forms.ListView();
            this.lv_Header_Ch_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_StepNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_Mode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_Code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_StepTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_TotalTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_Volt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_Curr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_Capa = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_Energy = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_Power = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_Temperature = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_WorkName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_ScheName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Ch_MUX = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cms_Popup = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cms_bt_WorkStart = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_bt_WorkStop = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_bt_WorkStop_Now = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_bt_WorkStop_Step = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_bt_WorkStop_Cycle = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.cms_bt_WorkReserve = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.cms_bt_WorkPause = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_bt_ContinueStart = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_bt_NextStep = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_bt_Initialize = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.cms_bt_AlarmClear = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.cms_bt_ScheduleView = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_bt_ResultView = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_bt_GraphView = new System.Windows.Forms.ToolStripMenuItem();
            this.tlp_Base = new System.Windows.Forms.TableLayoutPanel();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tp_Pattern = new System.Windows.Forms.TabPage();
            this.gb_ETC_Status = new System.Windows.Forms.GroupBox();
            this.lbl_sep2 = new System.Windows.Forms.Label();
            this.lv_Pattern_State = new System.Windows.Forms.ListView();
            this.lv_H_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_Mode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_Ref = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_Time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tp_AUX = new System.Windows.Forms.TabPage();
            this.gb_AUX_Status = new System.Windows.Forms.GroupBox();
            this.lbl_sep3 = new System.Windows.Forms.Label();
            this.lv_AUX_State = new System.Windows.Forms.ListView();
            this.lv_H_A_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_A_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_A_Lower = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_A_Upper = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_A_Value = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tp_CAN = new System.Windows.Forms.TabPage();
            this.gb_CAN_Status = new System.Windows.Forms.GroupBox();
            this.lbl_sep4 = new System.Windows.Forms.Label();
            this.lv_CAN_State = new System.Windows.Forms.ListView();
            this.lv_H_C_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_C_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_C_Value = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tp_Chamber = new System.Windows.Forms.TabPage();
            this.gb_Chem_Status = new System.Windows.Forms.GroupBox();
            this.lbl_sep5 = new System.Windows.Forms.Label();
            this.lv_Chem_Status = new System.Windows.Forms.ListView();
            this.lv_H_C_Chem_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_C_Cham_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_H_C_Cham_Value = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.gb_ChannelStatus.SuspendLayout();
            this.cms_Popup.SuspendLayout();
            this.tlp_Base.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tp_Pattern.SuspendLayout();
            this.gb_ETC_Status.SuspendLayout();
            this.tp_AUX.SuspendLayout();
            this.gb_AUX_Status.SuspendLayout();
            this.tp_CAN.SuspendLayout();
            this.gb_CAN_Status.SuspendLayout();
            this.tp_Chamber.SuspendLayout();
            this.gb_Chem_Status.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_ChannelStatus
            // 
            this.gb_ChannelStatus.Controls.Add(this.lbl_sep1);
            this.gb_ChannelStatus.Controls.Add(this.lv_CH_State);
            this.gb_ChannelStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_ChannelStatus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_ChannelStatus.Location = new System.Drawing.Point(3, 3);
            this.gb_ChannelStatus.Name = "gb_ChannelStatus";
            this.gb_ChannelStatus.Size = new System.Drawing.Size(944, 295);
            this.gb_ChannelStatus.TabIndex = 3;
            this.gb_ChannelStatus.TabStop = false;
            this.gb_ChannelStatus.Text = "채널 상태";
            // 
            // lbl_sep1
            // 
            this.lbl_sep1.BackColor = System.Drawing.Color.DimGray;
            this.lbl_sep1.Location = new System.Drawing.Point(4, 47);
            this.lbl_sep1.Name = "lbl_sep1";
            this.lbl_sep1.Size = new System.Drawing.Size(267, 1);
            this.lbl_sep1.TabIndex = 1;
            // 
            // lv_CH_State
            // 
            this.lv_CH_State.BackColor = System.Drawing.Color.White;
            this.lv_CH_State.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Ch_No,
            this.lv_Header_Ch_StepNo,
            this.lv_Header_Ch_Type,
            this.lv_Header_Ch_Mode,
            this.lv_Header_Ch_Code,
            this.lv_Header_Ch_StepTime,
            this.lv_Header_Ch_TotalTime,
            this.lv_Header_Ch_Volt,
            this.lv_Header_Ch_Curr,
            this.lv_Header_Ch_Capa,
            this.lv_Header_Ch_Energy,
            this.lv_Header_Ch_Power,
            this.lv_Header_Ch_Temperature,
            this.lv_Header_Ch_WorkName,
            this.lv_Header_Ch_ScheName,
            this.lv_Header_Ch_MUX});
            this.lv_CH_State.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_CH_State.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lv_CH_State.FullRowSelect = true;
            this.lv_CH_State.GridLines = true;
            this.lv_CH_State.HideSelection = false;
            this.lv_CH_State.LabelWrap = false;
            this.lv_CH_State.Location = new System.Drawing.Point(3, 25);
            this.lv_CH_State.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_CH_State.Name = "lv_CH_State";
            this.lv_CH_State.Size = new System.Drawing.Size(938, 267);
            this.lv_CH_State.TabIndex = 0;
            this.lv_CH_State.UseCompatibleStateImageBehavior = false;
            this.lv_CH_State.View = System.Windows.Forms.View.Details;
            this.lv_CH_State.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.lv_CH_State_ItemSelectionChanged);
            this.lv_CH_State.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lv_CH_State_MouseClick);
            // 
            // lv_Header_Ch_No
            // 
            this.lv_Header_Ch_No.Tag = "lv_Header_Ch_No";
            this.lv_Header_Ch_No.Text = "채널";
            this.lv_Header_Ch_No.Width = 40;
            // 
            // lv_Header_Ch_StepNo
            // 
            this.lv_Header_Ch_StepNo.Tag = "lv_Header_Ch_StepNo";
            this.lv_Header_Ch_StepNo.Text = "Step";
            this.lv_Header_Ch_StepNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Ch_StepNo.Width = 40;
            // 
            // lv_Header_Ch_Type
            // 
            this.lv_Header_Ch_Type.Tag = "lv_Header_Ch_Type";
            this.lv_Header_Ch_Type.Text = "작업 Type";
            this.lv_Header_Ch_Type.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Ch_Type.Width = 96;
            // 
            // lv_Header_Ch_Mode
            // 
            this.lv_Header_Ch_Mode.Tag = "lv_Header_Ch_Mode";
            this.lv_Header_Ch_Mode.Text = "작업 Mode";
            this.lv_Header_Ch_Mode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Ch_Mode.Width = 70;
            // 
            // lv_Header_Ch_Code
            // 
            this.lv_Header_Ch_Code.Tag = "lv_Header_Ch_Code";
            this.lv_Header_Ch_Code.Text = "상태 Code";
            this.lv_Header_Ch_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Ch_Code.Width = 140;
            // 
            // lv_Header_Ch_StepTime
            // 
            this.lv_Header_Ch_StepTime.Tag = "lv_Header_Ch_StepTime";
            this.lv_Header_Ch_StepTime.Text = "Step 진행 시간";
            this.lv_Header_Ch_StepTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Ch_StepTime.Width = 100;
            // 
            // lv_Header_Ch_TotalTime
            // 
            this.lv_Header_Ch_TotalTime.Tag = "lv_Header_Ch_TotalTime";
            this.lv_Header_Ch_TotalTime.Text = "전체 진행 시간";
            this.lv_Header_Ch_TotalTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Ch_TotalTime.Width = 100;
            // 
            // lv_Header_Ch_Volt
            // 
            this.lv_Header_Ch_Volt.Tag = "lv_Header_Ch_Volt";
            this.lv_Header_Ch_Volt.Text = "전압(V)";
            this.lv_Header_Ch_Volt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_Header_Ch_Volt.Width = 80;
            // 
            // lv_Header_Ch_Curr
            // 
            this.lv_Header_Ch_Curr.Tag = "lv_Header_Ch_Curr";
            this.lv_Header_Ch_Curr.Text = "전류(A)";
            this.lv_Header_Ch_Curr.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_Header_Ch_Curr.Width = 80;
            // 
            // lv_Header_Ch_Capa
            // 
            this.lv_Header_Ch_Capa.Tag = "lv_Header_Ch_Capa";
            this.lv_Header_Ch_Capa.Text = "용량(Ah)";
            this.lv_Header_Ch_Capa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_Header_Ch_Capa.Width = 90;
            // 
            // lv_Header_Ch_Energy
            // 
            this.lv_Header_Ch_Energy.Tag = "lv_Header_Ch_Energy";
            this.lv_Header_Ch_Energy.Text = "Energy(Wh)";
            this.lv_Header_Ch_Energy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_Header_Ch_Energy.Width = 86;
            // 
            // lv_Header_Ch_Power
            // 
            this.lv_Header_Ch_Power.Tag = "lv_Header_Ch_Power";
            this.lv_Header_Ch_Power.Text = "Power(W)";
            this.lv_Header_Ch_Power.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_Header_Ch_Power.Width = 80;
            // 
            // lv_Header_Ch_Temperature
            // 
            this.lv_Header_Ch_Temperature.Tag = "lv_Header_Ch_Temperature";
            this.lv_Header_Ch_Temperature.Text = "Temp.";
            this.lv_Header_Ch_Temperature.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lv_Header_Ch_WorkName
            // 
            this.lv_Header_Ch_WorkName.Tag = "lv_Header_Ch_WorkName";
            this.lv_Header_Ch_WorkName.Text = "작업 명";
            this.lv_Header_Ch_WorkName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Ch_WorkName.Width = 200;
            // 
            // lv_Header_Ch_ScheName
            // 
            this.lv_Header_Ch_ScheName.Tag = "lv_Header_Ch_ScheName";
            this.lv_Header_Ch_ScheName.Text = "스케쥴 명";
            this.lv_Header_Ch_ScheName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Ch_ScheName.Width = 200;
            // 
            // lv_Header_Ch_MUX
            // 
            this.lv_Header_Ch_MUX.Tag = "lv_Header_Ch_MUX";
            this.lv_Header_Ch_MUX.Text = "MUX";
            this.lv_Header_Ch_MUX.Width = 0;
            // 
            // cms_Popup
            // 
            this.cms_Popup.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cms_Popup.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cms_bt_WorkStart,
            this.cms_bt_WorkStop,
            this.toolStripSeparator3,
            this.cms_bt_WorkReserve,
            this.toolStripSeparator4,
            this.cms_bt_WorkPause,
            this.cms_bt_ContinueStart,
            this.cms_bt_NextStep,
            this.cms_bt_Initialize,
            this.toolStripSeparator1,
            this.cms_bt_AlarmClear,
            this.toolStripSeparator2,
            this.cms_bt_ScheduleView,
            this.cms_bt_ResultView,
            this.cms_bt_GraphView});
            this.cms_Popup.Name = "cms_Popup";
            this.cms_Popup.Size = new System.Drawing.Size(227, 292);
            // 
            // cms_bt_WorkStart
            // 
            this.cms_bt_WorkStart.Enabled = false;
            this.cms_bt_WorkStart.Name = "cms_bt_WorkStart";
            this.cms_bt_WorkStart.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_WorkStart.Text = "작업 Start";
            this.cms_bt_WorkStart.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // cms_bt_WorkStop
            // 
            this.cms_bt_WorkStop.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cms_bt_WorkStop_Now,
            this.cms_bt_WorkStop_Step,
            this.cms_bt_WorkStop_Cycle});
            this.cms_bt_WorkStop.Enabled = false;
            this.cms_bt_WorkStop.Name = "cms_bt_WorkStop";
            this.cms_bt_WorkStop.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_WorkStop.Text = "작업 Stop";
            // 
            // cms_bt_WorkStop_Now
            // 
            this.cms_bt_WorkStop_Now.Name = "cms_bt_WorkStop_Now";
            this.cms_bt_WorkStop_Now.Size = new System.Drawing.Size(246, 26);
            this.cms_bt_WorkStop_Now.Text = "바로 Stop";
            this.cms_bt_WorkStop_Now.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // cms_bt_WorkStop_Step
            // 
            this.cms_bt_WorkStop_Step.Enabled = false;
            this.cms_bt_WorkStop_Step.Name = "cms_bt_WorkStop_Step";
            this.cms_bt_WorkStop_Step.Size = new System.Drawing.Size(246, 26);
            this.cms_bt_WorkStop_Step.Text = "현재 Step 완료 후 Stop";
            this.cms_bt_WorkStop_Step.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // cms_bt_WorkStop_Cycle
            // 
            this.cms_bt_WorkStop_Cycle.Enabled = false;
            this.cms_bt_WorkStop_Cycle.Name = "cms_bt_WorkStop_Cycle";
            this.cms_bt_WorkStop_Cycle.Size = new System.Drawing.Size(246, 26);
            this.cms_bt_WorkStop_Cycle.Text = "현재 Cycle 완료 후 Stop";
            this.cms_bt_WorkStop_Cycle.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(223, 6);
            // 
            // cms_bt_WorkReserve
            // 
            this.cms_bt_WorkReserve.Enabled = false;
            this.cms_bt_WorkReserve.Name = "cms_bt_WorkReserve";
            this.cms_bt_WorkReserve.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_WorkReserve.Text = "다음 예약";
            this.cms_bt_WorkReserve.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(223, 6);
            // 
            // cms_bt_WorkPause
            // 
            this.cms_bt_WorkPause.Enabled = false;
            this.cms_bt_WorkPause.Name = "cms_bt_WorkPause";
            this.cms_bt_WorkPause.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_WorkPause.Text = "일시 정지[Pause]";
            this.cms_bt_WorkPause.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // cms_bt_ContinueStart
            // 
            this.cms_bt_ContinueStart.Enabled = false;
            this.cms_bt_ContinueStart.Name = "cms_bt_ContinueStart";
            this.cms_bt_ContinueStart.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_ContinueStart.Text = "재 시작[Resume]";
            this.cms_bt_ContinueStart.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // cms_bt_NextStep
            // 
            this.cms_bt_NextStep.Enabled = false;
            this.cms_bt_NextStep.Name = "cms_bt_NextStep";
            this.cms_bt_NextStep.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_NextStep.Text = "다음 Step";
            this.cms_bt_NextStep.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // cms_bt_Initialize
            // 
            this.cms_bt_Initialize.Enabled = false;
            this.cms_bt_Initialize.Name = "cms_bt_Initialize";
            this.cms_bt_Initialize.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_Initialize.Text = "초기화";
            this.cms_bt_Initialize.Visible = false;
            this.cms_bt_Initialize.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(223, 6);
            // 
            // cms_bt_AlarmClear
            // 
            this.cms_bt_AlarmClear.Name = "cms_bt_AlarmClear";
            this.cms_bt_AlarmClear.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_AlarmClear.Text = "알람 Clear";
            this.cms_bt_AlarmClear.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(223, 6);
            // 
            // cms_bt_ScheduleView
            // 
            this.cms_bt_ScheduleView.Enabled = false;
            this.cms_bt_ScheduleView.Name = "cms_bt_ScheduleView";
            this.cms_bt_ScheduleView.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_ScheduleView.Text = "스케줄 보기";
            this.cms_bt_ScheduleView.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // cms_bt_ResultView
            // 
            this.cms_bt_ResultView.Enabled = false;
            this.cms_bt_ResultView.Name = "cms_bt_ResultView";
            this.cms_bt_ResultView.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_ResultView.Text = "결과 보기";
            this.cms_bt_ResultView.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // cms_bt_GraphView
            // 
            this.cms_bt_GraphView.Enabled = false;
            this.cms_bt_GraphView.Name = "cms_bt_GraphView";
            this.cms_bt_GraphView.Size = new System.Drawing.Size(226, 24);
            this.cms_bt_GraphView.Text = "실시간 그래프 [V/I/Q]";
            this.cms_bt_GraphView.Click += new System.EventHandler(this.cms_bt_Click);
            // 
            // tlp_Base
            // 
            this.tlp_Base.ColumnCount = 2;
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 450F));
            this.tlp_Base.Controls.Add(this.tabs, 0, 0);
            this.tlp_Base.Controls.Add(this.gb_ChannelStatus, 0, 0);
            this.tlp_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Base.Name = "tlp_Base";
            this.tlp_Base.RowCount = 1;
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.Size = new System.Drawing.Size(1400, 301);
            this.tlp_Base.TabIndex = 4;
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tp_Pattern);
            this.tabs.Controls.Add(this.tp_AUX);
            this.tabs.Controls.Add(this.tp_CAN);
            this.tabs.Controls.Add(this.tp_Chamber);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.ItemSize = new System.Drawing.Size(80, 18);
            this.tabs.Location = new System.Drawing.Point(950, 0);
            this.tabs.Margin = new System.Windows.Forms.Padding(0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(450, 301);
            this.tabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabs.TabIndex = 5;
            // 
            // tp_Pattern
            // 
            this.tp_Pattern.AutoScroll = true;
            this.tp_Pattern.Controls.Add(this.gb_ETC_Status);
            this.tp_Pattern.Location = new System.Drawing.Point(4, 22);
            this.tp_Pattern.Margin = new System.Windows.Forms.Padding(0);
            this.tp_Pattern.Name = "tp_Pattern";
            this.tp_Pattern.Size = new System.Drawing.Size(442, 275);
            this.tp_Pattern.TabIndex = 0;
            this.tp_Pattern.Text = "Pattern";
            this.tp_Pattern.UseVisualStyleBackColor = true;
            // 
            // gb_ETC_Status
            // 
            this.gb_ETC_Status.Controls.Add(this.lbl_sep2);
            this.gb_ETC_Status.Controls.Add(this.lv_Pattern_State);
            this.gb_ETC_Status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_ETC_Status.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.gb_ETC_Status.Location = new System.Drawing.Point(0, 0);
            this.gb_ETC_Status.Name = "gb_ETC_Status";
            this.gb_ETC_Status.Padding = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.gb_ETC_Status.Size = new System.Drawing.Size(442, 275);
            this.gb_ETC_Status.TabIndex = 4;
            this.gb_ETC_Status.TabStop = false;
            // 
            // lbl_sep2
            // 
            this.lbl_sep2.BackColor = System.Drawing.Color.DimGray;
            this.lbl_sep2.Location = new System.Drawing.Point(4, 47);
            this.lbl_sep2.Name = "lbl_sep2";
            this.lbl_sep2.Size = new System.Drawing.Size(267, 1);
            this.lbl_sep2.TabIndex = 2;
            // 
            // lv_Pattern_State
            // 
            this.lv_Pattern_State.BackColor = System.Drawing.Color.Honeydew;
            this.lv_Pattern_State.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_H_No,
            this.lv_H_Type,
            this.lv_H_Mode,
            this.lv_H_Ref,
            this.lv_H_Time});
            this.lv_Pattern_State.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Pattern_State.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lv_Pattern_State.FullRowSelect = true;
            this.lv_Pattern_State.GridLines = true;
            this.lv_Pattern_State.HideSelection = false;
            this.lv_Pattern_State.Location = new System.Drawing.Point(3, 23);
            this.lv_Pattern_State.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lv_Pattern_State.Name = "lv_Pattern_State";
            this.lv_Pattern_State.Size = new System.Drawing.Size(436, 251);
            this.lv_Pattern_State.TabIndex = 1;
            this.lv_Pattern_State.UseCompatibleStateImageBehavior = false;
            this.lv_Pattern_State.View = System.Windows.Forms.View.Details;
            // 
            // lv_H_No
            // 
            this.lv_H_No.Tag = "lv_H_No";
            this.lv_H_No.Text = "Step";
            this.lv_H_No.Width = 100;
            // 
            // lv_H_Type
            // 
            this.lv_H_Type.Tag = "lv_H_Type";
            this.lv_H_Type.Text = "Type";
            this.lv_H_Type.Width = 80;
            // 
            // lv_H_Mode
            // 
            this.lv_H_Mode.Tag = "lv_H_Mode";
            this.lv_H_Mode.Text = "Mode";
            this.lv_H_Mode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_H_Mode.Width = 80;
            // 
            // lv_H_Ref
            // 
            this.lv_H_Ref.Tag = "lv_H_Ref";
            this.lv_H_Ref.Text = "A/W/Ω";
            this.lv_H_Ref.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_H_Ref.Width = 80;
            // 
            // lv_H_Time
            // 
            this.lv_H_Time.Tag = "lv_H_Time";
            this.lv_H_Time.Text = "Sec";
            this.lv_H_Time.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_H_Time.Width = 80;
            // 
            // tp_AUX
            // 
            this.tp_AUX.Controls.Add(this.gb_AUX_Status);
            this.tp_AUX.Location = new System.Drawing.Point(4, 22);
            this.tp_AUX.Margin = new System.Windows.Forms.Padding(0);
            this.tp_AUX.Name = "tp_AUX";
            this.tp_AUX.Size = new System.Drawing.Size(442, 275);
            this.tp_AUX.TabIndex = 1;
            this.tp_AUX.Text = "AUX";
            this.tp_AUX.UseVisualStyleBackColor = true;
            // 
            // gb_AUX_Status
            // 
            this.gb_AUX_Status.Controls.Add(this.lbl_sep3);
            this.gb_AUX_Status.Controls.Add(this.lv_AUX_State);
            this.gb_AUX_Status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_AUX_Status.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.gb_AUX_Status.Location = new System.Drawing.Point(0, 0);
            this.gb_AUX_Status.Name = "gb_AUX_Status";
            this.gb_AUX_Status.Padding = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.gb_AUX_Status.Size = new System.Drawing.Size(442, 275);
            this.gb_AUX_Status.TabIndex = 5;
            this.gb_AUX_Status.TabStop = false;
            // 
            // lbl_sep3
            // 
            this.lbl_sep3.BackColor = System.Drawing.Color.DimGray;
            this.lbl_sep3.Location = new System.Drawing.Point(4, 47);
            this.lbl_sep3.Name = "lbl_sep3";
            this.lbl_sep3.Size = new System.Drawing.Size(267, 1);
            this.lbl_sep3.TabIndex = 2;
            // 
            // lv_AUX_State
            // 
            this.lv_AUX_State.BackColor = System.Drawing.Color.Honeydew;
            this.lv_AUX_State.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_H_A_No,
            this.lv_H_A_Name,
            this.lv_H_A_Lower,
            this.lv_H_A_Upper,
            this.lv_H_A_Value});
            this.lv_AUX_State.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_AUX_State.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lv_AUX_State.FullRowSelect = true;
            this.lv_AUX_State.GridLines = true;
            this.lv_AUX_State.HideSelection = false;
            this.lv_AUX_State.Location = new System.Drawing.Point(3, 23);
            this.lv_AUX_State.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_AUX_State.Name = "lv_AUX_State";
            this.lv_AUX_State.Size = new System.Drawing.Size(436, 251);
            this.lv_AUX_State.TabIndex = 1;
            this.lv_AUX_State.UseCompatibleStateImageBehavior = false;
            this.lv_AUX_State.View = System.Windows.Forms.View.Details;
            // 
            // lv_H_A_No
            // 
            this.lv_H_A_No.Tag = "lv_H_A_No";
            this.lv_H_A_No.Text = "No.";
            this.lv_H_A_No.Width = 50;
            // 
            // lv_H_A_Name
            // 
            this.lv_H_A_Name.Tag = "lv_H_A_Name";
            this.lv_H_A_Name.Text = "AUX Name";
            this.lv_H_A_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_H_A_Name.Width = 140;
            // 
            // lv_H_A_Lower
            // 
            this.lv_H_A_Lower.Tag = "lv_H_A_Lower";
            this.lv_H_A_Lower.Text = " 하한";
            this.lv_H_A_Lower.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_H_A_Lower.Width = 80;
            // 
            // lv_H_A_Upper
            // 
            this.lv_H_A_Upper.Tag = "lv_H_A_Upper";
            this.lv_H_A_Upper.Text = " 상한";
            this.lv_H_A_Upper.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_H_A_Upper.Width = 80;
            // 
            // lv_H_A_Value
            // 
            this.lv_H_A_Value.Tag = "lv_H_A_Value";
            this.lv_H_A_Value.Text = "Value";
            this.lv_H_A_Value.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lv_H_A_Value.Width = 80;
            // 
            // tp_CAN
            // 
            this.tp_CAN.Controls.Add(this.gb_CAN_Status);
            this.tp_CAN.Location = new System.Drawing.Point(4, 22);
            this.tp_CAN.Margin = new System.Windows.Forms.Padding(0);
            this.tp_CAN.Name = "tp_CAN";
            this.tp_CAN.Size = new System.Drawing.Size(442, 275);
            this.tp_CAN.TabIndex = 2;
            this.tp_CAN.Text = "CAN";
            this.tp_CAN.UseVisualStyleBackColor = true;
            // 
            // gb_CAN_Status
            // 
            this.gb_CAN_Status.Controls.Add(this.lbl_sep4);
            this.gb_CAN_Status.Controls.Add(this.lv_CAN_State);
            this.gb_CAN_Status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_CAN_Status.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.gb_CAN_Status.Location = new System.Drawing.Point(0, 0);
            this.gb_CAN_Status.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.gb_CAN_Status.Name = "gb_CAN_Status";
            this.gb_CAN_Status.Size = new System.Drawing.Size(442, 275);
            this.gb_CAN_Status.TabIndex = 6;
            this.gb_CAN_Status.TabStop = false;
            // 
            // lbl_sep4
            // 
            this.lbl_sep4.BackColor = System.Drawing.Color.DimGray;
            this.lbl_sep4.Location = new System.Drawing.Point(4, 47);
            this.lbl_sep4.Name = "lbl_sep4";
            this.lbl_sep4.Size = new System.Drawing.Size(267, 1);
            this.lbl_sep4.TabIndex = 2;
            // 
            // lv_CAN_State
            // 
            this.lv_CAN_State.BackColor = System.Drawing.Color.Honeydew;
            this.lv_CAN_State.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_H_C_No,
            this.lv_H_C_Name,
            this.lv_H_C_Value});
            this.lv_CAN_State.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_CAN_State.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lv_CAN_State.FullRowSelect = true;
            this.lv_CAN_State.GridLines = true;
            this.lv_CAN_State.HideSelection = false;
            this.lv_CAN_State.Location = new System.Drawing.Point(3, 25);
            this.lv_CAN_State.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_CAN_State.Name = "lv_CAN_State";
            this.lv_CAN_State.Size = new System.Drawing.Size(436, 247);
            this.lv_CAN_State.TabIndex = 1;
            this.lv_CAN_State.UseCompatibleStateImageBehavior = false;
            this.lv_CAN_State.View = System.Windows.Forms.View.Details;
            // 
            // lv_H_C_No
            // 
            this.lv_H_C_No.Tag = "lv_H_C_No";
            this.lv_H_C_No.Text = "No.";
            this.lv_H_C_No.Width = 50;
            // 
            // lv_H_C_Name
            // 
            this.lv_H_C_Name.Tag = "lv_H_C_Name";
            this.lv_H_C_Name.Text = "CAN Name";
            this.lv_H_C_Name.Width = 160;
            // 
            // lv_H_C_Value
            // 
            this.lv_H_C_Value.Tag = "lv_H_C_Value";
            this.lv_H_C_Value.Text = "Value";
            this.lv_H_C_Value.Width = 90;
            // 
            // tp_Chamber
            // 
            this.tp_Chamber.Controls.Add(this.gb_Chem_Status);
            this.tp_Chamber.Location = new System.Drawing.Point(4, 22);
            this.tp_Chamber.Name = "tp_Chamber";
            this.tp_Chamber.Padding = new System.Windows.Forms.Padding(3);
            this.tp_Chamber.Size = new System.Drawing.Size(442, 275);
            this.tp_Chamber.TabIndex = 3;
            this.tp_Chamber.Text = "Chamber";
            this.tp_Chamber.UseVisualStyleBackColor = true;
            // 
            // gb_Chem_Status
            // 
            this.gb_Chem_Status.Controls.Add(this.lbl_sep5);
            this.gb_Chem_Status.Controls.Add(this.lv_Chem_Status);
            this.gb_Chem_Status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_Chem_Status.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.gb_Chem_Status.Location = new System.Drawing.Point(3, 3);
            this.gb_Chem_Status.Margin = new System.Windows.Forms.Padding(1);
            this.gb_Chem_Status.Name = "gb_Chem_Status";
            this.gb_Chem_Status.Padding = new System.Windows.Forms.Padding(1);
            this.gb_Chem_Status.Size = new System.Drawing.Size(436, 269);
            this.gb_Chem_Status.TabIndex = 7;
            this.gb_Chem_Status.TabStop = false;
            // 
            // lbl_sep5
            // 
            this.lbl_sep5.BackColor = System.Drawing.Color.DimGray;
            this.lbl_sep5.Location = new System.Drawing.Point(4, 47);
            this.lbl_sep5.Name = "lbl_sep5";
            this.lbl_sep5.Size = new System.Drawing.Size(267, 1);
            this.lbl_sep5.TabIndex = 2;
            // 
            // lv_Chem_Status
            // 
            this.lv_Chem_Status.BackColor = System.Drawing.Color.Honeydew;
            this.lv_Chem_Status.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_H_C_Chem_No,
            this.lv_H_C_Cham_Name,
            this.lv_H_C_Cham_Value});
            this.lv_Chem_Status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Chem_Status.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lv_Chem_Status.FullRowSelect = true;
            this.lv_Chem_Status.GridLines = true;
            this.lv_Chem_Status.HideSelection = false;
            this.lv_Chem_Status.Location = new System.Drawing.Point(1, 23);
            this.lv_Chem_Status.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_Chem_Status.Name = "lv_Chem_Status";
            this.lv_Chem_Status.Size = new System.Drawing.Size(434, 245);
            this.lv_Chem_Status.TabIndex = 1;
            this.lv_Chem_Status.UseCompatibleStateImageBehavior = false;
            this.lv_Chem_Status.View = System.Windows.Forms.View.Details;
            // 
            // lv_H_C_Chem_No
            // 
            this.lv_H_C_Chem_No.Tag = "lv_H_C_Chem_No";
            this.lv_H_C_Chem_No.Text = "No.";
            this.lv_H_C_Chem_No.Width = 50;
            // 
            // lv_H_C_Cham_Name
            // 
            this.lv_H_C_Cham_Name.Tag = "lv_H_C_Cham_Name";
            this.lv_H_C_Cham_Name.Text = "Chamber/Chiller Name";
            this.lv_H_C_Cham_Name.Width = 160;
            // 
            // lv_H_C_Cham_Value
            // 
            this.lv_H_C_Cham_Value.Tag = "lv_H_C_Cham_Value";
            this.lv_H_C_Cham_Value.Text = "Value";
            this.lv_H_C_Cham_Value.Width = 90;
            // 
            // ucChannel_Status
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ContextMenuStrip = this.cms_Popup;
            this.Controls.Add(this.tlp_Base);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ucChannel_Status";
            this.Size = new System.Drawing.Size(1400, 301);
            this.Load += new System.EventHandler(this.ucChannel_Status_Load);
            this.Resize += new System.EventHandler(this.ucChannel_Status_Resize);
            this.gb_ChannelStatus.ResumeLayout(false);
            this.cms_Popup.ResumeLayout(false);
            this.tlp_Base.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.tp_Pattern.ResumeLayout(false);
            this.gb_ETC_Status.ResumeLayout(false);
            this.tp_AUX.ResumeLayout(false);
            this.gb_AUX_Status.ResumeLayout(false);
            this.tp_CAN.ResumeLayout(false);
            this.gb_CAN_Status.ResumeLayout(false);
            this.tp_Chamber.ResumeLayout(false);
            this.gb_Chem_Status.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_ChannelStatus;
        private System.Windows.Forms.ListView lv_CH_State;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_StepNo;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_Type;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_Mode;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_StepTime;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_TotalTime;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_Volt;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_Curr;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_Capa;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_WorkName;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_ScheName;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_Code;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_Energy;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_MUX;
        private System.Windows.Forms.TableLayoutPanel tlp_Base;
        private System.Windows.Forms.Label lbl_sep1;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tp_Pattern;
        private System.Windows.Forms.GroupBox gb_ETC_Status;
        private System.Windows.Forms.Label lbl_sep2;
        private System.Windows.Forms.ListView lv_Pattern_State;
        private System.Windows.Forms.ColumnHeader lv_H_No;
        private System.Windows.Forms.ColumnHeader lv_H_Type;
        private System.Windows.Forms.ColumnHeader lv_H_Mode;
        private System.Windows.Forms.ColumnHeader lv_H_Ref;
        private System.Windows.Forms.ColumnHeader lv_H_Time;
        private System.Windows.Forms.TabPage tp_AUX;
        private System.Windows.Forms.GroupBox gb_AUX_Status;
        private System.Windows.Forms.Label lbl_sep3;
        private System.Windows.Forms.ListView lv_AUX_State;
        private System.Windows.Forms.ColumnHeader lv_H_A_No;
        private System.Windows.Forms.ColumnHeader lv_H_A_Name;
        private System.Windows.Forms.ColumnHeader lv_H_A_Value;
        private System.Windows.Forms.TabPage tp_CAN;
        private System.Windows.Forms.GroupBox gb_CAN_Status;
        private System.Windows.Forms.Label lbl_sep4;
        private System.Windows.Forms.ListView lv_CAN_State;
        private System.Windows.Forms.ColumnHeader lv_H_C_No;
        private System.Windows.Forms.ColumnHeader lv_H_C_Name;
        private System.Windows.Forms.ColumnHeader lv_H_C_Value;
        private System.Windows.Forms.ColumnHeader lv_H_A_Lower;
        private System.Windows.Forms.ColumnHeader lv_H_A_Upper;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_Power;
        private System.Windows.Forms.ContextMenuStrip cms_Popup;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_WorkStart;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_WorkStop;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_WorkReserve;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_WorkPause;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_ContinueStart;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_WorkStop_Now;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_WorkStop_Step;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_WorkStop_Cycle;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_NextStep;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_Initialize;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_AlarmClear;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_ScheduleView;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_ResultView;
        private System.Windows.Forms.ToolStripMenuItem cms_bt_GraphView;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ColumnHeader lv_Header_Ch_Temperature;
        private System.Windows.Forms.TabPage tp_Chamber;
        private System.Windows.Forms.GroupBox gb_Chem_Status;
        private System.Windows.Forms.Label lbl_sep5;
        private System.Windows.Forms.ListView lv_Chem_Status;
        private System.Windows.Forms.ColumnHeader lv_H_C_Chem_No;
        private System.Windows.Forms.ColumnHeader lv_H_C_Cham_Name;
        private System.Windows.Forms.ColumnHeader lv_H_C_Cham_Value;
    }
}
