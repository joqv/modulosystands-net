USE master
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'BD_MODULOSYSTANDS')
BEGIN
    ALTER DATABASE BD_MODULOSYSTANDS SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BD_MODULOSYSTANDS
END
GO

CREATE DATABASE BD_MODULOSYSTANDS
GO

USE BD_MODULOSYSTANDS
GO

/*========================= TABLAS MAESTRAS =========================*/

IF OBJECT_ID('dbo.Usuarios', 'U') IS NULL
BEGIN
	CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY,
    NombreCompleto NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255),
    FechaRegistro DATETIME DEFAULT GETDATE()
)
END
GO

-- INSERTAR USUARIO PARA LOGUEO --
INSERT INTO Usuarios (NombreCompleto, Email, PasswordHash)
VALUES (
    'Juan Perez',
    'admin@modulosystands.com',
    '1234'
)

SELECT * FROM Usuarios
GO

IF OBJECT_ID('dbo.Pais', 'U') IS NULL
BEGIN
	CREATE TABLE Pais (
		IdPais INT IDENTITY(1,1) PRIMARY KEY,
		NombrePais NVARCHAR(100) NOT NULL,
		Estado BIT NOT NULL DEFAULT 1
	)
END
GO

IF OBJECT_ID('dbo.Cliente', 'U') IS NULL
BEGIN
	CREATE TABLE Cliente (
		IdCliente INT IDENTITY(1,1) PRIMARY KEY,
		NombreCliente NVARCHAR(150) NOT NULL,
		PaisId INT NOT NULL,
		Contacto NVARCHAR(100) NULL,
		Telefono NVARCHAR(20) NULL,
		Correo NVARCHAR(100) NULL,
		Estado BIT NOT NULL DEFAULT 1
		FOREIGN KEY (PaisId) REFERENCES Pais(IdPais)
	)
END
GO

IF OBJECT_ID('dbo.Categoria', 'U') IS NULL
BEGIN
	CREATE TABLE Categoria (
		IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
		NombreCategoria NVARCHAR(100) NOT NULL,
		Descripcion NVARCHAR(255) NULL,
		Estado BIT NOT NULL DEFAULT 1
	)
END

IF OBJECT_ID('dbo.Evento', 'U') IS NULL
BEGIN
	CREATE TABLE Evento (
		IdEvento INT IDENTITY(1,1) PRIMARY KEY,
		NombreEvento NVARCHAR(150) NOT NULL,
		FechaInicio DATE NOT NULL,
		FechaFin DATE NOT NULL,
		Lugar NVARCHAR(255) NULL,
		Estado BIT NOT NULL DEFAULT 1
	)
END
GO

IF OBJECT_ID('dbo.Mobiliario', 'U') IS NULL
BEGIN
	CREATE TABLE Mobiliario (
		IdMobiliario INT IDENTITY(1,1) PRIMARY KEY,
		Nombre NVARCHAR(150) NOT NULL,
		CategoriaId INT NOT NULL,
		EstadoMobiliario NVARCHAR(50) NOT NULL,
		Material NVARCHAR(100) NULL,
		VidaUtil INT NULL,
		FechaAdquisicion DATE NULL,
		Estado BIT NOT NULL DEFAULT 1,
		PrecioUnitario DECIMAL(18, 2) NOT NULL,
		Stock INT NOT NULL,
		FOREIGN KEY (CategoriaId) REFERENCES Categoria(IdCategoria)
	)
END
GO

/*========================= TABLAS TRANSACCIONALES =========================*/

IF OBJECT_ID('dbo.RegistroProyecto', 'U') IS NULL
BEGIN
	CREATE TABLE RegistroProyecto (
		IdProyecto INT IDENTITY(1,1) PRIMARY KEY,
		NombreProyecto NVARCHAR(150) NOT NULL,
		IdEvento INT NOT NULL,
		IdCliente INT NULL,
		Estado BIT NOT NULL DEFAULT 1
		FOREIGN KEY (IdEvento) REFERENCES Evento(IdEvento),
		FOREIGN KEY (IdCliente) REFERENCES Cliente(IdCliente) -- Asegúrate de que esta tabla exista
	)
END
GO

IF OBJECT_ID('dbo.RegistroAlquiler', 'U') IS NULL
BEGIN
	CREATE TABLE RegistroAlquiler (
		IdAlquiler INT IDENTITY(1,1) PRIMARY KEY,
		IdProyecto INT NOT NULL,
		FechaAlquiler DATE NOT NULL,
		FechaDevolucionEstimada DATE NOT NULL,
		EstadoAlquiler NVARCHAR(50) NOT NULL,
		Total DECIMAL(18, 2) NOT NULL,
		Estado BIT NOT NULL DEFAULT 1

		FOREIGN KEY (IdProyecto) REFERENCES RegistroProyecto(IdProyecto)
	)
END
GO

IF OBJECT_ID('dbo.DetalleAlquiler', 'U') IS NULL
BEGIN
	CREATE TABLE DetalleAlquiler (
		IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
		IdAlquiler INT NOT NULL,
		IdMobiliario INT NOT NULL,
		Cantidad INT NOT NULL CHECK (Cantidad > 0),
		PrecioUnitario DECIMAL(18, 2) NOT NULL,
	    SubTotal  DECIMAL(18, 2) NOT NULL,
		Estado BIT NOT NULL DEFAULT 1

		FOREIGN KEY (IdAlquiler) REFERENCES RegistroAlquiler(IdAlquiler),
		FOREIGN KEY (IdMobiliario) REFERENCES Mobiliario(IdMobiliario)
	)
END
GO

/*========================= INSERTAR REGISTROS INICIALES =========================*/

-- Insertar países de Suramérica --
INSERT INTO Pais (NombrePais) VALUES
('Argentina'),
('Bolivia'),
('Brasil'),
('Chile'),
('Colombia'),
('Ecuador'),
('Guyana'),
('Paraguay'),
('Perú'),
('Surinam'),
('Uruguay'),
('Venezuela'),
('Guyana Francesa')
GO

-- Insertar países de Centroamérica y Norteamérica --
INSERT INTO Pais (NombrePais) VALUES
('México'),
('Guatemala'),
('Belice'),
('Honduras'),
('El Salvador'),
('Nicaragua'),
('Costa Rica'),
('Panamá'),
('Estados Unidos'),
('Canadá')
GO

-- Insertar algunos países importantes de Europa --
INSERT INTO Pais (NombrePais) VALUES
('Alemania'),
('Francia'),
('España'),
('Italia'),
('Reino Unido'),
('Países Bajos'),
('Suecia'),
('Suiza'),
('Bélgica'),
('Portugal'),
('Rusia'),
('Polonia')
GO

