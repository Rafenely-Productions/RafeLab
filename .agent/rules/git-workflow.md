# Regla de Flujo Git — RafeStudios (GitHub Flow Estricto)

Esta regla gobierna todas las operaciones de Git y GitHub realizadas por agentes o desarrolladores dentro de los repositorios del estudio.

---

## 1. Principio rector: `main` es intocable

- **NUNCA** trabajes, edites código ni hagas commits directamente sobre `main`.
- `main` debe permanecer siempre compilable, con pruebas en verde y desplegable.
- Todo cambio —sin excepción— entra a `main` a través de un Pull Request revisado y fusionado por el desarrollador humano.

## 2. Estrategia de ramas cortas

Crea siempre una rama corta desde `main` actualizado (`git checkout -b <tipo>/<scope>`):

| Prefijo | Uso | Ejemplo |
| :--- | :--- | :--- |
| `feat/` | Nueva funcionalidad o implementación de un `PLAN.md` aprobado | `feat/catalog-search` |
| `fix/` | Corrección de defecto en código o pruebas | `fix/null-empty-filter` |
| `chore/` | Mantenimiento, configuración, CI/CD, dependencias o tooling | `chore/update-ci-cache` |
| `docs/` | Documentación (`SPEC.md`, `PLAN.md`, `README.md`) | `docs/phase2-spec` |

- Mantén nombres en `kebab-case`, cortos y descriptivos.
- Una rama = un alcance cohesionado (no mezcles funcionalidades no relacionadas).

## 3. Conventional Commits obligatorios

Todos los mensajes de commit deben seguir el formato:

```text
<tipo>(<alcance opcional>): <descripción breve en imperativo>
```

Tipos permitidos:
- `feat`: nueva funcionalidad visible o capacidad de negocio.
- `fix`: corrección de error.
- `refactor`: mejora interna sin cambiar comportamiento observable.
- `test`: adición o mejora de pruebas (`xUnit`, `NSubstitute`, `bUnit`, `ArchitectureTests`).
- `docs`: cambios exclusivos en documentación.
- `chore`: tareas de mantenimiento, estado o configuración.
- `ci`: cambios en workflows de GitHub Actions.
- `build`: cambios en archivos `.csproj`, `Directory.Build.props` o compilación.

Ejemplos válidos:
- `feat(core): add Result<T> pattern and domain value objects`
- `test(architecture): enforce zero NuGet dependencies in Core and Contracts`
- `fix(client): preserve search filter state after pagination`

## 4. Operaciones estrictamente prohibidas

Los agentes tienen **TERMINANTEMENTE PROHIBIDO** ejecutar cualquiera de los siguientes comandos o equivalentes:

- `git push --force`, `git push -f` o `git push --force-with-lease`.
- `gh pr merge` (en cualquiera de sus variantes: `--squash`, `--merge`, `--rebase`, `--auto`) o fusión mediante API REST/GraphQL de GitHub.
- `git commit` o `git push` directo a `main`.
- `git reset --hard`, `git clean -fdx` o reescritura destructiva de historial (`rebase -i`) sobre commits ya compartidos sin autorización explícita del desarrollador.
- `--no-verify` para saltar hooks de validación.

## 5. Flujo habilitado para entrega mediante Pull Request

Una vez que todas las fases planificadas pasan los gates de `rules/autonomy-gates.md` y el rol `04-reviewer` emite veredicto **`APPROVE`**, el flujo habilitado para el agente es:

1. **Verificar estado limpio y rama correcta:**
   ```bash
   git status
   git branch --show-current   # Debe ser feat/*, fix/*, chore/* o docs/* (NUNCA main)
   ```
2. **Publicar la rama en remoto:**
   ```bash
   git push -u origin <rama>
   ```
3. **Abrir el Pull Request contra `main` llenando `.github/pull_request_template.md`:**
   ```bash
   gh pr create --base main --title "<tipo>(<scope>): <título claro>" --body-file <archivo_con_plantilla_completada>
   ```
   - El cuerpo del PR debe completar **todas** las secciones y casillas de `.github/pull_request_template.md`, incluyendo evidencia real de compilación `Release -warnaserror`, conteo de pruebas, cobertura y veredicto del Reviewer.
4. **Detenerse y entregar al desarrollador:**
   - Reporta la URL del PR, el resumen de cambios y las verificaciones realizadas.
   - La revisión final humana y el **Squash and merge** en GitHub corresponden **exclusivamente al desarrollador**.
