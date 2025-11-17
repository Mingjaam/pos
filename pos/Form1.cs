using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace pos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static string strConn = "server = 223.130.151.111; port = 3306; database = s5701576; uid = s5701576; pwd = s5701576;";

        private int currentUserId = -1;
        private string currentUserName = null;
        private string currentUserRole = null;

        private void Form1_Load(object sender, EventArgs e)
        {
            btnLogin.Click += btnLogin_Click;
            btnLogout.Click += btnLogout_Click;
            btnMenu1.Click += (s, ev) => MenuButton_Click(s, ev, 1);
            btnMenu2.Click += (s, ev) => MenuButton_Click(s, ev, 2);
            btnMenu3.Click += (s, ev) => MenuButton_Click(s, ev, 3);
            dateTime.ValueChanged += dateTime_ValueChanged;
            UpdateUiForLoginState();
        }

        private bool IsAdmin()
        {
            return currentUserId != -1 && string.Equals(currentUserRole, "Admin", System.StringComparison.OrdinalIgnoreCase);
        }

        private void UpdateUiForLoginState()
        {
            bool loggedIn = currentUserId != -1;
            btnLogout.Enabled = loggedIn;
            btnMenu1.Enabled = loggedIn;
            btnMenu2.Enabled = loggedIn;
            btnMenu3.Enabled = loggedIn;
            btnLogout.Text = loggedIn && !string.IsNullOrEmpty(currentUserName) ? $"Logout ({currentUserName})" : "Logout";
            lblLoginStatus.Text = loggedIn && !string.IsNullOrEmpty(currentUserName) ? $"{currentUserName}님 로그인 되었습니다." : string.Empty;
            dataGridAdmin.Enabled = IsAdmin();
            dataGridAdmin.Visible = IsAdmin();
            if (!IsAdmin()) dataGridAdmin.DataSource = null;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string id = textId.Text.Trim();
            string pw = textPw.Text.Trim();
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(pw))
            {
                MessageBox.Show("ID와 PW를 입력하세요.");
                return;
            }
            using (MySqlConnection conn = new MySqlConnection(strConn))
            {
                conn.Open();
                string query = "SELECT userid, username, role FROM cafeuser WHERE username=@user AND password=@pw LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user", id);
                    cmd.Parameters.AddWithValue("@pw", pw);
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            currentUserId = rdr.GetInt32("userid");
                            currentUserName = rdr.GetString("username");
                            currentUserRole = rdr.GetString("role");
                            MessageBox.Show($"{currentUserName} ({currentUserRole})님 로그인 되셨습니다.");
                        }
                        else
                        {
                            MessageBox.Show("로그인 실패");
                            return;
                        }
                    }
                }
            }
            UpdateUiForLoginState();
            if (IsAdmin()) ShowAdminStats(dateTime.Value.Date);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            currentUserId = -1;
            currentUserName = null;
            currentUserRole = null;
            MessageBox.Show("로그아웃 되었습니다.");
            UpdateUiForLoginState();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnLogout_Click(sender, e);
        }

        private void MenuButton_Click(object sender, EventArgs e, int coffeeId)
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

        private void ShowAdminStats(DateTime date)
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

        private void dateTime_ValueChanged(object sender, EventArgs e)
        {
            if (IsAdmin()) ShowAdminStats(dateTime.Value.Date);
        }

        private void dataGridAdmin_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnMenu2_Click(object sender, EventArgs e)
        {
        }

        private void btnMenu3_Click(object sender, EventArgs e)
        {
        }

        private void lblLoginStatus_Click(object sender, EventArgs e)
        {

        }

        private void 파일ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
