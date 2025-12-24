using ContactValidationLibrary;

namespace ContactValidationTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование ContactValidationLibrary ===\n");

            // Тест проверки ФИО
            Console.WriteLine("1. Проверка ФИО:");
            string[] fullNames = { "Иванов Иван Иванович", "Петров-Сидоров Петр", "Иванов123", "Иванов И.И." };
            foreach (string name in fullNames)
            {
                bool isValid = ContactValidator.ValidateFullName(name);
                Console.WriteLine($"   \"{name}\" -> {(isValid ? "валидно" : "не валидно")}");
            }

            // Тест проверки возраста
            Console.WriteLine("\n2. Проверка возраста:");
            string[] ages = { "25", "123", "abc", "25.5", "0" };
            foreach (string age in ages)
            {
                bool isValid = ContactValidator.ValidateAge(age);
                Console.WriteLine($"   \"{age}\" -> {(isValid ? "валидно" : "не валидно")}");
            }

            // Тест проверки телефона
            Console.WriteLine("\n3. Проверка телефона:");
            string[] phones = { "+7(123)456-78-90", "8(123)456-78-90", "+71234567890", "81234567890", "1234567890", "abc" };
            foreach (string phone in phones)
            {
                bool isValid = ContactValidator.ValidatePhone(phone);
                Console.WriteLine($"   \"{phone}\" -> {(isValid ? "валидно" : "не валидно")}");
            }

            // Тест проверки email
            Console.WriteLine("\n4. Проверка email:");
            string[] emails = { "test@example.com", "user.name@domain.co.uk", "invalid.email", "@domain.com", "user@domain" };
            foreach (string email in emails)
            {
                bool isValid = ContactValidator.ValidateEmail(email);
                Console.WriteLine($"   \"{email}\" -> {(isValid ? "валидно" : "не валидно")}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

