using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace FinanceTest
{
    public partial class RegisterForm : Form
    {
        const string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=E:\Учеба\курсовая4курс\FinanceTest.accdb";
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string confirm = txtConfirmPassword.Text.Trim();

            if (login == "" || pass == "" || confirm == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            else if (pass != confirm)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                string checkSql = "SELECT COUNT(*) FROM Users WHERE Username = ?";
                using (OleDbCommand cmdCheck = new OleDbCommand(checkSql, conn))
                {
                    cmdCheck.Parameters.AddWithValue("?", login);
                    int count = (int)cmdCheck.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Логин уже существует");
                        return;
                    }
                }

                string insertSql = "INSERT INTO Users (Username, [Password]) VALUES (?, ?)";
                using (OleDbCommand cmdInsert = new OleDbCommand(insertSql, conn))
                {
                    cmdInsert.Parameters.AddWithValue("?", login);
                    cmdInsert.Parameters.AddWithValue("?", pass);
                    cmdInsert.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Регистрация прошла успешно");
            this.Close();
            var log = new LoginForm();
            log.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void btnRegister_Paint(object sender, PaintEventArgs e)
        {
            var btn = sender as Button;
            var rect = btn.ClientRectangle;
            var startPoint = new Point(rect.Left, rect.Top);
            var endPoint = new Point(rect.Left, rect.Bottom);

            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(startPoint, endPoint,
                Color.FromArgb(255, 25, 25, 112),
                Color.FromArgb(255, 75, 0, 130)))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, rect, btn.ForeColor,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(this.ClientRectangle,
                Color.FromArgb(255, 46, 139, 87),
                Color.FromArgb(255, 238, 130, 238), 90F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}
