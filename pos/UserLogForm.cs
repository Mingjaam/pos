using System;
using System.Data;
using System.Windows.Forms;
using System.ComponentModel;
using MySql.Data.MySqlClient;

namespace pos
{
    public partial class UserLogForm : Form
    {
        public UserLogForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                try
                {
                    var dt = new DataTable();
                    dt.Columns.Add("logid", typeof(int));
                    dt.Columns.Add("logtype", typeof(string));
                    dt.Columns.Add("logtime", typeof(DateTime));
                    dt.Columns.Add("username", typeof(string));
                    dt.Rows.Add(1, "로그인", DateTime.Now, "admin");
                    dt.Rows.Add(2, "로그아웃", DateTime.Now, "admin");
                    dataGrid.DataSource = dt;
                }
                catch { }
            }
        }

        private void UserLogForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            using (var conn = new MySqlConnection(Form1.strConn))
            {
                conn.Open();
                var sql = @"SELECT l.logid, l.logtype, l.logtime, u.username
FROM cafelog l LEFT JOIN cafeuser u ON u.userid = l.loguserid
ORDER BY l.logtime DESC";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(rdr);
                    dataGrid.DataSource = dt;
                }
            }
        }
    }
}
