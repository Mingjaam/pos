using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace pos
{
    public partial class Form1 : Form
    {
        public static string strConn = "server = 223.130.151.111; port = 3306; database = s5701576; uid = s5701576; pwd = s5701576;";

        private int currentUserId = -1;
        private string currentUserName = null;
        private string currentUserRole = null;

        public Form1() { InitializeComponent(); }
        public Form1(int userId, string userName, string userRole) : this()
        {
            currentUserId = userId;
            currentUserName = userName;
            currentUserRole = userRole;
        }

        private void Form1_Load(object sender, System.EventArgs e)
        {
            dateTime.ValueChanged += dateTime_ValueChanged;

            menuAdminUserLog.Click += (s, ev) => OpenUserLog();
            menuAdminMenuAdd.Click += (s, ev) => OpenMenuAddDialog();
            menuAdminMenuEdit.Click += (s, ev) => OpenMenuEditDialog();

            UpdateUiForLoginState();
            if (currentUserId != -1) InsertCafeLog("로그인", currentUserId);
            if (IsAdmin()) ShowAdminStats(dateTime.Value.Date);

            LoadMenuButtons();
        }

        private void LoadMenuButtons()
        {
            pnlMenus.Controls.Clear();
            using (var conn = new MySqlConnection(strConn))
            {
                conn.Open();
                var sql = "SELECT idcafemenu, name FROM cafemenu ORDER BY name";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        int id = rdr.GetInt32("idcafemenu");
                        string name = rdr.GetString("name");
                        var btn = new Button
                        {
                            Text = name,
                            Width = 120,
                            Height = 48,
                            Tag = id,
                            Margin = new Padding(6)
                        };
                        btn.Click += (s, e) => MenuButton_Click(s, e, id);
                        pnlMenus.Controls.Add(btn);
                    }
                }
            }
        }

        private bool IsAdmin()
        {
            return currentUserId != -1 && string.Equals(currentUserRole, "Admin", System.StringComparison.OrdinalIgnoreCase);
        }

        private void UpdateUiForLoginState()
        {
            bool loggedIn = currentUserId != -1;
            foreach (Control c in pnlMenus.Controls) c.Enabled = loggedIn;
            lblLoginStatus.Text = loggedIn && !string.IsNullOrEmpty(currentUserName) ? $"{currentUserName}님 로그인 되었습니다." : string.Empty;

            dataGridAdmin.Enabled = IsAdmin();
            dataGridAdmin.Visible = IsAdmin();
            if (!IsAdmin()) dataGridAdmin.DataSource = null;

            menuAdmin.Visible = IsAdmin();
        }

        private void btnLogin_Click(object sender, System.EventArgs e)
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    currentUserId = login.UserId;
                    currentUserName = login.UserName;
                    currentUserRole = login.UserRole;
                    InsertCafeLog("로그인", currentUserId);
                }
            }
            UpdateUiForLoginState();
            if (IsAdmin()) ShowAdminStats(dateTime.Value.Date);
        }

        private void btnLogout_Click(object sender, System.EventArgs e)
        {
            // 1. 로그아웃 로그 저장
            if (currentUserId != -1) InsertCafeLog("로그아웃", currentUserId);

            // 2. 현재 메인 폼을 닫고 로그인 폼 다시 오픈
            this.Hide();
            currentUserId = -1; currentUserName = null; currentUserRole = null;
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    currentUserId = login.UserId;
                    currentUserName = login.UserName;
                    currentUserRole = login.UserRole;
                    InsertCafeLog("로그인", currentUserId);
                    UpdateUiForLoginState();
                    if (IsAdmin()) ShowAdminStats(dateTime.Value.Date);
                    this.Show();
                    return;
                }
            }
            // 로그인 취소 시 애플리케이션 종료
            Application.Exit();
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            btnLogout_Click(sender, e);
        }

        private void 로그아웃ToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            btnLogout_Click(sender, e);
        }

        private void MenuButton_Click(object sender, System.EventArgs e, int coffeeId)
        {
            if (currentUserId == -1)
            {
                MessageBox.Show("먼저 로그인하세요.");
                return;
            }
            RecordSale(currentUserId, coffeeId, 1);
        }

        private void RecordSale(int userId, int coffeeId, int quantity)
        {
            using (MySqlConnection conn = new MySqlConnection(strConn))
            {
                conn.Open();
                decimal price = 0m;
                string q1 = "SELECT price, name FROM cafemenu WHERE idcafemenu=@cid LIMIT 1";
                string coffeeName = null;
                using (MySqlCommand cmd = new MySqlCommand(q1, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", coffeeId);
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            price = rdr.GetDecimal("price");
                            coffeeName = rdr.GetString("name");
                        }
                        else
                        {
                            return;
                        }
                    }
                }
                decimal total = price * quantity;
                string q2 = "INSERT INTO cafesales (userid, idcafemenu, quantity, total, saletime) VALUES (@uid, @cid, @qty, @total, @stime)";
                using (MySqlCommand cmd2 = new MySqlCommand(q2, conn))
                {
                    cmd2.Parameters.AddWithValue("@uid", userId);
                    cmd2.Parameters.AddWithValue("@cid", coffeeId);
                    cmd2.Parameters.AddWithValue("@qty", quantity);
                    cmd2.Parameters.AddWithValue("@total", total);
                    cmd2.Parameters.AddWithValue("@stime", dateTime.Value);
                    cmd2.ExecuteNonQuery();
                }
                MessageBox.Show($"{coffeeName} 판매 기록됨 (수량: {quantity}, 금액: {total:C0})");
                if (IsAdmin()) ShowAdminStats(dateTime.Value.Date);
            }
        }

        private void ShowAdminStats(System.DateTime date)
        {
            if (!IsAdmin()) return;
            DataTable report = new DataTable();
            report.Columns.Add("Category", typeof(string));
            report.Columns.Add("Key", typeof(string));
            report.Columns.Add("Quantity", typeof(long));
            report.Columns.Add("Amount", typeof(decimal));
            using (MySqlConnection conn = new MySqlConnection(strConn))
            {
                conn.Open();
                string qUserDaily = @"SELECT u.username, COALESCE(SUM(s.total),0) AS daily_amount, COALESCE(SUM(s.quantity),0) AS daily_count
FROM cafeuser u
LEFT JOIN cafesales s ON s.userid = u.userid AND DATE(s.saletime) = @date
GROUP BY u.username";
                using (MySqlCommand cmd = new MySqlCommand(qUserDaily, conn))
                {
                    cmd.Parameters.AddWithValue("@date", date);
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var name = rdr.GetString("username");
                            var amount = rdr.IsDBNull(rdr.GetOrdinal("daily_amount")) ? 0m : rdr.GetDecimal("daily_amount");
                            var qty = rdr.IsDBNull(rdr.GetOrdinal("daily_count")) ? 0L : rdr.GetInt64("daily_count");
                            report.Rows.Add("User Daily", name, qty, amount);
                        }
                    }
                }
                string qCoffeeDaily = @"SELECT m.name, COALESCE(SUM(s.quantity),0) AS qty, COALESCE(SUM(s.total),0) AS amount
