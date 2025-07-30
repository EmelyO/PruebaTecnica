

using System.ComponentModel.DataAnnotations;

namespace Examen.Domain.Entities
{
    public class DetalleFactura
    {
        [Key]
        public int DetalleFacturaId { get; set; }

        public int FacturaId { get; set; }

        public int ProductoId { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

    }
}
