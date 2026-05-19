DROP DATABASE IF EXISTS SinpeEmpresarial;
CREATE DATABASE SinpeEmpresarial;
USE SinpeEmpresarial;

CREATE TABLE Comercio (
    IdComercio INT AUTO_INCREMENT PRIMARY KEY,
    Identificacion VARCHAR(30) NOT NULL,
    TipoDeIdentificacion INT NOT NULL, -- 1-Física, 2-Jurídica
    Nombre VARCHAR(200) NOT NULL,
    TipoDeComercio INT NOT NULL, -- 1-Restaurantes, 2-Supermercados, 3-Ferreterías, 4- Otros
    Telefono VARCHAR(20) NOT NULL,
    CorreoElectronico VARCHAR(200) NOT NULL,
    Direccion VARCHAR(500) NOT NULL,
    FechaDeRegistro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FechaDeModificacion DATETIME NULL,
    Estado BIT NOT NULL DEFAULT 1
);

INSERT INTO Comercio 
(Identificacion, TipoDeIdentificacion, Nombre, TipoDeComercio, Telefono, CorreoElectronico, Direccion)
VALUES
('101110111', 1, 'Restaurante La Delicia', 1, '88887777', 'contacto@ladelicia.com', 'San José Centro'),
('3101123456', 2, 'Supermercado El Ahorro', 2, '22223333', 'info@elahorro.com', 'Heredia Centro'),
('205550999', 1, 'Ferretería El Martillo', 3, '84445555', 'ventas@martillo.com', 'Alajuela Centro');

SELECT * FROM Comercio;
--------------------------------------------------------------------
CREATE TABLE Cajas (
    IdCaja INT AUTO_INCREMENT PRIMARY KEY,
    IdComercio INT NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(150) NOT NULL,
    TelefonoSINPE VARCHAR(10) NOT NULL,
    FechaDeRegistro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FechaDeModificacion DATETIME NULL,
    Estado BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Cajas_Comercio
        FOREIGN KEY (IdComercio)
        REFERENCES Comercio(IdComercio),

    CONSTRAINT UQ_Caja_Nombre_Comercio
        UNIQUE (IdComercio, Nombre)
);

CREATE INDEX IDX_Cajas_FechaRegistro
ON Cajas (FechaDeRegistro);

CREATE INDEX IDX_Cajas_Telefono
ON Cajas (TelefonoSINPE);

-- insert de prueba
INSERT INTO Cajas
(IdComercio, Nombre, Descripcion, TelefonoSINPE, FechaDeRegistro, Estado)
VALUES
(1, 'Caja Principal', 'Caja del restaurante', '88889999', NOW(), 1);

SELECT * FROM Cajas;
--------------------------------------------------------------------

CREATE TABLE Sinpe (
    IdSinpe INT NOT NULL AUTO_INCREMENT,
    IdCaja INT NOT NULL,

    TelefonoOrigen VARCHAR(10) NOT NULL,
    NombreOrigen VARCHAR(200) NOT NULL,
    TelefonoDestinatario VARCHAR(10) NOT NULL,
    NombreDestinatario VARCHAR(200) NOT NULL,
    Monto DECIMAL(18,2) NOT NULL,
    Descripcion VARCHAR(50) NULL,
    FechaDeRegistro DATETIME NOT NULL,
    Estado BIT NOT NULL DEFAULT 0,

    PRIMARY KEY (IdSinpe),

    CONSTRAINT FK_Sinpe_Caja
        FOREIGN KEY (IdCaja) REFERENCES Cajas(IdCaja)
);

CREATE INDEX IDX_Sinpe_TelefonoDestinatario
ON Sinpe (TelefonoDestinatario);

INSERT INTO Sinpe 
(IdCaja, TelefonoOrigen, NombreOrigen, TelefonoDestinatario, NombreDestinatario, Monto, Descripcion, FechaDeRegistro, Estado)
VALUES 
(1, '88881234', 'Juan Pérez', '87775678', 'María López', 15000.00, 'Pago almuerzo', NOW(), 1);

INSERT INTO Sinpe 
(IdCaja, TelefonoOrigen, NombreOrigen, TelefonoDestinatario, NombreDestinatario, Monto, Descripcion, FechaDeRegistro, Estado)
VALUES 
(1, '89992345', 'Carlos Rodríguez', '86664567', 'Ana Jiménez', 2500.50, 'Taxi', NOW(), 1);

