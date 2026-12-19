# Especificación Técnica y Funcional — RafeLab

- **STATUS:** `STATUS: DRAFT` *(Valores válidos: `STATUS: DRAFT` | `STATUS: APPROVED`. Prohibido implementar fases posteriores al bootstrap hasta que el desarrollador cambie este valor a `STATUS: APPROVED`.)*
- **Proyecto:** `RafeLab`
- **Arquetipo:** `maui-clean-app`
- **Fecha de creación:** `2026-12-19`
- **Aprobado por:** _Pendiente_
- **Fecha de aprobación:** _Pendiente_

---

## 1. Resumen ejecutivo

`RafeLab` es el monorepo sandbox oficial de **RafeStudios** diseñado para validar capacidades de **RafeStation**, el sistema de diseño compartido `Rafenely.UI.Foundation`, *Vibe Packs* y compilaciones remotas de paquetes `.apk` (con soporte de *Version Slots*) antes de promoverlas a aplicaciones de producción.

Sobre una arquitectura limpia `.NET 11` (`RafeLab.Core`, `RafeLab.Client` y host mínimo MAUI `RafeLab.App`), la versión MVP (V1) integra dos módulos internos independientes:
1. **`RafeLab.SpaceArcade`:** un juego ligero estilo *Space Invaders* que sirve como banco de pruebas visual, táctil, responsivo (vertical/horizontal), temático (*Vibe Packs* + tokens de `Rafenely.UI.Foundation`) y sonoro (síntesis mediante Web Audio API).
2. **`RafeLab.BridgeSandbox`:** una pantalla y utilidades de diagnóstico para validar **Self-Update & Version Slots**, diferenciando canales aislados `Stable` vs `Dev` mediante propiedades MSBuild (`ApplicationId` y `ApplicationTitle`), inspeccionando metadatos de compilación y verificando conectividad y flujos de *rollback*.

## 2. Objetivos y no-objetivos

### Objetivos (In Scope — V1)
- [ ] Proveer un scaffolding `.NET 11` limpio y verificable en CI Linux (`ubuntu-latest`) y macOS (`net11.0-maccatalyst`), con soporte opt-in de Android (`-p:IncludeAndroidTarget=true`) y Windows (`net11.0-windows10.0.19041.0` en host Windows).
- [ ] Consumir `Rafenely.UI.Foundation` por ruta relativa (`../Rafenely.UI.Foundation/src/Rafenely.UI.Foundation/Rafenely.UI.Foundation.csproj` desde la raíz), reutilizando `RafenelyMainLayout`, `NavigationRegistry`, `SettingsPage` y `rafenely-tokens.css` sin `MainLayout.razor` propio ni Bootstrap.
- [ ] Implementar **`RafeLab.SpaceArcade`** separado en un motor determinista puro en `RafeLab.Core` (0 paquetes NuGet) y una UI jugable en `RafeLab.Client` (controles táctiles/teclado, soporte portrait/landscape, *Vibe Packs* y audio sintetizado con Web Audio API).
- [ ] Implementar **`RafeLab.BridgeSandbox`** para visualizar canal/slot activo (`Stable` vs `Dev`), metadatos de compilación (`IAppBuildInfo`), diagnóstico de conectividad y verificación de *Self-Update* / *rollback*.
- [ ] Soportar canales aislados en `src/RafeLab.App` mediante `-p:RafeChannel=dev` (por defecto `stable`), ajustando `ApplicationId` (`com.rafestudios.rafelab` vs `com.rafestudios.rafelab.dev`) y `ApplicationTitle` (`RafeLab` vs `RafeLab Dev`) para probar *Version Slots* en paralelo en un mismo dispositivo.
- [ ] Mantener pruebas automáticas de arquitectura (`RafeLab.ArchitectureTests`) y pruebas unitarias/UI (`RafeLab.Tests` con `xUnit`, `NSubstitute` y `bUnit`) ejecutándose con recolección de cobertura en Linux CI.

