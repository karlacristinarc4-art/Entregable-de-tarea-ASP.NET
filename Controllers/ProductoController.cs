using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Diseno_web.Models;

namespace Diseno_web.Controllers
{
    public class ProductoController : Controller
    {
        static List<Producto> lista = new List<Producto>();

        public IActionResult Index()
        {
            return View(lista);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Producto p)
        {
            if (ModelState.IsValid)
            {
                p.Id = lista.Count + 1;
                lista.Add(p);
                return RedirectToAction("Index");
            }

            return View(p);
        }

        public IActionResult Detalle(int id)
        {
            var producto = lista.FirstOrDefault(x => x.Id == id);
            return View(producto);
        }
    }
}