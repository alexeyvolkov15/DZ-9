using System;

interface IFigure
{
    void MoveHorizontal(double distance);
    void MoveVertical(double distance);
    void ChangeColor(string color);
    bool IsVisible();
}

abstract class Figure : IFigure
{
    protected string color; // доступно дочерним классам 
    protected bool visible;

    public Figure(string color, bool visible)
    {
        this.color = color;
        this.visible = visible;
    }

    public abstract void MoveHorizontal(double distance);
    public abstract void MoveVertical(double distance);

    public virtual void ChangeColor(string color)
    {
        this.color = color;
    }

    public bool IsVisible()
    {
        return visible;
    }

    public void Show()
    {
        visible = true;
    }

    public void Hide()
    {
        visible = false;
    }

    public virtual void Display()
    {
        Console.WriteLine("Цвет: " + color);
        Console.WriteLine("Видимость: " + (visible ? "Видимая" : "Невидимая"));
    }
}

class Point : Figure
{
    protected double x;
    protected double y;

    public Point(double x, double y, string color, bool visible) : base(color, visible)
    {
        this.x = x;
        this.y = y;
    }

    public override void MoveHorizontal(double distance)
    {
        x += distance;
    }

    public override void MoveVertical(double distance)
    {
        y += distance;
    }

    public override void Display()
    {
        Console.WriteLine("Точка:");
        base.Display();
        Console.WriteLine("Координата X: " + x);
        Console.WriteLine("Координата Y: " + y);
    }
}

class Circle : Point
{
    private double radius;

    public Circle(double x, double y, double radius, string color, bool visible) : base(x, y, color, visible)
    {
        this.radius = radius;
    }

    public double GetArea()
    {
        return Math.PI * radius * radius;
    }

    public override void Display()
    {
        Console.WriteLine("Окружность:");
        base.Display();
        Console.WriteLine("Радиус: " + radius);
        Console.WriteLine("Площадь: " + Math.Round(GetArea(), 2));
    }
}

class Rectangle : Point
{
    private double width;
    private double height;

    public Rectangle(double x, double y, double width, double height, string color, bool visible): base(x, y, color, visible)
    {
        this.width = width;
        this.height = height;
    }

    public double GetArea()
    {
        return width * height;
    }

    public override void Display()
    {
        Console.WriteLine("Прямоугольник:");
        base.Display();
        Console.WriteLine("Ширина: " + width);
        Console.WriteLine("Высота: " + height);
        Console.WriteLine("Площадь: " + Math.Round(GetArea(), 2));
    }
}

class Program
{
    static void Main()
    {
        Point point = new Point(2, 3, "Красный", true);

        Circle circle = new Circle(5, 6, 4, "Синий", true);

        Rectangle rectangle = new Rectangle(1, 2, 5, 3, "Зелёный", false);

        Console.WriteLine("ТОЧКА");
        point.MoveHorizontal(3);
        point.MoveVertical(2);
        point.Display();

        Console.WriteLine("ОКРУЖНОСТЬ");
        circle.ChangeColor("Жёлтый");
        circle.MoveVertical(3);
        circle.Display();

        Console.WriteLine("ПРЯМОУГОЛЬНИК");
        rectangle.Show();
        rectangle.MoveHorizontal(4);
        rectangle.Display();

        Console.WriteLine("Проверка видимости:");
        Console.WriteLine("Точка видима: " + point.IsVisible());
        Console.WriteLine("Окружность видима: " + circle.IsVisible());
        Console.WriteLine("Прямоугольник видим: " + rectangle.IsVisible());
    }
}