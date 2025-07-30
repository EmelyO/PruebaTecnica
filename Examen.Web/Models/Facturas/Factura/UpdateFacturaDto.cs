using Examen.Web.Models.insurance.FacturaDetalle;

namespace Examen.Web.Models.insurance.Factura
{
    public record UpdateFacturaDto
    {
        public int FacturaId {  get; set; }
        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; }
        public List<UpdateFacturaDetalleDto> Detalles { get; set; } = new();
    }
}
