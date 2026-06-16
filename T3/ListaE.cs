using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using T3;

namespace T3
{
    internal class ListaE
    {
        private Nodo primero;

        public Nodo ObtenerPrimero()
        {
            return primero;
        }

        public bool Insertar(int destino, int dist, int tiempo)
        {
            Nodo nuevo = new Nodo(destino, dist, tiempo);

            if (primero == null)
            {
                primero = nuevo;
                return true;
            }

            Nodo aux = primero;

            while (aux != null)
            {
                if (aux.Destino == destino)
                    return false;

                if (aux.Siguiente == null)
                    break;

                aux = aux.Siguiente;
            }

            aux.Siguiente = nuevo;
            return true;
        }
    }
}