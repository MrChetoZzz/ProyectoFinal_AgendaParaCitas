using Backend.dapper;
using Backend.models;
using Backend.models.dtos.BloqueoAgenda;
using Backend.Repository.BloqueoHorarios;

namespace Backend.services.BloqueosAgenda
{
    public class BloqueosAgendaService: IBloqueosAgendaService
    {
        private readonly IBloqueosAgendaRepository _bloqueosAgendaRepository;

        public BloqueosAgendaService(
            IBloqueosAgendaRepository bloqueosAgendaRepository)
        {
            _bloqueosAgendaRepository = bloqueosAgendaRepository;
        }

        public async Task<DapperResponse> Create(
            CreateBloqueoAgendaDto dto)
        {
            return await _bloqueosAgendaRepository.Create(dto);
        }

        public async Task<IReadOnlyList<BloqueoAgenda>>
            GetByPsicologa(int psicologaId)
        {
            var response =
                await _bloqueosAgendaRepository.GetByPsicologa(psicologaId);

            if (!response.Success ||
                response.Result is not IEnumerable<BloqueoAgenda> bloqueos)
            {
                return Array.Empty<BloqueoAgenda>();
            }

            return bloqueos.ToList();
        }

        public async Task<DapperResponse> Delete(
            int id)
        {
            return await _bloqueosAgendaRepository.Delete(id);
        }
    }
}