# NEXUS — Videojuego de exploración y combate 2D

NEXUS es un proyecto académico en C# que evoluciona desde una aventura de exploración por consola hacia un videojuego de escritorio con interfaz gráfica. La propuesta conserva los personajes, recursos, inventario, eventos y misión del Núcleo Energético desarrollados en H3.

## Estado del proyecto

- **H3:** versión de consola con clases `Personaje`, `Cadete`, `Enemigo`, `Robot` y `Objeto`; exploración en mapa lógico 5 × 5, inventario, encuentros y misión principal.
- **Evolución gráfica:** el repositorio contiene `Form1.cs`, un prototipo de Windows Forms con pantallas de introducción, registro, hangar, selección de mapas y arena 2D; incluye animación, HUD, controles, clases, armas ficticias, enemigos y jefes.
- **SQL Server:** `Data/` incluye repositorios para jugadores, instantáneas de partidas y perfiles. Las migraciones SQL se ejecutan en orden y el guardado local JSON permite conservar el perfil cuando SQL no está disponible.
- **Campaña y progresión:** `Gameplay/GameSystems.cs` contiene siete misiones secuenciales, recompensas, experiencia, niveles y logros.
- **Centro de operaciones:** la interfaz WinForms incluye campaña, suministros, inventario y logros; las victorias de misión actualizan el perfil.
- **Dificultad Extremo:** incorpora tres jefes distintos en las oleadas 3, 4 y 5.
- **Integración WinForms:** el proyecto ya está configurado como aplicación Windows Forms, el punto de entrada inicia `Form1` y la solución apunta al proyecto correcto. Se añadió una compilación automática para Windows mediante GitHub Actions.
- **Pendiente de prueba local:** compilar en Windows, ejecutar las tres migraciones SQL, comprobar el flujo completo de campaña, probar guardado local y SQL, y validar el juego en equipos limpios.

> Esta rama amplía el prototipo, pero todavía no debe anunciarse como producto listo para vender. Faltan pruebas de aceptación en Windows, revisión de licencias de recursos, instalador, privacidad, soporte y validación de rendimiento.

## Tecnologías

- C# y .NET (el proyecto actual declara `net10.0`).
- Windows Forms y `System.Drawing` en el prototipo gráfico.
- SQL Server para el registro de jugadores y futura persistencia.
- `Microsoft.Data.SqlClient` documentado como proveedor usado durante el avance H4.

## Estructura principal

```text
NEXUS/
├── Program.cs
├── Form1.cs
├── NEXUS.csproj
├── NEXUS.slnx
├── Data/
│   ├── NexusDbConnectionFactory.cs
│   ├── JugadorRepository.cs
│   ├── PartidaRepository.cs
│   ├── PartidaSnapshot.cs
│   └── ProfileRepository.cs
├── Gameplay/
│   └── GameSystems.cs
├── database/
│   ├── NEXUS_DB.sql
│   ├── 02_ampliacion_partidas.sql
│   └── 03_perfiles_nexus.sql
└── docs/
    ├── diseno-del-juego.md
    ├── arquitectura-actual.md
    ├── arquitectura-propuesta.md
    ├── modelo-de-datos-propuesto.md
    ├── analisis-tecnico.md
    ├── AVANCES_HITO_4.md
    ├── SQL_SERVER.md
    └── evidencias/
```

## Cómo revisar y ejecutar

1. Clona el repositorio: `git clone https://github.com/xellwin-hard/NEXUS.git`.
2. Abre `NEXUS.slnx` o `NEXUS.csproj` con una versión de Visual Studio compatible con el SDK .NET instalado.
3. El proyecto está configurado para Windows Forms sobre `net10.0-windows`. Abre la solución y compila en Windows con .NET 10 SDK. La interfaz construye sus controles desde `Form1.cs`, por lo que no depende de un archivo Designer.
4. Ejecuta en SSMS, en este orden: `database/NEXUS_DB.sql`, `database/02_ampliacion_partidas.sql` y `database/03_perfiles_nexus.sql`.
5. Configura la variable de entorno de usuario `NEXUS_SQL_CONNECTION` con la cadena de tu servidor local. No publiques cadenas ni contraseñas.
6. Compila en Windows con `dotnet build NEXUS.slnx --configuration Release` y ejecuta desde Visual Studio. Revisa GitHub Actions para el resultado de la compilación.

