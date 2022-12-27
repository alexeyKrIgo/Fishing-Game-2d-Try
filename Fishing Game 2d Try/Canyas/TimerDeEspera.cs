using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing_Game_2d_Try.Canyas
{
    internal class TimerDeEspera
    {
        private byte ticks = 0;
        private Random random = new Random();
        private int probabilidad = 0;

        public byte Ticks { get { return ticks; } }
        public void EventoDePesca(object referencia)
        {
            string[] numeros = (string[])referencia;
            int oro = Convert.ToInt32(numeros[0]);
            int acierto = Convert.ToInt32(numeros[1]);
            switch (ticks)
            {
                case 0:
                    Console.Clear();
                    Console.WriteLine("Pescando .");
                    Program.TextWriter(oro, numeros[2], numeros[3]);
                    ticks++;
                    probabilidad = random.Next(1, 1001); break;
                case 1:
                    Console.Clear();
                    Console.WriteLine("Pescando . .");
                    Program.TextWriter(oro, numeros[2], numeros[3]);
                    ticks++;
                    probabilidad = random.Next(1, 1001); break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("Pescando . . .");
                    Program.TextWriter(oro, numeros[2], numeros[3]);
                    ticks++;
                    probabilidad = random.Next(1, 1001); break;
                case 3: ticks++; break;
                default: break;
            }
            if (ticks == 4)
            {
                Console.Clear();
                Console.WriteLine("No ha picado nada..., presiona DownArrow para continuar");
                Program.TextWriter(oro, numeros[2], numeros[3]);
            }
            if (probabilidad <= acierto && ticks <= 3)
            {
                Console.Clear();
                Console.WriteLine("Ha picado algo, presiona DownArrow para sacar la caña");
                Program.TextWriter(oro, numeros[2], numeros[3]);
                ticks = 5;
            }
            if (ticks >= 5 && ticks != 7)
            {
                ticks++;
            }
            if (ticks == 7)
            {
                Console.Clear();
                Console.WriteLine("Se ha escapado..., presiona DownArrow para continuar");
                Program.TextWriter(oro, numeros[2], numeros[3]);
            }
        }
    }
}
