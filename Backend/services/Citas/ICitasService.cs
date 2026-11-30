using Backend.dapper;
using Backend.models;
using Backend.models.dtos.Citas;

namespace Backend.services.Citas
{
    public interface ICitasService
    {
        Task<IReadOnlyList<Cita>> GetAll(
            int? psicologaId,
            DateOnly? fecha,
            string? estado,
            int? pacienteId);

        Task<Cita?> GetById(int id);

        Task<DapperResponse> Create(CreateCitaDto dto);

        Task<DapperResponse> Update(UpdateCitaDto dto);

        Task<DapperResponse> UpdateEstado(
            UpdateEstadoCitaDto dto);

        Task<DapperResponse> Delete(int id);
    }
}