INSERT INTO Sinpe 
(IdCaja, TelefonoOrigen, NombreOrigen, TelefonoDestinatario, NombreDestinatario, Monto, Descripcion, FechaDeRegistro, Estado)
VALUES 
(1, '87773456', 'Luis Martínez', '85553456', 'Sofía Vargas', 100000.00, 'Transferencia', NOW(), 0);

SELECT * FROM Sinpe;

--------------------------------------------------------------------

CREATE TABLE BitacoraEventos (
    IdEvento INT AUTO_INCREMENT PRIMARY KEY,
    TablaDeEvento VARCHAR(20) NOT NULL,
    TipoDeEvento VARCHAR(20) NOT NULL,
    FechaDeEvento DATETIME NOT NULL,
    DescripcionDeEvento TEXT NOT NULL,
    StackTrace TEXT NOT NULL,
    DatosAnteriores TEXT NULL,
    DatosPosteriores TEXT NULL
);

-- Ejemplo cuando se registra un comercio nuevo.
INSERT INTO BitacoraEventos
(TablaDeEvento, TipoDeEvento, FechaDeEvento, DescripcionDeEvento, StackTrace, DatosAnteriores, DatosPosteriores)
VALUES
('Comercios','Registrar',NOW(),'Se registró un nuevo comercio en el sistema','',NULL,'{"Identificacion":"301230456","TipoIdentificacion":2,"Nombre":"Supermercado El Ahorro","TipoDeComercio":2,"Telefono":"22223333","CorreoElectronico":"contacto@elahorro.com","Direccion":"San José Centro","Estado":1}');

-- Ejemplo cuando se edita el teléfono y el correo.
INSERT INTO BitacoraEventos
(TablaDeEvento, TipoDeEvento, FechaDeEvento, DescripcionDeEvento, StackTrace, DatosAnteriores, DatosPosteriores)
VALUES
('Comercios','Editar',NOW(),'Se modificaron los datos de un comercio','','{"Identificacion":"301230456","Nombre":"Supermercado El Ahorro","Telefono":"00000000","CorreoElectronico":"karla@elahorro.com"}','{"Identificacion":"301230456","Nombre":"Supermercado El Ahorro","Telefono":"22224444","CorreoElectronico":"info@elahorro.com"}');

-- Ejemplo cuando ocurre una excepción.
INSERT INTO BitacoraEventos
(TablaDeEvento, TipoDeEvento, FechaDeEvento, DescripcionDeEvento, StackTrace, DatosAnteriores, DatosPosteriores)
VALUES
('Comercios','Error',NOW(),'Error al registrar el comercio: ya existe un comercio con la misma identificación','System.Exception: Comercio duplicado en el sistema',NULL,NULL);

SELECT * FROM BitacoraEventos;

CREATE TABLE Usuario (
    IdUsuario INT AUTO_INCREMENT PRIMARY KEY,
    IdComercio INT NOT NULL,
    IdNetUser CHAR(36) NULL,

    Nombres VARCHAR(100) NOT NULL,
    PrimerApellido VARCHAR(100) NOT NULL,
    SegundoApellido VARCHAR(100) NOT NULL,
    Identificacion VARCHAR(10) NOT NULL UNIQUE,
    CorreoElectronico VARCHAR(200) NOT NULL,

    FechaDeRegistro DATETIME NOT NULL,
    FechaDeModificacion DATETIME NULL,

    Estado TINYINT(1) NOT NULL,

    FOREIGN KEY (IdComercio) REFERENCES Comercio(IdComercio)
);

INSERT INTO Usuario 
(IdComercio, IdNetUser, Nombres, PrimerApellido, SegundoApellido, Identificacion, CorreoElectronico, FechaDeRegistro, FechaDeModificacion, Estado)
VALUES
(1, NULL, 'Karla', 'López', 'Ramírez', '123456789', 'karla@email.com', NOW(), NULL, 1),

(1, NULL, 'Juan', 'Pérez', 'Gómez', '987654321', 'juan@email.com', NOW(), NULL, 1),

(1, NULL, 'María', 'Fernández', 'Castro', '456123789', 'maria@email.com', NOW(), NULL, 0);

SELECT * FROM USUARIO;

CREATE TABLE ReportesMensuales (
    IdReporte INT AUTO_INCREMENT PRIMARY KEY,
    IdComercio INT NOT NULL,
    CantidadDeCajas INT NOT NULL,
    MontoTotalRecaudado DECIMAL(18,2) NOT NULL,
    CantidadDeSINPES INT NOT NULL,
    MontoTotalComision DECIMAL(18,2) NOT NULL,
    FechaDelReporte DATETIME NOT NULL,

    FOREIGN KEY (IdComercio) REFERENCES Comercio(IdComercio)
);

