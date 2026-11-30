import { useState, useContext } from 'react'
import Calendar from './Calendar'
import AppointmentForm from './AppointmentForm'
import { AppointmentContext } from '../context/AppointmentContext'
import { useDisponibilidad } from '../hooks/useDisponibilidad'

function AgendarPage() {
  const [fecha, setFecha] = useState('')
  const [hora, setHora] = useState('')

  const { citas } = useContext(AppointmentContext)
  const { horarios, bloqueos } = useDisponibilidad()

  const handleDateSelect = (f: string, h: string) => {
    setFecha(f)
    setHora(h)
  }

  return (
    <div className="container">
      <Calendar
        onDateSelect={handleDateSelect}
        citas={citas}
        horarios={horarios}
        bloqueos={bloqueos}
      />
      <AppointmentForm fechaCita={fecha} horaCita={hora} />
    </div>
  )
}

export default AgendarPage