# Validación

## Entrega 5a: ballesta fabricable (14 de noviembre de 2026)

- [x] 39 comprobaciones nuevas (`CrossbowChecks`): receta posterior al arpón, costes atómicos y exactos, taller correcto, sin duplicación ni cambios a trajes/aire, propiedad y selección persistentes, guardados anteriores y estados inválidos, aislamiento/restauración Develop y Nueva partida desde menú.
- [x] Modelo propio y física real de editor: ballesta captura a 50 m, arpón no alcanza; recarga al cambiar, paredes, mochila llena y límite de 60 m; disparo bloqueado en superficie/panel. Mira al mantener/soltar, sin acumular zoom, cambio de herramienta, panel, callback de desactivación y carga restauran campo visual. Ciclos Start/OnDisable invocados explícitamente por las pruebas; no se prueba entrada física de ratón/teclado ni Play Mode.
- [x] Regresión: 31 recuperación, 28 preparación, 49 base, 39 bodega, 78 ciudad, 40 economía, 16 Develop, 18 amarre, 71 fosa, 20 informe y 11 señales, más comprobaciones generales.
- [x] `unity-crossbow-final.log`: salida 0, `LA_FOSA_CROSSBOW_TESTS_OK`, `LA_FOSA_TESTS_OK` y `LA_FOSA_BUILD_OK`; principal Windows actualizado. Archivos temporales aislados. El primer intento restringido no accedió a la licencia; la ejecución local autorizada sí.
- [x] Vistas estáticas `Docs/Equipo/ballesta.png` y `ballesta-mira.png` exportadas e inspeccionadas; se sustituyó la mira sólida por una abierta para despejar el centro. Versión final recompilada y comprobada, mismo log con `LA_FOSA_CROSSBOW_PREVIEW_OK`. No representan una prueba de visibilidad dentro de la fosa.
- [ ] Recorrido humano, scroll de cuarta receta, mira en movimiento, visibilidad real bajo el agua, utilidad y balance: ficha en ECONOMIA_CRAFTING. Vistas estáticas no sustituyen jugar.

## Entrega 4.4: recuperación en astillero (13 de noviembre de 2026)

- [x] 31 comprobaciones nuevas (`BoatRecoveryChecks`): mostrador/muelle/obras reales, llegada libre, amarre soltado, mismo objeto y todas las cargas intactas; posición/vitales de buzo y moto conservados; rechazo de llegada ocupada, pasajero, falta de compra, pausa y repetición; recuperación de lancha propia inactiva; navegación/desembarco tras retorno; guardado/Continuar, error y reintento de escritura, Nueva partida y aislamiento/restauración Develop.
- [x] Regresión: 28 preparación, 49 base, 39 bodega, 78 ciudad, 39 economía, 16 Develop, 18 amarre, 71 fosa, 20 informe y 11 señales, más comprobaciones generales.
- [x] `unity-boat-recovery-final.log`: salida 0, `LA_FOSA_RECOVERY_TESTS_OK`, `LA_FOSA_TESTS_OK` y `LA_FOSA_BUILD_OK`; entrega principal Windows actualizada. Archivos temporales; sin Play Mode ni jugador.
- [ ] Legibilidad del servicio, recorrido de recuperación y reinicio real del ejecutable: BODEGA_LANCHA, punto 7. Gratuidad provisional; balance humano pendiente.

## Entrega 4.3: preparación a bordo (13 de noviembre de 2026)

- [x] 28 comprobaciones nuevas: acceso desde puesto, propiedad/actividad, agua/moto/panel cerrado, reservas parciales/llenas, no cambiar equipo/recursos/posición, pausa/foco, rescate, amarre, Continuar y aislamiento/restauración Develop.
- [x] Regresión completa: 49 base, 39 bodega, 78 ciudad, 39 economía, 16 Develop, 18 amarre, 71 fosa, 20 informe, 11 señales y pruebas generales.
- [x] Windows y vista estática `Docs/Lancha/preparacion.png` verificados; `unity-boat-preparation-final.log`, salida 0 y marcadores `LA_FOSA_BOAT_PREPARATION_TESTS_OK`, `LA_FOSA_BUILD_OK`, `LA_FOSA_BOAT_PREVIEW_OK`.
- [ ] Recorrido humano: B, reponer, cerrar, desembarcar y volver; legibilidad del rótulo/panel y scroll. Sin Play Mode ni jugador. Ficha en BODEGA_LANCHA, punto 6.

## Entrega 8b: almacén y preparación en base (13 de noviembre de 2026)

- [x] 49 comprobaciones nuevas (`BaseSupplyChecks`): cuarta obra, estación física, raycast desde cubierta, eje/llegada libres, distancia/obstáculos/agua/vehículo, panel exclusivo, transferencias atómicas, 36 espacios llenos/parciales, reservas sin cambiar equipo/recursos, campos inválidos, viajes, menú/Continuar, v1/v2, Nueva partida y aislamiento/restauración Develop.
- [x] Regresión: 39 bodega, 78 ciudad, 39 economía, 16 Develop, 18 amarre, 71 fosa, 20 informe, 11 señales y comprobaciones generales. Archivos temporales; sin Play Mode ni jugador.
- [x] Windows actualizado y vista estática `Docs/Ciudad/base-suministros.png` inspeccionada; rótulo ajustado para evitar oclusión del techo. `unity-base-supplies-final.log`, salida 0, `LA_FOSA_BASE_TESTS_OK`, `LA_FOSA_BUILD_OK` y `LA_FOSA_BASE_PREVIEW_OK`.
- [ ] Recorrido humano, panel/scroll/teclas, balance de capacidad y reinicio real del ejecutable. Ficha en `Docs/BASE_Y_SUMINISTROS.md`. Las vistas no validan HUD ni jugabilidad.

## Entrega 4.2b: bodega de lancha (13 de noviembre de 2026)

