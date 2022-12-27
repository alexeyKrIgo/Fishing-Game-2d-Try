using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing_Game_2d_Try.Items
{
    internal class Loot
    {
        private string nombre;
        private int cantidad;
        private int primerIndice;
        private int ultimoIndice;
        private int velocidad;

        public string Nombre { get { return nombre; }}
        public int Cantidad { get { return cantidad; }}
        public int PrimerIndice { get { return primerIndice; }}
        public int UltimoIndice { get { return ultimoIndice; }}
        public int Velocidad { get { return velocidad; }} //Añadir velocidad al loot!!!
    }
}
