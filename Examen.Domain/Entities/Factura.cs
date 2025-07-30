

using System.ComponentModel.DataAnnotations;

namespace Examen.Domain.Entities
{
    public class Factura
    {
        [Key]
        public int FacturaId { get; set; }

        public int ClienteId { get; set; }

        public DateTime Fecha { get; set; }
    }
}
