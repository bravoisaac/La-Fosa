# Lancha: bodega, preparación y recuperación · 4.2b / 4.3 / 4.4

Implementadas el 13 de noviembre de 2026. La base también dispone de almacén/preparación (`BASE_Y_SUMINISTROS.md`). Etapa 4 técnica completa; siguiente paso 5a, ampliación de fabricación. Consultar primero `PLAN_MEJORAS.md`.

## Funcionamiento y decisiones

- Comprar la lancha en el astillero, subir con E y abrir **B**. Cerrar con **B o Esc**. No exige estar amarrada; abrir pausa conducción, aire y producción como los demás menús.
- Bodega de **24 espacios**, con el límite de pila propio de cada objeto. Panel con mochila/bodega y desplazamiento independiente, ocupación visible y botones de una unidad o pila completa.
- Solo admite peces y los minerales del catálogo. Conchas/objetos antiguos permanecen en mochila. La moto no tiene bodega; no se permite acceso remoto desde playa o base.
- Una transferencia completa ambos inventarios antes de notificar cambios. Si no cabe toda la cantidad solicitada, no mueve nada. Aun sin espacios vacíos se pueden completar pilas existentes.
- Vender y fabricar siguen usando la mochila: retirar primero. No cambiar precios ni costes. Rescatar al buzo conserva la carga y deja la lancha en su posición.
- La bodega es un inventario independiente asociado a la única lancha comprable, creado en GameSession. No añade una segunda embarcación ni modifica la geometría.

## Mapa mínimo para retomar

### Preparación desde el puesto · 4.3

**B**, sentado en la lancha, abre **LANCHA · BODEGA Y PREPARACIÓN**. El botón **REPONER AIRE Y SALUD** completa reservas gratuitamente, sin cambiar equipo, dinero, posición, amarre ni inventarios. Se desactiva con reservas completas. Funciona navegando o amarrado: el panel pausa antes de permitir la acción. Caja/bombona decorativas y rótulo junto al puesto identifican el servicio; no añaden obstáculos a la conducción o salida.

Requiere lancha comprada/activa, pasajero correcto, posición dentro de 0,5 m del asiento y fuera del agua. No funciona desde moto, playa, panel cerrado, pausa por pérdida de foco o después de rescate. Base y lancha comparten lógica, pero cada acción comprueba su acceso. **B/Esc** cierra y **E** desembarca después. No hay combustible ni consumibles; la bombona comprada es permanente.

Archivos de 4.3: `Scripts/Core/GameSession.Preparation.cs` centraliza reservas y validación de base/lancha (extraídas de `GameSession.Base`); `DiveHUD.Cargo` comparte botón/estado y listas de 310 px de alto; `DiveHUD`/`SurfaceVehicle` muestran el acceso; `WorldBuilder.Shop` añade el puesto visual. `Editor/BoatPreparationChecks` comprueba la acción y `BoatPreview` exporta el modelo sin jugar.

Evidencia 4.3: **28 comprobaciones nuevas** más todas las suites anteriores; `unity-boat-preparation-final.log`, salida 0, `LA_FOSA_BOAT_PREPARATION_TESTS_OK`, `LA_FOSA_BUILD_OK` y `LA_FOSA_BOAT_PREVIEW_OK`. Cubren reservas parciales/llenas, conservación de progreso, propiedad/asiento/agua/moto, pausa, cierre/rescate, amarre, Continuar y aislamiento/restauración Develop. Windows actualizado y `Docs/Lancha/preparacion.png` inspeccionada. No se abrió juego ni Play Mode.

Repetir entrega: Unity `6000.3.26f1`, `-batchmode -quit -projectPath "<raíz>" -executeMethod LaFosa.Editor.BoatPreview.BuildAndExport -logFile "<log>"`, con licencia local. No usa `-nographics` porque renderiza la vista. No cambia formato ni campos de guardado; Continuar completa reservas en playa y exige volver a embarcar para usar el puesto.

| Archivo | Responsabilidad |
|---|---|
| `Scripts/Inventory/Inventory.cs` | `CanReceive` / `TryTransferTo`: capacidad y transferencia atómica reutilizable |
| `Scripts/Core/GameSession.Cargo.cs` | Capacidad, inventario, propiedad/pasajero, panel y reglas de transferencia |
| `Scripts/UI/DiveHUD.Cargo.cs` | Dos listas con scroll y acciones de una unidad/pila |
| `Scripts/Core/GameSession.cs` | Inicialización, tecla B, pausa, exclusión de Tab, Escape |
| `Scripts/Core/SaveStore.cs` | Campo opcional `SaveData.boatCargo` |
| `Scripts/Core/GameSession.Persistence.cs` | Captura/restauración y suscripción de cambios; Nueva partida vacía |
| `Scripts/Core/GameSession.SaveValidation.cs` | IDs, tipo permitido, cantidades, 24 espacios y propiedad |
| `Scripts/Core/GameSession.Developer.cs` | Cierre de panel al cambiar modo; snapshot existente restaura también bodega |
| `Editor/CargoChecks.cs` | 39 comprobaciones, llamada desde `DeveloperModeChecks` |

Rutas relativas a `Assets/LaFosa/`. El catálogo y la capacidad de la mochila no cambiaron. La base futura puede reutilizar la transferencia; necesita su propio acceso, inventario y persistencia.

## Persistencia y evidencia

