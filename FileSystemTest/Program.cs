using FileSystemLibrary;

namespace FileSystemTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование FileSystemLibrary ===\n");

            string testDir = Path.Combine(Directory.GetCurrentDirectory(), "TestFiles");
            string testFile1 = Path.Combine(testDir, "test1.txt");
            string testFile2 = Path.Combine(testDir, "test2.txt");
            string testFile3 = Path.Combine(testDir, "test3.txt");
            string copyDir = Path.Combine(Directory.GetCurrentDirectory(), "TestFilesCopy");
            string reportDir = Path.Combine(Directory.GetCurrentDirectory(), "Reports");

            try
            {
                // Создаем тестовую директорию и файлы
                if (!Directory.Exists(testDir))
                {
                    Directory.CreateDirectory(testDir);
                }

                File.WriteAllText(testFile1, "Это тестовый файл. Он содержит слово тест несколько раз. Тест завершен.");
                File.WriteAllText(testFile2, "Второй файл с текстом. Здесь тоже есть слово тест.");
                File.WriteAllText(testFile3, "Третий файл без искомого слова.");

                Console.WriteLine("1. Копирование файла:");
                string copiedFile = Path.Combine(testDir, "test1_copy.txt");
                FileSystemHelper.CopyFile(testFile1, copiedFile);
                Console.WriteLine($"   Файл скопирован: {copiedFile}");
                Console.WriteLine($"   Файл существует: {File.Exists(copiedFile)}");

                Console.WriteLine("\n2. Копирование директории:");
                FileSystemHelper.CopyDirectory(testDir, copyDir);
                Console.WriteLine($"   Директория скопирована: {copyDir}");
                Console.WriteLine($"   Директория существует: {Directory.Exists(copyDir)}");

                Console.WriteLine("\n3. Удаление файла по имени:");
                FileSystemHelper.DeleteFile(copiedFile);
                Console.WriteLine($"   Файл удален: {copiedFile}");
                Console.WriteLine($"   Файл существует: {File.Exists(copiedFile)}");

                Console.WriteLine("\n4. Удаление файлов по набору имен:");
                string[] filesToDelete = { testFile2, testFile3 };
                FileSystemHelper.DeleteFiles(filesToDelete);
                Console.WriteLine("   Файлы удалены из массива");

                Console.WriteLine("\n5. Удаление файлов по маске:");
                // Создаем еще несколько файлов для теста
                File.WriteAllText(Path.Combine(testDir, "temp1.txt"), "temp");
                File.WriteAllText(Path.Combine(testDir, "temp2.txt"), "temp");
                File.WriteAllText(Path.Combine(testDir, "data.dat"), "data");
                
                FileSystemHelper.DeleteFilesByMask(testDir, "temp*.txt");
                Console.WriteLine("   Файлы с маской temp*.txt удалены");

                Console.WriteLine("\n6. Перенос файла:");
                string movedFile = Path.Combine(testDir, "data.dat");
                string newLocation = Path.Combine(testDir, "moved_data.dat");
                if (File.Exists(movedFile))
                {
                    FileSystemHelper.MoveFile(movedFile, newLocation);
                    Console.WriteLine($"   Файл перенесен: {movedFile} -> {newLocation}");
                }

                Console.WriteLine("\n7. Поиск слова в файле:");
                // Создаем файл для поиска
                string searchFile = Path.Combine(testDir, "search_test.txt");
                File.WriteAllText(searchFile, "Это файл для поиска.\nЗдесь есть слово тест.\nИ еще раз тест встречается.");
                
                string reportFile1 = Path.Combine(reportDir, "file_search_report.txt");
                FileSystemHelper.SearchWordInFile(searchFile, "тест", reportFile1);
                Console.WriteLine($"   Поиск выполнен, отчет создан: {reportFile1}");
                if (File.Exists(reportFile1))
                {
                    Console.WriteLine("   Содержимое отчета:");
                    Console.WriteLine(new string('-', 50));
                    Console.WriteLine(File.ReadAllText(reportFile1));
                    Console.WriteLine(new string('-', 50));
                }

                Console.WriteLine("\n8. Поиск слова в папке:");
                // Создаем несколько файлов в папке
                File.WriteAllText(Path.Combine(testDir, "file1.txt"), "Файл один с словом тест.");
                File.WriteAllText(Path.Combine(testDir, "file2.txt"), "Файл два без искомого слова.");
                File.WriteAllText(Path.Combine(testDir, "file3.txt"), "Файл три. Тест здесь тоже есть.");
                
                string reportFile2 = Path.Combine(reportDir, "directory_search_report.txt");
                FileSystemHelper.SearchWordInDirectory(testDir, "тест", reportFile2, "*.txt");
                Console.WriteLine($"   Поиск выполнен, отчет создан: {reportFile2}");
                if (File.Exists(reportFile2))
                {
                    Console.WriteLine("   Содержимое отчета:");
                    Console.WriteLine(new string('-', 50));
                    Console.WriteLine(File.ReadAllText(reportFile2));
                    Console.WriteLine(new string('-', 50));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