- [x] 39 comprobaciones nuevas (`CargoChecks`): acceso solo a bordo con propiedad, exclusión de moto/Tab, transferencias unidad/pila, conservación antes de notificar, capacidad llena/parcial, rechazo sin cambios, IDs/cantidades/propiedad de guardado, menú/Continuar, venta solo desde mochila, rescate, Nueva partida, v1/v2 anteriores y aislamiento/restauración Develop.
- [x] Regresión: 78 ciudad, 39 economía, 16 Develop, 18 amarre, 71 fosa, 20 informe, 11 señales y validaciones generales. Componentes reales en editor y archivos temporales; sin Play Mode ni ejecución del jugador.
- [x] Compilación Windows actualizada, `unity-cargo-build.log`, `LA_FOSA_CARGO_TESTS_OK`, `LA_FOSA_TESTS_OK`, `LA_FOSA_BUILD_OK` y salida 0.
- [ ] Revisión visual, interacción de B/Esc/scroll, balance de capacidad y continuidad tras reiniciar el ejecutable. Ficha en `Docs/BODEGA_LANCHA.md`; C6/E5 siguen pendientes.

## Entrega C1–C5: ciudad, obras y base (9 de noviembre de 2026)

- [x] 78 comprobaciones nuevas: comercios separados y mostradores accesibles; ventas por tipo, costes de dinero/materiales, orden y compra única de obras; cubierta de muelle y eje libre de inmersión; dos puestos con producción pausada/capada, recogida atómica y persistencia del tiempo; destinos conocidos/equipo, colisión de llegada, continuidad y aislamiento Develop.
- [x] Regresión: 39 comprobaciones económicas, 16 Develop, 18 amarre, 71 fosa, 20 informe y 11 señales. Archivos de prueba aislados; no se inició una partida.
- [x] Windows generado en `Builds/Windows/La Fosa.exe`. Primera compilación satisfactoria en `unity-city-build.log`; entrega final en `unity-city-final.log`.
- [x] Vistas estáticas de ciudad y obras en `Docs/Ciudad`, generadas por editor y revisadas. No son capturas de una partida ni validación de HUD.
- [ ] Recorrido humano de los cuatro locales, entrada por rampas/pasillos, recogida automática, las cinco obras y descensor; revisar etiquetas/UI, ritmo de recursos e ingresos y continuidad real al cerrar/abrir.

Las instrucciones anteriores que sitúan todas las compras en Don Lucho quedaron sustituidas: `Docs/CIUDAD_Y_MUELLE.md` es la referencia actual.

## Entrega E1–E4: economía, minería y fabricación (9 de noviembre de 2026)

- [x] Mundo sin puzles, santuarios ni cofres de progresión; 35 vetas y tres recetas de equipo. Pico de $45, extracción E y taller FABRICAR.
- [x] **39 comprobaciones económicas**: compra con venta real, pico/requisitos, distancia/obstáculos/mochila, regeneración persistente, costes completos, orden, duplicados, las tres recetas, carga v2 y migración v1 parcial/completa.
- [x] **16 comprobaciones Develop**, **18 de amarre**, **71 de fosa**, **20 de informes**, **11 de señales**, además de inventario/capacidad/equipo. Ejecutadas en editor, sin Play Mode; guardados de prueba aislados.
- [x] Compilación principal Windows terminada: `Builds/Windows/La Fosa.exe`. Log `unity-economy-final-build.log`: `LA_FOSA_ECONOMY_TESTS_OK`, `LA_FOSA_DEVELOPER_TESTS_OK`, `LA_FOSA_BUILD_OK` y demás suites.
- [x] Diagnóstico `SmokeCheck.Start` y modos de reinicio adaptados y compilados para economía.
- [ ] Ejecutar el diagnóstico en jugador: no se lanzó en esta entrega.
- [ ] Recorrido humano, revisión visual del taller/vetas/HUD y balance de ingresos/materiales/aire: ficha en `Docs/PRIMERA_EXPEDICION.md`.

**Historial a continuación:** resultados de versiones anteriores. Las pruebas de puzles, sellos, cofres, marcador y compuertas describen contenido retirado; no constituyen validación del diseño económico actual. Los antiguos recorridos manuales quedan sustituidos por la ficha vigente.

## Entrega 4.1 / 4.2a: lancha y amarre (8 de noviembre de 2026)

- [x] Nombre Lancha de caleta en catálogo, modelo y HUD, manteniendo ID Boat y precio $240. Boya/señal en la superficie a un lado del conducto central; no genera colisión que cierre el descenso.
- [x] **18 comprobaciones nuevas de editor** (`MooringChecks`): necesidad de pasajero, radio de aproximación, obstáculos intermedios y durante giro en el mismo punto, movimiento bloqueado al amarrar, desembarco, guardado/lectura/restauración de estado, reembarco y vuelta a navegar; valor false al faltar el campo en vehículo antiguo y rechazo de amarre inválido, sin propiedad o en moto.
- [x] Guardado temporal aislado de partidas personales. Reutiliza la sesión de pruebas de Develop; 31 comprobaciones de Develop y validaciones anteriores (fosa 71, informe 20, señales 11 y generales) aprobadas.
- [x] Compilación principal `Builds/Windows/La Fosa.exe` y salida 0 en `unity-mooring-final-build.log`; `git diff --check` correcto. La primera pasada detectó durante revisión la necesidad de muestrear también la rotación sin desplazamiento: quedó corregida y cubierta en la pasada final.
- [ ] Verificación humana de navegación hasta la boya, lectura de G, salida/retorno buceando y uso en una partida anterior. No se abrió el juego ni Play Mode. Bodega, suministros y recuperación de lancha abandonada siguen pendientes.

## Entrega 3.6b: escenarios repetibles de Develop (8 de noviembre de 2026)