-- Insertar datos en la tabla Cliente --
INSERT INTO Cliente (NombreCliente, PaisId, Contacto, Telefono, Correo) VALUES 
('Eventos SAC', 1, 'Juan Pérez', '987654321', 'juan@eventossac.com'),
('Fiestas ABC', 2, 'María Gómez', '923456789', 'maria@abcfiestas.com'),
('Corporación Alegría', 3, 'Luis Torres', '912345678', 'luis@alegria.co'),
('Organización Trébol', 4, 'Ana Ruiz', '900123456', 'ana@trebol.cl'),
('Eventos Mayas', 5, 'Carlos Ramírez', '933221144', 'carlos@mayas.mx')
GO

-- Insertar datos en la tabla Categoria --
INSERT INTO Categoria (NombreCategoria, Descripcion) VALUES 
('Mesas', 'Mesas de distintos tamaños'),
('Sillas', 'Sillas plegables y acolchadas'),
('Carpas', 'Carpas para exteriores'),
('Decoración', 'Elementos decorativos'),
('Iluminación', 'Luces y focos para eventos')
GO


-- Insertar datos en la tabla Evento --
INSERT INTO Evento (NombreEvento, FechaInicio, FechaFin, Lugar) VALUES 
('Boda en la Playa', '2025-07-10', '2025-07-11',  'Playa Agua Dulce'),
('Concierto Primavera', '2025-09-01', '2025-09-02', 'Estadio Nacional'),
('Feria del Libro', '2025-08-15', '2025-08-20',  'Centro de Convenciones'),
('Aniversario Corporativo', '2025-10-05', '2025-10-05',  'Hotel Ritz'),
('Festival Gastronómico', '2025-11-01', '2025-11-03', 'Parque Central')
GO

-- Insertar datos en la tabla Mobiliario --
INSERT INTO Mobiliario 
(Nombre, CategoriaId, EstadoMobiliario, Material, VidaUtil, FechaAdquisicion, Estado, PrecioUnitario, Stock) VALUES
('Silla de oficina', 1, 'Disponible', 'Plástico y metal', 5, '2021-03-15', 1, 120.50, 10),
('Mesa de reuniones', 2, 'En uso', 'Madera', 10, '2019-07-20', 1, 450.00, 5),
('Archivador metálico', 3, 'Disponible', 'Metal', 15, '2020-01-10', 1, 200.00, 7),
('Lámpara de escritorio', 4, 'En reparación', 'Metal y vidrio', 3, '2022-06-01', 1, 85.75, 3),
('Estantería modular', 2, 'Disponible', 'Madera', 12, '2018-11-05', 1, 300.00, 4)

SELECT * FROM Pais
SELECT * FROM Cliente
SELECT * FROM Categoria
SELECT * FROM Evento
SELECT * FROM Mobiliario
GO

/*========================= PROCEDIMIENTOS ALMACENADOS =========================*/
 
/*========================= PAIS =========================*/

-- LISTAR PAIS --
CREATE OR ALTER PROCEDURE sp_ListarPaises
AS
BEGIN
    SET NOCOUNT ON
    SELECT IdPais, NombrePais
    FROM Pais
    WHERE Estado = 1
    ORDER BY NombrePais
END
GO

EXEC sp_ListarPaises
GO

/*========================= CLIENTE =========================*/

-- LISTAR CLIENTE --
CREATE OR ALTER PROCEDURE sp_ListarClientes
AS
BEGIN
    SELECT 
        c.IdCliente,
        c.NombreCliente,
        c.Contacto,
        c.Telefono,
        c.Correo,
        p.NombrePais AS NombreDelPais
    FROM Cliente c
    INNER JOIN Pais p ON c.PaisId = p.IdPais
    WHERE c.Estado = 1
    ORDER BY c.NombreCliente
END
GO

EXEC sp_ListarClientes
GO

-- REGISTRAR CLIENTE --
CREATE OR ALTER PROCEDURE sp_RegistrarCliente
    @NombreCliente NVARCHAR(150),
    @PaisId INT,
    @Contacto NVARCHAR(100) = NULL,
    @Telefono NVARCHAR(20) = NULL,
    @Correo NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Validación: NombreCliente no puede ser nulo o vacío --
    IF (@NombreCliente IS NULL OR LTRIM(RTRIM(@NombreCliente)) = '')
    BEGIN
        RAISERROR('El nombre del cliente es obligatorio.', 16, 1)
        RETURN
    END

    -- Validación: Verificar que el país exista --
    IF NOT EXISTS (SELECT 1 FROM Pais WHERE IdPais = @PaisId)
    BEGIN
        RAISERROR('El Id del país proporcionado no existe.', 16, 1)
        RETURN
    END

    -- Validación: Si se proporciona un correo, validar formato básico --
    IF (@Correo IS NOT NULL AND @Correo NOT LIKE '_%@__%.__%')
    BEGIN
        RAISERROR('El formato del correo electrónico no es válido.', 16, 1)
        RETURN
    END

    -- Validación: Si se proporciona teléfono, validar longitud mínima (opcional) --
    IF (@Telefono IS NOT NULL AND LEN(@Telefono) < 6)
    BEGIN
        RAISERROR('El número de teléfono es demasiado corto.', 16, 1)
        RETURN
    END

    INSERT INTO Cliente (NombreCliente, PaisId, Contacto, Telefono, Correo)
    VALUES (@NombreCliente, @PaisId, @Contacto, @Telefono, @Correo)
END
GO

EXEC sp_RegistrarCliente
    @NombreCliente = 'Empresa TONYAS',
    @PaisId = 1,
    @Contacto = 'Juan Pérez',
    @Telefono = '987654321',
    @Correo = 'juan@empresa.com'
GO

SELECT * FROM Cliente
GO

