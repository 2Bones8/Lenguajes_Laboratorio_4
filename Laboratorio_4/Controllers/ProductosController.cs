using Microsoft.AspNetCore.Mvc;
using Laboratorio_4.Models;

namespace Laboratorio_4.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index() => View(ProductoRepositorio.ObtenerTodos());

        public IActionResult Detalles(int id) => View(ProductoRepositorio.ObtenerPorId(id));

        public IActionResult Crear() => View();

        [HttpPost]
        public IActionResult Crear(Producto p)
        {
            if (ModelState.IsValid)
            {
                ProductoRepositorio.Agregar(p);
                return RedirectToAction("Index");
            }
            return View(p);
        }

        public IActionResult Editar(int id) => View(ProductoRepositorio.ObtenerPorId(id));

        [HttpPost]
        public IActionResult Editar(Producto p)
        {
            if (ModelState.IsValid)
            {
                ProductoRepositorio.Actualizar(p);
                return RedirectToAction("Index");
            }
            return View(p);
        }

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            // Buscamos el producto por su ID
            var producto = ProductoRepositorio.ObtenerPorId(id);

            // Si no existe, mandamos un error 404
            if (producto == null)
            {
                return NotFound();
            }

            // ¡IMPORTANTE! Debes pasar el objeto 'producto' aquí adentro
            // Si dejas los paréntesis vacíos (), el @Model en la vista será nulo.
            return View(producto);
        }

        // 2. Acción para EJECUTAR la eliminación (POST)
        [HttpPost]
        public IActionResult Eliminar(Producto p)
        {
            // Ejecutamos la lógica de borrar en el repositorio
            ProductoRepositorio.Eliminar(p.Id);

            // Redireccionamos al Index como pide el laboratorio
            return RedirectToAction("Index");
        }

    }
}