- [x] Nueva partida y escenarios comparten la creación del estado inicial. Solo Nueva partida escribe ese estado en disco; Develop lo aplica en memoria conservando el snapshot anterior a las pruebas.
- [x] **31 comprobaciones de Develop, 12 nuevas**: inicio con manos y sin recursos, santuario con tridente y sin tesoro, reinicio de giros/equipo, llegada sobre el terreno, panel pausado, ventajas desactivadas, rechazo en Jugador y de escenarios inválidos, repetición sin escribir partida/respaldo y recuperación exacta de una partida previa con dinero, pesca, equipo y giros.
- [x] Validaciones existentes de informe (20), señales (11), fosa (71) y mecánicas generales aprobadas. Compilación principal `Builds/Windows/La Fosa.exe` correcta y salida 0; evidencia: `unity-developer-scenarios-build.log`. `git diff --check` sin errores.
- [ ] Revisar botones, aparición junto al santuario y recorrido con teclado/ratón. Las comprobaciones de editor no ejecutaron Play Mode ni reiniciaron la simulación completa de fauna; no constituyen una evaluación humana del balance.

## Entrega 3.6: Develop/Jugador y retirada del marcador (31 de octubre de 2026)

- [x] Retirado el bloque que proyectaba el rombo, distancia y flechas del destino en `DiveHUD`. Conservados cuaderno, retícula y señales físicas; avisos de regreso ya no remiten al marcador retirado.
- [x] `DeveloperModeChecks`: **19 comprobaciones nuevas de editor**, sin Play Mode, con componentes reales y un guardado en carpeta temporal única. Cubren entrada, preparar equipo/dinero/profundidad, aire fijo, retorno al consumo normal en Jugador, denegación de herramientas en Jugador, compra de bote, resolución/recompensa de tesoro, no escritura de principal/respaldo incluso al cerrar, restauración de equipo/inventario/puzle/tesoro, retorno a playa, salida al menú, carga posterior y rechazo de Develop si falla el guardado inicial.
- [x] `unity-developer-windows-build.log`: `LA_FOSA_DEVELOPER_TESTS_OK`, 71 comprobaciones profundas, 11 de señales, 20 de informe, validaciones generales, `LA_FOSA_BUILD_OK` con ruta principal Windows y salida 0. La primera compilación aislada usó FirstExpedition mientras quedaba una ventana abierta; la entrega final sí actualiza Windows tras su cierre normal.
- [ ] Revisión humana de F1/F2, panel en distintas resoluciones, orientación sin marcador y sensación del desplazamiento ×3. Los tests llaman a componentes sin simular teclas ni renderizar la partida; no cierran 3.3b/3.4b.

## Entrega 3.3c: claridad de aire y presión (31 de octubre de 2026)

- [x] Vitales y HUD comparten `GameConfig.AirConsumption`: profundidad/equipo y factor de acelerar conservados. El HUD añade consumo en u/s, duración aproximada `~min:seg` al ritmo actual y distancia al siguiente umbral. En superficie muestra recuperación/reserva completa.
- [x] Inventario, requisitos, tienda y configuración inicial expresan reservas en unidades; precios y capacidades no cambian. Paneles inferiores ampliados hacia arriba dentro de sus columnas; no se desplazan marcadores ni avisos centrales.
- [x] Compilación principal en `Builds/Windows/La Fosa.exe` y salida 0: `unity-air-hud-build.log`. Pasan las 71 comprobaciones existentes de fosa, 11 de señales, 20 de informe y validaciones generales; `git diff --check` sin errores. Son pruebas existentes, no nuevas pruebas visuales del HUD.
- [ ] Revisar legibilidad a distintas resoluciones, cambio de estimación al acelerar/cruzar umbrales y recuperación en superficie. No se abrió el juego ni se ejecutó Play Mode. El tiempo mostrado supone consumo constante; la reserva de regreso sigue siendo una estimación de ascenso directo.

## Entrega 3.2d: corregir la versión principal de Windows (31 de octubre de 2026)

- [x] Diagnóstico: el jugador observado usaba `Builds/Windows`, cuyo DLL del 18 de octubre contenía `DiveGate` y no `DeepTrenchProfile`; FirstExpedition tenía el mapa nuevo. Los 30 m reportados coinciden con la barrera antigua de 32 m.
- [x] Compilación principal realizada con el jugador cerrado, sin `--expedition-preview`. `unity-windows-delivery-build.log` confirma `LA_FOSA_BUILD_OK` en `Builds/Windows/La Fosa.exe` y salida 0. El primer intento restringido no obtuvo licencia; el segundo completó con acceso a la licencia local.
- [x] Repetidas en editor las 71 comprobaciones de fosa, 11 de señales, 20 de informe y validaciones generales. No se ejecutó Play Mode ni el jugador.
- [x] DLL principal generado el 31 de octubre: símbolo `DiveGate` ausente, `DeepTrenchProfile` presente. El log incluye ahora la ruta absoluta para distinguir entregas principales de vistas previas.
- [ ] Confirmación humana del paso cerca de 30/32 m y recorrido completo. No se atribuyen a esta entrega pruebas de movimiento en partida ni se cambian guardados.

## Entrega 3.2c: fosa de 650 m según referencia (28 de octubre de 2026)

