using System;

namespace Lab04
{
    class Planet
    {
        public string name;
        public string starsystem;
        public double diametrkm;
        public double distancefromsunmln;
        public double masskg;
        public int numberofmoons;
        public bool hasrings;
        public bool hasatmosphere;

        public double GetSurfaceArea()
        {
            double radius = diametrkm / 2;
            return 4 * Math.PI * radius * radius;
        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть назву планети: ");
            string sName = Console.ReadLine();

            Console.Write("Введіть назву зоряної системи: ");
            string sStarSystem = Console.ReadLine();

            Console.Write("Введіть діаметр планети (км): ");
            string sDiameter = Console.ReadLine();

            Console.Write("Введіть відстань від Сонця (млн км): ");
            string sDistance = Console.ReadLine();

            Console.Write("Введіть масу планети (кг): ");
            string sMass = Console.ReadLine();

            Console.Write("Введіть кількість супутників: ");
            string sMoons = Console.ReadLine();

            Console.Write("Чи є у планети кільця? (y-так, n-ні): ");
            ConsoleKeyInfo keyRings = Console.ReadKey();
            Console.WriteLine();

            Console.Write("Чи є у планети атмосфера? (y-так, n-ні): ");
            ConsoleKeyInfo keyAtmosphere = Console.ReadKey();
            Console.WriteLine();

            Planet ourPlanet = new Planet();
            ourPlanet.name = sName;
            ourPlanet.starsystem = sStarSystem;
            ourPlanet.diametrkm = double.Parse(sDiameter);
            ourPlanet.distancefromsunmln = double.Parse(sDistance);
            ourPlanet.masskg = double.Parse(sMass);
            ourPlanet.numberofmoons = int.Parse(sMoons);
            ourPlanet.hasrings = keyRings.Key == ConsoleKey.Y;
            ourPlanet.hasatmosphere = keyAtmosphere.Key == ConsoleKey.Y;

            Console.WriteLine();
            Console.WriteLine("=== Дані про планету ===");
            Console.WriteLine("Назва: " + ourPlanet.name);
            Console.WriteLine("Зоряна система: " + ourPlanet.starsystem);
            Console.WriteLine("Діаметр: " + ourPlanet.diametrkm + " км");
            Console.WriteLine("Відстань від Сонця: " + ourPlanet.distancefromsunmln + " млн км");
            Console.WriteLine("Маса: " + ourPlanet.masskg + " кг");
            Console.WriteLine("Кількість супутників: " + ourPlanet.numberofmoons);
            Console.WriteLine("Є кільця: " + (ourPlanet.hasrings ? "так" : "ні"));
            Console.WriteLine("Є атмосфера: " + (ourPlanet.hasatmosphere ? "так" : "ні"));
            Console.WriteLine();
            Console.WriteLine("Площа поверхні: " + ourPlanet.GetSurfaceArea() + " кв. км");

            Console.ReadKey();
        }
    }
}