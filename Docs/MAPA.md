# Mapa dinámico

## Entrega 5a: ballesta fabricable (14 de noviembre)

- Objetivo: primera herramienta de fabricación, posterior al arpón; mira de aumento, alcance de 60 m y recarga de 2 s. Coste provisional $280 + 8 cobre + 10 hierro; sin munición consumible.
- Motor/entrada: Unity C#, EconomyProgressionSetup → CraftingRecipe → Economy.Crafting → DiveHUD.Shop; HarpoonGun → modelo procedural y cámara del buzo.
- Estado/conexiones: propiedad en GearKind, selección 5, guardado v2 existente y restauración Develop. Los trajes mantienen su orden propio.
- Archivos revisados/modificables: receta/catálogo, economía, configuración de editor, HarpoonGun, WorldBuilder.Shop, HUD, validación de guardado, Develop, guía y comprobaciones de editor.
- Patrones: parciales, costes atómicos, modelos low poly propios, IMGUI y archivos temporales aislados. Sin dependencias nuevas.
- Evitar: cambios anteriores sin commit, geometría, precios existentes, partidas personales, combustible, puzles y consumibles nuevos.
- Riesgo medio: doble cobro, requisitos, selección persistente, zoom retenido al pausar/cambiar, obstáculos y recarga eludida. Verificar editor y Windows, sin Play Mode ni abrir jugador. Balance y recorrido humano pendientes.
- Resultado: terminada técnicamente, 39 comprobaciones de ballesta y regresión aprobadas; principal Windows actualizado (`unity-crossbow-final.log`, salida 0). Añadidos `CrossbowChecks` y `CrossbowPreview`; catálogo persistente actualizado por Setup. Reanudar con alcance de 5b en PLAN_MEJORAS; no dar por terminada toda la etapa 5 ni la evaluación humana.
- Vistas inspeccionadas: `Docs/Equipo/ballesta.png` y `ballesta-mira.png`; mira abierta para despejar el centro, validación y compilación repetidas tras corregirla. Sin evaluación jugable de visibilidad bajo el agua.

## Entrega 4.4: recuperación de lancha (13 de noviembre)

- Objetivo: servicio gratuito provisional del astillero que devuelve la misma lancha a su entrega inicial, sin perder bodega/propiedad ni duplicar objetos.
- Motor/entrada: Unity, ShopCounter de construcción → DiveHUD.Shop → GameSession.BoatRecovery → SurfaceVehicle → SaveNow.
- Estado/conexiones: punto inicial compartido con WorldBuilder.Shop; reusar comprobación de navegación/colisión, despejar amarre solo tras validar, conservar mochila/base/vitales y moto.
- Revisados/modificables: SurfaceVehicle, WorldBuilder.Shop, DiveHUD.Shop, GameSession.Persistence (solo lectura), nuevo parcial BoatRecovery y pruebas de editor.
- Patrones: parciales, servicio con requisito visible, cambios completos antes de guardar, Develop temporal. Sin nuevos campos de guardado ni dependencias.
- Riesgo medio: llegada ocupada, mover pasajero, repetir servicio, error de escritura y carga posterior. Probar muelle real, obstáculos y continuidad en archivos aislados; no jugar ni cambiar precios/recetas.
- Resultado: terminada; 31 comprobaciones nuevas y regresión aprobadas, Windows actualizado. `unity-boat-recovery-final.log`, salida 0. Fallo de guardado mantiene traslado en memoria y avisa; reintento comprobado. UI y balance humano pendientes. Reanudar 5a desde PLAN_MEJORAS; servicio y archivos en BODEGA_LANCHA.

## Entrega 4.3: preparación en lancha (13 de noviembre)

- Objetivo: completar aire/salud desde el puesto de conducción, abrir B y preparar la salida con la bodega existente.
- Motor/entrada: Unity, SurfaceVehicle → GameSession.Cargo → DiveHUD.Cargo → GameSession.Preparation → DiverController.RefillSupplies.
- Estado: panel exclusivo, lancha comprada/activa, pasajero en su asiento y sobre el agua. Sin campos de guardado nuevos; reservas mantienen su semántica actual.
- Revisados/modificables: GameSession.Base/Cargo, DiveHUD.Cargo, SurfaceVehicle, WorldBuilder.Shop; nuevo parcial Preparation y comprobaciones de editor. Reutilizar UI y acción de base.
- Conservar: capacidad de almacenes, recetas, precios, amarre, conducción, combustible inexistente, bombona permanente y cambios de 8b aún sin commit.
- Riesgo bajo/medio: reponer desde moto/agua o panel cerrado, modificar equipo al reponer, mezclar base/lancha. Validar lógica, aislamiento Develop y representación estática; no abrir juego ni Play Mode.
- Resultado: terminada; 28 comprobaciones nuevas y regresiones aprobadas, Windows actualizado, vista `Docs/Lancha/preparacion.png` inspeccionada. `unity-boat-preparation-final.log`, salida 0. Mapa de archivos y prueba humana en BODEGA_LANCHA; siguiente 4.4. No se jugó ni se validó balance humano.

## Entrega 8b: almacén y preparación en la base (13 de noviembre)

- Objetivo: estación física bajo el refugio, almacén independiente de 36 espacios para pesca/minerales y preparación gratuita de aire/salud actuales.
- Motor/entrada: Unity C#, WorldBuilder.City → BaseStation (E) → GameSession.Base/Cargo → panel compartido DiveHUD.Cargo → Inventory.TryTransferTo.
- Estado/conexiones: cuarta obra desbloquea estación; validar distancia, visibilidad, superficie y ausencia de vehículo. Campo opcional v2 `baseStorage`, guardado/restauración y Develop.
- Patrones: parciales, Interactable, IMGUI 1600 × 900, inventarios atómicos y guardado al final del frame. Reutilizar UI/transferencias de lancha; conservar su acceso B.
- Revisados/modificables: sesión/Cargo/Persistence/SaveValidation/Developer, SaveStore, DiveHUD.Cargo, WorldBuilder.City, DiverController y pruebas de editor. Añadir BaseStation, GameSession.Base y BaseSupplyChecks.
- Evitar: precios, recetas, puzles, fosa, partidas personales y dependencias. Bombona permanente; sin combustible ni consumibles nuevos. Capacidad inicial provisional.
- Riesgo medio: acceso remoto, inventarios mezclados, guardados antiguos, interacción/colisiones y restauración Develop. Validar sin Play Mode ni abrir el juego; actualizar plan y lectura mínima al terminar.
- Resultado: terminada, 49 comprobaciones nuevas y todas las suites anteriores aprobadas. Windows y vista estática `Docs/Ciudad/base-suministros.png`, salida 0 en `unity-base-supplies-final.log`. Preparación gratuita de reservas actuales; suministros consumibles no añadidos. Revisión humana pendiente. Retomar 4.3 desde PLAN_MEJORAS y BASE_Y_SUMINISTROS.

