# ENGINEERING REVIEW — NEXUS
**Jornada 01 — Engineering Review**  
**Fecha de referencia:** 30/11/2026  
**Proyecto:** NEXUS — videojuego 2D de exploración y combate  
**Tecnología:** C#, .NET 10 para Windows, Windows Forms, SQL Server y guardado local JSON.

> **Alcance de esta revisión:** documento elaborado a partir del código y scripts disponibles en la rama `feature/nexus-commercial-upgrade`. La existencia de métodos o scripts no demuestra por sí sola que todas las operaciones hayan sido probadas en ejecución. Los puntos que necesitan una prueba local se identifican como pendientes.

---

## MISIÓN 01 — Technical Assessment

Se seleccionan cinco fragmentos o áreas reales del proyecto. Los fragmentos se presentan de forma breve; la ubicación indicada permite consultar el código completo.

### 1. Lógica de programación: progresión de experiencia

**Ubicación:** `Gameplay/GameSystems.cs` — método `ProgressionService.AddExperience`.

```csharp
profile.Experience += amount;
int levelsGained = 0;
while (profile.Experience >= ExperienceRequiredForNextLevel(profile.PlayerLevel))
{
    profile.Experience -= ExperienceRequiredForNextLevel(profile.PlayerLevel);
    profile.PlayerLevel++;
    levelsGained++;
}
return levelsGained;
```

**Qué hace:** suma experiencia al perfil y utiliza un ciclo `while` para subir uno o más niveles cuando se alcanza el requisito correspondiente.

**Importancia:** permite que la progresión del operativo se calcule de forma automática al completar misiones y recibir recompensas.

### 2. Arreglos y colecciones: catálogo e inventario

**Ubicación:** `Gameplay/GameSystems.cs` — `GameCatalog`, y `Form1.cs` — listas de estado del juego.

```csharp
public static IReadOnlyList<MissionDefinition> Missions { get; } = new[]
{
    new MissionDefinition("M01", 1, "Señal perdida", /* ... */),
    new MissionDefinition("M02", 1, "Energía de emergencia", /* ... */)
};
```

En el formulario también se utilizan colecciones como:

```csharp
private List<JugadorActivo> escuadron = new List<JugadorActivo>();
private List<Enemigo> enemigosActivos = new List<Enemigo>();
private List<Proyectil2D> proyectiles = new List<Proyectil2D>();
```

**Qué hace:** mantiene catálogos de misiones y listas de elementos que cambian durante la partida, como jugadores, enemigos y proyectiles.

**Importancia:** permite administrar varios elementos del videojuego sin crear una variable independiente para cada uno.

### 3. Programación orientada a objetos

**Ubicación:** `Program.cs` — clases `Personaje`, `Cadete`, `Enemigo` y `Robot`.

```csharp
public abstract class Personaje
{
    public string Nombre { get; set; }
    public int Salud { get; set; }

    public Personaje(string nombre, int salud)
    {
        Nombre = nombre;
        Salud = salud;
    }

    public abstract void Reaccionar();
}

public class Cadete : Personaje
{
    public Cadete(string nombre, string rol, int salud, int energia)
        : base(nombre, salud) { }

    public override void Reaccionar() { }
}
```

**Qué hace:** define una clase base para personajes y una clase derivada para el cadete. Los tipos especializados pueden implementar su propia reacción.

**Importancia:** organiza los datos y comportamientos del juego, facilita reutilizar código y permite tratar distintos personajes mediante una estructura común.

### 4. Formularios y eventos en Windows Forms

**Ubicación:** `Form1.cs` — constructor `Form1()`, método `ConfigurarVentana` y creación de botones de la arena.

```csharp
this.KeyDown += Form1_KeyDown;
this.KeyUp += Form1_KeyUp;
this.FormClosing += (s, e) => GuardarPerfilCampania(false);

btnAtacar.Click += BtnAtacar_Click;
btnHabilidad.Click += BtnHabilidad_Click;
btnCurar.Click += BtnCurar_Click;
```

**Qué hace:** conecta eventos del formulario y de los botones con métodos que responden al teclado, a las acciones de juego y al cierre de la ventana.

**Importancia:** permite que el jugador controle el videojuego desde la interfaz gráfica y que el perfil se guarde al cerrar la aplicación.

### 5. Integración de C# con SQL Server

**Ubicación:** `Data/ProfileRepository.cs` — métodos `Save` y `Load`; conexión en `Data/NexusDbConnectionFactory.cs`.

```csharp
using SqlConnection connection = NexusDbConnectionFactory.Create();
connection.Open();

using SqlCommand command = new("""
    UPDATE dbo.PerfilesNEXUS
    SET DatosPerfil = @DatosPerfil,
        FechaActualizacion = SYSUTCDATETIME()
    WHERE IdJugador = @IdJugador;

    IF @@ROWCOUNT = 0
        INSERT INTO dbo.PerfilesNEXUS (IdJugador, DatosPerfil)
        VALUES (@IdJugador, @DatosPerfil);
    """, connection, transaction);
```

