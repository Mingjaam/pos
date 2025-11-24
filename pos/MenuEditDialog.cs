using System;
using System.Data;
using System.Windows.Forms;
using System.ComponentModel; // for LicenseManager
using MySql.Data.MySqlClient;

namespace pos
{
    public partial class MenuEditDialog : Form
    {
        public MenuEditDialog()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                try
                {
                    cmbMenu.Items.Clear();
                    cmbMenu.Items.AddRange(new object[] { "아메리카노", "카페라떼", "카페모카" });
                    if (cmbMenu.Items.Count > 0) cmbMenu.SelectedIndex = 0;
                    numPrice.Value = 4500;
                }
                catch { }
            }
        }

        private void MenuEditDialog_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            using (var conn = new MySqlConnection(Form1.strConn))
            {
                conn.Open();
                var sql = "SELECT idcafemenu, name, price FROM cafemenu ORDER BY name";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(rdr);
                    cmbMenu.DisplayMember = "name";
                    cmbMenu.ValueMember = "idcafemenu";
                    cmbMenu.DataSource = dt;
                    if (dt.Rows.Count > 0)
                    {
                        numPrice.Value = Convert.ToDecimal(dt.Rows[0]["price"]);
                    }
                }
            }
            cmbMenu.SelectedIndexChanged += (s, ev) => LoadPriceForSelected();
        }

        private void LoadPriceForSelected()
        {
            if (cmbMenu.SelectedValue == null) return;
            using (var conn = new MySqlConnection(Form1.strConn))
            {
                conn.Open();
                var sql = "SELECT price FROM cafemenu WHERE idcafemenu=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", cmbMenu.SelectedValue);
                    var obj = cmd.ExecuteScalar();
                    if (obj != null && obj != DBNull.Value)
                    {
                        numPrice.Value = Convert.ToDecimal(obj);
                    }
                }
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedValue == null) { DialogResult = DialogResult.Cancel; return; }
            using (var conn = new MySqlConnection(Form1.strConn))
            {
                conn.Open();
                var sql = "UPDATE cafemenu SET price=@p WHERE idcafemenu=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@p", numPrice.Value);
                    cmd.Parameters.AddWithValue("@id", cmbMenu.SelectedValue);
                    cmd.ExecuteNonQuery();
                }
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
