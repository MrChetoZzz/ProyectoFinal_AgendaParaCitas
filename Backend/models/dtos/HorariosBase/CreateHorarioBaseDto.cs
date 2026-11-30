namespace Backend.models.dtos.HorariosBase
{
    public class CreateHorarioBaseDto
    {
        public int PsicologaId { get; set; }

        public short DiaSemana { get; set; }

        public TimeOnly HoraInicio { get; set; }

        public TimeOnly HoraFin { get; set; }

        public bool Activo { get; set; } = true;
    }
}