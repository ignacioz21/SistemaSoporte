# Práctica 4: Pruebas y seguridad del API

**Curso:** SC-701 Programación Avanzada Web (.NET)
**Estudiante:** Andres Martinez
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

La sal es un valor aleatorio que se agrega a la contraseña antes de calcular el hash y se guarda junto a él. En
nuestro código son 16 bytes nuevos en cada llamada a `Hashear`, por eso en la prueba A1 la misma contraseña da
hashes distintos. Así se evita el ataque con **rainbow tables** (tablas de hashes precalculados): sin sal, todos
los usuarios con la clave "123456" tendrían el mismo hash y bastaría buscarlo en la tabla. La guía de OWASP
recomienda hoy **600 000** iteraciones para PBKDF2 con SHA-256, y nosotros usamos 100 000, que es poco: cada
iteración hace más lento cada intento de adivinar la contraseña, así que con 6 veces menos un atacante prueba
claves 6 veces más rápido. Lo subiría a 600 000; como el número de iteraciones se guarda dentro del hash, las
contraseñas que ya existen seguirían funcionando.

**Fuente:** OWASP Password Storage Cheat Sheet,
https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html

### 2. JWT contra sesión con cookie: una ventaja y un riesgo de cada uno

**JWT.** Ventaja: el API no necesita consultar la base de datos para saber quién es el usuario, porque el token
ya trae sus datos (claims) y la firma demuestra que son auténticos. Riesgo: no se puede cancelar antes de que
venza; si alguien lo roba, lo puede usar hasta que expire (en nuestro API, 60 minutos).
**Sesión con cookie.** Ventaja: el servidor guarda los datos de los usuarios conectados, así que puede eliminar
una sesión en cualquier momento si lo quisiera. Riesgo: el navegador manda la cookie solo en cada petición a ese
sitio, aunque la provoque otra página. Si tengo la sesión abierta y entro a una página maliciosa que envía un
"borrar cliente" a mi sistema, el cliente se borraría. Este ataque se llama **CSRF**.

**Fuentes:** https://jwt.io/introduction y OWASP Cross-Site Request Forgery Prevention Cheat Sheet,
https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html

### 3. ¿Qué es un claim? ¿Cuáles lleva nuestro token? ¿Por qué nunca la contraseña ni su hash?

Un claim es un dato del usuario que va dentro del token. Nuestro token lleva cuatro claims: el id del usuario,
el nombre, el correo y el rol (el que revisa `[Authorize(Roles = ...)]` para decidir si da 403 o deja pasar),
además de los estándar de expiración, emisor y audiencia. Estos datos se usan en distintas situaciones dentro
del sistema sin tener que consultar la base de datos. No debería ir la contraseña, y tampoco su hash, porque el
token no está cifrado, solo firmado: cualquiera que lo tenga puede leer su contenido (por ejemplo pegándolo en
jwt.io), así que la contraseña se podría extraer sin problema. Con el hash, un atacante podría probar
contraseñas en su computadora hasta encontrar la que coincide.

**Fuente:** https://jwt.io/introduction

### 4. Diferencia entre 401 y 403 con un ejemplo del propio API

El `PUT /api/clientes/1` sin token devolvió **401** (captura 01) porque ese endpoint requiere un token para
poder usarse: si la petición no trae token, el API no sabe quién la está haciendo y no deja usar la función.
Con el token del agente devolvió **403** (captura 02): el agente sí trae un token válido, pero su rol no está
permitido para esa función, porque el PUT solo acepta los roles Admin y Supervisor. Es decir, el 401 significa
"no sé quién eres" y el 403 significa "sé quién eres, pero no tienes permiso para esta acción". Con los tokens
del supervisor y del admin, la misma petición devolvió 204 (capturas 03 y 04).

**Fuente:** MDN Web Docs, https://developer.mozilla.org/es/docs/Web/HTTP/Status/401 y
https://developer.mozilla.org/es/docs/Web/HTTP/Status/403

### 5. ¿Por qué la clave de firma del JWT no va en `appsettings.json`? ¿Dónde se guarda en desarrollo y en un servidor real?

La clave de firma del JWT no se escribe en `appsettings.json` porque ese archivo es parte del proyecto y viaja
con el código al repositorio, donde cualquiera podría verla. Con esa clave se firman los tokens, así que quien la
tenga podría extraerla y fabricar sus propios tokens, por ejemplo uno con el rol Admin, y el API los aceptaría
como válidos dentro del sistema. En desarrollo la guardé en User Secrets, que la deja en un archivo fuera de la
carpeta del proyecto (se ve con `dotnet user-secrets list --project API`). En un servidor real, como Azure, iría
en las variables de entorno de la aplicación (`Jwt__Clave`) o en Azure Key Vault, para evitar que sea extraída
y usada.

**Fuente:** Microsoft Learn, "Safe storage of app secrets in development in ASP.NET Core",
https://learn.microsoft.com/aspnet/core/security/app-secrets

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
- **C:** la IA me explicó los conceptos (claims, sal, CSRF) y me indicó qué fuentes consultar. Yo di las ideas
  de cada respuesta; la IA corrigió la redacción, me señaló lo que faltaba o estaba incorrecto (por ejemplo,
  que un hash no es cifrado) y completó algunas frases, y yo aprobé cada respuesta antes de colocarla.

Revisé y entiendo cada línea del código entregado.
