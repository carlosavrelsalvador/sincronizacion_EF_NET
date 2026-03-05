# Schema Sync Agent

## Overview
`DummyData.SchemaSync.Agent` is a DB-first synchronization CLI for:
- EF scaffold diffing against current model files.
- DTO generation (`Read`, `Create`, `Update`) under `Generated/DTOs`.
- Mapperly mapper generation under `Generated/Mappers`.
- Contract diff reporting in JSON and Markdown.

## Commands

```bash
# Validate DB schema alignment and contract compatibility (non-mutating)
dotnet run --project src/DummyData.SchemaSync.Agent -- check \
  --connection "<sql-server-connection-string>" \
  --report-out "./artifacts"

# Apply scaffold and generated code updates
dotnet run --project src/DummyData.SchemaSync.Agent -- run \
  --connection "<sql-server-connection-string>" \
  --apply \
  --report-out "./artifacts"

# Regenerate DTOs and mappers from local Models
dotnet run --project src/DummyData.SchemaSync.Agent -- dto --report-out "./artifacts"
```

## Exit Codes
- `0`: success, no breaking changes.
- `1`: execution error.
- `2`: breaking contract changes detected.

## Generated Artifacts
- `artifacts/schema-sync-report.json`
- `artifacts/schema-sync-report.md`

## Configuration
`schema-sync.json` controls table exclusions and sensitive fields.

## CI Integration
Workflow file: `.github/workflows/schema-sync-check.yml`

Required secret:
- `SCHEMA_SYNC_CONNECTION`

The workflow fails the PR if the agent returns exit code `2`.