**Qué hace:** abre una conexión a SQL Server y guarda el perfil del jugador. Si todavía no existe un registro para ese jugador, lo inserta. Los valores se envían mediante parámetros.

**Importancia:** permite conservar la progresión del jugador en una base de datos. La aplicación también dispone de guardado local JSON para poder iniciar sin conexión a SQL Server.

**Configuración:** la cadena de conexión se lee desde la variable de entorno `NEXUS_SQL_CONNECTION`; no debe escribirse una contraseña ni una cadena privada dentro del repositorio.

### Resultado de la Misión 01

Los cinco conocimientos están representados en el código revisado. La compilación automatizada del repositorio no sustituye la prueba de ejecución local. Queda pendiente probar el recorrido completo desde el registro del jugador hasta guardar, cerrar, volver a abrir y continuar la partida.

---

## MISIÓN 02 — Database Assessment

### Motor y estructura identificada

El proyecto utiliza SQL Server y la base de datos `NEXUS_DB`. Los scripts del repositorio definen estas tablas:

- `Jugadores`
- `Sectores`
- `Partidas`
- `CatalogoObjetos`
- `InventarioPartida`
- `Misiones`
- `ProgresoMision`
- `PerfilesNEXUS` (agregada por `database/03_perfiles_nexus.sql`)

Los scripts principales son `database/NEXUS_DB.sql`, `database/02_ampliacion_partidas.sql` y `database/03_perfiles_nexus.sql`. Deben ejecutarse en ese orden.

### Matriz CRUD según el código disponible

| Tabla | Create | Read | Update | Delete | Observación |
|---|---|---|---|---|---|
| Jugadores | Sí | Sí | Pendiente | N/A | `JugadorRepository.ObtenerOCrear` busca por nombre e inserta si no existe. |
| Partidas | Sí | Sí | Sí | N/A | `PartidaRepository.Guardar` inserta o actualiza; `Obtener` consulta la instantánea. |
| Sectores | Sí | Sí | N/A | N/A | Se crean o recuperan al guardar una instantánea. |
| CatalogoObjetos | Sí | Sí | N/A | N/A | Se crean o recuperan objetos para asociarlos al inventario. |
| InventarioPartida | Sí | Sí | Parcial | Sí | Al guardar una instantánea se elimina el detalle anterior y se insertan los elementos actuales. |
| Misiones | Sí | Sí | N/A | N/A | Se crean o recuperan para relacionarlas con el progreso. |
| ProgresoMision | Sí | Sí | Parcial | Sí | Se reemplaza el detalle del progreso de misión al guardar una instantánea. |
| PerfilesNEXUS | Sí | Sí | Sí | N/A | `ProfileRepository.Save` hace actualización o inserción; `Load` consulta el perfil. |

**Aclaración:** “N/A” significa que la operación no forma parte del flujo previsto actualmente. “Pendiente” significa que no se encontró una operación implementada en el código revisado. Esta matriz describe el código, no una prueba exitosa de cada operación contra el servidor local.

### Guardar y continuar una partida

- El perfil se guarda localmente mediante `GameSaveService.Save` en un archivo JSON dentro de la carpeta de datos de usuario.
- Al guardar, `Form1.cs` intenta sincronizar el perfil con SQL Server cuando existe un identificador de jugador y la conexión está configurada.
- Al cargar el perfil, el formulario lee primero el archivo local y después intenta consultar SQL Server. Si el perfil remoto es más reciente, lo utiliza.
- `PartidaRepository` contiene operaciones para guardar y recuperar una instantánea de partida, incluidos inventario y progreso de misiones. Sin embargo, la documentación del repositorio indica que su conexión completa con el estado del formulario todavía requiere una prueba de extremo a extremo.

### Mejoras pendientes de base de datos

1. Ejecutar los tres scripts en una instalación limpia y comprobar que todas las tablas y relaciones se crean correctamente.
2. Probar guardar y continuar el mismo perfil después de cerrar y abrir la aplicación.
3. Probar la recuperación cuando SQL Server no está disponible y comprobar que el archivo local conserva el progreso.
4. Integrar y validar de extremo a extremo las instantáneas de `PartidaRepository` con la partida que se está jugando.
5. Definir una política de eliminación y mantenimiento de registros, si el producto la necesita.
6. Registrar errores de sincronización de forma más clara y comprobar conflictos cuando existen versiones local y remota.
7. Confirmar mediante SSMS la versión exacta de SQL Server instalada y la estructura real de `NEXUS_DB`.

