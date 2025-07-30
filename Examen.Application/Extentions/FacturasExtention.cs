

using Examen.Application.Dtos;
using Examen.Domain.Entities;

namespace Examen.Application.Extentions
{
    public static class FacturasExtention
    {
        public static Factura ToFacturasFromAddDto (this AddFacturaDto facturasAddDto)
        {
            return new Factura
            {
                ClienteId = facturasAddDto.ClienteId,
                Fecha = facturasAddDto.Fecha
            };
        }

        public static Factura ToFacturasFromUpdateDto (this UpdateFacturaDto facturasUpdateDto)
        {
            return new Factura {
                FacturaId = facturasUpdateDto.FacturaId,
                ClienteId = facturasUpdateDto.ClienteId,
            };
        }
    }
}
