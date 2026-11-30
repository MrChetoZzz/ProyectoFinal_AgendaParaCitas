# Arquitectura C4 · Agenda de Citas Psicológicas

Diagramas del modelo C4 (Simon Brown) del sistema. Los dos primeros niveles son los que pide la rúbrica; el tercero detalla la API y sirve de apoyo para explicar los patrones de diseño.

> Los diagramas están escritos en [Mermaid](https://mermaid.js.org/), así que GitHub los muestra directamente. También hay versiones en imagen en la carpeta [`diagramas/`](./diagramas) para usarlas en la presentación.

## Nivel 1 · Contexto del sistema

**Quién usa la aplicación y con qué sistemas externos interactúa.**

- La **paciente/el paciente** agenda su cita desde el portal público (pantalla *Agendar*).
- La **psicóloga** inicia sesión para revisar, editar, confirmar, cancelar y eliminar citas (pantalla *Revisión*).
- Cada vez que se crea una cita, el sistema crea un evento en **Google Calendar** de la psicóloga.

```mermaid
flowchart TB
    paciente(["Paciente<br/>[Persona]<br/>Agenda su cita desde el portal público"])
    psicologa(["Psicóloga<br/>[Persona]<br/>Inicia sesión, revisa, edita y gestiona sus citas"])
    sistema["Sistema de Agenda de Citas Psicológicas<br/>[Sistema de software]<br/>Permite agendar y administrar las citas del consultorio"]
    gcal["Google Calendar<br/>[Sistema externo]<br/>Calendario de la psicóloga"]

    paciente -->|"Agenda citas"| sistema
    psicologa -->|"Administra citas"| sistema
    sistema -->|"Crea el evento de cada cita<br/>[Google Calendar API]"| gcal
    psicologa -.->|"Consulta sus eventos"| gcal

    classDef persona fill:#08427b,stroke:#052e56,color:#ffffff
    classDef sistemaNuestro fill:#1168bd,stroke:#0b4884,color:#ffffff
    classDef externo fill:#999999,stroke:#6b6b6b,color:#ffffff
    class paciente,psicologa persona
    class sistema sistemaNuestro
    class gcal externo
```

![Diagrama de contexto](./diagramas/c4-contexto.png)

## Nivel 2 · Contenedores

**Cómo se relacionan el frontend, la API y la base de datos, y dónde corre cada uno.**

| Contenedor | Tecnología | Responsabilidad | Hosting |
|---|---|---|---|
| Aplicación web (SPA) | React 19 + TypeScript + Vite | Interfaz: agendar, revisar, editar citas e inicio de sesión | Vercel |
| API REST | ASP.NET Core Web API (.NET 10) + Dapper | Lógica de negocio, validación de login (BCrypt) y acceso a datos | Render (Docker) |
| Base de datos | PostgreSQL | Pacientes, citas, horarios base y bloqueos de agenda; reglas de integridad en procedimientos almacenados | Supabase |

```mermaid
flowchart TB
    paciente(["Paciente<br/>[Persona]"])
    psicologa(["Psicóloga<br/>[Persona]"])

    subgraph sistema ["Sistema de Agenda de Citas Psicológicas"]
        spa["Aplicación web SPA<br/>[React 19 + TypeScript + Vite]<br/>Agendar, revisar, editar citas e inicio de sesión<br/>Hosting: Vercel"]
        api["API REST<br/>[ASP.NET Core Web API, .NET 10 + Dapper]<br/>Lógica de negocio, validación de login y acceso a datos<br/>Hosting: Render (Docker)"]
        db[("Base de datos<br/>[PostgreSQL]<br/>Pacientes, citas, horarios y bloqueos<br/>Hosting: Supabase")]
    end

    gcal["Google Calendar<br/>[Sistema externo]"]

    paciente -->|"Agenda citas<br/>[HTTPS]"| spa
    psicologa -->|"Administra citas<br/>[HTTPS]"| spa
    spa -->|"Consume la API<br/>[JSON / HTTPS]"| api
    api -->|"Lee y escribe datos<br/>[Npgsql, SSL]"| db
    api -->|"Crea eventos<br/>[Google Calendar API, HTTPS]"| gcal

    classDef persona fill:#08427b,stroke:#052e56,color:#ffffff
    classDef contenedor fill:#438dd5,stroke:#2e6295,color:#ffffff
    classDef externo fill:#999999,stroke:#6b6b6b,color:#ffffff
    class paciente,psicologa persona
    class spa,api,db contenedor
    class gcal externo

    style sistema fill:#ffffff,stroke:#438dd5,stroke-width:2px,stroke-dasharray: 6 4
```

![Diagrama de contenedores](./diagramas/c4-contenedores.png)

## Nivel 3 · Componentes de la API (apoyo)

**Capas internas de la API.** Cada petición recorre Controller → Service → Repository, y el Service puede llamar además al servicio de Google Calendar.

```mermaid
flowchart LR
    spa["Aplicación web SPA<br/>[React]"]

    subgraph api ["API REST - ASP.NET Core (.NET 10)"]
        ctrl["Controllers<br/>[ASP.NET Core]<br/>Citas, Pacientes, Psicólogas,<br/>Horarios base y Bloqueos"]
        svc["Services<br/>[C#]<br/>Lógica de negocio y validación de login (BCrypt)"]
        repo["Repositories<br/>[Dapper]<br/>Acceso a datos con CALL y SELECT"]
        gsvc["GoogleCalendarService<br/>[C#]<br/>Crea el evento de la cita"]
    end

    db[("Base de datos<br/>[PostgreSQL en Supabase]")]
    gcal["Google Calendar API<br/>[Sistema externo]"]

    spa -->|"JSON / HTTPS"| ctrl
    ctrl --> svc
    svc --> repo
    svc --> gsvc
    repo -->|"Npgsql"| db
    gsvc -->|"HTTPS"| gcal

    classDef contenedor fill:#438dd5,stroke:#2e6295,color:#ffffff
    classDef componente fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef externo fill:#999999,stroke:#6b6b6b,color:#ffffff
    class spa,db contenedor
    class ctrl,svc,repo,gsvc componente
    class gcal externo

    style api fill:#ffffff,stroke:#438dd5,stroke-width:2px,stroke-dasharray: 6 4
```

![Diagrama de componentes](./diagramas/c4-componentes-api.png)

## Notas de seguridad y alcance

- La contraseña de la psicóloga se valida en el backend con BCrypt (`POST /Login`); el hash nunca se envía al navegador.
- Las credenciales y cadenas de conexión (Supabase y Google) se guardan como variables de entorno en Render, no en el repositorio.
- Mejoras futuras: autenticación con JWT y `[Authorize]` en los endpoints, y sincronizar con Google Calendar las ediciones y cancelaciones de citas.