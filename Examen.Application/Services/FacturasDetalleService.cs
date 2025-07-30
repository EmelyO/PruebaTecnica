
using Examen.Application.Dtos;
using Examen.Application.Extentions;
using Examen.Application.Interfaces.Repositories;
using Examen.Application.Interfaces.Services;
using Examen.Domain.Base;
using Examen.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Examen.Application.Services
{
    public class FacturasDetalleService : BaseService<DetalleFactura, AddFacturaDetalleDto, UpdateFacturaDetalleDto, DetalleFactura>, IFacturasDetalleService
    {
        private readonly ILogger<FacturasDetalleService> _logger;
        private readonly IFacturasDetalleRepository _facturasDetalleRepository;

        public FacturasDetalleService(IFacturasDetalleRepository facturasDetalleRepository, ILogger<FacturasDetalleService> logger)
            : base(facturasDetalleRepository, logger)
        {
            _facturasDetalleRepository = facturasDetalleRepository;
            _logger = logger;
        }

        public async Task<OperationResult<string>> DeleteByFacturaIdAsync(int facturaId)
        {
            try
            {
                var detalles = await _repository.GetAllAsync(x => x.FacturaId == facturaId);
                if (!detalles.IsSuccess)
                {
                    return OperationResult<string>.Failure("No se pudieron obtener los detalles.");
                }

                foreach (var detalle in detalles.Data)
                {
                    await _repository.DeleteAsync(detalle);
                }

                return OperationResult<string>.Success("Detalles eliminados");
            }
            catch (Exception ex)
            {
                return OperationResult<string>.Failure("Error eliminando detalles: " + ex.Message);
            }
        }

        public async Task<OperationResult<DetalleFactura>> AddAsync(AddFacturaDetalleDto addFacturaDetalleDto)
        {
            try
            {
                var facturasDetalle = addFacturaDetalleDto.ToFacturasDetalleFromAddDto();
                var result = await _facturasDetalleRepository.AddAsync(facturasDetalle);
                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Error añadiendo entidad", result.Message);
                    return OperationResult<DetalleFactura>.Failure(result.Message);
                }
                return OperationResult<DetalleFactura>.Success("FacturaDetalle añadido correctamente", result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error añadiendo FacturaDetalle");
                return OperationResult<DetalleFactura>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<OperationResult<DetalleFactura>> UpdateAsync(UpdateFacturaDetalleDto updateFacturaDetalleDto)
        {
            try
            {

                var resul = await _facturasDetalleRepository.UpdateAsync(updateFacturaDetalleDto.ToFacturasDetalleFromUpdateDto());
                if (resul.IsSuccess)
                {
                    _logger.LogInformation("Factura Detalle actualizada correctamente");
                    return OperationResult<DetalleFactura>.Success("FacturaDetalle actualizado correctamente", resul.Data);
                }
                else
                {
                    _logger.LogWarning("Error actualizando FacturaDetalle", resul.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando factura");
                return OperationResult<DetalleFactura>.Failure($"Error: {ex.Message}");
            }
            return OperationResult<DetalleFactura>.Failure("Error actualizando factura");
        }
    }
}
