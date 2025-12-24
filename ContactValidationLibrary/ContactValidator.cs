using System.Text.RegularExpressions;

namespace ContactValidationLibrary
{
    /// <summary>
    /// Класс для проверки контактных данных пользователя
    /// </summary>
    public static class ContactValidator
    {
        /// <summary>
        /// Проверяет, содержит ли ФИО только буквы
        /// </summary>
        /// <param name="fullName">ФИО для проверки</param>
        /// <returns>true, если ФИО содержит только буквы</returns>
        public static bool ValidateFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return false;

            // Проверяем, что строка содержит только буквы, пробелы и дефисы
            // (для двойных фамилий и имен с дефисом)
            return Regex.IsMatch(fullName, @"^[\p{L}\s\-]+$");
        }

        /// <summary>
        /// Проверяет, содержит ли возраст только цифры
        /// </summary>
        /// <param name="age">Возраст для проверки</param>
        /// <returns>true, если возраст содержит только цифры</returns>
        public static bool ValidateAge(string age)
        {
            if (string.IsNullOrWhiteSpace(age))
                return false;

            // Проверяем, что строка содержит только цифры
            return Regex.IsMatch(age, @"^\d+$");
        }

        /// <summary>
        /// Проверяет, соответствует ли телефон заданному формату
        /// Поддерживает форматы: +7(XXX)XXX-XX-XX, 8(XXX)XXX-XX-XX, +7XXXXXXXXXX
        /// </summary>
        /// <param name="phone">Номер телефона для проверки</param>
        /// <returns>true, если телефон соответствует формату</returns>
        public static bool ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Паттерн для российских номеров телефонов
            // Поддерживает форматы: +7(XXX)XXX-XX-XX, 8(XXX)XXX-XX-XX, +7XXXXXXXXXX, 8XXXXXXXXXX
            string pattern = @"^(\+7|8)[\s\-]?\(?\d{3}\)?[\s\-]?\d{3}[\s\-]?\d{2}[\s\-]?\d{2}$";
            
            return Regex.IsMatch(phone, pattern);
        }

        /// <summary>
        /// Проверяет, соответствует ли email заданному формату
        /// </summary>
        /// <param name="email">Email для проверки</param>
        /// <returns>true, если email соответствует формату</returns>
        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Стандартный паттерн для проверки email
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            
            return Regex.IsMatch(email, pattern);
        }
    }
}

