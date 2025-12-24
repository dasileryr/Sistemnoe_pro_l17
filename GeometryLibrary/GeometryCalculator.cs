namespace GeometryLibrary
{
    /// <summary>
    /// Класс для подсчета площадей геометрических фигур
    /// </summary>
    public static class GeometryCalculator
    {
        /// <summary>
        /// Вычисляет площадь квадрата
        /// </summary>
        /// <param name="side">Длина стороны квадрата</param>
        /// <returns>Площадь квадрата</returns>
        public static double CalculateSquareArea(double side)
        {
            if (side <= 0)
                throw new ArgumentException("Сторона квадрата должна быть положительным числом");
            
            return side * side;
        }

        /// <summary>
        /// Вычисляет площадь прямоугольника
        /// </summary>
        /// <param name="width">Ширина прямоугольника</param>
        /// <param name="height">Высота прямоугольника</param>
        /// <returns>Площадь прямоугольника</returns>
        public static double CalculateRectangleArea(double width, double height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Ширина и высота должны быть положительными числами");
            
            return width * height;
        }

        /// <summary>
        /// Вычисляет площадь треугольника
        /// </summary>
        /// <param name="base">Основание треугольника</param>
        /// <param name="height">Высота треугольника</param>
        /// <returns>Площадь треугольника</returns>
        public static double CalculateTriangleArea(double @base, double height)
        {
            if (@base <= 0 || height <= 0)
                throw new ArgumentException("Основание и высота должны быть положительными числами");
            
            return (@base * height) / 2.0;
        }
    }
}

