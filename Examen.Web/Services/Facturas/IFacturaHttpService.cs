using Examen.Web.Models;
using Examen.Web.Models.insurance.Factura;
using Examen.Web.Models.insurance.FacturaDetalle;

namespace Examen.Web.Services.insurance
{
    public interface IFacturaHttpService
    {
        Task<OperationResult> GetAllAsync();
        Task<OperationResult> GetByIdAsync(int id);
        Task<OperationResult> AddAsync(AddFacturaDto addDto);
        Task<OperationResult> UpdateAsync(GetFacturaDto model);
        Task<OperationResult> DeleteAsync(int id);
    }
}
