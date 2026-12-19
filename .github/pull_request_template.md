## Resumen del cambio

- **Especificación:** `docs/SPEC.md` (`STATUS: APPROVED`)
- **Plan:** `docs/PLAN.md` (`STATUS: APPROVED`)
- **Fases cubiertas:** _Ej. Fases 1–5_
- **Estado persistido:** `.agent/state/progress.json` actualizado

### Qué cambia
- _Describe de forma concisa los cambios funcionales y técnicos incluidos en este PR._

---

## Evidencia de verificación

### Compilación y pruebas
| Verificación | Resultado | Notas |
| :--- | :--- | :--- |
| `dotnet build --configuration Debug` | _OK / N/A_ | _0 errores_ |
| `dotnet build --configuration Release -warnaserror` | _OK_ | _0 errores, 0 warnings_ |
| `dotnet test --configuration Release` (`xUnit` / `NSubstitute` / `bUnit` / `ArchitectureTests`) | _X/X pasadas_ | _0 fallos, 0 omitidas_ |
| Cobertura (`XPlat Code Coverage`) | _Líneas: XX.X% / Ramas: XX.X%_ | _Cumple umbral de `docs/PLAN.md`_ |
| Revisión independiente (`04-reviewer.md`) | _APPROVE_ | _0 blockers, 0 majors_ |

---

## Checklist estándar de RafeStudios

### Alcance y proceso
- [ ] Cambios estrictamente alineados a `docs/SPEC.md` y `docs/PLAN.md` aprobados (sin *scope creep*).
- [ ] Rama corta creada desde `main` (`feat/`, `fix/`, `chore/` o `docs/`) y commits en formato Conventional Commits.
- [ ] `.agent/state/progress.json` actualizado con el último commit verde y métricas reales.

### Calidad de compilación y pruebas
- [ ] Compilación en `Debug` sin errores.
- [ ] Compilación en `Release` con `-warnaserror` (0 errores y 0 warnings).
- [ ] Todas las pruebas (`xUnit`, `NSubstitute`, `bUnit` si aplica y `ArchitectureTests`) pasan al 100%.
- [ ] Cobertura revisada y sin regresiones respecto al objetivo del plan.

### Fronteras de arquitectura (`.agent/rules/architecture-base.md`)
- [ ] `.NET 11` con `Nullable: enable` e `ImplicitUsings: enable`.
- [ ] `Core` y `Contracts` mantienen **0 paquetes NuGet externos**.
- [ ] Lógica de negocio modelada con `Result` / `Result<T>` sin excepciones para flujos esperados.
- [ ] Consultas EF Core de solo lectura utilizan `.AsNoTracking()`.
- [ ] Documentación XML (`/// <summary>`) presente en todas las APIs públicas de `src/`.
- [ ] `ArchitectureTests.cs` presente y en verde desde Fase 1.
- [ ] _(Solo `maui-clean-app`)_ Consume `Rafenely.UI.Foundation` por ruta relativa, sin `MainLayout` propio ni Bootstrap, lógica UI en `.Client` (`net11.0`) probada con `bUnit`, `net11.0-maccatalyst` por defecto y `net11.0-android` opt-in (`-p:IncludeAndroidTarget=true`).

---

> **Política de fusión:** Este PR está listo para revisión humana. La aprobación final y el **Squash and merge** hacia `main` corresponden exclusivamente al desarrollador.
