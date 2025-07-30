

using Examen.Web.Models.insurance.FacturaDetalle;

namespace Examen.Web.Models.insurance.Factura
{
    public record AddFacturaDto
    {

        public int ClienteId { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;
        public List<AddFacturaDetalleDto> Detalles { get; set; } = new();

    }
}
