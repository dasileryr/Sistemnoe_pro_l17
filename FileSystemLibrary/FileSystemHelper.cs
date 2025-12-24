using System.Text;
using System.Text.RegularExpressions;

namespace FileSystemLibrary
{
    /// <summary>
    /// Класс для работы с файловой системой
    /// </summary>
    public static class FileSystemHelper
    {
        /// <summary>
        /// Копирует файл
        /// </summary>
        /// <param name="sourcePath">Путь к исходному файлу</param>
        /// <param name="destinationPath">Путь к целевому файлу</param>
        /// <param name="overwrite">Перезаписывать ли файл, если он существует</param>
        public static void CopyFile(string sourcePath, string destinationPath, bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
                throw new ArgumentException("Путь к исходному файлу не может быть пустым", nameof(sourcePath));
            
            if (string.IsNullOrWhiteSpace(destinationPath))
                throw new ArgumentException("Путь к целевому файлу не может быть пустым", nameof(destinationPath));
            
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException($"Исходный файл не найден: {sourcePath}");
            
            // Создаем директорию для целевого файла, если она не существует
            string? directory = Path.GetDirectoryName(destinationPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            File.Copy(sourcePath, destinationPath, overwrite);
        }

        /// <summary>
        /// Копирует директорию со всем содержимым
        /// </summary>
        /// <param name="sourceDir">Путь к исходной директории</param>
        /// <param name="destinationDir">Путь к целевой директории</param>
        /// <param name="overwrite">Перезаписывать ли файлы, если они существуют</param>
        public static void CopyDirectory(string sourceDir, string destinationDir, bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(sourceDir))
                throw new ArgumentException("Путь к исходной директории не может быть пустым", nameof(sourceDir));
            
            if (string.IsNullOrWhiteSpace(destinationDir))
                throw new ArgumentException("Путь к целевой директории не может быть пустым", nameof(destinationDir));
            
            if (!Directory.Exists(sourceDir))
                throw new DirectoryNotFoundException($"Исходная директория не найдена: {sourceDir}");
            
            // Создаем целевую директорию
            if (!Directory.Exists(destinationDir))
            {
                Directory.CreateDirectory(destinationDir);
            }
            
            // Копируем все файлы
            string[] files = Directory.GetFiles(sourceDir);
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(destinationDir, fileName);
                File.Copy(file, destFile, overwrite);
            }
            
            // Рекурсивно копируем поддиректории
            string[] dirs = Directory.GetDirectories(sourceDir);
            foreach (string dir in dirs)
            {
                string dirName = Path.GetFileName(dir);
                string destDir = Path.Combine(destinationDir, dirName);
                CopyDirectory(dir, destDir, overwrite);
            }
        }

