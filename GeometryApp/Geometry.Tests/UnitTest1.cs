using Microsoft.VisualStudio.TestTools.UnitTesting;
using Geometry.Shapes;

namespace Geometry.Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Square_Area_And_Perimeter()
        {
            // Arrange
            var square = new Square(5);

            // Act
            var area = square.CalculateArea();
            var perimeter = square.CalculatePerimeter();

            // Assert
            Assert.AreEqual(25, area, "Square area should be side² (5²=25)");
            Assert.AreEqual(20, perimeter, "Square perimeter should be 4×side (4×5=20)");
        }

        [TestMethod]
        public void Rectangle_Area_And_Perimeter()
        {
            // Arrange
            var rectangle = new Rectangle(3, 4);

            // Act
            var area = rectangle.CalculateArea();
            var perimeter = rectangle.CalculatePerimeter();

            // Assert
            Assert.AreEqual(12, area, "Rectangle area should be width×height (3×4=12)");
            Assert.AreEqual(14, perimeter, "Rectangle perimeter should be 2×(width+height) (2×(3+4)=14)");
        }

        [TestMethod]
        public void Triangle_Area_And_Perimeter()
        {
            // Arrange
            var triangle = new Triangle(3, 4, 5);

            // Act
            var area = triangle.CalculateArea();
            var perimeter = triangle.CalculatePerimeter();

            // Assert
            // Heron's formula for a 3-4-5 triangle yields an area of 6
            Assert.AreEqual(6, area, 0.001, "Triangle area should be 6 for sides 3,4,5");
            Assert.AreEqual(12, perimeter, "Triangle perimeter should be sum of sides (3+4+5=12)");
        }
    }
}
