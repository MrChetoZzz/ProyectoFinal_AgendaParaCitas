import FullCalendar from '@fullcalendar/react'
import timeGridPlugin from '@fullcalendar/timegrid'
import dayGridPlugin from '@fullcalendar/daygrid'
import interactionPlugin from '@fullcalendar/interaction'
import type { DateSelectArg } from '@fullcalendar/core'
import type { AppointmentType } from '../types/AppointmentType'
import type { HorarioBase, Bloqueo } from '../hooks/useDisponibilidad'

type Props = {
  onDateSelect: (fecha: string, hora: string) => void;
  citas: AppointmentType[];
  horarios: HorarioBase[];
  bloqueos: Bloqueo[];
}

function Calendar({ onDateSelect, citas, horarios, bloqueos }: Props) {
  const citasActivas = citas.filter(cita => cita.estado !== 'Cancelada')

  const handleSelect = (info: DateSelectArg) => {
    const fecha = info.startStr.split('T')[0];
    const dateObj = new Date(info.startStr);
    const hora = String(dateObj.getHours()).padStart(2, '0') + ':' + String(dateObj.getMinutes()).padStart(2, '0');

    const inicio = new Date(info.startStr)
    const fin = new Date(info.endStr)
    const bloqueada = bloqueos.some(b =>
      new Date(b.fechaInicio) < fin && new Date(b.fechaFin) > inicio
    )
    if (bloqueada) {
      alert("⚠️ La psicóloga no está disponible en ese horario.");
      return;
    }

    const yaOcupada = citasActivas.some(cita =>
      cita.fecha_cita === fecha && cita.hora_cita.substring(0, 5) === hora
    );
    if (yaOcupada) {
      alert("⚠️ Ese horario ya está ocupado. Por favor, elige otro.");
      return;
    }

    onDateSelect(fecha, hora);
  }

  const eventosOcupados = citasActivas.map(cita => {
    const fechaInicio = new Date(`${cita.fecha_cita}T${cita.hora_cita}:00`)
    fechaInicio.setMinutes(fechaInicio.getMinutes() + 50)

    return {
      title: 'Ocupado',
      start: `${cita.fecha_cita}T${cita.hora_cita}:00`,
      end: fechaInicio.toISOString(),
      backgroundColor: '#a5d6a7',
      borderColor: '#4caf50',
      textColor: '#1b5e20',
      display: 'block'
    }
  })

  const eventosBloqueos = bloqueos.map(b => ({
    title: b.motivo ?? 'No disponible',
    start: b.fechaInicio,
    end: b.fechaFin,
    display: 'background',
    backgroundColor: '#ef9a9a'
  }))

  const horasAtencion = horarios
    .filter(h => h.activo)
    .map(h => ({
      daysOfWeek: [h.diaSemana],
      startTime: h.horaInicio,
      endTime: h.horaFin
    }))
  const hayHorarios = horasAtencion.length > 0

  return (
    <div className="calendar-section" style={{ padding: '20px', background: 'white', borderRadius: '8px' }}>
      <FullCalendar
        plugins={[timeGridPlugin, dayGridPlugin, interactionPlugin]}
        initialView="timeGridWeek"
        slotMinTime="09:00:00"
        slotMaxTime="20:00:00"
        slotDuration="01:00:00"
        locale="es"
        selectable={true}
        select={handleSelect}
        businessHours={hayHorarios ? horasAtencion : true}
        selectConstraint={hayHorarios ? 'businessHours' : undefined}
        events={[...eventosOcupados, ...eventosBloqueos]}
        headerToolbar={{
          left: 'prev,next today',
          center: 'title',
          right: 'dayGridMonth,timeGridWeek,timeGridDay'
        }}
      />
    </div>
  )
}

export default Calendar