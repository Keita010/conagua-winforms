# Arquitectura

## Vista general

El sistema tiene dos proyectos .NET y una base de datos relacional. La aplicación de escritorio concentra la interfaz WinForms; `Conagua.Core` contiene el acceso a datos, las reglas de tarifas, la seguridad, la configuración y el respaldo para que la lógica no dependa de los formularios.

```mermaid
flowchart TB
    subgraph App["Conagua (WinForms, net10.0-windows)"]
        Forms["Formularios y Ui/GridStyle/Dialogs"]
        Images["Recursos gráficos propios"]
    end
    subgraph Core["Conagua.Core (net10.0)"]
        Data["Data: Ciudad, Colonia, Usuario, Tarifa, ConsumoMensual, UsuarioSistema, Servicio"]
        Security["Security: PasswordHasher, Roles, AppSession"]
        Database["Database: DatabaseConfig, DatabaseConnection, DatabaseBackup"]
    end
    DB[("MySQL / MariaDB")]
    Tools["mysqldump / mysql en PATH"]

    Forms --> Data
    Forms --> Security
    Forms --> Database
    Database --> DB
    Data --> Database
    Database --> Tools
    Tools --> DB
```

| Proyecto | Framework | Responsabilidad |
| -------- | --------- | --------------- |
| `src/Conagua` | `net10.0-windows` | Formularios WinForms, recursos, icono, punto de entrada y experiencia de usuario. |
| `src/Conagua.Core` | `net10.0` | Entidades y consultas SQL, cálculo de tarifas, autenticación, roles, configuración y respaldo. |
| `tests/Conagua.Tests` | `net10.0` | Pruebas unitarias de Core con xUnit. |

## Capas

- **Formularios (`src/Conagua/Forms`)**: `LoginForm`, `MenuForm`, `CiudadesForm`, `ColoniasForm`, `UsuariosForm`, `ConsumoMensualForm`, `TarifasForm` y `UsuariosSistemaForm`. La interfaz se construye en código con el tema común de `Ui`, las tablas usan `GridStyle` y los mensajes se centralizan en `Dialogs`. Esto mantiene un diseño uniforme sin depender de archivos de diseñador llenos de código generado.
- **Datos (`src/Conagua.Core/Data`)**: clases `Ciudad`, `Colonia`, `Usuario`, `Tarifa`, `ConsumoMensual`, `UsuarioSistema` y `Servicio` con operaciones CRUD, consultas parametrizadas y validaciones de integridad antes de eliminar registros relacionados.
- **Seguridad (`src/Conagua.Core/Security`)**: `PasswordHasher` implementa PBKDF2-SHA256 con 600 000 iteraciones, sal aleatoria de 16 bytes y comparación en tiempo constante. `Roles` define `ADMINISTRADOR` y `OPERADOR`. `AppSession` conserva el identificador, nombre y rol de la sesión.
- **Base de datos (`src/Conagua.Core/Database`)**: `DatabaseConfig` lee `CONAGUA_DB_*`; `DatabaseConnection` abre conexiones con `MySqlConnector` y libera la conexión si falla; `DatabaseBackup` ejecuta `mysqldump` y `mysql`.
- **Recursos (`src/Conagua/Resources`)**: icono, pantalla de acceso e ilustración de la portada generados para el proyecto y embebidos como recursos del ensamblado.

## Modelo de datos

El esquema está en `database/schema.sql`; todas las tablas usan InnoDB y `utf8mb4`.