## Entrega 4.2b: bodega de lancha (13 de noviembre)

- Objetivo: transferir pesca/minerales entre mochila y bodega de 24 espacios; conservar pilas, propiedad, guardado y aislamiento Develop.
- Motor/entrada: Unity C#, GameSession → tecla B a bordo → DiveHUD.Cargo → Inventory.TryTransferTo.
- Estado/conexiones: inventario separado de sesión, campos opcionales v2, restauración compartida por carga/Nueva partida/Develop; panel pausa navegación y vitales.
- Patrones: parciales, IMGUI 1600 × 900, operaciones completas antes de notificar Changed y guardado al final del frame.
- Archivos revisados: Inventory, GameSession/Persistence/SaveValidation/Developer, SaveStore, SurfaceVehicle, DiveHUD, DeveloperModeChecks y MooringChecks.
- Archivos a modificar: inventario, sesión y sus parciales, persistencia, HUD, comprobaciones de editor y documentación; nuevos parciales Cargo y CargoChecks.
- Evitar: precios, ciudad/fosa, dependencias, partidas personales y cambios previos del usuario. Sin abrir el juego ni Play Mode.
- Riesgo medio: pérdida/duplicación, acceso sin propiedad, capacidad, restauración antigua y paneles simultáneos. Validar transacciones y ciclo de persistencia en archivos temporales.
- Resultado: terminada; 39 comprobaciones nuevas y regresión aprobadas, Windows actualizado, salida 0 (`unity-cargo-build.log`). Sin Play Mode; revisión humana pendiente. Reanudar 8b desde PLAN_MEJORAS y BODEGA_LANCHA; las secciones siguientes son historial.

## Entrega C1–C5: ciudad comercial e infraestructura (9 de noviembre)

- Objetivo: tiendas físicas separadas de pesca, minería, buceo y construcción; compra/venta con dinero y materiales; muelle ampliable, dos zonas de pesca automática, base sobre la fosa y transporte rápido.
- Motor/patrón: Unity, mundo procedural, componentes Interactable, datos serializables y GameSession/Economy parciales; conservar inventario atómico y prueba Develop aislada.
- Entradas: GameBootstrap → WorldBuilder.Build/BuildVehicles; ShopCounter → GameSession.OpenShop → DiveHUD.Shop → Economy. Expedir recursos y mejorar equipo sigue siendo el ciclo central.
- Cambios: ShopCatalog/GameConfig y preparación de datos; Economy y UI por comercio; nuevo catálogo/estado de obras; WorldBuilder.City/Infrastructure; terminales de transporte; guardado con campos opcionales v2; guía y pruebas de editor.
- Persistencia: nivel de obras, pesca acumulada/progreso de producción y máxima profundidad visitada. Cargar guardados anteriores inicia infraestructura a cero. Develop restaura todo; no sobrescribir partidas personales.
- Riesgos: bloqueo circular de materiales iniciales, costes parciales/duplicados, producción durante pausa o carga, colisiones de muelle/base, destino de viaje obstruido, comercios mezclados. Verificar con comprobaciones de economía, construcción, geometría, transporte y continuidad.
- Límites: no añadir librerías ni modificar la fosa/aire para bloquear paso; no abrir ni jugar automáticamente. Precios y estética requieren evaluación humana posterior.
- Resultado: C1–C5 terminadas y marcadas en PLAN_MEJORAS.md. 78 comprobaciones nuevas, regresión y Windows; `unity-city-final.log`. Vistas estáticas en Docs/Ciudad. Revisión humana pendiente; siguiente implementación, bodega de lancha.

## Entrega E1–E4: economía, minería y fabricación (9 de noviembre)

- Petición explícita: quitar puzles y progresar pescando, consiguiendo minerales del fondo y fabricando equipo. Sustituye el diseño anterior de sellos/tesoros y la etapa futura de nuevos puzles.
- Ruta: pesca → venta en la caleta → compra de pico submarino → cobre/hierro/cristal → fabricación de tres mejoras de buceo con dinero y materiales. Precios iniciales provisionales.
- Entrada/conexiones: catálogo/recetas editables → economía/inventario → taller en la tienda; generador de minerales → interacción E → inventario y agotamiento persistente; progreso → equipo, guía, HUD y Develop.
- Completado: retirados del mundo santuarios, cofres y tableros. Conservar definiciones antiguas solo para leer/validar partidas v1, convirtiendo mejoras ya obtenidas sin volver a exigirlas. Guardado v2 con mejoras fabricadas y enfriamiento de depósitos; mantener dinero, inventario y vehículos.
- Riesgos: cobros/materiales atómicos, repetición de fabricación, regeneración de minerales sin explotación por recarga, compatibilidad de guardados y aislamiento Develop. Reemplazar validaciones activas de puzles por pruebas de economía/minería/fabricación y migración; no atribuir pruebas históricas al diseño nuevo.
- Resultado: implementación y compilación principal Windows completadas. Log `unity-economy-final-build.log`: 39 pruebas económicas, 16 Develop, 18 amarre, 71 fosa, 20 informe y 11 señales; sin Play Mode. Balance/recorrido humano pendientes.
- Archivos centrales: `EconomyProgressionSetup`, `CraftingRecipe`, `Economy.Crafting`, `MineralDeposit`, `WorldBuilder.Minerals`, `GameSession.Persistence/SaveValidation/Expedition`, `DiveHUD.Shop`, `EconomyProgressionChecks` y `DeveloperModeChecks`.
- Reanudar: `Docs/PLAN_MEJORAS.md`; siguiente implementación 4.2b (bodega). Las entradas posteriores de este mapa son historial y no instrucciones para reintroducir puzles.

## Entrega 4.1 / 4.2a: lancha y amarre sobre la fosa (8 de noviembre)

