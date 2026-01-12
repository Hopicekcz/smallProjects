using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static LinkedList<string> words = new LinkedList<string>();
    static LinkedListNode<string> currentWord = null;
    //nevim co je linked list, tohle mam z internetu
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Zadejte prikaz:");
            string command = Console.ReadLine().Trim();

            string[] parts = command.Split(':');
            string action = parts[0].ToLower();

            switch (action)
            {
                case "pridat":
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Chybi slovo k pridani.");
                        break;
                    }
                    AddWord(parts[1].Trim());
                    break;
                case "zpet":
                    ShowPreviousWord();
                    break;
                case "vpred":
                    ShowNextWord();
                    break;
                default:
                    Console.WriteLine("Neznamy prikaz, mozne prikazy jsou: Pridat:Slovo, Zpet, Vpred");
                    break;
            }
        }
    }

    static void AddWord(string word)
    {
        words.AddLast(word);
        currentWord = words.Last;
        Console.WriteLine(word);
    }

    static void ShowPreviousWord()
    {
        if (currentWord == null || currentWord.Previous == null)
        {
            Console.WriteLine("Jste na zacatku seznamu.");
        }
        else
        {
            currentWord = currentWord.Previous;
            Console.WriteLine(currentWord.Value);
        }
    }

    static void ShowNextWord()
    {
        if (currentWord == null || currentWord.Next == null)
        {
            Console.WriteLine("Jste na konci seznamu.");
        }
        else
        {
            currentWord = currentWord.Next;
            Console.WriteLine(currentWord.Value);
        }
    }
}