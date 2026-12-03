using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace курсач
{
    public static class Logger
    {
        private static string LogFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt");

        // Имя текущего пользователя; задаётся после успешного входа
        public static string CurrentUser = "система";

        // Запись от имени текущего пользователя
        public static void Write(string action)
        {
            Write(action, CurrentUser);
        }

        // Запись от имени указанного пользователя (используется при входе)
        public static void Write(string action, string userName)
        {
            try
            {
                string line = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {userName} | {action}";
                File.AppendAllText(LogFile, line + Environment.NewLine, System.Text.Encoding.UTF8);
            }
            catch
            {
                // Если не удалось записать лог — ничего не делаем (чтобы не ломать программу)
            }
        }
    }
}