using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinanceTest
{
    public partial class CalculatorForm : Form
    {
        public CalculatorForm()
        {
            InitializeComponent();
            this.Text = "Калькулятор времени накопления";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                decimal salary = decimal.Parse(txtSalary.Text);
                decimal expenses = decimal.Parse(txtExpenses.Text);
                decimal target = decimal.Parse(txtTargetAmount.Text);

                decimal monthly = salary - expenses;
                if (monthly <= 0)
                {
                    lblResult.Text = "Расходы превышают зарплату. Накопление невозможно.";
                    return;
                }

                decimal total = 0;
                int months = 0;
                const int maxMonths = 100 * 12;

                while (total < target && months < maxMonths)
                {
                    total += monthly;
                    months++;
                }

                if (months >= maxMonths)
                {
                    lblResult.Text = "Цель недостижима при текущих параметрах.";
                }
                else
                {
                    int years = months / 12;
                    int remainingMonths = months % 12;
                    lblResult.Text = $"Нужно копить: {years} лет и {remainingMonths} месяцев.";
                }
            }
            catch
            {
                lblResult.Text = "Ошибка ввода данных. Проверьте числа.";
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnBack_Paint(object sender, PaintEventArgs e)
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