- Objetivo: primera entrega técnica de la etapa 4 para preparar salidas desde la lancha. La evaluación humana de etapas 1–3 sigue abierta; no dar por cerrado ese hito.
- Entrada/conexiones: `WorldBuilder.BuildVehicles` crea lancha y señal de amarre → `SurfaceVehicle` controla amarrar/soltar → `DiverController` recibe G → HUD indica estado. Persistencia captura/restaura estado de amarre.
- Alcance: nombre uniforme Lancha de caleta; amarre a un lado del eje de descenso, con aproximación corta comprobada contra terreno/obstáculos. Solo lancha comprada y ocupada, dentro del radio; amarrada no se mueve y permite desembarcar/reembarcar.
- Archivos: vehículo, constructor, controles/HUD, catálogo/defaults, guardado/validación y comprobaciones de editor. Extensión opcional `SavedVehicle.moored` (false en v1 anterior); no cambiar IDs, precio ni borrar partidas.
- Riesgo medio: colisiones al aproximar, salida del vehículo, estado persistente y compatibilidad. Probar con componentes reales en editor y archivos temporales; compilar Windows sin ejecutar el juego.
- Pendiente explícito: bodega/carga, preparación desde la embarcación, recuperación de una lancha abandonada y recorrido humano de la etapa 4.
- Resultado: 18 comprobaciones de amarre aprobadas con componentes reales y guardado temporal, incluidas obstrucción en traslación y giro sobre el mismo punto. También pasan 31 de Develop, 71 de fosa, 20 de informe, 11 de señales y validaciones generales. Compilación principal y salida 0: `unity-mooring-final-build.log`. No se abrió el jugador ni Play Mode.

## Entrega 3.6b: repetir la primera expedición desde Develop (8 de noviembre)

- Objetivo: preparar la revisión humana pendiente con escenarios repetibles sin borrar el progreso personal.
- Framework/entrada: Unity, `DiveHUD.Developer` → `GameSession.Developer` → creación/restauración de `SaveData` existente.
- Cambio: compartir la creación de partida inicial con Nueva partida; escenarios temporales de inicio sin equipo y primer santuario con tridente. Reinician solo el progreso de prueba, desactivan ventajas y mantienen el panel abierto para cambiar a Jugador.
- Conservar: snapshot anterior a Develop, archivos de partida/respaldo, formato v1, precios, geometría y ausencia de marcador. Los escenarios no reinician la simulación completa de fauna.
- Archivos: parciales de persistencia/desarrollador, panel, `DeveloperModeChecks` y documentación. Riesgo medio por reiniciar estado: verificar repetición, rechazo en Jugador y restauración de una partida con progreso real en una carpeta temporal.
- Validación: editor y compilación principal Windows sin abrir el juego. No cerrar 3.3b/3.4b ni ajustar balance sin observación humana.
- Resultado: 31 comprobaciones de Develop (12 nuevas) y validaciones existentes aprobadas; compilación principal Windows y salida 0 en `unity-developer-scenarios-build.log`. Verificados repetición, llegada por encima del terreno, restricciones en Jugador, preservación de principal/respaldo y restauración del progreso previo no vacío. Panel renderizado y recorrido humano pendientes.

## Entrega 3.6: quitar marcador y añadir pruebas Develop/Jugador

- Petición directa: retirar el marcador de misiones y alternar desarrollador/jugador para probar mecánicas.
- Entrada: Unity IMGUI `DiveHUD` y teclas de `GameSession`; parciales nuevos para panel y sesión de pruebas.
- Conexiones: captura/restauración de progreso existente, bloqueo de guardado durante pruebas, vitales/movimiento del buzo y economía. No cambiar formato v1 ni precios.
- Diseño: F2 inicia una copia temporal y alterna herramientas Develop / reglas de Jugador conservando el escenario de prueba. F1 abre el panel. Terminar pruebas restaura el progreso anterior en la playa; cerrar la aplicación descarta las pruebas. Guardar el progreso normal antes de entrar, y detener informes de expedición durante las pruebas.
- Alcance: retirar rombo/destino proyectado; mantener cuaderno y señales físicas. Herramientas de aire/salud, velocidad, transporte a profundidad, dinero y equipo, con controles bloqueados en modo Jugador.
- Riesgo medio: aislar compras, tesoros, guardados automáticos y salida al menú. Revisar entradas/salidas, compilar y comprobar aislamiento en editor; conservar partidas personales.
- Resultado: 19 comprobaciones nuevas con componentes reales y archivos temporales: transición, consumo en Jugador, bloqueo de herramientas, compra, puzle/tesoro, conservación de principal/respaldo, salida/menú y fallo de guardado antes de entrar. Compilación principal y validaciones anteriores aprobadas (`unity-developer-windows-build.log`, salida 0). Sin Play Mode; revisión visual pendiente.

## Entrega 3.3c: lectura del aire por profundidad (31 de octubre)

- Objetivo: distinguir reserva de oxígeno y tiempo disponible; mostrar consumo actual y próximo umbral antes de descender.
- Framework/entrada: Unity IMGUI, `DiveHUD` → `DiverController` → `GameConfig`; tienda y requisitos de santuario comparten las unidades de reserva.
- Diagnóstico: inventario, tienda y requisitos aún presentan unidades de aire como segundos; el HUD muestra el factor de profundidad pero omite el factor de acelerar.
- Cambio acotado: centralizar el factor de consumo usado por vitales/HUD, añadir duración aproximada y siguiente umbral, corregir textos de reserva en código y catálogo. Sin cambiar precios, capacidades, multiplicadores ni guardado.
- Archivos: `GameConfig.cs`, `DiverController.cs`, `DiveHUD.cs`, `GameSession.cs`, `Tienda.asset`, valores iniciales de `ProjectSetup.cs` y documentación.
- Riesgo bajo/medio: coherencia de cálculo y espacio del HUD. Mantener IMGUI y paneles existentes; compilar y validar en editor. No ejecutar el juego ni cerrar 3.3b/3.4b/3.5 sin pruebas humanas.
- Resultado: implementado y compilado en la salida principal Windows. `unity-air-hud-build.log`: 71 comprobaciones de fosa, 11 de señales, 20 de informe, validaciones generales y salida 0. Revisión de código/espacios del HUD y `git diff --check` correctos; sin validación visual en partida.

## Corrección de entrega: muro cerca de 30 m (31 de octubre)

