# RafeLab (`maui-clean-app`)

Monorepo sandbox de **RafeStudios** sobre `.NET 11` (MAUI Blazor Hybrid + Clean Architecture) para probar capacidades de **RafeStation**, `Rafenely.UI.Foundation`, *Vibe Packs* y compilaciones remotas de `.apk` con *Version Slots* (`Stable` vs `Dev`).

## Arquitectura de solución

```text
RafeLab/
├── Directory.Build.props
├── RafeLab.sln                       # Solución completa (incluye Host MAUI)
├── RafeLab.CI.slnx                   # Solución Linux CI (proyectos net11.0 + bUnit + ArchitectureTests)
├── docs/
│   ├── SPEC.md                       # Especificación funcional y técnica (DRAFT -> APPROVED)
│   └── PLAN.md                       # Plan por fases con gates y checkpoints (DRAFT -> APPROVED)
├── src/
│   ├── RafeLab.Core/                 # net11.0 | Dominio puro, Result/Result<T>, IAppBuildInfo, 0 paquetes NuGet
│   ├── RafeLab.Client/               # net11.0 | Razor Class Library UI + Rafenely.UI.Foundation (testable con bUnit)
│   └── RafeLab.App/                  # MAUI Host (net11.0-maccatalyst por defecto; Windows condicional; Android opt-in)
└── tests/
    ├── RafeLab.Tests/                # xUnit + NSubstitute + bUnit sobre Core y Client (Linux CI)
    └── RafeLab.ArchitectureTests/    # Reglas de Clean Architecture obligatorias desde Fase 1
```

## Módulos planificados

- **`RafeLab.SpaceArcade` (`/arcade`):** Juego ligero estilo *Space Invaders* con motor determinista en `RafeLab.Core` y UI responsiva (vertical/horizontal, *Vibe Packs*, Web Audio API) en `RafeLab.Client`.
- **`RafeLab.BridgeSandbox` (`/sandbox`):** Utilidades de diagnóstico para **Self-Update & Version Slots** (`Stable` vs `Dev`), metadatos de compilación, conectividad y *rollback*.

## Comandos principales

```bash
# Compilación y pruebas cross-platform (equivalente Linux CI)
dotnet build src/RafeLab.Core/RafeLab.Core.csproj --configuration Release -warnaserror
dotnet build src/RafeLab.Client/RafeLab.Client.csproj --configuration Release -warnaserror
dotnet build tests/RafeLab.Tests/RafeLab.Tests.csproj --configuration Release -warnaserror
dotnet build tests/RafeLab.ArchitectureTests/RafeLab.ArchitectureTests.csproj --configuration Release -warnaserror
dotnet test tests/RafeLab.Tests/RafeLab.Tests.csproj --configuration Release --no-build --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults --collect:"XPlat Code Coverage"
dotnet test tests/RafeLab.ArchitectureTests/RafeLab.ArchitectureTests.csproj --configuration Release --no-build --collect:"XPlat Code Coverage"

# Compilación completa en macOS (net11.0-maccatalyst por defecto, canal Stable)
dotnet build RafeLab.sln --configuration Release -warnaserror

# Compilar canal Dev (ApplicationId: com.rafestudios.rafelab.dev / Title: RafeLab Dev)
dotnet build src/RafeLab.App/RafeLab.App.csproj --configuration Release -p:RafeChannel=dev -warnaserror

# Compilar host MAUI habilitando Android opt-in
dotnet build src/RafeLab.App/RafeLab.App.csproj --configuration Release -p:IncludeAndroidTarget=true -warnaserror
```

## Flujo de trabajo con agentes

1. Revisar `docs/SPEC.md` y `docs/PLAN.md` (`STATUS: DRAFT`) y cambiar manualmente el encabezado a `STATUS: APPROVED`.
2. Ejecutar las fases 2–4 en ramas cortas `feat/*` con `.agent/roles/02-orchestrator.md`, `.agent/roles/03-builder.md` y `.agent/roles/04-reviewer.md`.
3. Revisar y fusionar el Pull Request mediante **Squash and merge** en GitHub.
