

namespace Examen.Web.Models.insurance.FacturaDetalle
{
    public record AddFacturaDetalleDto
    {
        public int FacturaId { get; set; }
        public int ProductoId { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }
    }
}
