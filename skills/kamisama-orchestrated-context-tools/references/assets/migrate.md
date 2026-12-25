# Manage EF Core migrations

Save the script as `migrate.ps1` beside the solution. Use `-AddOnly` to create a named migration, or run the default workflow to maintain a versioned migration while developing a release.

## Configure the targets

1. Add one entry to `$Targets` per bounded context and database provider. Use the actual [provider project and DbContext](provider-dbcontext.md) names.
2. Set `Startup` to the server that registers that context. Set `Environment` to the environment passed to the host. The output path is relative to the provider project.
3. Set `Previous` to the last released migration and `Expected` to the migration under development. Use `$null` for `Previous` on a new context. Advance both names after a release.

## Run the script

```powershell
# Add a named migration for one context and provider.
./migrate.ps1 catalog Postgresql -AddOnly -MigrationName AddItemIndex

# Check and rebuild the expected migration for one provider.
./migrate.ps1 catalog Postgresql

# Process every configured provider for one context.
./migrate.ps1 catalog

# Process one provider across contexts, or all configured pairs.
./migrate.ps1 all Postgresql
./migrate.ps1 all
```

The two modes are independent. If a named migration becomes the new baseline, update `Previous` and `Expected` before using the versioned workflow.

| Latest migration | Versioned workflow |
| --- | --- |
| None | Create the first migration when `Previous` is empty. |
| `Previous` | Add `Expected` only if the model changed. |
| `Expected` | Skip an unchanged model. For a changed model, remove and regenerate only an unapplied migration. |
| Any other name | Stop and review the configured names and migration history. |

The script stops on the first failure. It never runs `database update` or forces a rollback. If regeneration fails after removal, inspect the working tree and restore the migration and snapshot from source control if needed before retrying.

## Script

```powershell
param(
    [Parameter(Position = 0, Mandatory)]
    [string]$ProjectName,
    [Parameter(Position = 1)]
    [string]$Database = 'all',
    [switch]$AddOnly,
    [string]$MigrationName
)

$ErrorActionPreference = 'Stop'
# Inspect the EF model check's exit code and diagnostic together.
$PSNativeCommandUseErrorActionPreference = $false

$Targets = @(
    @{
        Project = 'catalog'
        Database = 'Postgresql'
        Startup = 'Example.Api.Server'
        Provider = 'Example.Catalog.Postgresql'
        Context = 'PostgresqlCatalogDbContext'
        Environment = 'Postgresql'
        Output = 'Repositories/Postgresql/migrations'
        Previous = 'V1_0_3'
        Expected = 'V1_0_4'
    }
    @{
        Project = 'orders'
        Database = 'Postgresql'
        Startup = 'Example.ManagementPanel.Server'
        Provider = 'Example.Orders.Postgresql'
        Context = 'PostgresqlOrdersDbContext'
        Environment = 'Postgresql'
        Output = 'Repositories/Postgresql/migrations'
        Previous = $null
        Expected = 'V1_0_0'
    }
)

function Invoke-MigrationCommand {
    param([string[]]$Arguments)

    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments -join ' ') failed with exit code $LASTEXITCODE"
    }
}

function Test-PendingModelChanges {
    param([string[]]$Options)

    $Output = & dotnet ef migrations has-pending-model-changes --prefix-output --no-color @Options 2>&1
    if ($LASTEXITCODE -eq 0) { return $false }

    $Message = $Output -join [Environment]::NewLine
    if ($Message -match '(?m)^error:\s*Changes have been made to the model since the last migration\.') {
        return $true
    }
    throw "Unable to check the model. $Message"
}

function Invoke-TargetMigration {
    param([hashtable]$Target)

    Write-Host "$($Target.Project) / $($Target.Database) / $($Target.Context)"
    $Options = @(
        '--project', $Target.Provider,
        '--startup-project', $Target.Startup,
        '--context', $Target.Context,
        '--no-build', '--', '--environment', $Target.Environment
    )
    Invoke-MigrationCommand -Arguments @('build', $Target.Startup)

    if ($AddOnly) {
        Invoke-MigrationCommand -Arguments (@(
            'ef', 'migrations', 'add', $MigrationName, '--output-dir', $Target.Output
        ) + $Options)
        return
    }

    $Output = Invoke-MigrationCommand -Arguments (@(
        'ef', 'migrations', 'list', '--json', '--prefix-output', '--no-color'
    ) + $Options)
    $Json = ($Output | Where-Object { $_ -match '^data:' }) -replace '^data:\s*', ''
    $Text = ($Json -join [Environment]::NewLine).Trim()
    if (-not $Text.StartsWith('[')) {
        throw "Missing EF migration list. $($Output -join ' ')"
    }
    $History = @(ConvertFrom-Json -InputObject $Text)
    $Latest = $History[-1]

    if ($null -eq $Latest) {
        if ($Target.Previous) {
            throw "Expected baseline $($Target.Previous), but no migrations were found."
        }
    }
    else {
        if ($Latest.name -notin @($Target.Previous, $Target.Expected)) {
            throw "Unexpected latest migration '$($Latest.name)' for $($Target.Context)."
        }
        if (-not (Test-PendingModelChanges -Options $Options)) {
            Write-Host 'Model is up to date.'
            return
        }
        if ($Latest.name -eq $Target.Expected) {
            if ($Latest.applied -isnot [bool] -or $Latest.applied) {
                throw "Cannot confirm that '$($Latest.name)' is unapplied."
            }
            Invoke-MigrationCommand -Arguments (@('ef', 'migrations', 'remove') + $Options)
            Invoke-MigrationCommand -Arguments @('build', $Target.Startup)
        }
    }

    Invoke-MigrationCommand -Arguments (@(
        'ef', 'migrations', 'add', $Target.Expected, '--output-dir', $Target.Output
    ) + $Options)
}

$Selected = @($Targets | Where-Object {
    ($ProjectName -eq 'all' -or $_.Project -eq $ProjectName) -and
    ($Database -eq 'all' -or $_.Database -eq $Database)
})
if ($Selected.Count -eq 0) {
    throw "No configured target for '$ProjectName' and '$Database'."
}
if ($AddOnly) {
    if ($Selected.Count -ne 1 -or $ProjectName -eq 'all') {
        throw 'Select one project and one provider for -AddOnly.'
    }
    if ($MigrationName -notmatch '^[A-Za-z][A-Za-z0-9_]*$') {
        throw 'Supply a valid -MigrationName, for example AddItemIndex.'
    }
}
elseif ($PSBoundParameters.ContainsKey('MigrationName')) {
    throw 'Use -MigrationName with -AddOnly.'
}

Push-Location -LiteralPath $PSScriptRoot
try {
    foreach ($Target in $Selected) {
        if (-not $AddOnly -and (-not $Target.Expected -or $Target.Expected -eq $Target.Previous)) {
            throw "Set a distinct expected migration for $($Target.Context)."
        }
        Invoke-TargetMigration -Target $Target
    }
}
finally {
    Pop-Location
}
```

The model check recognizes the English EF Core pending-changes diagnostic. If your tooling emits a different message, verify its wording before adjusting the match in `Test-PendingModelChanges`.
