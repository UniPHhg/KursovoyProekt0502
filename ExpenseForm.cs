using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FinanceTest
{
    public partial class ExpenseForm : Form
    {
        private int userId;
        public ExpenseForm(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            LoadExpenses();
        }
        private void LoadExpenses()
        {
            try
            {
                DataTable expenses = DatabaseHelper.GetExpenses(userId);
                dgvExpenses.DataSource = expenses;

                string[] hiddenColumns = { "ID", "CategoryID", "UserID" };
                foreach (string colName in hiddenColumns)
                {
                    if (dgvExpenses.Columns.Contains(colName))
                        dgvExpenses.Columns[colName].Visible = false;
                }
                if (dgvExpenses.Columns.Contains("CategoryName") && dgvExpenses.Columns.Contains("Date") && dgvExpenses.Columns.Contains("Amount"))
                {
                    dgvExpenses.Columns["CategoryName"].HeaderText = "Категория";
                    dgvExpenses.Columns["CategoryName"].DisplayIndex = 1;
                    dgvExpenses.Columns["Date"].HeaderText = "Дата";
                    dgvExpenses.Columns["Date"].DefaultCellStyle.Format = "dd.MM.yyyy";
                    dgvExpenses.Columns["Amount"].HeaderText = "Сумма";
                    dgvExpenses.Columns["Amount"].DefaultCellStyle.Format = "C";
                    dgvExpenses.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расходов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string dateStr = ShowInputDialog("Введите дату (дд.мм.гггг, например 15.10.2025):", "Добавить расход", DateTime.Now.ToString("dd.MM.yyyy"));
                if (string.IsNullOrEmpty(dateStr)) return;
                if (!DateTime.TryParseExact(dateStr, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
                {
                    MessageBox.Show("Неверный формат даты. Используйте дд.мм.гггг.");
                    return;
                }

                string categoryIdStr = ShowInputDialog("Введите ID категории (число):", "Добавить расход");
                if (string.IsNullOrEmpty(categoryIdStr)) return;
                if (!int.TryParse(categoryIdStr, out int categoryId))
                {
                    MessageBox.Show("ID категории должен быть целым числом.");
                    return;
                }

                string amountStr = ShowInputDialog("Введите сумму (число):", "Добавить расход");
                if (string.IsNullOrEmpty(amountStr)) return;
                if (!decimal.TryParse(amountStr, out decimal amount))
                {
                    MessageBox.Show("Сумма должна быть числом.");
                    return;
                }
                if (amount <= 0)
                {
                    MessageBox.Show("Сумма должна быть положительной.");
                    return;
                }

                DatabaseHelper.AddExpense(userId, date, categoryId, amount);
                LoadExpenses();
                MessageBox.Show("Расход добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}");
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите расход для редактирования.");
                return;
            }

            DataGridViewRow row = dgvExpenses.SelectedRows[0];
            int id = int.Parse(row.Cells["ID"].Value.ToString());
            DateTime currentDate = DateTime.Parse(row.Cells["Date"].Value.ToString());
            int currentCategoryId = int.Parse(row.Cells["CategoryID"].Value.ToString());
            string currentCategoryName = row.Cells["CategoryName"].Value.ToString();
            decimal currentAmount = decimal.Parse(row.Cells["Amount"].Value.ToString());

            try
            {
                string dateStr = ShowInputDialog("Введите дату (дд.мм.гггг):", "Изменить расход", currentDate.ToString("dd.MM.yyyy"));
                DateTime date = string.IsNullOrEmpty(dateStr) ? currentDate : DateTime.ParseExact(dateStr, "dd.MM.yyyy", null);

                string categoryIdStr = ShowInputDialog($"Введите ID категории (текущая: {currentCategoryName}):", "Изменить расход", currentCategoryId.ToString());
                int categoryId = string.IsNullOrEmpty(categoryIdStr) ? currentCategoryId : int.Parse(categoryIdStr);

                string amountStr = ShowInputDialog("Введите сумму:", "Изменить расход", currentAmount.ToString());
                decimal amount = string.IsNullOrEmpty(amountStr) ? currentAmount : decimal.Parse(amountStr);

                DatabaseHelper.UpdateExpense(id, date, categoryId, amount);
                LoadExpenses();
                MessageBox.Show("Расход изменён!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите расход для удаления.");
                return;
            }

            try
            {
                int id = (int)dgvExpenses.SelectedRows[0].Cells["ID"].Value;
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этот расход?", "Подтверждение", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    DatabaseHelper.DeleteExpense(id);
                    LoadExpenses();
                    MessageBox.Show("Расход удалён!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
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

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
