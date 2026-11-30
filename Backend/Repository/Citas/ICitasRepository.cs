using Backend.dapper;
using Backend.models.dtos.Citas;

namespace Backend.Repository.Citas
{
    public interface ICitasRepository
    {
        Task<DapperResponse> GetAll(
            int? psicologaId,
            DateOnly? fecha,
            string? estado,
            int? pacienteId);

        Task<DapperResponse> GetById(int id);

        Task<DapperResponse> Create(
            CreateCitaDto dto);

        Task<DapperResponse> Update(
            UpdateCitaDto dto);

        Task<DapperResponse> UpdateEstado(
            UpdateEstadoCitaDto dto);

        Task<DapperResponse> Delete(int id);
    }
}