import { useState, useContext } from 'react'
import { AuthContext } from '../context/AuthContext'

function LoginModal() {
    const { login } = useContext(AuthContext)
    const [email, setEmail] = useState('')
    const [password, setPassword] = useState('')
    const [error, setError] = useState(false)
    const [cargando, setCargando] = useState(false)

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault()
        setCargando(true)
        setError(false)
        
        const success = await login(email, password)
        
        if (!success) {
            setError(true)
            setPassword('')
        }
        setCargando(false)
    }

    return (
        <div className="modal-overlay">
            <div className="modal-content">
                <h2>Inicio de Sesión</h2>
                <p>Ingresa tus credenciales para ver la agenda.</p>
                
                <form onSubmit={handleSubmit} className="modal-form">
                    <input 
                        type="email" 
                        placeholder="Correo electrónico" 
                        value={email}
                        onChange={(e) => { setEmail(e.target.value); setError(false); }}
                        className="modal-input"
                        required
                    />
                    <input 
                        type="password" 
                        placeholder="Contraseña" 
                        value={password}
                        onChange={(e) => { setPassword(e.target.value); setError(false); }}
                        className="modal-input"
                        required
                    />
                    {error && <p className="modal-error">Correo o contraseña incorrectos</p>}
                    
                    <button type="submit" disabled={cargando} className="modal-button">
                        {cargando ? 'Verificando...' : 'Ingresar'}
                    </button>
                </form>
            </div>
        </div>
    )
}

export default LoginModal