# Plan de Implementación por Fases — RafeLab

- **STATUS:** `STATUS: DRAFT` *(Valores válidos: `STATUS: DRAFT` | `STATUS: APPROVED`. Ningún agente puede iniciar la Fase 2 ni escribir lógica de módulos hasta que `docs/SPEC.md` y este archivo tengan `STATUS: APPROVED`.)*
- **Proyecto:** `RafeLab`
- **Arquetipo:** `maui-clean-app`
- **Especificación asociada:** [docs/SPEC.md](./SPEC.md)
- **Fecha de creación:** `2026-12-19`
- **Rama prevista para implementación post-aprobación:** `feat/space-arcade-and-bridge-sandbox` (ramas cortas `feat/*` por fase o bloque aprobado)

---

## Reglas de ejecución y gates globales

1. **Compuerta humana obligatoria:** Tras el bootstrap inicial de la Fase 1 en `main`, toda fase posterior (`Fase 2` a `Fase 4`) permanece bloqueada hasta aprobación humana (`STATUS: APPROVED`) y debe ejecutarse estrictamente en ramas `feat/*` con Pull Request hacia `main`.
2. **Gates obligatorios de cierre por fase:**
   - Compilación Linux-compatible en `Release -warnaserror` (0 errores, 0 warnings):
     - `dotnet build src/RafeLab.Core/RafeLab.Core.csproj --configuration Release -warnaserror`
     - `dotnet build src/RafeLab.Client/RafeLab.Client.csproj --configuration Release -warnaserror`
     - `dotnet build tests/RafeLab.Tests/RafeLab.Tests.csproj --configuration Release -warnaserror`
     - `dotnet build tests/RafeLab.ArchitectureTests/RafeLab.ArchitectureTests.csproj --configuration Release -warnaserror`
   - Pruebas y cobertura (`0` fallos, `0` omitidas):
     - `dotnet test tests/RafeLab.Tests/RafeLab.Tests.csproj --configuration Release --no-build --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults --collect:"XPlat Code Coverage"`
     - `dotnet test tests/RafeLab.ArchitectureTests/RafeLab.ArchitectureTests.csproj --configuration Release --no-build --collect:"XPlat Code Coverage"`
   - Compilación completa macOS (`dotnet build RafeLab.sln --configuration Release -warnaserror`).
   - Cobertura objetivo a partir de Fase 2: **≥ 85% líneas en `RafeLab.Core`** y **≥ 80% global en proyectos `net11.0`** sin regresiones.
3. **Checkpoints y Circuit Breaker:** Un commit atómico (Conventional Commits) por fase cerrada en verde y actualización inmediata de `.agent/state/progress.json`. Detención obligatoria si el mismo error ocurre 2 veces consecutivas.

---

## Fase 1: Scaffolding .NET 11, Rafenely.UI.Foundation, CI con cobertura y ArchitectureTests

**Objetivo:** Establecer el monorepo base de `RafeLab` sobre `.NET 11`, la integración limpia con `Rafenely.UI.Foundation`, el soporte de canales/slots (`Stable` vs `Dev`) en el host MAUI, el workflow de CI en `ubuntu-latest` y las pruebas de arquitectura y humo en verde.

### Tareas y entregables
- [x] Redactar `docs/SPEC.md`, `docs/PLAN.md` en `STATUS: DRAFT` y actualizar `.agent/state/progress.json` en estado `WaitingApproval`.
- [x] Crear `src/RafeLab.Core` (`net11.0`, 0 paquetes NuGet, 0 referencias de proyecto) con `Common/ResultError.cs`, `Common/Result.cs` (`Result` / `Result<T>`) y abstracciones de canal/build (`BuildInfo/AppChannel.cs`, `BuildInfo/IAppBuildInfo.cs`, `BuildInfo/AppBuildInfo.cs`).
- [x] Crear `src/RafeLab.Client` (`net11.0`, `razorclasslib`, 0 referencias a `Microsoft.Maui.*`) referenciando únicamente `RafeLab.Core` y `Rafenely.UI.Foundation` por ruta relativa, con páginas cascarón (`/`, `/arcade`, `/sandbox`) estilizadas con `rafenely-tokens.css` y registro limpio sobre `AddRafenelyUI()`.
- [x] Crear `src/RafeLab.App` (`maui-blazor`, `net11.0-maccatalyst` por defecto, `net11.0-windows10.0.19041.0` condicional en Windows y `net11.0-android` opt-in con `-p:IncludeAndroidTarget=true`) sin plantillas demo ni Bootstrap, con propiedad MSBuild `-p:RafeChannel=dev|stable` para `ApplicationId` y `ApplicationTitle`, conectado en `MauiProgram.cs`.
- [x] Crear `tests/RafeLab.ArchitectureTests` preservando y adaptando `ArchitectureTests.cs` (0 externos en `Core`, 0 `Microsoft.Maui.*` en `Client`, permiso explícito a `netstandard` de Coverlet, 0 `MainLayout.razor`/Bootstrap, targets MAUI válidos).
- [x] Crear `tests/RafeLab.Tests` (`xUnit`, `NSubstitute`, `bUnit`, `coverlet.collector`) con pruebas base de `Core` y prueba `bUnit` validando el renderizado del cascarón de `RafeLab.Client` sobre `Rafenely.UI.Foundation`.
- [x] Crear soluciones `RafeLab.sln` y `RafeLab.CI.slnx`, alinear `.github/workflows/ci.yml` (`build-and-test` en `ubuntu-latest` con `.trx`, `XPlat Code Coverage` y `$GITHUB_STEP_SUMMARY`) y verificar higiene (`.gitignore`, `.antigravityignore`, sin archivos temporales ni dummy).

