using Microsoft.AspNetCore.Mvc;
using TiendaApp1.Models;
using TiendaApp1.Models;

namespace TiendaApp1.Controllers
{
    public class ProductoController : Controller
    {
        private readonly TiendaContext _context;

        public ProductoController(TiendaContext context)
        {
            _context = context;
        }

        public IActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registrar(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Productos.Add(producto);
                _context.SaveChanges();
                return RedirectToAction("Listado");
            }
            return View(producto);
        }

        public IActionResult Listado()
        {
            var productos = _context.Productos.ToList();
            return View(productos);
        }
    }
}