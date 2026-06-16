using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class Nodo
    {

        public int Destino;
        public int Distancia;
        public int Tiempo;
        public Nodo Siguiente;

        public Nodo(int destino, int dist, int tiempo)
        {
            Destino = destino;
            Distancia = dist;
            Tiempo = tiempo;
            Siguiente = null;
        }
    }
}

