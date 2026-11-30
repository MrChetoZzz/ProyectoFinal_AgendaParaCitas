using Backend.dapper;
using Backend.models;
using Backend.models.dtos.HorariosBase;

namespace Backend.services.HorariosBase
{
    public interface IHorariosBaseService
    {
        Task<DapperResponse> Create(
            CreateHorarioBaseDto dto);

        Task<IReadOnlyList<HorarioBase>> GetByPsicologa(
            int psicologaId);

        Task<DapperResponse> Delete(int id);
    }
}