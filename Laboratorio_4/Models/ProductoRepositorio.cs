using System.Collections.Generic;
using System.Linq;

namespace Laboratorio_4.Models
{
    public class ProductoRepositorio
    {
        private static List<Producto> _productos = new List<Producto>();

        public static List<Producto> ObtenerTodos() => _productos;

        public static Producto ObtenerPorId(int id) => _productos.FirstOrDefault(p => p.Id == id);

        public static void Agregar(Producto p)
        {
            p.Id = _productos.Count > 0 ? _productos.Max(x => x.Id) + 1 : 1;
            _productos.Add(p);
        }

        public static void Actualizar(Producto p)
        {
            var index = _productos.FindIndex(x => x.Id == p.Id);
            if (index != -1) _productos[index] = p;
        }

        public static void Eliminar(int id)
        {
            var producto = ObtenerPorId(id);
            if (producto != null) _productos.Remove(producto);
        }
    }
}
