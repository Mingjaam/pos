using System;
using System.Windows.Forms;
using System.ComponentModel;
using MySql.Data.MySqlClient;

namespace pos
{
    public partial class MenuAddDialog : Form
    {
        public MenuAddDialog()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                try { txtName.Text = "새 메뉴"; numPrice.Value = 5000; } catch { }
            }
        }

        private void MenuAddDialog_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return; // 디자인타임 DB 접근 금지
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var name = txtName.Text.Trim();
            var price = (decimal)numPrice.Value;
            if (string.IsNullOrEmpty(name)) { MessageBox.Show("메뉴명 입력"); return; }
            using (var conn = new MySqlConnection(Form1.strConn))
            {
                conn.Open();
                int nextId = 1;
                using (var cmdMax = new MySqlCommand("SELECT IFNULL(MAX(idcafemenu),0)+1 FROM cafemenu", conn))
                {
                    var obj = cmdMax.ExecuteScalar();
                    if (obj != null && obj != DBNull.Value) nextId = Convert.ToInt32(obj);
                }
                var sql = "INSERT INTO cafemenu (idcafemenu, name, price) VALUES (@id, @n, @p)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", nextId);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.ExecuteNonQuery();
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