| Tabla | Clave primaria | Columnas relevantes |
| ----- | -------------- | ------------------- |
| `ciudades` | `id` | `nombre` único. |
| `colonias` | `id` | `nombre`, `codigo_postal`, `ciudad_id` (FK a `ciudades`). Único por ciudad y nombre. |
| `servicios` | `id` | `tipo` único (`Doméstico`, `Comercial`, `Industrial` en los datos de ejemplo). |
| `tarifas` | `id` | `servicio_id` (FK), `consumo_min`, `consumo_max`, `cuota` (`DECIMAL(10,2)`). Restricciones `CHECK` para valores no negativos y rango ordenado. |
| `usuarios` | `id` | `nombre`, `fecha_registro`, `calle`, `num_casa`, `colonia_id` (FK), `telefono`, `servicio_id` (FK). |
| `consumos_mensuales` | `id` | `usuario_id` (FK), `tarifa_id` (FK), `consumo_m3`, `fecha_consumo`, `cuota` histórica. |
| `usuarios_sistema` | `id` | `usuario` único, `clave_hash`, `rol` (`ADMINISTRADOR` u `OPERADOR`). |

Vistas:

- `vista_usuarios`: une `usuarios`, `colonias` y `servicios` para el catálogo.
- `vista_tarifas`: une `tarifas` y `servicios` para el catálogo de cuotas.
- `vista_consumos`: une `consumos_mensuales`, `usuarios`, `tarifas` y `servicios` para el listado de consumos.

Las llaves foráneas usan `ON DELETE RESTRICT`. Además, la capa de datos comprueba relaciones antes de eliminar y muestra mensajes comprensibles al usuario (por ejemplo, una ciudad con colonias o una tarifa asociada a consumos). El detalle de las decisiones de esquema está en [ADR 0004](adr/0004-esquema-limpio-y-cuota-historica.md).

## Reglas de negocio

### Tarifas

- Una tarifa pertenece a un servicio y cubre el rango inclusivo `[consumo_min, consumo_max]`.
- Los rangos de un mismo servicio no pueden traslaparse. La aplicación valida el traslape antes de guardar y las pruebas cubren la detección de límites compartidos.
- Para un consumo dado, `Tarifa.Seleccionar` busca la tarifa cuyo rango contiene el consumo; si no existe ninguna, informa el error y no permite guardar el consumo.
- Al guardar un consumo se almacena la tarifa aplicada y su cuota como cuota histórica.

### Eliminación protegida

- No se elimina una ciudad con colonias ni una colonia con usuarios.
- No se elimina un usuario con consumos ni una tarifa asociada a consumos.
- No se elimina el usuario del sistema de la sesión actual ni se deja el sistema sin administradores; tampoco se permite que el administrador cambie su propio rol durante la sesión.

## Roles y acceso

| Módulo | `ADMINISTRADOR` | `OPERADOR` |
| ------ | --------------- | ---------- |
| Ciudades, colonias y usuarios | CRUD | CRUD |
| Consumo mensual | CRUD | CRUD |
| Tarifas | CRUD | Sin acceso |
| Usuarios del sistema | CRUD | Sin acceso |
| Respaldo y restauración | Sí | Sin acceso |

`LoginForm` valida usuario y contraseña contra `usuarios_sistema`; `AppSession` guarda el rol y `MenuForm` oculta las opciones administrativas cuando la sesión es de operador. Además, `TarifasForm` y `UsuariosSistemaForm` vuelven a comprobar el rol al cargarse y las operaciones de respaldo/restauración usan `ExigirAdministrador`.

## Flujos principales

### Inicio y cierre de sesión

`UsuarioSistema.Autenticar` consulta el hash y el rol por nombre de usuario, verifica con `PasswordHasher.Verify` y devuelve el identificador y el rol normalizado. Al iniciar sesión se abre `MenuForm`; al elegir **Sesión → Cerrar sesión**, el menú se cierra, se limpia `AppSession` y se vuelve a mostrar la pantalla de acceso sin reiniciar la aplicación. Si el menú se cierra con la X o con **Salir**, se termina la aplicación.

### Catálogos

Los catálogos cargan su tabla desde Core y comparten el patrón Nuevo, Guardar, Eliminar y Salir. Al seleccionar una fila se consultan los datos del registro, se cargan en los campos y Guardar actualiza; con Nuevo se limpia la selección y Guardar inserta. Los combos de ciudades, colonias y servicios se llenan desde la base. Los errores de validación se muestran con `Dialogs.Warn` y los errores inesperados o de base con `Dialogs.Error`.