---

## MISIÓN 03 — Infrastructure Request

### Solicitud preliminar para NEXUS

**Componentes que necesitan instalarse**

- En cada equipo del jugador: aplicación de escritorio NEXUS para Windows.
- En el servidor: SQL Server y la base de datos `NEXUS_DB`, si se desea centralizar la persistencia.
- La aplicación utiliza .NET 10 para Windows Forms y el proveedor `Microsoft.Data.SqlClient`.

**Sistema operativo y software**

- Servidor propuesto: Windows Server 2022 o una versión compatible aprobada por el docente.
- Motor: Microsoft SQL Server. La edición y versión exactas quedan pendientes de confirmar en el equipo donde se encuentra instalado.
- Cliente: Windows 10/11 compatible con la versión de .NET requerida y con el runtime correspondiente.

**Recursos iniciales solicitados para laboratorio**

| Recurso | Solicitud preliminar |
|---|---:|
| vCPU | 2 |
| RAM | 4 GB |
| Almacenamiento | 40 GB |

**Conexión de usuarios**

La aplicación Windows Forms se ejecuta en el equipo del jugador y se conecta al servidor SQL mediante una cadena de conexión configurada en la variable de entorno `NEXUS_SQL_CONNECTION`. Para una prueba individual se puede trabajar con una sola cuenta de jugador. El acceso al servidor debe limitarse a los equipos autorizados y a la red del laboratorio.

**Justificación**

La carga prevista para una prueba académica individual es reducida: se almacenan perfiles, partidas, inventarios y progreso. La propuesta de 2 vCPU, 4 GB de RAM y 40 GB es un punto inicial para laboratorio, no una medición de consumo ni una especificación definitiva para producción. Debe ajustarse después de medir el uso real y confirmar los requisitos de la versión de SQL Server.

**Pendientes antes de implementar**

- Confirmar versión y edición exactas de SQL Server.
- Validar conectividad de red, firewall, permisos y copias de seguridad.
- Configurar la cadena de conexión como variable de entorno en el cliente.
- Ejecutar pruebas de carga, recuperación y persistencia.
- Recordar que NEXUS es una aplicación de escritorio: el servidor aloja la base de datos, no la interfaz gráfica.

### Estado de la solicitud

**Solicitud preliminar para revisión del docente.** No representa una autorización de despliegue ni confirma que el producto esté listo para producción.

---

## Conclusión técnica

NEXUS cuenta con una base de videojuego Windows Forms, lógica de campaña, colecciones, clases orientadas a objetos y componentes de persistencia local y SQL Server. El siguiente paso técnico es ejecutar pruebas reales en Windows y SSMS, especialmente el flujo completo de guardar y continuar. La infraestructura propuesta es únicamente para una primera prueba de laboratorio.


## PLAN DE MEJORA TÉCNICA — NEXUS

Las siguientes acciones amplían la revisión y convierten los hallazgos en un plan de trabajo. Son propuestas: no se consideran terminadas hasta que exista código, pruebas y evidencia de ejecución.

### 1. Arquitectura y organización del código

- **Separar interfaz y reglas:** mantener Form1 enfocado en mostrar información y recibir acciones. Las reglas de combate, movimiento, misiones y recompensas deben estar en clases de lógica o servicios.
- **Separar persistencia:** el acceso a JSON y SQL Server debe quedar en repositorios. El formulario no debería ejecutar consultas ni escribir archivos directamente.
- **Definir un estado único de campaña:** jugador, salud, energía, sector, enemigos, inventario y progreso de misiones deben formar un estado coherente que pueda guardarse y recuperarse.
- **Evitar reglas duplicadas:** daño, curación, consumo de energía y recompensas deben calcularse en un solo lugar para que botones y enemigos utilicen las mismas reglas.
- **Documentar dependencias:** explicar qué servicios necesita cada pantalla y qué datos recibe cada operación.

### 2. Mejoras de jugabilidad

| Área | Mejora propuesta | Resultado esperado |
|---|---|---|
| Movimiento | Centralizar velocidad, límites del mapa y colisiones | Movimiento consistente |
| Combate | Separar daño, defensa, alcance y enfriamiento | Reglas fáciles de ajustar |
| Enemigos | Estados de patrulla, persecución, ataque y daño recibido | Comportamiento ampliable |
| Misiones | Estados bloqueada, disponible, activa y completada | Evitar recompensas repetidas |
| Inventario | Validar capacidad, cantidad y uso de objetos | Evitar cantidades inválidas |
| Dificultad | Configurar valores por nivel | Ajustar el reto sin duplicar código |
| Jefes | Definir fases, condiciones de victoria y recompensas | Encuentros finales más claros |
| Interfaz | Mostrar salud, energía, objetivo y avisos | El jugador entiende su situación |

