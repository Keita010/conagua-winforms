![Sistema de Gestión CONAGUA](docs/banner.png)

# Sistema de Gestión CONAGUA

[![Última versión](https://img.shields.io/github/v/release/Keita010/conagua-winforms?display_name=tag&style=for-the-badge&label=Release)](https://github.com/Keita010/conagua-winforms/releases/latest)
[![.NET 10](https://img.shields.io/badge/.NET-10%20LTS-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=for-the-badge&logo=windows&logoColor=white)](#requisitos)
[![MySQL / MariaDB](https://img.shields.io/badge/MySQL%208%20%7C%20MariaDB%2010.5%2B-4479A1?style=for-the-badge&logo=mysql&logoColor=white)](#requisitos)
[![Licencia MIT](https://img.shields.io/badge/Licencia-MIT-2ea44f?style=for-the-badge)](LICENSE)
[![CI](https://github.com/Keita010/conagua-winforms/actions/workflows/ci.yml/badge.svg)](https://github.com/Keita010/conagua-winforms/actions/workflows/ci.yml)

Sistema de Gestión CONAGUA es una aplicación de escritorio para Windows que organiza el catálogo de usuarios del servicio de agua, sus colonias y ciudades, las tarifas por rango de consumo y el registro de consumos mensuales. La interfaz está hecha con Windows Forms sobre .NET 10 y la información se guarda en MySQL o MariaDB.

Es un proyecto académico independiente, sin afiliación con la Comisión Nacional del Agua. Empezó como práctica individual de Tercer semestre y se reconstruyó y modernizó para publicarse bajo licencia MIT.

## Capturas

| | |
| :---: | :---: |
| <img src="screenshots/login.png" width="420" alt="Pantalla de inicio de sesión"> <br> **Inicio de sesión** | <img src="screenshots/menu.png" width="420" alt="Menú principal de administrador"> <br> **Menú principal** |
| <img src="screenshots/ciudades.png" width="420" alt="Catálogo de ciudades"> <br> **Catálogo de ciudades** | <img src="screenshots/colonias.png" width="420" alt="Catálogo de colonias"> <br> **Catálogo de colonias** |
| <img src="screenshots/usuarios.png" width="420" alt="Catálogo de usuarios"> <br> **Catálogo de usuarios** | <img src="screenshots/consumo.png" width="420" alt="Registro de consumo mensual"> <br> **Consumo mensual** |
| <img src="screenshots/tarifas.png" width="420" alt="Catálogo de tarifas"> <br> **Tarifas por consumo** | <img src="screenshots/usuarios-sistema.png" width="420" alt="Usuarios del sistema"> <br> **Usuarios del sistema** |

## Características

- **Acceso con roles.** El inicio de sesión valida contra la base de datos y guarda las contraseñas con PBKDF2-SHA256 (600 000 iteraciones y sal aleatoria). Los roles disponibles son `ADMINISTRADOR` y `OPERADOR`.
- **Catálogos completos.** Ciudades, colonias y usuarios permiten crear, consultar, modificar y eliminar, con validaciones y combos relacionados entre colonias, ciudades y servicios.
- **Tarifas por rango.** Cada tarifa pertenece a un servicio y cubre un rango de consumo en metros cúbicos. La aplicación rechaza rangos traslapados y muestra la cuota en formato de moneda.
- **Consumo mensual con cálculo automático.** Al cargar un usuario y capturar el consumo, la aplicación busca la tarifa que corresponde a su servicio y muestra la cuota y el rango aplicado. La cuota se guarda como parte del consumo histórico.
- **Usuarios del sistema.** El administrador puede crear cuentas, cambiar su rol, restablecer contraseñas y eliminarlas, con protección para el usuario de la sesión actual y el último administrador.
- **Respaldo y restauración.** Desde el menú de Administración se genera un archivo `.sql` o se restaura uno existente con `mysqldump` y `mysql`, sin abrir una consola de comandos y sin escribir la contraseña en los argumentos.
- **Configuración por variables de entorno.** La conexión a la base de datos no tiene credenciales escritas en el código.
- **Pruebas y CI.** Las pruebas unitarias usan xUnit y GitHub Actions compila, ejecuta las pruebas y publica el ejecutable en un runner de Windows.

## Requisitos

- Windows 10 u 11 de 64 bits.
- MySQL 8.0 o MariaDB 10.5 en adelante.
- Para respaldar y restaurar desde la aplicación: `mysqldump` y `mysql` disponibles en el `PATH` (vienen con el cliente de MySQL/MariaDB).
- El ejecutable de Releases es autocontenido; no necesitas instalar .NET por separado.

## Descarga

La versión más reciente está en [GitHub Releases](https://github.com/Keita010/conagua-winforms/releases/latest). Cada versión publica:

- `Conagua-v1.0.0-win-x64.exe`: aplicación completa para Windows x64.
- `Conagua-v1.0.0-win-x64.exe.sha256`: suma de comprobación SHA-256.

Para verificar la descarga en PowerShell:

```powershell
Get-FileHash .\Conagua-v1.0.0-win-x64.exe -Algorithm SHA256
```

El resultado debe coincidir con el hash del archivo `.sha256`. El ejecutable no está firmado con un certificado de código, así que Windows SmartScreen puede mostrar un aviso la primera vez que se abre.

## Puesta en marcha

### 1. Crear la base de datos

Importa el esquema incluido en `database/schema.sql`:

```bash
mysql -u root -p < database/schema.sql
```

El script crea la base `conaguadb`, las tablas `ciudades`, `colonias`, `servicios`, `tarifas`, `usuarios`, `consumos_mensuales` y `usuarios_sistema`, tres vistas de consulta y datos ficticios de demostración. Después crea un usuario para la aplicación:

```sql
CREATE USER 'conagua_user'@'localhost' IDENTIFIED BY 'cambia-esta-clave';
GRANT ALL PRIVILEGES ON conaguadb.* TO 'conagua_user'@'localhost';
FLUSH PRIVILEGES;
```

Puedes usar otro usuario siempre que tenga permisos para leer y escribir en `conaguadb`.

### 2. Configurar las variables de entorno

En PowerShell, antes de abrir el ejecutable:

```powershell
$env:CONAGUA_DB_HOST = "127.0.0.1"
$env:CONAGUA_DB_PORT = "3306"
$env:CONAGUA_DB_USER = "conagua_user"
$env:CONAGUA_DB_PASSWORD = "cambia-esta-clave"
$env:CONAGUA_DB_NAME = "conaguadb"
```

| Variable | Valor predeterminado | Descripción |
| -------- | -------------------- | ----------- |
| `CONAGUA_DB_HOST` | `127.0.0.1` | Servidor de MySQL o MariaDB. |
| `CONAGUA_DB_PORT` | `3306` | Puerto del servidor. |
| `CONAGUA_DB_USER` | `conagua_user` | Usuario de la base de datos. |
| `CONAGUA_DB_PASSWORD` | vacío | Contraseña del usuario. |
| `CONAGUA_DB_NAME` | `conaguadb` | Nombre de la base de datos. |

### 3. Iniciar sesión

La base de ejemplo incluye dos cuentas:

| Usuario | Contraseña | Rol |
| ------- | ---------- | --- |
| `admin` | `admin123` | `ADMINISTRADOR` |
| `operador` | `operador123` | `OPERADOR` |

Esas contraseñas son públicas. Antes de usar datos reales entra con `admin`, abre **Administración → Usuarios del sistema**, selecciona tu cuenta, escribe una contraseña nueva y guarda. Repite el cambio con `operador` o elimina las cuentas de ejemplo cuando ya tengas tus propios usuarios.

### 4. Abrir la aplicación

Ejecuta `Conagua.exe`. La aplicación abre la pantalla de acceso; si la conexión falla, revisa que MySQL/MariaDB esté activo y que las variables `CONAGUA_DB_*` correspondan a tu servidor.

## Uso

### Permisos por rol

| Módulo | `ADMINISTRADOR` | `OPERADOR` |
| ------ | --------------- | ---------- |
| Ciudades, colonias y usuarios | Crear, consultar, modificar y eliminar | Crear, consultar, modificar y eliminar |
| Consumo mensual | Crear, consultar, modificar y eliminar | Crear, consultar, modificar y eliminar |
| Tarifas | Sí | No |
| Usuarios del sistema | Sí | No |
| Respaldo y restauración | Sí | No |

<img src="screenshots/menu-operador.png" width="420" alt="Menú principal con rol de operador">

El menú **Administración** solo aparece para las sesiones de administrador. Para cambiar de cuenta usa **Sesión → Cerrar sesión**; la aplicación regresa a la pantalla de acceso sin cerrarse.

### Catálogos

En **Catálogos** están Ciudades, Colonias y Usuarios. Cada pantalla muestra una tabla con los registros existentes. Al seleccionar una fila se cargan sus datos en los campos superiores y **Guardar** actualiza el registro; con **Nuevo** se limpia la selección y **Guardar** inserta un registro nuevo. **Eliminar** pide confirmación antes de borrar.

- En colonias se elige la ciudad y el código postal es opcional, pero si se captura debe ser numérico.
- En usuarios se capturan nombre, fecha de registro, calle, número, colonia, teléfono y servicio. El teléfono es opcional y solo acepta dígitos.
- No se puede eliminar una ciudad que tenga colonias, una colonia con usuarios ni un usuario con consumos registrados.

### Consumo mensual

1. Escribe el ID del usuario y presiona Enter. La aplicación carga su nombre, calle, número, teléfono y servicio, y bloquea el campo de ID.
2. Captura el consumo en metros cúbicos. Al salir del campo se calculan la cuota y el rango de tarifa aplicables según el servicio del usuario.
3. Elige la fecha y presiona **Guardar**. Si el consumo no tiene una tarifa configurada para su servicio, la aplicación muestra el aviso y no guarda el registro.
4. Para editar un consumo existente, selecciona su fila en la tabla; **Guardar** actualiza la cuota con la tarifa vigente y **Eliminar** borra el consumo tras confirmar.
5. **Nuevo** limpia el formulario para registrar otro consumo.

### Tarifas

Disponible solo para administradores. Cada tarifa se define con un servicio, consumo mínimo, consumo máximo y cuota. Los valores no pueden ser negativos, el máximo debe ser mayor o igual al mínimo y los rangos del mismo servicio no deben traslaparse. Al eliminar una tarifa que ya está asociada a consumos, la aplicación lo impide.

### Usuarios del sistema

Disponible solo para administradores. Permite crear una cuenta con usuario, contraseña y rol; al seleccionar una cuenta existente se puede cambiar su rol y, si se escribe una contraseña nueva, restablecerla (dejar el campo vacío conserva la contraseña actual). El nombre de usuario no cambia al editar una cuenta existente.

La aplicación impide eliminar la cuenta con la que se inició sesión, eliminar el último administrador, degradar al último administrador y cambiar el rol de la propia cuenta durante la sesión activa. Las contraseñas deben tener al menos 8 caracteres.

### Respaldo y restauración

En **Administración → Respaldar BD** se elige la ruta del archivo `.sql`. **Restaurar BD** pide confirmación porque reemplaza los datos actuales. Ambas opciones requieren que `mysqldump` y `mysql` estén en el `PATH` y que el usuario de base de datos tenga permisos suficientes sobre `conaguadb`.

## Datos de demostración

| Elemento | Contenido |
| -------- | --------- |
| Base de datos | `conaguadb` |
| Usuarios del sistema | `admin` (`ADMINISTRADOR`) y `operador` (`OPERADOR`) |
| Ciudades | Ciudad Ejemplo y Villa Modelo |
| Colonias | Colonia Centro, Jardines del Valle y Rincón Demo |
| Servicios | Doméstico, Comercial e Industrial |
| Tarifas | 10 rangos de ejemplo repartidos entre los tres servicios |
| Usuarios abonados | Ana Martínez Ejemplo, Luis Hernández Demo y Rosa Gómez Muestra |
| Consumos | 4 registros de ejemplo con cuota calculada |
| Vistas | `vista_usuarios`, `vista_tarifas` y `vista_consumos` |

Todos los nombres, direcciones, teléfonos, ciudades y colonias son ficticios. El proyecto no incluye los PDFs académicos originales ni datos personales reales.

## Estructura del proyecto

```text
.
├── database/
│   └── schema.sql                 # Esquema, vistas y datos ficticios de demostración
├── docs/
│   ├── adr/                       # Decisiones de arquitectura
│   ├── arquitectura.md            # Diseño, modelo de datos y flujos
│   ├── banner.png                 # Banner del README
│   └── desarrollo.md              # Compilación, pruebas y publicación para desarrolladores
├── screenshots/                   # Capturas de la aplicación con datos ficticios
├── src/
│   ├── Conagua/                   # Aplicación WinForms (.NET 10)
│   │   ├── Forms/                 # Login, menú y formularios de gestión
│   │   ├── Resources/             # Icono e ilustraciones propias
│   │   ├── AppImages.cs
│   │   └── Program.cs
│   └── Conagua.Core/              # Datos, seguridad, configuración y respaldo
│       ├── Data/
│       ├── Database/
│       └── Security/
├── tests/
│   └── Conagua.Tests/             # Pruebas unitarias xUnit
├── .github/workflows/ci.yml       # Integración continua en Windows
├── CHANGELOG.md
├── Conagua.slnx
├── GLOSSARY.md
├── LICENSE
├── README.md
└── SECURITY.md
```

## Documentación

- [Arquitectura](docs/arquitectura.md): capas, modelo de datos, reglas de negocio, roles y flujos de consumo, tarifas y respaldo.
- [Guía de desarrollo](docs/desarrollo.md): requisitos para programar, compilar, probar y publicar.
- [Glosario](GLOSSARY.md): definición de los términos del dominio.
- [Decisiones de arquitectura](docs/adr/): reconstrucción desde PDF y modelo MWB, seguridad y roles, respaldo y esquema limpio.
- [Historial de cambios](CHANGELOG.md): qué cambió en la versión 1.0.0.
- [Política de seguridad](SECURITY.md): cómo reportar una vulnerabilidad.

## Seguridad

El repositorio no contiene credenciales reales, respaldos de producción ni los PDFs con datos académicos personales. Las capturas y los datos de ejemplo se prepararon con información ficticia.

- Las contraseñas se almacenan como hash PBKDF2-SHA256; nunca en texto plano.
- La conexión se configura con variables de entorno y todas las consultas usan parámetros.
- Las conexiones, comandos y lectores se liberan con `using`.
- El respaldo y la restauración están limitados al rol administrador; el proceso usa `ArgumentList`, no abre `cmd.exe` y pasa la contraseña por `MYSQL_PWD`. Al restaurar se eliminan las cláusulas `DEFINER` de las vistas para no exigir privilegios globales.
- Si encuentras un problema de seguridad, sigue las indicaciones de [SECURITY.md](SECURITY.md) y evita publicar datos sensibles en un issue.

## Alcance y limitaciones

- Es un proyecto académico independiente; no es un sistema oficial de la Comisión Nacional del Agua ni de ninguna dependencia pública.
- No incluye reportes, exportaciones, facturación electrónica, historial de pagos ni gestión de múltiples sucursales.
- La aplicación está pensada para una instalación local y un equipo por base de datos; el acceso a datos es síncrono.
- El respaldo y la restauración dependen de que `mysqldump` y `mysql` estén instalados en el equipo; restaurar reemplaza los datos actuales.
- Al editar un consumo existente, la cuota se recalcula con la tarifa vigente; los consumos que no se editan conservan la cuota histórica guardada.
- El ejecutable no está firmado con un certificado de código.

## Autor

Código y mantenimiento: [Keita010](https://github.com/Keita010).

Desarrollado de forma individual como proyecto de Tercer semestre y reconstruido para su publicación como código abierto.

## Licencia

Este proyecto se distribuye bajo la licencia [MIT](LICENSE). Copyright © 2026 Keita010.

Las dependencias de terceros conservan sus propias licencias: MySqlConnector (MIT), .NET (MIT), xUnit (Apache 2.0), Microsoft.NET.Test.Sdk (MIT) y coverlet (MIT).