### Gates de salida
- [x] Compilación Linux-equivalente de los 4 proyectos `net11.0` en `Release -warnaserror`.
- [x] `RafeLab.Tests` y `RafeLab.ArchitectureTests` en verde con `--collect:"XPlat Code Coverage"`.
- [x] Compilación completa en macOS (`dotnet build RafeLab.sln --configuration Release -warnaserror`).
- [x] Commit inicial en `main`: `chore: initialize RafeLab solution scaffolding, SPEC and PLAN from blueprints`.

---

## Fase 2: Motor puro de RafeLab.SpaceArcade en RafeLab.Core

**Objetivo:** Implementar el núcleo determinista de juego estilo *Space Invaders* dentro de `src/RafeLab.Core` con 0 dependencias externas y cobertura unitaria exhaustiva.

### Tareas y entregables
- [ ] Modelar tipos inmutables de dominio en `src/RafeLab.Core/SpaceArcade/` (`GridSize`, `GridPosition`, `GameStatus`, `ArcadeInput`, `PlayerShip`, `Invader`, `Projectile`, `SpaceArcadeConfig`, `SpaceArcadeSnapshot`) con documentación XML completa.
- [ ] Implementar `SpaceArcadeEngine` con simulación determinista por pasos (`Step(ArcadeInput input)`): movimiento de nave con límites de grilla, disparo con *cooldown*, avance y descenso de formación de invasores por oleadas, detección de colisiones proyectil-invasor e invasor-base, puntuación, vidas y transiciones de estado (`Ready`, `Playing`, `Paused`, `GameOver`, `Victory`).
- [ ] Modelar validaciones de configuración y transiciones inválidas exclusivamente mediante `Result` / `Result<T>` sin excepciones de flujo de negocio.
- [ ] Añadir suite de pruebas unitarias `xUnit` en `tests/RafeLab.Tests/SpaceArcade/` cubriendo movimiento, bordes, colisiones, incremento de oleadas, pérdida de vidas, pausa/reanudación, reinicio y errores `Result`.

### Gates de salida
- [ ] `dotnet build` de los proyectos Linux-compatibles y `RafeLab.sln` en `Release -warnaserror` (0 warnings).
- [ ] `RafeLab.Tests` y `RafeLab.ArchitectureTests` al 100% en verde, manteniendo 0 paquetes NuGet en `RafeLab.Core` y ≥ 85% de cobertura de líneas en `RafeLab.Core`.
- [ ] Checkpoint de commit en rama `feat/space-arcade-engine`: `feat(core): implement deterministic SpaceArcade engine and unit tests`.

---

## Fase 3: UI jugable de RafeLab.SpaceArcade en RafeLab.Client

**Objetivo:** Construir la experiencia jugable completa de `RafeLab.SpaceArcade` en `src/RafeLab.Client` (`/arcade`), validando responsividad portrait/landscape, *Vibe Packs*, tokens de `Rafenely.UI.Foundation` y audio sintetizado con Web Audio API.

### Tareas y entregables
- [ ] Crear contrato `IArcadeAudioService` y adaptador JS interop (`wwwroot/js/arcade-audio.js`) para sintetizar efectos retro (disparo, impacto, avance de oleada, fin de partida) con Web Audio API y soporte de silencio/fallback seguro.
- [ ] Definir soporte de *Vibe Packs* (paletas y variantes visuales montadas sobre variables CSS de `rafenely-tokens.css` sin romper modo `dark`/`light` ni agregar Bootstrap).
- [ ] Implementar la página `/arcade` y componentes modulares del tablero, HUD (puntaje, oleada, vidas, estado, selector de *Vibe Pack*, botón mute) y controles duales (teclado y botonera táctil responsiva adaptada a orientación vertical y horizontal).
- [ ] Añadir pruebas de componentes `bUnit` + `NSubstitute` en `tests/RafeLab.Tests/Client/SpaceArcade/` verificando renderizado inicial, arranque/pausa/reinicio, disparo e interacción táctil/teclado, cambio de *Vibe Pack* e invocaciones de `IArcadeAudioService`.