Formato v2 conservado: `boatCargo` contiene `{id,count}`; ausente/null significa bodega vacía (v1/v2 anteriores). Cargar siempre sustituye toda la bodega. Rechaza carga no vacía sin propiedad, objetos no admitidos, cantidades fuera de pila y más de 24 espacios. Nueva partida y escenarios iniciales Develop reinician carga; terminar Develop restaura la copia anterior. Cada transferencia marca guardado al final del frame, con ambos inventarios ya actualizados.

`unity-cargo-build.log`: 39 comprobaciones de acceso, transferencias, capacidad parcial/llena, notificaciones coherentes, datos inválidos, guardado/menú/Continuar, compatibilidad v1/v2, rescate, venta, Nueva partida y aislamiento de principal/respaldo Develop. Pasan también suites existentes y compilación Windows, salida 0. Archivos de prueba temporales; no se abrió el juego ni Play Mode.

Compilar/verificar: Unity `6000.3.26f1`, `-batchmode -nographics -quit -projectPath "<raíz del proyecto>" -executeMethod LaFosa.Editor.ProjectSetup.BuildWindows -logFile "<ruta del log>"`. Requiere acceso a la licencia local. Entrega: `Builds/Windows/La Fosa.exe`.

## Prueba humana pendiente

### Recuperación desde el astillero · 4.4

- Visitar **Astillero Bruma**, abrir el mostrador con E y pulsar **RECUPERAR LANCHA** en la columna izquierda, tanto en Embarcaciones como en Obras. Servicio **gratuito provisional**, sin materiales ni cambios de precio de compra.
- Exige propiedad, ausencia de pasajero y llegada despejada. Devuelve **el mismo objeto** al punto inicial `(4.8, nivel del agua, 17)`, orientación 0°, suelta el amarre de la fosa y conserva toda la bodega. No mueve al buzo, la moto ni el almacén de base; tampoco repone reservas.
- Si ya está en el muelle, el botón queda deshabilitado. Barcos, buzo u otros obstáculos en llegada bloquean la operación sin cambiar posición, amarre, cargas ni archivo. No simula la ruta de remolque: es un servicio de retorno instantáneo con destino validado.
- Puede recuperar una lancha propia inactiva, pero nunca conceder otra ni recuperar una que no se compró. Nueva partida elimina propiedad/carga como antes.
- Guarda al terminar. **Si falla escribir**, la lancha permanece recuperada en memoria con su carga; aparece el aviso de fallo y la instrucción de reintentar guardar desde pausa. No afirmar persistencia hasta confirmar guardado. El archivo previo se conserva en el caso comprobado de rechazo de escritura.
- Develop aplica el servicio solo a la sesión temporal; terminar pruebas restaura posición, amarre, propiedad y cargas anteriores.

Archivos 4.4: `GameSession.BoatRecovery.cs` controla servicio/requisitos/mensaje; `SurfaceVehicle.BoatDockPosition`, `DockRecoveryRequirement` y `RecoverToDock` comparten ubicación con `WorldBuilder.Shop` y reutilizan navegación/colisión; `DiveHUD.Shop` presenta el servicio; `GameSession.OpenShop` reinicia su mensaje. Sin campos nuevos de guardado ni cambios a inventarios. `BoatRecoveryChecks` se ejecuta desde `DeveloperModeChecks`.

Evidencia: `unity-boat-recovery-final.log`, salida 0, **31 comprobaciones nuevas**, todas las suites anteriores y Windows actualizado. Incluye mostrador/muelle/obras reales, navegación y desembarco tras retorno, obstáculos/moto/buzo, rechazo de pasajero, propiedad, repetición, guardado/Continuar, error de escritura y reintento, Nueva partida y aislamiento Develop. Sin Play Mode ni jugador. Para repetir: `ProjectSetup.BuildWindows` en Unity batchmode; detalles de comando en la sección de persistencia anterior.

### Recorrido pendiente

1. Comprar lancha, subir y pulsar B; comprobar lectura de nombres/cantidades y scroll hasta el espacio 24 en la resolución habitual.
2. Guardar/retirar pesca y minerales por unidad y pila. Probar mochila/bodega llenas y pila con un único hueco: no debe moverse una fracción si se pidió una pila que no cabe.
3. Cerrar con B y Esc, navegar, amarrar, desembarcar y volver. Tab no debe superponer otro panel mientras está abierta la bodega.
4. Guardar/menú/Continuar y cerrar/abrir el juego: misma carga, lancha y amarre. Continuar aparece en playa; volver a la lancha para acceder.
5. En Develop, mover recursos, reiniciar escenario y terminar pruebas: recuperar la bodega original. Rescatar al buzo debe conservar carga sin permitir transferir remotamente.
6. Llegar con reservas reducidas, subir, abrir B y reponer aire/salud; comprobar estado del botón, mismo equipo/carga/amarre y vuelta a navegación con B/Esc. Repetir amarrado; revisar rótulo desde el puesto y legibilidad/scroll del panel ampliado.
7. Abandonar la lancha con peces/minerales, regresar al astillero y recuperarla. Volver al muelle, embarcar y confirmar carga; repetir con amarre en fosa y con llegada ocupada por la moto. Guardar/cerrar/Continuar y comprobar ubicación/desamarre/carga. Revisar botón y motivo de bloqueo en ambas pestañas del astillero.

La validación de editor no acredita legibilidad, control con teclado/ratón ni balance humano. Recuperación (4.4), base (8b) y preparación de lancha (4.3) implementadas; evaluación humana de servicios/capacidades pendiente.
