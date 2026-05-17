using System;

namespace Lab04
{
    class Planet
    {
        public string name;
        public string starsystem;
        public double diametrkm;
        public string distancefromsunmlnkm;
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

        }
    }
}