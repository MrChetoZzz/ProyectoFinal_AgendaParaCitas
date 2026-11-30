using Backend.models.dtos.Citas;
using Backend.services.Citas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitasController : ControllerBase
    {
        private readonly ICitasService _citasService;

        public CitasController(ICitasService citasService)
        {
            _citasService = citasService;
        }

        [EnableRateLimiting("ReadPolicy")]
        [HttpGet("/ObtenerCitas")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? psicologaId,
            [FromQuery] DateOnly? fecha,
            [FromQuery] string? estado,
            [FromQuery] int? pacienteId)
        {
            var result = await _citasService.GetAll(
                psicologaId,
                fecha,
                estado,
                pacienteId);

            return Ok(result);
        }

        [EnableRateLimiting("ReadPolicy")]
        [HttpGet("/ObtenerCitaPorId")]
        public async Task<IActionResult> GetById(
            int id)
        {
            var result =
                await _citasService.GetById(id);

            return Ok(result);
        }

        [EnableRateLimiting("WritePolicy")]
        [HttpPost("/CrearCita")]
        public async Task<IActionResult> Create(
            CreateCitaDto dto)
        {
            var result =
                await _citasService.Create(dto);

            return Ok(result);
        }

        [EnableRateLimiting("WritePolicy")]
        [HttpPut("/ActualizarCita")]
        public async Task<IActionResult> Update(
            UpdateCitaDto dto)
        {
            var result =
                await _citasService.Update(dto);

            return Ok(result);
        }

        [EnableRateLimiting("WritePolicy")]
        [HttpPatch("/ActualizarEstadoCita")]
        public async Task<IActionResult> UpdateEstado(
            UpdateEstadoCitaDto dto)
        {
            var result =
                await _citasService.UpdateEstado(dto);

            return Ok(result);
        }

        [EnableRateLimiting("WritePolicy")]
        [HttpDelete("/EliminarCita")]
        public async Task<IActionResult> Delete(
            int id)
        {
            var result =
                await _citasService.Delete(id);

            return Ok(result);
        }
    }
}