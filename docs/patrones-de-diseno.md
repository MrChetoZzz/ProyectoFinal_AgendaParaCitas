# Patrones de diseño y buenas prácticas · Agenda de Citas Psicológicas

Este documento identifica los patrones aplicados en el proyecto, **dónde** están en el código y **qué problema resuelven**. La arquitectura general está en [`arquitectura-c4.md`](./arquitectura-c4.md).

## Resumen

| # | Patrón | Capa | Dónde | Problema que resuelve |
|---|---|---|---|---|
| 1 | Arquitectura en capas | Backend | `Controllers/` → `services/` → `Repository/` → BD | Separa responsabilidades: cada capa cambia sin afectar a las demás |
| 2 | Repository | Backend | `Repository/*` (`ICitasRepository`, `CitasRepository`, …) | Aísla el acceso a datos de la lógica de negocio |
| 3 | Service Layer | Backend | `services/*` (`CitasService`, `PsicologasService`, …) | Concentra la lógica de negocio y mantiene delgados los controladores |
| 4 | Inyección de dependencias | Backend | `Program.cs` (`AddScoped`, `AddSingleton`) | Desacopla clases mediante interfaces y gestiona su ciclo de vida |
| 5 | DTO (Data Transfer Object) | Backend | `models/dtos/*` | Define el contrato de la API y evita exponer datos internos |
| 6 | Result Object | Backend | `dapper/DapperResponse.cs` | Informa éxito o error de forma uniforme, sin propagar excepciones |
| 7 | Facade | Backend | `dapper/IDapperService.cs`, `DapperService.cs` | Oculta los detalles de conexión y ejecución de Dapper |
| 8 | Factory | Backend | `dapper/DapperContext.cs` (`CreateConnection`) | Centraliza la creación de conexiones a la base de datos |
| 9 | Singleton (vía contenedor DI) | Backend | `Program.cs` → `AddSingleton<DapperContext>()` | Una sola instancia compartida que lee la configuración |
| 10 | Pipeline de middleware (Chain of Responsibility) | Backend | `Program.cs` (rate limiter, CORS, routing) | Aplica validaciones transversales a cada petición en cadena |
| 11 | Provider / Context | Frontend | `context/AppointmentProvider.tsx`, `AuthProvider.tsx` | Comparte estado entre componentes sin pasar props de nivel en nivel |
| 12 | Custom Hook | Frontend | `hooks/useAppointments.tsx`, `useDisponibilidad.tsx` | Encapsula la obtención de datos y deja los componentes solo con la vista |
| 13 | Adapter (mapeo de datos) | Frontend | `fetchCitas` en `useAppointments.tsx` | Traduce el JSON del backend al tipo que usa la interfaz |
| 14 | Protection Proxy (ruta protegida) | Frontend | `App.tsx` (`/consultas`) | Controla el acceso a una pantalla según la sesión |
| 15 | Configuración centralizada | Frontend | `src/config.ts` | Un único lugar para la URL de la API y la psicóloga por defecto |

---

## Backend (ASP.NET Core · .NET 10)

### 1. Arquitectura en capas
Cada petición recorre **Controller → Service → Repository → Base de datos**. El controlador recibe y responde HTTP, el servicio aplica las reglas, el repositorio habla con PostgreSQL. Por eso, por ejemplo, cambiar cómo se consulta una cita no obliga a tocar el controlador.

### 2. Repository
`CitasRepository` implementa `ICitasRepository` y es el único lugar que conoce los nombres de los procedimientos y funciones SQL (`usp_citas_get_all`, `usp_citas_create`, …) y sus parámetros. **Resuelve:** que la lógica de negocio dependa de SQL y de la base de datos; además permite sustituir o simular el repositorio.

```csharp
public interface ICitasRepository
{
    Task<DapperResponse> GetAll(int? psicologaId, DateOnly? fecha, string? estado, int? pacienteId);
    Task<DapperResponse> Create(CreateCitaDto dto);
    // ...
}
```

### 3. Service Layer
`CitasService` valida el resultado del repositorio, lo convierte en el modelo correcto y, al crear una cita, dispara la creación del evento en Google Calendar. `PsicologasService.Login` verifica la contraseña con BCrypt. **Resuelve:** que los controladores se llenen de lógica y que las reglas se repitan en varios endpoints.

### 4. Inyección de dependencias
Las clases piden **interfaces** por constructor (`ICitasRepository`, `IGoogleCalendarService`) y el contenedor de ASP.NET Core entrega la implementación registrada en `Program.cs`. **Resuelve:** el acoplamiento fuerte entre clases y el manejo manual del ciclo de vida (servicios `Scoped`, contexto `Singleton`).

