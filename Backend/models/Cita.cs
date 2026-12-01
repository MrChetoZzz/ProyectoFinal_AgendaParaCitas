using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.models
{
    public class Cita
    {
        public int Id { get; set; }

        public int PsicologaId { get; set; }

        public int PacienteId { get; set; }

        public DateOnly FechaCita { get; set; }

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFin { get; set; }

        public string Estado { get; set; } = string.Empty;

        public string? MotivoConsulta { get; set; }

        public string? NotasPsicologa { get; set; }

        public DateTime CreadoEn { get; set; }

        public DateTime ActualizadoEn { get; set; }

        public string? PsicologaNombre { get; set; }

        public string? PsicologaEspecialidad { get; set; }

        public string? PacienteNombre { get; set; }

        public string? PacienteTelefono { get; set; }

        public string? PacienteEmail { get; set; }
    }
}