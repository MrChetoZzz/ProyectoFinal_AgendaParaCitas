using Backend.dapper;
using Backend.models;
using Backend.models.dtos.Psicologas;
using Dapper;

namespace Backend.Repository.Psicologas
{
    public class PsicologasRepository : IPsicologasRepository
    {
        private readonly IDapperService _dapperService;
        private const string ConnectionId = "DefaultConnection";

        public PsicologasRepository(
            IDapperService dapperService)
        {
            _dapperService = dapperService;
        }

        public async Task<DapperResponse> GetById(int id)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_id", id);

            return await _dapperService.ExecuteFunctionAsync<Psicologa>(
                "SELECT * FROM public.usp_psicologas_get_by_id(@p_id)",
                parametros,
                ConnectionId);
        }

        public async Task<DapperResponse> GetLogin(string email)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_email_login", email);

            return await _dapperService.ExecuteFunctionAsync<LoginPsicologaDto>(
                "SELECT * FROM public.usp_psicologas_get_login(@p_email_login)",
                parametros,
                ConnectionId);
        }

        public async Task<DapperResponse> Update(
            UpdatePsicologaDto dto)
        {
            var parametros = new DynamicParameters();

            parametros.Add("p_id", dto.Id);
            parametros.Add("p_nombre_completo", dto.NombreCompleto);
            parametros.Add("p_especialidad", dto.Especialidad);
            parametros.Add("p_cedula_profesional", dto.CedulaProfesional);
            parametros.Add("p_biografia", dto.Biografia);
            parametros.Add("p_telefono_contacto", dto.TelefonoContacto);
            parametros.Add("p_direccion_consultorio", dto.DireccionConsultorio);
            parametros.Add("p_foto_url", dto.FotoUrl);
            parametros.Add("p_duracion_sesion_min", dto.DuracionSesionMin);

            return await _dapperService.ExecuteProcedureAsync<Psicologa>(
                "public.usp_psicologas_update",
                parametros,
                ConnectionId);
        }
    }
}