# Prueba técnica Monolegal – Recordatorios de facturas

Aplicación que revisa las facturas de los clientes almacenadas en **MongoDB**, envía un correo según su estado y actualiza el estado en la base de datos. Incluye una interfaz gráfica en **Angular** con el resumen de todas las facturas.

| Estado actual | Correo que se envía | Nuevo estado |
|---|---|---|
| `primerrecordatorio` | Aviso de que la factura pasó a segundo recordatorio | `segundorecordatorio` |
| `segundorecordatorio` | Aviso de que el servicio será desactivado | `desactivado` |
| `desactivado` | No se procesa | — |

El estado **solo se actualiza si el correo se envió correctamente**; si el envío falla, la factura queda igual y se reporta en el resultado para reintentarla.

## Tecnologías

- **Backend:** .NET 11, C#, ASP.NET Core Web API (Visual Studio 2026)
- **Base de datos:** MongoDB (driver oficial `MongoDB.Driver`)
- **Correo:** MailKit vía SMTP (pruebas con Mailtrap)
- **Pruebas unitarias:** xUnit + Moq
- **Frontend:** Angular

## Arquitectura

Solución organizada por capas (arquitectura limpia). Las dependencias apuntan hacia el dominio:

```
Api  ──►  Application  ──►  Domain
 │             ▲
 └──►  Infrastructure
```

| Proyecto | Responsabilidad |
|---|---|
| `Monolegal.Facturas.Domain` | Entidades `Cliente` y `Factura`, y la regla de cambio de estado (`Factura.AvanzarEstado()`) |
| `Monolegal.Facturas.Application` | Interfaces (`IFacturaRepository`, `IClienteRepository`, `IEmailService`), el proceso `ProcesadorRecordatorios` y la consulta `ConsultaFacturas` |
| `Monolegal.Facturas.Infrastructure` | Implementaciones: repositorios MongoDB y servicio de correo SMTP |
| `Monolegal.Facturas.Api` | Endpoints REST, ejecución en segundo plano (`EjecutorRecordatorios`) y configuración de la **inyección de dependencias** (`Program.cs`) |
| `Monolegal.Facturas.Tests` | Pruebas unitarias del dominio y del proceso |
| `frontend/` | Interfaz gráfica en Angular |

### Principios aplicados

- **Responsabilidad única (S):** cada clase tiene un solo motivo de cambio (la regla de estados vive en `Factura`, el texto del correo en `MensajeRecordatorio`, el envío en `SmtpEmailService`).
- **Abierto/cerrado (O):** se puede cambiar el proveedor de correo o la base de datos agregando una nueva implementación, sin modificar el proceso.
- **Segregación de interfaces (I):** interfaces pequeñas y específicas para facturas, clientes y correo.
- **Inversión de dependencias (D):** `ProcesadorRecordatorios` depende de interfaces; las implementaciones reales se inyectan en `Program.cs` y en las pruebas se usan simulaciones con Moq.
- **Encapsulamiento:** el estado de la factura tiene `private set` y solo cambia mediante `AvanzarEstado()`.
- **Configuración fuera del código:** cadena de conexión y SMTP en `appsettings.json`; las credenciales en *User Secrets* (nunca en el repositorio).

## Requisitos

