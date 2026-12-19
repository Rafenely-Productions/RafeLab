# Regla de Gates de Autonomía y Circuit Breaker — RafeStudios

Esta regla define los criterios objetivos que todo agente debe cumplir para avanzar entre fases de `docs/PLAN.md` y el protocolo obligatorio ante bloqueos repetitivos.

---

## 1. Definition of Done (DoD) por fase

Ninguna fase puede marcarse como completada ni avanzar a la siguiente hasta cumplir **todos** los criterios siguientes:

1. **Compilación estricta en `Release`:**
   ```bash
   dotnet build --configuration Release -warnaserror
   ```
   - Resultado requerido: **0 errores y 0 warnings**.
2. **Ejecución de pruebas y cobertura:**
   ```bash
   dotnet test --configuration Release --collect:"XPlat Code Coverage" --results-directory TestResults
   ```
   - Resultado requerido: **0 pruebas fallidas**, **0 warnings** y sin pruebas deshabilitadas/omitidas (`Skip`) para ocultar fallos.
   - `ArchitectureTests` debe ejecutarse y pasar desde la **Fase 1**.
   - La cobertura de líneas y ramas debe cumplir (o no degradar) el umbral fijado en `docs/PLAN.md`.
3. **Verificación de fronteras y estándares:**
   - Cumplimiento total de `.agent/rules/architecture-base.md` (0 NuGet en `Core`/`Contracts`, `Result`/`Result<T>`, `AsNoTracking()` en lecturas EF Core, XML docs en APIs públicas, `Rafenely.UI.Foundation` sin Bootstrap ni `MainLayout` propio en apps MAUI).
4. **Higiene del repositorio:**
   - `git status` libre de archivos basura, logs temporales o artefactos sin ignorar.
   - Sin placeholders de plantilla sin resolver ni `TODO` bloqueantes no registrados.

## 2. Checkpoints de commit por fase

El avance autónomo se persiste mediante checkpoints inmutables:

1. Al cerrar una fase en verde (DoD 100% verificado), se realiza un **commit atómico** en la rama de trabajo usando Conventional Commits (ver `.agent/rules/git-workflow.md`).
2. Inmediatamente después, se actualiza `.agent/state/progress.json` con:
   - `currentPhase` actualizado.
   - `lastGreenCommit` con el SHA completo o abreviado (mínimo 7 caracteres) del último commit verde.
   - `phases[]` registrando estado (`completed`), fecha/hora UTC y commit de la fase.
   - `metrics` actualizadas con el conteo real de pruebas (`testsTotal`, `testsPassed`, `testsFailed`, `testsSkipped`), cobertura (`lineCoveragePercent`, `branchCoveragePercent`) y `releaseWarnings: 0`.
   - `circuitBreaker.consecutiveSameErrorCount` reiniciado a `0` y `lastErrorSignature: null`.
3. Si se requiere retomar una sesión interrumpida, el Orchestrator parte del último `lastGreenCommit` registrado en `.agent/state/progress.json`.

## 3. Circuit Breaker (Límite de reintentos ante el mismo error)

Para evitar ciclos infinitos, degradación de contexto y cambios especulativos:

- **Umbral estricto:** `2` ocurrencias consecutivas del **mismo error** (misma firma de error de compilación, mismo test fallando por la misma causa raíz o mismo fallo de entorno/herramienta).

### Procedimiento obligatorio cuando ocurre un error

1. **Ocurrencia 1:**
   - Analiza la causa raíz, registra internamente la firma del error y aplica una corrección dirigida y verificable.
   - Incrementa `circuitBreaker.consecutiveSameErrorCount` a `1` y guarda `lastErrorSignature`.
2. **Ocurrencia 2 (mismo error repetido de forma consecutiva):**
   - **DETENTE INMEDIATAMENTE.** Prohibido intentar una tercera iteración o aplicar hacks/parches para silenciar el fallo.
   - Actualiza `.agent/state/progress.json`:
     - `status`: `"blocked"`
     - `circuitBreaker.consecutiveSameErrorCount`: `2`
     - `circuitBreaker.lastErrorSignature`: `"<firma exacta del error>"`
     - Agrega un registro al arreglo `blockers[]` con:
       ```json
       {
         "phase": 2,
         "timestamp": "YYYY-MM-DDTHH:MM:SSZ",
         "errorSignature": "<código o mensaje resumido>",
         "attempts": [
           "Intento 1: <qué se intentó y qué resultado produjo>",
           "Intento 2: <qué se intentó y por qué persistió el error>"
         ],
         "affectedFiles": ["src/..."],
         "recommendedAction": "<decisión técnica o intervención requerida del desarrollador>"
       }
       ```
   - Reporta el bloqueo al desarrollador de forma clara y concisa indicando: fase afectada, causa observada, los 2 intentos fallidos y las opciones concretas para desbloquearlo.

## 4. Condiciones adicionales de parada inmediata

Detente y escala al desarrollador sin esperar al Circuit Breaker si:

- `docs/SPEC.md` o `docs/PLAN.md` no están en `STATUS: APPROVED`.
- Se detecta una ambigüedad de negocio o cambio de alcance no cubierto por `docs/SPEC.md`.
- Se requiere agregar una dependencia NuGet nueva no autorizada en el plan o modificar una frontera arquitectónica.
- Faltan credenciales, permisos de red o un repositorio hermano esperado (por ejemplo `../Rafenely.UI.Foundation`).
