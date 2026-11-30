namespace Backend.models.dtos.Psicologas
{
    public class UpdatePsicologaDto
    {
        public int Id { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public string Especialidad { get; set; } = string.Empty;

        public string CedulaProfesional { get; set; } = string.Empty;

        public string? Biografia { get; set; }

        public string TelefonoContacto { get; set; } = string.Empty;

        public string DireccionConsultorio { get; set; } = string.Empty;

        public string? FotoUrl { get; set; }

        public int DuracionSesionMin { get; set; }
    }
}