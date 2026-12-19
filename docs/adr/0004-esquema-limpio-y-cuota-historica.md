# ADR 0004: Esquema limpio, cuota histórica y vistas corregidas

- **Estado:** Aceptado
- **Fecha:** 2026-12-19

## Contexto

El modelo `dbConagua.mwb` tenía nombres inconsistentes (`idConsumo Mensual` con espacio, columnas `ConMin`, `ConsCuota`, `usuarios_idUsuarios`), tipos flotantes para cuotas, vistas incompletas (`viewimpuestos` sin el identificador que leía el formulario), una vista referenciada que no existía (`vistatarifas`) y una tabla `sesiones` que en realidad guardaba credenciales de acceso. El código original insertaba cinco valores en una tabla de seis columnas y nunca establecía la cuota del consumo.

## Decisión

- Se redefine el esquema en `snake_case` con siete tablas: `ciudades`, `colonias`, `servicios`, `tarifas`, `usuarios`, `consumos_mensuales` y `usuarios_sistema`.
- Cada tabla tiene llave primaria; las relaciones usan llaves foráneas con `ON DELETE RESTRICT`; los importes y cuotas usan `DECIMAL(10,2)`; se agregan índices en las llaves foráneas y en los rangos de tarifa.
- `consumos_mensuales` guarda `usuario_id`, `tarifa_id`, `consumo_m3`, `fecha_consumo` y `cuota`. La cuota se calcula al guardar según el servicio y el rango de consumo, de modo que un cambio posterior en tarifas no modifique consumos históricos.
- Se crean tres vistas corregidas: `vista_usuarios`, `vista_tarifas` y `vista_consumos`, usadas por las consultas de listado.
- Los rangos de tarifa se validan en la aplicación (mínimo no negativo, máximo mayor o igual al mínimo, cuota no negativa y sin traslapes dentro del mismo servicio) y el esquema agrega restricciones `CHECK` para los valores no negativos y la relación entre mínimo y máximo.
- Los datos de demostración son ficticios y usan ciudades, colonias, personas y teléfonos inventados.

## Consecuencias

- Las consultas del PDF original no son compatibles literalmente con el nuevo esquema; el código nuevo usa los nombres limpios y parámetros.
- La cuota histórica queda protegida ante cambios de tarifas, aunque al editar un consumo existente la cuota se recalcula con la tarifa vigente y se guarda de nuevo.
- El glosario distingue «Usuario» (abonado) de «Usuario del sistema» (credencial de acceso).
- Las vistas permiten listar información relacionada sin duplicar joins en los formularios.
