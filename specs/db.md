# DB - Schema Sync Rules

## Propósito
Definir cómo el proyecto sincroniza cambios de SQL Server hacia artefactos de aplicación en enfoque DB-first, minimizando regresiones de contrato.

## Configuración relevante
- Archivo de configuración: `schema-sync.json`.
- Uso principal: exclusiones de tablas y campos sensibles para diff/generación.

## Comandos relacionados con base de datos
```bash
dotnet run --project src/DummyData.SchemaSync.Agent -- check \
  --connection "<sql-server-connection-string>" \
  --report-out "./artifacts"

dotnet run --project src/DummyData.SchemaSync.Agent -- run \
  --connection "<sql-server-connection-string>" \
  --apply \
  --report-out "./artifacts"
```

## Códigos de salida
- `0`: éxito sin cambios breaking.
- `1`: error de ejecución.
- `2`: cambios breaking detectados.

## Artefactos de salida
- `artifacts/schema-sync-report.json`
- `artifacts/schema-sync-report.md`

## Flujo DB esperado
1. Ejecutar `check` antes de PR para validar compatibilidad.
2. Ante cambios válidos, ejecutar `run --apply` para scaffold/actualización de artefactos.
3. Versionar cambios generados necesarios.
4. Dejar que CI aplique gate con mismo criterio de salida.

## Criterios de aceptación DB
1. Esquema compatible retorna `0` y genera reportes.
2. Cambio breaking retorna `2` y falla el pipeline.
3. Exclusiones de `schema-sync.json` impactan correctamente el resultado.