-- EDITAR CLIENTE --
CREATE OR ALTER PROCEDURE sp_EditarCliente
@IdCliente INT,
@NombreCliente NVARCHAR(150),
@PaisId INT,
@Contacto NVARCHAR(100) = NULL,
@Telefono NVARCHAR(20) = NULL,
@Correo NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON
    -- Validar existencia del cliente
    IF NOT EXISTS (SELECT 1 FROM Cliente WHERE IdCliente = @IdCliente)
    BEGIN
        RAISERROR('El cliente con el Id proporcionado no existe.', 16, 1)
        RETURN
    END

    -- Validación: NombreCliente no puede ser nulo o vacío
    IF (@NombreCliente IS NULL OR LTRIM(RTRIM(@NombreCliente)) = '')
    BEGIN
        RAISERROR('El nombre del cliente es obligatorio.', 16, 1)
        RETURN
    END

    -- Validar existencia del país
    IF NOT EXISTS (SELECT 1 FROM Pais WHERE IdPais = @PaisId)
    BEGIN
        RAISERROR('El Id del país proporcionado no existe.', 16, 1)
        RETURN
    END

    -- Validación básica de correo
    IF (@Correo IS NOT NULL AND @Correo NOT LIKE '_%@__%.__%')
    BEGIN
        RAISERROR('El formato del correo electrónico no es válido.', 16, 1)
        RETURN
    END

    -- Validación opcional de teléfono
    IF (@Telefono IS NOT NULL AND LEN(@Telefono) < 6)
    BEGIN
        RAISERROR('El número de teléfono es demasiado corto.', 16, 1)
        RETURN
    END

    -- Actualizar el cliente
    UPDATE Cliente
    SET NombreCliente = @NombreCliente,
        PaisId = @PaisId,
        Contacto = @Contacto,
        Telefono = @Telefono,
        Correo = @Correo
    WHERE IdCliente = @IdCliente
END
GO

EXEC sp_EditarCliente
    @IdCliente = 5,
    @NombreCliente = 'Cliente Actualizado',
    @PaisId = 2,
    @Contacto = 'Luis Pérez',
    @Telefono = '987654321',
    @Correo = 'cliente@ejemplo.com'
GO

SELECT * FROM Cliente
GO

-- ELIMINAR CLIENTE (ELIMINACION LOGICA) --
CREATE OR ALTER PROCEDURE sp_EliminarCliente
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON

    -- Validar existencia del cliente activo --
    IF NOT EXISTS (SELECT 1 FROM Cliente WHERE IdCliente = @IdCliente AND Estado = 1)
    BEGIN
        RAISERROR('El cliente con el ID proporcionado no existe o ya fue dado de baja.', 16, 1)
        RETURN
    END

    -- Dar de baja al cliente (cambio de estado) --
    UPDATE Cliente
    SET Estado = 0
    WHERE IdCliente = @IdCliente;

    -- Devolver filas afectadas (1 si se dio de baja el cliente) --
    SELECT @@ROWCOUNT AS FilasAfectadas
END
GO

EXEC sp_EliminarCliente 6
EXEC sp_ListarClientes
SELECT * FROM Evento
SELECT * FROM Cliente
GO

-- BUSCAR CLIENTE --
CREATE OR ALTER PROCEDURE sp_BuscarCliente
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT 
        c.IdCliente,
        c.NombreCliente,
        p.NombrePais,
        c.Contacto,
        c.Telefono,
        c.Correo,
		p.IdPais
    FROM Cliente c
    INNER JOIN Pais p ON c.PaisId = p.IdPais
    WHERE c.IdCliente = @IdCliente
END
GO

EXEC sp_BuscarCliente 6
GO

/*========================= CATEGORIA =========================*/

-- LISTAR CATEGORIA --
CREATE OR ALTER PROCEDURE sp_ListarCategoria
AS
BEGIN
    SELECT IdCategoria, NombreCategoria, Descripcion
    FROM Categoria
    WHERE Estado = 1
END
GO

EXEC sp_ListarCategoria
GO

-- REGISTRAR CATEGORIA --
CREATE OR ALTER PROCEDURE sp_RegistrarCategoria
    @NombreCategoria NVARCHAR(100),
    @Descripcion NVARCHAR(255) = NULL  -- Parámetro opcional
AS
BEGIN
    INSERT INTO Categoria (NombreCategoria, Descripcion)
    VALUES (@NombreCategoria, @Descripcion)
END
GO

EXEC sp_RegistrarCategoria 
    @NombreCategoria = 'Luces Led',
    @Descripcion = 'Luz Led'
GO

-- EDITAR CATEGORIA --
CREATE OR ALTER PROCEDURE sp_EditarCategoria
@IdCategoria INT,
@NombreCategoria NVARCHAR(100),
@Descripcion NVARCHAR(255)
AS
BEGIN
    UPDATE Categoria
    SET NombreCategoria = @NombreCategoria,
        Descripcion = @Descripcion
    WHERE IdCategoria = @IdCategoria
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_EditarCategoria 
    @IdCategoria = 6,
    @NombreCategoria = 'Departamento',
    @Descripcion = 'Departamentos en zona urbana'
GO
SELECT * FROM Categoria
GO

-- ELIMINAR CATEGORIA (ELIMINACION LOGICA) --
CREATE OR ALTER PROCEDURE sp_EliminarCategoria
    @IdCategoria INT
AS
BEGIN
    SET NOCOUNT ON;
    -- Validar existencia de la categoría
    IF NOT EXISTS (SELECT 1 FROM Categoria WHERE IdCategoria = @IdCategoria)
    BEGIN
        RAISERROR('La categoría con el ID proporcionado no existe.', 16, 1);
        RETURN
    END

    -- Verificar si hay mobiliarios asociados
    IF EXISTS (SELECT 1 FROM Mobiliario WHERE CategoriaId = @IdCategoria)
    BEGIN
        RAISERROR('No se puede eliminar la categoría porque está asociada a uno o más mobiliarios.', 16, 1);
        RETURN
    END

    -- Actualizar Estado a 0 en lugar de eliminar la categoría --
    UPDATE Categoria
    SET Estado = 0
    WHERE IdCategoria = @IdCategoria

    -- Devolver filas afectadas
    SELECT @@ROWCOUNT AS FilasAfectadas
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_EliminarCategoria 6
GO

SELECT * FROM Categoria
GO

-- BUSCAR CATEGORIA --
CREATE OR ALTER PROCEDURE sp_BuscarCategoria
    @IdCategoria INT
AS
BEGIN
    SELECT IdCategoria, NombreCategoria, Descripcion
    FROM Categoria
    WHERE IdCategoria = @IdCategoria
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_BuscarCategoria 3
GO

SELECT * FROM Categoria
GO

/*========================= MOBILIARIO =========================*/

-- LISTAR MOBILIARIO --
CREATE OR ALTER PROCEDURE sp_ListarMobiliario
AS
BEGIN
    SET NOCOUNT ON
    SELECT 
        m.IdMobiliario,
        m.Nombre,
        c.NombreCategoria,
        m.EstadoMobiliario,
        m.Material,
        m.VidaUtil,
        m.FechaAdquisicion,
        m.PrecioUnitario,
        m.Stock
    FROM Mobiliario m
    INNER JOIN Categoria c ON m.CategoriaId = c.IdCategoria
    WHERE m.Estado = 1
    ORDER BY m.Nombre
END
GO

