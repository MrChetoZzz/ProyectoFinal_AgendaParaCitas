import { useEffect, useState } from 'react'
import type { AppointmentType } from '../types/AppointmentType'
import { API_URL, PSICOLOGA_ID } from '../config'

type CitaApi = {
  id: number
  pacienteId: number
  pacienteNombre: string | null
  pacienteTelefono: string | null
  pacienteEmail: string | null
  motivoConsulta: string | null
  fechaCita: string
  horaInicio: string | null
  estado: string
  notasPsicologa: string | null
}

export const useAppointments = () => {
  const [citas, setCitas] = useState<AppointmentType[]>([])
  const [isLoading, setIsLoading] = useState<boolean>(true)
  const [error, setError] = useState<string | null>(null)

  const fetchCitas = async () => {
    setIsLoading(true)
    try {
      const response = await fetch(`${API_URL}/ObtenerCitas`)
      if (!response.ok) throw new Error('Error al cargar citas')

      const data = await response.json()

      const citasTraducidas = data.map((cita: CitaApi) => ({
        id_cita: cita.id,
        nombre_paciente: cita.pacienteNombre || 'Paciente',
        numero_telefono: cita.pacienteTelefono || 'Sin teléfono',
        email: cita.pacienteEmail || 'Sin correo',
        edad: 0,
        categoria: cita.motivoConsulta || 'General',
        fecha_cita: cita.fechaCita,
        hora_cita: cita.horaInicio ? cita.horaInicio.substring(0, 5) : '00:00',
        id_paciente: cita.pacienteId,
        estado: cita.estado,
        notas: cita.notasPsicologa ?? ''
      }))

      setCitas(citasTraducidas)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error desconocido')
    } finally {
      setIsLoading(false)
    }
  }

  const addCita = async (nuevaCita: Omit<AppointmentType, 'id_cita'>) => {
    try {
      const bodyPaciente = {
        nombreCompleto: nuevaCita.nombre_paciente,
        telefono: nuevaCita.numero_telefono,
        email: nuevaCita.email
      }

      const resPaciente = await fetch(`${API_URL}/ObtenerOCrearPaciente`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(bodyPaciente)
      })

      const dataPaciente = await resPaciente.json()

      let pacienteId = dataPaciente.result?.id
                    || dataPaciente.Result?.id
                    || dataPaciente.paciente?.id
                    || dataPaciente.result?.pacienteId;

      // Si la respuesta no incluye el ID, se busca por email y teléfono.
      if (!pacienteId && (dataPaciente.success || dataPaciente.Success)) {
        const resLista = await fetch(`${API_URL}/ObtenerPacientes`)
        const lista = await resLista.json()

        const encontrado = lista.find(
          (p: { id: number; email: string; telefono: string }) =>
            p.email.trim().toLowerCase() === nuevaCita.email.trim().toLowerCase() &&
            p.telefono.trim() === nuevaCita.numero_telefono.trim()
        )
        pacienteId = encontrado?.id
      }

      if (!pacienteId) {
        alert("Error: No se pudo registrar al paciente. Intenta de nuevo.");
        return false;
      }

      const horaFormateada = nuevaCita.hora_cita.length === 5 ? `${nuevaCita.hora_cita}:00` : nuevaCita.hora_cita

      const fechaInicio = new Date(`${nuevaCita.fecha_cita}T${horaFormateada}`)
      fechaInicio.setMinutes(fechaInicio.getMinutes() + 50)

      const horaFinFormateada = fechaInicio.toTimeString().split(' ')[0]

      const bodyCita = {
        psicologaId: PSICOLOGA_ID,
        pacienteId: pacienteId,
        fechaCita: nuevaCita.fecha_cita,
        horaInicio: horaFormateada,
        horaFin: horaFinFormateada,
        estado: "Pendiente",
        motivoConsulta: nuevaCita.categoria,
        notasPsicologa: ""
      }

      const resCita = await fetch(`${API_URL}/CrearCita`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(bodyCita)
      })

      const dataCita = await resCita.json()

      if (dataCita.success || dataCita.Success) {
        await fetchCitas()
        return true
      } else {
        const mensajeError = dataCita.innerException || dataCita.InnerException || "No se pudo agendar la cita."
        alert(`⚠️ ${mensajeError}`)
        return false
      }

    } catch (error) {
      console.error("Error de conexión:", error)
      alert("Ocurrió un error de conexión con el servidor.")
      return false
    }
  }

  const updateCita = async (cita: AppointmentType): Promise<boolean> => {
    try {
      const inicio = cita.hora_cita.length === 5 ? `${cita.hora_cita}:00` : cita.hora_cita
      const fin = new Date(`${cita.fecha_cita}T${inicio}`)
      fin.setMinutes(fin.getMinutes() + 50)

      const response = await fetch(`${API_URL}/ActualizarCita`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          id: cita.id_cita,
          psicologaId: PSICOLOGA_ID,
          pacienteId: cita.id_paciente,
          fechaCita: cita.fecha_cita,
          horaInicio: inicio,
          horaFin: fin.toTimeString().split(' ')[0],
          estado: cita.estado ?? 'Pendiente',
          motivoConsulta: cita.categoria,
          notasPsicologa: cita.notas ?? ''
        })
      })
      const data = await response.json()

      const ok = data.success === true || data.success?.success === true
      if (!ok) {
        alert(`⚠️ ${data.innerException ?? data.success?.innerException ?? 'No se pudo actualizar la cita.'}`)
        return false
      }

      await fetchCitas()
      return true
    } catch (error) {
      console.error(error)
      return false
    }
  }

  const updateEstado = async (cita: AppointmentType, estado: string): Promise<boolean> => {
    try {
      const response = await fetch(`${API_URL}/ActualizarEstadoCita`, {
        method: 'PATCH',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          id: cita.id_cita,
          estado,
          notasPsicologa: cita.notas ?? ''
        })
      })
      const data = await response.json()

      const ok = data.success === true || data.success?.success === true
      if (!ok) {
        alert(`⚠️ ${data.innerException ?? data.success?.innerException ?? 'No se pudo cambiar el estado.'}`)
        return false
      }

      await fetchCitas()
      return true
    } catch (error) {
      console.error(error)
      return false
    }
  }

  const deleteCita = async (id: number) => {
    try {
      const response = await fetch(`${API_URL}/EliminarCita?id=${id}`, { method: 'DELETE' })
      const data = await response.json()

      if (response.ok && (data.success || data.Success)) {
        await fetchCitas()
        return true
      }
      return false
    } catch (error) {
      console.error(error)
      return false
    }
  }

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    void fetchCitas()
  }, [])

  return { citas, isLoading, error, addCita, deleteCita, updateCita, updateEstado }
}