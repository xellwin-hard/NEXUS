# NEXUS — Base de sistemas del juego

Esta rama añade una primera capa de sistemas reutilizables para convertir NEXUS en un juego con campaña y progresión persistente. Se mantiene el proyecto actual de Windows Forms y se evita reemplazar el formulario principal hasta integrar y probar cada sistema.

## Incluido en esta entrega

- Perfil de jugador con nivel, experiencia, créditos, clase, sector, salud, energía y equipamiento.
- Inventario con cantidades y operaciones para agregar y retirar objetos.
- Catálogo inicial de siete misiones distribuidas en tres capítulos.
- Catálogo de tienda para consumibles, mejoras y armas.
- Sistema de experiencia con subida de nivel.
- Recompensas por completar misiones.
- Logros evaluados a partir de estadísticas.
- Estadísticas de juego.
- Preferencias de audio, pantalla, dificultad, idioma y controles.
- Guardado local JSON versionado en la carpeta de datos del usuario. Se escribe primero un archivo temporal para reducir el riesgo de corromper la partida.

## Archivos

- `Gameplay/GameSystems.cs`: modelos y servicios independientes de la interfaz.
- `docs/PLAN_VERSION_COMERCIAL.md`: alcance, fases, criterios de aceptación y tareas pendientes.

## Ejemplo de uso desde C#

```csharp
using NexusForms.Gameplay;

var perfil = new GameProfile { PlayerName = "Jugador" };
var guardado = new GameSaveService();
ProgressionService.AddExperience(perfil, 120);
InventoryService.Add(perfil, "MED-01", "Botiquín", "Consumible", 2);
ProgressionService.CompleteMission(perfil, "M01");
var logros = ProgressionService.EvaluateAchievements(perfil);
SaveResult resultado = guardado.Save(perfil);
var (partida, carga) = guardado.Load();
```

El ejemplo muestra la API de la capa. Todavía se debe conectar a los eventos reales de la interfaz y al flujo de combate antes de considerarla una función terminada dentro del juego.

## Integración con el formulario actual

1. Crear un `GameProfile` al registrar o cargar al jugador.
2. Cargarlo al entrar al hangar.
3. Mostrar créditos, nivel, experiencia, inventario y misión disponible en los paneles correspondientes.
4. Al recoger un objeto, llamar a `InventoryService.Add`.
5. Al comprar en la tienda, llamar a `ShopService.Purchase` y actualizar la interfaz.
6. Al finalizar una misión, actualizar estadísticas, llamar a `ProgressionService.CompleteMission` y evaluar logros.
7. Guardar al salir del hangar, al completar una misión y desde el menú de pausa.
8. Mantener SQL Server como persistencia de datos del proyecto y usar el guardado local como respaldo/offline. Definir una estrategia de sincronización y conflictos antes de sincronizar ambos.

## Importante

Esta entrega es una base de sistemas, no una versión comercial terminada. Los catálogos y servicios no sustituyen las pruebas de juego, el balance, la conexión con SQL Server, la interfaz final, los recursos audiovisuales con licencias comerciales ni un instalador probado.