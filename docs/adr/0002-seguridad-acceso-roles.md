# ADR 0002: Seguridad, roles y acceso

- **Estado:** Aceptado
- **Fecha:** 2026-12-19

## Contexto

El login original consultaba `sesiones` con `SHA1('...')` concatenado, por lo que era vulnerable a inyección SQL y guardaba hashes débiles sin sal. Todas las pantallas estaban disponibles para cualquier sesión y no existía una forma de administrar cuentas de acceso. La aplicación también contenía credenciales fijas de root en el código.

## Decisión

- Las contraseñas se almacenan con PBKDF2-SHA256, 600 000 iteraciones, sal aleatoria de 16 bytes y comparación en tiempo constante, siguiendo la recomendación de OWASP y la API estática `Rfc2898DeriveBytes.Pbkdf2` de .NET.
- Las credenciales de acceso viven en `usuarios_sistema`, separadas de la tabla `usuarios` de abonados del agua.
- Se usan dos roles: `ADMINISTRADOR` y `OPERADOR`. El operador puede gestionar ciudades, colonias, usuarios y consumos; el administrador además gestiona tarifas, usuarios del sistema, respaldo y restauración.
- La administración de usuarios del sistema permite crear, cambiar rol, restablecer contraseña de forma opcional y eliminar. Se impide eliminar al usuario de la sesión actual y dejar el sistema sin administradores; no se permite cambiar el rol propio durante la sesión.
- La conexión se configura con variables `CONAGUA_DB_*`; todas las consultas usan parámetros y las conexiones se liberan con `using`.

## Consecuencias

- Los hashes SHA1 del proyecto original no se migran: las cuentas de demostración se siembran con PBKDF2 y deben cambiarse antes de usar datos reales.
- Los formularios administrativos y el menú comprueban el rol tanto al mostrarse como al abrirse.
- El respaldo y la restauración requieren permisos de administrador y no exponen contraseñas en los argumentos de los procesos.
- Hay más validaciones y pruebas que cubrir, especialmente en el catálogo de usuarios del sistema y en las restricciones por rol.
