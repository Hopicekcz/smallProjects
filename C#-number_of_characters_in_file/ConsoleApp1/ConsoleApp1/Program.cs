using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp1
{
    class Program
    {
       static Queue<char> ls = new Queue<char>();
       static int n = 0;
    
            static void Main(string[] args)
            {
            Console.WriteLine("Zadejte název souboru obsahující text");
            Console.WriteLine("Výchozí název souboru je: text.txt");
            string path = Console.ReadLine();
            
                    if (File.Exists(path))
                        {
                            StreamReader reader = new StreamReader(path);
                            using (StreamWriter writer = new StreamWriter(args[1], false))
                                {
                                     while (!reader.EndOfStream)
                                       {
                                         char l = (char)reader.Read();
                                         ls.Enqueue(l);
                                         n++;
                                         writer.WriteLine($"{ls.Dequeue()}");
                                       }
                                    writer.WriteLine($"Počet znaků je: {n}");
                                 }
                        }
                    if(!File.Exists(path)){
                    Console.WriteLine("Nelze nalézt soubor");
                    Console.ReadLine();
                    }
            }
    }
}