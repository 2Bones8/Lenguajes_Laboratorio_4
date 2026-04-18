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

        public IActionResult Eliminar(int id) => View(ProductoRepositorio.ObtenerPorId(id));

        [HttpPost, ActionName("Eliminar")]
        public IActionResult ConfirmarEliminar(int id)
        {
            ProductoRepositorio.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}
