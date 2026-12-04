/*
  NEXUS - Persistencia de perfil comercial
  Ejecutar después de database/02_ampliacion_partidas.sql.
  No elimina ni modifica las tablas existentes.
*/
USE NEXUS_DB;
GO

IF OBJECT_ID(N'dbo.PerfilesNEXUS', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PerfilesNEXUS
    (
        IdJugador INT NOT NULL
            CONSTRAINT PK_PerfilesNEXUS PRIMARY KEY,
        DatosPerfil NVARCHAR(MAX) NOT NULL,
        FechaActualizacion DATETIME2(0) NOT NULL
            CONSTRAINT DF_PerfilesNEXUS_Fecha DEFAULT (SYSUTCDATETIME()),
        VersionFila ROWVERSION NOT NULL,
        CONSTRAINT FK_PerfilesNEXUS_Jugadores
            FOREIGN KEY (IdJugador) REFERENCES dbo.Jugadores(IdJugador),
        CONSTRAINT CK_PerfilesNEXUS_JSON
            CHECK (ISJSON(DatosPerfil) = 1)
    );
END;
GO

SELECT
    t.name AS Tabla,
    c.name AS Columna,
    ty.name AS TipoDato
FROM sys.tables t
INNER JOIN sys.columns c ON c.object_id = t.object_id
INNER JOIN sys.types ty ON ty.user_type_id = c.user_type_id
WHERE t.name = N'PerfilesNEXUS'
ORDER BY c.column_id;
GO
