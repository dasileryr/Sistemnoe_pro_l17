using GeometryLibrary;

namespace GeometryTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование GeometryLibrary ===\n");

            // Тест площади квадрата
            Console.WriteLine("1. Площадь квадрата:");
            try
            {
                double squareArea = GeometryCalculator.CalculateSquareArea(5.0);
                Console.WriteLine($"   Квадрат со стороной 5: площадь = {squareArea}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   Ошибка: {ex.Message}");
            }

            // Тест площади прямоугольника
            Console.WriteLine("\n2. Площадь прямоугольника:");
            try
            {
                double rectArea = GeometryCalculator.CalculateRectangleArea(4.0, 6.0);
                Console.WriteLine($"   Прямоугольник 4x6: площадь = {rectArea}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   Ошибка: {ex.Message}");
            }

            // Тест площади треугольника
            Console.WriteLine("\n3. Площадь треугольника:");
            try
            {
                double triangleArea = GeometryCalculator.CalculateTriangleArea(8.0, 5.0);
                Console.WriteLine($"   Треугольник с основанием 8 и высотой 5: площадь = {triangleArea}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   Ошибка: {ex.Message}");
            }

            // Тест с некорректными данными
            Console.WriteLine("\n4. Тест с некорректными данными:");
            try
            {
                GeometryCalculator.CalculateSquareArea(-5.0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   Ожидаемая ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

