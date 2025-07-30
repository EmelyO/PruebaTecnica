namespace Examen.Application.Dtos
{
    public record UpdateFacturaDto
    {
        public int FacturaId {  get; set; }
        public int ClienteId { get; set; }
    }
}
