using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing_Game_2d_Try.Partidas
{
    internal class ObtenerInteractivo
    {
        private bool acierto = false;
        private bool comienzo = true; //Servirá para dibujar el rango de acierto
        private int inicio; //Comienzo del rango de acierto
        private int final; //Final del rango de acierto
        private int contador;
        private int contadorReferencia; //Se utiliza para pasar el contador "Real"
        private bool lado = true; //true = movimiento hacia la derecha/ false = "lo contrario"
        public bool Acierto { get { return acierto; }}
        public int Inicio { get { return inicio; }}  
        public int Final { get { return final; }}
        public int Contador { get { return contador; }}
        public int ContadorReferencia { get { return contadorReferencia; } }
        public void AnimacionDificultad_1(object state)
        {
            Console.Clear();
            if (comienzo)
            {
                Random random = new Random();
                contador = random.Next(1, 26);
                for(int i = 1; i < 26; i++)
                {
                    if (i == contador)
                        Console.Write("Y");
                    else Console.Write(" ");
                    if (i == 25)
                        Console.WriteLine();
                }
                inicio = random.Next(1, 22);
                final = inicio + 4;
                comienzo = false;
            }
            else
            {
                for (int i = 1; i < 26; i++)
                {
                    if (i == contador)
                        Console.Write("Y");
                    else Console.Write(" ");
                    if (i == 25)
                        Console.WriteLine();
                }
            }
            for(int i = 1; i < 26; i++)
            {
                if (i >= inicio && i <= final)
                    Console.Write("*");
                else
                    Console.Write(".");
                if (i == 25)
                    Console.WriteLine();
            }
            if (contador == 25)
                lado = false;
            if (contador == 1)
                lado = true;
            if (lado)
            {
                contador++;
                contadorReferencia = contador - 1;
            }
            else
            {
                contador--;
                contadorReferencia = contador + 1;
            }
        }
    }
}