-- REGISTRAR MOBILIARIO
CREATE OR ALTER PROCEDURE sp_RegistrarMobiliario
    @Nombre NVARCHAR(150),
    @CategoriaId INT,
    @EstadoMobiliario NVARCHAR(50),
    @Material NVARCHAR(100) = NULL,
    @VidaUtil INT = NULL,
    @FechaAdquisicion DATE = NULL,
    @PrecioUnitario DECIMAL(18,2),
    @Stock INT
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO Mobiliario 
    (
        Nombre,
        CategoriaId,
        EstadoMobiliario,
        Material,
        VidaUtil,
        FechaAdquisicion,
        PrecioUnitario,
        Stock
    )
    VALUES
    (
        @Nombre,
        @CategoriaId,
        @EstadoMobiliario,
        @Material,
        @VidaUtil,
        @FechaAdquisicion,
        @PrecioUnitario,
        @Stock
    )
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_RegistrarMobiliario
    @Nombre = 'Silla GAMER',
    @CategoriaId = 2,
    @EstadoMobiliario = 'En uso',
    @Material = 'Cuero',
    @VidaUtil = 5,
    @FechaAdquisicion = '2022-05-10',
    @PrecioUnitario = 250.00,
    @Stock = 8
GO

SELECT * FROM Mobiliario
GO

-- EDITAR MOBILIARIO --
CREATE OR ALTER PROCEDURE sp_EditarMobiliario
    @IdMobiliario INT,
    @Nombre NVARCHAR(150),
    @CategoriaId INT,
    @EstadoMobiliario NVARCHAR(50),
    @Material NVARCHAR(100) = NULL,
    @VidaUtil INT = NULL,
    @FechaAdquisicion DATE = NULL,
    @PrecioUnitario DECIMAL(18,2),
    @Stock INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Mobiliario
    SET 
        Nombre = @Nombre,
        CategoriaId = @CategoriaId,
        EstadoMobiliario = @EstadoMobiliario,
        Material = @Material,
        VidaUtil = @VidaUtil,
        FechaAdquisicion = @FechaAdquisicion,
        PrecioUnitario = @PrecioUnitario,
        Stock = @Stock
    WHERE IdMobiliario = @IdMobiliario
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_EditarMobiliario
    @IdMobiliario = 3,
    @Nombre = 'Mesa Oficina',
    @CategoriaId = 1,
    @EstadoMobiliario = 'En reparación',
    @Material = 'Madera',
    @VidaUtil = 8,
    @FechaAdquisicion = '2022-05-10',
    @PrecioUnitario = 350.00,
    @Stock = 5
GO

SELECT * FROM Mobiliario
GO

-- ELIMINAR MOBILIARIO (ELIMINACION LOGICA) --
CREATE OR ALTER PROCEDURE sp_EliminarMobiliario
    @IdMobiliario INT
AS
BEGIN
    SET NOCOUNT ON
    -- Validar existencia del mobiliario --
    IF NOT EXISTS (SELECT 1 FROM Mobiliario WHERE IdMobiliario = @IdMobiliario)
    BEGIN
        RAISERROR('El mobiliario con el ID proporcionado no existe.', 16, 1);
        RETURN
    END

    -- Actualizar Estado a 0 en lugar de eliminar físicamente --
    UPDATE Mobiliario
    SET Estado = 0
    WHERE IdMobiliario = @IdMobiliario;

    -- Devolver filas afectadas --
    SELECT @@ROWCOUNT AS FilasAfectadas
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_EliminarMobiliario 6
GO
EXEC sp_ListarMobiliario
GO
SELECT * FROM Mobiliario
GO

-- BUSCAR MOBILIARIO
CREATE OR ALTER PROCEDURE sp_BuscarMobiliario
    @IdMobiliario INT 
AS
BEGIN
    SET NOCOUNT ON

    SELECT 
        IdMobiliario,
        Nombre,
        CategoriaId,
        EstadoMobiliario,
        Material,
        VidaUtil,
        FechaAdquisicion,
        PrecioUnitario,
        Stock
    FROM Mobiliario
    WHERE IdMobiliario = @IdMobiliario
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_BuscarMobiliario 2
GO

/*========================= EVENTO =========================*/

-- LISTAR EVENTO --
CREATE OR ALTER PROCEDURE sp_ListarEventos
AS
BEGIN
    SELECT *
    FROM Evento 
    WHERE Estado = 1
    ORDER BY FechaInicio
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_ListarEventos
GO

-- REGISTRAR EVENTO
CREATE OR ALTER PROCEDURE sp_RegistrarEvento
    @NombreEvento NVARCHAR(150),
    @FechaInicio DATE,
    @FechaFin DATE,
    @Lugar NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO Evento (NombreEvento, FechaInicio, FechaFin, Lugar)
    VALUES (@NombreEvento, @FechaInicio, @FechaFin, @Lugar)
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_RegistrarEvento
    @NombreEvento = 'Feria Tecnológica 2025',
    @FechaInicio = '2025-08-01',
    @FechaFin = '2025-08-05',
    @Lugar = 'Centro de Convenciones Lima'

EXEC sp_ListarEventos
GO

-- EDITAR EVENTO --
CREATE OR ALTER  PROCEDURE sp_EditarEvento
    @IdEvento INT,
    @NombreEvento NVARCHAR(150),
    @FechaInicio DATE,
    @FechaFin DATE,
	@Lugar NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON
    UPDATE Evento
    SET 
        NombreEvento = @NombreEvento,
        FechaInicio = @FechaInicio,
        FechaFin = @FechaFin,
		Lugar = @Lugar
    WHERE IdEvento = @IdEvento
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_EditarEvento
    @IdEvento = 1,
    @NombreEvento = 'Expo Industrial 2025',
    @FechaInicio = '2025-09-10',
    @FechaFin = '2025-09-12',
    @Lugar = 'Parque de la Exposición'
GO

-- BUSCAR EVENTO --
CREATE OR ALTER PROCEDURE sp_BuscarEvento
    @IdEvento INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT * FROM Evento 
    WHERE IdEvento = @IdEvento
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
sp_BuscarEvento 6
GO

-- ELIMINAR EVENTO (ELIMINACION LOGICA) --
CREATE OR ALTER PROCEDURE sp_EliminarEvento
    @IdEvento INT
AS
BEGIN
    SET NOCOUNT ON
    -- Validar existencia del evento --
    IF NOT EXISTS (SELECT 1 FROM Evento WHERE IdEvento = @IdEvento)
    BEGIN
        RAISERROR('El evento con el ID proporcionado no existe.', 16, 1)
        RETURN
    END
    -- Actualizar Estado a 0 en lugar de eliminar físicamente --
    UPDATE Evento
    SET Estado = 0
    WHERE IdEvento = @IdEvento
    -- Devolver filas afectadas --
    SELECT @@ROWCOUNT AS FilasAfectadas
