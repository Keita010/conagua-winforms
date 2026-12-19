# ADR 0003: Respaldo y restauración seguros

- **Estado:** Aceptado
- **Fecha:** 2026-12-19

## Contexto

Se eligió conservar el respaldo y la restauración de la base como función exclusiva del administrador. El proyecto original no incluía esta función; el repositorio de Punto de Venta ya tenía una implementación basada en `mysqldump` y `mysql` que servía como referencia. La base de CONAGUA incluye vistas y el usuario de la aplicación solo tiene permisos sobre su base, no privilegios globales.

## Decisión

- El respaldo ejecuta `mysqldump` con `--single-transaction`, `--no-tablespaces` y `--result-file`, pasando host, puerto, usuario y base mediante `ArgumentList`.
- La restauración ejecuta `mysql` con la entrada estándar redirigida desde el archivo SQL.
- La contraseña se pasa al proceso hijo mediante la variable de entorno `MYSQL_PWD`; nunca se incluye en los argumentos ni se invoca `cmd.exe`.
- Durante la restauración se eliminan las cláusulas `DEFINER=...` de las líneas `CREATE` de vistas, de modo que un usuario con permisos solo sobre `conaguadb` pueda restaurar sin privilegios `SUPER` o `SET_USER_ID`.
- La restauración pide confirmación porque reemplaza los datos actuales. Ambas operaciones están limitadas al rol `ADMINISTRADOR`.

## Consecuencias

- El equipo necesita `mysqldump` y `mysql` disponibles en el `PATH`.
- Los respaldos son archivos SQL portables y las vistas restauradas quedan con el usuario que ejecuta la restauración como definidor.
- Las pruebas unitarias verifican los argumentos, la ausencia de contraseña en ellos, el uso de `MYSQL_PWD` y la limpieza de `DEFINER`; una prueba de integración local validó el ciclo completo contra MariaDB.
- Los respaldos contienen datos reales de la instalación y no deben subirse al repositorio ni compartirse públicamente.
