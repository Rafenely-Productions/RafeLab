# Regla Base de Arquitectura — RafeStudios (.NET 11)

Esta regla es **obligatoria** en todos los proyectos generados por `RafeStudios.Blueprints`. Cualquier excepción debe aprobarse explícitamente por escrito en `docs/SPEC.md` antes de implementarse.

---

## 1. Plataforma y configuración del compilador

- **SDK y Runtime:** `.NET 11` (`net11.0` para librerías, servicios, `.Client` y pruebas).
- **Propiedades obligatorias en `Directory.Build.props`:**
  - `<Nullable>enable</Nullable>`
  - `<ImplicitUsings>enable</ImplicitUsings>`
  - `<LangVersion>latest</LangVersion>`
  - `<AnalysisLevel>latest-recommended</AnalysisLevel>`
- **Compilación limpia:** Toda compilación en `Release` debe pasar con `-warnaserror` (0 errores y 0 advertencias).

## 2. Clean Architecture + SOLID

Organiza la solución con dependencias estrictamente unidireccionales hacia el centro:

```text
Host / App (Composition Root)
  ├── Client (solo en apps con UI; net11.0 Razor Class Library)
  │     └── Contracts / Application
  ├── Infrastructure (EF Core, HTTP, almacenamiento, integraciones)
  │     └── Application -> Core + Contracts
  └── Application (casos de uso, validaciones, puertos/interfaces)
        └── Core + Contracts
```

### Fronteras obligatorias

1. **`Core` y `Contracts` con 0 paquetes NuGet externos:**
   - Los proyectos `*.Core` y `*.Contracts` no pueden declarar ningún `<PackageReference>` externo; deben depender únicamente de la biblioteca estándar (BCL) de `.NET 11`.
   - `Core` no referencia a `Application`, `Infrastructure`, `Client` ni al proyecto `Host`/`App`.
   - `Contracts` contiene DTOs, modelos de transporte, mensajes y contratos públicos; no contiene lógica de infraestructura ni dependencias de UI.
2. **`Application`:**
   - Orquesta casos de uso y define interfaces (puertos) hacia infraestructura.
   - No referencia a `Infrastructure` ni a frameworks de UI (MAUI, Blazor UI) ni a EF Core concreto.
3. **`Infrastructure`:**
   - Implementa los puertos definidos en `Application`/`Core`.
   - Encapsula acceso a datos, clientes HTTP, sistema de archivos, reloj, secretos y servicios de terceros.
4. **Principios SOLID:**
   - Clases pequeñas con responsabilidad única, dependencias inyectadas por constructor mediante interfaces segregadas y extensión por composición en lugar de herencia rígida.

## 3. Manejo de errores con `Result` / `Result<T>`

- **Prohibido usar excepciones para lógica de negocio o flujos esperados** (validaciones, entidad no encontrada, conflictos de dominio, permisos denegados, reglas incumplidas).
- Usa un tipo explícito `Result` y `Result<T>` (con `Error` estructurado: código y mensaje) definido en `Core` o `Contracts` sin dependencias externas.
- Las excepciones se reservan exclusivamente para fallos verdaderamente excepcionales o irrecuperables (corrupción de estado, fallos críticos de E/S no recuperables, cancelación `OperationCanceledException` propagada correctamente).
- Todos los métodos asíncronos deben aceptar `CancellationToken cancellationToken = default` cuando realicen E/S o trabajo cancelable.

## 4. Persistencia con EF Core

- **Consultas de solo lectura:** Usa siempre `.AsNoTracking()` en toda consulta EF Core que no vaya a modificar entidades en el mismo `DbContext`.
- **Proyecciones:** Proyecta a DTOs/modelos de lectura siempre que no necesites el grafo completo de la entidad.
- **Aislamiento:** `DbContext` y configuraciones de entidades viven exclusivamente en `Infrastructure`; nunca expongas `IQueryable<T>` fuera de `Infrastructure`.

## 5. UI, `Rafenely.UI.Foundation` y proyectos MAUI (arquetipo `maui-clean-app`)

