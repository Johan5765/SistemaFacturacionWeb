namespace SistemaFacturacionWeb.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string? ImageURL { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Stock { get; set; }

        public ICollection<DetalleFactura>? Detalles { get; set; }
    }

}
