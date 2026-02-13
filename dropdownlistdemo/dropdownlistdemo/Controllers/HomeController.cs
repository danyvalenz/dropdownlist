using System.Diagnostics;
using dropdownlistdemo.Data;
using dropdownlistdemo.Models;
using dropdownlistdemo.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace dropdownlistdemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public HomeController(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public IActionResult Index()
        {
            var sucursales = _applicationDbContext.Sucursales.ToList();
            var sucursalesList = new SucursalesDTO
            {
                SucursalesDTOList = sucursales
            };
            return View(sucursalesList);
        }

        [HttpGet]
        public JsonResult ObtenerCategorias(int sucursalId)
        {
            var categorias = _applicationDbContext.Categorias.Where(c => c.SucursalId==sucursalId).ToList();
            return Json(categorias);
        }
        [HttpGet]
        public JsonResult ObtenerProductos(int categoriaId)
        {
            var productos = _applicationDbContext.Productos.Where(p=> p.CategoriaId==categoriaId).ToList();
            return Json(productos);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
