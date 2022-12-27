using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fishing_Game_2d_Try.Canyas;
using Fishing_Game_2d_Try.Items;

namespace Fishing_Game_2d_Try.Memoria
{
    internal class Inventario
    {
        private int id;
        private List<CanyaPescar> canyasPescar = new List<CanyaPescar>();
        private List<Ingrediente> ingredientes = new List<Ingrediente>();
        private int oro;
        private List<Loot> loot = new List<Loot>();
        private List<CajaTesoro> cajas = new List<CajaTesoro>();

        public int ID { get { return id; } set { id = value; } }
        public List<CanyaPescar> CanyasPescar { get { return canyasPescar; } set { canyasPescar = value; } }
        public List<Ingrediente> Ingredientes { get { return ingredientes;} set { ingredientes = value; } }
        public int Oro { get { return oro; } set { oro = value; } }
        public List<Loot> Loot { get { return loot; } set { loot = value; } }
        public List<CajaTesoro> Cajas { get { return cajas; } set { cajas = value; } }

        public void MostrarMenu(string nickname)
        {
            string[] opciones = { "Mostrar Cañas", "Ver Ingredientes", "Tu Loot" , "Tus Cajas"};
            ConsoleKeyInfo boton;
            byte contador = 0;
            do
            {
                Console.Clear();
                for (byte i = 0; i < opciones.Length; i++)
                {
                    if (i == contador)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(opciones[i]);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else Console.WriteLine(opciones[i]);
                }
                if(canyasPescar.Exists(x => x.Equipado == true)) //Interfaz TextWriter basica, si no, una distinta donde no salga la caña equipada
                {
                    CanyaPescar canya = canyasPescar.Find(x => x.Equipado == true);
                    Program.TextWriter(oro, canya.Nombre, nickname);
                }
                else
                {
                    Program.TextWriterInventario(oro, nickname);
                }
                boton = Console.ReadKey(true);
                if (boton.Key == ConsoleKey.DownArrow && contador != opciones.Length - 1)
                    contador++;
                if (boton.Key == ConsoleKey.UpArrow && contador != 0)
                    contador--;
            } while (boton.Key != ConsoleKey.Enter && boton.Key != ConsoleKey.Escape);
            if (boton.Key == ConsoleKey.Enter)
                switch (contador)
                {
                    case 0: byte contadorCanyas = 0; MostrarCanyas(contadorCanyas, nickname); break;
                    case 2: MostrarLoot(nickname); break;
                    case 3: MostrarCajas(nickname); break;
                }
        }
        private void MostrarCanyas(byte contador, string nickname)
        {
            Console.Clear();
            for (byte i = 0; i < CanyasPescar.Count; i++)
            {
                if (i == contador)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    if (CanyasPescar[i].Equipado)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Equipado");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("{0, 19}", CanyasPescar[i].Nombre);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.Write("Equipar");
                        Console.WriteLine("{0, 20}", CanyasPescar[i].Nombre);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                        
                }
                else
                {
                    if (CanyasPescar[i].Equipado)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Equipado");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("{0, 19}", CanyasPescar[i].Nombre);
                    }
                    else
                    {
                        Console.Write("Equipar");
                        Console.WriteLine("{0, 20}", CanyasPescar[i].Nombre);
                    }
                }
            }
            ElegirCanya(contador, nickname);
        }
        private void ElegirCanya(byte contador, string nickname)
        {
            ConsoleKeyInfo boton;
            do 
            { 
                boton = Console.ReadKey(true);
                if (boton.Key == ConsoleKey.DownArrow && contador != CanyasPescar.Count - 1)
                {
                    contador++;
                    MostrarCanyas(contador, nickname);
                }
                if (boton.Key == ConsoleKey.UpArrow && contador != 0)
                {
                    contador--;
                    MostrarCanyas(contador, nickname);
                }
            } while (boton.Key != ConsoleKey.Enter && boton.Key != ConsoleKey.Escape);
            switch (boton.Key)
            {
                case ConsoleKey.Escape: MostrarMenu(nickname); break;
                case ConsoleKey.Enter:
                    int indiceCanya;
                    if (CanyasPescar[contador].Equipado == false)
                    {
                        if (CanyasPescar.Exists(x => x.Equipado == true))
                        {
                            indiceCanya = CanyasPescar.FindIndex(x => x.Equipado == true);
                            CanyasPescar[indiceCanya].Equipado = false;
                            CanyasPescar[contador].Equipado = true;
                            MostrarCanyas(contador, nickname);
                        }
                        else
                        {
                            CanyasPescar[contador].Equipado = true;
                            MostrarCanyas(contador, nickname);
                        }
                    }
                    else MostrarCanyas(contador, nickname);
                    break;
            }
        }
        private void MostrarLoot(string nickname)
        {
            ConsoleKeyInfo boton;
            Console.Clear();
            for(int i = 0; i < loot.Count; i++)
            {
                Console.Write("Cantidad: " + loot[i].Cantidad);
                Console.WriteLine("{0, 20}", loot[i].Nombre);
            }
            do
            {
                boton = Console.ReadKey(true);
            } while (boton.Key != ConsoleKey.Escape);
            MostrarMenu(nickname);
        }
        private void MostrarCajas(string nickname)
        {
            ConsoleKeyInfo boton;
            Console.Clear();
            for (int i = 0; i < cajas.Count; i++)
            {
                Console.Write("Cantidad: " + cajas[i].Cantidad);
                Console.WriteLine("{0, 20}", cajas[i].Nombre);
            }
            do
            {
                boton = Console.ReadKey(true);
            } while (boton.Key != ConsoleKey.Escape);
            MostrarMenu(nickname);
        }
    }
}
