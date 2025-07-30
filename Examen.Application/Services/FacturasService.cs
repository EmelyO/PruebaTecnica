

using Examen.Application.Dtos;
using Examen.Application.Extentions;
using Examen.Application.Interfaces.Repositories;
using Examen.Application.Interfaces.Services;
using Examen.Domain.Base;
using Examen.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Examen.Application.Services
{
    public class FacturasService: BaseService<Factura, AddFacturaDto, UpdateFacturaDto, Factura>, IFacturasService
    {
        private readonly IFacturasRepository _facturasRepository;
        private readonly ILogger<FacturasService> _logger;

        public FacturasService(IFacturasRepository facturasRepository, ILogger<FacturasService> logger)
            : base(facturasRepository, logger)
        {
            _facturasRepository = facturasRepository;
            _logger = logger;
        }

        public async Task<OperationResult<Factura>> AddAsync(AddFacturaDto addFacturaDto)
        {
            try
            {
                var factura = addFacturaDto.ToFacturasFromAddDto();
                var result = await _facturasRepository.AddAsync(factura);
                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Error añadiendo la factura ", result.Message);
                    return OperationResult<Factura>.Failure(result.Message);
                }
                return OperationResult<Factura>.Success("Factura agregada correctamente", result.Data);    
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error añadiendo Factura");
                return OperationResult<Factura>.Failure($"Error: {ex.Message}");
            }

        }

        public async Task<OperationResult<Factura>> UpdateAsync(UpdateFacturaDto updateFacturaDto)
        {
            try
            {
                var result = await _facturasRepository.UpdateAsync(updateFacturaDto.ToFacturasFromUpdateDto());
                if (result.IsSuccess)
                {
                    _logger.LogInformation("Factura actualizado correctamente");
                    return OperationResult<Factura>.Success("Factura actualizado correctamente", result.Data);
                }
                else
                {
                    _logger.LogWarning("Error actualizando factura", result.Message);
                    return OperationResult<Factura>.Failure(result.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando factura");
                return OperationResult<Factura>.Failure($"Error: {ex.Message}");
            }
        }
    }
}
