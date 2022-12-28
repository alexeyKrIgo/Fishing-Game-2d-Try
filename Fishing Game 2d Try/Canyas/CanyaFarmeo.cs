using Fishing_Game_2d_Try.Memoria;
using Fishing_Game_2d_Try.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fishing_Game_2d_Try.Partidas;
using System.Text.Json;

namespace Fishing_Game_2d_Try.Canyas
{
    internal class CanyaFarmeo
    {
        private List<Loot> loot = new List<Loot>();
        public void DobleLoot(Inventario inventario, CanyaPescar canya)
        {
            string path = @"..\..\..\Items\loot.json";
            string json = File.ReadAllText(path);
            loot = JsonSerializer.Deserialize<List<Loot>>(json);
            Random random = new Random();
            ObtenerInteractivo animacion = new ObtenerInteractivo();
            ConsoleKeyInfo boton;
            if (inventario.Loot.Count == 0) //En caso de que el inventario esté vacio
            {
                int item = random.Next(canya.PrimerIndice, canya.UltimoIndice + 1); //Referencia para obtener el cofre correspondiente a la suerte
                Loot lootItem = loot.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                var timer = new Timer(animacion.AnimacionDificultad_1, null, 0, lootItem.Velocidad);
                do
                {
                    boton = Console.ReadKey(true);
                } while (boton.Key != ConsoleKey.Enter);
                timer.Change(-1, -1);
                if (animacion.ContadorReferencia >= animacion.Inicio && animacion.ContadorReferencia <= animacion.Final) //En caso de se haya pasado el minijuego
                {

                    inventario.Loot.Add(new Loot());
                    inventario.Loot[0] = loot.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                    inventario.Loot[0].Cantidad += 2;
                    Console.WriteLine("");
                    Console.WriteLine("Has obtenido: " + inventario.Loot[0].Nombre + "*2; pulsa Enter para continuar");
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
                Loot lootItem = loot.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                var timer = new Timer(animacion.AnimacionDificultad_1, null, 0, lootItem.Velocidad);
                do
                {
                    boton = Console.ReadKey(true);
                } while (boton.Key != ConsoleKey.Enter);
                timer.Change(-1, -1);
                if (animacion.ContadorReferencia >= animacion.Inicio && animacion.ContadorReferencia <= animacion.Final) //En caso de que se haya pasado el juego
                {
                    if (inventario.Loot.Exists(x => x.PrimerIndice <= item && x.UltimoIndice >= item)) //Si ya hay un item de ese tipo en el inventario
                    {
                        int indiceItem = inventario.Loot.FindIndex(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                        inventario.Loot[indiceItem].Cantidad += 2;
                        Console.WriteLine("");
                        Console.WriteLine("Has obtenido: " + inventario.Loot[indiceItem].Nombre + "*2; pulsa Enter para continuar");
                    }
                    else
                    {
                        inventario.Loot.Add(new Loot());
                        inventario.Loot[inventario.Loot.Count - 1] = loot.Find(x => x.PrimerIndice <= item && x.UltimoIndice >= item);
                        inventario.Loot[inventario.Loot.Count - 1].Cantidad += 2;
                        Console.WriteLine("");
                        Console.WriteLine("Has obtenido: " + inventario.Loot[inventario.Loot.Count - 1].Nombre + "*2; pulsa Enter para continuar");
                    }
                }
                else
                {
                    Console.WriteLine("");
                    Console.WriteLine("El pez se ha escapado..., Enter para continuar");
                }
                timer.Dispose();
            }
        }
    }
}
