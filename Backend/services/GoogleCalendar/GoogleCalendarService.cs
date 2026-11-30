using System.Text;
using Backend.models.dtos;
using Backend.models.dtos.Citas;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;

namespace Backend.services.GoogleCalendar
{
    public class GoogleCalendarService : IGoogleCalendarService
    {
        private readonly IConfiguration _configuration;

        public GoogleCalendarService(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string?> CrearEvento(GoogleCalendarEventDto cita)
        {
            var credentialsJson = _configuration["GOOGLE_CREDENTIALS_JSON"];

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(credentialsJson));

            GoogleCredential credential = GoogleCredential.FromStream(stream)
                .CreateScoped(CalendarService.Scope.Calendar);

            var service =
                new CalendarService(
                    new BaseClientService.Initializer
                    {
                        HttpClientInitializer = credential,
                        ApplicationName = "Agenda Psicologica"
                    });

            var fechaInicio =
                DateTime.SpecifyKind(
                    cita.FechaCita.ToDateTime(
                        cita.HoraInicio),
                    DateTimeKind.Local);

            var fechaFin =
                DateTime.SpecifyKind(
                    cita.FechaCita.ToDateTime(
                        cita.HoraFin),
                    DateTimeKind.Local);


            var evento = new Event
            {
                Summary =
                    $"Cita Psicológica con {cita.PsicologaNombre}",

                Description =
                    $"Paciente: {cita.PacienteNombre}\n" +
                    $"Motivo: {cita.MotivoConsulta}",

                Start = new EventDateTime
                {
                    DateTime = fechaInicio.AddHours(6),
                    TimeZone = "America/Monterrey"
                },

                End = new EventDateTime
                {
                    DateTime = fechaFin.AddHours(6),
                    TimeZone = "America/Monterrey"
                }
            };

            var request =
                service.Events.Insert(
                    evento,
                    _configuration["GoogleCalendar:CalendarId"]);

            var createdEvent =
                await request.ExecuteAsync();

            return createdEvent.HtmlLink;
        }
    }
}