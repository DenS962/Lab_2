using System;

class Point
{
    private double x;
    private double y;
    private string name;

    public double X => x;
    public double Y => y;
    public string Name => name;

    public Point(double x, double y, string name)
    {
        this.x = x;
        this.y = y;
        this.name = name;
    }
}

class Figure
{
    private Point[] points;

    public Figure(Point[] points)
    {
        this.points = points;
    }

    public double GetSideLength(Point A, Point B)
    {
        return Math.Sqrt(Math.Pow(B.X - A.X, 2) + Math.Pow(B.Y - A.Y, 2));
    }

    public double CalculatePerimeter()
    {
        double perimeter = 0;
        for (int i = 0; i < points.Length - 1; i++)
            perimeter += GetSideLength(points[i], points[i + 1]);

        // Додаємо останню сторону
        perimeter += GetSideLength(points[points.Length - 1], points[0]);
        return perimeter;
    }

    public string GetFigureName()
    {
        switch (points.Length)
        {
            case 3:
                return "Трикутник";
            case 4:
                return "Чотирикутник";
            case 5:
                return "П’ятикутник";
            default:
                return "Фігура";
        }

    }
}

class Task_2
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть кількість точок (3–5): ");
        int n = Convert.ToInt32(Console.ReadLine());

        while (n < 3 || n > 5)
        {
            Console.Write("Кількість точок повинна бути від 3 до 5. Введіть ще раз: ");
            n = Convert.ToInt32(Console.ReadLine());
        }

        Point[] points = new Point[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nТочка {i + 1}:");
            Console.Write("Назва точки (наприклад, A): ");
            string name = Console.ReadLine();

            Console.Write("X = ");
            double x = Convert.ToDouble(Console.ReadLine());

            Console.Write("Y = ");
            double y = Convert.ToDouble(Console.ReadLine());

            points[i] = new Point(x, y, name);
        }

        Figure figure = new Figure(points);

        Console.WriteLine($"\nНазва фігури: {figure.GetFigureName()}");
        Console.WriteLine($"Периметр: {figure.CalculatePerimeter():F2}");
    }
}
