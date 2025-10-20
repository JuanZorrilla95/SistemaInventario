using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaInventario.Data;

namespace SistemaInventario.Controllers
{
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Estadísticas generales
            ViewBag.TotalProductos = await _context.Productos.CountAsync();
            ViewBag.TotalCategorias = await _context.Categorias.CountAsync();
            ViewBag.ValorInventario = await _context.Productos.SumAsync(p => p.Precio * p.Stock);
            ViewBag.ProductosBajoStock = await _context.Productos.CountAsync(p => p.Stock <= 10);

            // Productos con bajo stock
            var productosBajoStock = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Stock <= 10)
                .OrderBy(p => p.Stock)
                .ToListAsync();

            ViewBag.ListaBajoStock = productosBajoStock;

            // Productos más caros
            var productosCaros = await _context.Productos
                .Include(p => p.Categoria)
                .OrderByDescending(p => p.Precio)
                .Take(5)
                .ToListAsync();

            ViewBag.ProductosCaros = productosCaros;

            // Productos por categoría
            var productosPorCategoria = await _context.Categorias
                .Select(c => new
                {
                    Categoria = c.Nombre,
                    Cantidad = c.Productos.Count,
                    ValorTotal = c.Productos.Sum(p => p.Precio * p.Stock)
                })
                .OrderByDescending(x => x.Cantidad)
                .ToListAsync();

            ViewBag.ProductosPorCategoria = productosPorCategoria;

            return View();
        }

        public async Task<IActionResult> StockBajo()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Stock <= 10)
                .OrderBy(p => p.Stock)
                .ToListAsync();

            return View(productos);
        }

        public async Task<IActionResult> PorCategoria()
        {
            var reporte = await _context.Categorias
                .Include(c => c.Productos)
                .Select(c => new
                {
                    Categoria = c,
                    CantidadProductos = c.Productos.Count,
                    ValorTotal = c.Productos.Sum(p => p.Precio * p.Stock),
                    StockTotal = c.Productos.Sum(p => p.Stock)
                })
                .ToListAsync();

            return View(reporte);
        }
    }
}