### Gates de salida
- [ ] Compilación Linux-equivalente y `RafeLab.sln` en `Release -warnaserror` (0 warnings).
- [ ] `RafeLab.Tests` (`xUnit` + `bUnit`) y `RafeLab.ArchitectureTests` (0 `Microsoft.Maui.*` en `Client`, 0 Bootstrap/`MainLayout.razor`) al 100% en verde.
- [ ] Checkpoint de commit en rama `feat/space-arcade-ui`: `feat(client): build responsive SpaceArcade UI with Vibe Packs and Web Audio`.

---

## Fase 4: Módulo RafeLab.BridgeSandbox

**Objetivo:** Implementar el módulo de diagnóstico **Self-Update & Version Slots** (`/sandbox`) para inspeccionar canales `Stable` vs `Dev`, validar metadatos de build, ejecutar sondas de conectividad y verificar flujos de actualización y *rollback*.

### Tareas y entregables
- [ ] Definir en `src/RafeLab.Core/BridgeSandbox/` los contratos y modelos de diagnóstico (`ConnectivityProbeResult`, `UpdateSlotStatus`, `RollbackAssessment`, `IConnectivityProbe`, `IBridgeDiagnosticsService`) con manejo explícito de fallos vía `Result<T>` y `CancellationToken`.
- [ ] Implementar el lector/evaluador de canal y *Version Slots* (`Stable` vs `Dev`) contrastando `IAppBuildInfo` (inyectado desde MSBuild en `RafeLab.App` y con valor por defecto seguro en pruebas) frente a políticas de aislamiento y *rollback*.
- [ ] Implementar la pantalla interactiva `/sandbox` en `src/RafeLab.Client` usando exclusivamente tokens de `Rafenely.UI.Foundation` y `IAppFeedbackService` (toasts) para mostrar versión/canal activo, `ApplicationId`, pruebas de conectividad configurables y diagnóstico de *Self-Update* / *rollback*.
- [ ] Añadir pruebas unitarias (`xUnit` + `NSubstitute`) y pruebas de componentes (`bUnit`) en `tests/RafeLab.Tests/BridgeSandbox/` verificando los escenarios `Stable` vs `Dev`, fallos de conectividad, validaciones de endpoint y flujos de *rollback*.
- [ ] Ejecutar auditoría independiente (`04-reviewer.md`) sobre `main..HEAD` y preparar Pull Request completando `.github/pull_request_template.md`.

### Gates de salida
- [ ] Compilación Linux-equivalente y `RafeLab.sln` en `Release -warnaserror` (0 warnings), además de validación MSBuild de canal `-p:RafeChannel=dev` vs `-p:RafeChannel=stable`.
- [ ] Suite completa (`RafeLab.Tests` + `RafeLab.ArchitectureTests`) al 100% en verde con cobertura ≥ 85% en `RafeLab.Core` y ≥ 80% global en `net11.0`.
- [ ] Checkpoint de commit en rama `feat/bridge-sandbox`: `feat(sandbox): add BridgeSandbox diagnostics for version slots and rollback`.

---

## Trazabilidad SPEC -> Fases

| Requisito (`SPEC.md`) | Fase | Verificación |
| :--- | :--- | :--- |
| RF-01 (Shell y navegación `Rafenely.UI.Foundation`) | Fase 1 | `bUnit` + `ArchitectureTests` |
| RF-02 (`Result`/`Result<T>`, `AppChannel`, `IAppBuildInfo`) | Fase 1 | `xUnit` + `ArchitectureTests` |
| RF-05 (Version Slots MSBuild `-p:RafeChannel=dev\|stable`) | Fase 1 / Fase 4 | Compilación MAUI + `xUnit` |
| RF-03 (Motor determinista `SpaceArcade`) | Fase 2 | `xUnit` + cobertura `Core` |
| RF-04 (UI jugable, responsive, *Vibe Packs*, Web Audio) | Fase 3 | `bUnit` + `NSubstitute` |
| RF-06 (Diagnóstico `BridgeSandbox`, conectividad y *rollback*) | Fase 4 | `xUnit` + `bUnit` |
| Fronteras Clean Architecture y 0 NuGet en `Core` | Fase 1 (y todas) | `ArchitectureTests.cs` |

## Aprobación

- [ ] Plan revisado por el desarrollador.
- [ ] Encabezado actualizado manualmente a `STATUS: APPROVED`.