- [x] **71 comprobaciones nuevas en editor**, sin Play Mode: `LA_FOSA_DEEP_TESTS_OK` en `unity-deep-map-final.log`. Cinco umbrales ordenados, salto exacto de nivel/consumo, penalización por equipo, reserva por profundidad/aletas y cobertura teórica de ida/vuelta con la recompensa final.
- [x] Malla interior alcanza 650 m; borde superior coincide con abertura de 8 × 8 m. Rayos sobre MeshCollider comprueban paredes hacia el agua, eje central despejado entre fondo y entrada y ausencia de cierres en los umbrales profundos. Se comprueba también la malla costera real: abierta en el centro y con repisa lateral conservada. Esto no prueba el paso del CharacterController por todas las cámaras.
- [x] Validaciones anteriores del editor: 20 comprobaciones de informe y 11 de señales, además de inventario/circuitos/progresión. Compilación Windows correcta (`LA_FOSA_BUILD_OK`) y salida 0; ejecutable `Builds/FirstExpedition/La Fosa.exe` actualizado, sin lanzarlo.
- [x] Sección estática exportada e inspeccionada: `Docs/Mapa/fosa-seccion.png`, `LA_FOSA_DEEP_PREVIEW_OK` en el mismo log. Usa la malla real con frente recortado; ancho visual ×1,6 declarado. Se corrigió el recorte por triángulos que producía dientes en el borde de la vista y se diferenciaron los pilares para leer los ramales. No se ejecutó el juego ni se usó la imagen como evidencia de HUD en partida.
- [x] Código revisado: coste por franja más factor ×8 fuera del equipo y ×1,5 al acelerar; HUD muestra nivel/coste y reserva aproximada; el regreso profundo dirige al eje de ascenso. Rescate fuera de mapa pasa de -120 a -700 m. Recompensa final pasa a 650 m/1400 unidades de aire y se reconstruye al cargar el mismo guardado v1; no cambian IDs ni número de puzles.
- [ ] Movimiento real por ramales, lectura submarina de señales, actualización del HUD, carga de una partida anterior con nueva recompensa y equilibrio de la salida completa. Capacidad y consumo son valores provisionales. La extensión aporta geometría/presión, no cinco biomas poblados o nuevos puzles.

Para reproducir la vista de editor: `LaFosa.Editor.DeepTrenchPreview.Export`; para validar, compilar y exportar: `DeepTrenchPreview.BuildAndExport` con `--expedition-preview`, sin `-nographics`. No entra en Play Mode. No atribuir las 458 comprobaciones históricas de runtime a esta entrega.

## Corrección 3.2b: toda la fosa limita por aire (28 de octubre de 2026)

- [x] Eliminados `DiveGate`, construcción de losas/escotillas, avisos de choque y opciones `hasPhysicalGate`/`barrierWidth`. `GameBootstrap` construye guías de descenso sin colisión. No quedan referencias a esos tipos/campos en `Assets/LaFosa` ni referencias al GUID del componente retirado.
- [x] **11 comprobaciones de construcción/terreno en editor**, sin Play Mode: dos grupos de guías en las entradas correctas, cero colliders, cero interacciones que exijan abrir un paso y terreno por debajo de seis puntos de cruce (centro/laterales de ambas transiciones). Evidencia: `LA_FOSA_DESCENT_TESTS_OK` en `unity-air-descent-build.log`. No es una prueba del movimiento ni de todos los objetos del mundo completo.
- [x] Las 20 comprobaciones del informe, las validaciones existentes del editor y la compilación Windows también pasan: `LA_FOSA_REPORT_TESTS_OK`, `LA_FOSA_TESTS_OK`, `LA_FOSA_BUILD_OK`; salida del editor 0. Ejecutable actualizado: `Builds/FirstExpedition/La Fosa.exe`, sin lanzarlo.
- [x] Revisión del código: descenso apunta al santuario y ascenso a superficie; consumo de aire por profundidad ×8/×12 conservado, sin daño directo mientras quede aire. Guardado v1 y requisitos de mecanismos/recompensas conservados. La fauna deja de reservar espacio a losas retiradas.
- [x] Diagnóstico de runtime actualizado en `SmokeCheck.Descents`: cruce de ambas transiciones desde Nueva partida, rutas a santuarios, ascenso y persistencia. Sustituidas las expectativas de compuertas cerradas y eliminadas comprobaciones vacías sobre una colección inexistente.
- [ ] Ejecutar ese diagnóstico, revisar señales/colisiones en el mundo completo y medir el equilibrio de aire con una persona. No se abrió ni utilizó el juego. Los resultados históricos de 458 comprobaciones corresponden a la versión anterior y no se atribuyen a este cambio.

## Entrega 3.4a: registro del recorrido (28 de octubre de 2026)

- [x] **20 comprobaciones del modelo/archivo en editor**, sin Play Mode: `LA_FOSA_REPORT_TESTS_OK` en `unity-expedition-report-build.log`. Incluyen relojes de actividad/menús/pausa, intervalos inválidos, intentos por herramienta, primera captura, contadores, hitos únicos, instantáneas independientes y fin de segmento sin nuevas mediciones.
- [x] JSON conserva eventos, relojes y contadores; archivo bloqueado produce fallo controlado y conserva el informe anterior, reintento actualiza los datos y cierre persiste estado final. Archivos sintéticos temporales eliminados por la validación; no se crean mediciones humanas ni se modifica la partida personal.
- [x] Validación existente `LA_FOSA_TESTS_OK`, compilación `LA_FOSA_BUILD_OK` y salida del editor 0. Ejecutable actualizado: `Builds/FirstExpedition/La Fosa.exe`, sin lanzarlo.
- [x] Integraciones revisadas en código: intento después de validar herramienta/recarga/agua; captura después de añadir a mochila; venta/compra confirmadas; cofre antes de recargar aire; rescate antes de teletransportar, con restauración excluida. Inicio/carga separan segmentos y `--smoke-test` desactiva informes.
- [ ] Contrastar esos puntos de integración durante una partida, medir el recorrido humano y revisar HUD/señales. Las pruebas del modelo no verifican el orden de actualizaciones de Unity en juego ni la experiencia de una persona. **3.3b y 3.4b siguen pendientes por la indicación de no usar el juego.**

Repetir solo las comprobaciones del informe: menú **La Fosa → Validar informes (sin jugar)** o `-executeMethod LaFosa.Editor.ExpeditionReportChecks.Validate` en batch. `ProjectSetup.Validate` también las incluye. Definiciones de campos y ficha humana en `Docs/PRIMERA_EXPEDICION.md`.

## Entrega 3.3a: legibilidad y distribución del HUD (23 de octubre de 2026)

