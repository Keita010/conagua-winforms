# Glosario

Términos del dominio que usa el Sistema de Gestión CONAGUA. Este documento describe el significado de los conceptos, no su implementación.

| Término | Definición |
| ------- | ---------- |
| **Ciudad** | Municipio o localidad a la que pertenecen una o varias colonias. |
| **Colonia** | Zona urbana dentro de una ciudad, identificada por su nombre y, opcionalmente, por su código postal. |
| **Servicio** | Clasificación del suministro de agua de un usuario, por ejemplo doméstico, comercial o industrial. Determina qué tarifas se aplican. |
| **Tarifa** | Cuota que corresponde a un servicio y a un rango de consumo mensual expresado en metros cúbicos. Los rangos de un mismo servicio no se traslapan. |
| **Usuario (abonado)** | Persona que recibe el servicio de agua. Tiene datos de contacto, ubicación, colonia, servicio asignado y fecha de registro. En la interfaz se le llama simplemente «Usuario». |
| **Consumo mensual** | Registro de los metros cúbicos consumidos por un usuario en una fecha determinada. Al registrarse se asocia con la tarifa vigente y se guarda la cuota calculada. |
| **Cuota** | Importe en pesos que se cobra por un consumo mensual, obtenido de la tarifa aplicable en el momento del registro. |
| **Usuario del sistema** | Cuenta con la que una persona inicia sesión en la aplicación. No es un abonado del servicio de agua. |
| **Rol** | Conjunto de permisos de un usuario del sistema. Puede ser `ADMINISTRADOR` u `OPERADOR`. |
| **Respaldo** | Archivo SQL que contiene la estructura y los datos de la base para poder recuperarlos. |
| **Restauración** | Proceso de reemplazar los datos actuales de la base por el contenido de un respaldo. |
