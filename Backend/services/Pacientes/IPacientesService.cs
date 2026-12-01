using Backend.dapper;
using Backend.models;
using Backend.models.dtos.Pacientes;

namespace Backend.services.Pacientes
{
    public interface IPacientesService
    {
        Task<IReadOnlyList<Paciente>> GetAll(string? busqueda);

        Task<Paciente?> GetById(int id);

        Task<DapperResponse> Create(CreatePacienteDto dto);

        Task<DapperResponse> ObtenerOCrear(CreatePacienteDto dto);

        Task<DapperResponse> Update(UpdatePacienteDto dto);

        Task<DapperResponse> Delete(int id);
    }
}