### No-objetivos (Out of Scope — V1)
- Persistencia relacional con EF Core / SQLite o repositorios de base de datos (en V1 únicamente se utilizan preferencias ligeras en memoria o provistas por `IPreferencesStore` de `Rafenely.UI.Foundation`).
- Backend propietario en la nube, autenticación de usuarios, perfiles remotos o tablas de clasificación (*leaderboards*) online.
- Multijugador en tiempo real o sincronización entre dispositivos.
- Activos de audio pregrabados (`.mp3`, `.wav`, `.ogg`); todos los efectos sonoros de `SpaceArcade` serán sintetizados en el cliente con Web Audio API.
- Instalación automática no supervisada de binarios nativos fuera de las pruebas controladas de diagnóstico y simulación de *Self-Update* / *rollback* del sandbox.
- Publicación automatizada en App Store o Google Play Store.

## 3. Usuarios y casos de uso principales

| ID | Actor | Caso de uso | Resultado esperado |
| :--- | :--- | :--- | :--- |
| UC-01 | Desarrollador / QA | Abrir `RafeLab` y navegar entre Inicio (`/`), SpaceArcade (`/arcade`), BridgeSandbox (`/sandbox`) y Ajustes (`/settings`). | El shell de `Rafenely.UI.Foundation` renderiza la navegación registrada sin `MainLayout` propio y aplica los tokens de `rafenely-tokens.css`. |
| UC-02 | Desarrollador / QA | Iniciar una partida en `RafeLab.SpaceArcade`, mover la nave y disparar mediante controles táctiles o teclado en orientación vertical u horizontal. | El motor determinista actualiza oleadas, colisiones, vidas y puntaje; la UI responde fluidamente en portrait y landscape con audio sintetizado opcional. |
| UC-03 | Desarrollador / Diseñador | Cambiar tema (`dark` / `light`) y seleccionar un *Vibe Pack* en `SpaceArcade`. | Las superficies, acentos y renderizado del tablero se adaptan de inmediato respetando los tokens CSS de `Rafenely.UI.Foundation`. |
| UC-04 | Desarrollador / Release Eng | Compilar e instalar `RafeLab.App` en canal `Stable` (default) y en canal `Dev` (`-p:RafeChannel=dev`) en el mismo dispositivo. | Ambas instancias coexisten en paralelo gracias a `ApplicationId` y `ApplicationTitle` diferenciados (`com.rafestudios.rafelab` vs `com.rafestudios.rafelab.dev`). |
| UC-05 | Desarrollador / QA | Inspeccionar `RafeLab.BridgeSandbox` para auditar metadatos de build, ejecutar pruebas de conectividad y simular/verificar transiciones de *Self-Update* y *rollback*. | La pantalla muestra canal/slot activo, versión, `ApplicationId`, latencia/estado de conectividad y resultado estructurado (`Result<T>`) del chequeo de actualización o *rollback*. |

## 4. Requisitos funcionales