- [x] Compilación Windows y validación existente del editor correctas: `LA_FOSA_TESTS_OK`, `LA_FOSA_BUILD_OK`, salida del editor 0 en `unity-hud-layout-build.log`. Ejecutable actualizado: `Builds/FirstExpedition/La Fosa.exe`.
- [x] Revisión del código y geometría de paneles: escala uniforme sobre lienzo 1600 × 900 centrado, conversión del destino proyectado al lienzo y restauración de `GUI.matrix`. Menús oscurecen toda la ventana, incluidos los márgenes fuera del lienzo.
- [x] Marcador limitado a una franja por encima de la mira: etiqueta termina como máximo en y=430; interacción empieza en y=500, pesca termina en y=594 y aviso de aire ocupa y=620–694. Cuaderno termina en x=345 y marcador empieza como mínimo en x=370. Esto comprueba la distribución declarada, no sustituye una inspección renderizada.
- [x] Cuaderno con texto a 16 px virtuales y altura calculada; bolsillo desplazado según esa altura. Texto secundario más claro, fondo para marcador/controles/alarma y espacio para dos líneas de interacción.
- [x] Aviso y barra de aire comparten la condición de la guía: bajo el agua, menos de 30 s o profundidad excesiva. En superficie no pide ascender mientras el aire se recupera. No se modificaron consumo, equipo, recompensas ni guardados.
- [ ] Revisión visual y clics en 1280 × 720, 1600 × 900, 4:3 y pantalla ancha; revisar destinos detrás/arriba/abajo, lectura al pescar, textos largos, tienda, pausa y menús. No se abrió el juego ni se ejecutó integración de runtime por indicación del usuario. **3.3b y el cierre de la etapa 3 continúan pendientes.**

## Manos de primera persona (23 de octubre de 2026)

- [x] Corregido el GUID inválido de `WorldBuilder.Hands.cs.meta` que impedía importar el parcial y causaba el error de compilación «BuildHands no existe».
- [x] Scripts y ejecutable Windows compilados: `LA_FOSA_TESTS_OK` y `LA_FOSA_BUILD_OK` en `unity-hands-build.log`; salida del editor 0. Compilación actualizada en `Builds/FirstExpedition/La Fosa.exe`.
- [x] Revisadas vistas estáticas del modelo abierto, medio cerrado y cerrado, generadas con `HandsPreview.Export`: `Docs/Manos/manos-0.png`, `manos-50.png`, `manos-100.png`. Se corrigió la postura demasiado cerrada en reposo; dedos visibles, pulgar opuesto y muñecas acompañando el agarre. La vista usa FOV de 76°, fondo e iluminación de estudio.
- [x] Revisión del código: captura sigue siendo inmediata, alcance manual 1,6 m, recarga 0,8 s; el gesto visual dura 0,48 s. La animación anterior se cancela al cambiar de herramienta sin reiniciar la recarga. La postura se calcula desde transformaciones de reposo, sin acumular giros.
- [ ] Validar la sensación del movimiento durante una partida, bajo iluminación submarina y con HUD. No se ejecutó el juego ni la integración de runtime, por indicación del usuario. Las 458 comprobaciones históricas pertenecen a la entrega 3.2, no a esta revisión visual.

Para regenerar las vistas sin jugar: menú **La Fosa → Exportar vistas de manos (sin jugar)** o Unity en batch con `-executeMethod LaFosa.Editor.HandsPreview.Export` (con renderizador gráfico, sin `-nographics`). Es una escena temporal de editor; no carga la expedición ni toca partidas guardadas.

## Entrega 3.2: descenso libre y peligro por aire (19 de octubre de 2026)

- [x] Compilación `Builds/FirstExpedition/La Fosa.exe` y validación del editor correctas: `LA_FOSA_BUILD_OK`, `LA_FOSA_TESTS_OK`. Log: `unity-descent-build.log`.
- [x] **458 comprobaciones de integración aprobadas**, proceso con salida 0. Evidencia: `runtime-descent-test.log` y `Builds/FirstExpedition/Verification/result.txt`. Se revisaron las expectativas anteriores de dos compuertas; el total no representa simplemente pruebas añadidas a la versión de 448.
- [x] Movimiento real del CharacterController por centro y laterales del primer descenso, ida/vuelta sin tesoro; ausencia de compuerta del naufragio y conservación de la compuerta cerrada del abismo, su cobertura, apertura, retorno y persistencia.
- [x] Consumo normal dentro del límite, ×8 fuera, ×12 acelerando, pausa sin consumo, recuperación de consumo normal al ascender y recarga de superficie. Aire agotado causa asfixia; rescate restaura vitales y conserva hallazgos. No hay daño directo de presión con aire disponible.
- [x] Acceso físico libre no concede tesoros ni desbloquea el segundo mecanismo. Se mantienen compra, piedras, palanca, cofre, mochila llena, orientación, equipo y persistencia. La guía ya no señala la escotilla retirada.
- [x] Reinicio real en dos procesos: **7 comprobaciones al escribir y 5 al cargar**, ambos con salida 0; progreso exacto, tesoro sin duplicación y mejoras aplicadas una vez. Logs: `runtime-descent-restart-write.log` y `runtime-descent-restart-read.log`. Resultados: `restart-write.txt` / `restart-read.txt` en `Verification`.
- [x] Registro de pruebas corregido: cada modo comienza como `RUNNING`, un error deja `FAILED` y solo completar la integración escribe `PASSED`. Reinicio y vista de agua usan sus propios archivos de resultado para no mezclar evidencias ni conservar aprobaciones antiguas tras un fallo.
- [ ] Revisión visual del HUD en ventana renderizada, recorrido con persona nueva y equilibrio. Ficha en `Docs/PRIMERA_EXPEDICION.md`; **la etapa 3 no está cerrada**.

La primera ejecución detectó una prueba de puzles que aún exigía la compuerta retirada; se corrigió y se repitió toda la integración. Una repetición también falló en el regreso vertical calculado completo dentro de un solo frame: la prueba ahora deja avanzar la simulación entre pasos del ascenso para que la fauna pueda moverse. Unity necesitó acceso fuera del entorno restringido a la licencia local. El reemplazo de la partida aislada de reinicio falló dentro de las restricciones y pasó al ejecutar fuera de ellas. Las pruebas usan `Verification/SaveTests-*` y `Verification/RestartSave`; no utilizan la partida personal. Las capturas de cámara verifican geometría, no el HUD ni la facilidad de aprendizaje.