- Objetivo: entregar la eliminación de compuertas y la fosa de 650 m en la carpeta que usa el jugador.
- Diagnóstico de build/ruta: el proceso observado usaba `Builds/Windows`, con código del 18 de octubre; las mejoras del 28 estaban en `Builds/FirstExpedition`. La barrera antigua estaba a 32 m, coherente con los 30 m indicados.
- Entrada y conexiones: Unity → `ProjectSetup.BuildWindows` → ejecutable y datos de `Builds/Windows`; README y plan indican la entrega vigente.
- Cambio mínimo: compilar sin `--expedition-preview`, registrar la ruta absoluta de salida y actualizar documentación. Conservar la opción de vista previa aislada.
- Archivos candidatos/modificables: `ProjectSetup.cs`, README, mapa, plan y pruebas. No modificar geometría, equipo, guardados ni mecánicas por este problema de distribución.
- Riesgo bajo: comprobar que el jugador está cerrado antes de compilar; validar en editor y revisar el binario generado sin ejecutar el juego. El recorrido humano sigue pendiente.
- Resultado 3.2d: `Builds/Windows/La Fosa.exe` actualizado; `unity-windows-delivery-build.log` confirma ruta, 71 comprobaciones profundas, 11 de señales, 20 de informe, validaciones generales y salida 0. Inspección de símbolos del DLL entregado: `DiveGate` ausente y `DeepTrenchProfile` presente. No se abrió el juego ni se modificaron guardados.

## Entrega activa: fosa profunda según dibujo (28 de octubre)

- Referencia: `C:/Users/isaac/Desktop/fosa mapa.png`; corte vertical irregular con cinco líneas de profundidad, ramificaciones y cámara inferior amplia. Las líneas representan presión/consumo, nunca suelos ni puertas.
- Objetivo: pasar de fondo de 88 m a 650 m; umbrales iniciales a 60/150/280/420/560 m, editables. Mantener costa y tres santuarios iniciales y extender la exploración inferior.
- Arquitectura existente: Unity procedural; malla costera por `FloorHeight`, `WorldBuilder`, consumo en `DiverController`, HUD IMGUI, datos de equipo y guardado v1.
- Cambio: abrir un acceso en el fondo actual y construir una cavidad 3D con paredes por anillos, cámaras laterales y pilares que dividen rutas; separar su geometría de la función superficial `FloorHeight`.
- Conexiones: datos de franjas → consumo/presión/HUD/señales; perfil profundo → malla/colisiones/límite de rescate y vista estática de editor. Equipo final permite explorar la nueva escala sin cambiar IDs ni formato de partida.
- Conservar: pasos anteriores, partidas, costa, manos, puzles y ausencia de paredes de progresión. Riesgo: continuidad de mallas, orientación de caras, recorrido y duración del aire.
- Validar: perfil/umbrales/mallas/colisiones en editor, sección estática del mapa y compilación. No abrir el juego; no presentar balance provisional como validado por una persona.
- Resultado 3.2c: 71 comprobaciones nuevas del perfil/aire/MeshCollider, 20 de informe y 11 de señales aprobadas; compilación y sección estática correctas (`unity-deep-map-final.log`, salida 0). `Docs/Mapa/fosa-seccion.png` inspeccionada. El frente de la malla se recorta solo para esta vista; la geometría jugable conserva paredes completas, paso central y ramales. Estado marcado en el plan; falta recorrido humano.

## Corrección activa: la fosa limita por aire (28 de octubre)

- Objetivo del usuario: descenso libre en todas las capas; eliminar la losa/escotilla que aún cerraba el abismo. El aire disponible y el coste por profundidad determinan hasta dónde conviene avanzar.
- Entrada: `GameBootstrap` → construcción de descensos; `DiverController.AdvanceVitals` ya consume aire ×8 fuera de profundidad segura (×12 acelerando).
- Conexiones: configuración de zonas, generación de fauna, marcadores de descenso/ascenso, validación de editor y diagnósticos de rutas.
- Cambios: sustituir compuertas por señales sin colisión, quitar lógica y configuración de barreras, actualizar pruebas y documentación vigente.
- Conservar: consumo de aire, daño solo al agotarlo, rescate, inventario, guardado v1 y orden de puzles/recompensas. Los requisitos de mecanismos no impiden nadar.
- Riesgo medio: referencias históricas a compuertas y pruebas de rutas. Validar construcción/configuración en editor y compilar; no abrir el juego ni dar por ejecutado el recorrido humano.
- Resultado: retirados `DiveGate` y los campos de barrera; `WorldBuilder.Descents` sustituye el constructor anterior con guías sin colisión. `SmokeCheck.Descents` sustituye el diagnóstico de compuertas. 11 comprobaciones nuevas de construcción/terreno, 20 del informe y validaciones existentes aprobadas; compilación correcta (`unity-air-descent-build.log`, salida 0). 3.2b marcada en el plan; pruebas jugables pendientes.

## Entrega activa 3.4a: preparar medición del recorrido (28 de octubre)

- Objetivo: registrar una futura prueba humana con tiempos, intentos, capturas, compras, visitas y rescates; no ejecutar el juego ni simular resultados humanos.
- Entrada/patrón: Unity C#, parcial de `GameSession` y modelo local serializable; activación explícita mediante `--expedition-report`, sin dependencias nuevas.
- Conexiones: inicio/carga/menú/pausa → reloj del informe; `HarpoonGun`, `FishAgent`, `Economy`, puzle, recompensa y `DiverController` → sucesos confirmados.
- Estado: cada Nueva partida/Continuar abre un segmento independiente con progreso inicial; separar tiempo total, tiempo sin pausa y tiempo con controles habilitados. No contar restauraciones como rescates. Cada evento conserva sus contadores para no mezclar salidas posteriores.
- Archivos: nuevo modelo en Diagnostics, parcial de sesión y validación de editor; puntos de integración citados y documentación del plan/prueba.
- Conservar: formato de guardado v1, HUD, precios, alcance, manos y mecánicas. Riesgo medio: clasificación de sucesos y ciclo de vida; el informe debe poder fallar sin afectar la partida.
- Validación terminada: 20 comprobaciones sintéticas del modelo/escritura en editor, validaciones existentes y compilación Windows correctas (`unity-expedition-report-build.log`, salida 0). Incluye fallo de reemplazo de archivo, preservación del informe anterior y reintento. 3.4a marcada; integración jugable y medición humana 3.4b pendientes junto con 3.3b visual.

## Entrega activa 3.3a: legibilidad y distribución del HUD (23 de octubre)

