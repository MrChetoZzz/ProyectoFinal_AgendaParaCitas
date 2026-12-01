import { useState, useContext } from 'react'
import { AppointmentContext } from '../context/AppointmentContext'
import type { AppointmentType } from '../types/AppointmentType'

function AppointmentTable() {
  const { citas, isLoading, deleteCita, updateCita, updateEstado } = useContext(AppointmentContext)
  const [selectedCita, setSelectedCita] = useState<AppointmentType | null>(null)
  const [isEditing, setIsEditing] = useState(false)
  const [editData, setEditData] = useState({ fecha_cita: '', hora_cita: '', categoria: '' })

  const handleSelect = (cita: AppointmentType) => {
    setSelectedCita(cita)
    setIsEditing(false)
  }

  const startEdit = () => {
    if (!selectedCita) return
    setEditData({
      fecha_cita: selectedCita.fecha_cita,
      hora_cita: selectedCita.hora_cita,
      categoria: selectedCita.categoria
    })
    setIsEditing(true)
  }

  const handleSave = async () => {
    if (!selectedCita) return
    const actualizada = { ...selectedCita, ...editData }
    const success = await updateCita(actualizada)
    if (success) {
      alert('Cita actualizada')
      setSelectedCita(actualizada)
      setIsEditing(false)
    }
  }

  const handleEstado = async (estado: string) => {
    if (!selectedCita) return
    const success = await updateEstado(selectedCita, estado)
    if (success) {
      setSelectedCita({ ...selectedCita, estado })
    }
  }

  const handleDelete = async () => {
    if (!selectedCita) return
    if (window.confirm('¿Estás seguro de que quieres eliminar esta cita?')) {
      const success = await deleteCita(selectedCita.id_cita)
      if (success) {
        alert('Cita eliminada')
        setSelectedCita(null)
        setIsEditing(false)
      } else {
        alert('No se pudo eliminar la cita. Intenta de nuevo.')
      }
    }
  }

  if (isLoading) return <p>Cargando citas...</p>

  return (
    <div className="table-section">
      <h2>Citas Agendadas</h2>
      <div className="table-responsive">
        <table className="citas-table">
          <thead>
            <tr>
              <th>ID Cita</th>
              <th>Paciente</th>
              <th>Fecha</th>
              <th>Hora</th>
              <th>Estado</th>
            </tr>
          </thead>
          <tbody>
            {citas.length === 0 ? (
              <tr><td colSpan={5}>No hay citas agendadas.</td></tr>
            ) : (
              citas.map(cita => (
                <tr
                  key={cita.id_cita}
                  onClick={() => handleSelect(cita)}
                  className={selectedCita?.id_cita === cita.id_cita ? 'selected-row' : ''}
                  style={{ cursor: 'pointer' }}
                >
                  <td>{cita.id_cita}</td>
                  <td>{cita.nombre_paciente}</td>
                  <td>{cita.fecha_cita}</td>
                  <td>{cita.hora_cita.substring(0, 5)}</td>
                  <td>{cita.estado}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      <div className="details-section" style={{ marginTop: '20px' }}>
        <h2>Detalles de la Cita</h2>
        <p><strong>Nombre:</strong> {selectedCita?.nombre_paciente || '---'}</p>
        <p><strong>Teléfono:</strong> {selectedCita?.numero_telefono || '---'}</p>

        {isEditing ? (
          <>
            <div className="form-group">
              <label>Fecha</label>
              <input
                type="date"
                value={editData.fecha_cita}
                onChange={e => setEditData({ ...editData, fecha_cita: e.target.value })}
              />
            </div>
            <div className="form-group">
              <label>Hora</label>
              <input
                type="time"
                value={editData.hora_cita}
                onChange={e => setEditData({ ...editData, hora_cita: e.target.value })}
              />
            </div>
            <div className="form-group">
              <label>Perfil / Motivo</label>
              <input
                type="text"
                value={editData.categoria}
                onChange={e => setEditData({ ...editData, categoria: e.target.value })}
              />
            </div>
            <button onClick={handleSave} className="btn-agendar">GUARDAR CAMBIOS</button>
            <button onClick={() => setIsEditing(false)} className="btn-eliminar">CANCELAR</button>
          </>
        ) : (
          <>
            <p><strong>Perfil / Motivo:</strong> {selectedCita?.categoria || '---'}</p>
            <div className="form-group">
              <label>Estado</label>
              <select
                value={selectedCita?.estado ?? ''}
                disabled={!selectedCita}
                onChange={e => handleEstado(e.target.value)}
              >
                <option value="Pendiente">Pendiente</option>
                <option value="Confirmada">Confirmada</option>
                <option value="Completada">Completada</option>
                <option value="Cancelada">Cancelada</option>
              </select>
            </div>
            <button onClick={startEdit} disabled={!selectedCita} className="btn-agendar">
              EDITAR CITA
            </button>
            <button onClick={handleDelete} disabled={!selectedCita} className="btn-eliminar">
              ELIMINAR CITA
            </button>
          </>
        )}
      </div>
    </div>
  )
}

export default AppointmentTable