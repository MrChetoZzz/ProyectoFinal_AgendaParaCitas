# Documentación Técnica — Backend Agenda para Citas Psicológicas

> **Resumen:** API REST desarrollada en **ASP.NET Core (.NET 10)** bajo una arquitectura en capas desacoplada con **Dapper** y **PostgreSQL**, diseñada para gestionar psicólogas, pacientes, citas, horarios base, bloqueos de agenda y sincronización automática con **Google Calendar**.

---

## Tabla de Contenidos

1. [Descripción General](#1-descripción-general)
2. [Stack Tecnológico](#2-stack-tecnológico)
3. [Arquitectura del Sistema](#3-arquitectura-del-sistema)
4. [Diagrama C4 — Nivel Código](#4-diagrama-c4--nivel-código)
5. [Módulos y Características Principales](#5-módulos-y-características-principales)
6. [Servicio Genérico con Dapper](#6-servicio-genérico-con-dapper)
7. [Modelo Estándar de Respuesta](#7-modelo-estándar-de-respuesta)
8. [Referencia de Endpoints](#8-referencia-de-endpoints)
9. [Integración con Google Calendar](#9-integración-con-google-calendar)
10. [Seguridad y Rate Limiting](#10-seguridad-y-rate-limiting)
11. [Despliegue en Render](#11-despliegue-en-render)
12. [Base de Datos y Procedimientos Almacenados](#12-base-de-datos-y-procedimientos-almacenados)
13. [Conclusión y Próximos Pasos](#13-conclusión-y-próximos-pasos)

---

## 1. Descripción General

El backend de **Agenda para Citas Psicológicas** organiza la lógica de negocio y el acceso a datos mediante una arquitectura en capas compuesta por **Controllers**, **Services**, **Repositories**, **Dapper** y **PostgreSQL**.

El sistema centraliza la operación clínica y agenda diaria de los siguientes dominios:

* **Psicólogas:** autenticación por correo y contraseña, consulta y actualización de perfil.
* **Pacientes:** alta, consulta, actualización, eliminación y obtención/creación automática.
* **Citas:** ciclo completo de citas, filtros de búsqueda, actualización de estado y eliminación.
* **Horarios Base:** definición, consulta y limpieza de disponibilidad laboral.
* **Bloqueos de Agenda:** registro y gestión de ausencias o vacaciones.
* **Google Calendar:** creación automática de eventos al registrar una cita.

---

## 2. Stack Tecnológico

| Categoría | Tecnologías / Herramientas |
| :--- | :--- |
| **Backend & Lenguaje** | ASP.NET Core Web API, **.NET 10**, **C#** |
| **Base de Datos** | **PostgreSQL**, procedimientos almacenados, funciones PostgreSQL |
| **Acceso a Datos (ORM Ligero)** | **Dapper** |
| **Seguridad** | **BCrypt.Net**, **Rate Limiting** |
| **Integraciones Externas** | **Google Calendar API**, **Google Cloud Service Account** |
| **Control de Versiones y Despliegue** | **GitHub**, **Render** |

---

## 3. Arquitectura del Sistema

El flujo de peticiones parte desde el cliente en **Frontend React** y atraviesa cada capa hasta persistir la información en **PostgreSQL**:

```text
Frontend React
      │
      ▼
 Controllers
      │
      ▼
  Services
      │
      ▼
 Repositories
      │
      ▼
Dapper Service
      │
      ▼
 PostgreSQL
```

---

## 4. Diagrama C4 — Nivel Código

### Módulo Principal de Citas

```text
+------------------------+
|    CitasController     |
+------------------------+
| + GetAll()             |
| + GetById()            |
| + Create()             |
| + Update()             |
| + UpdateEstado()       |
| + Delete()             |
+-----------+------------+
            │
            ▼
+------------------------+
|     ICitasService      |
+------------------------+
            │
            ▼
+------------------------+
|      CitasService      |
+------------------------+
| - _citasRepository     |
| - _googleCalendarSvc   |
+-----------+------------+
            │
    +-------+--------+
    │                │
    ▼                ▼
+-----------+   +------------------+
|Repository |   |Google Calendar   |
+-----------+   +------------------+
      │                  │
      ▼                  ▼
+-----------------------------+
|         DapperService       |
+-----------------------------+
               │
               ▼
+-----------------------------+
|          PostgreSQL         |
+-----------------------------+
```

---

## 5. Módulos y Características Principales

### Gestión de Pacientes
* Crear paciente
* Obtener paciente
* Actualizar paciente
* Eliminar paciente
* Obtener o crear paciente automáticamente

### Gestión de Psicólogas
* Obtener psicóloga
* Autenticación por correo y contraseña
* Actualización de datos

### Gestión de Citas
* Crear cita
* Obtener cita por ID
* Obtener listado de citas
* Actualizar cita
* Actualizar estado de cita
* Eliminar cita

### Horarios Base
* Crear horario laboral
* Obtener horarios por psicóloga
* Eliminar horarios

### Bloqueos de Agenda
* Registrar ausencias
* Registrar vacaciones
* Obtener bloqueos por psicóloga
* Eliminar bloqueos

### Integración con Google Calendar
Al registrar una cita, el sistema ejecuta el siguiente flujo:

```text
Usuario
   │
   ▼
Crear Cita
   │
   ▼
PostgreSQL
   │
   ▼
Google Calendar
```

Y genera automáticamente un evento con:
* Evento
* Fecha
* Hora de inicio
* Hora de fin
* Nombre de la psicóloga
* Nombre del paciente
* Motivo de consulta

### Rate Limiting
Se configuraron políticas diferenciadas para proteger el API:
* **`ReadPolicy`:** aplicada a endpoints `GET`.
* **`WritePolicy`:** aplicada a endpoints `POST`, `PUT`, `PATCH` y `DELETE`.

---

## 6. Servicio Genérico con Dapper

Para evitar código repetitivo y estandarizar el acceso a datos, se implementó un servicio genérico con dos métodos principales:

* **Procedimientos almacenados:** `ExecuteProcedureAsync<T>()`
* **Funciones PostgreSQL:** `ExecuteFunctionAsync<T>()`

---

## 7. Modelo Estándar de Respuesta

### Respuesta Exitosa (Escritura)

```json
{
  "success": true,
  "result": 15,
  "innerException": null
}
```

### Respuesta de Error

```json
{
  "success": false,
  "result": null,
  "innerException": "Mensaje de error"
}
```

---

## 8. Referencia de Endpoints

### Pacientes

#### Obtener pacientes
```http
GET /ObtenerPacientes?busqueda=Juan
```

#### Obtener paciente por ID
```http
GET /ObtenerPacientePorId?id=1
```

#### Crear paciente
```http
POST /CrearPaciente
```
```json
{
  "nombreCompleto": "Juan Perez",
  "telefono": "8675550000",
  "email": "juan@gmail.com"
}
```

#### Obtener o crear paciente
```http
POST /ObtenerOCrearPaciente
```
**Body:**
```json
{
  "nombreCompleto": "Juan Perez",
  "telefono": "8675550000",
  "email": "juan@gmail.com"
}
```
**Respuesta:**
```json
{
  "success": true,
  "result": {
    "id": 5,
    "nombreCompleto": "Juan Perez"
  }
}
```

#### Actualizar paciente
```http
PUT /ActualizarPaciente
```

#### Eliminar paciente
```http
DELETE /EliminarPaciente?id=1
```

---

### Psicólogas

#### Obtener psicóloga por ID
```http
GET /ObtenerPsicologaPorId?id=1
```

#### Login
```http
POST /Login
```
```json
{
  "email": "camila@email.com",
  "password": "Admin123"
}
```

#### Actualizar datos
```http
PUT /ActualizarDatos
```

---

### Citas

#### Obtener citas
```http
GET /ObtenerCitas
```
**Query params disponibles:** `psicologaId`, `fecha`, `estado`, `pacienteId`

#### Obtener cita por ID
```http
GET /ObtenerCitaPorId?id=1
```

#### Crear cita
```http
POST /CrearCita
```
```json
{
  "psicologaId": 1,
  "pacienteId": 1,
  "fechaCita": "2026-11-28",
  "horaInicio": "10:00:00",
  "horaFin": "11:00:00",
  "estado": "Pendiente",
  "motivoConsulta": "Primera consulta",
  "notasPsicologa": null
}
```

#### Actualizar cita
```http
PUT /ActualizarCita
```

#### Actualizar estado de cita
```http
PATCH /ActualizarEstadoCita
```

#### Eliminar cita
```http
DELETE /EliminarCita?id=1
```

---

### Horarios Base

#### Obtener horarios por psicóloga
```http
GET /ObtenerHorarioPorPsicologaId?psicologaId=1
```

#### Agregar horario
```http
POST /AgregarHorario
```

#### Eliminar horario
```http
DELETE /EliminarHorario?id=1
```

---

### Bloqueos de Agenda

#### Obtener bloqueos por psicóloga
```http
GET /ObtenerBloqueoPorPsicologaId?psicologaId=1
```

#### Crear bloqueo
```http
POST /CrearBloqueoAgenda
```

#### Eliminar bloqueo
```http
DELETE /EliminarBloqueoAgenda?id=1
```

---

## 9. Integración con Google Calendar

### Objetivo
Crear automáticamente un evento en Google Calendar cada vez que se registra una cita en el sistema.

### Servicios Implementados
* `IGoogleCalendarService`
* `GoogleCalendarService`

### Flujo de Sincronización
```text
CreateCita
    │
    ▼
PostgreSQL
    │
    ▼
GetById
    │
    ▼
GoogleCalendarService
    │
    ▼
Google Calendar
```

### Configuración en Google Cloud
1. **API habilitada:** `Google Calendar API`.
2. **Service Account:** configurada para crear, actualizar y eliminar eventos.
3. **Permisos:** se compartió el calendario con el `CLIENT_EMAIL` de la Service Account.

### Variables de Entorno y `appsettings.json`

```env
GOOGLE_CREDENTIALS_JSON=
```
> Contiene el JSON completo de credenciales generado en Google Cloud.

```json
{
  "GoogleCalendar": {
    "CalendarId": "primary"
  }
}
```

---

## 10. Seguridad y Rate Limiting

Registrado en el contenedor de dependencias mediante:

```csharp
builder.Services.AddRateLimiter(...)
```

* **Política de Lectura (`ReadPolicy`):** aplicada a peticiones `GET`.
* **Política de Escritura (`WritePolicy`):** aplicada a peticiones `POST`, `PUT`, `PATCH` y `DELETE`.

### Respuesta al exceder el límite

```json
{
  "success": false,
  "message": "Se ha excedido el límite de solicitudes."
}
```

---

## 11. Despliegue en Render

### Requisitos
* Repositorio en **GitHub** actualizado.

### Creación del Servicio
`Dashboard` → `New` → `Web Service`

### Configuración de Compilación y Ejecución
* **Root Directory:** `Backend`
* **Build Command:**
  ```bash
  dotnet restore
  dotnet publish -c Release
  ```
* **Start Command:**
  ```bash
  dotnet Backend.dll
  ```

### Variables de Entorno Requeridas
```env
ConnectionStrings__DefaultConnection
GOOGLE_CREDENTIALS_JSON
GoogleCalendar__CalendarId
```

---

## 12. Base de Datos y Procedimientos Almacenados

La persistencia se apoya en procedimientos almacenados agrupados por módulo:

### Psicólogas
* `usp_psicologas_get_by_id`
* `usp_psicologas_login`
* `usp_psicologas_update`

### Pacientes
* `usp_pacientes_create`
* `usp_pacientes_update`
* `usp_pacientes_delete`
* `usp_pacientes_get_all`
* `usp_pacientes_get_by_id`
* `usp_pacientes_obtener_o_crear`

### Citas
* `usp_citas_create`
* `usp_citas_update`
* `usp_citas_update_estado`
* `usp_citas_delete`
* `usp_citas_get_all`
* `usp_citas_get_by_id`

### Horarios Base
* `usp_horarios_base_create`
* `usp_horarios_base_delete`
* `usp_horarios_base_get_by_psicologa`

### Bloqueos de Agenda
* `usp_bloqueos_agenda_create`
* `usp_bloqueos_agenda_delete`
* `usp_bloqueos_agenda_get_by_psicologa`

---

## 13. Conclusión y Próximos Pasos

El backend consolida una arquitectura desacoplada (**Controller → Service → Repository → Dapper → PostgreSQL**) con soporte para gestión de pacientes, psicólogas, citas, horarios laborales, bloqueos de agenda, integración con **Google Calendar**, **Rate Limiting** y despliegue continuo en **Render**.

Esta base queda lista para evolucionar con futuras mejoras como **autenticación con JWT**, **envío de correos electrónicos** y **notificaciones automáticas**.