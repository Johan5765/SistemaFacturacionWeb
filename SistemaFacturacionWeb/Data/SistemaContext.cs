using Microsoft.EntityFrameworkCore;
using SistemaFacturacionWeb.Models;

namespace SistemaFacturacionWeb.Data
{
    public class SistemaContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<DetalleFactura> DetalleFacturas { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public SistemaContext(DbContextOptions<SistemaContext> options) : base(options) 
        { 

        }
        
            
    }
}