END
GO

/*========================= PROYECTO =========================*/

-- LISTAR REGISTRO DE PROYECTO --
CREATE OR ALTER PROCEDURE sp_ListarRegistroProyecto
AS
BEGIN
    SET NOCOUNT ON
    SELECT 
        rp.IdProyecto,
        rp.NombreProyecto,
        e.NombreEvento,
        e.Lugar,
        c.NombreCliente
    FROM RegistroProyecto rp
    INNER JOIN Evento e ON rp.IdEvento = e.IdEvento
    LEFT JOIN Cliente c ON rp.IdCliente = c.IdCliente
    WHERE rp.Estado = 1
    ORDER BY rp.NombreProyecto
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_ListarRegistroProyecto
GO

-- REGISTRAR REGISTRO DE PROYECTO --
CREATE OR ALTER PROCEDURE sp_RegistrarRegistroProyecto
    @NombreProyecto NVARCHAR(150),
    @IdEvento INT,
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO RegistroProyecto (NombreProyecto, IdEvento, IdCliente)
    VALUES (@NombreProyecto, @IdEvento, @IdCliente)
END
GO

-- EDITAR REGISTRO DE PROYECTO --
CREATE OR ALTER PROCEDURE sp_EditarProyecto
    @IdProyecto INT,
    @NombreProyecto NVARCHAR(150),
    @IdEvento INT,
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE RegistroProyecto
    SET 
        NombreProyecto = @NombreProyecto,
        IdEvento = @IdEvento,
        IdCliente = @IdCliente
    WHERE IdProyecto = @IdProyecto
END
GO

-- ELIMINAR REGISTRO DE PROYECTO (ELIMINACION LOGICA) --
CREATE OR ALTER PROCEDURE sp_EliminarProyecto  
    @IdProyecto INT
AS
BEGIN
    SET NOCOUNT ON
    -- Validar existencia del proyecto --
    IF NOT EXISTS (SELECT 1 FROM RegistroProyecto WHERE IdProyecto = @IdProyecto)
    BEGIN
        RAISERROR('El proyecto con el ID proporcionado no existe :3.', 16, 1)
        RETURN;
    END
    -- Actualizar Estado a 0 en lugar de eliminar físicamente --
    UPDATE RegistroProyecto
    SET Estado = 0
    WHERE IdProyecto = @IdProyecto
    -- Devolver filas afectadas --
    SELECT @@ROWCOUNT AS FilasAfectadas
END
GO

-- BUSCAR REGISTRO DE PROYECTO --
CREATE OR ALTER PROCEDURE sp_BuscarProyecto 
    @IdProyecto INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT 
        rp.IdProyecto,
        rp.NombreProyecto,
        c.NombreCliente,
        e.NombreEvento,
        e.Lugar
    FROM RegistroProyecto rp
    INNER JOIN Cliente c ON rp.IdCliente = c.IdCliente
    INNER JOIN Evento e ON rp.IdEvento = e.IdEvento
    WHERE rp.IdProyecto = @IdProyecto
END
GO



/*========================= ALQUILER =========================*/

-- LISTAR REGISTRO DE ALQUILER --
CREATE OR ALTER PROCEDURE sp_ListarRegistroAlquiler
AS
BEGIN
    SET NOCOUNT ON
    SELECT 
        ra.IdAlquiler,
        rp.NombreProyecto,
		e.NombreEvento,
        ra.FechaAlquiler,
        ra.FechaDevolucionEstimada,
        ra.EstadoAlquiler,
        ra.Total
    FROM RegistroAlquiler ra
    INNER JOIN RegistroProyecto rp ON ra.IdProyecto = rp.IdProyecto
	  INNER JOIN Evento e ON rp.IdEvento = e.IdEvento 
    WHERE ra.Estado = 1
    ORDER BY ra.FechaAlquiler DESC
END
GO

-- REGISTRAR ALQUILER CON DETALLE --
CREATE OR ALTER PROCEDURE sp_RegistrarAlquilerConDetalle
    @IdProyecto INT,
    @FechaAlquiler DATE,
    @FechaDevolucionEstimada DATE,
    @EstadoAlquiler NVARCHAR(50),
    @IdMobiliario INT = NULL,
    @Cantidad INT = NULL
AS
BEGIN
    SET NOCOUNT ON
    BEGIN TRY
        BEGIN TRANSACTION

        DECLARE @PrecioUnitario DECIMAL(18, 2)
        DECLARE @SubTotal DECIMAL(18, 2)
        DECLARE @Total DECIMAL(18, 2) = 0
        DECLARE @NuevoIdAlquiler INT
        -- Si hay mobiliario y cantidad, procesamos el detalle
        IF @IdMobiliario IS NOT NULL AND @Cantidad IS NOT NULL
        BEGIN
            -- Obtener precio unitario del mobiliario
            SELECT @PrecioUnitario = PrecioUnitario
            FROM Mobiliario
            WHERE IdMobiliario = @IdMobiliario AND Estado = 1

            IF @PrecioUnitario IS NULL
            BEGIN
                RAISERROR('El mobiliario no existe o está inactivo.', 16, 1)
                ROLLBACK
                RETURN
            END

            -- Verificar stock disponible
            DECLARE @StockActual INT
            SELECT @StockActual = Stock
            FROM Mobiliario
            WHERE IdMobiliario = @IdMobiliario

            IF @StockActual < @Cantidad
            BEGIN
                RAISERROR('No hay suficiente cantidad disponible del mobiliario.', 16, 1)
                ROLLBACK
                RETURN
            END

            -- Calcular precios
            SET @SubTotal = @Cantidad * @PrecioUnitario
            SET @Total = @SubTotal
        END

        -- Insertar RegistroAlquiler
        INSERT INTO RegistroAlquiler (
            IdProyecto,
            FechaAlquiler,
            FechaDevolucionEstimada,
            EstadoAlquiler,
            Total,
            Estado
        )
        VALUES (
            @IdProyecto,
            @FechaAlquiler,
            @FechaDevolucionEstimada,
            @EstadoAlquiler,
            ISNULL(@Total, 0),
            1
        )

        SET @NuevoIdAlquiler = SCOPE_IDENTITY()

        -- Insertar detalle si aplica --
        IF @IdMobiliario IS NOT NULL AND @Cantidad IS NOT NULL
        BEGIN
            INSERT INTO DetalleAlquiler (
                IdAlquiler,
                IdMobiliario,
                Cantidad,
                PrecioUnitario,
                SubTotal,
                Estado
            )
            VALUES (
                @NuevoIdAlquiler,
                @IdMobiliario,
                @Cantidad,
                @PrecioUnitario,
                @SubTotal,
                1
            )

            -- Actualizar stock
            UPDATE Mobiliario
            SET Stock = Stock - @Cantidad
            WHERE IdMobiliario = @IdMobiliario
        END

        COMMIT

        SELECT @NuevoIdAlquiler AS IdAlquilerRegistrado
    END TRY
    BEGIN CATCH
        ROLLBACK
        RAISERROR('Error al registrar el alquiler.', 16, 1)
    END CATCH
