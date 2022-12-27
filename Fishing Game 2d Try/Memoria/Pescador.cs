using Fishing_Game_2d_Try.Canyas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing_Game_2d_Try.Memoria
{
    internal class Pescador
    {
        private string nickname;
        private Inventario inventario = new Inventario();
        private string oficio;
        private int id;

        public string Nickname { get { return nickname; } set { nickname = value; } } 
        public Inventario Inventario { get { return inventario; } set { inventario= value; } }
        public string Oficio { get { return oficio; } set { oficio = value; } }
        private int ID { get { return id; } set { id = value; } }

        public void LanzarCanya()
        {
            ConsoleKeyInfo boton;
            CanyaPescar canya = inventario.CanyasPescar.Find(x => x.Equipado == true);
            do
            {
                Console.Clear();
                Console.WriteLine("Pulsa UpArrow para lanzar la caña");
                Program.TextWriter(inventario.Oro, canya.Nombre,nickname);
                boton = Console.ReadKey(true);
            } while (boton.Key != ConsoleKey.UpArrow && boton.Key != ConsoleKey.Escape);
            if(boton.Key == ConsoleKey.UpArrow)
            {
                byte pesca = canya.Esperando(inventario, canya, nickname); // La pesca se refiere a los ticks que están relacionados con la probabilidad. Si pesca >= 5 && <7, pesca exitosa
                SacarCanya(pesca, canya);
            }
        }
        private void SacarCanya(byte pesca, CanyaPescar canya) 
        {
            ConsoleKeyInfo boton; //En caso de que se saque la canya antes del tiempo y no haya picado ningún pez
            if (pesca < 4)
            {
                do
                {
                    Console.Clear();
                    Console.WriteLine("No has pescado nada... pulsa Enter para continuar");
                    Program.TextWriter(inventario.Oro, canya.Nombre, nickname);
                    boton = Console.ReadKey(true);
                } while (boton.Key != ConsoleKey.Enter);
                LanzarCanya();
            }
            if(pesca == 4) //En caso de que no se llegue a pescar nada
            {
                LanzarCanya();
            }
            if(pesca >= 5 && pesca < 7)
            {
                switch (oficio)
                {
                    case "Cazador de Tesoros":
                        CanyaTesoros canyaTesoros = new CanyaTesoros();
                        canyaTesoros.ObtenerTesoro(inventario, canya);
                        do
                        {
                            boton = Console.ReadKey(true);
                        } while (boton.Key != ConsoleKey.Enter);
                        LanzarCanya();
                        break;
                    case "Pescador Tradicional":
                        CanyaFarmeo canyaFarmeo= new CanyaFarmeo();
                        canyaFarmeo.DobleLoot(inventario, canya);
                        do
                        {
                            boton = Console.ReadKey(true);
                        }while(boton.Key != ConsoleKey.Enter);
                        break;
                }
            }
            if(pesca == 7) // En caso de que se haya esperado demasiado tiempo cuando el pez haya picado
                LanzarCanya();
        }
    }
}