- Objetivo: corregir desde el código solapamientos, estiramiento y avisos inconsistentes, sin abrir el juego.
- Framework/entrada: Unity IMGUI; `DiveHUD.OnGUI` → escala uniforme y paneles → `DiveHUD.Shop` para tienda.
- Estado conectado: guía de `GameSession.Expedition`, destino proyectado, interacción/pez observado, profundidad/oxígeno y menús; no se cambia el progreso.
- Archivos revisados/modificables: `DiveHUD.cs`, `DiveHUD.Shop.cs`, plan, mapa, pruebas, guía y README.
- Patrón: conservar coordenadas virtuales 1600 × 900, paleta marina, parciales y controles actuales; no migrar sistema de UI ni añadir paquetes.
- Cambios: margen de marcadores separado de interacción/avisos, fondo para textos sobre el mundo, cuaderno con altura según texto, escala sin deformar, umbral visual de aire coherente a 30 s.
- Conservar: manos, mecánicas, economía, guardado y rescate. Riesgo bajo/medio: distribución y coordenadas de botones en formatos distintos.
- Validación: compilación Windows y comprobaciones existentes del editor; revisión visual en partida expresamente pendiente por la indicación de no usar el juego.
- Resultado: `LA_FOSA_TESTS_OK` y `LA_FOSA_BUILD_OK` en `unity-hud-layout-build.log`; cambios de distribución revisados en el código y `git diff --check` sin problemas. 3.3a terminada; 3.3b visual pendiente. Ejecutable actualizado sin lanzarlo.

## Mejora actual: manos de primera persona

Actualización del 23 de octubre: revisar anatomía y cierre sobre el modelo ya existente. `HandsPreview` exporta vistas estáticas en editor, sin Play Mode. Detectado y corregido GUID inválido de `WorldBuilder.Hands.cs.meta`, que impedía compilar `BuildFishingTools`. Mantener pendientes las comprobaciones dentro del juego.

- Resultado visual: dedos extendidos con separación y longitudes distintas, uñas discretas, pulgar con oposición en tres ejes y muñecas que acompañan el cierre. `DiverHands` guarda/restaura posturas locales sin acumular desplazamientos.
- Animación: `HarpoonGun` conserva la captura inmediata y recarga de 0,8 s; solo el gesto manual pasa a 0,48 s, abre al alcanzar y cierra al recoger. Cambiar herramienta cancela el gesto anterior conservando la recarga.
- Artefactos: `HandsPreview` genera `Docs/Manos/manos-0.png`, `manos-50.png` y `manos-100.png` con el FOV de primera persona (76°). Las capturas muestran el modelo aislado, sin HUD ni iluminación del mundo.
- Verificación final: compilación Windows y validación editorial correctas (`unity-hands-build.log`); vistas estáticas inspeccionadas. No se ejecutó el juego ni las pruebas de runtime en esta entrega.

- Objetivo: reemplazar las manos cúbicas por anatomía low poly legible y un gesto corto de captura, sin ejecutar el juego por indicación del usuario.
- Entrada: `WorldBuilder.BuildFishingTools` → nuevo parcial de manos → modelo 0; `HarpoonGun` conduce el gesto con el tiempo de alcance existente.
- Estado/componentes: muñecas, palmas, pulgar y cuatro dedos por mano; articulaciones locales y materiales existentes; no se añaden colisiones a las manos.
- Archivos a modificar: `WorldBuilder.Shop`, nuevo `WorldBuilder.Hands`, nuevo `DiverHands`, `HarpoonGun`; mapa, plan, README y resultados.
- Conservar: herramientas 1–3, alcance manual de 1,6 m, recarga de 0,8 s, pesca, inventario y persistencia. Riesgo bajo/medio: orientación de mallas, oclusión y postura de los dedos.
- Validación: compilación de Unity sin abrir el juego; revisión de geometría en editor si es posible. La revisión jugable queda pendiente.

## Entrega 3.3 interrumpida: revisión visual del HUD

El usuario pidió dejar de usar el juego y mejorar las manos. La inspección del HUD quedó incompleta y no se marca como terminada.

- Objetivo: comprobar cuaderno, avisos, marcadores y menús renderizados sin tocar la partida personal.
- Framework/entrada: Unity IMGUI, `DiveHUD.OnGUI` y `DiveHUD.Shop`; datos desde `GameSession.Expedition`, inventario, economía y controlador.
- Componentes/estado: objetivo y destino, interacción observada, aire/profundidad, pausa/tienda/inventario; colores y coordenadas virtuales 1600 × 900 existentes.
- Plataformas: Windows en ventana; revisar 1600 × 900 y 1280 × 720, y conservar proporciones al cambiar el formato de pantalla.
- Archivos candidatos/modificables: HUD y diagnóstico optativo de previsualización; mapa, plan, pruebas y guía de primera expedición.
- Patrón: parciales y herramientas del diagnóstico existente, guardado aislado mediante `--smoke-test`; no añadir dependencias.
- Conservar: precios, vitales, progresión, fauna y guardado v1. Riesgo bajo/medio: solapamientos, texto recortado o coordenadas de clic desajustadas; comprobar capturas y controles reales.

## Entrega activa: validación del primer descenso libre (19 de octubre de 2026)

- Objetivo: cerrar la verificación pendiente del cambio existente y mantener un punto de reanudación breve en `PLAN_MEJORAS.md`.
- Framework/entrada: Unity 6.3 LTS; `SmokeCheck.Start` → pruebas de expedición, rutas y vitales.
- Flujo conectado: `hasPhysicalGate` → mundo/colisiones → `NextWaypoint` y guía; profundidad → `AdvanceVitals` → oxígeno/salud/rescate.
- Estado: progreso persistente v1, inventario y recompensas existentes; la ausencia de losa no desbloquea el segundo puzle.
- Candidatos revisados: sesión, guía, controlador, generador de compuertas, assets de zonas, pruebas y compilador editorial.
- Archivos modificados: diagnósticos `SmokeCheck`, `SmokeCheck.Gates`, `SmokeCheck.Expedition` y `SmokeCheck.Puzzles`; plan, mapa y documentación de rutas/pruebas/primera expedición/README.
- Patrones: pruebas optativas con guardado aislado y movimiento mediante CharacterController; sin dependencias nuevas.
- Conservar: cambios locales previos, precios, arte, guardado personal, escena, reglas de progresión y equilibrio hasta la prueba humana.
- Riesgo medio: confundir acceso físico con progreso o dar por válida una compilación antigua. Validar ejecutable recompilado y registrar resultado real.
- Resultado: compilación/editor correctos, 458 comprobaciones de integración y 12 entre procesos aprobadas. El diagnóstico distingue en curso/fallo/éxito por modo. Paso 3.2 marcado en el plan; pendiente inmediato 3.3 (HUD), luego recorrido y equilibrio humanos. Detalles en `PRUEBAS.md`.