END
GO

-- LISTAR DETALLE ALQUILER --
CREATE OR ALTER PROCEDURE sp_ListarDetalleAlquilerxID 
    @IdAlquiler INT  
AS
BEGIN
    SET NOCOUNT ON
    SELECT 
	da.IdAlquiler,
        da.IdDetalle,
        ra.FechaAlquiler,
        m.Nombre AS NombreMobiliario,
        da.Cantidad,
        da.PrecioUnitario,
        da.SubTotal
    FROM DetalleAlquiler da
    INNER JOIN RegistroAlquiler ra ON da.IdAlquiler = ra.IdAlquiler
    INNER JOIN Mobiliario m ON da.IdMobiliario = m.IdMobiliario
    WHERE da.Estado = 1 AND da.IdAlquiler = @IdAlquiler  -- << Filtro por el ID recibido
    ORDER BY da.IdDetalle
END
GO

-- BUSCAR REGISTRO DE ALQUILER --
CREATE OR ALTER PROCEDURE sp_BuscarAlquiler 
    @IdAlquiler INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT 
        ra.IdAlquiler,
        ra.IdProyecto,
        ra.FechaAlquiler,
        ra.FechaDevolucionEstimada,
        ra.EstadoAlquiler,
        ra.Total
    FROM RegistroAlquiler ra
    WHERE ra.IdAlquiler = @IdAlquiler AND ra.Estado = 1
END
GO

-- EDITAR ALQUILER
CREATE OR ALTER PROCEDURE sp_EditarRegistroAlquiler
    @IdAlquiler INT,
    @IdProyecto INT,
    @FechaAlquiler DATE,
    @FechaDevolucionEstimada DATE,
    @EstadoAlquiler NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON
    UPDATE RegistroAlquiler
    SET 
        IdProyecto = @IdProyecto,
        FechaAlquiler = @FechaAlquiler,
        FechaDevolucionEstimada = @FechaDevolucionEstimada,
        EstadoAlquiler = @EstadoAlquiler
    WHERE IdAlquiler = @IdAlquiler AND Estado = 1
END
GO

-- ///// EJECUCION DE PRUEBA ///// --
EXEC sp_EditarRegistroAlquiler
    @IdAlquiler = 3,
    @IdProyecto = 8,
    @FechaAlquiler = '2025-06-22',
    @FechaDevolucionEstimada = '2025-12-28',
    @EstadoAlquiler = 'Finalizado'
GO


-- ELIMINAR ALQUILER (ELIMINACION LOGICA) --
CREATE OR ALTER PROCEDURE sp_EliminarAlquiler 
    @IdAlquiler INT
AS
BEGIN
    SET NOCOUNT ON
    BEGIN TRY
        BEGIN TRANSACTION
        -- Verificar si el alquiler existe y está activo
        IF NOT EXISTS (
            SELECT 1
            FROM RegistroAlquiler
            WHERE IdAlquiler = @IdAlquiler AND Estado = 1
        )
        BEGIN
            RAISERROR('El alquiler no existe o ya está inactivo.', 16, 1)
            ROLLBACK
            RETURN
        END

        -- Declarar variables para filas afectadas
        DECLARE @FilasDetalle INT = 0
        DECLARE @FilaAlquiler INT = 0
        -- Devolver stock del mobiliario alquilado
        DECLARE @IdMobiliario INT, @Cantidad INT

        DECLARE cur CURSOR FOR
            SELECT IdMobiliario, Cantidad
            FROM DetalleAlquiler
            WHERE IdAlquiler = @IdAlquiler AND Estado = 1

        OPEN cur
        FETCH NEXT FROM cur INTO @IdMobiliario, @Cantidad

        WHILE @@FETCH_STATUS = 0
        BEGIN
            UPDATE Mobiliario
            SET Stock = Stock + @Cantidad
            WHERE IdMobiliario = @IdMobiliario;

            FETCH NEXT FROM cur INTO @IdMobiliario, @Cantidad
        END

        CLOSE cur
        DEALLOCATE cur

        -- Marcar detalles como inactivos y contar filas
        UPDATE DetalleAlquiler
        SET Estado = 0
        WHERE IdAlquiler = @IdAlquiler AND Estado = 1

        SET @FilasDetalle = @@ROWCOUNT

        -- Marcar el alquiler como inactivo y contar fila
        UPDATE RegistroAlquiler
        SET Estado = 0
        WHERE IdAlquiler = @IdAlquiler AND Estado = 1

        SET @FilaAlquiler = @@ROWCOUNT

        COMMIT

        -- Devolver número total de filas modificadas
        SELECT (@FilasDetalle + @FilaAlquiler) AS FilasAfectadas
    END TRY
    BEGIN CATCH
        ROLLBACK

        DECLARE @ErrMsg NVARCHAR(4000), @ErrSeverity INT;
        SELECT @ErrMsg = ERROR_MESSAGE(), @ErrSeverity = ERROR_SEVERITY()
        RAISERROR(@ErrMsg, @ErrSeverity, 1)
    END CATCH
END
GO

-- ADICIONAR MOBILIARIO A UN ALQUILER --
CREATE OR ALTER PROCEDURE sp_AgregarDetalleAlquiler
    @IdAlquiler INT,
    @IdMobiliario INT,
    @Cantidad INT
