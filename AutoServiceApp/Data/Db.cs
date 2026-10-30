using System;
using System.Configuration;
using System.Data.SqlClient;

namespace AutoServiceApp.Data
{
    /// <summary>Подключение к базе данных AutoServiceDB.</summary>
    public static class Db
    {
        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["AutoServiceDB"];
                if (cs == null)
                    throw new InvalidOperationException("В App.config не найдена строка подключения AutoServiceDB");
                return cs.ConnectionString;
            }
        }

        public static SqlConnection Open()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static object ToDb(object value)
        {
            return value ?? DBNull.Value;
        }

        public static object ToDb(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }
    }

    /// <summary>Ошибка работы с данными, текст которой можно показать пользователю.</summary>
    public class AppDataException : Exception
    {
        public AppDataException(string message, Exception inner) : base(message, inner) { }

        public static AppDataException From(SqlException ex)
        {
            switch (ex.Number)
            {
                case 2627:
                case 2601:
                    return new AppDataException("Запись с такими данными уже существует.", ex);
                case 547:
                    return new AppDataException("Операция нарушает ограничения базы данных (связи или проверки значений).", ex);
                case -2:
                    return new AppDataException("Превышено время ожидания ответа от сервера БД.", ex);
                case 4060:
                case 18456:
                case 53:
                case 2:
                case -1:
                    return new AppDataException("Нет подключения к базе данных. Проверьте строку подключения в App.config.", ex);
                default:
                    return new AppDataException("Ошибка базы данных: " + ex.Message, ex);
            }
        }
    }
}
