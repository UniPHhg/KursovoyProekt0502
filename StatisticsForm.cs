using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FinanceTest
{
    public partial class StatisticsForm : Form
    {
        private int userId;
        public StatisticsForm(int userId)
        {
            this.userId = userId;
            InitializeComponent();
        }
        private void btnShowExp_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime start = dtpStart.Value;
                DateTime end = dtpEnd.Value;

                if (start > end)
                {
                    MessageBox.Show("Дата начала должна быть раньше или равна дате окончания.");
                    return;
                }

                DataTable dtExp = DatabaseHelper.GetExpenseStats(userId, start, end);

                if (dtExp.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных по расходам в выбранном периоде.");
                }

                dgvStatsExp.DataSource = dtExp;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}");
            }
        }

        private void btnShowInc_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime start = dtpStart.Value;
                DateTime end = dtpEnd.Value;

                if (start > end)
                {
                    MessageBox.Show("Дата начала должна быть раньше или равна дате окончания.");
                    return;
                }

                DataTable dtInc = DatabaseHelper.GetIncomeStats(userId, start, end);

                if (dtInc.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных по доходам в выбранном периоде.");
                }

                dgvStatsInc.DataSource = dtInc;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
