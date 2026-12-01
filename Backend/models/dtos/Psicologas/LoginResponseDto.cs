namespace Backend.models.dtos.Psicologas
{
    public class LoginResponseDto
    {
        public int Id { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public string EmailLogin { get; set; } = string.Empty;

        public string Especialidad { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;
    }
}