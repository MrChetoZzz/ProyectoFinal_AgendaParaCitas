using Backend.models.dtos.Pacientes;
using Backend.services.Pacientes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly IPacientesService _service;

        public PacientesController(
            IPacientesService service)
        {
            _service = service;
        }

        [EnableRateLimiting("ReadPolicy")]
        [HttpGet("/ObtenerPacientes")]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? busqueda)
        {
            var result =
                await _service.GetAll(busqueda);

            return Ok(result);
        }

        [EnableRateLimiting("ReadPolicy")]
        [HttpGet("/ObtenerPacientePorId")]
        public async Task<IActionResult> GetById(
            int id)
        {
            var result =
                await _service.GetById(id);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [EnableRateLimiting("WritePolicy")]
        [HttpPost("/CrearPaciente")]
        public async Task<IActionResult> Create(
            [FromBody] CreatePacienteDto dto)
        {
            var result =
                await _service.Create(dto);

            return Ok(result);
        }

        [EnableRateLimiting("WritePolicy")]
        [HttpPost("/ObtenerOCrearPaciente")]
        public async Task<IActionResult> ObtenerOCrear(
            [FromBody] CreatePacienteDto dto)
        {
            var result =
                await _service.ObtenerOCrear(dto);

            return Ok(result);
        }

        [EnableRateLimiting("WritePolicy")]
        [HttpPut("/ActualizarPaciente")]
        public async Task<IActionResult> Update(
            [FromBody] UpdatePacienteDto dto)
        {
            var result =
                await _service.Update(dto);

            return Ok(result);
        }

        [EnableRateLimiting("WritePolicy")]
        [HttpDelete("/EliminarPaciente")]
        public async Task<IActionResult> Delete(
            int id)
        {
            var result =
                await _service.Delete(id);

            return Ok(result);
        }
    }
}