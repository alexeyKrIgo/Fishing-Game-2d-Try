using Fishing_Game_2d_Try.Memoria;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Fishing_Game_2d_Try.Partidas
{
    internal class Partida
    {
        public void MostrarMenu(Pescador pescador)
        {
            string[] opcionesMenu = { "Ir a pescar", "Ir a la Tienda", "Abrir Inventario", "Guardar y Salir" };
            byte contador = 0; // Need for menu selection;
            ConsoleKeyInfo menuControl;
            contador = 0;
            do
            {
                Console.Clear();
                for (int i = 0; i < opcionesMenu.Length; i++)
                {
                    if (i != contador)
                        Console.WriteLine(opcionesMenu[i]);
                    if (i == contador)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(opcionesMenu[i]);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }
                menuControl = Console.ReadKey(true);
                if (menuControl.Key == ConsoleKey.DownArrow && contador != opcionesMenu.Length - 1)
                    contador++;
                if (menuControl.Key == ConsoleKey.UpArrow && contador != 0)
                    contador--;

            } while (menuControl.Key != ConsoleKey.Enter);

            switch (contador)
            {
                case 0:
                    if (pescador.Inventario.CanyasPescar.Exists(x => x.Equipado == true))
                    {
                        pescador.LanzarCanya();
                        MostrarMenu(pescador);
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("No tienes ninguna caña equipada, mira en tu inventario");
                        ConsoleKeyInfo boton;
                        do
                        {
                            boton = Console.ReadKey(true);
                        } while (boton.Key != ConsoleKey.Escape);
                        MostrarMenu(pescador);
                    }
                    break;
                case 1:
                    Tienda tienda = new Tienda(); tienda.MostrarMenu(pescador); MostrarMenu(pescador); break;
                case 2:
                    pescador.Inventario.MostrarMenu(pescador.Nickname); MostrarMenu(pescador); break;
                //No hay case 3 porque esto permite que la función termine al seleccionar la cuarta opción y se guarde el progreso del pescador
                //en la clase StartMenu
            }
        }
    }
}
