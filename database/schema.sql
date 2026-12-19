-- Esquema de base de datos para el Sistema de Gestión CONAGUA.
-- Compatible con MySQL 8.0+ y MariaDB 10.5+.
--
-- Los datos incluidos al final son de demostración (ficticios).
-- Usuarios del sistema de ejemplo:
--   admin / admin123       (ADMINISTRADOR)
--   operador / operador123 (OPERADOR)
-- Cámbialos o elimínalos antes de usar el sistema con datos reales.

CREATE DATABASE IF NOT EXISTS `conaguadb`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `conaguadb`;

CREATE TABLE IF NOT EXISTS `ciudades` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nombre` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_ciudades_nombre` (`nombre`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `colonias` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nombre` VARCHAR(48) NOT NULL,
  `codigo_postal` VARCHAR(8) NULL,
  `ciudad_id` INT NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_colonias_ciudad_nombre` (`ciudad_id`, `nombre`),
  KEY `idx_colonias_ciudad` (`ciudad_id`),
  CONSTRAINT `fk_colonias_ciudad`
    FOREIGN KEY (`ciudad_id`) REFERENCES `ciudades` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `servicios` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `tipo` VARCHAR(16) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_servicios_tipo` (`tipo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `tarifas` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `servicio_id` INT NOT NULL,
  `consumo_min` INT NOT NULL,
  `consumo_max` INT NOT NULL,
  `cuota` DECIMAL(10,2) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_tarifas_servicio_rango` (`servicio_id`, `consumo_min`, `consumo_max`),
  CONSTRAINT `fk_tarifas_servicio`
    FOREIGN KEY (`servicio_id`) REFERENCES `servicios` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `chk_tarifas_rango` CHECK (`consumo_min` >= 0 AND `consumo_max` >= `consumo_min`),
  CONSTRAINT `chk_tarifas_cuota` CHECK (`cuota` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `usuarios` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nombre` VARCHAR(48) NOT NULL,
  `fecha_registro` DATETIME NOT NULL,
  `calle` VARCHAR(40) NOT NULL,
  `num_casa` VARCHAR(16) NOT NULL,
  `colonia_id` INT NOT NULL,
  `telefono` VARCHAR(16) NULL,
  `servicio_id` INT NOT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_usuarios_colonia` (`colonia_id`),
  KEY `idx_usuarios_servicio` (`servicio_id`),
  CONSTRAINT `fk_usuarios_colonia`
    FOREIGN KEY (`colonia_id`) REFERENCES `colonias` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_usuarios_servicio`
    FOREIGN KEY (`servicio_id`) REFERENCES `servicios` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `consumos_mensuales` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `usuario_id` INT NOT NULL,
  `tarifa_id` INT NOT NULL,
  `consumo_m3` INT NOT NULL,
  `fecha_consumo` DATETIME NOT NULL,
  `cuota` DECIMAL(10,2) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_consumos_usuario` (`usuario_id`),
  KEY `idx_consumos_tarifa` (`tarifa_id`),
  CONSTRAINT `fk_consumos_usuario`
    FOREIGN KEY (`usuario_id`) REFERENCES `usuarios` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_consumos_tarifa`
    FOREIGN KEY (`tarifa_id`) REFERENCES `tarifas` (`id`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `chk_consumos_m3` CHECK (`consumo_m3` >= 0),
  CONSTRAINT `chk_consumos_cuota` CHECK (`cuota` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `usuarios_sistema` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `usuario` VARCHAR(20) NOT NULL,
  `clave_hash` VARCHAR(255) NOT NULL,
  `rol` VARCHAR(20) NOT NULL DEFAULT 'OPERADOR',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_usuarios_sistema_usuario` (`usuario`),
  CONSTRAINT `chk_usuarios_sistema_rol` CHECK (`rol` IN ('ADMINISTRADOR', 'OPERADOR'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE OR REPLACE VIEW `vista_usuarios` AS
SELECT
  u.id,
  u.nombre,
  u.fecha_registro,
  u.calle,
  u.num_casa,
  c.nombre AS colonia,
  u.telefono,
  s.tipo AS servicio
FROM usuarios u
JOIN colonias c ON c.id = u.colonia_id
JOIN servicios s ON s.id = u.servicio_id;

CREATE OR REPLACE VIEW `vista_tarifas` AS
SELECT
  t.id,
  t.servicio_id,
  s.tipo AS servicio,
  t.consumo_min,
  t.consumo_max,
  t.cuota
FROM tarifas t
JOIN servicios s ON s.id = t.servicio_id;

CREATE OR REPLACE VIEW `vista_consumos` AS
SELECT
  cm.id,
  cm.usuario_id,
  u.nombre AS usuario,
  s.tipo AS servicio,
  cm.consumo_m3,
  cm.cuota,
  cm.fecha_consumo,
  u.calle
FROM consumos_mensuales cm
JOIN usuarios u ON u.id = cm.usuario_id
JOIN tarifas t ON t.id = cm.tarifa_id
JOIN servicios s ON s.id = t.servicio_id;

-- Datos de demostración (ficticios).
INSERT IGNORE INTO `ciudades` (`id`, `nombre`) VALUES
  (1, 'Ciudad Ejemplo'),
  (2, 'Villa Modelo');

INSERT IGNORE INTO `colonias` (`id`, `nombre`, `codigo_postal`, `ciudad_id`) VALUES
  (1, 'Colonia Centro', '00010', 1),
  (2, 'Jardines del Valle', '00020', 1),
  (3, 'Rincón Demo', '00030', 2);

INSERT IGNORE INTO `servicios` (`id`, `tipo`) VALUES
  (1, 'Doméstico'),
  (2, 'Comercial'),
  (3, 'Industrial');

INSERT IGNORE INTO `tarifas`
  (`id`, `servicio_id`, `consumo_min`, `consumo_max`, `cuota`)
VALUES
  (1, 1, 0, 10, 85.00),
  (2, 1, 11, 20, 160.00),
  (3, 1, 21, 40, 290.00),
  (4, 1, 41, 9999, 540.00),
  (5, 2, 0, 20, 190.00),
  (6, 2, 21, 50, 430.00),
  (7, 2, 51, 9999, 880.00),
  (8, 3, 0, 50, 510.00),
  (9, 3, 51, 200, 1450.00),
  (10, 3, 201, 9999, 3100.00);

INSERT IGNORE INTO `usuarios`
  (`id`, `nombre`, `fecha_registro`, `calle`, `num_casa`, `colonia_id`, `telefono`, `servicio_id`)
VALUES
  (1, 'Ana Martínez Ejemplo', '2026-01-15 09:30:00', 'Av. Ejemplo', '120', 1, '5550101', 1),
  (2, 'Luis Hernández Demo', '2026-02-03 11:15:00', 'Calle Muestra', '45', 2, '5550102', 2),
  (3, 'Rosa Gómez Muestra', '2026-03-20 16:00:00', 'Privada Modelo', '8', 3, '5550103', 1);

INSERT IGNORE INTO `consumos_mensuales`
  (`id`, `usuario_id`, `tarifa_id`, `consumo_m3`, `fecha_consumo`, `cuota`)
VALUES
  (1, 1, 2, 15, '2026-11-05 10:00:00', 160.00),
  (2, 2, 6, 30, '2026-11-06 12:30:00', 430.00),
  (3, 3, 1, 8, '2026-11-07 09:15:00', 85.00),
  (4, 1, 3, 25, '2026-12-05 10:20:00', 290.00);

INSERT IGNORE INTO `usuarios_sistema` (`id`, `usuario`, `clave_hash`, `rol`) VALUES
  (1, 'admin', 'PBKDF2-SHA256$600000$rU8al8G6iTc+EQ9rCnVzXw==$rAum1449kyXoHaXySty2BTcrknOoHQl9KBx8STrr3Sk=', 'ADMINISTRADOR'),
  (2, 'operador', 'PBKDF2-SHA256$600000$wdLj9AUWJzhJWmt8jZ4PEQ==$E65VPAbGQT9rY6+mogJ4qf0Prr09vb3Qh3Ogoe3AH40=', 'OPERADOR');
