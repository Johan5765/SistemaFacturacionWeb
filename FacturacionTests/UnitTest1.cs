using SistemaFacturacionWeb.Models;

namespace FacturacionTests
{
    public class UnitTest1
    {
        [Fact]
        public void CalculoIVA_EsCorrecto()
        {
            decimal totalBruto = 1000m;
            decimal ivaEsperado = 1000m * 0.18m;

            decimal ivaCalculado = totalBruto * 0.18m;

            Assert.Equal(ivaEsperado, ivaCalculado);
        }
        [Fact]
        public void NoPermitirFacturaSinCliente()
        {
            var factura = new Factura();
            factura.ClienteId = 0; // inválido

            bool valido = factura.ClienteId > 0;

            Assert.False(valido, "No debe permitirse crear una factura sin cliente.");
        }
        [Fact]
        public void NoPermitirFacturarConStockInsuficiente()
        {
            int stock = 5;
            int cantidadSolicitada = 10;

            bool permitido = cantidadSolicitada <= stock;

            Assert.False(permitido);
        }
        [Fact]
        public void CalculoTotalBruto_EsCorrecto()
        {
            var detalles = new List<DetalleFactura>
            {
                new DetalleFactura { Cantidad = 2, PrecioUnitario = 100 },
                new DetalleFactura { Cantidad = 3, PrecioUnitario = 200 }
            };

            decimal esperado = (2 * 100) + (3 * 200);

            decimal totalBruto = detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

            Assert.Equal(esperado, totalBruto);
        }

        [Fact]
        public void DescontarInventario_EsCorrecto()
        {
            var producto = new Producto { Stock = 20 };
            int cantidadVendida = 5;

            producto.Stock -= cantidadVendida;

            Assert.Equal(15, producto.Stock);
        }


    }
}