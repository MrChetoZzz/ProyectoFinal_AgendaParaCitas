namespace Backend.models.dtos.HorariosBase
{
    public class HorarioBaseDto
    {
        public int Id { get; set; }

        public int PsicologaId { get; set; }

        public short DiaSemana { get; set; }

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFin { get; set; }

        public bool Activo { get; set; }
    }
}