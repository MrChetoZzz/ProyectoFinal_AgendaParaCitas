namespace Backend.models.dtos
{
    public class GoogleCalendarEventDto
    {
        public string PacienteNombre { get; set; } = string.Empty;

        public string PacienteEmail { get; set; } = string.Empty;

        public string PsicologaNombre { get; set; } = string.Empty;

        public DateOnly FechaCita { get; set; }

        public TimeOnly HoraInicio { get; set; }

        public TimeOnly HoraFin { get; set; }

        public string? MotivoConsulta { get; set; }
    }
}