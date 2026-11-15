# La Fosa · plan de mejoras

## Reanudar aquí — 14 de noviembre de 2026

**Objetivo activo:** desarrollar una ciudad comercial: vender pesca y minerales, comprar herramientas en tiendas distintas y pagar dinero/materiales para ampliar el muelle, automatizar pesca y construir una base con viajes rápidos sobre la fosa de 650 m. Petición vigente del usuario: quitar los puzles. El límite del descenso es el aire, nunca una pared ni un sello.

**Última entrega: 5a terminada técnicamente.** Ballesta submarina fabricable en Marea → FABRICAR EQUIPO, después del arpón: $280 + 8 cobre + 10 hierro. Tecla 5, 60 m, recarga 2 s y mira manteniendo clic derecho. Permanente, sin munición consumible; conserva orden de trajes, guardado y Develop. Costes/uso provisionales, pendientes de prueba humana. Etapa 5 completa sigue abierta; etapa 4 técnica, 8b, C1–C5 y E1–E4 conservadas. `Builds/Windows/La Fosa.exe` actualizado.

**Evidencia:** `unity-crossbow-final.log`, salida 0: 39 comprobaciones nuevas de ballesta; pasan 31 recuperación, 28 preparación, 49 base, 39 bodega, 78 ciudad, 40 economía, 16 Develop, 18 amarre, 71 fosa, 20 informe y 11 señales. Pruebas con física de editor y guardados temporales, compilación Windows; sin Play Mode ni jugador. Detalles en `Docs/ECONOMIA_CRAFTING.md` y `Docs/PRUEBAS.md`.

**Siguiente implementación:** acotar 5b, nueva receta/material con función de exploración distinta de la pesca. No hay herramienta ni material decididos todavía: definir utilidad y forma de obtenerlo antes de editar, evitando repetir la ballesta o bloquear el descenso. No marcar toda la etapa 5 por una receta. Mantener bombona permanente y preparación gratuita; no añadir combustible ni consumibles por inferencia.

**Lectura mínima para la próxima fase:** este resumen + `Docs/ECONOMIA_CRAFTING.md` (incluye 5a) + sección de herramientas de `Docs/CONTEXTO_JUEGO.md`. Código inicial: `CraftingRecipe.cs`, `Economy.Crafting.cs`, `EconomyProgressionSetup.cs`; ampliar al sistema de la nueva utilidad una vez acotada. Para tocar ballesta: `HarpoonGun`, `CrossbowChecks`, `GameSession.SaveValidation`. No releer ciudad/barcos ni logs completos. Cambios de 8b, 4.3, 4.4 y 5a sin commit; conservarlos.

**Revisión humana pendiente:** C6/E5, etapa 4/base y 5a: recorrido, legibilidad/scroll, E/B/Esc, preparación, recuperación en astillero, capacidad/balance y continuidad al reiniciar el juego. Ballesta: comodidad de mira, utilidad a distancia frente al arpón y coste; ficha en ECONOMIA_CRAFTING. No marcarla completada con pruebas de editor ni vistas estáticas.

**Uso del juego:** abrirlo solo cuando el usuario lo pida; no confundir abrir con probar. Esta entrega se comprobó en editor, sin Play Mode. No hay nueva evaluación humana del balance.