## Primer descenso libre y peligro por consumo de aire

- Objetivo solicitado: retirar toda la barrera entre huiros y naufragio; sustituir el bloqueo físico por consumo de oxígeno rápido fuera de la profundidad segura.
- Entrada/flujo: `DiveZoneDefinition.hasPhysicalGate` → generación de mundo y fauna → marcadores; `DiverController` → consumo de aire → daño por falta de aire → rescate existente.
- Estado: equipo y progreso guardados sin cambiar el formato v1. El abismo conserva su compuerta y los puzles mantienen sus requisitos de progreso.
- Archivos candidatos/modificados: configuración de zona y expedición, generador/editor, controlador, sesión/guía/HUD, diagnósticos de rutas/vitales y documentación.
- Patrón: datos editables, componentes y pruebas existentes; consumo ×8 al sobrepasar el límite, sin daño directo adicional de presión.
- Conservar: shader, precios, mejoras, pesca y rescate con inventario. Riesgo medio: límites de profundidad, retorno y coherencia de indicaciones.
- Validación prevista: cruzar libremente el antiguo centro y laterales sin tesoro, compuerta profunda intacta, consumo dentro/fuera del límite, recuperación al ascender, agotamiento/rescate y guardado.

## Etapa 3: primera expedición guiada

- Objetivo: orientar la primera pesca, venta, compra del tridente, sello, tesoro y regreso; entrega acotada de la etapa 3.
- Framework/entrada: Unity 6.3 LTS, `GameSession` → guía contextual → `DiveHUD` y marcador.
- Componentes conectados: `Economy`, inventario, controlador, puzles y cofres; catálogo como fuente del precio del tridente.
- Estado: objetivos derivados de saldo, pesca, compras y sellos guardados. El regreso tras el primer tesoro es una indicación de la sesión; cargar ya devuelve a la playa.
- Patrones: parciales pequeños, generación procedural, IMGUI y pruebas del ejecutable existentes. Sin dependencias nuevas.
- Candidatos revisados: sesión/persistencia, HUD/tienda, mundo/cabaña/fauna, herramientas, controlador, inventario, mecanismos y diagnóstico.
- Archivos modificados: nuevos `GameSession.Expedition.cs` y `SmokeCheck.Expedition.cs`; sesión/persistencia, HUD/tienda, señalización costera en `WorldBuilder`, entrada de pruebas, opción de compilación aislada en `ProjectSetup` y documentación.
- Conservar: shader del agua, fauna, precios, alcances, oxígeno, reglas de rescate y formato de guardado v1.
- Riesgo medio: orientar hacia un lugar incorrecto o repetir objetivos al cargar. Verificar transiciones, inventario lleno, avance fuera de orden, persistencia y capturas de la interfaz.
- Pendiente: recorrido humano para decidir ajustes de ritmo, precios y aire; no declarar cerrada la etapa sin esa prueba.
- Resultado: compilación aislada y validación del editor correctas; 448 comprobaciones de integración aprobadas (26 nuevas). La captura de pantalla de una ventana oculta resultó negra; revisión visual del HUD pendiente. Detalles en `Docs/PRIMERA_EXPEDICION.md` y `Docs/PRUEBAS.md`.

## Bruma y visibilidad submarina

- Objetivo: desde fuera, mar con tono y turbidez uniformes, sin mancha oscura sobre la fosa; solo la orilla conserva mayor transparencia. Se mantiene la atmósfera submarina existente.
- Framework/entrada: Unity Built-in; `DiverController.UpdateAtmosphere` actualiza niebla exponencial cuadrática, luz y color según profundidad y posición. `Water.shader` suaviza el fondo visto a través de la superficie, sin desenfocar tierra ni HUD.
- Datos: `GameConfig.coastalFogDensity` / `shallowFogDensity` / `deepFogDensity`, editables en `Expedicion.asset`, con valores 0,035 / 0,065 / 0,115. La fosa interpola por profundidad hasta 95 m; la transición radial entre exterior e interior va de 31 a 23 m alrededor del centro del terreno `(0,75)`.
- Mundo conectado: `WorldBuilder` calcula la orilla a partir de la pendiente del terreno y el nivel del agua. Desde arriba, la opacidad pasa de 0,65 junto a la orilla a 0,85 tras 20 m, con tono uniforme, suavizado de cinco muestras y un único GrabPass nombrado. El ajuste intermedio aumenta el desenfoque junto a la orilla (3,5 píxeles a 900p) y lo reduce mar adentro (4,5 píxeles), con una diferencia de turbidez más suave. La máscara radial de la fosa solo cambia el tono visto desde abajo; la superficie submarina mantiene opacidad 0,3 sin desenfoque.
- Configuración conectada: `GraphicsSettings.asset` conserva explícitamente las variantes Exp2, necesarias porque la escena procedural activa la niebla durante el juego y el modo automático puede eliminarlas al compilar.
- Archivos modificados: controlador, configuración, asset de expedición, `WorldBuilder`, `Water.shader`, configuración gráfica, diagnóstico visual y documentación. Conservados: atmósfera del aire, alcance de herramientas, reglas, progreso y guardado.
- Verificación visual: `--smoke-test --water-preview` captura panorama de playa, orilla, costa/fosa desde arriba y sumergido, incluida una pareja a la misma profundidad. No toca el guardado personal. Compilación y revisión de puzles/compuertas mediante el recorrido de integración existente; la dificultad de pesca requiere apreciación jugando.
- Riesgo: coste gráfico del GrabPass y menor visibilidad a distancia; no se midió rendimiento en otras GPU. Sin dependencias nuevas ni cambios de formato de partida.

## Etapa 2: requisitos y compuertas de descenso

