using Backend.dapper;
using Backend.models;
using Backend.models.dtos.Pacientes;
using Backend.Repository.Pacientes;

namespace Backend.services.Pacientes
{
    public class PacientesService : IPacientesService
    {
        private readonly IPacientesRepository _pacientesRepository;

        public PacientesService(
            IPacientesRepository pacientesRepository)
        {
            _pacientesRepository = pacientesRepository;
        }

        public async Task<IReadOnlyList<Paciente>> GetAll(
            string? busqueda)
        {
            DapperResponse response =
                await _pacientesRepository.GetAll(busqueda);

            if (!response.Success)
            {
                return Array.Empty<Paciente>();
            }

            return response.Result is IEnumerable<Paciente> pacientes
                ? pacientes.ToList()
                : Array.Empty<Paciente>();
        }

        public async Task<Paciente?> GetById(int id)
        {
            DapperResponse response =
                await _pacientesRepository.GetById(id);

            if (!response.Success)
            {
                return null;
            }

            return response.Result as Paciente;
        }

        public async Task<DapperResponse> Create(
            CreatePacienteDto dto)
        {
            return await _pacientesRepository.Create(dto);
        }

        public async Task<DapperResponse> ObtenerOCrear(
            CreatePacienteDto dto)
        {
            var response =
                await _pacientesRepository.ObtenerOCrear(dto);

            if (response.Success
                && response.Result != null)
            {
                var pacienteResponse =
                    await _pacientesRepository.GetById(
                        Convert.ToInt32(response.Result));

                return pacienteResponse;
            }

            return response;
        }

        public async Task<DapperResponse> Update(
            UpdatePacienteDto dto)
        {
            return await _pacientesRepository.Update(dto);
        }

        public async Task<DapperResponse> Delete(
            int id)
        {
            return await _pacientesRepository.Delete(id);
        }
    }
}