- [.NET SDK 11](https://dotnet.microsoft.com/download) (el proyecto apunta a `net11.0`; viene incluido en Visual Studio 2026 con la carga de trabajo *ASP.NET y desarrollo web*)
- [MongoDB Community Server](https://www.mongodb.com/try/download/community) en `mongodb://localhost:27017`
- [Node.js](https://nodejs.org/) 20 o superior y Angular CLI: `npm install -g @angular/cli`
- Una cuenta gratuita de [Mailtrap](https://mailtrap.io/) (Email Testing / Sandbox) para recibir los correos de prueba

## Cómo ejecutar

### 1. Cargar los datos de prueba (3 clientes, 6 facturas)

Desde la consola de MongoDB Compass (`>_`) o con mongosh:

```
mongosh --file scripts/datos-prueba.js
```

### 2. Configurar las credenciales de correo

En la carpeta del repositorio, con las credenciales SMTP del sandbox de Mailtrap:

```
dotnet user-secrets set "Smtp:Usuario" "SU_USUARIO" --project src/Monolegal.Facturas.Api
dotnet user-secrets set "Smtp:Clave" "SU_CLAVE" --project src/Monolegal.Facturas.Api
```

En Visual Studio también se puede hacer con clic derecho en el proyecto Api → **Administrar secretos de usuario**.

### 3. Confiar en el certificado de desarrollo HTTPS

Solo la primera vez en cada equipo (necesario para que el navegador permita al frontend llamar a la API por https):

```
dotnet dev-certs https --trust
```

### 4. Ejecutar la API

```
dotnet run --project src/Monolegal.Facturas.Api --launch-profile https
```

O en Visual Studio: proyecto de inicio `Monolegal.Facturas.Api`, botón **▶ https**. La dirección aparece en `src/Monolegal.Facturas.Api/Properties/launchSettings.json`.

### 5. Ejecutar el frontend

```
cd frontend
npm install
ng serve
```

Abrir http://localhost:4200. Si la API usa otro puerto https, ajustarlo en `frontend/src/app/facturas.service.ts` (`apiUrl`).

### 6. Ejecutar las pruebas unitarias

```
dotnet test
```

O en Visual Studio: **Prueba → Ejecutar todas las pruebas** (7 pruebas).

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/facturas` | Resumen: total, valor total, cantidad por estado y lista de facturas con su cliente |
| `POST` | `/api/recordatorios/procesar` | Inicia el proceso en segundo plano y responde de inmediato (`202 Accepted`; `409` si ya hay uno en ejecución) |
| `GET` | `/api/recordatorios/estado` | Indica si el proceso está en ejecución y el resultado de la última ejecución (procesadas, fallidas y detalle) |

Ejemplos listos para ejecutar en `src/Monolegal.Facturas.Api/Monolegal.Facturas.Api.http`.

## Pruebas unitarias

| Prueba | Verifica |
|---|---|
| `AvanzarEstado_DesdePrimerRecordatorio_PasaASegundoRecordatorio` | Regla de estados |
| `AvanzarEstado_DesdeSegundoRecordatorio_PasaADesactivado` | Regla de estados |
| `AvanzarEstado_DesdeDesactivado_LanzaExcepcion` | Una factura desactivada no avanza |
| `Procesar_PrimerRecordatorio_EnviaCorreoYPasaASegundo` | Envío de correo y actualización |
| `Procesar_SegundoRecordatorio_EnviaCorreoYPasaADesactivado` | Envío de aviso y actualización |
| `Procesar_SiFallaElCorreo_NoActualizaElEstado` | Si el correo falla, el estado no cambia |
| `Procesar_ClienteInexistente_NoEnviaCorreo` | Facturas sin cliente válido no se procesan |

## Consideraciones y mejoras futuras

- **Límite de envío de Mailtrap:** el plan gratuito limita los correos por cada 10 segundos. Por eso el servicio de correo espera solo el tiempo necesario entre envíos, configurable en `Smtp:PausaEntreEnviosMs` (10 000 ms); con un proveedor de producción se puede poner en `0` sin cambiar código.
- **Proceso en segundo plano:** el proceso se ejecuta en segundo plano (`EjecutorRecordatorios`) para que la API responda de inmediato; el frontend consulta el estado cada 2 segundos y actualiza la tabla en vivo. Como mejora, podría ejecutarse automáticamente con una tarea programada (`BackgroundService` / Hangfire).
- **Reintentos automáticos** con política de reintento (Polly) para fallos temporales del servidor de correo.
- **Consistencia correo–estado:** si el correo se envía pero falla la actualización en la base de datos, el siguiente proceso volvería a enviarlo; podría resolverse con un registro de envíos (patrón *outbox*).
