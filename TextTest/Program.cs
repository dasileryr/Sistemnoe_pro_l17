using TextLibrary;

namespace TextTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование TextLibrary ===\n");

            // Тест проверки на палиндром
            Console.WriteLine("1. Проверка на палиндром:");
            string[] testPalindromes = { "А роза упала на лапу Азора", "level", "hello", "шалаш", "12321" };
            foreach (string text in testPalindromes)
            {
                bool isPal = TextProcessor.IsPalindrome(text);
                Console.WriteLine($"   \"{text}\" -> {(isPal ? "палиндром" : "не палиндром")}");
            }

            // Тест подсчета предложений
            Console.WriteLine("\n2. Подсчет количества предложений:");
            string testText = "Первое предложение. Второе предложение! Третье предложение? Четвертое предложение.";
            int sentenceCount = TextProcessor.CountSentences(testText);
            Console.WriteLine($"   Текст: \"{testText}\"");
            Console.WriteLine($"   Количество предложений: {sentenceCount}");

            // Тест переворота строки
            Console.WriteLine("\n3. Переворот строки:");
            string[] testStrings = { "Hello World", "12345", "Привет" };
            foreach (string text in testStrings)
            {
                string reversed = TextProcessor.ReverseString(text);
                Console.WriteLine($"   \"{text}\" -> \"{reversed}\"");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

