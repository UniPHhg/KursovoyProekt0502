using System;
using System.Windows.Forms;

namespace FinanceTest
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
            Application.Idle += OnApplicationIdle;
        }
        private static void OnApplicationIdle(object sender, EventArgs e)
        {
            // Если нет открытых форм, завершаем приложение
            if (Application.OpenForms.Count == 0)
            {
                Application.Exit();
            }
        }
    }
}