Estas reglas aplican a toda aplicación con interfaz de usuario del estudio:

1. **Consumo de `Rafenely.UI.Foundation` por ruta relativa:**
   - Referencia el proyecto de librería directamente por ruta relativa desde el repositorio hermano:
     ```xml
     <ProjectReference Include="../../../Rafenely.UI.Foundation/src/Rafenely.UI.Foundation/Rafenely.UI.Foundation.csproj" />
     ```
     *(Ajustado según la profundidad de `src/<Proyecto>/`, equivalente desde la raíz del repositorio a `../Rafenely.UI.Foundation/src/Rafenely.UI.Foundation/Rafenely.UI.Foundation.csproj`.)*
   - No empaquetes copias vendored ni dupliques estilos o componentes ya provistos por `Rafenely.UI.Foundation`.
2. **Cero `MainLayout` propio ni Bootstrap:**
   - Prohibido crear un `MainLayout.razor` propio que reemplace el shell base de `Rafenely.UI.Foundation`.
   - Prohibido agregar Bootstrap (`bootstrap.css`, `bootstrap.min.css`, CDNs o plantillas por defecto de MAUI/Blazor que incluyan Bootstrap). Usa exclusivamente el sistema de diseño, layout y tokens de `Rafenely.UI.Foundation`.
3. **Separación testable en proyecto `.Client` (`net11.0`):**
   - Toda la lógica de presentación, páginas, componentes Razor y ViewModels/estados de UI viven en `src/<ProjectName>.Client` con `<TargetFramework>net11.0</TargetFramework>` (Razor Class Library).
   - Esto garantiza que las pruebas de componentes con **`bUnit`** corran de forma nativa en **Linux CI (`ubuntu-latest`)** sin requerir workloads nativos de MAUI.
   - El host MAUI (`src/<ProjectName>.App`) es un envoltorio mínimo (Composition Root + registro de DI + puente de plataforma) sin lógica de negocio ni páginas duplicadas.
4. **Targets MAUI por defecto y opt-in:**
   - Target por defecto en desarrollo macOS: `net11.0-maccatalyst`.
   - Target Android opt-in explícito: `net11.0-android` se habilita únicamente pasando `-p:IncludeAndroidTarget=true`:
     ```xml
     <TargetFrameworks>net11.0-maccatalyst</TargetFrameworks>
     <TargetFrameworks Condition="'$(IncludeAndroidTarget)' == 'true'">$(TargetFrameworks);net11.0-android</TargetFrameworks>
     ```

## 6. Documentación XML en APIs públicas

- Todo tipo público (`class`, `record`, `struct`, `interface`, `enum`) y todo miembro público (`method`, `property`, `event`, constructor público relevante) en proyectos de `src/` debe contar con documentación XML clara mediante `/// <summary>...</summary>` (y `<param>`, `<returns>` cuando aporte claridad).
- Con `GenerateDocumentationFile=true` y `-warnaserror` en `Release`, la ausencia de documentación XML en APIs públicas rompe el build (`CS1591`).

## 7. Pruebas de arquitectura obligatorias desde Fase 1

- Todo proyecto debe incluir `tests/<ProjectName>.ArchitectureTests/ArchitectureTests.cs` **desde la Fase 1** y ejecutarlo en local y en CI.
- Como mínimo, `ArchitectureTests.cs` debe verificar automáticamente:
  1. `Core` y `Contracts` tienen **0 `<PackageReference>`** en sus archivos `.csproj`.
  2. `Core` no depende de `Application`, `Infrastructure`, `Client` ni `Host`/`App`.
  3. `Contracts` no depende de `Application`, `Infrastructure`, `Client` ni `Host`/`App`.
  4. `Application` no depende de `Infrastructure`, `Client` ni `Host`/`App`.
  5. En `maui-clean-app`, `Client` no depende directamente de `Infrastructure`.
- Si una prueba de arquitectura falla, **corrige el diseño**, nunca deshabilites ni omitas el test.
