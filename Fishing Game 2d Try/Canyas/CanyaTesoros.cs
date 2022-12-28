using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fishing_Game_2d_Try.Items;
using Fishing_Game_2d_Try.Memoria;
using Fishing_Game_2d_Try.Partidas;
using System.IO;
using System.Text.Json;

namespace Fishing_Game_2d_Try.Canyas
{
    internal class CanyaTesoros : CanyaPescar
    {
        private List<CajaTesoro> cajas = new List<CajaTesoro>();
        public void ObtenerTesoro(Inventario inventario, CanyaPescar canya) //Referencia a la canya de clase CanyaPescar para obtener el loot correspondiente a los indices primero y último
        {
            string path = @"..\..\..\Items\cajasTesoro.json";
            string json = File.ReadAllText(path);
            cajas = JsonSerializer.Deserialize<List<CajaTesoro>>(json);
            Random random = new Random();
            ObtenerInteractivo animacion = new ObtenerInteractivo();
            ConsoleKeyInfo boton;

            if (inventario.Cajas.Count == 0) //En caso de que el inventario esté vacio
            {
                int item = random.Next(canya.PrimerIndice, canya.UltimoIndice + 1); //Referencia para obtener el cofre correspondiente a la suerte
                CajaTesoro caja = cajas.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                var timer = new Timer(animacion.AnimacionDificultad_1, null, 0, caja.Velocidad);
                do
                {
                    boton = Console.ReadKey(true);
                } while (boton.Key != ConsoleKey.Enter);
                timer.Change(-1, -1);
                if(animacion.ContadorReferencia >= animacion.Inicio && animacion.ContadorReferencia <= animacion.Final) //En caso de que se haya pasado el minijuego
                {

                    inventario.Cajas.Add(new CajaTesoro());
                    inventario.Cajas[0] = cajas.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                    inventario.Cajas[0].Cantidad++;
                    Console.WriteLine("");
                    Console.WriteLine("Has obtenido: " + inventario.Cajas[0].Nombre + "; pulsa Enter para continuar");
                }
                else
                {
                    Console.WriteLine("");
                    Console.WriteLine("El pez se ha escapado..., Enter para continuar");
                }
                timer.Dispose();
            }
            else //En caso de que el inventario no esté vacio 
            {
                int item = random.Next(canya.PrimerIndice, canya.UltimoIndice + 1);
                CajaTesoro caja = cajas.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                var timer = new Timer(animacion.AnimacionDificultad_1, null, 0, caja.Velocidad);
                do
                {
                    boton = Console.ReadKey(true);
                } while (boton.Key != ConsoleKey.Enter);
                timer.Change(-1, -1);
                if(animacion.ContadorReferencia >= animacion.Inicio && animacion.ContadorReferencia <= animacion.Final) //En caso de que se haya pasado el minijuego
                {
                    if (inventario.Cajas.Exists(x => x.PrimerIndice <= item && x.UltimoIndice >= item)) //si el inventario ya contiene el item
                    {
                        int indiceItem = inventario.Cajas.FindIndex(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                        inventario.Cajas[indiceItem].Cantidad++;
                        Console.WriteLine("");
                        Console.WriteLine("Has obtenido: " + inventario.Cajas[indiceItem].Nombre + "; pulsa Enter para continuar");
                    }
                    else //en caso de que no lo tenga
                    {
                        inventario.Cajas.Add(new CajaTesoro());
                        inventario.Cajas[inventario.Cajas.Count - 1] = cajas.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                        inventario.Cajas[inventario.Cajas.Count - 1].Cantidad++;
                        Console.WriteLine("");
                        Console.WriteLine("Has obtenido: " + inventario.Cajas[inventario.Cajas.Count - 1].Nombre + "; pulsa Enter para continuar");
                    }
                }else
                {
                    Console.WriteLine("");
                    Console.WriteLine("El pez se ha escapado..., Enter para continuar");
                }
                timer.Dispose();
            }
        }
    }
}
