using System;
using System.Data;
using System.Data.OleDb;

namespace FinanceTest
{
    public class DatabaseHelper
    {
        private static string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=E:\Учеба\курсовая4курс\FinanceTest.accdb;";
        public static void ExecuteNonQuery(string query, OleDbParameter[] parameters = null)
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static DataTable ExecuteQuery(string query, OleDbParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
        public static int ValidateUser(string username, string password)
        {
            string query = "SELECT ID FROM Users WHERE Username = ? AND Password = ?";
            OleDbParameter[] parameters = {
                new OleDbParameter("@username", username),
                new OleDbParameter("@password", password)
            };
            DataTable dt = ExecuteQuery(query, parameters);
            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["ID"]) : -1;
        }

        public static bool RegisterUser(string username, string password)
        {
            string query = "INSERT INTO Users (Username, Password) VALUES (?, ?)";
            OleDbParameter[] parameters = {
                new OleDbParameter("@username", username),
                new OleDbParameter("@password", password)
            };
            try
            {
                ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static DataTable GetIncomes(int userId)
        {
            string query = "SELECT i.ID, i.CategoryID, c.Name AS Категория, i.[Date] as Дата, i.Amount as Сумма FROM Incomes i INNER JOIN Categories c ON i.CategoryID = c.ID WHERE i.UserID = ?";
            OleDbParameter[] parameters = new OleDbParameter[1];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = userId };

            return ExecuteQuery(query, parameters);
        }
        public static void AddIncome(int userId, DateTime date, int categoryId, decimal amount)
        {
            string query = "INSERT INTO Incomes (UserID, [Date], CategoryID, Amount) VALUES (?, ?, ?, ?)";
            OleDbParameter[] parameters = new OleDbParameter[4];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = userId };
            parameters[1] = new OleDbParameter() { OleDbType = OleDbType.Date, Value = date };
            parameters[2] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = categoryId };
            parameters[3] = new OleDbParameter() { OleDbType = OleDbType.Currency, Value = amount };

            ExecuteNonQuery(query, parameters);
        }
        public static void UpdateIncome(int id, DateTime date, int categoryId, decimal amount)
        {
            string query = "UPDATE Incomes SET [Date] = ?, CategoryID = ?, Amount = ? WHERE ID = ?";
            OleDbParameter[] parameters = new OleDbParameter[4];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Date, Value = date };
            parameters[1] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = categoryId };
            parameters[2] = new OleDbParameter() { OleDbType = OleDbType.Currency, Value = amount };
            parameters[3] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = id };

            ExecuteNonQuery(query, parameters);
        }
        public static void DeleteIncome(int id)
        {
            string query = "DELETE FROM Incomes WHERE ID = ?";
            OleDbParameter[] parameters = new OleDbParameter[1];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = id };

            ExecuteNonQuery(query, parameters);
        }
        public static DataTable GetExpenses(int userId)
        {
            string query = "SELECT e.ID, e.UserID, e.[Date] as Дата, e.CategoryID, c.Name AS Категория, e.Amount as Сумма FROM Expenses e INNER JOIN Categories c ON e.CategoryID = c.ID WHERE e.UserID = ?";
            OleDbParameter[] parameters = new OleDbParameter[1];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = userId };

            return ExecuteQuery(query, parameters);
        }
        public static void AddExpense(int userId, DateTime date, int categoryId, decimal amount)
        {
            string query = "INSERT INTO Expenses (UserID, [Date], CategoryID, Amount) VALUES (?, ?, ?, ?)";
            OleDbParameter[] parameters = new OleDbParameter[4];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = userId };
            parameters[1] = new OleDbParameter() { OleDbType = OleDbType.Date, Value = date };
            parameters[2] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = categoryId };
            parameters[3] = new OleDbParameter() { OleDbType = OleDbType.Currency, Value = amount };

            ExecuteNonQuery(query, parameters);
        }
        public static void UpdateExpense(int id, DateTime date, int categoryId, decimal amount)
        {
            string query = "UPDATE Expenses SET [Date] = ?, CategoryID = ?, Amount = ? WHERE ID = ?";
            OleDbParameter[] parameters = new OleDbParameter[4];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Date, Value = date };
            parameters[1] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = categoryId };
            parameters[2] = new OleDbParameter() { OleDbType = OleDbType.Currency, Value = amount };
            parameters[3] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = id };

            ExecuteNonQuery(query, parameters);
        }
        public static void DeleteExpense(int id)
        {
            string query = "DELETE FROM Expenses WHERE ID = ?";
            OleDbParameter[] parameters = new OleDbParameter[1];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = id };

            ExecuteNonQuery(query, parameters);
        }
        public static DataTable GetIncomeStats(int userId, DateTime startDate, DateTime endDate)
        {
            string query = "SELECT c.Name AS Категория, i.[Date] AS Дата_дохода, SUM(i.Amount) AS Сумма FROM Incomes i INNER JOIN Categories c ON i.CategoryID = c.ID WHERE i.UserID = ? AND i.[Date] BETWEEN ? AND ? GROUP BY c.Name, i.[Date] ORDER BY c.Name, i.[Date]";
            OleDbParameter[] parameters = new OleDbParameter[3];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = userId };
            parameters[1] = new OleDbParameter() { OleDbType = OleDbType.Date, Value = startDate };
            parameters[2] = new OleDbParameter() { OleDbType = OleDbType.Date, Value = endDate };
            return ExecuteQuery(query, parameters);
        }
        public static DataTable GetExpenseStats(int userId, DateTime startDate, DateTime endDate)
        {
            string query = "SELECT Categories.Name AS Категория, Expenses.Date AS Дата_расхода, SUM(Expenses.Amount) AS Сумма FROM Expenses INNER JOIN Categories ON Expenses.CategoryID = Categories.ID WHERE Expenses.UserID = ? AND Expenses.Date BETWEEN ? AND ? GROUP BY Categories.Name, Expenses.Date ORDER BY Categories.Name, Expenses.Date";
            OleDbParameter[] parameters = new OleDbParameter[3];
            parameters[0] = new OleDbParameter() { OleDbType = OleDbType.Integer, Value = userId };
            parameters[1] = new OleDbParameter() { OleDbType = OleDbType.Date, Value = startDate };
            parameters[2] = new OleDbParameter() { OleDbType = OleDbType.Date, Value = endDate };

            return ExecuteQuery(query, parameters);
        }
        public static DataTable GetCategories()
        {
            string query = "SELECT ID, Name FROM Categories";
            return ExecuteQuery(query);
        }
    }
}
