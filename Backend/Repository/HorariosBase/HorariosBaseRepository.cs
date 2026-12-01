using Backend.dapper;
using Backend.models;
using Backend.models.dtos.HorariosBase;
using Dapper;

namespace Backend.Repository.HorariosBase
{
    public class HorariosBaseRepository : IHorariosBaseRepository
    {
        private readonly IDapperService _dapperService;

        private const string ConnectionId = "DefaultConnection";

        public HorariosBaseRepository(
            IDapperService dapperService)
        {
            _dapperService = dapperService;
        }

        public async Task<DapperResponse> Create(
            CreateHorarioBaseDto dto)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_psicologa_id", dto.PsicologaId);
            parametros.Add("p_dia_semana", dto.DiaSemana);
            parametros.Add("p_hora_inicio", dto.HoraInicio);
            parametros.Add("p_hora_fin", dto.HoraFin);
            parametros.Add("p_activo", dto.Activo);
        
            return await _dapperService.ExecuteProcedureAsync<HorarioBase>(
                "public.usp_horarios_base_create",
                parametros,
                ConnectionId);
        }

        public async Task<DapperResponse> GetByPsicologa(
            int psicologaId)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_psicologa_id", psicologaId);

            return await _dapperService
                .ExecuteFunctionAsync<HorarioBase>(
                "SELECT * FROM public.usp_horarios_base_get_by_psicologa(@p_psicologa_id)",
                parametros,
                ConnectionId,
                true);
        }

        public async Task<DapperResponse> Delete(int id)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_id", id);

            return await _dapperService.ExecuteProcedureAsync<HorarioBase>(
                "public.usp_horarios_base_delete",
                parametros,
                ConnectionId);
        }
    }
}