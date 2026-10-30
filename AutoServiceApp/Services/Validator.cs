using System;
using System.Text.RegularExpressions;

namespace AutoServiceApp.Services
{
    /// <summary>Проверка ввода. Каждый метод возвращает текст ошибки или null, если значение корректно.</summary>
    public static class Validator
    {
        public static string Login(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "Введите логин.";
            if (!Regex.IsMatch(value.Trim(), @"^[A-Za-z0-9_]{3,50}$"))
                return "Логин: от 3 до 50 латинских букв, цифр или знаков «_».";
            return null;
        }

        public static string Password(string value)
        {
            if (string.IsNullOrEmpty(value)) return "Введите пароль.";
            if (value.Length < 6) return "Пароль должен содержать не менее 6 символов.";
            if (!Regex.IsMatch(value, @"[A-Za-zА-Яа-яЁё]") || !Regex.IsMatch(value, @"\d"))
                return "Пароль должен содержать хотя бы одну букву и одну цифру.";
            return null;
        }

        public static string FullName(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "Введите ФИО.";
            if (value.Trim().Length > 150) return "ФИО не длиннее 150 символов.";
            if (!Regex.IsMatch(value.Trim(), @"^[А-Яа-яЁёA-Za-z\-\s\.]+$"))
                return "ФИО может содержать только буквы, пробелы, точки и дефисы.";
            return null;
        }

        public static string Phone(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "Введите телефон.";
            if (!Regex.IsMatch(value.Trim(), @"^\+7\d{10}$"))
                return "Телефон в формате +79001112233.";
            return null;
        }

        public static string Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null; // необязательное поле
            if (value.Trim().Length > 100 || !Regex.IsMatch(value.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "Некорректный адрес электронной почты.";
            return null;
        }

        public static string PlateNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "Введите госномер.";
            if (!Regex.IsMatch(value.Trim().ToUpper(), @"^[АВЕКМНОРСТУХ]\d{3}[АВЕКМНОРСТУХ]{2}\d{2,3}$"))
                return "Госномер в формате А123ВС77 (русские буквы А, В, Е, К, М, Н, О, Р, С, Т, У, Х).";
            return null;
        }

        public static string Vin(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "Введите VIN.";
            if (!Regex.IsMatch(value.Trim().ToUpper(), @"^[A-HJ-NPR-Z0-9]{17}$"))
                return "VIN: 17 латинских букв и цифр (без I, O, Q).";
            return null;
        }

        public static string Required(string value, string field, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value)) return "Заполните поле «" + field + "».";
            if (value.Trim().Length > maxLength) return "Поле «" + field + "» не длиннее " + maxLength + " символов.";
            return null;
        }

        public static string Year(string value, out int year)
        {
            year = 0;
            if (!int.TryParse(value, out year)) return "Год выпуска должен быть числом.";
            if (year < 1950 || year > Math.Min(2030, DateTime.Today.Year + 1))
                return "Год выпуска от 1950 до " + Math.Min(2030, DateTime.Today.Year + 1) + ".";
            return null;
        }

        public static string Quantity(string value, out int quantity)
        {
            quantity = 0;
            if (!int.TryParse(value, out quantity) || quantity < 1 || quantity > 100)
                return "Количество – целое число от 1 до 100.";
            return null;
        }
    }
}
