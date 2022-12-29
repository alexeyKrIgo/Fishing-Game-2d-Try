using Fishing_Game_2d_Try.Canyas;
using Fishing_Game_2d_Try.Items;
using Fishing_Game_2d_Try.Memoria;
using Fishing_Game_2d_Try.Partidas;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

class Program
{
    static void Main()
    {
        ConsoleKeyInfo botonStart;
        do
        {
            Console.Clear();
            Console.WriteLine("Pulsa Enter para empezar");
            botonStart = Console.ReadKey(true);
        } while (botonStart.Key != ConsoleKey.Enter);
        StartMenu menu = new StartMenu();
        byte contador = 0;
        menu.MostrarPersonajes(contador);
    }
    public static void TextWriter(int oro, string nombreCanya, string nickname)
    {
        for (byte i = 0; i < 10; i++)
        {
            if (i < 9)
                Console.WriteLine("");
            else
                Console.WriteLine(nickname + ": " + nombreCanya + "{0,20}: {1}", "Oro", oro);
        }
    }
    public static void TextWriterInventario(int oro, string nickname)
    {
        for (byte i = 0; i < 10; i++)
        {
            if (i < 9)
                Console.WriteLine("");
            else
                Console.WriteLine(nickname + ": " + "{0,20}: {1}", "Oro", oro);
        }
    }
    public static void TextWriterVender(int oro, string nickname)
    {
        for (byte i = 0; i < 10; i++)
        {
            if (i < 9)
                Console.WriteLine("");
            else
                Console.WriteLine(nickname + ": " + oro + " oro");
        }
    }
}
