using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArbolBinarioLib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArbolBinario arbol = new ArbolBinario();

            arbol.InsertarComoRaiz(1);
            arbol.Insertar(1, 2, true);
            arbol.Insertar(1, 3, false);
            arbol.Insertar(2, 4, true);
            arbol.Insertar(2, 5, false);
            arbol.Insertar(3, 6, true);

            Console.WriteLine("Recorrido in-order inicial:");
            arbol.RecorridoInOrden(valor => Console.Write(valor + " "));
            Console.WriteLine();

            Console.WriteLine("\nBuscando 5: " + (arbol.Buscar(5) != null ? "Encontrado" : "No encontrado"));
            Console.WriteLine("Buscando 7: " + (arbol.Buscar(7) != null ? "Encontrado" : "No encontrado"));

            Console.WriteLine("\nEliminando nodo 2 (tiene dos hijos)");
            arbol.Eliminar(2);
            Console.WriteLine("Recorrido in-order después de eliminar 2:");
            arbol.RecorridoInOrden(valor => Console.Write(valor + " "));
            Console.WriteLine();

            Console.WriteLine("\nEliminando la raíz (1)");
            arbol.Eliminar(1);
            Console.WriteLine("Recorrido in-order después de eliminar la raíz:");
            arbol.RecorridoInOrden(valor => Console.Write(valor + " "));
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}
