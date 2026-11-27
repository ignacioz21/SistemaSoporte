# Práctica 4: Pruebas y seguridad del API

**Curso:** SC-701 Programación Avanzada Web (.NET)
**Estudiante:** <su nombre>
**Rama:** `practica4`

## Resumen de lo entregado

| Parte | Qué se hizo | Dónde |
|---|---|---|
| A1 | 5 pruebas de `HasherPassword` | `Pruebas/Flujo/HasherPasswordTests.cs` |
| A2 | 5 pruebas de `AutenticacionFlujo` con Moq | `Pruebas/Flujo/AutenticacionFlujoTests.cs` |
| A3 | 3 pruebas de `EtiquetaFlujo` con Moq | `Pruebas/Flujo/EtiquetaFlujoTests.cs` |
| B | Rol `Supervisor`, semilla idempotente por correo, `PUT /api/clientes/{id}` solo para Admin y Supervisor | `Usuario.cs`, `SemillaDatos.cs`, `ClientesController.cs`, `API.http` |
| C | Investigación | este archivo |

`dotnet test` en la raíz: 41 pruebas en verde.

---

## Parte C: Investigación

### 1. ¿Qué es una sal (salt) y qué ataque evita? ¿Qué opino de 100 000 iteraciones?

<!-- 4 a 8 líneas con sus palabras -->

**Fuente:**

### 2. JWT contra sesión con cookie: una ventaja y un riesgo de cada uno

<!-- 4 a 8 líneas con sus palabras -->

**Fuente:**

### 3. ¿Qué es un claim? ¿Cuáles lleva nuestro token? ¿Por qué nunca la contraseña ni su hash?

<!-- 4 a 8 líneas con sus palabras -->

**Fuente:**

### 4. Diferencia entre 401 y 403 con un ejemplo del propio API

<!-- 4 a 8 líneas con sus palabras; use las evidencias de abajo -->

**Fuente:**

### 5. ¿Por qué la clave de firma del JWT no va en `appsettings.json`? ¿Dónde se guarda en desarrollo y en un servidor real?

<!-- 4 a 8 líneas con sus palabras -->

**Fuente:**

---

## Evidencias de la Parte B

Peticiones `PUT /api/clientes/1` hechas desde Scalar (`http://localhost:5190/scalar/v1`).
Las mismas peticiones están en `API/API.http`, sección "PRÁCTICA 4".

| # | Petición | Esperado | Obtenido | Captura |
|---|---|---|---|---|
| 1 | Sin token | 401 | 401 Unauthorized | [01-sin-token-401.png](docs/evidencia/01-sin-token-401.png) |
| 2 | Token de `agente@soporte.local` | 403 | 403 Forbidden | [02-agente-403.png](docs/evidencia/02-agente-403.png) |
| 3 | Token de `supervisor@soporte.local` | 204 | 204 No Content | [03-supervisor-204.png](docs/evidencia/03-supervisor-204.png) |
| 4 | Token de `admin@soporte.local` | 204 | 204 No Content | [04-admin-204.png](docs/evidencia/04-admin-204.png) |

En las capturas 3 y 4 el token aparece recortado en el encabezado `Authorization`; la 3 se tomó con el
token del Supervisor y la 4 con el del Admin.

![Sin token: 401](docs/evidencia/01-sin-token-401.png)
![Agente: 403](docs/evidencia/02-agente-403.png)
![Supervisor: 204](docs/evidencia/03-supervisor-204.png)
![Admin: 204](docs/evidencia/04-admin-204.png)

---

## Declaración de uso de herramientas (sección 9)

Usé **Claude Code** (asistente de IA de Anthropic) en esta práctica para:

- Configurar el entorno: apuntar el repositorio local a mi fork, crear la rama `practica4` y conectar el API
  a SQL Server en Docker guardando la cadena de conexión en User Secrets.
- Explicarme paso a paso qué pedía cada parte del enunciado y cómo funcionan xUnit, Moq (`Setup`, `Verify`,
  `It.IsAny`, `Times`) y `[Authorize(Roles = ...)]`.
- **A1:** escribí yo las 5 pruebas; la IA revisó los nombres y redactó el comentario que explica por qué dos
  hashes de la misma clave son distintos.
- **A2:** escribí yo la estructura de la clase y la prueba de login correcto; la IA escribió las otras 4 pruebas.
- **A3:** la IA escribió las 3 pruebas.
- **B:** agregué yo `Supervisor` al enum y al arreglo de la semilla; la IA hizo la semilla idempotente por
  correo, agregó el `[Authorize]` al `PUT` y preparó las peticiones de `API.http`. Las capturas las tomé yo.
- **C:** la IA me indicó qué fuentes consultar. Las respuestas las escribí yo con mis palabras.

Revisé y entiendo cada línea del código entregado.
