using Examen.Web.Models;
using Examen.Web.Models.insurance.FacturaDetalle;

namespace Examen.Web.Services.insurance
{
    public interface IFacturaDetalleHttpService
    {
        Task<OperationResult> GetAllAsync();
        Task<OperationResult> GetByFacturaIdAsync(int facturaId);
        Task<OperationResult> AddAsync(AddFacturaDetalleDto addDetalleDto);
        Task<OperationResult> UpdateAsync(UpdateFacturaDetalleDto updateDetalleDto);
        Task<OperationResult> DeleteByFacturaIdAsync(int facturaId);
    }
}