## Etapa 3: primera entrega de guía (18 de octubre de 2026)

- Compilación aislada `Builds/FirstExpedition/La Fosa.exe`: correcta, `LA_FOSA_BUILD_OK`; validación del editor: `LA_FOSA_TESTS_OK`.
- **448 comprobaciones de integración aprobadas**, incluidas las 422 anteriores y 26 de primera expedición. Resultado final en `Builds/FirstExpedition/Verification/result.txt`; `errors.txt` vacío; proceso con salida 0. Log: `runtime-expedition-test.log`.
- Casos nuevos: pesca costera disponible, valor real y precio editable, reunir el coste en una salida, venta, compra/equipado, circuito listo, sello, cofre, mochila llena, regreso, escotilla de ascenso, prioridad por presión, exploración fuera del orden sugerido y continuidad tras guardar/cargar. Las pruebas manipulan posiciones/objetos y resuelven el circuito de forma programática; no equivalen a una persona aprendiendo a jugar.
- La primera ejecución pasó 447 comprobaciones. Después se ajustó el marcador de ascenso bajo losas, se añadió su comprobación y se repitió la integración completa: 448 correctas.
- La captura mediante `ScreenCapture` en las ejecuciones ocultas produjo imágenes negras, también sin `-batchmode`. **No se verificó visualmente el HUD.** Las capturas `guia-*.png` no se presentan como prueba visual.
- Pendientes: comprobar legibilidad del HUD y señales, recorrido humano de las etapas 1–3 y equilibrio de tiempo/precios/aire. Procedimiento en `Docs/PRIMERA_EXPEDICION.md`. No se da por cerrada la etapa 3.

## Base anterior y comprobaciones conservadas

Verificado con Unity **6000.3.26f1**, Windows x64 y renderizador integrado. Fauna: 17 de octubre de 2026. Ampliación de puzles de piedras: 18 de octubre de 2026.

- Compilación del ejecutable: correcta (`LA_FOSA_BUILD_OK`).
- Validación de reglas en el editor: correcta (`LA_FOSA_TESTS_OK`). Incluye pilas, rechazo atómico por capacidad, entradas inválidas y profundidad alcanzable. Los tres circuitos se comprueban con mezcla inicial sin resolver, cuatro giros equivalentes a la posición original, reinicio, solución conectada, rechazo de una ruta rota, equivalencia de rectas giradas 180 grados y bloqueo de cambios tras abrir el sello.
- **422 comprobaciones de integración en el ejecutable: correctas** (`LA_FOSA_SMOKE_OK · 422`, 18 de octubre de 2026). Incluyen las 355 comprobaciones anteriores, 34 de persistencia y 33 de accesos entre capas. Se conservan las 49 especies, sus 132 ejemplares, referencias de modelos/ítems, profundidad y posición sobre el fondo, captura única y venta exacta de cada especie, venta mixta y conservación de conchas/tesoros. Se mantienen inicio con manos, rechazo de captura lejana, captura cercana, bloqueo de herramientas, tridente como primera compra y requisito para arpón/red incluso con saldo. También se verifican oxígeno, puzles, tesoros, compras duplicadas, equipo, reposición de peces, navegación y rescate; la bombona se acumula con los tres tesoros.
- Validación de modelos en el editor: 49 IDs únicos, 49 mallas distintas por geometría, vértices finitos, precios positivos y prefabs con colisión y referencia de especie. Se detectó y corrigió una potencia fraccionaria de un seno negativo por redondeo en los extremos de las mallas.
- Las 49 vistas de prefabs se renderizaron desde el ejecutable y se revisaron juntas en `Docs/peces-catalogo.jpg`. El pejesapo se inspeccionó además a tamaño completo. Son modelos estilizados; la revisión visual no constituye una validación científica de anatomía.
- Sin errores ni excepciones de la aplicación en la ejecución final (`Builds/Windows/Verification/errors.txt` vacío).
- IA de peces: 13 comprobaciones adicionales cubren perfiles de velocidad, detección y huida costera, captura manual después de perseguir a 6 m/s, persecución marina de seis segundos a 12,15 m/s, fallo de alcance del tridente y éxito del arpón. También comprueban ocultación detrás de una pared, reacción al recuperar visión, pausa, desvío ante un obstáculo, regreso gradual y permanencia bajo la superficie. Las persecuciones usan pasos de simulación de 0,05 s con el movimiento real de la IA y consultas físicas; el ajuste de dificultad cerca de rincones requiere además juego manual.
- Puzles de piedras: se verificaron las 27 piezas y las tres palancas mediante el raycast de interacción del jugador. Comprobados reinicio local, conservación al regresar a playa, bloqueo del siguiente nivel, giro visible, iluminación, activación explícita, imposibilidad de reiniciar un sello abierto y cofre con mochila llena. Las pruebas resuelven los tableros con interacciones programadas; queda la prueba humana de dificultad y comodidad.
- Revisadas las capturas finales del segundo mural y del tercer mural resuelto. Se movió el indicador de corriente al encabezado para no superponerlo a la salida inferior del segundo tablero. Capturas: `03-nivel.png` a `05-nivel.png` y `puzle-1-resuelto.png` a `puzle-3-resuelto.png`.
- Capturas de cámara de la playa y los tres niveles revisadas; se corrigieron tamaño y oclusión de rótulos e iluminación del abismo. Se encuentran en `Builds/Windows/Verification/`.
- Cabaña y bote revisados en las capturas `07-cabana.png` y `08-embarcaciones.png`. El rótulo del almacén queda fijo en su fachada para evitar que se incruste al mirar de lado.
- Las pruebas de integración usan teletransporte y llamadas de interacción; no sustituyen el recorrido manual con teclado/ratón. Las capturas de cámara no incluyen el HUD IMGUI. La navegación completa, la presentación de la interfaz en distintas pantallas y el equilibrio de dificultad quedan para prueba manual.

