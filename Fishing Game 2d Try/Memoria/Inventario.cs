using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fishing_Game_2d_Try.Canyas;
using Fishing_Game_2d_Try.Items;
using System.IO;
using System.Text.Json;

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
                switch (contador) //Opcion del menú que se ha escogido
                {
                    case 0: byte contadorCanyas = 0; MostrarCanyas(contadorCanyas); MostrarMenu(nickname); break;
                    case 2: MostrarLoot(); MostrarMenu(nickname); break;
                    case 3: byte contadorCajas = 0;  MostrarCajas(contadorCajas); MostrarMenu(nickname); break;
                }
        }
        private void MostrarCanyas(byte contador)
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
            ElegirCanya(contador);
        }
        private void ElegirCanya(byte contador)
        {
            ConsoleKeyInfo boton;
            do 
            { 
                boton = Console.ReadKey(true);
                if (boton.Key == ConsoleKey.DownArrow && contador != CanyasPescar.Count - 1)
                {
                    contador++;
                    MostrarCanyas(contador);
                }
                if (boton.Key == ConsoleKey.UpArrow && contador != 0)
                {
                    contador--;
                    MostrarCanyas(contador);
                }
            } while (boton.Key != ConsoleKey.Enter && boton.Key != ConsoleKey.Escape);
            switch (boton.Key)
            {
                case ConsoleKey.Escape: break;
                case ConsoleKey.Enter:
                    int indiceCanya;
                    if (CanyasPescar[contador].Equipado == false)
                    {
                        if (CanyasPescar.Exists(x => x.Equipado == true))
                        {
                            indiceCanya = CanyasPescar.FindIndex(x => x.Equipado == true);
                            CanyasPescar[indiceCanya].Equipado = false;
                            CanyasPescar[contador].Equipado = true;
                            MostrarCanyas(contador);
                        }
                        else
                        {
                            CanyasPescar[contador].Equipado = true;
                            MostrarCanyas(contador);
                        }
                    }
                    else MostrarCanyas(contador);
                    break;
            }
        }
        private void MostrarLoot()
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
        }
        private void MostrarCajas(byte contador)
        {
            ConsoleKeyInfo boton;
            do
            {
                Console.Clear();
                for (int i = 0; i < cajas.Count; i++)
                {
                    if(i == contador) 
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("Cantidad: " + cajas[i].Cantidad);
                        Console.WriteLine("{0, 20}", cajas[i].Nombre);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.Write("Cantidad: " + cajas[i].Cantidad);
                        Console.WriteLine("{0, 20}", cajas[i].Nombre);
                    }
                }
                boton = Console.ReadKey(true);
                if (boton.Key == ConsoleKey.UpArrow && contador != 0)
                    contador--;
                if (boton.Key == ConsoleKey.DownArrow && contador != cajas.Count - 1)
                    contador++;
            }while(boton.Key != ConsoleKey.Escape && boton.Key != ConsoleKey.Enter);
            if (boton.Key == ConsoleKey.Enter && cajas.Count != 0)
                AbrirCaja(contador);
        }
        private void AbrirCaja(byte contador)
        {
            ConsoleKeyInfo boton;
            string path = @"..\..\..\Items\loot.json";
            string jsonLoot = File.ReadAllText(path);
            List<Loot> lootBiblioteca = JsonSerializer.Deserialize<List<Loot>>(jsonLoot);
            Random random= new Random();
            int suerte = random.Next(cajas[contador].PrimerIndice, cajas[contador].UltimoIndice - 1);
            Loot itemLoot = lootBiblioteca.Find(x => x.PrimerIndice <= suerte && x.UltimoIndice >= suerte);

            Console.Clear();
            if (loot.Count == 0) //En caso de que el inventario (loot) esté vacio
            {
                loot.Add(new Loot());
                loot[0] = itemLoot;
                loot[0].Cantidad++;
                int oroGanado = random.Next(cajas[contador].OroPrimerIndice, cajas[contador].OroUltimoIndice + 1);
                oro = oro + oroGanado;
                if (cajas[contador].Cantidad == 1) //Borrar las cajas de la interfaz en caso de que el pescador se quede sin las cajas de ese tipo
                {
                    cajas.RemoveAt(contador);
                    if (contador > 0) //Para que el contador no supere el .Count de la lista
                        contador--;
                }
                else
                    cajas[contador].Cantidad--;
                Console.WriteLine("Te ha tocado:" + itemLoot.Nombre + " + " + oroGanado + " de oro");
                Console.WriteLine("");
                Console.WriteLine("Pulsa Enter para continuar");
                do
                {
                    boton = Console.ReadKey(true);
                } while (boton.Key != ConsoleKey.Enter);
            }
            else //Para el inventario (loot) no vacío
            {
                if(loot.Exists(x => x.Nombre == itemLoot.Nombre))
                {
                    int indiceItem = loot.FindIndex(x => x.Nombre == itemLoot.Nombre);
                    loot[indiceItem].Cantidad++;
                    int oroGanado = random.Next(cajas[contador].OroPrimerIndice, cajas[contador].OroUltimoIndice + 1);
                    oro = oro + oroGanado;
                    if (cajas[contador].Cantidad == 1) //Borrar las cajas de la interfaz en caso de que el pescador se quede sin las cajas de ese tipo
                    {
                        cajas.RemoveAt(contador);
                        if (contador > 0)
                            contador--;
                    }
                    else
                        cajas[contador].Cantidad--;
                    Console.WriteLine("Te ha tocado:" + loot[indiceItem].Nombre + " + " + oroGanado + " de oro");
                    Console.WriteLine("");
                    Console.WriteLine("Pulsa Enter para continuar");
                    do
                    {
                        boton = Console.ReadKey(true);
                    } while (boton.Key != ConsoleKey.Enter);
                }
                else //Si el inventario (loot) no está vacío, pero no contiene ese item
                {
                    loot.Add(new Loot());
                    loot[loot.Count - 1] = itemLoot;
                    loot[loot.Count - 1].Cantidad++;
                    int oroGanado = random.Next(cajas[contador].OroPrimerIndice, cajas[contador].OroUltimoIndice + 1);
                    oro = oro + oroGanado;
                    if (cajas[contador].Cantidad == 1)
                    {
                        cajas.RemoveAt(contador);
                        if (contador > 0)
                            contador--;
                    }
                    else
                        cajas[contador].Cantidad--;
                    Console.WriteLine("Te ha tocado:" + loot[loot.Count - 1].Nombre + " + " + oroGanado + " de oro");
                    Console.WriteLine("");
                    Console.WriteLine("Pulsa Enter para continuar");
                    do
                    {
                        boton = Console.ReadKey(true);
                    } while (boton.Key != ConsoleKey.Enter);
                }
            }
            MostrarCajas(contador);
        }
    }
}
