using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaInventario.Data;
using SistemaInventario.Models;
using SistemaInventario.Services;

namespace SistemaInventario.Controllers
{
    [Authorize]
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Productos con búsqueda y filtros
        public async Task<IActionResult> Index(string buscar, int? categoriaId, string ordenar)
        {
            ViewBag.Categorias = await _context.Categorias.ToListAsync();
            ViewBag.BuscarActual = buscar;
            ViewBag.CategoriaActual = categoriaId;
            ViewBag.OrdenarActual = ordenar;

            var productos = _context.Productos.Include(p => p.Categoria).AsQueryable();

            // Filtro por búsqueda
            if (!string.IsNullOrEmpty(buscar))
            {
                productos = productos.Where(p => p.Nombre.Contains(buscar) ||
                                                p.Descripcion.Contains(buscar));
            }

            // Filtro por categoría
            if (categoriaId.HasValue)
            {
                productos = productos.Where(p => p.CategoriaId == categoriaId.Value);
            }

            // Ordenamiento
            productos = ordenar switch
            {
                "nombre_desc" => productos.OrderByDescending(p => p.Nombre),
                "precio" => productos.OrderBy(p => p.Precio),
                "precio_desc" => productos.OrderByDescending(p => p.Precio),
                "stock" => productos.OrderBy(p => p.Stock),
                "stock_desc" => productos.OrderByDescending(p => p.Stock),
                _ => productos.OrderBy(p => p.Nombre)
            };

            return View(await productos.ToListAsync());
        }

        // GET de create
        public IActionResult Create()
        {
            ViewBag.Categorias = _context.Categorias.ToList();
            return View();
        }

        // POST Productos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                producto.FechaRegistro = DateTime.Now;
                _context.Add(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categorias = _context.Categorias.ToList();
            return View(producto);
        }

        // GET: editar productos
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            ViewBag.Categorias = _context.Categorias.ToList();
            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(producto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductoExists(producto.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categorias = _context.Categorias.ToList();
            return View(producto);
        }

        // GET: Productos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (producto == null) return NotFound();

            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.Id == id);
        }
    
    private readonly ExportService _exportService;

        // Actualiza el constructor para incluir ExportService
        public ProductosController(ApplicationDbContext context, ExportService exportService)
        {
            _context = context;
            _exportService = exportService;
        }

        // Exporta a Excel
        public async Task<IActionResult> ExportarExcel()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            var excelBytes = _exportService.ExportarProductosExcel(productos);

            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Productos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }

        // Exporta a PDF
        public async Task<IActionResult> ExportarPDF()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            var pdfBytes = _exportService.ExportarProductosPDF(productos);

            return File(pdfBytes, "application/pdf",
                $"Productos_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
    }
}