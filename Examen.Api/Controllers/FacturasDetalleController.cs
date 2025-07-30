using Examen.Application.Dtos;
using Examen.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;


namespace Examen.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturasDetalleController : ControllerBase
    {
        private readonly IFacturasDetalleService _facturasDetalleService;

        public FacturasDetalleController(IFacturasDetalleService facturasDetalleService)
        {
            _facturasDetalleService = facturasDetalleService;
        }
        // GET: api/<FacturasDetalleController>
        [HttpGet("GetFacturasDetalle")]
        public async Task<IActionResult> Get()
        {
            var result = await _facturasDetalleService.GetAllAsync();
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        // GET api/<FacturasDetalleController>/5
        [HttpGet("GetByID{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _facturasDetalleService.GetByIdAsync(id);
            if (!result.IsSuccess)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        // POST api/<FacturasDetalleController>
        [HttpPost("SaveFacturasDetalle")]
        public async Task<IActionResult> Post([FromBody] AddFacturaDetalleDto addFacturaDetalleDto)
        {
            var result = await _facturasDetalleService.AddAsync(addFacturaDetalleDto);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        // PUT api/<FacturasDetalleController>/5
        [HttpPut("ModifyFacturasDetalle{id}")]
        public async Task<IActionResult> Put ([FromBody] UpdateFacturaDetalleDto updateFacturaDetalleDto)
        {
            var result = await _facturasDetalleService.UpdateAsync(updateFacturaDetalleDto);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        // DELETE api/<FacturasDetalleController>/5
        [HttpDelete("DeleteFacturaDetalle{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _facturasDetalleService.DeleteAsync(id);
            if (!result.IsSuccess)
            {
                return NotFound(result);
            }
            return Ok(result);
        }
    }
}
