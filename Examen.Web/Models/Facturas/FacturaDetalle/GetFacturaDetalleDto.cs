using System.Text.Json.Serialization;

namespace Examen.Web.Models.insurance.FacturaDetalle
{

    public class GetFacturaDetalleDto
    {
        [JsonPropertyName("detalleFacturaId")]
        public int DetalleFacturaId { get; set; }

        [JsonPropertyName("facturaId")]
        public int FacturaId { get; set; }

        [JsonPropertyName("productoId")]
        public int ProductoId { get; set; }

        [JsonPropertyName("cantidad")]
        public int Cantidad { get; set; }

        [JsonPropertyName("precioUnitario")]
        public decimal PrecioUnitario { get; set; }
    }

}