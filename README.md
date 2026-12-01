# ProyectoFinal_AgendaParaCitas · Agenda de Citas Psicológicas

Aplicación web para agendar y administrar las citas de un consultorio psicológico. Las pacientes eligen un horario disponible desde un portal público y la psicóloga inicia sesión para revisar, editar, confirmar, cancelar y eliminar sus citas. Cada cita agendada se sincroniza como evento en el Google Calendar de la psicóloga.

**Problema que resuelve:** agendar citas por mensaje o llamada provoca empalmes, citas perdidas y falta de claridad sobre la disponibilidad. Este sistema muestra solo los horarios libres (según la jornada laboral y los días bloqueados) y valida las reglas en el servidor.

## Enlaces publicados

| Componente | Enlace |
|---|---|
| Frontend (Vercel) | https://proyecto-final-agenda-para-citas.vercel.app/ |
| API (Render) | https://proyectofinal-agendaparacitas.onrender.com |
| Base de datos | PostgreSQL en Supabase (conectada a la API publicada) |

> La API corre en el plan gratuito de Render: si estuvo inactiva, la primera petición puede tardar cerca de un minuto en responder.

## Funcionalidades

- **Portal de la paciente (público):** calendario con la disponibilidad real; los horarios fuera de la jornada, los días bloqueados (festivos, vacaciones) y las citas ocupadas no se pueden elegir.
- **Panel de la psicóloga (con inicio de sesión):** ver las citas agendadas, editar fecha, hora y motivo, cambiar su estado (Pendiente, Confirmada, Completada o Cancelada) y eliminarlas.
- **Validaciones en la base de datos:** no permite citas fuera de horario, en días bloqueados ni empalmadas con otra cita activa.
- **Google Calendar:** al crear una cita, la API crea el evento correspondiente.

## Tecnologías

| Capa | Tecnología |
|---|---|
| Frontend | React 19, TypeScript, Vite, FullCalendar |
| Backend | ASP.NET Core Web API (.NET 10), Dapper, BCrypt |
| Base de datos | PostgreSQL (Supabase), procedimientos y funciones SQL |
| Integración | Google Calendar API |
| Despliegue | Vercel (frontend), Render con Docker (API), Supabase (base de datos) |
| Integración continua | GitHub Actions |

## Arquitectura y calidad del código

- Diagramas C4 (contexto, contenedores y componentes de la API): [`docs/arquitectura-c4.md`](./docs/arquitectura-c4.md)
- Patrones de diseño aplicados, dónde están y qué problema resuelven: [`docs/patrones-de-diseno.md`](./docs/patrones-de-diseno.md)

```
.
├── src/            Frontend (React + TypeScript)
├── Backend/        API (ASP.NET Core)
├── database/       Scripts SQL (esquema, datos semilla y procedimientos)
└── docs/           Diagramas C4 y documento de patrones
```

## Ejecución local

### Requisitos

- Node.js 20 o superior
- .NET 10 SDK
- Una base de datos PostgreSQL (por ejemplo, un proyecto gratuito de Supabase)

### 1. Base de datos

Ejecuta en orden, sobre tu base de datos PostgreSQL, los scripts de la carpeta `database/`:

1. `01_schema_y_seed.sql` (tablas y datos de demostración)
2. `02_pacientes_procedures.sql`
3. `03_psicologas_horarios_procedures.sql`
4. `04_citas_procedures.sql`

`05_pruebas_procedimientos.sql` contiene pruebas manuales opcionales.

### 2. Backend

Configura las variables con *user secrets* (no se guardan en el repositorio):

```bash
cd Backend
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=<host>;Port=5432;Database=postgres;Username=<usuario>;Password=<contraseña>;SSL Mode=Require"

# Opcionales: integración con Google Calendar
dotnet user-secrets set "GoogleCalendar:CalendarId" "<id-del-calendario>"
dotnet user-secrets set "GoogleCalendar:ServiceAccountEmail" "<correo-de-la-cuenta-de-servicio>"
dotnet user-secrets set "GOOGLE_CREDENTIALS_JSON" "<contenido-del-json-de-credenciales>"

dotnet run --launch-profile http
```

La API queda en `http://localhost:5199` y la documentación Swagger en `http://localhost:5199/swagger`. Si no se configuran las variables de Google, las citas se guardan igual, solo que sin crear el evento en el calendario.

### 3. Frontend

```bash
# en la raíz del repositorio
npm install
npm run dev
```

