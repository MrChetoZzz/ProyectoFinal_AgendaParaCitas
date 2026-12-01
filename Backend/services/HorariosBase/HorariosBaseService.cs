using Backend.dapper;
using Backend.models;
using Backend.models.dtos.HorariosBase;
using Backend.Repository.HorariosBase;

namespace Backend.services.HorariosBase
{
    public class HorariosBaseService: IHorariosBaseService
    {
        private readonly IHorariosBaseRepository _horariosBaseRepository;

        public HorariosBaseService(
            IHorariosBaseRepository horariosBaseRepository)
        {
            _horariosBaseRepository = horariosBaseRepository;
        }

        public async Task<DapperResponse> Create(
            CreateHorarioBaseDto dto)
        {
            return await _horariosBaseRepository.Create(dto);
        }

        public async Task<IReadOnlyList<HorarioBase>>
            GetByPsicologa(int psicologaId)
        {
            var response =
                await _horariosBaseRepository.GetByPsicologa(psicologaId);

            if (!response.Success ||
                response.Result is not IEnumerable<HorarioBase> horarios)
            {
                return Array.Empty<HorarioBase>();
            }

            return horarios.ToList();
        }

        public async Task<DapperResponse> Delete(
            int id)
        {
            return await _horariosBaseRepository.Delete(id);
        }
    }
}