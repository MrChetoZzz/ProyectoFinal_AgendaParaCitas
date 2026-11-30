using Backend.dapper;
using Backend.models.dtos.HorariosBase;

namespace Backend.Repository.HorariosBase
{
    public interface IHorariosBaseRepository
    {
        Task<DapperResponse> Create(
            CreateHorarioBaseDto dto);

        Task<DapperResponse> GetByPsicologa(
            int psicologaId);

        Task<DapperResponse> Delete(int id);
    }
}