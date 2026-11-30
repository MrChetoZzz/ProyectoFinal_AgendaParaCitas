import { type ReactNode } from 'react'
import { useAppointments } from '../hooks/useAppointments'
import { AppointmentContext } from './AppointmentContext'

type Props = { children: ReactNode }

const AppointmentProvider = ({ children }: Props) => {
    const { citas, isLoading, error, addCita, deleteCita, updateCita, updateEstado } = useAppointments()

    return (
        <AppointmentContext.Provider value={{ citas, isLoading, error, addCita, deleteCita, updateCita, updateEstado }}>
            {children}
        </AppointmentContext.Provider>
    )
}

export default AppointmentProvider