Logs locales: `unity-build.log`, `runtime-test.log`. Resultado resumido: `Builds/Windows/Verification/result.txt`.

Para repetir la integración, compila y ejecuta `"Builds/Windows/La Fosa.exe" --smoke-test`. Este modo es opcional, guarda capturas y resultados en `Verification` junto al ejecutable y se cierra automáticamente. El juego normal no ejecuta las pruebas.

## Nota de ajuste visual: bruma submarina

El 18 de octubre de 2026 se ajustó la visibilidad para que el fondo también quede difuminado desde fuera del agua. Bajo el agua, la costa usa densidad 0,035 y el interior de la fosa usa 0,065–0,115 según profundidad, hasta 95 m. La transición espacial es gradual entre los radios 31 y 23 m de la fosa. Iluminación y color acompañan esa transición. La bruma del aire sigue en 0,0035. Los tres valores submarinos son editables en `Expedicion.asset`.

El shader de superficie utiliza un GrabPass nombrado y cinco muestras para suavizar el fondo visible a través del agua. Desde fuera utiliza el mismo tono en todo el mar, con opacidad 0,85 mar adentro; una franja de 20 m desde la orilla interpola desde opacidad 0,65. El radio de desenfoque pasa de 3,5 a 4,5 píxeles a 900p: un punto intermedio con más suavizado en la orilla y menos en el mar. Añade hasta 0,04 de opacidad en ángulos rasantes. La máscara radial de la fosa ya no oscurece la superficie vista desde arriba. Se conservan el tono regional y la opacidad 0,3 de la superficie vista desde abajo. Las manos, tierra y HUD no reciben un desenfoque global. Es un efecto visual sencillo, no una simulación volumétrica del trayecto de cada rayo por distintas aguas. La técnica corresponde al renderizador Built-in de [Unity GrabPass](https://docs.unity3d.com/6000.0/Documentation/Manual/writing-shader-grabpass.html).

La escena activa la niebla durante el arranque procedural. Se configuró la conservación explícita de variantes Exp2 en Graphics Settings para evitar su eliminación por la selección automática de escenas; véase [la documentación de Unity sobre Graphics Settings](https://docs.unity.com/en-us/engine/6000.0/manual/unity-editor/editor-settings-reference/comp-manager-group/class-graphics-settings).

En la validación de integración previa a esta corrección de superficie, el recorrido terminó con **422 comprobaciones de integración aprobadas**, código 0 y sin errores, con capturas de playa, santuarios y compuertas. Tras la corrección se recompiló sin errores y se ejecutó el diagnóstico visual con código 0 y `LA_FOSA_WATER_PREVIEW_OK`. En el ajuste intermedio se revisaron el panorama de playa y la orilla: el mar deja entrever el fondo y la orilla presenta mayor atenuación, con una transición menos marcada. Los registros conservan las densidades submarinas 0,035 fuera y 0,067 dentro a igual profundidad. No se repitió el recorrido de integración para este cambio visual. Las vistas previas al ajuste se conservaron en `Verification/AntesBruma`. No se añadieron aserciones de lógica nuevas para este ajuste visual; el equilibrio de visibilidad durante pesca y exploración queda para apreciación jugando.

Diagnóstico visual adicional: ejecutar con `--smoke-test --water-preview` genera `agua-panorama-playa.png`, `agua-orilla.png`, `agua-costa-desde-arriba.png`, `agua-fosa-desde-arriba.png`, `agua-costa-sumergido.png`, `agua-fosa-sumergido.png` y `agua-fosa-profunda.png` en `Verification`. Permite comparar la transparencia de la orilla con la turbidez uniforme mar adentro y comprobar que se conserva la atmósfera submarina. Este modo captura imágenes y no constituye una prueba humana de jugabilidad ni una medición de rendimiento.

## Etapa 1: guardado y carga

- Compilación final correcta (`LA_FOSA_BUILD_OK`); validación de reglas del editor correcta. El primer intento en el entorno restringido no obtuvo licencia; la validación y compilación completaron con acceso a la licencia local.
- 34 comprobaciones nuevas: serialización/restauración completa, playa segura, compras y cofres sin duplicados, conchas recogidas, confirmación de sobrescritura, reinicio completo, giros parciales, respaldo de la expedición nueva, archivo ausente/corrupto, recuperación sin contaminar el respaldo, versión futura, IDs/cantidades/giros/progresión inválidos, coordenadas no finitas y fallo de escritura.
- Reinicio real del ejecutable: `--smoke-test --save-restart-write` terminó con **7 comprobaciones aprobadas**; después `--smoke-test --save-restart-read` terminó con **5 aprobadas**. El segundo proceso recuperó exactamente el snapshot del primero, conservó el cofre reclamado y reaplicó el oxígeno de tesoro/bombona una sola vez.
- Los tres procesos terminaron con código 0. Logs: `runtime-test.log`, `runtime-restart-write.log`, `runtime-restart-read.log`. Resultados: `Verification/result.txt`, `restart-write.txt`, `restart-read.txt`; sin errores de aplicación.
- Las pruebas usan carpetas aisladas en `Verification`; no acceden al guardado personal. Funcionamiento, formato y límites: `Docs/GUARDADO.md`.

Pendiente de comprobar por una persona con teclado y ratón:

1. Crear una partida, capturar y vender dos peces, comprar el tridente y cerrar normalmente. Abrir y pulsar Continuar; comprobar saldo, equipo y regreso a la playa.
2. Girar piedras sin resolver el primer mural, regresar y cerrar. Continuar y comprobar giros; resolver, reclamar, cerrar y comprobar que el cofre no vuelve a entregar el tesoro.
3. Comprar y mover una embarcación, desembarcar, guardar y cargar; comprobar amarre, propiedad y posibilidad de volver a embarcar.
4. Volver al menú desde pausa, pulsar Nueva partida y Cancelar. Continuar debe conservar la expedición; repetir y confirmar debe reiniciar todo.
5. Revisar legibilidad de menús y mensajes a la resolución utilizada. Con una copia de prueba del guardado, dañar el principal y comprobar el aviso de recuperación; si ambos archivos fallan, Continuar debe quedar deshabilitado.

## Etapa 2: accesos entre capas

- Compilación Windows y validación del editor correctas. La ejecución final terminó con código 0, **422 comprobaciones aprobadas** y ningún error de aplicación.
- 33 comprobaciones nuevas: dos compuertas inicialmente cerradas, requisito visible, compra de equipo insuficiente para abrirlas, sello resuelto que todavía pide recoger la mejora, acceso después del tesoro, marcador de escotilla/santuario, fauna fuera de las losas y conservación del estado al cargar/reiniciar o descartar tesoros.
- Cobertura del corte de la fosa: **5.957 puntos** en la barrera del naufragio y **1.693 puntos** en la del abismo, con malla de muestreo de 0,5 m. También se comprueba en el editor que los bordes exteriores de las losas queden enterrados en el terreno.
- Pruebas físicas con `CharacterController.Move` en pasos de 0,15 m: el centro y los laterales bloquean el descenso cuando están cerrados; la abertura permite bajar y subir al abrirse. Se recorren el trayecto hasta cada santuario y el regreso a superficie por las compuertas abiertas, con colisiones activas. Las pruebas colocan inicialmente al personaje por teletransporte y no reproducen el tiempo real consumido en una expedición humana.
- Compatibilidad: el ejecutable de esta etapa cargó la partida aislada creada en la etapa 1 mediante `--save-restart-read`, con **5 comprobaciones aprobadas** y código 0. Log: `runtime-stage1-compatibility.log`. No se modificó la versión del formato de guardado.
- Capturas en `Verification/compuerta-naufragio-cerrada.png`, `compuerta-naufragio-abierta.png`, `compuerta-abismo-cerrada.png` y `compuerta-abismo-abierta.png`. Se revisaron las vistas cerrada/abiertas y se corrigió la superposición de señales de entrada/retorno: cada rótulo se muestra desde su lado de la losa. Revisada de nuevo la primera abertura después del ajuste.

Pendiente de recorrido humano:

1. Intentar bajar antes de resolver huiros; comprobar que la losa bloquea y comunica lo que falta.
2. Resolver el mural, accionar ABRIR SELLO y comprobar que aún pide recoger la Perla. Recogerla y seguir el marcador hasta la escotilla.
3. Bajar al naufragio, orientarse hacia el mural y regresar nadando por la misma escotilla. Valorar si señalización y reserva de aire resultan suficientes.
4. Repetir con la Brújula y el acceso al abismo. Cerrar/Continuar y comprobar que los pasos se conservan; iniciar una partida nueva y comprobar que vuelven a cerrarse.
5. Evaluar dificultad, tiempos y comodidad junto con las pruebas manuales de guardado. Esta comprobación sigue pendiente; las pruebas automáticas no la sustituyen.

## Recorrido manual

Además de estas comprobaciones generales, seguir el recorrido de compuertas descrito en la sección de etapa 2.

1. Iniciar, mirar con el ratón y caminar hasta las boyas. Comprobar salto en tierra y entrada/salida del agua.
2. Bucear con WASD, Espacio y Ctrl. Confirmar el cambio de niebla, profundidad y consumo de oxígeno.
3. Empezar con las manos, acercarse a un jurel y hacer clic. Comprobar que no se capturan peces lejanos. Vender dos jureles y comprar el tridente; comprobar que el arpón requiere primero esta compra.
4. Recoger una concha con E. Abrir Tab, descartar una pila y volver al juego. El oxígeno no debe bajar en pausa.
5. Llegar al primer santuario; girar una piedra con E, comprobar que gira y cambia la corriente visible. Unir las seis piedras desde ENTRADA hasta SELLO. El cofre debe seguir cerrado hasta accionar ABRIR SELLO.
6. Confirmar equipo de 64 m / 155 s y aire repuesto. Un cofre abierto no debe dar recompensas repetidas.
7. Resolver el mural de nueve piedras en el segundo nivel; probar REINICIAR y volver a conectar todas las piezas. Accionar la palanca, abrir el cofre y descender al tercer nivel.
8. Resolver las doce piedras del abismo, accionar la palanca y recoger el tesoro. Confirmar el mensaje de expedición completada. Comprobar que una mochila llena no elimina el tesoro ni vuelve a cerrar el sello.
9. Probar falta de oxígeno y exceso de presión: debe haber daño y rescate al agotar salud. R también debe rescatar.
10. Esc y pérdida de foco deben pausar; continuar debe restaurar ratón y movimiento.
11. Visitar la cabaña a la izquierda del inicio y apuntar al mostrador. E abre la tienda; comprobar que el saldo comienza en cero, los botones sin saldo están deshabilitados y Esc cierra.
12. Capturar peces, venderlos y comprar las siete opciones. Comprobar la legibilidad de la tienda en la pantalla utilizada, las compras marcadas como adquiridas y el desplazamiento de la lista si se amplía el catálogo.
13. Seleccionar manos/tridente/arpón/red con 1/2/3/4; comprobar la red bajo el agua y desde una embarcación, y verificar que los obstáculos impiden capturas a través de ellos.
14. Recoger bote y moto en ambos lados del muelle. Probar W/S, A/D, E, pausa y R; comprobar obstáculos, límite de costa y espacio libre al desembarcar.

## Límites conocidos de la base

- Una partida local con respaldo; carga desde la playa. Sin guardado en nube, ranuras múltiples ni migraciones automáticas de versiones/contenido.
- Paisaje, peces y arpón con mallas simples; sin audio ni animaciones de personaje.
- Fosa comprimida en profundidad y puzles de canales giratorios; compuertas funcionales con apertura inmediata, todavía sin biomas o túneles detallados.
- La UI está diseñada para 12 espacios; ampliar requiere paginación.
