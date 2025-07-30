using Examen.Domain.Base;

namespace Examen.Application.Interfaces.Services
{
    public interface IBaseService<TDto, TAddDto, TUpdateDto>
    {
        Task<OperationResult<List<TDto>>> GetAllAsync();
        Task<OperationResult<TDto>> GetByIdAsync(int id);
        Task<OperationResult<TDto>> AddAsync(TAddDto addDto);
        Task<OperationResult<TDto>> UpdateAsync(TUpdateDto updateDto);
        Task<OperationResult<TDto>> DeleteAsync(int id);
    }
}