- **RF-01 (Shell y navegación unificada):** `RafeLab.Client` debe registrar la configuración de navegación de `RafeLab` mediante una extensión limpia sobre `AddRafenelyUI()` exponiendo las rutas `/` (`HomePage`), `/arcade` (`SpaceArcade`), `/sandbox` (`BridgeSandbox`) y `/settings` (provista por `Rafenely.UI.Foundation`).
- **RF-02 (Contratos base y manejo de errores):** `RafeLab.Core` debe definir `ResultError`, `Result` y `Result<T>` para modelar resultados y fallos esperados sin excepciones, además de las abstracciones de metadatos de compilación (`AppChannel`, `IAppBuildInfo`, `AppBuildInfo`).
- **RF-03 (Motor determinista de `SpaceArcade`):** En la Fase 2, `RafeLab.Core` debe implementar el estado y las reglas puras del juego estilo *Space Invaders*: grilla discreta, movimiento de nave del jugador, disparo y enfriamiento (*cooldown*), formación de invasores en oleadas progresivas, detección de colisiones, sistema de puntaje, vidas, transiciones de estado (`Ready`, `Playing`, `Paused`, `GameOver`, `Victory`) y avance determinista por paso de simulación (`Step`), con **0 dependencias externas**.
- **RF-04 (UI jugable y responsive de `SpaceArcade`):** En la Fase 3, `RafeLab.Client` debe renderizar el tablero jugable en `/arcade`, admitir controles táctiles y teclado, adaptarse a layouts verticales (portrait) y horizontales (landscape), estilizarse exclusivamente con variables de `rafenely-tokens.css` y *Vibe Packs*, e integrar efectos de sonido sintetizados mediante Web Audio API (con control de silencio y degradación segura en entornos sin audio como `bUnit`).
- **RF-05 (Version Slots por MSBuild):** `src/RafeLab.App/RafeLab.App.csproj` debe soportar la propiedad MSBuild `-p:RafeChannel=dev` (valor por defecto `stable`) ajustando automáticamente:
  - `stable`: `ApplicationId = com.rafestudios.rafelab`, `ApplicationTitle = RafeLab`
  - `dev`: `ApplicationId = com.rafestudios.rafelab.dev`, `ApplicationTitle = RafeLab Dev`
  - Metadatos expuestos en tiempo de ejecución hacia `IAppBuildInfo`.
- **RF-06 (Diagnóstico de `BridgeSandbox`):** En la Fase 4, el módulo `BridgeSandbox` (`/sandbox`) debe leer `IAppBuildInfo`, mostrar el canal/slot activo (`Stable` vs `Dev`), versión, `ApplicationId` y plataforma destino, ofrecer pruebas de conectividad hacia endpoints configurables (con `CancellationToken`) y utilidades de diagnóstico para flujos de *Self-Update* y *rollback* modelados con `Result<T>`.

## 5. Requisitos no funcionales

- **Plataforma:** `.NET 11` (`Nullable: enable`, `ImplicitUsings: enable`, `LangVersion: latest`, `AnalysisLevel: latest-recommended`, `EnforceCodeStyleInBuild: true`).
- **Compilación estricta:** `Debug` y `Release -warnaserror` con **0 errores y 0 advertencias**.
- **Documentación XML:** `GenerateDocumentationFile=true` en todos los proyectos de `src/`; todas las APIs públicas documentadas con `/// <summary>`.
- **Rendimiento y concurrencia:** El motor `SpaceArcade` debe ser puramente determinista y libre de dependencias de reloj/UI para garantizar pruebas repetibles; todas las operaciones asíncronas de diagnóstico en `BridgeSandbox` deben aceptar `CancellationToken cancellationToken = default` y devolver `Result` / `Result<T>`.
- **Seguridad y privacidad:** Cero secretos o tokens embebidos en el código fuente; validación explícita de URLs y entradas de diagnóstico mediante `Result`.
- **Plataformas destino (`maui-clean-app`):**
  - Proyectos cross-platform (`RafeLab.Core`, `RafeLab.Client`, `RafeLab.Tests`, `RafeLab.ArchitectureTests`): `net11.0`, compilables y probables en **Linux CI (`ubuntu-latest`)** sin Xcode ni workloads MAUI.
  - Host MAUI (`RafeLab.App`): `net11.0-maccatalyst` por defecto, `net11.0-windows10.0.19041.0` condicional en Windows y `net11.0-android` estrictamente opt-in mediante `-p:IncludeAndroidTarget=true`.

## 6. Modelo de dominio y contratos

