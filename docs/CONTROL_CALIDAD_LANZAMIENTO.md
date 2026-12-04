# Lista de control para una versión comercial de NEXUS

Este documento separa lo que ya existe de lo que todavía debe probarse. Una función escrita en el repositorio no se considera terminada hasta que funciona en una compilación limpia.

## 1. Funciones del juego

- [ ] Completar las siete misiones en orden y comprobar los desbloqueos.
- [ ] Verificar que una misión completada no entregue recompensas por segunda vez.
- [ ] Probar VANGUARD, SPECTRE y NETRUNNER con sus habilidades.
- [ ] Probar las seis armas, sus costes de energía y sus mejoras.
- [ ] Probar los cuatro sectores y sus efectos ambientales.
- [ ] Completar las dificultades Fácil, Intermedio, Difícil y Extremo.
- [ ] En Extremo, derrotar los tres jefes de las oleadas 3, 4 y 5.
- [ ] Verificar que los suministros comprados se guardan, se consumen y producen el efecto anunciado.
- [ ] Comprobar que los logros se conceden una sola vez.
- [ ] Comprobar que la pausa detiene el motor de juego y que continuar lo reanuda.

## 2. Guardado y base de datos

- [ ] Crear un perfil nuevo y volver a abrirlo después de cerrar la aplicación.
- [ ] Guardar una partida en combate y restaurar la misma oleada, escuadrón y recursos.
- [ ] Verificar guardado local cuando SQL Server no está disponible.
- [ ] Configurar NEXUS_SQL_CONNECTION y ejecutar los scripts SQL en orden.
- [ ] Guardar y recuperar un perfil desde dbo.PerfilesNEXUS.
- [ ] Probar una desconexión de SQL durante el guardado y confirmar que el archivo local sigue disponible.
- [ ] Probar dos sesiones del mismo jugador y definir una política de conflictos antes de habilitar sincronización simultánea.

## 3. Compatibilidad y rendimiento

- [ ] Compilar en Release con .NET 10 en Windows.
- [ ] Ejecutar en Windows 10 y Windows 11 en equipos sin Visual Studio.
- [ ] Probar resoluciones 1280x720, 1366x768, 1920x1080 y escalado de pantalla.
- [ ] Jugar una sesión de al menos 60 minutos y revisar memoria, CPU, temporizadores y recursos GDI.
- [ ] Probar teclado, mouse y controles de pausa.
- [ ] Probar ausencia de conexión a SQL y permisos limitados en la carpeta de usuario.
- [ ] Confirmar que los errores muestran mensajes útiles y no cierran el juego inesperadamente.

## 4. Publicación y venta

- [ ] Definir el nombre comercial, clasificación por edades y territorios de distribución.
- [ ] Revisar derechos de autor de código, fuentes, sonidos, música, imágenes, iconos y herramientas.
- [ ] Sustituir recursos provisionales por recursos originales o con licencia comercial documentada.
- [ ] Preparar instalador firmado, desinstalador y carpeta de datos de usuario.
- [ ] Preparar política de privacidad si se recopilan datos o se usa sincronización en línea.
- [ ] Crear página de producto, capturas reales, tráiler y manual de usuario.
- [ ] Definir canal de soporte, política de reembolsos y proceso de actualización.
- [ ] Ejecutar una prueba de instalación limpia y una prueba de actualización antes de publicar.

## 5. Estado de esta entrega

Esta rama incorpora un centro de operaciones con campaña, tienda de suministros, inventario y logros; conexión del progreso a las victorias de misión; guardado local de perfil; y persistencia SQL opcional mediante una tabla separada.

**No es todavía una versión lista para vender.** La compilación y las pruebas reales en Windows deben completarse antes de aceptar la integración en `main`. También faltan el instalador, la revisión de licencias y las pruebas en equipos limpios.
