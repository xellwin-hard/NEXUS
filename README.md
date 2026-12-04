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
