# DLL-модули для системного программирования

Этот проект содержит 4 DLL-модуля и соответствующие тестовые проекты для проверки их работы.

## Структура проекта

### DLL-модули:

1. **GeometryLibrary** - библиотека для подсчета площадей геометрических фигур
   - `CalculateSquareArea(double side)` - площадь квадрата
   - `CalculateRectangleArea(double width, double height)` - площадь прямоугольника
   - `CalculateTriangleArea(double @base, double height)` - площадь треугольника

2. **TextLibrary** - библиотека для работы с текстом
   - `IsPalindrome(string text)` - проверка на палиндром
   - `CountSentences(string text)` - подсчет количества предложений
   - `ReverseString(string text)` - переворот строки

3. **ContactValidationLibrary** - библиотека для проверки контактных данных
   - `ValidateFullName(string fullName)` - проверка ФИО (только буквы)
   - `ValidateAge(string age)` - проверка возраста (только цифры)
   - `ValidatePhone(string phone)` - проверка телефона (формат: +7(XXX)XXX-XX-XX или 8(XXX)XXX-XX-XX)
   - `ValidateEmail(string email)` - проверка email

4. **FileSystemLibrary** - библиотека для работы с файловой системой
   - `CopyFile(string sourcePath, string destinationPath, bool overwrite)` - копирование файла
   - `CopyDirectory(string sourceDir, string destinationDir, bool overwrite)` - копирование директории
   - `DeleteFile(string filePath)` - удаление файла по имени
   - `DeleteFiles(string[] filePaths)` - удаление файлов по набору имен
   - `DeleteFilesByMask(string directory, string searchPattern, SearchOption searchOption)` - удаление файлов по маске
   - `MoveFile(string sourcePath, string destinationPath)` - перенос файла
   - `SearchWordInFile(string filePath, string searchWord, string reportPath, bool caseSensitive)` - поиск слова в файле с созданием отчета
   - `SearchWordInDirectory(string directoryPath, string searchWord, string reportPath, string searchPattern, bool caseSensitive)` - поиск слова в папке с созданием отчета

### Тестовые проекты:

- **GeometryTest** - тестирование GeometryLibrary
- **TextTest** - тестирование TextLibrary
- **ContactValidationTest** - тестирование ContactValidationLibrary
- **FileSystemTest** - тестирование FileSystemLibrary

## Требования

- .NET 6.0 SDK или выше
- Visual Studio 2022 или Visual Studio Code (опционально)

## Сборка проектов

### Через командную строку:

1. Сборка всех проектов:
```bash
dotnet build DLLProjects.sln
```

2. Сборка конкретного DLL-модуля:
```bash
cd GeometryLibrary
dotnet build
```

3. Сборка тестового проекта:
```bash
cd GeometryTest
dotnet build
```

### Через Visual Studio:

1. Откройте файл `DLLProjects.sln`
2. Выберите конфигурацию (Debug или Release)
3. Нажмите Build → Build Solution (или Ctrl+Shift+B)

## Запуск тестовых проектов

### Через командную строку:

```bash
# Тест GeometryLibrary
cd GeometryTest
dotnet run

# Тест TextLibrary
cd TextTest
dotnet run

# Тест ContactValidationLibrary
cd ContactValidationTest
dotnet run

# Тест FileSystemLibrary
cd FileSystemTest
dotnet run
```

### Через Visual Studio:

1. Откройте solution файл
2. Выберите нужный тестовый проект как стартовый
3. Нажмите F5 или Debug → Start Debugging

## Использование DLL в других проектах

### Добавление ссылки на DLL через .csproj:

```xml
<ItemGroup>
  <ProjectReference Include="..\GeometryLibrary\GeometryLibrary.csproj" />
</ItemGroup>
```

### Использование в коде:

```csharp
using GeometryLibrary;

// Пример использования
double area = GeometryCalculator.CalculateSquareArea(5.0);
```

## Примеры использования

### GeometryLibrary:
```csharp
using GeometryLibrary;

double squareArea = GeometryCalculator.CalculateSquareArea(5.0);
double rectArea = GeometryCalculator.CalculateRectangleArea(4.0, 6.0);
double triangleArea = GeometryCalculator.CalculateTriangleArea(8.0, 5.0);
```

### TextLibrary:
```csharp
using TextLibrary;

bool isPal = TextProcessor.IsPalindrome("А роза упала на лапу Азора");
int sentences = TextProcessor.CountSentences("Первое. Второе! Третье?");
string reversed = TextProcessor.ReverseString("Hello");
```

### ContactValidationLibrary:
```csharp
using ContactValidationLibrary;

bool validName = ContactValidator.ValidateFullName("Иванов Иван Иванович");
bool validAge = ContactValidator.ValidateAge("25");
bool validPhone = ContactValidator.ValidatePhone("+7(123)456-78-90");
bool validEmail = ContactValidator.ValidateEmail("test@example.com");
```

### FileSystemLibrary:
```csharp
using FileSystemLibrary;

// Копирование файла
FileSystemHelper.CopyFile("source.txt", "dest.txt");

// Поиск слова в файле
FileSystemHelper.SearchWordInFile("file.txt", "слово", "report.txt");

// Поиск слова в папке
FileSystemHelper.SearchWordInDirectory("C:\\Folder", "слово", "report.txt", "*.txt");
```

## Примечания

- Все методы в библиотеках являются статическими
- Методы работы с файловой системой создают необходимые директории автоматически
- Методы поиска создают отчеты в формате UTF-8
- При работе с файлами учитываются исключения (FileNotFoundException, DirectoryNotFoundException и т.д.)

