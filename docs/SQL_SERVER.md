# Integración con SQL Server — NEXUS

## Arquitectura actual

El proyecto utiliza `Microsoft.Data.SqlClient` y concentra la creación de conexiones en `Data/NexusDbConnectionFactory.cs`. Los repositorios SQL se encuentran en la carpeta `Data`:

- `JugadorRepository`: obtiene o registra el jugador.
- `PartidaRepository`: guarda y recupera instantáneas de partidas, inventario y misiones.
- `ProfileRepository`: guarda y recupera la progresión global del perfil.

La aplicación también mantiene un guardado local JSON en la carpeta de datos del usuario. Así puede conservar el perfil cuando SQL Server no está disponible.

## Configurar la conexión

El repositorio no guarda una cadena de conexión personal. En Windows, crea la variable de entorno de usuario:

```powershell
[Environment]::SetEnvironmentVariable(
  "NEXUS_SQL_CONNECTION",
  "Server=TU_SERVIDOR;Database=NEXUS_DB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;",
  "User"
)
```

Cambia `TU_SERVIDOR` por el nombre de tu instancia de SQL Server. Cierra y vuelve a abrir Visual Studio para que reciba la variable.

## Orden de ejecución en SQL Server Management Studio

Ejecuta los scripts en este orden:

1. `database/NEXUS_DB.sql`
2. `database/02_ampliacion_partidas.sql`
3. `database/03_perfiles_nexus.sql`

Los scripts comprueban si las tablas existen antes de crearlas. No eliminan los registros actuales.

## Verificar el esquema

```sql
USE NEXUS_DB;
GO

SELECT name
FROM sys.tables
WHERE name IN (
    'Jugadores',
    'Sectores',
    'Partidas',
    'CatalogoObjetos',
    'InventarioPartida',
    'Misiones',
    'ProgresoMision',
    'PerfilesNEXUS'
)
ORDER BY name;
GO
```

## Verificar jugadores y perfiles

```sql
USE NEXUS_DB;
GO

SELECT * FROM dbo.Jugadores ORDER BY IdJugador DESC;
SELECT IdJugador, FechaActualizacion, ISJSON(DatosPerfil) AS PerfilValido
FROM dbo.PerfilesNEXUS;
GO
```

## Comportamiento cuando SQL no está disponible

El guardado local de perfil sigue funcionando. La sincronización SQL se intenta cuando existe un identificador de jugador y la variable `NEXUS_SQL_CONNECTION` está configurada. Si SQL falla, el juego conserva el archivo local y no bloquea el inicio de una partida.

## Seguridad

- No subas cadenas de conexión con contraseñas al repositorio.
- Para despliegues con varios usuarios, utiliza una cuenta SQL con permisos mínimos.
- Protege las copias de seguridad y limita el acceso a los archivos de perfil.
- Antes de ofrecer sincronización en línea, define autenticación, autorización y resolución de conflictos entre dispositivos.

## Validación pendiente

La integración debe probarse en Visual Studio con SQL Server real. La presencia de repositorios y scripts no demuestra por sí sola que el guardado de extremo a extremo esté validado.