AS
BEGIN
    SET NOCOUNT ON
    BEGIN TRY
        BEGIN TRANSACTION
		      IF @Cantidad = 0
        BEGIN
            RAISERROR('La cantidad no puede ser 0.', 16, 1)
            ROLLBACK
            RETURN
        END

        DECLARE @PrecioUnitario DECIMAL(18, 2)
        DECLARE @SubTotal DECIMAL(18, 2)
        DECLARE @StockActual INT
        DECLARE @CantidadExistente INT = 0
        DECLARE @SubTotalExistente DECIMAL(18, 2) = 0
        -- Validar existencia del alquiler
        IF NOT EXISTS (
            SELECT 1 FROM RegistroAlquiler
            WHERE IdAlquiler = @IdAlquiler AND Estado = 1
        )
        BEGIN
            RAISERROR('El alquiler no existe o está inactivo.', 16, 1)
            ROLLBACK
            RETURN
        END
        -- Obtener precio y stock del mobiliario
        SELECT 
            @PrecioUnitario = PrecioUnitario,
            @StockActual = Stock
        FROM Mobiliario
        WHERE IdMobiliario = @IdMobiliario AND Estado = 1
        -- Validar existencia
        IF @PrecioUnitario IS NULL
        BEGIN
            RAISERROR('El mobiliario no existe o está inactivo.', 16, 1)
            ROLLBACK
            RETURN
        END
        -- Verificar stock suficiente
        IF @Cantidad > @StockActual
        BEGIN
            RAISERROR('No hay stock suficiente para el mobiliario solicitado.', 16, 1)
            ROLLBACK
            RETURN
        END

        -- Verificar si ya existe detalle para el mismo alquiler y mobiliario
        IF EXISTS (
            SELECT 1 FROM DetalleAlquiler 
            WHERE IdAlquiler = @IdAlquiler AND IdMobiliario = @IdMobiliario AND Estado = 1
        )
        BEGIN
            -- Obtener cantidad y subtotal existentes
            SELECT 
                @CantidadExistente = Cantidad,
                @SubTotalExistente = SubTotal
            FROM DetalleAlquiler
            WHERE IdAlquiler = @IdAlquiler AND IdMobiliario = @IdMobiliario AND Estado = 1

            -- Calcular nuevos valores
            DECLARE @NuevaCantidad INT = @CantidadExistente + @Cantidad
            DECLARE @NuevoSubTotal DECIMAL(18, 2) = @PrecioUnitario * @NuevaCantidad
            DECLARE @DiferenciaSubTotal DECIMAL(18, 2) = @NuevoSubTotal - @SubTotalExistente

            -- Actualizar detalle existente
            UPDATE DetalleAlquiler
            SET 
                Cantidad = @NuevaCantidad,
                SubTotal = @NuevoSubTotal
            WHERE IdAlquiler = @IdAlquiler AND IdMobiliario = @IdMobiliario AND Estado = 1

            -- Actualizar Total en RegistroAlquiler sumando sólo la diferencia
            UPDATE RegistroAlquiler
            SET Total = Total + @DiferenciaSubTotal
            WHERE IdAlquiler = @IdAlquiler

            -- Actualizar stock del mobiliario
            UPDATE Mobiliario
            SET Stock = Stock - @Cantidad
            WHERE IdMobiliario = @IdMobiliario
        END
        ELSE
        BEGIN
            -- Calcular SubTotal para nuevo detalle
            SET @SubTotal = @PrecioUnitario * @Cantidad

            -- Insertar nuevo detalle
            INSERT INTO DetalleAlquiler (
                IdAlquiler,
                IdMobiliario,
                Cantidad,
                PrecioUnitario,
                SubTotal,
                Estado
            )
            VALUES (
                @IdAlquiler,
                @IdMobiliario,
                @Cantidad,
                @PrecioUnitario,
                @SubTotal,
                1
            )

            -- Actualizar Total en RegistroAlquiler
            UPDATE RegistroAlquiler
            SET Total = Total + @SubTotal
            WHERE IdAlquiler = @IdAlquiler;

            -- Actualizar stock del mobiliario
            UPDATE Mobiliario
            SET Stock = Stock - @Cantidad
            WHERE IdMobiliario = @IdMobiliario;
        END

        COMMIT

        SELECT 'Detalle registrado o actualizado, total actualizado y stock descontado correctamente.' AS Mensaje

    END TRY
    BEGIN CATCH
        ROLLBACK
        RAISERROR('Error al agregar el detalle del alquiler.', 16, 1)
    END CATCH
END
GO

-- EDITAR DETALLE DE ALQUILER --
CREATE OR ALTER PROCEDURE sp_EditarDetalleAlquiler
    @IdDetalle INT,
    @IdMobiliarioNuevo INT,
    @CantidadNueva INT