        /// <summary>
        /// Удаляет файл по имени
        /// </summary>
        /// <param name="filePath">Путь к файлу для удаления</param>
        public static void DeleteFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));
            
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");
            
            File.Delete(filePath);
        }

        /// <summary>
        /// Удаляет файлы по набору имен
        /// </summary>
        /// <param name="filePaths">Массив путей к файлам для удаления</param>
        public static void DeleteFiles(string[] filePaths)
        {
            if (filePaths == null || filePaths.Length == 0)
                throw new ArgumentException("Массив путей к файлам не может быть пустым", nameof(filePaths));
            
            foreach (string filePath in filePaths)
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }

        /// <summary>
        /// Удаляет файлы по маске
        /// </summary>
        /// <param name="directory">Директория для поиска</param>
        /// <param name="searchPattern">Маска поиска (например, "*.txt")</param>
        /// <param name="searchOption">Опции поиска (только в текущей директории или рекурсивно)</param>
        public static void DeleteFilesByMask(string directory, string searchPattern, SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            if (string.IsNullOrWhiteSpace(directory))
                throw new ArgumentException("Путь к директории не может быть пустым", nameof(directory));
            
            if (string.IsNullOrWhiteSpace(searchPattern))
                throw new ArgumentException("Маска поиска не может быть пустой", nameof(searchPattern));
            
            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException($"Директория не найдена: {directory}");
            
            string[] files = Directory.GetFiles(directory, searchPattern, searchOption);
            foreach (string file in files)
            {
                File.Delete(file);
            }
        }

        /// <summary>
        /// Переносит файл из одного места в другое
        /// </summary>
        /// <param name="sourcePath">Путь к исходному файлу</param>
        /// <param name="destinationPath">Путь к целевому файлу</param>
        public static void MoveFile(string sourcePath, string destinationPath)
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
                throw new ArgumentException("Путь к исходному файлу не может быть пустым", nameof(sourcePath));
            
            if (string.IsNullOrWhiteSpace(destinationPath))
                throw new ArgumentException("Путь к целевому файлу не может быть пустым", nameof(destinationPath));
            
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException($"Исходный файл не найден: {sourcePath}");
            
            // Создаем директорию для целевого файла, если она не существует
            string? directory = Path.GetDirectoryName(destinationPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            File.Move(sourcePath, destinationPath);
        }

        /// <summary>
        /// Ищет слово в файле и создает файл отчета с полученной информацией
        /// </summary>
        /// <param name="filePath">Путь к файлу для поиска</param>
        /// <param name="searchWord">Слово для поиска</param>
        /// <param name="reportPath">Путь к файлу отчета</param>
        /// <param name="caseSensitive">Учитывать ли регистр при поиске</param>
        public static void SearchWordInFile(string filePath, string searchWord, string reportPath, bool caseSensitive = false)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));
            
            if (string.IsNullOrWhiteSpace(searchWord))
                throw new ArgumentException("Слово для поиска не может быть пустым", nameof(searchWord));
            
            if (string.IsNullOrWhiteSpace(reportPath))
                throw new ArgumentException("Путь к файлу отчета не может быть пустым", nameof(reportPath));
            
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");
            
            List<SearchResult> results = new List<SearchResult>();
            string[] lines = File.ReadAllLines(filePath);
            
            StringComparison comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                int lineNumber = i + 1;
                
                // Ищем все вхождения слова в строке
                int index = 0;
                while ((index = line.IndexOf(searchWord, index, comparison)) != -1)
                {
                    results.Add(new SearchResult
                    {
                        LineNumber = lineNumber,
                        Position = index + 1,
                        Context = line.Trim()
                    });
                    index += searchWord.Length;
                }
            }
            
            // Создаем отчет
            CreateSearchReport(filePath, searchWord, results, reportPath);
        }

        /// <summary>
        /// Ищет слово в папке и создает файл отчета с полученной информацией
        /// </summary>
        /// <param name="directoryPath">Путь к папке для поиска</param>
        /// <param name="searchWord">Слово для поиска</param>
        /// <param name="reportPath">Путь к файлу отчета</param>
        /// <param name="searchPattern">Маска поиска файлов (например, "*.txt")</param>
        /// <param name="caseSensitive">Учитывать ли регистр при поиске</param>
        public static void SearchWordInDirectory(string directoryPath, string searchWord, string reportPath, string searchPattern = "*.*", bool caseSensitive = false)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
                throw new ArgumentException("Путь к папке не может быть пустым", nameof(directoryPath));
            
            if (string.IsNullOrWhiteSpace(searchWord))
                throw new ArgumentException("Слово для поиска не может быть пустым", nameof(searchWord));
            
            if (string.IsNullOrWhiteSpace(reportPath))
                throw new ArgumentException("Путь к файлу отчета не может быть пустым", nameof(reportPath));
            
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException($"Папка не найдена: {directoryPath}");
            
            List<FileSearchResult> fileResults = new List<FileSearchResult>();
            string[] files = Directory.GetFiles(directoryPath, searchPattern, SearchOption.AllDirectories);
            
            StringComparison comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            
            foreach (string filePath in files)
            {
                try
                {
                    string[] lines = File.ReadAllLines(filePath);
                    List<SearchResult> results = new List<SearchResult>();
                    
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i];
                        int lineNumber = i + 1;
                        
                        int index = 0;
                        while ((index = line.IndexOf(searchWord, index, comparison)) != -1)
                        {
                            results.Add(new SearchResult
                            {
                                LineNumber = lineNumber,
                                Position = index + 1,
                                Context = line.Trim()
                            });
                            index += searchWord.Length;
                        }
                    }
                    
                    if (results.Count > 0)
                    {
                        fileResults.Add(new FileSearchResult
                        {
                            FilePath = filePath,
                            Results = results
                        });
                    }
                }
                catch (Exception ex)
                {
                    // Пропускаем файлы, которые не удалось прочитать
                    fileResults.Add(new FileSearchResult
                    {
                        FilePath = filePath,
                        Error = ex.Message,
                        Results = new List<SearchResult>()
                    });
                }
            }
            
            // Создаем отчет
            CreateDirectorySearchReport(directoryPath, searchWord, fileResults, reportPath);
        }

        /// <summary>
        /// Создает файл отчета для поиска в файле
        /// </summary>
        private static void CreateSearchReport(string filePath, string searchWord, List<SearchResult> results, string reportPath)
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine("=== ОТЧЕТ О ПОИСКЕ СЛОВА В ФАЙЛЕ ===");
            report.AppendLine($"Файл: {filePath}");
            report.AppendLine($"Искомое слово: {searchWord}");
            report.AppendLine($"Дата поиска: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine($"Всего найдено вхождений: {results.Count}");
            report.AppendLine();
            
            if (results.Count > 0)
            {
                report.AppendLine("Результаты поиска:");
                report.AppendLine(new string('-', 80));
                
                foreach (var result in results)
                {
                    report.AppendLine($"Строка {result.LineNumber}, позиция {result.Position}:");
                    report.AppendLine($"  {result.Context}");
                    report.AppendLine();
                }
            }
            else
            {
                report.AppendLine("Слово не найдено в файле.");
            }
            
            // Создаем директорию для отчета, если она не существует
            string? directory = Path.GetDirectoryName(reportPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            File.WriteAllText(reportPath, report.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// Создает файл отчета для поиска в папке
        /// </summary>
        private static void CreateDirectorySearchReport(string directoryPath, string searchWord, List<FileSearchResult> fileResults, string reportPath)
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine("=== ОТЧЕТ О ПОИСКЕ СЛОВА В ПАПКЕ ===");
            report.AppendLine($"Папка: {directoryPath}");
            report.AppendLine($"Искомое слово: {searchWord}");
            report.AppendLine($"Дата поиска: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine($"Всего проверено файлов: {fileResults.Count}");
            report.AppendLine($"Файлов с найденными вхождениями: {fileResults.Count(f => f.Results.Count > 0)}");
            report.AppendLine();
            
            if (fileResults.Count > 0)
            {
                report.AppendLine("Результаты поиска:");
                report.AppendLine(new string('=', 80));
                
                foreach (var fileResult in fileResults)
                {
                    if (!string.IsNullOrEmpty(fileResult.Error))
                    {
                        report.AppendLine($"Файл: {fileResult.FilePath}");
                        report.AppendLine($"Ошибка: {fileResult.Error}");
                        report.AppendLine();
                        continue;
                    }
                    
                    if (fileResult.Results.Count > 0)
                    {
                        report.AppendLine($"Файл: {fileResult.FilePath}");
                        report.AppendLine($"Найдено вхождений: {fileResult.Results.Count}");
                        report.AppendLine(new string('-', 80));
                        
                        foreach (var result in fileResult.Results)
                        {
                            report.AppendLine($"  Строка {result.LineNumber}, позиция {result.Position}:");
                            report.AppendLine($"    {result.Context}");
                        }
                        
                        report.AppendLine();
                    }
                }
            }
            else
            {
                report.AppendLine("Слово не найдено ни в одном файле.");
            }
            
            // Создаем директорию для отчета, если она не существует
            string? directory = Path.GetDirectoryName(reportPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            File.WriteAllText(reportPath, report.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// Результат поиска в строке
        /// </summary>
        private class SearchResult
        {
            public int LineNumber { get; set; }
            public int Position { get; set; }
            public string Context { get; set; } = string.Empty;
        }

        /// <summary>
        /// Результат поиска в файле
        /// </summary>
        private class FileSearchResult
        {
            public string FilePath { get; set; } = string.Empty;
            public List<SearchResult> Results { get; set; } = new List<SearchResult>();
            public string? Error { get; set; }
        }
    }
}