FROM cafemenu m
LEFT JOIN cafesales s ON s.idcafemenu = m.idcafemenu AND DATE(s.saletime) = @date
GROUP BY m.name";
                using (MySqlCommand cmd = new MySqlCommand(qCoffeeDaily, conn))
                {
                    cmd.Parameters.AddWithValue("@date", date);
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var name = rdr.GetString("name");
                            var qty = rdr.IsDBNull(rdr.GetOrdinal("qty")) ? 0L : rdr.GetInt64("qty");
                            var amount = rdr.IsDBNull(rdr.GetOrdinal("amount")) ? 0m : rdr.GetDecimal("amount");
                            report.Rows.Add("Coffee Daily", name, qty, amount);
                        }
                    }
                }
                int year = date.Year;
                int month = date.Month;
                string qCoffeeMonthly = @"SELECT m.name, COALESCE(SUM(s.quantity),0) AS qty, COALESCE(SUM(s.total),0) AS amount
FROM cafemenu m
LEFT JOIN cafesales s ON s.idcafemenu = m.idcafemenu AND YEAR(s.saletime)=@year AND MONTH(s.saletime)=@month
GROUP BY m.name";
                using (MySqlCommand cmd = new MySqlCommand(qCoffeeMonthly, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var name = rdr.GetString("name");
                            var qty = rdr.IsDBNull(rdr.GetOrdinal("qty")) ? 0L : rdr.GetInt64("qty");
                            var amount = rdr.IsDBNull(rdr.GetOrdinal("amount")) ? 0m : rdr.GetDecimal("amount");
                            report.Rows.Add("Coffee Monthly", name, qty, amount);
                        }
                    }
                }
            }
            dataGridAdmin.DataSource = report;
        }

        private void dateTime_ValueChanged(object sender, System.EventArgs e)
        {
            if (IsAdmin()) ShowAdminStats(dateTime.Value.Date);
        }

        private void dataGridAdmin_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void btnMenu2_Click(object sender, System.EventArgs e) { }
        private void btnMenu3_Click(object sender, System.EventArgs e) { }

        private void OpenUserLog()
        {
            using (var f = new UserLogForm())
            {
                f.ShowDialog(this);
            }
        }
        private void OpenMenuAddDialog()
        {
            using (var f = new MenuAddDialog())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    // 신규 메뉴 버튼 즉시 추가 반영
                    LoadMenuButtons();
                }
            }
        }
        private void OpenMenuEditDialog()
        {
            using (var f = new MenuEditDialog())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    LoadMenuButtons();
                }
            }
        }

        private void InsertCafeLog(string type, int userId)
        {
            using (var conn = new MySqlConnection(strConn))
            {
                conn.Open();
                long nextId = 1;
                using (var cmdMax = new MySqlCommand("SELECT IFNULL(MAX(logid),0)+1 FROM cafelog", conn))
                {
                    var obj = cmdMax.ExecuteScalar();
                    if (obj != null && obj != DBNull.Value) nextId = Convert.ToInt64(obj);
                }
                var sql = "INSERT INTO cafelog (logid, logtype, logtime, loguserid) VALUES (@id, @t, @tm, @uid)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", nextId);
                    cmd.Parameters.AddWithValue("@t", type);
                    cmd.Parameters.AddWithValue("@tm", System.DateTime.Now);
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
