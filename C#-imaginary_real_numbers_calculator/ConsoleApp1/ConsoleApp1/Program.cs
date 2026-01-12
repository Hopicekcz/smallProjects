using System;
using System.Linq;

namespace ConsoleApp2
{
    public class ComplexNumber
    {
        public double Real;
        public double Imaginary;
        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public ComplexNumber Add(ComplexNumber other)
        {
            if (other != null)
            {
                return new ComplexNumber(this.Real + other.Real, this.Imaginary + other.Imaginary);
            } else {
                Console.WriteLine("Nesmí být prázdný.");
                return null;
            }
        }

        public ComplexNumber Subtract(ComplexNumber other)
        {
           if (other != null)
           {
                return new ComplexNumber(this.Real - other.Real, this.Imaginary - other.Imaginary);
           } else {
                Console.WriteLine("Nesmí být prázdný.");
                return null;
            }
        }

        public ComplexNumber Multiply(ComplexNumber other)
        {
            if (other != null)
            {
                return new ComplexNumber((this.Real * other.Real - this.Imaginary * other.Imaginary), (this.Real * other.Real + this.Imaginary * other.Imaginary));
            } else
            {
                Console.WriteLine("Nesmí být prázdný.");
                return null;
            }
        }

        public ComplexNumber Divide(ComplexNumber other)
        {
            if (other != null)
            {
                return new ComplexNumber(((this.Real * other.Real + this.Imaginary * other.Imaginary) / (other.Real * other.Real + other.Imaginary * other.Imaginary)), ((this.Imaginary * other.Real - this.Real * other.Imaginary) / (other.Real * other.Real + other.Imaginary * other.Imaginary)));
            } else
            {
                Console.WriteLine("Nesmí být prázdný.");
                return null;
            }
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Zadejte prvni komplexni cislo:");
            Console.Write("Realna cast prvniho cisla: ");
            double real1 = double.Parse(Console.ReadLine());
            Console.Write("Imaginarni cast prvniho cisla: ");
            double imaginary1 = double.Parse(Console.ReadLine());

            Console.WriteLine("\nZadejte druhe komplexni cislo:");
            Console.Write("Realna cast druheho cisla: ");
            double real2 = double.Parse(Console.ReadLine());
            Console.Write("Imaginarni cast druheho cisla: ");
            double imaginary2 = double.Parse(Console.ReadLine());

            ComplexNumber complex1 = new ComplexNumber(real1, imaginary1);
            ComplexNumber complex2 = new ComplexNumber(real2, imaginary2);

            ComplexNumber soucet = complex1.Add(complex2);
            ComplexNumber rozdil = complex1.Subtract(complex2);
            ComplexNumber soucin = complex1.Multiply(complex2);
            ComplexNumber podil = complex1.Divide(complex2);

            Console.WriteLine($"\nSoucet: {soucet.Real} + {soucet.Imaginary}i");
            Console.WriteLine($"Rozdil: {rozdil.Real} + {rozdil.Imaginary}i");
            Console.WriteLine($"Soucin: {soucin.Real} + {soucin.Imaginary}i");
            Console.WriteLine($"Podil: {podil.Real} + {podil.Imaginary}i");
            Console.ReadLine();
        }
    }
}
