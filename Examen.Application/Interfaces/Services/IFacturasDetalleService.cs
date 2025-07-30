

using Examen.Application.Dtos;
using Examen.Domain.Base;
using Examen.Domain.Entities;

namespace Examen.Application.Interfaces.Services
{
    public interface IFacturasDetalleService : IBaseService<DetalleFactura, AddFacturaDetalleDto, UpdateFacturaDetalleDto>
    {
        Task<OperationResult<string>> DeleteByFacturaIdAsync(int facturaId);
    }
}
