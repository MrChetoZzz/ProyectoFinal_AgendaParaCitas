namespace Backend.models.dtos.Citas
{
    public class UpdateEstadoCitaDto
    {
        public int Id { get; set; }

        public string Estado { get; set; } = string.Empty;

        public string? NotasPsicologa { get; set; }
    }
}