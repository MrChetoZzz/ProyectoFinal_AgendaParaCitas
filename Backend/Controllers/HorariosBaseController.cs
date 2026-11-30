using Backend.models.dtos.HorariosBase;
using Backend.services.HorariosBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HorariosBaseController : ControllerBase
    {
        private readonly IHorariosBaseService _horariosBaseService;

        public HorariosBaseController(
            IHorariosBaseService horariosBaseService)
        {
            _horariosBaseService = horariosBaseService;
        }

        [EnableRateLimiting("ReadPolicy")]
        [HttpGet("/ObtenerHorarioPorPsicologaId")]
        public async Task<IActionResult> GetByPsicologa(
            int psicologaId)
        {
            var result =
                await _horariosBaseService.GetByPsicologa(psicologaId);

            return Ok(result);
        }
    }
}