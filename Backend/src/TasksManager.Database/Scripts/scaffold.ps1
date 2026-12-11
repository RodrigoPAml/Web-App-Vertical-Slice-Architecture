#!/usr/bin/env pwsh
# Regenerates TasksManagerDbContext and entity models from the live Postgres database.
# Run after applying migrations: .\scaffold.ps1
# If using AI to generate the models, dont use this

$connectionString = "Host=localhost;Port=5432;Database=tasks;Username=tasks;Password=tasks123"
$provider        = "Npgsql.EntityFrameworkCore.PostgreSQL"

$root    = Resolve-Path (Join-Path $PSScriptRoot "../../..")
$database   = Join-Path $root "src/TasksManager.Database"
$startup = Join-Path $root "src/TasksManager.API"

dotnet ef dbcontext scaffold $connectionString $provider `
    --project        $database `
    --startup-project $startup `
    --output-dir     Entities `
    --context-dir    Context `
    --context        TasksManagerDbContext `
    --namespace      TasksManager.Database.Entities `
    --context-namespace TasksManager.Database.Context `
    --no-onconfiguring `
    --schema         public `
    --force
