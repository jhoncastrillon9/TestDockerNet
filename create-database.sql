-- Script para crear la base de datos y tabla TestData
-- Ejecutar como usuario con permisos de administrador en SQL Server

-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'TestNetDB')
BEGIN
    CREATE DATABASE TestNetDB;
    PRINT 'Base de datos TestNetDB creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos TestNetDB ya existe.';
END
GO

-- Usar la base de datos
USE TestNetDB;
GO

-- Crear la tabla TestData si no existe
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TestData')
BEGIN
    CREATE TABLE TestData (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        Value DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        IsActive BIT NOT NULL DEFAULT 1
    );
    
    -- Crear índices para mejor rendimiento
    CREATE INDEX IX_TestData_IsActive ON TestData(IsActive);
    CREATE INDEX IX_TestData_CreatedAt ON TestData(CreatedAt);
    
    PRINT 'Tabla TestData creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla TestData ya existe.';
END
GO

-- Verificar que el usuario TestNetUser tenga acceso
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'TestNetUser')
BEGIN
    -- Crear usuario de base de datos
    CREATE USER TestNetUser FOR LOGIN TestNetUser;
    PRINT 'Usuario TestNetUser creado en la base de datos.';
END
ELSE
BEGIN
    PRINT 'El usuario TestNetUser ya existe en la base de datos.';
END
GO

-- Asignar permisos al usuario
GRANT SELECT, INSERT, UPDATE, DELETE ON TestData TO TestNetUser;
GRANT SELECT ON SCHEMA::dbo TO TestNetUser;
PRINT 'Permisos asignados al usuario TestNetUser.';
GO

-- Insertar algunos datos de prueba
IF NOT EXISTS (SELECT * FROM TestData)
BEGIN
    INSERT INTO TestData (Name, Description, Value, CreatedAt, IsActive) VALUES
    ('Dato de Prueba 1', 'Primer dato de prueba para verificar la funcionalidad', 42.50, GETUTCDATE(), 1),
    ('Dato de Prueba 2', 'Segundo dato de prueba con diferentes valores', 100.00, GETUTCDATE(), 1),
    ('Dato de Prueba 3', 'Tercer dato de prueba para completar la muestra', 75.25, GETUTCDATE(), 1);
    
    PRINT 'Datos de prueba insertados exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla ya contiene datos.';
END
GO

-- Verificar la estructura y datos
SELECT 'Estructura de la tabla:' AS Info;
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'TestData'
ORDER BY ORDINAL_POSITION;

SELECT 'Datos en la tabla:' AS Info;
SELECT * FROM TestData;

PRINT 'Script ejecutado exitosamente.';
GO
