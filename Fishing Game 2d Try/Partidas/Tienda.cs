using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Fishing_Game_2d_Try.Canyas;
using Fishing_Game_2d_Try.Items;
using Fishing_Game_2d_Try.Memoria;
using System.Reflection.Emit;
using System.Globalization;

namespace Fishing_Game_2d_Try.Partidas
{
    internal class Tienda
    {
        private List<CanyaPescar> canyas = new List<CanyaPescar>();
        private List<Ingrediente> ingredientes= new List<Ingrediente>();
        private string pathCanyas = @"..\..\..\Canyas\canyas.json";
        private string pathIngredientes = @"..\..\..\Items\igredientes.json";

        public void MostrarMenu(Pescador pescador)
        {
            byte contador = 0;
            ConsoleKeyInfo boton;
            string[] opciones = { "Ver Cañas", "Ver Ingredientes", "Vender" };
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
                    else
                    {
                        Console.WriteLine(opciones[i]);
                    }
                }
                boton = Console.ReadKey(true);
                if (boton.Key == ConsoleKey.DownArrow && contador != opciones.Length - 1)
                    contador++;
                if (boton.Key == ConsoleKey.UpArrow && contador != 0)
                    contador--;
            } while (boton.Key != ConsoleKey.Enter && boton.Key != ConsoleKey.Escape);
            if(boton.Key == ConsoleKey.Enter)
                switch (contador)
                {
                    case 0: VerCanyas(pescador); MostrarMenu(pescador); break;
                    case 2:
                        if(pescador.Inventario.Loot.Count != 0)
                        {
                            int contadorVender = 0;
                            int contadorPaginas = 0;
                            Vender(pescador, contadorVender, contadorPaginas);
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("El inventario está vacío");
                            do
                            {
                                boton = Console.ReadKey(true);
                            } while (boton.Key != ConsoleKey.Escape);
                        }
                        MostrarMenu(pescador); 
                        break;
                }
        }
        private void VerCanyas(Pescador pescador)
        {

        }
        private void Vender(Pescador pescador, int contador, int contadorPaginas) //El contador se refiere al item de la lista Loot del inventario
        {
            ConsoleKeyInfo boton;
            int paginas;
                if(pescador.Inventario.Loot.Count % 7 == 0)
                    paginas = pescador.Inventario.Loot.Count / 7; //El 7 es porque el juego va a listar 7 items por página
                else
                    paginas = pescador.Inventario.Loot.Count / 7 + 1; //Si el número no es divisible por 7
            Loot[,] items = new Loot[paginas, 7]; //Para listar páginas de items
            int contadorItems = 0; //Para rellenar el array Loot con los items correspondientes
            for(int i = 0; i < paginas; i++)
            {
                for (int j = 0; j < items.GetLength(1); j++)
                {
                    items[i, j] = new Loot();
                    items[i, j] = pescador.Inventario.Loot[contadorItems];
                    contadorItems++;
                    if (contadorItems == pescador.Inventario.Loot.Count)
                        j = items.GetLength(1);
                }
                if (contadorItems == pescador.Inventario.Loot.Count)
                    i = paginas +1;
            }
            if (contadorPaginas == items.GetLength(0)) //En caso de que se borren todos los items de una página y haya que retroceder
                contadorPaginas--;
            do //Loop para seleccionar el tipo de item a vender
            {

                Console.Clear();
                for (int i = 0; i < items.GetLength(1); i++)
                {
                    if (items[contadorPaginas, i] == null)
                        break;
                    if (i == contador)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("Cantidad: " + items[contadorPaginas, i].Cantidad);
                        Console.WriteLine("{0, 20}", items[contadorPaginas, i].Nombre);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.Write("Cantidad: " + items[contadorPaginas, i].Cantidad);
                        Console.WriteLine("{0, 20}", items[contadorPaginas, i].Nombre);
                    }
                }
                Console.WriteLine("");
                Console.WriteLine("página " + (contadorPaginas + 1) + "/" + items.GetLength(0));
                Program.TextWriterVender(pescador.Inventario.Oro, pescador.Nickname);
                boton = Console.ReadKey(true);
                if (boton.Key == ConsoleKey.RightArrow && contadorPaginas != items.GetLength(0) - 1)
                {
                    contadorPaginas++;
                    contador = 0;
                }
                if (boton.Key == ConsoleKey.LeftArrow && contadorPaginas != 0)
                {
                    contadorPaginas--;
                    contador = 0;
                }
                if (boton.Key == ConsoleKey.DownArrow && contador != items.GetLength(1) -1)
                    contador++;
                if (boton.Key == ConsoleKey.UpArrow && contador != 0)
                    contador--;
            } while (boton.Key != ConsoleKey.Enter && boton.Key != ConsoleKey.Escape);
            if(boton.Key == ConsoleKey.Enter && pescador.Inventario.Loot.Count != 0) //En caso de que el jugador decida vender un item
            {
                int contadorCantidad = pescador.Inventario.Loot[items.GetLength(1) *(contadorPaginas) + contador].Cantidad;
                do
                {
                    Console.Clear();
                    Console.Write("Cantidad a vender: " + contadorCantidad);
                    Console.WriteLine("{0, 20}", pescador.Inventario.Loot[items.GetLength(1)*(contadorPaginas) + contador].Nombre);
                    Program.TextWriterVender(pescador.Inventario.Oro, pescador.Nickname);
                    boton = Console.ReadKey(true);
                    if (boton.Key == ConsoleKey.DownArrow && contadorCantidad != 1)
                        contadorCantidad--;
                    if (boton.Key == ConsoleKey.UpArrow && contadorCantidad != pescador.Inventario.Loot[items.GetLength(1) * (contadorPaginas) + contador].Cantidad)
                        contadorCantidad++;
                }while(boton.Key != ConsoleKey.Escape && boton.Key != ConsoleKey.Enter);
                if (boton.Key == ConsoleKey.Escape)
                    Vender(pescador, contador, contadorPaginas);
                if(boton.Key == ConsoleKey.Enter && pescador.Inventario.Loot.Count != 0)
                {
                    pescador.Inventario.Loot[items.GetLength(1) * (contadorPaginas) + contador].Cantidad -= contadorCantidad;
                    int oroTotal = contadorCantidad * pescador.Inventario.Loot[items.GetLength(1) * (contadorPaginas) + contador].Precio;
                    pescador.Inventario.Oro += contadorCantidad * pescador.Inventario.Loot[items.GetLength(1) * (contadorPaginas) + contador].Precio;
                    if(pescador.Inventario.Loot[items.GetLength(1) * (contadorPaginas) + contador].Cantidad == 0)
                    {
                        pescador.Inventario.Loot.RemoveAt(items.GetLength(1) * (contadorPaginas) + contador);
                        if (contador != 0)
                            contador--;
                    }
                    Console.Clear();
                    Console.WriteLine("Has recibido " + oroTotal + " de oro. Pulsa Enter para continuar");
                    Program.TextWriterVender(pescador.Inventario.Oro, pescador.Nickname);
                    do
                    {
                        boton = Console.ReadKey();
                    }while(boton.Key != ConsoleKey.Enter);
                    Vender(pescador, contador, contadorPaginas);
                }
            }
        }
    }
}
