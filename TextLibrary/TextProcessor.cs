using System.Text;
using System.Text.RegularExpressions;

namespace TextLibrary
{
    /// <summary>
    /// Класс для работы с текстом
    /// </summary>
    public static class TextProcessor
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом
        /// </summary>
        /// <param name="text">Текст для проверки</param>
        /// <returns>true, если текст является палиндромом</returns>
        public static bool IsPalindrome(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            // Удаляем пробелы и приводим к нижнему регистру
            string cleaned = Regex.Replace(text.ToLower(), @"\s+", "");
            
            // Удаляем знаки препинания
            cleaned = Regex.Replace(cleaned, @"[^\p{L}\p{N}]", "");
            
            // Проверяем на палиндром
            int left = 0;
            int right = cleaned.Length - 1;
            
            while (left < right)
            {
                if (cleaned[left] != cleaned[right])
                    return false;
                
                left++;
                right--;
            }
            
            return true;
        }

        /// <summary>
        /// Подсчитывает количество предложений в тексте
        /// </summary>
        /// <param name="text">Текст для анализа</param>
        /// <returns>Количество предложений</returns>
        public static int CountSentences(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            // Разделяем текст по знакам конца предложения
            string[] sentences = Regex.Split(text, @"[.!?]+");
            
            // Фильтруем пустые строки
            return sentences.Count(s => !string.IsNullOrWhiteSpace(s));
        }

        /// <summary>
        /// Переворачивает строку
        /// </summary>
        /// <param name="text">Текст для переворота</param>
        /// <returns>Перевернутая строка</returns>
        public static string ReverseString(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            char[] chars = text.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
    }
}