La aplicación abre en `http://localhost:5173` y usa por defecto la API en `http://localhost:5199`. Para apuntar a otra API, crea un archivo `.env.local` con:

```
VITE_API_URL=https://tu-api.example.com
```

(sin diagonal al final). Para generar la versión de producción: `npm run build`.

## Variables de entorno

Solo se documentan los nombres; los valores reales nunca se suben al repositorio.

| Variable | Dónde | Descripción |
|---|---|---|
| `VITE_API_URL` | Frontend (Vercel) | URL base de la API |
| `ConnectionStrings__DefaultConnection` | API (Render) | Cadena de conexión a PostgreSQL |
| `GoogleCalendar__CalendarId` | API (Render) | Calendario donde se crean los eventos |
| `GoogleCalendar__ServiceAccountEmail` | API (Render) | Cuenta de servicio de Google |
| `GOOGLE_CREDENTIALS_JSON` | API (Render) | Contenido del JSON de credenciales de Google |

## Flujo de ramas e integración

- `main`: versión estable. Solo recibe cambios mediante pull request desde `develop`.
- `develop`: rama de integración. Recibe los cambios de las ramas `feature/*`.
- `feature/*`: ramas de desarrollo de funcionalidades, por ejemplo `feature/registro-citas`.

Flujo de integración:

1. Crea una rama `feature/<nombre>` a partir de `develop`.
2. Desarrolla y sube tus cambios a esa rama.
3. Abre un pull request de `feature/<nombre>` a `develop`.
4. Cuando `develop` está lista para liberarse, abre un pull request de `develop` a `main`.
5. El pipeline de GitHub Actions (`.github/workflows/ci.yml`) valida la compilación del frontend y del backend en cada push y pull request a `develop` y a `main`.

### Cómo hacer un pull request

```bash
# 1. Clonar el repositorio (solo la primera vez)
git clone https://github.com/MrChetoZzz/ProyectoFinal_AgendaParaCitas.git
cd ProyectoFinal_AgendaParaCitas

# 2. Actualizar develop y crear tu rama a partir de ella
git checkout develop
git pull origin develop
git checkout -b feature/nombre-de-la-funcionalidad

# 3. Trabaja en tu código, guarda los cambios y súbelos a tu rama
git add .
git commit -m "feat: descripción breve del cambio"
git push -u origin feature/nombre-de-la-funcionalidad
```

4. En GitHub, abre el pull request de `feature/nombre-de-la-funcionalidad` hacia `develop` y espera a que se revise y se fusione.
5. Cuando `develop` esté lista para liberarse, abre el pull request de `develop` hacia `main`.

Reglas: nunca subas cambios directamente a `main` ni a `develop`. Todo cambio entra por una rama `feature/*` y un pull request hacia `develop`.

## Seguridad

No se guardan credenciales ni cadenas de conexión en este repositorio. Las credenciales se suministran por variables de entorno (ver la sección *Variables de entorno*) o mediante *user secrets* en desarrollo local. La contraseña de la psicóloga se valida en el backend con BCrypt y el hash nunca se envía al navegador.

## Despliegue

- **Frontend:** Vercel, con `VITE_API_URL` apuntando a la API publicada. Incluye un `vercel.json` para que las rutas de la SPA funcionen al recargar la página.
- **API:** Render, con el `Dockerfile` de `Backend/` y las variables de entorno de la tabla anterior.
- **Base de datos:** Supabase (PostgreSQL), accedida desde la API con SSL obligatorio.

## Alcance y mejoras futuras

| Incluido | Fuera del alcance (mejoras futuras) |
|---|---|
| Agendar, revisar, editar, cambiar estado y eliminar citas | Pantalla para administrar horarios base y bloqueos (hoy se cargan en la base de datos) |
| Disponibilidad según jornada laboral y días bloqueados | Administración de pacientes y del perfil de la psicóloga |
| Inicio de sesión validado en el backend con BCrypt | Autenticación con JWT y `[Authorize]` en los endpoints |
| Evento en Google Calendar al agendar | Sincronizar con Google Calendar las ediciones y cancelaciones |

## Credenciales de demostración

La psicóloga de prueba es `camila.psicologia@consultorio.com`. La contraseña de demostración la proporciona el equipo durante la exposición.

## Integrantes

- Anapaula Rendón Montalvo (frontend)
- Derek Alexander Camarena Sequeida (backend)
- Emanuel Blanco Samaniego (base de datos)