- Objetivo: impedir el acceso físico a capas nuevas hasta resolver el sello anterior y recoger su mejora, con requisitos visibles y regreso viable.
- Framework: Unity 6.3 LTS; generación procedural, componentes pequeños, ScriptableObjects e IMGUI existentes.
- Entrada: `GameBootstrap` → `WorldBuilder.Gates` → dos `DiveGate`, conectadas al mecanismo de la capa anterior y al evento `GameSession.ProgressChanged`.
- Datos: `DiveZoneDefinition.entryPosition`, `requiredSafeDepth`, `requiredOxygen`, `barrierWidth` y `returnHint`. Configuración de las tres capas en sus assets y valores iniciales en `ProjectSetup`.
- Flujo: abrir sello → recoger tesoro → aplicar mejora permanente → actualizar acceso y colisiones. Continuar/Nueva partida actualizan las compuertas a partir del progreso existente, sin otra copia de su estado en el archivo de guardado.
- Pantallas/interacciones: `DiveHUD` apunta primero a la escotilla y después al santuario. `DiverController` muestra requisitos al chocar; compuerta, piedras, palanca y cofre consultan las condiciones de la zona. Rótulos distintos desde arriba y desde abajo.
- Mundo: losas de cuatro bloques encajadas en el terreno, abertura central de 8 m y panel móvil. `WorldBuilder.Fish` evita generar fauna dentro de las nuevas losas; conserva las 49 especies y 132 individuos.
- Archivos nuevos: `World/DiveGate.cs`, `World/WorldBuilder.Gates.cs`, `Diagnostics/SmokeCheck.Gates.cs`. Cambios en los componentes/datos enumerados, pruebas existentes y documentación.
- Conservado: precios, orden manos → tridente → arpón, reglas de puzles, rescate, inventario y formato de guardado v1. No se implementan biomas ni tutoriales de etapas posteriores.
- Riesgo medio: accesos físicos y retorno. Pruebas con CharacterController, muestreo de cobertura, perímetros enterrados, ida/vuelta, persistencia y objetos descartados; revisión de capturas. Pendiente recorrido humano y equilibrio de tiempos/oxígeno.

Descripción del recorrido y configuración: `Docs/DESCENSOS.md`.

## Etapa 1: progreso persistente

- Objetivo: cerrar y continuar una expedición coherente, sin repetir compras ni recompensas.
- Framework: Unity 6.3 LTS; componentes actuales, ScriptableObjects e IMGUI, sin dependencias nuevas.
- Entrada: `GameBootstrap.Build` genera el mundo y registra `GameSession.InitializePersistence`; `DiveHUD` ofrece Nueva partida, Continuar y Guardar y volver al menú.
- Flujo: componentes marcan cambios → `GameSession.Persistence` captura una transacción completa → `SaveStore` valida/escribe principal y respaldo → Continuar valida antes de restaurar y devuelve el buzo a la playa.
- Estado conectado: `Inventory`, `Economy`, `DiverController`, `HarpoonGun`, `StoneCircuitPuzzle`, `TreasureChest`, `Pickup`, `SurfaceVehicle`; IDs estables en objetos, zonas, compras y conchas.
- Archivos revisados/modificados: esos componentes, generadores de conchas/arranque, tres assets de zonas, `ProjectSetup`, HUD, pruebas y documentación. Nuevos: `SaveStore`, parciales `GameSession.Persistence`/`SaveValidation` y `SmokeCheck.Persistence`.
- Conservado: inicio con manos, requisito del tridente, precios, fauna, movimiento, geometría de santuarios y reglas de circuitos. No se amplían etapas 2–10.
- Riesgo medio: escritura, archivos incompatibles y consistencia de recompensas. Comprobaciones de respaldo, corrupción y reinicio en procesos separados; pruebas aisladas de la partida personal.
- Límites: una ranura local; el buzo siempre reaparece en la playa; sin migraciones de contenido futuro. Detalles en `Docs/GUARDADO.md`.

## IA de peces y progresión de pesca

- Objetivo: detectar al buzo y escapar; peces intermareales lentos para manos/tridente y peces del mar más rápidos que el nado con aletas.
- Entrada: `GameBootstrap` vincula el buzo y perfiles de comportamiento a `FishAgent` después de generar el mundo.
- Datos: dos `FishBehaviorProfile` en `GameConfig`; selección por `FishSpeciesDefinition.habitatBand` (0 = orilla).
- Estado: patrulla, huida con memoria breve, regreso gradual al hábitat; respetar pausa, límites de profundidad y obstáculos. Conservar captura atómica y reposición.
- Cambios previstos: IA, configuración/editor, descripción de pesca y pruebas de persecución real, alcance del arpón, bloqueo visual, pausa y límites del hábitat.
- Riesgo medio: una fuga no debe atravesar roca, salir del agua o volver a la posición inicial durante la persecución. No cambiar precios, compras, fauna ni puzles.
- Implementado: `PecesOrilla.asset` (huida a 1,8 m/s) y `PecesMar.asset` (16 m/s); visión a 3,5/12 m, memoria de alerta e histéresis. `FishAgent.Navigation` valida profundidad, terreno y obstáculos mediante consultas físicas. `SmokeCheck.FishAI` prueba persecuciones a 6 y 12,15 m/s, captura manual/arpón, alcance del tridente, paredes, pausa y regreso gradual.

## Mejora de puzles: mosaicos de piedras giratorias

- Sustituir la repetición de OLA/LUNA/SOL por canales tallados en piedras: 6, 9 y 12 piezas. Girar con E, conectar toda la corriente y accionar una palanca. Reinicio opcional por tablero.
- Datos: `StonePuzzleDefinition` por zona. Lógica: `StoneCircuitPuzzle`; interacción: `RuneStone` y `StonePuzzleLever`; aspecto: `WorldBuilder.Puzzles` y `StonePuzzleView`.
- Conservar pesca, tienda, fauna, progreso por niveles y recompensa única. Los campos de secuencia quedan como datos heredados fuera de los nuevos tableros.
- Validar rutas, giros, conexiones, mezcla, reinicio, bloqueo entre niveles, interacción física y cofres con mochila llena.
- Resultado: tres circuitos jugables (6/9/12 piedras), compilación Windows correcta y 342 comprobaciones aprobadas. Las 27 piedras y tres palancas se comprobaron por raycast; revisadas capturas de los tableros bajo el agua. Fichas y guía de ampliación en `Docs/PUZLES.md`.

## Fauna del documento aportado