### 5. DTO
`CreateCitaDto`, `UpdateCitaDto`, `LoginRequestDto`, `LoginResponseDto`, etc. definen exactamente qué entra y qué sale de cada endpoint. **Resuelve:** exponer las entidades completas. Por ejemplo, `LoginResponseDto` devuelve los datos mínimos de la psicóloga y **nunca el hash de la contraseña**.

### 6. Result Object
`DapperResponse { Success, Result, InnerException }` envuelve el resultado de toda operación de datos. **Resuelve:** manejar errores de base de datos de forma uniforme; el servicio decide qué hacer según `Success` en lugar de capturar excepciones en cada capa.

### 7. Facade
`IDapperService` / `DapperService` ofrece métodos simples (`ExecuteFunctionAsync`, `ExecuteStoredProcedureAsync`) que ocultan la apertura y cierre de la conexión, la ejecución con Dapper y el manejo de errores. **Resuelve:** que cada repositorio repita ese código.

### 8. Factory
`DapperContext.CreateConnection(connectionName)` construye la conexión `NpgsqlConnection` a partir de la configuración. **Resuelve:** que el resto del código conozca el proveedor de base de datos o la cadena de conexión, que además viene de variables de entorno.

### 9. Singleton
`DapperContext` se registra como `AddSingleton`: existe una sola instancia durante toda la vida de la aplicación, porque solo lee configuración. Los demás servicios son `Scoped` (una instancia por petición). **Resuelve:** crear objetos de configuración innecesariamente en cada petición.

### 10. Pipeline de middleware
En `Program.cs`, cada petición pasa en cadena por el limitador de tasa (políticas `ReadPolicy` y `WritePolicy` aplicadas con `[EnableRateLimiting]`), CORS y el enrutamiento antes de llegar al controlador. **Resuelve:** aplicar reglas transversales sin repetirlas en cada endpoint.

---

## Frontend (React 19 + TypeScript)

### 11. Provider / Context
`AppointmentProvider` y `AuthProvider` publican el estado (citas, sesión) mediante `AppointmentContext` y `AuthContext`; cualquier componente lo consume con `useContext`. **Resuelve:** el *prop drilling*, es decir, pasar datos por muchos componentes intermedios.

### 12. Custom Hook
`useAppointments` concentra las llamadas a la API (cargar, crear, editar, cambiar estado y eliminar citas) y `useDisponibilidad` obtiene horarios base y bloqueos. **Resuelve:** mezclar `fetch` y estado dentro de los componentes; estos quedan dedicados a mostrar la interfaz.

### 13. Adapter
`fetchCitas` transforma la respuesta del backend (`pacienteNombre`, `fechaCita`, `horaInicio`, …) al tipo `AppointmentType` que usa la interfaz (`nombre_paciente`, `fecha_cita`, `hora_cita`, …). **Resuelve:** que la interfaz dependa de los nombres y formatos del backend; si cambian, se ajusta en un solo lugar.

### 14. Protection Proxy
En `App.tsx`, la ruta `/consultas` muestra `ConsultasPage` solo si `isAuthenticated`; si no, presenta `LoginModal`. **Resuelve:** impedir que alguien vea la pantalla de revisión sin iniciar sesión.

### 15. Configuración centralizada
`src/config.ts` define `API_URL` (desde la variable `VITE_API_URL`) y `PSICOLOGA_ID`. **Resuelve:** URLs repetidas en varios archivos y la diferencia entre desarrollo (`localhost`) y producción (Render).

---

## Otras buenas prácticas aplicadas

- **Consultas parametrizadas** (`DynamicParameters` de Dapper) y **reglas de integridad en la base de datos** (anti-empalmes, horarios, bloqueos), que evitan inyección SQL y citas inválidas aunque falle el frontend.
- **Contraseñas con BCrypt**, validadas en el backend; el hash nunca llega al navegador.
- **Secretos fuera del repositorio:** cadenas de conexión y credenciales de Google en variables de entorno.
- **Tipado estricto** en el frontend (TypeScript, sin `any` explícitos) y código revisado con ESLint.
- **Integración continua** con GitHub Actions, y flujo de ramas `feature/*` → `develop` → `main` con pull requests.

## Limitaciones conocidas (mejoras futuras)

- Autenticación con **JWT** y `[Authorize]` en los endpoints; hoy la protección de la pantalla de revisión es del lado del cliente.
- Sincronizar con Google Calendar las **ediciones y cancelaciones** de citas (hoy solo se crea el evento al agendar).
- Pantalla de administración de horarios base y bloqueos de agenda.
