import { BrowserRouter, Routes, Route, NavLink } from 'react-router-dom'
import AppointmentProvider from './context/AppointmentProvider'
import AuthProvider from './context/AuthProvider'
import AgendarPage from './components/AgendarPage'
import ConsultasPage from './components/ConsultasPage'
import LoginModal from './components/LoginModal'
import { AuthContext } from './context/AuthContext'
import { useContext } from 'react'

function AppContent() {
  const { isAuthenticated, logout } = useContext(AuthContext)

  return (
    <BrowserRouter>
      <header className="page-frame top-frame">
        <div className="color-band green-band"></div>
        <div className="color-band main-band">
          <h1 className="header-title">
            <span className="psi-symbol">&#936;</span> Consultorio Psicológico
          </h1>
          <nav>
            <NavLink to="/" className={({ isActive }) => isActive ? 'activo' : ''} end>
              Agendar
            </NavLink>
            <NavLink to="/consultas" className={({ isActive }) => isActive ? 'activo' : ''}>
              Revisión
            </NavLink>
            {isAuthenticated && (
              <NavLink
                to="/"
                onClick={logout}
                className={({ isActive }) => isActive ? 'activo' : ''}
                style={{ cursor: 'pointer' }}
              >
                Cerrar Sesión
              </NavLink>
            )}
          </nav>
        </div>
      </header>

      <Routes>
        <Route path="/" element={<AgendarPage />} />
        <Route
          path="/consultas"
          element={isAuthenticated ? <ConsultasPage /> : <LoginModal />}
        />
      </Routes>

      <footer className="page-frame bottom-frame">
      </footer>
    </BrowserRouter>
  )
}

function App() {
  return (
    <AppointmentProvider>
      <AuthProvider>
        <AppContent />
      </AuthProvider>
    </AppointmentProvider>
  )
}

export default App

