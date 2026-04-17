using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArbolesAvl;


class Program
{
    static void Main(string[] args)
    {
        ArbolAvl arbol = new ArbolAvl();

        int[] valores = { 50, 30, 70, 65, 20, 40, 60, 80, 10, 65, 90, 25, 35, 45, 75, 80 };

        foreach (int v in valores)
        {
            arbol.Insertar(v);
        }

        Console.WriteLine("Recorrido en orden:");
        arbol.InOrden();
    }
}