### Tipos base en `RafeLab.Core` (Fase 1)
- `Common/ResultError`: registro inmutable (`Code`, `Message`) que identifica fallos de negocio o diagnóstico.
- `Common/Result` y `Common/Result<T>`: representación explícita de éxito o fallo (`IsSuccess`, `IsFailure`, `Error`, `Value`, fábricas `Success(...)` y `Failure(...)`).
- `BuildInfo/AppChannel`: enumeración (`Stable`, `Dev`) con resolución segura de cadena (`AppChannelParser` / `Result<AppChannel>`).
- `BuildInfo/IAppBuildInfo` y `BuildInfo/AppBuildInfo`: contrato e implementación inmutable con `Channel`, `ApplicationId`, `ApplicationTitle`, `Version`, `InformationalVersion` y `TargetPlatform`.

### Dominio de `SpaceArcade` en `RafeLab.Core` (Fase 2)
- `SpaceArcade/GridSize`, `SpaceArcade/GridPosition`, `SpaceArcade/PlayerShip`, `SpaceArcade/Invader`, `SpaceArcade/Projectile`, `SpaceArcade/GameStatus`, `SpaceArcade/ArcadeInput`, `SpaceArcade/SpaceArcadeConfig`, `SpaceArcade/SpaceArcadeSnapshot` y `SpaceArcade/SpaceArcadeEngine`.

### Contratos de `BridgeSandbox` en `RafeLab.Core` (Fase 4)
- `BridgeSandbox/ConnectivityProbeResult`, `BridgeSandbox/UpdateSlotStatus`, `BridgeSandbox/RollbackAssessment`, `BridgeSandbox/IConnectivityProbe` y `BridgeSandbox/IBridgeDiagnosticsService`.

### Catálogo inicial de códigos de error (`Result` / `Result<T>`)
- `Common.InvalidArgument`: parámetro de entrada inválido o fuera de rango.
- `BuildInfo.UnknownChannel`: valor de canal no reconocido (distinto de `stable` o `dev`).
- `SpaceArcade.InvalidConfig`: dimensiones de grilla o parámetros de oleada inválidos.
- `SpaceArcade.InvalidStateTransition`: acción no permitida en el estado actual de la partida (p. ej., disparar en `Paused` o `GameOver`).
- `BridgeSandbox.InvalidEndpoint`: URL de diagnóstico mal formada o esquema no permitido.
- `BridgeSandbox.ConnectivityFailed`: fallo de red, timeout o respuesta HTTP no exitosa durante la sonda de conectividad.
- `BridgeSandbox.RollbackUnavailable`: no existe una versión o slot previo válido para ejecutar *rollback*.

## 7. Fronteras de arquitectura y dependencias

Cumplimiento estricto de `.agent/rules/architecture-base.md` con la siguiente topología ligera documentada y justificada para el sandbox V1:

> **Excepción arquitectónica documentada para V1:** Dado que `RafeLab` V1 es un sandbox sin persistencia EF Core ni backend propio, la solución adopta una topología compacta de 3 proyectos en `src/` (`RafeLab.Core`, `RafeLab.Client`, `RafeLab.App`) en lugar de crear proyectos vacíos de `Contracts`, `Application` o `Infrastructure`. Si futuras iteraciones requieren persistencia o adaptadores externos complejos, se añadirán dichas capas respetando íntegramente las fronteras unidireccionales de `.agent/rules/architecture-base.md` y sus validaciones automáticas en `ArchitectureTests.cs`.

- **`src/RafeLab.Core`** (`net11.0`, `classlib`): **0 paquetes NuGet externos** y **0 referencias de proyecto**. Depende exclusivamente de la BCL de `.NET 11`.
- **`src/RafeLab.Client`** (`net11.0`, `razorclasslib`): referencia únicamente a `RafeLab.Core` y a `../../../Rafenely.UI.Foundation/src/Rafenely.UI.Foundation/Rafenely.UI.Foundation.csproj`. **0 referencias a `Microsoft.Maui.*`**, **0 `MainLayout.razor` propio** y **0 Bootstrap**.
- **`src/RafeLab.App`** (`maui-blazor`): Composition Root mínimo que referencia `RafeLab.Client` y `RafeLab.Core`, registra `AddRafeLabClient(...)` / `AddRafenelyUI(...)` e inyecta `IAppBuildInfo` desde metadatos MSBuild. Sin lógica de negocio ni plantillas demo (`Counter`, `Weather`, Bootstrap).
- **APIs públicas:** documentación XML (`/// <summary>`) obligatoria en todos los proyectos de `src/`.

