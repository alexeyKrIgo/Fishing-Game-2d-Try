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
            int[] numeros = (int[])referencia;
            int oro = numeros[0];
            int acierto = numeros[1];
            Console.Clear();
            switch (ticks)
            {
                case 0:
                    Console.WriteLine("Fishing .");
                    Program.TextWriter(oro);
                    ticks++;
                    probabilidad = random.Next(1, 1001); break;
                case 1:
                    Console.WriteLine("Fishing . .");
                    Program.TextWriter(oro);
                    ticks++;
                    probabilidad = random.Next(1, 1001); break;
                case 2:
                    Console.WriteLine("Fishing . . .");
                    Program.TextWriter(oro);
                    ticks++;
                    probabilidad = random.Next(1, 1001); break;
            }
            if (probabilidad > acierto && ticks == 3)
            {
                Console.Clear();
                Console.WriteLine("No has pescado nada..., presiona Enter para continuar");
                Program.TextWriter(oro);
                ticks = 4;
            }
            if (probabilidad <= acierto && ticks == 3)
            {
                Console.Clear();
                Console.WriteLine("Ha picado algo, presiona Enter para sacar la caña");
                Program.TextWriter(oro);
                ticks = 5;
            }
            if (ticks >= 5)
            {
                ticks++;
            }
            if (ticks == 7)
            {
                Console.Clear();
                Console.WriteLine("Se ha escapado..., presiona Enter para continuar");
                Program.TextWriter(oro);
                probabilidad = 0;
            }
        }
    }
}
