using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArbolBinarioLib
{
    internal class ArbolBinario
    {
        public Nodo Raiz { get; private set; }

        public ArbolBinario()
        {
            Raiz = null;
        }

        // Insertar como raíz (solo si el árbol está vacío)
        public bool InsertarComoRaiz(int valor)
        {
            if (Raiz != null) return false;
            Raiz = new Nodo(valor);
            return true;
        }

        // Insertar un nuevo valor como hijo izquierdo o derecho de un nodo existente
        public bool Insertar(int valorPadre, int nuevoValor, bool comoIzquierdo)
        {
            Nodo padre = BuscarNodo(Raiz, valorPadre);
            if (padre == null) return false;

            if (comoIzquierdo)
            {
                if (padre.Izquierdo != null) return false;
                padre.Izquierdo = new Nodo(nuevoValor);
            }
            else
            {
                if (padre.Derecho != null) return false;
                padre.Derecho = new Nodo(nuevoValor);
            }
            return true;
        }

        // Búsqueda de un nodo por valor
        public Nodo Buscar(int valor)
        {
            return BuscarNodo(Raiz, valor);
        }

        private Nodo BuscarNodo(Nodo actual, int valor)
        {
            if (actual == null) return null;
            if (actual.Valor == valor) return actual;

            Nodo encontrado = BuscarNodo(actual.Izquierdo, valor);
            if (encontrado != null) return encontrado;

            return BuscarNodo(actual.Derecho, valor);
        }

        // Eliminación de un nodo por valor
        public bool Eliminar(int valor)
        {
            if (Raiz == null) return false;

            if (Raiz.Valor == valor)
            {
                ReemplazarRaiz();
                return true;
            }

            return EliminarNodo(Raiz, valor);
        }

        private void ReemplazarRaiz()
        {
            if (Raiz.Izquierdo == null && Raiz.Derecho == null)
            {
                Raiz = null;
            }
            else if (Raiz.Izquierdo == null)
            {
                Raiz = Raiz.Derecho;
            }
            else if (Raiz.Derecho == null)
            {
                Raiz = Raiz.Izquierdo;
            }
            else
            {
                // Dos hijos: reemplazar con el mayor del subárbol izquierdo
                Nodo mayor = EncontrarMayor(Raiz.Izquierdo);
                Raiz.Valor = mayor.Valor;
                EliminarNodo(Raiz.Izquierdo, mayor.Valor);
            }
        }

        private bool EliminarNodo(Nodo padre, int valor)
        {
            if (padre == null) return false;

            // Verificar hijo izquierdo
            if (padre.Izquierdo != null && padre.Izquierdo.Valor == valor)
            {
                ReemplazarHijo(padre, padre.Izquierdo, ref padre.Izquierdo);
                return true;
            }

            if (padre.Derecho != null && padre.Derecho.Valor == valor)
            {
                ReemplazarHijo(padre, padre.Derecho, ref padre.Derecho);
                return true;
            }
            // Recursión
            return EliminarNodo(padre.Izquierdo, valor) || EliminarNodo(padre.Derecho, valor);
        }

        private void ReemplazarHijo(Nodo padre, Nodo nodoAEliminar, ref Nodo referenciaHijo)
        {
            if (nodoAEliminar.Izquierdo == null && nodoAEliminar.Derecho == null)
            {
                referenciaHijo = null;
            }
            else if (nodoAEliminar.Izquierdo == null)
            {
                referenciaHijo = nodoAEliminar.Derecho;
            }
            else if (nodoAEliminar.Derecho == null)
            {
                referenciaHijo = nodoAEliminar.Izquierdo;
            }
            else
            {
                Nodo mayor = EncontrarMayor(nodoAEliminar.Izquierdo);
                nodoAEliminar.Valor = mayor.Valor;
                EliminarNodo(nodoAEliminar.Izquierdo, mayor.Valor);
            }
        }

        private Nodo EncontrarMayor(Nodo nodo)
        {
            while (nodo.Derecho != null)
                nodo = nodo.Derecho;
            return nodo;
        }

        // Métodos de recorrido (útiles para depuración o visualización)
        public void RecorridoInOrden(Action<int> accion)
        {
            RecorridoInOrden(Raiz, accion);
        }

        private void RecorridoInOrden(Nodo nodo, Action<int> accion)
        {
            if (nodo == null) return;
            RecorridoInOrden(nodo.Izquierdo, accion);
            accion(nodo.Valor);
            RecorridoInOrden(nodo.Derecho, accion);
        }

        // Otros recorridos si los necesitas
        public void RecorridoPreOrden(Action<int> accion) => RecorridoPreOrden(Raiz, accion);
        private void RecorridoPreOrden(Nodo nodo, Action<int> accion)
        {
            if (nodo == null) return;
            accion(nodo.Valor);
            RecorridoPreOrden(nodo.Izquierdo, accion);
            RecorridoPreOrden(nodo.Derecho, accion);
        }

        public void RecorridoPostOrden(Action<int> accion) => RecorridoPostOrden(Raiz, accion);
        private void RecorridoPostOrden(Nodo nodo, Action<int> accion)
        {
            if (nodo == null) return;
            RecorridoPostOrden(nodo.Izquierdo, accion);
            RecorridoPostOrden(nodo.Derecho, accion);
            accion(nodo.Valor);
        }
    }
}
