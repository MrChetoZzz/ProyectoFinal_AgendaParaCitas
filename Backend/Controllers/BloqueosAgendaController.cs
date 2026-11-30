using Backend.models.dtos.BloqueoAgenda;
using Backend.services.BloqueosAgenda;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BloqueosAgendaController : ControllerBase
    {
        private readonly IBloqueosAgendaService _bloqueosAgendaService;

        public BloqueosAgendaController(
            IBloqueosAgendaService bloqueosAgendaService)
        {
            _bloqueosAgendaService = bloqueosAgendaService;
        }

        [EnableRateLimiting("ReadPolicy")]
        [HttpGet("/ObtenerBloqueoPorPsicologaId")]
        public async Task<IActionResult> GetByPsicologa(
            int psicologaId)
        {
            var result =
                await _bloqueosAgendaService.GetByPsicologa(psicologaId);

            return Ok(result);
        }
    }
}