using Backend.dapper;
using Backend.models.dtos.BloqueoAgenda;

namespace Backend.Repository.BloqueoHorarios
{
    public interface IBloqueosAgendaRepository
    {
        Task<DapperResponse> Create(
            CreateBloqueoAgendaDto dto);

        Task<DapperResponse> GetByPsicologa(
            int psicologaId);

        Task<DapperResponse> Delete(int id);
    }
}