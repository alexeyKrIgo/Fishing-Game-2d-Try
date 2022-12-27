using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fishing_Game_2d_Try.Memoria;

namespace Fishing_Game_2d_Try.Canyas
{
    internal class CanyaPescar
    {
        private string nombre;
        private int acierto;
        private int primerIndice;
        private int ultimoIndice;
        private bool equipado = false;

        public string Nombre { get { return nombre; } set { nombre = value; } }
        public int Acierto { get { return acierto; } set { acierto = value; } }
        public int PrimerIndice { get { return primerIndice; } set { primerIndice = value; } }
        public int UltimoIndice { get { return ultimoIndice; } set { ultimoIndice = value; } }
        public bool Equipado { get { return equipado; } set { equipado = value; } }
        public byte Esperando(Inventario inventario, CanyaPescar canya, string nickname)
        {
            ConsoleKeyInfo boton;
            string[] referencia = {inventario.Oro.ToString(), acierto.ToString(), canya.Nombre, nickname};
            var instanciador = new TimerDeEspera();
            var timer = new Timer(instanciador.EventoDePesca, referencia, 0, 4000);
            do
            {
                boton = Console.ReadKey(true);
            } while (boton.Key != ConsoleKey.DownArrow);
            timer.Dispose();
            return instanciador.Ticks;
        }
    }
}