## Documentación

- [Diseño del videojuego](docs/diseno-del-juego.md)
- [Arquitectura actual](docs/arquitectura-actual.md)
- [Arquitectura propuesta](docs/arquitectura-propuesta.md)
- [Modelo de datos propuesto](docs/modelo-de-datos-propuesto.md)
- [Análisis técnico](docs/analisis-tecnico.md)
- [Bocetos y diagramas](docs/evidencias/)\n- [Guía de capturas reales](docs/evidencias/README.md)
- [Control de calidad y lanzamiento](docs/CONTROL_CALIDAD_LANZAMIENTO.md)
- [Integración SQL Server](docs/SQL_SERVER.md)

## Base de datos

Los scripts `database/NEXUS_DB.sql`, `database/02_ampliacion_partidas.sql` y `database/03_perfiles_nexus.sql` crean la estructura por etapas. `ProfileRepository` sincroniza la progresión global en SQL; `GameSaveService` mantiene el respaldo local JSON. `PartidaRepository` guarda instantáneas de combate, y su integración con el estado completo del formulario todavía requiere una prueba de extremo a extremo.

## Autor

Axel Erwin Pozo Teran

## Repositorio

https://github.com/xellwin-hard/NEXUS


## Release Candidate 1 — v1.0.0-rc.1

Esta versión candidata se prepara para pruebas académicas de QA. Incluye la interfaz Windows Forms, campaña y progresión, inventario, suministros, logros, guardado local de perfil y sincronización opcional de perfil con SQL Server.

### Requisitos
- Windows 10/11 de 64 bits.
- .NET 10 SDK para compilar desde el código.
- SQL Server y SSMS solo si se desea probar la sincronización remota.

### Compilar y ejecutar
Desde la carpeta raíz del repositorio, en PowerShell:

```powershell
dotnet restore NEXUS.slnx
dotnet build NEXUS.slnx --configuration Release
dotnet run --project NEXUS.csproj --configuration Release
```

También se puede abrir `NEXUS.slnx` en Visual Studio compatible con .NET 10 y ejecutar el proyecto NEXUS.

### Configuración opcional de SQL Server
1. Abrir SSMS y ejecutar, en este orden, `database/NEXUS_DB.sql`, `database/02_ampliacion_partidas.sql` y `database/03_perfiles_nexus.sql`.
2. Crear una variable de entorno de usuario llamada `NEXUS_SQL_CONNECTION` con la cadena de conexión del servidor de pruebas.
3. Reiniciar la terminal o Visual Studio para que lea la variable.
4. No subir cadenas de conexión ni contraseñas al repositorio.

El juego puede utilizar el guardado local JSON cuando SQL Server no está configurado o no está disponible. Para la prueba básica no se proporciona un usuario SQL compartido: cada evaluador debe usar su propia configuración local o probar el modo sin SQL.

### Pruebas sugeridas
- Crear un perfil y avanzar en la campaña.
- Guardar, cerrar la aplicación y volver a abrirla.
- Revisar inventario, progreso y logros.
- Si SQL está configurado, comprobar el registro de perfil en `dbo.PerfilesNEXUS`.
- Probar el modo sin conexión a SQL.

### Limitaciones conocidas
- La integración de `PartidaRepository` con todo el estado de la partida en el formulario necesita una prueba de extremo a extremo.
- La persistencia SQL requiere que el evaluador configure su propia conexión y ejecute los scripts.
- No se incluye todavía un instalador comercial firmado.
- La compatibilidad visual y el rendimiento deben probarse en distintos equipos Windows.
- La compilación automatizada no reemplaza la prueba manual de juego ni confirma la recuperación de cada dato.

Consulta [ENGINEERING_REVIEW.md](ENGINEERING_REVIEW.md) y [CONTROL_CALIDAD_LANZAMIENTO.md](docs/CONTROL_CALIDAD_LANZAMIENTO.md) para el detalle técnico.
