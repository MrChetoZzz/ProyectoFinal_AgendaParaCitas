import { useState, type ReactNode } from 'react'
import { AuthContext } from './AuthContext'
import { API_URL } from '../config'

type Props = { children: ReactNode }

const AuthProvider = ({ children }: Props) => {
    const [isAuthenticated, setIsAuthenticated] = useState<boolean>(() => {
        return sessionStorage.getItem('psico_auth') === 'true'
    })

    const login = async (email: string, password: string) => {
        try {
            const response = await fetch(`${API_URL}/Login`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ email, password }),
            })

            if (!response.ok) return false

            setIsAuthenticated(true)
            sessionStorage.setItem('psico_auth', 'true')
            return true
        } catch (error) {
            console.error("Error de conexión con el servidor:", error)
            return false
        }
    }

    const logout = () => {
        setIsAuthenticated(false)
        sessionStorage.removeItem('psico_auth')
    }

    return (
        <AuthContext.Provider value={{ isAuthenticated, login, logout }}>
            {children}
        </AuthContext.Provider>
    )
}

export default AuthProvider