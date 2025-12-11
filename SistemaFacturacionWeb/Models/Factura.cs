namespace SistemaFacturacionWeb.Models
{
    public class Factura
    {
        public int Id { get; set; }
        public decimal TotalBruto { get; set; }
        public decimal Impuestos { get; set; }
        public decimal TotalNeto { get; set; }
        public DateTime Fecha { get; set; }

        // Relación con Cliente
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        // Relación con DetalleFactura
        public ICollection<DetalleFactura> Detalles { get; set; }


    }
   

}
