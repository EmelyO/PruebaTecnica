using Examen.Application.Dtos;
using Examen.Domain.Entities;

namespace Examen.Application.Extentions
{
    public static class FacturasDetalleExtention
    {
        public static DetalleFactura ToFacturasDetalleFromAddDto(this AddFacturaDetalleDto addFacturaDetalleDto)
        {
            return new DetalleFactura
            {
                FacturaId = addFacturaDetalleDto.FacturaId,
                ProductoId = addFacturaDetalleDto.ProductoId,
                Cantidad = addFacturaDetalleDto.Cantidad,
                PrecioUnitario = addFacturaDetalleDto.PrecioUnitario
            };
        }

        public static DetalleFactura ToFacturasDetalleFromUpdateDto(this UpdateFacturaDetalleDto updateFacturaDetalleDto)
        {
            return new DetalleFactura {
                DetalleFacturaId = updateFacturaDetalleDto.DetalleFacturaId,
                FacturaId = updateFacturaDetalleDto.FacturaId,
                ProductoId = updateFacturaDetalleDto.ProductoId,
                Cantidad = updateFacturaDetalleDto.Cantidad,
                PrecioUnitario = updateFacturaDetalleDto.PrecioUnitario
            };
        }
    }
}
