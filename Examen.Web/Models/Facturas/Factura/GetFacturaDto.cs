using Examen.Web.Models.insurance.FacturaDetalle;
using System.Text.Json.Serialization;

namespace Examen.Web.Models.insurance.Factura
{
    public record GetFacturaDto
    {
        [JsonPropertyName("facturaId")]
        public int FacturaId { get; set; }

        [JsonPropertyName("clienteId")]
        public int ClienteId { get; set; }

        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }
        public List<GetFacturaDetalleDto> Detalles { get; set; } = new();

    }
}
