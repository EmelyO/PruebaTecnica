

namespace Examen.Application.Dtos
{
    public record AddFacturaDto
    {

        public int ClienteId { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