Cada mecánica debe tener reglas escritas antes de programarse. Por ejemplo, una habilidad no se ejecuta si no hay energía suficiente y una misión completada no vuelve a entregar su recompensa.

### 3. Guardado y continuación

Se recomienda que el guardado siga un proceso definido: capturar el estado de campaña, validar los datos, guardar una copia local, intentar sincronizar con SQL Server y comunicar si el resultado quedó local o sincronizado.

Mejoras concretas:
1. Añadir una versión al formato JSON para reconocer guardados antiguos.
2. Escribir primero en un archivo temporal y reemplazar el anterior solo cuando la escritura termine bien.
3. Conservar una copia de respaldo del último guardado válido.
4. Registrar fecha de guardado y versión del juego.
5. Definir cómo resolver diferencias entre el archivo local y SQL Server; no elegir datos solo por su fecha sin comprobar que pertenecen a la misma campaña.
6. Usar transacciones para que una instantánea no quede guardada a medias.
7. Mostrar un mensaje claro cuando falle la sincronización, sin borrar el guardado local.

### 4. Seguridad y protección de datos

- No incluir cadenas de conexión, contraseñas ni claves en el repositorio.
- Usar una cuenta SQL con permisos mínimos.
- Validar los datos de archivos y formularios antes de guardarlos.
- Utilizar consultas parametrizadas y transacciones.
- No almacenar información personal que no sea necesaria.
- Evitar registrar credenciales o datos sensibles en archivos de diagnóstico.

### 5. Pruebas y criterios de aceptación

| Prueba | Procedimiento | Criterio para aprobar |
|---|---|---|
| Inicio | Abrir sin perfil previo | Permite crear un perfil |
| Guardado local | Avanzar y guardar | Se crea un archivo válido |
| Continuación | Cerrar y volver a abrir | Recupera sector, inventario y progreso |
| SQL disponible | Guardar con conexión activa | El perfil se consulta en SQL Server |
| SQL no disponible | Guardar sin conexión | Conserva el archivo local y avisa que falta sincronizar |
| Archivo inválido | Cargar un JSON incompleto | Informa el problema y conserva el último guardado válido |
| Misión | Completar y revisar de nuevo | No entrega recompensas duplicadas |
| Inventario | Usar objeto disponible y no disponible | Solo consume objetos válidos |
| Combate | Atacar con recursos suficientes e insuficientes | Aplica las reglas y evita valores inválidos |
| Cierre | Cerrar la ventana | Ejecuta el guardado sin bloquear la interfaz |

Las pruebas se marcarán como aprobadas únicamente después de ejecutarlas. Se recomienda adjuntar capturas del juego, consulta de registros en SSMS, archivo local de guardado, resultado de compilación y un video corto de guardar, cerrar y continuar.

### 6. Riesgos y prevención

| Riesgo | Efecto | Medida preventiva |
|---|---|---|
| JSON dañado | Pérdida del avance | Validación y copia de respaldo |
| SQL no disponible | No se sincroniza | Mantener guardado local y reintentar |
| Conflicto local/remoto | Se carga un progreso incorrecto | Definir reglas de sincronización |
| Formulario con demasiada lógica | Difícil mantenimiento | Mover reglas a servicios |
| Cambios en tablas | Errores al guardar | Versionar scripts y probar migraciones |
| Consultas durante el ciclo de juego | Interfaz lenta | No consultar SQL desde el ciclo de dibujo o movimiento |

### 7. Hoja de ruta

**Etapa 1 — Estabilidad:** compilar en un entorno limpio, revisar errores y validar controles.

**Etapa 2 — Guardado:** completar guardar y continuar en local, con respaldo y manejo de archivos inválidos.

**Etapa 3 — Base de datos:** probar scripts en una base limpia y validar guardado y recuperación con SQL Server.

**Etapa 4 — Jugabilidad:** completar y probar combate, misiones, inventario, enemigos y jefes.

**Etapa 5 — Calidad:** ejecutar pruebas de regresión, revisar rendimiento y documentar instalación.

**Etapa 6 — Distribución:** generar instalador, definir requisitos, actualizaciones y soporte. Esta etapa requiere que las anteriores estén aprobadas.

### 8. Indicadores de avance

- Porcentaje de pruebas funcionales aprobadas.
- Cantidad de errores críticos pendientes.
- Porcentaje de guardados recuperados correctamente.
- Tiempo de inicio y respuesta de la interfaz.
- Número de errores de sincronización.
- Funciones documentadas que cuentan con evidencia real.

**Decisión técnica:** NEXUS tiene componentes que permiten continuar el desarrollo, pero no debe presentarse como producto comercial terminado mientras no se complete y pruebe el flujo de guardado, sincronización, jugabilidad, instalación y recuperación.
