namespace pos
{
    partial class Form1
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
        
        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.dateTime = new System.Windows.Forms.DateTimePicker();
            this.dataGridAdmin = new System.Windows.Forms.DataGridView();
            this.lblLoginStatus = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAdminUserLog = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAdminMenuAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAdminMenuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlMenus = new System.Windows.Forms.FlowLayoutPanel();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAdmin)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dateTime
            // 
            this.dateTime.Location = new System.Drawing.Point(31, 70);
            this.dateTime.Name = "dateTime";
            this.dateTime.Size = new System.Drawing.Size(200, 21);
            this.dateTime.TabIndex = 4;
            // 
            // dataGridAdmin
            // 
            this.dataGridAdmin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAdmin.Location = new System.Drawing.Point(31, 332);
            this.dataGridAdmin.Name = "dataGridAdmin";
            this.dataGridAdmin.RowTemplate.Height = 23;
            this.dataGridAdmin.Size = new System.Drawing.Size(645, 323);
            this.dataGridAdmin.TabIndex = 8;
            this.dataGridAdmin.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridAdmin_CellContentClick);
            // 
            // lblLoginStatus
            // 
            this.lblLoginStatus.AutoSize = true;
            this.lblLoginStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLoginStatus.Location = new System.Drawing.Point(31, 38);
            this.lblLoginStatus.Name = "lblLoginStatus";
            this.lblLoginStatus.Size = new System.Drawing.Size(71, 14);
            this.lblLoginStatus.TabIndex = 9;
            this.lblLoginStatus.Text = "로그인 상태";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuLogout,
            this.menuAdmin});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(712, 24);
            this.menuStrip1.TabIndex = 10;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuLogout
            // 
            this.menuLogout.Name = "menuLogout";
            this.menuLogout.Size = new System.Drawing.Size(67, 20);
            this.menuLogout.Text = "로그아웃";
            this.menuLogout.Click += new System.EventHandler(this.로그아웃ToolStripMenuItem_Click);
            // 
            // menuAdmin
            // 
            this.menuAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuAdminUserLog,
            this.menuAdminMenuAdd,
            this.menuAdminMenuEdit});
            this.menuAdmin.Name = "menuAdmin";
            this.menuAdmin.Size = new System.Drawing.Size(55, 20);
            this.menuAdmin.Text = "관리자";
            // 
            // menuAdminUserLog
            // 
            this.menuAdminUserLog.Name = "menuAdminUserLog";
            this.menuAdminUserLog.Size = new System.Drawing.Size(166, 22);
            this.menuAdminUserLog.Text = "유저 로그인 로그";
            // 
            // menuAdminMenuAdd
            // 
            this.menuAdminMenuAdd.Name = "menuAdminMenuAdd";
            this.menuAdminMenuAdd.Size = new System.Drawing.Size(166, 22);
            this.menuAdminMenuAdd.Text = "신규 판매 메뉴";
            // 
            // menuAdminMenuEdit
            // 
            this.menuAdminMenuEdit.Name = "menuAdminMenuEdit";
            this.menuAdminMenuEdit.Size = new System.Drawing.Size(166, 22);
            this.menuAdminMenuEdit.Text = "판매 메뉴 수정";
            // 
            // pnlMenus
            // 
            this.pnlMenus.AutoScroll = true;
            this.pnlMenus.Location = new System.Drawing.Point(31, 107);
            this.pnlMenus.Name = "pnlMenus";
            this.pnlMenus.Size = new System.Drawing.Size(645, 203);
            this.pnlMenus.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(712, 677);
            this.Controls.Add(this.pnlMenus);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblLoginStatus);
            this.Controls.Add(this.dataGridAdmin);
            this.Controls.Add(this.dateTime);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAdmin)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DateTimePicker dateTime;
        private System.Windows.Forms.DataGridView dataGridAdmin;
        private System.Windows.Forms.Label lblLoginStatus;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuLogout;
        private System.Windows.Forms.ToolStripMenuItem menuAdmin;
        private System.Windows.Forms.ToolStripMenuItem menuAdminUserLog;
        private System.Windows.Forms.ToolStripMenuItem menuAdminMenuAdd;
        private System.Windows.Forms.ToolStripMenuItem menuAdminMenuEdit;
        private System.Windows.Forms.FlowLayoutPanel pnlMenus;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    }
}

