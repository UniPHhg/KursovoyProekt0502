using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinanceTest
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }
            int userId = DatabaseHelper.ValidateUser(username, password);
            if (userId != -1)
            {
                MainForm mainForm = new MainForm(userId, username);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.");
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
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
        private void btnLogin_Paint(object sender, PaintEventArgs e)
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
    }
}
