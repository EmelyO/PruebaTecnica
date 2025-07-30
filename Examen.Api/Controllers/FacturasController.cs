using Examen.Application.Dtos;
using Examen.Application.Interfaces.Services;
using Examen.Application.Services;
using Microsoft.AspNetCore.Mvc;


namespace Examen.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturasController : ControllerBase
    {
        private readonly IFacturasService _facturasService;
        private readonly IFacturasDetalleService _facturaDetalleService;

        public FacturasController(IFacturasService facturasService, IFacturasDetalleService facturasDetalleService)
        {
            _facturasService = facturasService;
            _facturaDetalleService = facturasDetalleService;
        }
        // GET: api/<FacturasController>
        [HttpGet("GetFacturas")]
        public async Task<IActionResult> Get()
        {
            var result = await _facturasService.GetAllAsync();
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result.Data);
        }

        // GET api/<FacturasController>/5
        [HttpGet("GetByID{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _facturasService.GetByIdAsync(id);
            if (!result.IsSuccess)
            {
                return NotFound(result.Message);
            }
            return Ok(result);
        }

        // POST api/<FacturasController>
        [HttpPost("SaveFacturasDetalle")]
        public async Task<IActionResult> Post([FromBody] AddFacturaDto addFacturaDto)
        {
            var result = await _facturasService.AddAsync(addFacturaDto);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        // PUT api/<FacturasController>/5
        [HttpPut("ModifyFacturas{id}")]
        public async Task<IActionResult> Put([FromBody] UpdateFacturaDto updateFacturaDto)
        {
            var result = await _facturasService.UpdateAsync(updateFacturaDto);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpDelete("DeleteFacturas{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var detallesResult = await _facturaDetalleService.DeleteByFacturaIdAsync(id);

            if (!detallesResult.IsSuccess)
            {
                return BadRequest("No se pudieron eliminar los detalles de la factura.");
            }

            var result = await _facturasService.DeleteAsync(id);

            if (!result.IsSuccess)
            {
                return NotFound(result.Message);
            }

            return Ok(result);
        }

    }
}
