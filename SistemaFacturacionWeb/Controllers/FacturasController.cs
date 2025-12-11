using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using SistemaFacturacionWeb.Data;
using SistemaFacturacionWeb.Models;

namespace SistemaFacturacionWeb.Controllers
{
    public class FacturasController : Controller
    {
        private readonly SistemaContext _context;

        public FacturasController(SistemaContext context)
        {
            _context = context;
        }

        // Página principal de facturación
        public IActionResult Create()
        {
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Productos = _context.Productos.ToList();
            return View();
        }

        // Guardar factura
        [HttpPost]
        public async Task<IActionResult> Create(Factura factura, List<int> ProductoID, List<int> Cantidad)
        {
            factura.Fecha = DateTime.Now;

            // Combinar ambas listas en una sola secuencia
            var items = ProductoID
                .Select((id, index) => new { ProductoId = id, Cantidad = Cantidad[index] })
                .ToList();

            // Cargar todos los productos necesarios
            var productos = await _context.Productos
                .Where(p => ProductoID.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id); // rápido para buscar

            // Validar stock usando 
            var invalido = items.FirstOrDefault(i => i.Cantidad > productos[i.ProductoId].Stock);

            if (invalido != null)
            {
                var p = productos[invalido.ProductoId];
                ModelState.AddModelError("", $"No hay suficiente inventario de {p.Nombre}. Disponible: {p.Stock}");

                ViewBag.Clientes = _context.Clientes.ToList();
                ViewBag.Productos = _context.Productos.ToList();
                return View(factura);
            }

            // Crear los detalles
            factura.Detalles = items.Select(i =>
            {
                var p = productos[i.ProductoId];
                return new DetalleFactura
                {
                    ProductoId = p.Id,
                    Cantidad = i.Cantidad,
                    PrecioUnitario = p.PrecioUnitario,
                    Subtotal = p.PrecioUnitario * i.Cantidad
                };
            }).ToList();

            // Calcular totales
            factura.TotalBruto = factura.Detalles.Sum(d => d.Subtotal);
            factura.Impuestos = factura.TotalBruto * 0.18m;
            factura.TotalNeto = factura.TotalBruto + factura.Impuestos;

            // Descontar stock
            foreach (var i in items)
            {
                productos[i.ProductoId].Stock -= i.Cantidad;
            }

            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }



        // Mostrar listado de facturas
        public async Task<IActionResult> Index()
        {
            var facturas = await _context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalles)
                .ThenInclude(d => d.Producto)
                .ToListAsync();

            return View(facturas);
        }
        public IActionResult Detalles(int id)
        {
            var factura = _context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalles)
                .ThenInclude(d => d.Producto)
                .FirstOrDefault(f => f.Id == id);

            if (factura == null)
                return NotFound();

            return View(factura);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var factura = await _context.Facturas
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura == null)
                return NotFound();

            // Eliminar detalles primero (si tu FK no está en cascade)
            _context.DetalleFacturas.RemoveRange(factura.Detalles);

            // Luego la factura
            _context.Facturas.Remove(factura);

            await _context.SaveChangesAsync();

            // Redirige a la lista (Index por defecto)
            return RedirectToAction(nameof(Index));
        }


    }
}
