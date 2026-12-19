# Guía de desarrollo

Esta guía es para quien va a compilar, probar o publicar el proyecto. Si solo quieres usar la aplicación, consulta el [README](../README.md) y descarga el ejecutable desde Releases.

## Estructura

- `src/Conagua`: aplicación WinForms (`net10.0-windows`).
- `src/Conagua.Core`: biblioteca de datos, seguridad, configuración y respaldo (`net10.0`).
- `tests/Conagua.Tests`: pruebas unitarias xUnit (`net10.0`).
- `database/schema.sql`: esquema, vistas y datos ficticios de demostración.
- `Conagua.slnx`: solución de .NET 10 que agrupa los tres proyectos.

## Requisitos de desarrollo

- .NET SDK 10.0 o superior.
- MySQL 8.0+ o MariaDB 10.5+ para las pruebas de integración manuales.
- Cliente de MySQL/MariaDB con `mysqldump` y `mysql` en el `PATH` para probar respaldo y restauración.
- Para ejecutar la interfaz en Windows: Windows 10/11 x64. Las pruebas unitarias corren en Windows, Linux o macOS porque solo referencian `Conagua.Core`.

## Base de datos local

Con Docker, una opción rápida para las pruebas:

```bash
docker run -d --name conagua-dev-db \
  -e MARIADB_ROOT_PASSWORD=rootpw \
  -p 127.0.0.1:3307:3306 \
  mariadb:11.8

docker exec -i conagua-dev-db mariadb -uroot -prootpw < database/schema.sql

docker exec conagua-dev-db mariadb -uroot -prootpw -e "
  CREATE USER 'conagua_user'@'%' IDENTIFIED BY 'conagua_demo';
  GRANT ALL PRIVILEGES ON conaguadb.* TO 'conagua_user'@'%';
  FLUSH PRIVILEGES;"
```

Después configura las variables en la terminal donde ejecutes la aplicación:

```powershell
$env:CONAGUA_DB_HOST = "127.0.0.1"
$env:CONAGUA_DB_PORT = "3307"
$env:CONAGUA_DB_USER = "conagua_user"
$env:CONAGUA_DB_PASSWORD = "conagua_demo"
$env:CONAGUA_DB_NAME = "conaguadb"
```

El script `database/schema.sql` crea dos usuarios del sistema de demostración:

- `admin` / `admin123` con rol `ADMINISTRADOR`.
- `operador` / `operador123` con rol `OPERADOR`.

Las pruebas unitarias verifican que esos hashes PBKDF2 correspondan a las contraseñas documentadas.

## Compilar y probar

```bash
dotnet restore Conagua.slnx
dotnet build Conagua.slnx -c Release --nologo
dotnet test tests/Conagua.Tests/Conagua.Tests.csproj -c Release --no-build --nologo
```

En Linux o macOS el proyecto WinForms no se puede ejecutar, pero sí compilar y publicar si se define `EnableWindowsTargeting` (el proyecto ya lo incluye). Las pruebas unitarias no necesitan base de datos ni interfaz gráfica.

## Publicar el ejecutable

La publicación que se usa en las versiones es autocontenida, de un solo archivo y para Windows x64. No requiere que el equipo destino tenga instalado .NET.

```powershell
dotnet publish src/Conagua/Conagua.csproj -c Release -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true `
  -p:DebugType=none `
  -p:DebugSymbols=false `
  -o publish/win-x64
```

Calcula el checksum del archivo generado:

```powershell
$hash = (Get-FileHash .\publish\win-x64\Conagua.exe -Algorithm SHA256).Hash.ToLowerInvariant()
"$hash  Conagua.exe" | Set-Content .\publish\win-x64\Conagua.exe.sha256 -Encoding ascii
```

El flujo de `.github/workflows/ci.yml` hace estos mismos pasos en `windows-latest` y sube el ejecutable como artefacto temporal de CI.

## Pruebas manuales recomendadas antes de publicar

1. **Acceso**: credenciales incorrectas muestran un aviso; `admin` / `admin123` entra como administrador y `operador` / `operador123` como operador.
2. **Roles**: el operador no ve el menú Administración; no puede abrir Tarifas, Usuarios del sistema ni Respaldo. El administrador sí ve todas las opciones.
3. **Catálogos**: crear, seleccionar, modificar y eliminar en Ciudades, Colonias y Usuarios. Verificar que no se pueda eliminar una ciudad con colonias, una colonia con usuarios ni un usuario con consumos.
4. **Tarifas**: crear un rango nuevo sin traslape, intentar un rango traslapado y confirmar que se rechaza; eliminar una tarifa sin consumos asociados.
5. **Consumo mensual**: cargar el usuario `1`, capturar `15` m³ y verificar que la cuota sea `160.00` y el rango `11 - 20 m³`. Guardar, seleccionar la fila en la tabla, modificar y eliminar. Probar un consumo sin rango configurado para ver el mensaje de error.
6. **Usuarios del sistema**: crear un operador, ascenderlo, restablecer su contraseña, intentar eliminar el usuario actual y el último administrador, y eliminar un usuario de prueba.
7. **Respaldo y restauración**: con una cuenta administradora, respaldar a un archivo `.sql`, borrar un registro y restaurar para comprobar que vuelve y que las vistas siguen funcionando.
8. **Cierre de sesión**: cerrar sesión desde el menú y entrar con el otro rol sin reiniciar la aplicación.

## Consideraciones de estilo

- El código escrito a mano usa llaves en línea nueva, nombres descriptivos en español y líneas de hasta 100 columnas.
- Los comentarios explican decisiones o restricciones; no se escriben comentarios que repitan lo que hace la línea siguiente.
- Las consultas usan parámetros (`@nombre`) y las conexiones se abren con `DatabaseConnection.Open()` dentro de `using`.
- La interfaz se construye con los ayudantes de `Ui`, `GridStyle` y `Dialogs` para mantener consistencia entre formularios.
- No se versionan credenciales, respaldos `.sql` reales, la base de datos local ni archivos de configuración de Visual Studio.

## Publicar una versión

1. Actualiza `CHANGELOG.md` y la versión en `src/Conagua/Conagua.csproj` si cambia.
2. Ejecuta compilación, pruebas y publicación.
3. Crea el tag y la release en GitHub con el ejecutable renombrado como `Conagua-v1.0.0-win-x64.exe` y su archivo `.sha256`.
4. Verifica que el flujo de CI en `windows-latest` termine en verde.
