using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArbolesAvl
{
    internal class ArbolAvl
    {
        private Nodo raiz;

        private int Altura(Nodo n)
        {
            return n == null ? 0 : n.Altura;
        }

        private int Balance(Nodo n)
        {
            return n == null ? 0 : Altura(n.Izquierda) - Altura(n.Derecha);
        }

        private Nodo RotarDerecha(Nodo y)
        {
            Nodo x = y.Izquierda;
            Nodo T2 = x.Derecha;

            x.Derecha = y;
            y.Izquierda = T2;

            y.Altura = Math.Max(Altura(y.Izquierda), Altura(y.Derecha)) + 1;
            x.Altura = Math.Max(Altura(x.Izquierda), Altura(x.Derecha)) + 1;

            return x;
        }

        private Nodo RotarIzquierda(Nodo x)
        {
            Nodo y = x.Derecha;
            Nodo T2 = y.Izquierda;

            y.Izquierda = x;
            x.Derecha = T2;

            x.Altura = Math.Max(Altura(x.Izquierda), Altura(x.Derecha)) + 1;
            y.Altura = Math.Max(Altura(y.Izquierda), Altura(y.Derecha)) + 1;

            return y;
        }

        private Nodo Insertar(Nodo nodo, int valor)
        {
            if (nodo == null)
                return new Nodo(valor);

            if (valor < nodo.Valor)
                nodo.Izquierda = Insertar(nodo.Izquierda, valor);
            else if (valor > nodo.Valor)
                nodo.Derecha = Insertar(nodo.Derecha, valor);
            else
                return nodo;

            nodo.Altura = 1 + Math.Max(Altura(nodo.Izquierda), Altura(nodo.Derecha));

            int balance = Balance(nodo);

            
            if (balance > 1 && valor < nodo.Izquierda.Valor)
                return RotarDerecha(nodo);

            if (balance < -1 && valor > nodo.Derecha.Valor)
                return RotarIzquierda(nodo);

            if (balance > 1 && valor > nodo.Izquierda.Valor)
            {
                nodo.Izquierda = RotarIzquierda(nodo.Izquierda);
                return RotarDerecha(nodo);
            }

            if (balance < -1 && valor < nodo.Derecha.Valor)
            {
                nodo.Derecha = RotarDerecha(nodo.Derecha);
                return RotarIzquierda(nodo);
            }

            return nodo;
        }

        public void Insertar(int valor)
        {
            raiz = Insertar(raiz, valor);
        }

        public void InOrden()
        {
            InOrden(raiz);
            Console.WriteLine();
        }

        private void InOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                InOrden(nodo.Izquierda);
                Console.Write(nodo.Valor + " ");
                InOrden(nodo.Derecha);
            }
        }












    }
}
