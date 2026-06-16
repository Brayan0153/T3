using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class Carro
    {       
        public string Placa {  get; set; }
        public string Color {  get; set; }
        public string Tipo { get; set; }
        public double PrecioMin { get; set; }
        public int Vertice {  get; set; }

        public Carro(string placa, string color, string tipo, double precioMin, int vertice)
        {
            Placa = placa;
            Color = color;
            Tipo = tipo;
            PrecioMin = precioMin;
            Vertice = vertice;
        }
       
    }
}