- [x] C1 · Ciudad con plaza, calles, casas y cuatro locales: pesca, minería, buceo y astillero. Cada local ofrece sus productos; guía actualizada.
- [x] C2 · Herramientas avanzadas y obras con dinero + materiales; ventas de minerales; cinco obras únicas y secuenciales con costes completos.
- [x] C3 · Muelle ampliable en dos tramos de 12 m; dos redes automáticas, 1 pez/min activo y depósito de 10 por puesto; E recoge sin pérdida por mochila llena.
- [x] C4 · Base junto a la entrada de la fosa, enlace gratis ciudad/base y descensor a cotas exploradas con equipo/aire suficientes. Llegadas comprobadas y eje libre.
- [x] C5 · Guardado compatible con partidas anteriores; obras/stock/tiempo/exploración persistentes; Develop aislado y botón de minerales; pruebas y compilación Windows.
- [ ] C6 · Recorrido humano de la ciudad, precios, producción, accesibilidad en movimiento y viajes; vistas estáticas no sustituyen jugar.
- [x] E1 · Retirar puzles, santuarios y cofres de la generación del mundo. Conservar ruinas del naufragio, terreno y descenso libre.
- [x] E2 · Pico comprable ($45), 35 depósitos de cobre/hierro/cristal, extracción con E, bloqueo por distancia/obstáculos/mochila llena y regeneración persistente de 180 s. Depósitos agotados oscurecidos.
- [x] E3 · Taller FABRICAR, trasladado a Marea · Buceo en C1. Tres mejoras de equipo por dinero y minerales; requisitos visibles, orden de mejoras, costes completos y sin fabricación duplicada. Guía y Develop adaptados a minería.
- [x] E4 · Guardado v2 de materiales, mejoras y regeneración; carga v1 convierte mejoras ganadas sin repetirlas. Preserva economía, inventario, vehículos y amarre. Pruebas Develop no sobrescriben la partida normal.
- [ ] E5 · Recorrido humano completo, lectura de vetas/taller, guardado/carga manual y medición de ingresos, viajes y aire. Ajustar valores después de medir.
- [x] 4.1 · Lancha de caleta reutiliza la embarcación comprable.
- [x] 4.2a · Amarre sobre la fosa, tecla G, comprobación de obstáculos y persistencia. Verificación humana pendiente.
- [x] 4.2b · Bodega: 24 espacios, B a bordo, transferir pesca/minerales por unidad/pila, límites visibles, guardado compatible y 39 comprobaciones sin pérdidas/duplicaciones. Revisión visual y jugable pendiente.
- [x] 4.3 · B desde puesto de conducción: bodega y preparación gratuita de aire/salud. Señal física, controles de propiedad/asiento/superficie, 28 comprobaciones, Windows y vista estática; revisión humana pendiente.
- [x] 4.4 · Recuperación gratuita provisional en astillero, llegada libre, misma lancha/carga/propiedad y amarre soltado. 31 comprobaciones de continuidad y colisiones; Windows actualizado. Revisión humana pendiente.
- [x] 5a · Ballesta fabricable tras arpón, mira de aumento, 60 m / 2 s, costes completos, guardado y Develop; 39 comprobaciones y Windows. Revisión humana pendiente.
- [ ] 5 · Ampliar fabricación: 5a entregada; faltan nuevos materiales/recetas y funciones de exploración. Acotar 5b antes de editar. La antigua etapa de nuevos puzles queda cancelada.
- [ ] 6 · Biomas, recursos y fauna por profundidad, rutas y referencias ambientales. Sin puzles obligatorios.
- [ ] 7 · Fauna fantástica y peligro legible; evasión antes de daño y herramientas con funciones distintas.
- [x] 8a · Base sobre la fosa y conexiones a zonas exploradas, entregadas en C4.
- [x] 8b · Estación física en cuarta obra, almacén de 36 espacios, transferencias y preparación gratuita de aire/salud; guardado y Develop. 49 comprobaciones, Windows y vista estática; prueba humana pendiente.
- [ ] 9 · Exploradores contratados para apoyo económico en zonas conocidas, sin sustituir la exploración personal.
- [ ] 10 · Equilibrio, rendimiento, sonido y opciones; comprobar la expedición completa y sus guardados.

## Reglas para continuar

Leer este resumen y el documento del paso activo. Terminar una entrega acotada, comprobarla, marcar `[x]`, registrar evidencia y actualizar el siguiente paso. Conservar pendientes las pruebas humanas no ejecutadas. No reintroducir puzles o barreras de progresión salvo nueva petición explícita.

Los valores de recetas y regeneración son provisionales. La referencia `fosa mapa.png` conserva cinco umbrales de presión/consumo; la geometría profunda no equivale a cinco biomas terminados.

La evaluación de las antiguas etapas 1–3 se sustituye por el recorrido económico E5: no exige resolver un contenido que el usuario retiró. Las prestaciones previas de manos, HUD, pesca, presión, guardado y Develop se conservan.

## Referencias

- `Docs/CIUDAD_Y_MUELLE.md`: comercios, obras, pesca automática y transporte.
- `Docs/BODEGA_LANCHA.md`: entrega 4.2b, decisiones, archivos clave y prueba humana pendiente.
- `Docs/BASE_Y_SUMINISTROS.md`: entrega 8b, criterio de preparación, mapa mínimo y comprobaciones.
- `Docs/ECONOMIA_CRAFTING.md`: bucle, recursos, recetas y límites.
- `Docs/PRIMERA_EXPEDICION.md`: ficha humana vigente.
- `Docs/GUARDADO.md`: compatibilidad v1 → v2 y aislamiento de pruebas.
- `Docs/PRUEBAS.md` y `Docs/MAPA.md`: evidencia y dependencias.
- `Docs/PLAN_ANTERIOR_PUZLES.md`: historial del plan anterior; sus propuestas de puzles ya no son instrucciones vigentes.
