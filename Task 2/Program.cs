class Circle
{
    // Declare a constant variable
    public const double PI = 3.14;

    // Method to calculate area
    public static double GetArea(double radius)
    {
        return PI * radius * radius;
    }

    // Method to calculate perimeter
    public static double GetPerimeter(double radius)
    {
        return 2 * PI * radius;
    }
    class Program
    {
        static void Main()
        { 
            Circle c = new Circle();
            double radius = 7;

            Console.WriteLine($"Area of Circle: {Circle.GetArea(radius)}");
            Console.WriteLine($"Perimeter of Circle: {Circle.GetPerimeter(radius)}");
        }
    }
}