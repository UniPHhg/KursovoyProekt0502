using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FinanceTest
{
    public partial class IncomeForm : Form
    {
        private int userId;
        public IncomeForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            LoadIncomes();
        }

        private void LoadIncomes()
        {
            try
            {
                DataTable incomes = DatabaseHelper.GetIncomes(userId);
                dgvIncomes.DataSource = incomes;
                if (dgvIncomes.Columns.Contains("ID")) dgvIncomes.Columns["ID"].Visible = false;
                if (dgvIncomes.Columns.Contains("CategoryID")) dgvIncomes.Columns["CategoryID"].Visible = false;
                dgvIncomes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки доходов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string dateStr = ShowInputDialog("Введите дату (дд.мм.гггг, например 15.10.2025):", "Добавить доход", DateTime.Now.ToString("dd.MM.yyyy"));
                if (string.IsNullOrEmpty(dateStr)) return;
                if (!DateTime.TryParseExact(dateStr, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
                {
                    MessageBox.Show("Неверный формат даты. Используйте дд.мм.гггг.");
                    return;
                }
                string categoryIdStr = ShowInputDialog("Введите ID категории:", "Добавить доход");
                if (string.IsNullOrEmpty(categoryIdStr)) return;
                string amountStr = ShowInputDialog("Введите сумму:", "Добавить доход");
                if (string.IsNullOrEmpty(amountStr)) return;
                if (!int.TryParse(categoryIdStr, out int categoryId) || !decimal.TryParse(amountStr, out decimal amount))
                {
                    MessageBox.Show("Неверный формат ID категории или суммы.");
                    return;
                }

                DatabaseHelper.AddIncome(userId, date, categoryId, amount);
                LoadIncomes();
                MessageBox.Show("Доход успешно добавлен!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvIncomes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите доход для редактирования.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvIncomes.SelectedRows[0];
            int id = int.Parse(row.Cells["ID"].Value.ToString());
            DateTime currentDate = DateTime.Parse(row.Cells["Date"].Value.ToString());
            int currentCategoryId = int.Parse(row.Cells["CategoryID"].Value.ToString());
            string currentCategoryName = row.Cells["CategoryName"].Value.ToString();
            decimal currentAmount = decimal.Parse(row.Cells["Amount"].Value.ToString());

            try
            {
                string dateStr = ShowInputDialog("Введите дату (дд.мм.гггг):", "Изменить доход", currentDate.ToString("dd.MM.yyyy"));
                DateTime date = string.IsNullOrEmpty(dateStr) ? currentDate : DateTime.ParseExact(dateStr, "dd.MM.yyyy", null);
                string categoryIdStr = ShowInputDialog($"Введите ID категории (текущая: {currentCategoryName}):", "Изменить доход", currentCategoryId.ToString());
                int categoryId = string.IsNullOrEmpty(categoryIdStr) ? currentCategoryId : int.Parse(categoryIdStr);
                string amountStr = ShowInputDialog("Введите сумму:", "Изменить доход", currentAmount.ToString());
                decimal amount = string.IsNullOrEmpty(amountStr) ? currentAmount : decimal.Parse(amountStr);
                DatabaseHelper.UpdateIncome(id, date, categoryId, amount);
                LoadIncomes();
                MessageBox.Show("Доход успешно изменён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvIncomes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите доход для удаления.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int id = (int)dgvIncomes.SelectedRows[0].Cells["ID"].Value;
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этот доход?", "Подтверждение", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    DatabaseHelper.DeleteIncome(id);
                    LoadIncomes();
                    MessageBox.Show("Доход удалён!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
            LoadIncomes();
        }
        private string ShowInputDialog(string prompt, string title, string defaultValue = "")
        {
            Form inputForm = new Form() { Width = 400, Height = 150, Text = title };
            Label lbl = new Label() { Left = 10, Top = 10, Text = prompt, Width = 380 };
            TextBox txt = new TextBox() { Left = 10, Top = 40, Width = 360, Text = defaultValue };
            Button btnOk = new Button() { Text = "OK", Left = 10, Width = 80, Top = 70, DialogResult = DialogResult.OK };
            Button btnCancel = new Button() { Text = "Отмена", Left = 100, Width = 80, Top = 70, DialogResult = DialogResult.Cancel };

            inputForm.Controls.Add(lbl);
            inputForm.Controls.Add(txt);
            inputForm.Controls.Add(btnOk);
            inputForm.Controls.Add(btnCancel);
            inputForm.AcceptButton = btnOk;
            inputForm.CancelButton = btnCancel;

            return inputForm.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnAdd_Paint(object sender, PaintEventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Добавить 10000 тестовых доходов?\nДата: 19.11.2025\nКатегория ID: 3\nСумма: 30000",
                    "Массовое добавление",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes) return;

                // Без прогресс-бара, просто выполняем
                DateTime date = new DateTime(2025, 11, 19);
                int categoryId = 2;
                decimal amount = 30000m;

                int successCount = 0;

                for (int i = 0; i < 10000; i++)
                {
                    try
                    {
                        DatabaseHelper.AddIncome(userId, date, categoryId, amount);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        // Продолжаем при ошибках
                        System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
                    }
                }

                LoadIncomes();
                MessageBox.Show($"Добавлено {successCount} доходов из 10000", "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }
    }
}
