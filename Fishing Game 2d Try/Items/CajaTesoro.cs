using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing_Game_2d_Try.Items
{
    internal class CajaTesoro
    {
        private string nombre;
        private int cantidad;
        private int primerIndice;
        private int ultimoIndice;
        private int velocidad;
        private int oroPrimerIndice;
        private int oroUltimoIndice;

        public string Nombre { get { return nombre; } set { nombre = value; } }
        public int Cantidad { get { return cantidad; } set { cantidad = value; } }
        public int PrimerIndice { get { return primerIndice; } set { primerIndice = value; } }
        public int UltimoIndice { get { return ultimoIndice; } set { ultimoIndice = value; } }
        public int Velocidad { get { return velocidad; } set { velocidad = value; } }
        public int OroPrimerIndice { get { return oroPrimerIndice; } set { oroPrimerIndice = value; } }
        public int OroUltimoIndice { get { return oroUltimoIndice; } set { oroUltimoIndice= value; } }
    }
}
