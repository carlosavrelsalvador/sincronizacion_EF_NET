# AI Spec - Schema Sync Agent

## Product intent
Automatizar verificación y generación de contratos técnicos (DTOs/mappers/reportes) para que cambios de esquema sean detectados y gestionados antes de merge.

## Functional requirements
1. Exponer comandos:
   - `check` (no mutante).
   - `run --apply` (mutante, aplica actualizaciones).
   - `dto` (regeneración desde `Models`).
2. Aceptar `--connection` para SQL Server cuando aplique.
3. Aceptar `--report-out` para salida de artefactos.
4. Generar DTOs `Read`, `Create`, `Update`.
5. Generar mappers en `Generated/Mappers`.
6. Emitir reportes JSON y Markdown.
7. Respetar exclusiones/campos sensibles desde `schema-sync.json`.

## Behavioral contracts
1. `check` no escribe cambios de código.
2. `run --apply` actualiza scaffold y código generado.
3. `dto` regenera DTOs/mappers de forma consistente y repetible.

## CI integration spec
1. Workflow objetivo: `.github/workflows/schema-sync-check.yml`.
2. Secreto requerido: `SCHEMA_SYNC_CONNECTION`.
3. Regla de gate:
   - Exit `0`: pipeline continúa.
   - Exit `1`: pipeline falla por error de ejecución.
   - Exit `2`: pipeline falla por breaking changes.

## Acceptance criteria
1. Con esquema compatible: reportes generados y exit `0`.
2. Con incompatibilidad de contrato: exit `2` y bloqueo de PR.
3. Regeneración de DTOs/mappers mantiene estructura esperada de carpetas.

## Success metrics
1. Menor cantidad de regresiones de contrato detectadas después de merge.
2. Menor tiempo de resolución de conflictos de esquema en PR.
3. Cobertura consistente de validación schema-sync en PRs backend.
