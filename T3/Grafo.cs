using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using T3;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace T3
{
    internal class Grafo
    {
        private ListaE[] ady;
        private int n;

        private Carro[] carros = new Carro[50];
        private int cantCarros = 0;

        public Grafo(int n)
        {
            this.n = n;
            ady = new ListaE[n];

            for (int i = 0; i < n; i++)
                ady[i] = new ListaE();
        }

        public bool AgregarArista(int o, int d, int dist, int tiempo)
        {
            if (o < 0 || d < 0 || o >= n || d >= n) return false;

            return ady[o].Insertar(d, dist, tiempo) &&
                   ady[d].Insertar(o, dist, tiempo);
        }

        public ListaE ObtenerLista(int v)
        {
            return ady[v];
        }

        public bool AgregarCarro(Carro c)
        {
            if (cantCarros >= 50) return false;

            carros[cantCarros++] = c;
            return true;
        }

        public void AsignarUbicaciones()
        {
            Random r = new Random();

            for (int i = 0; i < cantCarros; i++)
            {
                if (carros[i] != null &&
                    carros[i].Tipo.ToLower() == "taxi")
                {
                    carros[i].Vertice = r.Next(0, n);
                }
            }
        }

        public Carro[] ObtenerCarros() => carros;
        public int CantidadCarros() => cantCarros;

        public bool EsTaxiEnVertice(int v)
        {
            for (int i = 0; i < cantCarros; i++)
            {
                if (carros[i] != null &&
                    carros[i].Tipo.ToLower() == "taxi" &&
                    carros[i].Vertice == v)
                    return true;
            }
            return false;
        }

        public bool ConectadoNivel3(int o, int d)
        {
            Nodo n1 = ady[o].ObtenerPrimero();

            while (n1 != null)
            {
                if (n1.Destino == d) return true;

                Nodo n2 = ady[n1.Destino].ObtenerPrimero();

                while (n2 != null)
                {
                    if (n2.Destino == d) return true;

                    Nodo n3 = ady[n2.Destino].ObtenerPrimero();

                    while (n3 != null)
                    {
                        if (n3.Destino == d) return true;
                        n3 = n3.Siguiente;
                    }

                    n2 = n2.Siguiente;
                }

                n1 = n1.Siguiente;
            }

            return false;
        }

        public void ModificarTipo(int i, string tipo, double precio)
        {
            if (i < 0 || i >= cantCarros) return;

            carros[i].Tipo = tipo;

            if (tipo.ToLower() == "taxi")
            {
                carros[i].PrecioMin = precio;
                carros[i].Vertice = new Random().Next(0, n);
            }
            else
            {
                carros[i].PrecioMin = 0;
                carros[i].Vertice = -1;
            }
        }
    }
}