# NEXUS — Release Candidate 1 (v1.0.0-rc.1)

## Objetivo
Entregar una versión candidata para evaluación externa. Esta RC1 permite revisar la aplicación Windows Forms, sus pantallas y controles, la campaña y la persistencia disponible.

## Instalación y ejecución
1. Descargar el artefacto `NEXUS-RC1-win-x64` desde la ejecución exitosa de GitHub Actions.
2. Extraer el ZIP en una carpeta local.
3. Ejecutar `NEXUS.exe` en Windows x64. No se necesita instalar el runtime de .NET porque el paquete se publica como autocontenido.
4. Para compilar desde el código, instalar .NET 10 SDK y ejecutar `dotnet restore NEXUS.slnx` y `dotnet build NEXUS.slnx -c Release`.

## Configuración de SQL opcional
Ejecutar en SSMS los scripts de `database/` en el orden indicado en README. Configurar `NEXUS_SQL_CONNECTION` como variable de entorno local. No usar ni publicar credenciales compartidas.

## Pruebas QA
- Inicio, creación y selección de perfil.
- Navegación entre hangar, campaña, suministros, inventario y arena.
- Controles de teclado y botones.
- Completar una misión y comprobar recompensas, experiencia y logros.
- Guardar perfil, cerrar y continuar.
- Repetir con SQL configurado y sin SQL.
- Revisar que los errores de conexión no eliminen el guardado local.

## Limitaciones conocidas
- La integración completa de las instantáneas de `PartidaRepository` con el estado de combate de Form1 aún necesita prueba de extremo a extremo.
- No se incluye instalador comercial firmado.
- Las pruebas de interacción, rendimiento y compatibilidad deben completarse en equipos Windows reales.
- La sincronización SQL depende de que el evaluador configure su propio servidor y variable de entorno.

## Evidencias
Registrar versión de Windows, resultado de ejecución, pasos realizados, capturas y errores encontrados. No marcar un caso como aprobado si no se ejecutó.