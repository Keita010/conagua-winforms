# Historial de cambios

Todos los cambios relevantes de este proyecto se documentan en este archivo. El formato sigue las recomendaciones de [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y el proyecto usa [Versionado Semántico](https://semver.org/lang/es/).

## [1.0.0] - 2026-12-19

Primera versión pública del Sistema de Gestión CONAGUA, reconstruida y modernizada a partir de los PDF y del modelo MySQL Workbench originales.

### Añadido

- Aplicación WinForms completa sobre .NET 10 LTS con login, menú, catálogos de ciudades, colonias y usuarios, consumo mensual, tarifas y usuarios del sistema.
- Biblioteca `Conagua.Core` (`net10.0`) separada de la interfaz, con acceso a datos parametrizado mediante `MySqlConnector` 3.0.0.
- Autenticación con PBKDF2-SHA256 (600 000 iteraciones, sal aleatoria y comparación en tiempo constante) y roles `ADMINISTRADOR` y `OPERADOR`.
- Pantalla de usuarios del sistema con creación, cambio de rol, restablecimiento opcional de contraseña y eliminación, con protección para el usuario de la sesión y el último administrador.
- Respaldo y restauración desde el menú de Administración usando `mysqldump` y `mysql` con `ProcessStartInfo.ArgumentList`, `MYSQL_PWD` y sin `cmd.exe`.
- Limpieza de cláusulas `DEFINER` durante la restauración para que un usuario con permisos solo sobre su base pueda restaurar vistas sin privilegios globales.
- Configuración de la conexión mediante las variables `CONAGUA_DB_HOST`, `CONAGUA_DB_PORT`, `CONAGUA_DB_USER`, `CONAGUA_DB_PASSWORD` y `CONAGUA_DB_NAME`.
- Corte automático de tarifa según el servicio del usuario y el rango de consumo, con validación de rangos no traslapados y cuota histórica guardada en cada consumo.
- Esquema SQL en `database/schema.sql` con claves primarias, claves foráneas, restricciones `CHECK`, índices, vistas corregidas y datos ficticios de demostración.
- Pruebas unitarias con xUnit para hash de contraseñas, configuración de entorno, argumentos de respaldo/restauración, cálculo de tarifas, roles y validaciones.
- Integración continua en GitHub Actions sobre Windows que compila, ejecuta las pruebas y publica el ejecutable autocontenido.
- Documentación de arquitectura y desarrollo, glosario, ADRs, política de seguridad, plantillas de issues, capturas, banner y recursos gráficos propios.

### Cambiado

- Reconstrucción del proyecto que antes existía solo como código C# dentro de los PDF `14-MENÚCONAGUA.pdf` y `15-TrabajoExtra.pdf` y como modelo `dbConagua.mwb`.
- Migración de la tecnología legada (`MySql.Data`, SQL por concatenación, credenciales fijas y `SHA1`) a .NET 10, `MySqlConnector` 3.0 y consultas parametrizadas.
- Sustitución de los nombres de formularios generados (`frmMenú`, `sesiones`, `tarifas`) por formularios con responsabilidades claras y navegación que reutiliza el menú en lugar de crear instancias ocultas.
- Esquema normalizado en `snake_case`; `sesiones` pasa a `usuarios_sistema` con rol y hash PBKDF2, y la cuota se almacena en `consumos_mensuales`.
- Interfaz unificada con tablas de selección, formularios de edición consistentes y botones Nuevo, Guardar, Eliminar y Salir.
- Los formularios de tarifas y usuarios del sistema, así como respaldo y restauración, quedan restringidos al rol `ADMINISTRADOR`.

### Corregido

- Inyección SQL en el login y en todas las consultas construidas con concatenación.
- Contraseñas almacenadas con `SHA1` sin sal en la tabla de sesiones; ahora se usa PBKDF2-SHA256 con sal aleatoria.
- `frmConsumo` fallaba al convertir la selección del servicio sin validar nulo, guardaba tarifa `0` cuando ningún rango cubría el consumo y no llamaba a `CalcularTarifa` antes de guardar.
- El `INSERT` de consumo mensual enviaba cinco valores contra una tabla de seis columnas y nunca llenaba `ConsCuota`; además el modelo usaba la columna `idConsumo Mensual` con espacio.
- `viewimpuestos` no incluía `idConsumoMensual`, que el formulario intentaba leer, y `vistatarifas` no existía en el modelo.
- Los formularios de ciudades y colonias mostraban mensajes de éxito aunque fallara el SQL y no restablecían correctamente los botones.
- La conexión compartida y el `DataTable` estático de `Conexion` filtraban recursos y ocultaban errores; ahora las conexiones y comandos se liberan con `using` y los errores se informan.
- Se protegieron las eliminaciones con relaciones activas: ciudad con colonias, colonia con usuarios, usuario con consumos y tarifa asociada a consumos.
- Se corrigió la navegación que creaba múltiples formularios de menú y se agregó el cierre de sesión.

### Seguridad

- Se eliminaron las credenciales fijas de root escritas en el código.
- Se eliminó el SQL armado por concatenación y se reemplazó por parámetros.
- No se incluyen los PDFs originales con nombre y matrícula en el repositorio público; las capturas y los datos de ejemplo son ficticios.
- El respaldo y la restauración verifican el rol administrador, no abren consola de comandos y no exponen la contraseña en los argumentos del proceso.

### Eliminado

- Dependencia de `MySql.Data`, clase `Conexion` con estado estático, código duplicado de apertura de formularios y formatos heredados del código embebido en PDF.
- Archivos de compilación y configuración local de Visual Studio.

[1.0.0]: https://github.com/Keita010/conagua-winforms/releases/tag/v1.0.0