## 8. Estrategia de pruebas y criterios de aceptación

- **Pruebas de arquitectura (`tests/RafeLab.ArchitectureTests`):** obligatorias desde la Fase 1. Validan tanto a nivel estático (`.csproj` y sistema de archivos) como por reflexión de ensamblados:
  - `RafeLab.Core` tiene 0 `<PackageReference>`, 0 `<ProjectReference>` y solo referencia ensamblados BCL (permitiendo explícitamente la fachada `netstandard` inyectada en memoria por Coverlet durante corridas con `--collect:"XPlat Code Coverage"`).
  - `RafeLab.Client` apunta a `net11.0`, consume `Rafenely.UI.Foundation` por ruta relativa, tiene 0 referencias a `Microsoft.Maui.*` y no referencia capas prohibidas (`Infrastructure`, `App`).
  - Ningún proyecto UI contiene `MainLayout.razor` ni archivos `bootstrap*`.
  - `RafeLab.App` mantiene `net11.0-maccatalyst` por defecto y `net11.0-android` estrictamente opt-in (`IncludeAndroidTarget`).
- **Pruebas unitarias y de componentes (`tests/RafeLab.Tests`):** configuradas con `xUnit`, `NSubstitute`, `bUnit` y `coverlet.collector`.
  - Fase 1: pruebas unitarias de `Result` / `Result<T>` y `AppChannel` / `AppBuildInfo` + prueba `bUnit` verificando que el cascarón de `RafeLab.Client` renderiza sobre `Rafenely.UI.Foundation`.
  - Fases 2–4: pruebas exhaustivas del motor determinista `SpaceArcade`, componentes interactivos `bUnit` de `/arcade` y diagnósticos/slots de `/sandbox`.
- **Umbral objetivo de cobertura:** ≥ 85% de líneas en `RafeLab.Core` a partir de la Fase 2 y ≥ 80% global en proyectos `net11.0` sin regresiones entre fases.

## 9. Riesgos, supuestos y decisiones abiertas

| ID | Tipo | Descripción | Mitigación / Resolución |
| :--- | :--- | :--- | :--- |
| R-01 | Riesgo | Bloqueo temporal de archivos en `../Rafenely.UI.Foundation/obj/` durante compilaciones paralelas con repositorios hermanos. | Reintentar una vez tras 5 s con `-m:1`; en CI cada job clona su propia copia aislada en el runner. |
| R-02 | Riesgo | Incompatibilidad de Web Audio API en pruebas `bUnit` headless en Linux CI. | Encapsular la síntesis de audio detrás de un servicio JS interop inyectable (`IArcadeAudioService`) fácilmente sustituible con `NSubstitute` en `bUnit`. |
| R-03 | Riesgo | Fallo de pruebas de reflexión de ensamblados bajo Coverlet por inyección de la fachada `netstandard`. | Permitir explícitamente `netstandard` junto a ensamblados BCL (`System`, `System.*`, `mscorlib`) en `ArchitectureTests.cs`. |
| R-04 | Supuesto | El repositorio hermano `Rafenely-Productions/Rafenely.UI.Foundation` existe en `../Rafenely.UI.Foundation` en local y es accesible desde GitHub Actions mediante `RAFENELY_UI_FOUNDATION_TOKEN` o `github.token`. | Verificado localmente en Fase 1 y configurado explícitamente en `.github/workflows/ci.yml`. |

## 10. Aprobación

- [ ] Revisado por el desarrollador.
- [ ] Encabezado actualizado manualmente a `STATUS: APPROVED`.