- Objetivo: 49 modelos low poly individuales, reutilizables e integrados en pesca, inventario y compraventa.
- Fuente de alcance: documento DOCX del usuario, leído como lista de especies y rangos aproximados; no contiene imágenes.
- Datos: `FishSpeciesDefinition` vincula especie, taxón, banda real, profundidad jugable, modelo e ítem vendible.
- Generación: recetas editoriales → mallas facetadas distintas → assets Mesh, material y prefab por especie; galería para inspección.
- Mundo: `WorldBuilder.Fish.cs` reemplaza el jurel genérico por 132 individuos en seis bandas de profundidad comprimidas a la fosa existente.
- Sistemas conectados: `FishAgent`, `WorldBuilder`, inventario, `Economy`, HUD de identificación y tienda multiespecie.
- Preservar: manos → tridente → arpón, cabaña, vehículos, puzles, tesoros y precios del equipo.
- Riesgo: medio; comprobar las 49 referencias, geometrías, profundidad, captura y venta de especies distintas, sin vender conchas/tesoros.
- Resultado: 49 prefabs, mallas y materiales guardados; `FishCatalogBuilder` valida y conserva el catálogo ampliado; `SmokeCheck.Fish` verifica hábitats y transacciones y renderiza 49 vistas. Compilación correcta y 278 comprobaciones de integración aprobadas. `Docs/FAUNA.md` explica reutilización y ampliación.

## Corrección de progresión: manos → tridente → arpón

- Entrada: `HarpoonGun` y modelos de `WorldBuilder.Shop`; inicio sin herramientas compradas.
- Alcance: captura manual a corta distancia, tridente como primera herramienta, bloqueo de arpón/red hasta comprar tridente, catálogo y controles coherentes.
- Archivos afectados: pesca, economía, tienda, generador, catálogo existente, pruebas y documentación.
- Patrones conservados: equipo de sesión separado de inventario, catálogo editable y detección física que respeta obstáculos.
- Riesgo: medio; verificar manos sin alcance de arpón, captura cercana, requisitos con saldo suficiente y todos los cambios de herramienta.

## Ampliación: cabaña, tienda y equipo

- Objetivo: convertir la caseta en cabaña de caleta chilena; vender peces y comprar siete mejoras o herramientas utilizables.
- Entrada: `WorldBuilder.BuildCoast` → `ShopCounter` → `GameSession` / `DiveHUD`.
- Datos: nuevo `ShopCatalog` editable, saldo y equipo de sesión en `Economy`; inventario retira únicamente peces vendidos.
- Sistemas afectados: pesca, oxígeno, velocidad de nado, modelos de herramientas y vehículos de superficie.
- Patrón conservado: componentes pequeños, generación procedural y ScriptableObjects; sin paquetes nuevos.
- Archivos candidatos revisados: WorldBuilder, GameSession, DiverController, HarpoonGun, FishAgent, Inventory, DiveHUD, ProjectSetup y SmokeCheck.
- Cambios: catálogo y compras, cabaña, herramientas alternativas, vehículos, HUD, documentación y pruebas de transacciones.
- Evitar: sobrescribir objetos, secuencias y ajustes existentes de la expedición; conservar la escena.
- Riesgo: medio; comprobar saldo insuficiente, duplicados, venta exacta, acumulación de mejoras y embarque/desembarque.

### Conexiones finales de la tienda

`ShopCounter` abre `GameSession.ShopOpen` → `DiveHUD.Shop` consulta `Tienda.asset` → `Economy` vende mediante `Inventory.TryRemove` y registra compras únicas.

- `DiverController` aplica aletas y suma la bombona a la capacidad base de cada tesoro.
- `HarpoonGun` selecciona cuatro modelos: manos iniciales, tridente, arpón y red. La economía exige tridente antes del arpón o la red.
- `FishAgent` oculta una captura y la repone después de 25 s; impide recompensas duplicadas antes de reaparecer.
- `SurfaceVehicle` comparte navegación para bote/moto, con propiedad, entrega, colisiones, pausa y salida segura.
- `WorldBuilder.Shop` construye cabaña, mostrador, vendedor, herramientas y vehículos; `ProjectSetup` añade el catálogo si falta sin sustituir configuraciones ya existentes.
- `SmokeCheck` amplía la integración para comprobar venta, saldo insuficiente, compras duplicadas, equipo, captura con herramientas, reposición, navegación y rescate.

- Objetivo: prototipo ampliable de exploración submarina low poly, en primera persona, inspirado en la costa chilena.
- Framework detectado: carpeta vacía; Unity 6.3 LTS (6000.3.26f1) instalado.
- Punto de entrada: `Assets/LaFosa/Scenes/LaFosa.unity` → `GameBootstrap`.
- Flujo esperado: playa → bucear → resolver secuencias → abrir tesoros → mejorar equipo → descender; pesca opcional con arpón.
- Componentes: mundo procedural, controlador de buzo, interacción, HUD, peces, puzles y cofres.
- Modelos: `ItemDefinition`, `DiveZoneDefinition`, `GameConfig` (ScriptableObjects); inventario con capacidad y pilas.
- Estado: sesión local; oxígeno, salud, profundidad, equipo, inventario y progreso de puzles.
- Patrones existentes: ninguno; componentes separados y datos editables, sin assets externos.
- Archivos revisados: directorio inicial vacío e instalación local de Unity.
- Archivos a modificar: Assets/LaFosa, Packages, ProjectSettings y documentación.
- Archivos evitados: instalaciones de Unity y otros proyectos.
- Riesgo: medio; nueva base solicitada, generación reproducible y comprobación mediante Unity en batch.

## Estructura implementada

`LaFosa.unity` → `GameBootstrap` → `WorldBuilder` + `GameSession` + buzo + `DiveHUD`.

- `DiverController` controla caminar, nadar, cámara, oxígeno, salud, presión, luz e interacción por raycast.
- `HarpoonGun` detecta impactos y `FishAgent` entrega la captura mediante `Inventory.TryAdd`.
- `RuneStone` gira piezas de `StoneCircuitPuzzle`; `StonePuzzleLever` valida o reinicia; `TreasureChest` entrega el objeto y `GameSession` aplica mejoras y progreso.
- `GameConfig` referencia objetos y zonas como ScriptableObjects. Las zonas se editan sin modificar la lógica de puzles.
- `ProjectSetup` prepara la escena, valida reglas y compila para Windows.
- `SmokeCheck`, activado únicamente con `--smoke-test`, verifica el bucle en el ejecutable y exporta capturas de cámara.
- Shaders propios para terreno facetado, agua y rótulos con oclusión por geometría. Renderizador integrado.

La escena, sus referencias y todos los archivos `.meta` están generados por Unity. `Library`, logs y compilaciones se excluyen de Git.