AS
BEGIN
    SET NOCOUNT ON
    BEGIN TRY
        BEGIN TRANSACTION
        -- Validar cantidad nueva --
        IF @CantidadNueva <= 0
        BEGIN
            RAISERROR('La cantidad nueva debe ser mayor que 0.', 16, 1)
            ROLLBACK
            RETURN
        END

        -- Variables para datos actuales --
        DECLARE 
            @IdAlquiler INT,
            @IdMobiliarioActual INT,
            @CantidadActual INT,
            @PrecioUnitarioActual DECIMAL(18, 2),
            @SubTotalActual DECIMAL(18, 2),
            @PrecioUnitarioNuevo DECIMAL(18, 2),
            @StockActual INT,
            @StockNuevo INT,
            @NuevoSubTotal DECIMAL(18, 2),
            @DiferenciaSubTotal DECIMAL(18, 2);

        -- Obtener los datos actuales del detalle --
        SELECT 
            @IdAlquiler = IdAlquiler,
            @IdMobiliarioActual = IdMobiliario,
            @CantidadActual = Cantidad,
            @PrecioUnitarioActual = PrecioUnitario,
            @SubTotalActual = SubTotal
        FROM DetalleAlquiler
        WHERE IdDetalle = @IdDetalle AND Estado = 1

        IF @IdAlquiler IS NULL
        BEGIN
            RAISERROR('El detalle de alquiler no existe o está inactivo.', 16, 1)
            ROLLBACK
            RETURN
        END

        -- Obtener stock del mobiliario actual --
        SELECT @StockActual = Stock FROM Mobiliario WHERE IdMobiliario = @IdMobiliarioActual AND Estado = 1
        IF @StockActual IS NULL
        BEGIN
            RAISERROR('El mobiliario actual no existe o está inactivo.', 16, 1)
            ROLLBACK
            RETURN
        END

        -- Obtener precio y stock del mobiliario nuevo --
        SELECT 
            @PrecioUnitarioNuevo = PrecioUnitario,
            @StockNuevo = Stock
        FROM Mobiliario
        WHERE IdMobiliario = @IdMobiliarioNuevo AND Estado = 1

        IF @PrecioUnitarioNuevo IS NULL
        BEGIN
            RAISERROR('El mobiliario nuevo no existe o está inactivo.', 16, 1)
            ROLLBACK
            RETURN
        END

        -- Si el mobiliario no cambia, solo ajustamos cantidad --
        IF @IdMobiliarioActual = @IdMobiliarioNuevo
        BEGIN
            DECLARE @DiferenciaCantidad INT = @CantidadNueva - @CantidadActual

            -- Validar stock para aumento
            IF @DiferenciaCantidad > 0 AND @DiferenciaCantidad > @StockActual
            BEGIN
                RAISERROR('No hay stock suficiente para aumentar la cantidad solicitada.', 16, 1)
                ROLLBACK
                RETURN
            END

            SET @NuevoSubTotal = @PrecioUnitarioActual * @CantidadNueva
            SET @DiferenciaSubTotal = @NuevoSubTotal - @SubTotalActual

            UPDATE DetalleAlquiler
            SET 
                Cantidad = @CantidadNueva,
                SubTotal = @NuevoSubTotal
            WHERE IdDetalle = @IdDetalle

            UPDATE RegistroAlquiler
            SET Total = Total + @DiferenciaSubTotal
            WHERE IdAlquiler = @IdAlquiler

            UPDATE Mobiliario
            SET Stock = Stock - @DiferenciaCantidad
            WHERE IdMobiliario = @IdMobiliarioActual
        END
        ELSE
        BEGIN
            -- El mobiliario cambia: devolvemos stock anterior y descontamos stock nuevo --
            -- Validar stock suficiente en mobiliario nuevo --
            IF @CantidadNueva > @StockNuevo
            BEGIN
                RAISERROR('No hay stock suficiente para el mobiliario nuevo.', 16, 1)
                ROLLBACK
                RETURN
            END

            SET @NuevoSubTotal = @PrecioUnitarioNuevo * @CantidadNueva
            SET @DiferenciaSubTotal = @NuevoSubTotal - @SubTotalActual

            -- Actualizar detalle con nuevo mobiliario, cantidad, precio y subtotal --
            UPDATE DetalleAlquiler
            SET 
                IdMobiliario = @IdMobiliarioNuevo,
                Cantidad = @CantidadNueva,
                PrecioUnitario = @PrecioUnitarioNuevo,
                SubTotal = @NuevoSubTotal
            WHERE IdDetalle = @IdDetalle

            -- Ajustar total en RegistroAlquiler --
            UPDATE RegistroAlquiler
            SET Total = Total + @DiferenciaSubTotal
            WHERE IdAlquiler = @IdAlquiler

            -- Devolver stock al mobiliario antiguo --
            UPDATE Mobiliario
            SET Stock = Stock + @CantidadActual
            WHERE IdMobiliario = @IdMobiliarioActual

            -- Descontar stock del mobiliario nuevo --
            UPDATE Mobiliario
            SET Stock = Stock - @CantidadNueva
            WHERE IdMobiliario = @IdMobiliarioNuevo
        END

        COMMIT

        SELECT 'Detalle de alquiler actualizado correctamente, total ajustado y stock modificado.' AS Mensaje

    END TRY
    BEGIN CATCH
        ROLLBACK
        RAISERROR('Error al editar el detalle del alquiler.', 16, 1)
    END CATCH
END
GO

-- ELIMINAR DETALLE DE ALQUILER (ELIMINACION LOGICA) --
CREATE OR ALTER PROCEDURE sp_EliminarDetalleAlquiler 
    @IdDetalle INT
AS
BEGIN
    SET NOCOUNT ON
    BEGIN TRY
        BEGIN TRANSACTION

        DECLARE @IdMobiliario INT;
        DECLARE @IdAlquiler INT;
        DECLARE @Cantidad INT;
        DECLARE @SubTotal DECIMAL(18, 2)

        -- Verificar existencia del detalle activo --
        IF NOT EXISTS (SELECT 1 FROM DetalleAlquiler WHERE IdDetalle = @IdDetalle AND Estado = 1)
        BEGIN
            RAISERROR('El detalle no existe o ya fue eliminado.', 16, 1)
            ROLLBACK;
            RETURN;
        END

        -- Obtener datos del detalle --
        SELECT 
            @IdMobiliario = IdMobiliario,
            @IdAlquiler = IdAlquiler,
            @Cantidad = Cantidad,
            @SubTotal = SubTotal
        FROM DetalleAlquiler
        WHERE IdDetalle = @IdDetalle

        -- Marcar el detalle como inactivo (eliminado) --
        UPDATE DetalleAlquiler
        SET Estado = 0
        WHERE IdDetalle = @IdDetalle

        DECLARE @FilasDetalle INT = @@ROWCOUNT

        -- Devolver stock al mobiliario --
        UPDATE Mobiliario
        SET Stock = Stock + @Cantidad
        WHERE IdMobiliario = @IdMobiliario

        DECLARE @FilasMobiliario INT = @@ROWCOUNT

        -- Restar subtotal del total del alquiler --
        UPDATE RegistroAlquiler
        SET Total = Total - @SubTotal
        WHERE IdAlquiler = @IdAlquiler

        DECLARE @FilasAlquiler INT = @@ROWCOUNT

        COMMIT

        -- Devolver el total de filas afectadas --
        SELECT (@FilasDetalle + @FilasMobiliario + @FilasAlquiler) AS FilasAfectadas

    END TRY
    BEGIN CATCH
        ROLLBACK

        DECLARE @ErrMsg NVARCHAR(4000), @ErrSeverity INT
        SELECT @ErrMsg = ERROR_MESSAGE(), @ErrSeverity = ERROR_SEVERITY()
        RAISERROR(@ErrMsg, @ErrSeverity, 1)
    END CATCH
END
GO

-- BUSCAR  DETALLE DE ALQUILER --
CREATE OR ALTER PROCEDURE sp_BuscarDetalleAlquiler 
    @IdDetalle INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT 
        da.IdDetalle,
        da.IdAlquiler,
        m.Nombre,
        da.Cantidad,
        da.PrecioUnitario,
        da.SubTotal,
		m.IdMobiliario
    FROM DetalleAlquiler da
    INNER JOIN Mobiliario m ON m.IdMobiliario = da.IdMobiliario
    WHERE da.IdDetalle = @IdDetalle
END
GO

-- ///// EJEMPLO DE EJECUCION ///// --
EXEC sp_BuscarDetalleAlquiler @IdDetalle = 1
GO


--LOGIN 
CREATE OR ALTER PROCEDURE sp_LoginUsuario
    @correo NVARCHAR(100),
    @clave NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 
        FROM Usuarios
        WHERE Email = @correo
          AND PasswordHash = @clave
    )
    BEGIN
        SELECT 
            Id, 
            NombreCompleto, 
            Email,
			FechaRegistro
        FROM Usuarios
        WHERE Email = @correo 
          AND PasswordHash = @clave;
    END
    -- Si no existe, no hace nada, no devuelve filas
END






