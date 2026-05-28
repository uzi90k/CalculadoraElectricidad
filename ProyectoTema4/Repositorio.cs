using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoTema4
{
    public class Repositorio<T>
    {
        private List<T> lista = new List<T>();

        public void Agregar(T item)
        {
            lista.Add(item);
        }
        public List<T> ObtenerTodos()
        {
            return new List<T>(lista);
        }
        public void Limpiar()
        {
            lista.Clear();
        }
        public void EliminarUltimo()
        {
            if (lista.Count > 0)
            {
                lista.RemoveAt(lista.Count - 1);
            }
        }
    }
}
