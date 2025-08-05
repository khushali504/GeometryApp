namespace Geometry.Shapes
{
    public interface IShape
    {
        double CalculateArea();
        double CalculatePerimeter();
    }

    public class Square : IShape
    {
        public double Side { get; }
        public Square(double side) => Side = side;
        public double CalculateArea() => Side * Side;
        public double CalculatePerimeter() => 4 * Side;
    }

    public class Rectangle : IShape
    {
        public double Width { get; }
        public double Height { get; }
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }
        public double CalculateArea() => Width * Height;
        public double CalculatePerimeter() => 2 * (Width + Height);
    }

    public class Triangle : IShape
    {
        public double A { get; }
        public double B { get; }
        public double C { get; }
        public Triangle(double a, double b, double c)
        {
            A = a; B = b; C = c;
        }
        public double CalculatePerimeter() => A + B + C;
        public double CalculateArea()
        {
            var s = CalculatePerimeter() / 2;
            return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
        }
    }
}
