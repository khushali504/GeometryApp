using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.FeatureManagement;
using Geometry.Shapes;

namespace Geometry.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // 1. In-memory feature flags
            var featureFlags = new Dictionary<string, string>
            {
                ["FeatureManagement:Square"]    = "true",
                ["FeatureManagement:Rectangle"] = "false",
                ["FeatureManagement:Triangle"]  = "true"
            };
            IConfiguration config = new ConfigurationBuilder()
                .AddInMemoryCollection(featureFlags)
                .Build();

            // 2. Service collection & FeatureManagement
            var services = new ServiceCollection();
            services.AddSingleton(config);
            services.AddFeatureManagement();
            var provider = services.BuildServiceProvider();
            var features = provider.GetRequiredService<IFeatureManager>();

            // 3. Main loop
            Console.WriteLine("=== Geometry App ===");
            if (await features.IsEnabledAsync("Square"))
                Console.WriteLine("1) Square");
            if (await features.IsEnabledAsync("Rectangle"))
                Console.WriteLine("2) Rectangle");
            if (await features.IsEnabledAsync("Triangle"))
                Console.WriteLine("3) Triangle");
            Console.Write("Choose shape: ");
            var choice = Console.ReadLine();

            IShape shape = choice switch
            {
                "1" when await features.IsEnabledAsync("Square") =>
                    CreateSquare(),
                "2" when await features.IsEnabledAsync("Rectangle") =>
                    CreateRectangle(),
                "3" when await features.IsEnabledAsync("Triangle") =>
                    CreateTriangle(),
                _ => null
            };

            if (shape == null)
            {
                Console.WriteLine("Invalid choice or feature disabled.");
                return;
            }

            Console.WriteLine($"Area: {shape.CalculateArea():F2}");
            Console.WriteLine($"Perimeter: {shape.CalculatePerimeter():F2}");
        }

        static Square CreateSquare()
        {
            Console.Write("Enter side length: ");
            var s = double.Parse(Console.ReadLine()!);
            return new Square(s);
        }

        static Rectangle CreateRectangle()
        {
            Console.Write("Enter width: ");
            var w = double.Parse(Console.ReadLine()!);
            Console.Write("Enter height: ");
            var h = double.Parse(Console.ReadLine()!);
            return new Rectangle(w, h);
        }

        static Triangle CreateTriangle()
        {
            Console.Write("Side A: ");
            var a = double.Parse(Console.ReadLine()!);
            Console.Write("Side B: ");
            var b = double.Parse(Console.ReadLine()!);
            Console.Write("Side C: ");
            var c = double.Parse(Console.ReadLine()!);
            return new Triangle(a, b, c);
        }
    }
}
