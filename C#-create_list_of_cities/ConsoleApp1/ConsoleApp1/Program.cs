using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    class Funkce
    {
        private Dictionary<string, int> mesta = new Dictionary<string, int>();
        private string _posledniJmeno;
        private int _posledniObyvatele;


        public void Pridej(string jmeno, int obyvatele)
        {
            _posledniJmeno = jmeno;
            _posledniObyvatele = obyvatele;
            mesta[jmeno] = obyvatele;
            Console.WriteLine($"Bylo pridano{jmeno} s poctem obyvatel {obyvatele}");
        }

        public void Obyvatele(string jmeno)
        {
            if (mesta.ContainsKey(jmeno))
            {
                Console.WriteLine($"Mesto{jmeno} ma pocet obyvatel{mesta[jmeno]}");
            }
            else
            {
                Console.WriteLine("Mesto nenalezeno");
            }
        }

        public void Posledni()
        {
            if (mesta.Count>0)
            {
                Console.WriteLine($"Naposledy pridane mesto {_posledniJmeno} ma pocet obyvatel: {_posledniObyvatele}");
            }
            else
            {
                Console.WriteLine("Zadne mesto nebylo pridano");
            }
        }

        public void Mesta()
        {
            if (mesta.Count>0)
            {
                Console.WriteLine("Seznam vsech mest");
                foreach (var mesto in mesta)
                {
                    Console.WriteLine($"{mesto.Key}: {mesto.Value}");
                }
            }
            else
            {
                Console.WriteLine("Zadne mesto nebylo pridano");
            }
        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            var app = new Funkce();

            while (true)
            {
                Console.WriteLine("Zadejte prikaz");
                Console.WriteLine("Povolene prikazy: Pridej:jmenoMesta, obyvatele; Obyvatele:jmenoMesta; Posledni; Mesta");
                var input = Console.ReadLine().Split();
                var command = input[0];

                switch (command)
                {
                    case "Pridej":
                        if (input.Length == 3)
                        {
                            var jmenoMesta = input[1];
                            if (int.TryParse(input[2], out int obyvatele))
                            {
                                app.Pridej(jmenoMesta, obyvatele);
                            }
                            else
                            {
                                Console.WriteLine("Chybny format poctu obyvatel");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Chybny format prikazu");
                        }
                        break;

                    case "Obyvatele":
                        if (input.Length == 2)
                        {
                            var cityName = input[1];
                            app.Obyvatele(cityName);
                        }
                        else
                        {
                            Console.WriteLine("Chybny format prikazu.");
                        }
                        break;

                    case "Posledni":
                        app.Posledni();
                        break;

                    case "Mesta":
                        app.Mesta();
                        break;

                    default:
                        Console.WriteLine("Neznamy prikaz.");
                        break;
                }
            }
        }
    }
}