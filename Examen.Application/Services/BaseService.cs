

using Examen.Application.Interfaces.Repositories;
using Examen.Application.Interfaces.Services;
using Examen.Domain.Base;
using Microsoft.Extensions.Logging;

namespace Examen.Application.Services
{
    public class BaseService<TDto,TAddDto, TUpdateDto, TEntity> : IBaseService<TDto, TAddDto, TUpdateDto> where TEntity : class
    {
        protected readonly IBaseRepository<TEntity> _repository;
        protected readonly ILogger _logger;

        protected BaseService(IBaseRepository<TEntity> repository, ILogger logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<OperationResult<List<TDto>>> GetAllAsync()
        {
            try
            {
                var result = await _repository.GetAllAsync(x => true);
                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Errro añadiendo entidad", typeof(TEntity), result.Message);
                    return OperationResult<List<TDto>>.Failure(result.Message);
                }

                return OperationResult<List<TDto>>.Success("Datos obtenidos", result.Data);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo datos", typeof(TEntity));
                return OperationResult<List<TDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<OperationResult<TDto>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Id Invalido", id);
                    return OperationResult<TDto>.Failure("ID debe ser mayor que cero.");
                }
                var result = await _repository.GetByIdAsync(id);
                if (result is null)
                {
                    return OperationResult<TDto>.Failure(result.Message);
                }
                return OperationResult<TDto>.Success("Datos obtenidos", result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo datos de la entidad con ID", typeof(TEntity), id);
                return OperationResult<TDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<OperationResult<TDto>> AddAsync(TAddDto addDto)
        {
            throw new NotImplementedException("CreateAsync method is not implemented.");
        }

        public async Task<OperationResult<TDto>> UpdateAsync(TUpdateDto updateDto)
        {
            throw new NotImplementedException("UpdateAsync method is not implemented.");
        }

        public async Task<OperationResult<TDto>> DeleteAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Id invalido", id);
                    return OperationResult<TDto>.Failure("ID debe ser mayor que cero.");
                }
                var entityResult = await _repository.GetByIdAsync(id);
                if (!entityResult.IsSuccess || entityResult.Data == null)
                {
                    return OperationResult<TDto>.Failure(entityResult.Message);
                }
                var deleteResult = await _repository.DeleteAsync(entityResult.Data);
                if (!deleteResult.IsSuccess)
                {
                    return OperationResult<TDto>.Failure(deleteResult.Message);
                }
                return OperationResult<TDto>.Success("entidad eliminada correctamente", deleteResult.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error eliminando la tarea con ID {id}");
                return OperationResult<TDto>.Failure($"Error: {ex.Message}");
            }
        }

    }
}
