
namespace ABT
{
    partial class ucBoard_Status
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
            this.gb_ControlStatus = new System.Windows.Forms.GroupBox();
            this.lbl_sep1 = new System.Windows.Forms.Label();
            this.lv_BD_State = new System.Windows.Forms.ListView();
            this.lv_Header_BD_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_BD_State = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_BD_CH_Cnt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_BD_CH_WaitCnt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_BD_CH_WorkCnt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_BD_Addr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_BD_Spec = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.gb_ControlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_ControlStatus
            // 
            this.gb_ControlStatus.Controls.Add(this.lbl_sep1);
            this.gb_ControlStatus.Controls.Add(this.lv_BD_State);
            this.gb_ControlStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_ControlStatus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_ControlStatus.Location = new System.Drawing.Point(0, 0);
            this.gb_ControlStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gb_ControlStatus.Name = "gb_ControlStatus";
            this.gb_ControlStatus.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gb_ControlStatus.Size = new System.Drawing.Size(840, 188);
            this.gb_ControlStatus.TabIndex = 3;
            this.gb_ControlStatus.TabStop = false;
            this.gb_ControlStatus.Text = "제어 보드 상태";
            // 
            // lbl_sep1
            // 
            this.lbl_sep1.BackColor = System.Drawing.Color.DimGray;
            this.lbl_sep1.Location = new System.Drawing.Point(4, 47);
            this.lbl_sep1.Name = "lbl_sep1";
            this.lbl_sep1.Size = new System.Drawing.Size(267, 1);
            this.lbl_sep1.TabIndex = 2;
            // 
            // lv_BD_State
            // 
            this.lv_BD_State.BackColor = System.Drawing.Color.Ivory;
            this.lv_BD_State.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_BD_No,
            this.lv_Header_BD_State,
            this.lv_Header_BD_CH_Cnt,
            this.lv_Header_BD_CH_WaitCnt,
            this.lv_Header_BD_CH_WorkCnt,
            this.lv_Header_BD_Addr,
            this.lv_Header_BD_Spec});
            this.lv_BD_State.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_BD_State.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lv_BD_State.FullRowSelect = true;
            this.lv_BD_State.GridLines = true;
            this.lv_BD_State.HideSelection = false;
            this.lv_BD_State.Location = new System.Drawing.Point(3, 22);
            this.lv_BD_State.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lv_BD_State.Name = "lv_BD_State";
            this.lv_BD_State.Size = new System.Drawing.Size(834, 162);
            this.lv_BD_State.TabIndex = 0;
            this.lv_BD_State.UseCompatibleStateImageBehavior = false;
            this.lv_BD_State.View = System.Windows.Forms.View.Details;
            // 
            // lv_Header_BD_No
            // 
            this.lv_Header_BD_No.Tag = "lv_Header_BD_No";
            this.lv_Header_BD_No.Text = "번호";
            // 
            // lv_Header_BD_State
            // 
            this.lv_Header_BD_State.Tag = "lv_Header_BD_State";
            this.lv_Header_BD_State.Text = "연결 상태";
            this.lv_Header_BD_State.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_BD_State.Width = 100;
            // 
            // lv_Header_BD_CH_Cnt
            // 
            this.lv_Header_BD_CH_Cnt.Tag = "lv_Header_BD_CH_Cnt";
            this.lv_Header_BD_CH_Cnt.Text = "전체 채널 수";
            this.lv_Header_BD_CH_Cnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_BD_CH_Cnt.Width = 100;
            // 
            // lv_Header_BD_CH_WaitCnt
            // 
            this.lv_Header_BD_CH_WaitCnt.Tag = "lv_Header_BD_CH_WaitCnt";
            this.lv_Header_BD_CH_WaitCnt.Text = "대기 채널 수";
            this.lv_Header_BD_CH_WaitCnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_BD_CH_WaitCnt.Width = 100;
            // 
            // lv_Header_BD_CH_WorkCnt
            // 
            this.lv_Header_BD_CH_WorkCnt.Tag = "lv_Header_BD_CH_WorkCnt";
            this.lv_Header_BD_CH_WorkCnt.Text = "작업 채널 수";
            this.lv_Header_BD_CH_WorkCnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_BD_CH_WorkCnt.Width = 100;
            // 
            // lv_Header_BD_Addr
            // 
            this.lv_Header_BD_Addr.Tag = "lv_Header_BD_Addr";
            this.lv_Header_BD_Addr.Text = "IP Address";
            this.lv_Header_BD_Addr.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_BD_Addr.Width = 120;
            // 
            // lv_Header_BD_Spec
            // 
            this.lv_Header_BD_Spec.Tag = "lv_Header_BD_Spec";
            this.lv_Header_BD_Spec.Text = "Spec";
            this.lv_Header_BD_Spec.Width = 200;
            // 
            // ucBoard_Status
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.gb_ControlStatus);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ucBoard_Status";
            this.Size = new System.Drawing.Size(840, 188);
            this.Load += new System.EventHandler(this.ucBoard_Status_Load);
            this.Resize += new System.EventHandler(this.ucBoard_Status_Resize);
            this.gb_ControlStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_ControlStatus;
        private System.Windows.Forms.ListView lv_BD_State;
        private System.Windows.Forms.ColumnHeader lv_Header_BD_No;
        private System.Windows.Forms.ColumnHeader lv_Header_BD_State;
        private System.Windows.Forms.ColumnHeader lv_Header_BD_CH_Cnt;
        private System.Windows.Forms.ColumnHeader lv_Header_BD_CH_WaitCnt;
        private System.Windows.Forms.ColumnHeader lv_Header_BD_CH_WorkCnt;
        private System.Windows.Forms.ColumnHeader lv_Header_BD_Addr;
        private System.Windows.Forms.ColumnHeader lv_Header_BD_Spec;
        private System.Windows.Forms.Label lbl_sep1;
    }
}
