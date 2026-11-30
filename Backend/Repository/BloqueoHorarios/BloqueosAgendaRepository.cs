using Backend.dapper;
using Backend.models;
using Backend.models.dtos.BloqueoAgenda;
using Dapper;

namespace Backend.Repository.BloqueoHorarios
{
    public class BloqueosAgendaRepository : IBloqueosAgendaRepository
    {
        private readonly IDapperService _dapperService;

        private const string ConnectionId = "DefaultConnection";

        public BloqueosAgendaRepository(
            IDapperService dapperService)
        {
            _dapperService = dapperService;
        }

        public async Task<DapperResponse> Create(
            CreateBloqueoAgendaDto dto)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_psicologa_id",
                dto.PsicologaId);

            parametros.Add("p_fecha_inicio",
                dto.FechaInicio);

            parametros.Add("p_fecha_fin",
                dto.FechaFin);

            parametros.Add("p_motivo",
                dto.Motivo);

            return await _dapperService.ExecuteProcedureAsync<BloqueoAgenda>(
                "public.usp_bloqueos_agenda_create",
                parametros,
                ConnectionId);
        }

        public async Task<DapperResponse> GetByPsicologa(
            int psicologaId)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_psicologa_id",
                psicologaId);

            return await _dapperService
               .ExecuteFunctionAsync<BloqueoAgenda>(
                "SELECT * FROM public.usp_bloqueos_agenda_get_by_psicologa(@p_psicologa_id)",
                parametros,
                ConnectionId,
                true);
        }

        public async Task<DapperResponse> Delete(int id)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_id", id);

            return await _dapperService.ExecuteProcedureAsync<BloqueoAgenda>(
                "public.usp_bloqueos_agenda_delete",
                parametros,
                ConnectionId);
        }
    }
}