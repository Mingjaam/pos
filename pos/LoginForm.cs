using System;
using System.Windows.Forms;
using System.ComponentModel;
using MySql.Data.MySqlClient;

namespace pos
{
    public partial class LoginForm : Form
    {
        public int UserId { get; private set; } = -1;
        public string UserName { get; private set; }
        public string UserRole { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                try
                {
                    txtId.Text = "admin";
                    txtPw.Text = "password";
                }
                catch { }
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return; // 디자인타임 DB 접근 금지
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var id = txtId.Text.Trim();
            var pw = txtPw.Text.Trim();
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(pw))
            {
                MessageBox.Show("ID/PW 입력");
                return;
            }
            using (var conn = new MySqlConnection(Form1.strConn))
            {
                conn.Open();
                var sql = "SELECT userid, username, role FROM cafeuser WHERE username=@u AND password=@p LIMIT 1";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", id);
                    cmd.Parameters.AddWithValue("@p", pw);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            UserId = rdr.GetInt32("userid");
                            UserName = rdr.GetString("username");
                            UserRole = rdr.GetString("role");
                        }
                    }
                }
            }
            if (UserId > -1)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("로그인 실패");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
