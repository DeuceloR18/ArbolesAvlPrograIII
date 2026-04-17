using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArbolesAvl
{
    internal class Nodo
    {
        public int Valor;
        public Nodo Izquierda;
        public Nodo Derecha;
        public int Altura;

        public Nodo(int valor)
        {
            Valor = valor;
            Altura = 1;
        }


    }
}