ALTER TABLE Comercio 
ADD COLUMN PorcentajeComision DECIMAL(5,2) NOT NULL DEFAULT 10;

-- DESDE AQUÍ HACIA ABAJO ES SOBRE AUTENTICACIÓN

-- TABLA DE CONFIGURACIÓN COMERCIO PARA LA CONEXIÓN CON API

CREATE TABLE ConfiguracionComercio (
    IdConfiguracion INT AUTO_INCREMENT PRIMARY KEY,
    IdComercio INT NOT NULL,
    TipoConexion VARCHAR(20) NOT NULL, -- 'Interna', 'Externa', 'Ambas'
    FechaDeRegistro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Estado BIT NOT NULL DEFAULT 1,

    FOREIGN KEY (IdComercio) REFERENCES Comercio(IdComercio)
);

-- datos de prueba
INSERT INTO ConfiguracionComercio (IdComercio, TipoConexion) VALUES (1, 'Externa');
INSERT INTO ConfiguracionComercio (IdComercio, TipoConexion) VALUES (2, 'Ambas');
INSERT INTO ConfiguracionComercio (IdComercio, TipoConexion) VALUES (3, 'Interna');

-- COMANDO PARA DECIRLE A EF QUE LA MIGRACIÓN CON IDENTITY YA ESTÁ APLICADA
-- ASÍ LA PRÓXIMA VEZ QUE SE CORRA UN UPDATE-DATABASE, NO VA A INTENTAR CREAR TABLAS DE NUEVO

CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260417014340_IdentitySetup', '9.0.0');

-- CREACIÓN DE TABLAS NECESARIAS PARA QUE IDENTITY FUNCIONE CORRECTAMENTE

CREATE TABLE IF NOT EXISTS `AspNetRoles` (
    `Id` varchar(255) NOT NULL,
    `Name` varchar(256) NULL,
    `NormalizedName` varchar(256) NULL,
    `ConcurrencyStamp` longtext NULL,
    CONSTRAINT `PK_AspNetRoles` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE IF NOT EXISTS `AspNetUsers` (
    `Id` varchar(255) NOT NULL,
    `UserName` varchar(256) NULL,
    `NormalizedUserName` varchar(256) NULL,
    `Email` varchar(256) NULL,
    `NormalizedEmail` varchar(256) NULL,
    `EmailConfirmed` tinyint(1) NOT NULL,
    `PasswordHash` longtext NULL,
    `SecurityStamp` longtext NULL,
    `ConcurrencyStamp` longtext NULL,
    `PhoneNumber` longtext NULL,
    `PhoneNumberConfirmed` tinyint(1) NOT NULL,
    `TwoFactorEnabled` tinyint(1) NOT NULL,
    `LockoutEnd` datetime(6) NULL,
    `LockoutEnabled` tinyint(1) NOT NULL,
    `AccessFailedCount` int NOT NULL,
    CONSTRAINT `PK_AspNetUsers` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserRoles` (
    `UserId` varchar(255) NOT NULL,
    `RoleId` varchar(255) NOT NULL,
    CONSTRAINT `PK_AspNetUserRoles` PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` 
        FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` 
        FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` varchar(255) NOT NULL,
    `ClaimType` longtext NULL,
    `ClaimValue` longtext NULL,
    CONSTRAINT `PK_AspNetUserClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId`
        FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserLogins` (
    `LoginProvider` varchar(255) NOT NULL,
    `ProviderKey` varchar(255) NOT NULL,
    `ProviderDisplayName` longtext NULL,
    `UserId` varchar(255) NOT NULL,
    CONSTRAINT `PK_AspNetUserLogins` PRIMARY KEY (`LoginProvider`, `ProviderKey`),
    CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId`
        FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserTokens` (
    `UserId` varchar(255) NOT NULL,
    `LoginProvider` varchar(255) NOT NULL,
    `Name` varchar(255) NOT NULL,
    `Value` longtext NULL,
    CONSTRAINT `PK_AspNetUserTokens` PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
    CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId`
        FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetRoleClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `RoleId` varchar(255) NOT NULL,
    `ClaimType` longtext NULL,
    `ClaimValue` longtext NULL,
    CONSTRAINT `PK_AspNetRoleClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId`
        FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

-- AQUÍ FINALIZA AUTENTICACIÓN