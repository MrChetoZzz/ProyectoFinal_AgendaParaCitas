using Backend.models.dtos;
using Backend.models.dtos.Citas;

namespace Backend.services.GoogleCalendar
{
    public interface IGoogleCalendarService
    {
        Task<string?> CrearEvento(GoogleCalendarEventDto cita);
    }
}