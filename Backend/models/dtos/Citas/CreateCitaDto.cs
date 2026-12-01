namespace Backend.models.dtos.Citas
{
    public class CreateCitaDto
    {
        public int PsicologaId { get; set; }

        public int PacienteId { get; set; }

        public DateOnly FechaCita { get; set; }

        public TimeOnly HoraInicio { get; set; }

        public TimeOnly? HoraFin { get; set; }

        public string Estado { get; set; } = "Pendiente";

        public string? MotivoConsulta { get; set; }

        public string? NotasPsicologa { get; set; }
    }
}