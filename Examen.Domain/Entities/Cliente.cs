

using System.ComponentModel.DataAnnotations;

namespace Examen.Domain.Entities
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }

        public string Nombre { get; set; }

        public string CedulaRnc { get; set; }

        public byte? TipoDocumento { get; set; }
    }
}
