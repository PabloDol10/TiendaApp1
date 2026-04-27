using Microsoft.AspNetCore.Mvc;
using TiendaApp1.Models;

namespace TiendaApp1.Controllers
{
    public class HomeController : Controller
    {
        private readonly TiendaContext _context;

        public HomeController(TiendaContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var favoritos = _context.Productos.Where(p => p.Favorito).ToList();
            return View(favoritos);
        }
    }
}