using System.Data;
using Backend.dapper;
using Backend.models;
using Backend.models.dtos.Citas;
using Dapper;

namespace Backend.Repository.Citas
{
    public class CitasRepository : ICitasRepository
    {
        private readonly IDapperService _dapperService;

        private const string ConnectionId =
            "DefaultConnection";

        public CitasRepository(
            IDapperService dapperService)
        {
            _dapperService = dapperService;
        }

        public async Task<DapperResponse> GetAll(
            int? psicologaId,
            DateOnly? fecha,
            string? estado,
            int? pacienteId)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_psicologa_id", psicologaId);
            parametros.Add("p_fecha_cita", fecha);
            parametros.Add("p_estado", estado);
            parametros.Add("p_paciente_id", pacienteId);

            return await _dapperService
                .ExecuteFunctionAsync<Cita>(
                "SELECT * FROM public.usp_citas_get_all(@p_psicologa_id,@p_fecha_cita,@p_estado,@p_paciente_id)",
                parametros,
                ConnectionId,
                true);
        }

        public async Task<DapperResponse> GetById(int id)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_id", id);

            return await _dapperService
                .ExecuteFunctionAsync<Cita>(
                "SELECT * FROM public.usp_citas_get_by_id(@p_id)",
                parametros,
                ConnectionId);
        }

        public async Task<DapperResponse> Create(
            CreateCitaDto dto)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_psicologa_id",
                dto.PsicologaId);

            parametros.Add("p_paciente_id",
                dto.PacienteId);

            parametros.Add("p_fecha_cita",
                dto.FechaCita);

            parametros.Add("p_hora_inicio",
                dto.HoraInicio);

            parametros.Add("p_hora_fin",
                dto.HoraFin);

            parametros.Add("p_estado",
                dto.Estado);

            parametros.Add("p_motivo_consulta",
                dto.MotivoConsulta);

            parametros.Add("p_notas_psicologa",
                dto.NotasPsicologa);

            parametros.Add(
            "p_id",
            dbType: DbType.Int32,
            direction: ParameterDirection.InputOutput);

            return await _dapperService.ExecuteProcedureAsync<Cita>(
                "public.usp_citas_create",
                parametros,
                ConnectionId);
        }

        public async Task<DapperResponse> Update(
            UpdateCitaDto dto)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_id", dto.Id);
            parametros.Add("p_psicologa_id", dto.PsicologaId);
            parametros.Add("p_paciente_id", dto.PacienteId);
            parametros.Add("p_fecha_cita", dto.FechaCita);
            parametros.Add("p_hora_inicio", dto.HoraInicio);
            parametros.Add("p_hora_fin", dto.HoraFin);
            parametros.Add("p_estado", dto.Estado);
            parametros.Add("p_motivo_consulta", dto.MotivoConsulta);
            parametros.Add("p_notas_psicologa", dto.NotasPsicologa);

            return await _dapperService.ExecuteProcedureAsync<Cita>(
                "public.usp_citas_update",
                parametros,
                ConnectionId);
        }

        public async Task<DapperResponse> UpdateEstado(
            UpdateEstadoCitaDto dto)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_id", dto.Id);
            parametros.Add("p_estado", dto.Estado);
            parametros.Add("p_notas_psicologa",
                dto.NotasPsicologa);

            return await _dapperService.ExecuteProcedureAsync<Cita>(
                "public.usp_citas_update_estado",
                parametros,
                ConnectionId);
        }

        public async Task<DapperResponse> Delete(int id)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_id", id);

            return await _dapperService.ExecuteProcedureAsync<Cita>(
                "public.usp_citas_delete",
                parametros,
                ConnectionId);
        }
    }
}