namespace Backend.models.dtos.BloqueoAgenda
{
    public class CreateBloqueoAgendaDto
    {
        public int PsicologaId { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public string? Motivo { get; set; }
    }
}