# ADR 0001: Reconstrucción del proyecto desde los PDF y el modelo MySQL Workbench

- **Estado:** Aceptado
- **Fecha:** 2026-12-19

## Contexto

El proyecto original de CONAGUA no existe como solución de Visual Studio. El código C# está embebido en `14-MENÚCONAGUA.pdf` y `15-TrabajoExtra.pdf`, y el modelo de datos está en `dbConagua.mwb`. Los formularios originales usan `MySql.Data`, credenciales fijas, SQL armado por concatenación, `SHA1` para las contraseñas y presentan contradicciones entre el código y el modelo (vistas inexistentes o incompletas, columnas con nombres distintos y un `INSERT` con menos columnas que la tabla).

## Decisión

Se reconstruye el sistema como una solución nueva sobre .NET 10 LTS con WinForms y una biblioteca `Conagua.Core`, conservando las reglas de negocio de los siete módulos originales: login, menú, ciudades, colonias, usuarios, tarifas y consumo mensual. Se agrega la pantalla de usuarios del sistema y el respaldo/restauración solicitados durante el diseño. La interfaz se construye en código con un tema y controles comunes; no se copian los PDFs ni se publican datos personales del documento académico.

## Consecuencias

- El código fuente es una implementación nueva, limpia y verificable; no es una copia literal de los PDFs.
- Los módulos nuevos y las correcciones se documentan en `CHANGELOG.md` y en el glosario.
- El repositorio no incluye los PDFs originales con nombre y matrícula; la procedencia queda descrita en la documentación.
- Las consultas, el esquema y las pruebas pueden evolucionar sin depender del modelo original.
