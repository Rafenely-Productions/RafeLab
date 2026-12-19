# AGENTS.md — RafeLab

Instrucciones operativas obligatorias para agentes que trabajen en **`RafeLab`** (arquetipo `maui-clean-app`, `.NET 11`).

## 1. Fuentes de verdad obligatorias

Antes de planificar, escribir código o revisar cambios, lee siempre:

- `.agent/rules/architecture-base.md`
- `.agent/rules/git-workflow.md`
- `.agent/rules/autonomy-gates.md`
- `docs/SPEC.md`
- `docs/PLAN.md`
- `.agent/state/progress.json`

## 2. Separación estricta de roles

Los prompts de rol están disponibles localmente en `.agent/roles/`:

1. `.agent/roles/01-architect-planner.md` — Discute alcance y redacta `docs/SPEC.md` y `docs/PLAN.md` en `STATUS: DRAFT`. **Prohibido escribir código hasta `STATUS: APPROVED`.**
2. `.agent/roles/02-orchestrator.md` — Coordina fase por fase un plan `APPROVED`, gestiona rama `feat/<scope>`, gates y `.agent/state/progress.json`.
3. `.agent/roles/03-builder.md` — Implementa una sola fase + pruebas (`xUnit` / `NSubstitute` / `bUnit` / `ArchitectureTests`) + commit local.
4. `.agent/roles/04-reviewer.md` — Audita `main..HEAD` en contexto limpio (solo lectura) y emite `APPROVE` o `REQUEST_CHANGES`.

## 3. Estándares específicos de `RafeLab` (`maui-clean-app`)

- `.NET 11` con `Nullable: enable` e `ImplicitUsings: enable` (`Directory.Build.props`).
- Clean Architecture + SOLID: `Core` y `Contracts` con **0 paquetes NuGet externos**.
- `Result` / `Result<T>` para reglas y errores de negocio (sin excepciones para flujo esperado).
- `Rafenely.UI.Foundation` consumido por ruta relativa (`../Rafenely.UI.Foundation/src/Rafenely.UI.Foundation/Rafenely.UI.Foundation.csproj` desde la raíz del repositorio).
- **Cero `MainLayout` propio y cero Bootstrap.**
- Toda la lógica y componentes de UI viven en `src/RafeLab.Client` (`net11.0`) para pruebas **`bUnit`** en Linux CI (`ubuntu-latest`).
- Host MAUI (`src/RafeLab.App`): `net11.0-maccatalyst` por defecto; `net11.0-android` únicamente con `-p:IncludeAndroidTarget=true`.
- Documentación XML (`/// <summary>`) en todas las APIs públicas de `src/`.
- `.AsNoTracking()` en todas las consultas EF Core de solo lectura.
- `tests/RafeLab.ArchitectureTests/ArchitectureTests.cs` obligatorio y en verde desde la Fase 1.

## 4. Comandos de verificación (Gates)

```bash
dotnet build RafeLab.CI.slnx --configuration Release -warnaserror
dotnet test RafeLab.CI.slnx --configuration Release --collect:"XPlat Code Coverage" --results-directory TestResults
```

## 5. Política Git y Circuit Breaker

- Nunca trabajar ni commitear en `main`.
- Ramas cortas (`feat/`, `fix/`, `chore/`, `docs/`) y Conventional Commits.
- Prohibido `git push --force` y prohibido `gh pr merge`.
- Tras `APPROVE` del Reviewer: `git push -u origin <rama>` y `gh pr create --base main` completando `.github/pull_request_template.md`. El desarrollador realiza la revisión final y el **Squash and merge**.
- **Circuit Breaker:** detenerse y registrar el bloqueo en `.agent/state/progress.json` si el mismo error ocurre 2 veces consecutivas.
