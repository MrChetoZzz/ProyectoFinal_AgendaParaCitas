using Backend.dapper;
using Backend.models;
using Backend.models.dtos.BloqueoAgenda;

namespace Backend.services.BloqueosAgenda
{
    public interface IBloqueosAgendaService
    {
        Task<DapperResponse> Create(
            CreateBloqueoAgendaDto dto);

        Task<IReadOnlyList<BloqueoAgenda>>
            GetByPsicologa(int psicologaId);

        Task<DapperResponse> Delete(int id);
    }
}