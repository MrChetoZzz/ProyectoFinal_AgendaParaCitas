using Backend.dapper;
using Backend.models;
using Backend.models.dtos;
using Backend.models.dtos.Citas;
using Backend.Repository.Citas;
using Backend.services.GoogleCalendar;

namespace Backend.services.Citas
{
    public class CitasService : ICitasService
    {
        private readonly ICitasRepository _citasRepository;
        private readonly IGoogleCalendarService _googleCalendarService;

        public CitasService(
            ICitasRepository citasRepository, IGoogleCalendarService googleCalendarService)
        {
            _citasRepository = citasRepository;
            _googleCalendarService = googleCalendarService;
        }

        public async Task<IReadOnlyList<Cita>> GetAll(
            int? psicologaId,
            DateOnly? fecha,
            string? estado,
            int? pacienteId)
        {
            DapperResponse response =
                await _citasRepository.GetAll(
                    psicologaId,
                    fecha,
                    estado,
                    pacienteId);

            if (!response.Success ||
                response.Result is not IEnumerable<Cita> citas)
            {
                return Array.Empty<Cita>();
            }

            return citas.ToList();
        }

        public async Task<Cita?> GetById(
            int id)
        {
            DapperResponse response =
                await _citasRepository.GetById(id);

            if (!response.Success)
            {
                return null;
            }

            return response.Result as Cita;
        }

        public async Task<DapperResponse> Create(CreateCitaDto dto)
        {
            var response =
                await _citasRepository.Create(dto);

            if (response.Success && response.Result != null)
            {
                try
                {
                    var citaResponse = await _citasRepository.GetById(Convert.ToInt32(response.Result));

                    if (citaResponse.Success && citaResponse.Result != null)
                    {
                        Cita cita =
                            (Cita)citaResponse.Result;

                        var evento =
                            new GoogleCalendarEventDto
                            {
                                PacienteNombre =
                                    cita.PacienteNombre ?? string.Empty,

                                PacienteEmail =
                                    cita.PacienteEmail ?? string.Empty,

                                PsicologaNombre =
                                    cita.PsicologaNombre ?? string.Empty,

                                FechaCita =
                                    cita.FechaCita,

                                HoraInicio =
                                    TimeOnly.FromTimeSpan(
                                        cita.HoraInicio),

                                HoraFin =
                                    TimeOnly.FromTimeSpan(
                                        cita.HoraFin),

                                MotivoConsulta =
                                    cita.MotivoConsulta
                            };

                        await _googleCalendarService
                            .CrearEvento(evento);
                    }
                }
                catch (Exception ex)
                {
                    response.InnerException =
                        $"Google Calendar: {ex.Message}";
                }
            }

            return response;
        }

        public async Task<DapperResponse> Update(
            UpdateCitaDto dto)
        {
            return await _citasRepository.Update(dto);
        }

        public async Task<DapperResponse> UpdateEstado(
            UpdateEstadoCitaDto dto)
        {
            return await _citasRepository.UpdateEstado(dto);
        }

        public async Task<DapperResponse> Delete(
            int id)
        {
            return await _citasRepository.Delete(id);
        }
    }
}