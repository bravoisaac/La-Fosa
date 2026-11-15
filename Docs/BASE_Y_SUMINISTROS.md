# Base: almacén y preparación · 8b

Terminada el 13 de noviembre de 2026. Preparación en lancha (4.3) y recuperación en astillero (4.4) también implementadas. Retomar el siguiente paso desde `PLAN_MEJORAS.md`.

## Uso y decisiones

- La **cuarta obra** activa una estación bajo el refugio de la base. Desde la cubierta, apuntar al armario y pulsar **E**; cerrar con **B o Esc**.
- **36 espacios** para pesca/minerales, separados de la mochila y de los 24 espacios de la lancha. Capacidad inicial provisional. Transferir una unidad o pila completa; si no cabe, no se mueve una parte. Conchas y objetos antiguos solo en mochila.
- El panel pausa la simulación y muestra aire, salud, límite de equipo y carga. **REPONER AIRE Y SALUD** completa las reservas actuales gratuitamente; al estar llenas se desactiva. No mejora el traje ni la bombona, no cambia posición y no consume ni crea recursos.
- Este es el alcance actual de «preparación de suministros»: ordenar recursos y completar reservas antes de bajar. La superficie ya recupera aire/salud; no hay comida, combustible ni bombonas consumibles. La bombona comprada sigue siendo permanente.
- El acceso exige base construida, estación activa, jugador de la sesión, fuera de un vehículo y del agua, a 4,5 m como máximo y sin obstáculos. También se comprueba en cada acción. Rescates, viajes y cierre de panel no permiten transferencias remotas.
- Comercio y fabricación continúan usando la mochila. Retirar del almacén antes de viajar a la ciudad; la base y la lancha no comparten carga automáticamente.

## Mapa mínimo para continuar

Rutas relativas a `Assets/LaFosa/`:

| Archivo | Función |
|---|---|
| `Scripts/Core/GameSession.Base.cs` | Almacén, estación activa, acceso y limpieza del panel |
| `Scripts/Core/GameSession.Preparation.cs` | Preparación compartida de aire/salud para base y lancha; valida cada acceso |
| `Scripts/Core/GameSession.Cargo.cs` | Panel compartido; `ActiveCargo` elige base o lancha y conserva transferencias atómicas |
| `Scripts/UI/DiveHUD.Cargo.cs` | Listas con scroll, ocupación y botón de preparación en base/lancha |
| `Scripts/World/BaseStation.cs` | Interacción E en el armario |
| `Scripts/World/WorldBuilder.City.cs` | Estación en cuarta obra, bajo refugio y fuera de llegada/descensor |
| `Scripts/Player/DiverController.cs` | `RefillSupplies`, reutilizado por preparación y Develop |
| `Scripts/Core/GameSession.Persistence.cs`, `GameSession.SaveValidation.cs`, `SaveStore.cs` | Campo opcional `baseStorage`, captura/restauración y validación |
| `Editor/BaseSupplyChecks.cs` | 49 comprobaciones con estación y colisiones reales, archivos temporales |
| `Editor/CityPreview.cs` | `ExportBase` / `BuildAndExportBase`: vista estática sin Play Mode |

También se ajustaron `GameSession.cs` y `GameSession.Developer.cs` para limpiar estación/panel al salir, cargar o cambiar modo; `DeveloperModeChecks` invoca las nuevas comprobaciones. `Inventory.TryTransferTo` se reutiliza sin modificarlo.

## Guardado y evidencia

`SaveData.baseStorage` es opcional en v2; ausente/null en partidas v1/v2 anteriores significa almacén vacío. No altera la infraestructura ni equipo existentes. Rechaza carga sin cuarta obra, IDs/tipos/cantidades inválidos y más de 36 espacios. Transferencias marcan guardado al final del frame; Nueva partida y escenarios Develop vacían ambos almacenes. Terminar pruebas restaura los dos por separado. Aire/salud siguen siendo estado de sesión: Continuar los completa en playa como antes.

`unity-base-supplies-final.log`, salida **0**: **49 comprobaciones nuevas**, regresión completa, `LA_FOSA_TESTS_OK`, `LA_FOSA_BUILD_OK` y `LA_FOSA_BASE_PREVIEW_OK`. Pruebas de acceso, colisión, capacidad, coherencia de eventos, reservas, datos inválidos, viajes, menú/Continuar, v1/v2, Nueva partida y aislamiento/restauración Develop. Windows: `Builds/Windows/La Fosa.exe`. Vista inspeccionada: `Docs/Ciudad/base-suministros.png`; el rótulo está por delante del refugio para evitar que el techo lo oculte.

Comando de entrega: Unity `6000.3.26f1`, `-batchmode -quit -projectPath "<raíz>" -executeMethod LaFosa.Editor.CityPreview.BuildAndExportBase -logFile "<log>"`, con acceso a licencia local. Para compilar sin render: `ProjectSetup.BuildWindows` con `-nographics`. No se abrió el jugador ni Play Mode.

## Revisión humana pendiente

1. Construir base, viajar a ella y recorrer rampa/cubierta hasta el armario. Revisar rótulo, interacción E y ausencia de obstáculos en llegada.
2. Depositar/retirar pesca y minerales, recorrer scroll hasta el espacio 36 y comprobar límites con mochila llena. Cerrar/reabrir con E/B/Esc.
3. Llegar con aire o salud reducidos, abrir el panel y reponer; confirmar reservas completas, mismo equipo y recursos. La estación de base no permite acceso remoto desde agua, ciudad ni lancha; esta última tiene su propio puesto desde 4.3.
4. Guardar, volver al menú y continuar; reiniciar el juego y regresar a la base. Conservar por separado carga de base y lancha.
5. Transferir en Develop, reiniciar escenario y terminar pruebas: recuperar ambos almacenes. Medir utilidad/capacidad durante expediciones; no dar por validado el balance con las comprobaciones de editor.
