# Plan de evolución de NEXUS hacia una versión publicable

## Visión

NEXUS será un juego de acción y ciencia ficción para PC con Windows, centrado en una campaña individual. El jugador dirige un operativo, explora sectores de una instalación tecnológica, completa objetivos, consigue recursos, mejora su equipo y descubre el origen de una anomalía.

El proyecto existente de Windows Forms se conserva como prototipo funcional y fuente de reglas. Si el objetivo visual exige escenarios 3D, cámara avanzada o animaciones complejas, se evaluará migrar la presentación a Unity o Godot. La lógica de dominio y los datos deberán mantenerse independientes del motor para facilitar esa transición.

## Sistemas previstos

| Área | Alcance | Criterio de aceptación |
|---|---|---|
| Campaña | Capítulos, misiones principales y objetivos secundarios | El progreso desbloquea misiones en orden y queda guardado |
| Operativos | VANGUARD, SPECTRE y NETRUNNER con habilidades distintas | Cada clase tiene una ventaja comprobable y equilibrada |
| Combate | Armas, munición, recarga, habilidades, enemigos y jefes | Se puede completar una misión sin bloqueos ni estados imposibles |
| Jefes | Encuentros con fases y señales visuales legibles; tres encuentros finales en dificultad Extremo | Cada fase se puede superar y el juego registra la victoria |
| Inventario | Objetos apilables, consumibles y equipamiento | Cantidades y efectos coinciden con lo mostrado en pantalla |
| Tienda | Armas, consumibles y mejoras comprables con créditos | No permite compras sin saldo ni duplicar desbloqueos |
| Progresión | Experiencia, niveles, recompensas y desbloqueos | Los puntos y recompensas se calculan una sola vez |
| Logros | Objetivos basados en estadísticas | Cada logro se concede una sola vez |
| Guardado | Perfil local y persistencia SQL Server | Cargar restaura el mismo progreso tras cerrar y abrir el juego |
| Audio | Música, ambiente y efectos separados por volumen | Los controles de volumen se aplican sin reiniciar |
| Interfaz | Menú, hangar, selección de misión, HUD, pausa, ajustes y resultados | Todas las pantallas tienen navegación completa |
| Accesibilidad | Controles reasignables, lectura clara y ajustes visuales básicos | El jugador puede cambiar controles y volumen |
| Publicación | Instalador, licencias, pruebas y documentación | Instalación limpia y ejecución en una PC sin entorno de desarrollo |

## Fases de trabajo

### Fase 1 — Consolidar el prototipo
- Elegir una sola versión fuente de `Form1.cs` y mantenerla bajo control de versiones.
- Separar modelos, reglas de combate, misiones, persistencia y presentación.
- Corregir errores y validar el bucle de juego, controles, pausa y reinicio.
- Documentar cómo compilar y ejecutar el proyecto desde un clon limpio.

### Fase 2 — Campaña y contenido
- Crear capítulos y misiones con requisitos, objetivos, recompensas y estados.
- Añadir objetivos secundarios y puntos de control.
- Diseñar enemigos con comportamientos diferenciados y jefes con fases.
- Mantener tres jefes en el tramo final de la dificultad Extremo.

### Fase 3 — Progresión y economía
- Conectar experiencia y niveles a las misiones reales.
- Integrar inventario, tienda, créditos y mejoras.
- Añadir logros y estadísticas de sesión y acumuladas.
- Probar límites, precios, duplicados y guardado de recompensas.

### Fase 4 — Persistencia y ajustes
- Definir el modelo definitivo de SQL Server y sus claves.
- Guardar perfil, misión, inventario, equipo, logros y estadísticas.
- Definir si el guardado local es respaldo, caché o modo sin conexión.
- Gestionar fallos de conexión y conflictos de sincronización.
- Añadir opciones de audio, pantalla, dificultad e idioma.

### Fase 5 — Presentación
- Rediseñar menús y HUD con una guía visual consistente.
- Incorporar recursos originales o con licencia comercial comprobada.
- Añadir música, ambiente, efectos, transiciones y animaciones.
- Mejorar legibilidad, rendimiento y compatibilidad de resolución.

### Fase 6 — Preparación para publicación
- Probar en equipos Windows limpios y con distintas resoluciones.
- Añadir instalador y proceso de desinstalación.
- Revisar permisos, almacenamiento, errores y privacidad.
- Crear página de producto, capturas y tráiler con recursos autorizados.
- Preparar soporte, registro de cambios y política de actualización.

## Pruebas obligatorias

- Iniciar una partida nueva, cerrar el juego y continuar la partida.
- Completar una misión y verificar que recompensa y experiencia no se dupliquen.
- Comprar con saldo suficiente e insuficiente.
- Llenar, usar y retirar objetos del inventario.
- Desbloquear un logro y comprobar que no se repite.
- Probar cada clase, arma, mapa y nivel de dificultad.
- Completar cada fase de jefe y los tres jefes de dificultad Extremo.
- Ejecutar sin SQL Server disponible y mostrar un error recuperable, sin perder la partida local.
- Instalar, ejecutar, actualizar y desinstalar en una máquina de prueba.

## Estado real de la implementación

| Componente | Estado |
|---|---|
| Prototipo Windows Forms y combate 2D | Existe en el proyecto; requiere pruebas de regresión |
| Conexión y repositorios SQL Server | Existen archivos en el repositorio; falta validar el flujo completo de punta a punta |
| Catálogo de campaña, inventario, tienda, progresión, logros y ajustes | Base inicial añadida en `Gameplay/GameSystems.cs`; falta conectar a la interfaz y al combate |
| Guardado local JSON | Servicio inicial añadido; falta integrarlo y probar recuperación ante fallos |
| Audio configurable | Pendiente de integración completa |
| Instalador y publicación | Pendiente |

## Decisión tecnológica

Windows Forms puede servir para consolidar y demostrar el prototipo 2D actual. No es la opción adecuada para aspirar a un juego 3D comercial de gran escala. Antes de migrar, se debe cerrar una versión estable del prototipo y mantener la lógica de juego separada de los controles gráficos. La migración a Unity o Godot será una decisión técnica basada en el alcance visual, rendimiento, experiencia del equipo y licencias de los recursos.

## Condición de lanzamiento

NEXUS no debe anunciarse como listo para vender hasta que las funciones marcadas como pendientes estén integradas, se superen las pruebas anteriores, el instalador funcione en equipos limpios y todos los recursos audiovisuales y dependencias tengan licencias compatibles con distribución comercial.