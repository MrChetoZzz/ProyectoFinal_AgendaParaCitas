import { useState, useContext } from 'react'
import { AppointmentContext } from '../context/AppointmentContext'

type Props = {
  fechaCita: string;
  horaCita: string;
}

function AppointmentForm({ fechaCita, horaCita }: Props) {
  const { addCita } = useContext(AppointmentContext)
  
  const [formData, setFormData] = useState({
    nombreCompleto: '',
    numeroTelefono: '',
    email: '', 
    edad: '',
    motivo: '' 
  })

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const value = e.target.name === 'numeroTelefono'
      ? e.target.value.replace(/\D/g, '')
      : e.target.value

    setFormData({ ...formData, [e.target.name]: value })
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    
    if (!fechaCita || !horaCita) {
      alert("Por favor, selecciona una fecha y hora en el calendario primero.");
      return;
    }

    const edadNum = Number(formData.edad)
    let rango = 'Adulto'
    if (edadNum < 12) rango = 'Niño'
    else if (edadNum < 18) rango = 'Adolescente'

    const motivoCombinado = `${rango} de ${edadNum} años. Motivo: ${formData.motivo}`

    const nuevaCita = {
      nombre_paciente: formData.nombreCompleto,
      numero_telefono: formData.numeroTelefono,
      email: formData.email,
      edad: edadNum,
      categoria: motivoCombinado,
      fecha_cita: fechaCita,
      hora_cita: horaCita
    }

    const success = await addCita(nuevaCita)
    if (success) {
      alert('¡Cita agendada con éxito!')
      setFormData({ nombreCompleto: '', numeroTelefono: '', email: '', edad: '', motivo: '' }) 
    } else {
      alert('Error al agendar la cita.')
    }
  }

  return (
    <div className="form-section">
      <h2>Agenda tu cita</h2>
      <form onSubmit={handleSubmit}>
        <div className="form-group">
          <label>Nombre Completo</label>
          <input type="text" name="nombreCompleto" value={formData.nombreCompleto} onChange={handleChange} required />
        </div>
        
        <div className="form-group">
          <label>Número de teléfono</label>
          <input
            type="tel"
            name="numeroTelefono"
            value={formData.numeroTelefono}
            onChange={handleChange}
            inputMode="numeric"
            pattern="[0-9]*"
            required
          />
        </div>

        <div className="form-group">
          <label>Correo Electrónico</label>
          <input type="email" name="email" value={formData.email} onChange={handleChange} required />
        </div>

        <div className="form-group">
          <label>Edad</label>
          <input type="number" name="edad" min="0" value={formData.edad} onChange={handleChange} required />
        </div>

        <div className="form-group">
          <label>Motivo de consulta</label>
          <input 
            type="text" 
            name="motivo" 
            value={formData.motivo} 
            onChange={handleChange} 
            placeholder="Ej. Ansiedad, estrés..." 
            required 
          />
        </div>
        <div className="form-group">
          <label>Fecha Seleccionada</label>
          <input type="text" value={fechaCita || 'Selecciona en el calendario'} readOnly />
        </div>
        <div className="form-group">
          <label>Hora Seleccionada</label>
          <input type="text" value={horaCita || 'Selecciona en el calendario'} readOnly />
        </div>

        <button type="submit" className="btn-agendar">Agendar</button>
      </form>
    </div>
  )
}

export default AppointmentForm