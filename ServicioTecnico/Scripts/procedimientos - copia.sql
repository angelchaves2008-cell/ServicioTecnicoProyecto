/* ==========================================================
   Procedimientos almacenados - ServicioTecnicoDB
   Ejecutar DESPUES de crear_tablas.sql
   ========================================================== */
USE ServicioTecnicoDB;
GO

/* ---------------- USUARIOS ---------------- */
CREATE OR ALTER PROCEDURE usp_Usuarios_Listar
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono
    FROM Usuarios;
END
GO

CREATE OR ALTER PROCEDURE usp_Usuarios_Insertar
    @Nombre NVARCHAR(100),
    @CorreoElectronico NVARCHAR(100),
    @Telefono NVARCHAR(20)
AS
BEGIN
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono)
    VALUES (@Nombre, @CorreoElectronico, @Telefono);
END
GO

CREATE OR ALTER PROCEDURE usp_Usuarios_Actualizar
    @UsuarioID INT,
    @Nombre NVARCHAR(100),
    @CorreoElectronico NVARCHAR(100),
    @Telefono NVARCHAR(20)
AS
BEGIN
    UPDATE Usuarios
    SET Nombre = @Nombre,
        CorreoElectronico = @CorreoElectronico,
        Telefono = @Telefono
    WHERE UsuarioID = @UsuarioID;
END
GO

CREATE OR ALTER PROCEDURE usp_Usuarios_Eliminar
    @UsuarioID INT
AS
BEGIN
    DELETE FROM Usuarios WHERE UsuarioID = @UsuarioID;
END
GO

/* ---------------- EQUIPOS ---------------- */
CREATE OR ALTER PROCEDURE usp_Equipos_Listar
AS
BEGIN
    SELECT e.EquipoID, e.TipoEquipo, e.Modelo, e.UsuarioID, u.Nombre AS NombreUsuario
    FROM Equipos e
    INNER JOIN Usuarios u ON e.UsuarioID = u.UsuarioID;
END
GO

CREATE OR ALTER PROCEDURE usp_Equipos_Insertar
    @TipoEquipo NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @UsuarioID INT
AS
BEGIN
    INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID)
    VALUES (@TipoEquipo, @Modelo, @UsuarioID);
END
GO

CREATE OR ALTER PROCEDURE usp_Equipos_Actualizar
    @EquipoID INT,
    @TipoEquipo NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @UsuarioID INT
AS
BEGIN
    UPDATE Equipos
    SET TipoEquipo = @TipoEquipo,
        Modelo = @Modelo,
        UsuarioID = @UsuarioID
    WHERE EquipoID = @EquipoID;
END
GO

CREATE OR ALTER PROCEDURE usp_Equipos_Eliminar
    @EquipoID INT
AS
BEGIN
    DELETE FROM Equipos WHERE EquipoID = @EquipoID;
END
GO

/* ---------------- TECNICOS ---------------- */
CREATE OR ALTER PROCEDURE usp_Tecnicos_Listar
AS
BEGIN
    SELECT TecnicoID, Nombre, Especialidad
    FROM Tecnicos;
END
GO

CREATE OR ALTER PROCEDURE usp_Tecnicos_Insertar
    @Nombre NVARCHAR(100),
    @Especialidad NVARCHAR(100)
AS
BEGIN
    INSERT INTO Tecnicos (Nombre, Especialidad)
    VALUES (@Nombre, @Especialidad);
END
GO

CREATE OR ALTER PROCEDURE usp_Tecnicos_Actualizar
    @TecnicoID INT,
    @Nombre NVARCHAR(100),
    @Especialidad NVARCHAR(100)
AS
BEGIN
    UPDATE Tecnicos
    SET Nombre = @Nombre,
        Especialidad = @Especialidad
    WHERE TecnicoID = @TecnicoID;
END
GO

CREATE OR ALTER PROCEDURE usp_Tecnicos_Eliminar
    @TecnicoID INT
AS
BEGIN
    DELETE FROM Tecnicos WHERE TecnicoID = @TecnicoID;
END
GO

/* ---------------- LOGIN ---------------- */
IF OBJECT_ID('Administradores', 'U') IS NULL
BEGIN
    CREATE TABLE Administradores (
        AdminID       INT IDENTITY(1,1) PRIMARY KEY,
        NombreUsuario VARCHAR(50) NOT NULL UNIQUE,
        ClaveHash     VARBINARY(32) NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Administradores WHERE NombreUsuario = 'admin')
BEGIN
    INSERT INTO Administradores (NombreUsuario, ClaveHash)
    VALUES ('admin', HASHBYTES('SHA2_256', 'admin123'));
END
GO

CREATE OR ALTER PROCEDURE usp_Login
    @NombreUsuario VARCHAR(50),
    @Clave VARCHAR(50)
AS
BEGIN
    SELECT AdminID, NombreUsuario
    FROM Administradores
    WHERE NombreUsuario = @NombreUsuario
      AND ClaveHash = HASHBYTES('SHA2_256', @Clave);
END
GO