### Consumo mensual

1. Se captura el ID del usuario y se presiona Enter; `Usuario.Consulta` carga nombre, calle, número, teléfono y servicio, y bloquea el campo de ID.
2. Se captura el consumo en metros cúbicos y se elige la fecha. Al salir del campo o guardar, `Tarifa.ObtenerAplicable` busca la tarifa del servicio del usuario y actualiza la cuota y el rango mostrados.
3. Guardar registra un consumo nuevo o actualiza el seleccionado, almacenando `tarifa_id`, `consumo_m3`, `fecha_consumo` y `cuota`.
4. Seleccionar una fila de la tabla carga el consumo y su usuario para editarlo o eliminarlo.

### Respaldo y restauración

`DatabaseBackup.Backup` ejecuta `mysqldump --host=... --port=... --user=... --default-character-set=utf8mb4 --single-transaction --no-tablespaces --result-file=... <base>`. `DatabaseBackup.Restore` ejecuta `mysql` con los mismos datos de conexión, escribe el archivo SQL en la entrada estándar y espera el código de salida.

Ambos procesos usan `ProcessStartInfo.ArgumentList`, `UseShellExecute = false`, `CreateNoWindow = true` y pasan la contraseña por `MYSQL_PWD`. La restauración lee el archivo línea por línea y quita las cláusulas `DEFINER=...` de las sentencias `CREATE` para que las vistas puedan crearse con un usuario que solo tiene permisos sobre la base. Los detalles están en [ADR 0003](adr/0003-respaldo-restauracion.md).

## Manejo de errores

- Cada operación de formulario atrapa excepciones y muestra un mensaje específico; las excepciones de negocio (`InvalidOperationException`, `ArgumentException`) se presentan como advertencia con su texto.
- `Dialogs.Error` distingue duplicados de MySQL, errores de conexión y errores generales.
- `Program` registra `Application.ThreadException` para mostrar un mensaje amigable si un evento no controla una excepción.

## Decisiones y compromisos

- **Acceso síncrono con `using`**: la aplicación es local y monousuario; se mantiene la simplicidad de WinForms sin convertir eventos a `async/await`.
- **Interfaz en código**: los formularios usan `Ui`, `GridStyle` y `Dialogs` para evitar copiar propiedades de diseñador y mantener el mismo tema; el costo es que el diseñador visual de Visual Studio no muestra la vista previa.
- **Hashes y credenciales**: PBKDF2-SHA256 con 600 000 iteraciones (OWASP) y configuración por entorno; el proyecto no requiere un servicio externo de secretos.
- **Respaldo con herramientas del cliente**: se prefiere `mysqldump`/`mysql` por ser el mecanismo estándar de MySQL/MariaDB; implica tener esas herramientas en el `PATH`.
- **Sin triggers de negocio**: las reglas de rango y cuota se validan en la aplicación para poder probarlas con xUnit y dar mensajes claros; el esquema aporta restricciones `CHECK` y llaves foráneas como última defensa.
- **Limitaciones conocidas**: no hay reportes, exportaciones, facturación electrónica, historial de pagos ni gestión de múltiples sucursales; las vistas y el respaldo requieren MySQL 8.0+ o MariaDB 10.5+; el ejecutable no está firmado digitalmente.

## Pruebas

Las pruebas unitarias cubren el hash y verificación de contraseñas (incluidos los hashes de demostración del esquema), la lectura de variables de entorno, la construcción segura de argumentos de respaldo y restauración, la limpieza de `DEFINER`, la selección de tarifas por límites de rango, la detección de traslapes, los roles y `AppSession`, y validaciones previas a conexión de `UsuarioSistema`. Durante la preparación de la versión 1.0.0 también se ejecutaron pruebas de integración contra MariaDB 11.8 para CRUD, autenticación, protección de último administrador y ciclo completo de respaldo/restauración, además de recorridos de la interfaz con el binario `win-x64`.
