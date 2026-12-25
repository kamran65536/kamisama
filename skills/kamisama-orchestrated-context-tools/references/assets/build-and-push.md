# Build and push server images

Save the script as `build-and-push.ps1` beside [props.xml](props.md). Run it with a server key or `all`. By default, Podman builds each selected image and publishes both its version tag and `latest`.

## Configure the servers

1. Set `$Registry` to your registry and repository prefix. Sign in with the selected container engine before pushing.
2. Add one entry per server in `$ProjectMap`. Give it a unique key, a [Dockerfile](server/Dockerfile.md) path relative to the solution root and an image name without a tag. Use lowercase keys without hyphens. The command accepts either `adminpanel` or `admin-panel`.
3. Arrange the entries in the order that `all` should process them. Add a `BeforeBuild` block only for servers that need a preparation step.

## Script

```powershell
param(
    [Parameter(Position = 0)]
    [string]$ProjectName,
    [bool]$Build = $true,
    [bool]$Push = $true,
    [bool]$Increment = $false,
    [ValidateSet('docker', 'podman')]
    [string]$Executor = 'podman',
    [switch]$Help
)

$ErrorActionPreference = 'Stop'
$Registry = 'registry.example.com/solution'
$ProjectMap = [ordered]@{
    initializer = @{
        Dockerfile = 'Example.Initialization.Server/Dockerfile'
        Image = "$Registry/initializer"
    }
    api = @{
        Dockerfile = 'Example.Api.Server/Dockerfile'
        Image = "$Registry/api"
    }
    adminpanel = @{
        Dockerfile = 'Example.AdminPanel.Server/Dockerfile'
        Image = "$Registry/adminpanel"
    }
    daemon = @{
        Dockerfile = 'Example.Daemon.Server/Dockerfile'
        Image = "$Registry/daemon"
    }
}

function Invoke-ContainerCommand {
    param([string[]]$Arguments)

    & $Executor @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$Executor $($Arguments[0]) failed with exit code $LASTEXITCODE"
    }
}

$Choices = (@($ProjectMap.Keys) + 'all') -join ', '
if ($Help) {
    Write-Output 'Usage: ./build-and-push.ps1 <project> [-Build <bool>] [-Push <bool>] [-Increment <bool>] [-Executor podman|docker]'
    Write-Output "Projects: $Choices"
    Write-Output 'Defaults: build and push with Podman, keep the current version.'
    return
}

if ([string]::IsNullOrWhiteSpace($ProjectName)) {
    throw "Choose a project from $Choices"
}
$Key = $ProjectName.ToLowerInvariant().Replace('-', '')
if ($Key -eq 'all') {
    $Selected = @($ProjectMap.Keys)
}
elseif ($ProjectMap.Contains($Key)) {
    $Selected = @($Key)
}
else {
    throw "Unknown project '$ProjectName'. Choose from $Choices"
}

if ($Build) {
    foreach ($Name in $Selected) {
        $Path = Join-Path $PSScriptRoot $ProjectMap[$Name].Dockerfile
        if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) {
            throw "Missing Dockerfile: $Path"
        }
    }
}

$PropsFile = Join-Path $PSScriptRoot 'props.xml'
$Text = Get-Content -LiteralPath $PropsFile -Raw -Encoding UTF8
$VersionMatch = [regex]::Match($Text, '<Version>([^<]+)</Version>')
if (-not $VersionMatch.Success) {
    throw 'Missing Version in props.xml'
}
$Version = $VersionMatch.Groups[1].Value.Trim()

if ($Increment) {
    if ($Version -notmatch '^([0-9]+)\.([0-9]+)\.([0-9]+)$') {
        throw "Expected a numeric major.minor.patch version, got '$Version'"
    }
    $Version = '{0}.{1}.{2}' -f $Matches[1], $Matches[2], ([int]$Matches[3] + 1)
    $Updated = $Text.Remove($VersionMatch.Index, $VersionMatch.Length)
    $Updated = $Updated.Insert($VersionMatch.Index, "<Version>$Version</Version>")
    [System.IO.File]::WriteAllText($PropsFile, $Updated, [System.Text.UTF8Encoding]::new($false))
}

foreach ($Name in $Selected) {
    $Project = $ProjectMap[$Name]
    $Tag = "$($Project.Image):$Version"
    $Latest = "$($Project.Image):latest"
    Write-Host "$Name -> $Tag ($Executor)"

    if ($Build) {
        if ($Project.BeforeBuild) {
            & $Project.BeforeBuild
        }
        $Dockerfile = Join-Path $PSScriptRoot $Project.Dockerfile
        Invoke-ContainerCommand -Arguments @('build', '-f', $Dockerfile, '-t', $Tag, $PSScriptRoot)
    }

    if ($Push) {
        Invoke-ContainerCommand -Arguments @('push', $Tag)
        Invoke-ContainerCommand -Arguments @('tag', $Tag, $Latest)
        Invoke-ContainerCommand -Arguments @('push', $Latest)
    }
}
```

## Run the script

```powershell
# Show configured server keys and options.
./build-and-push.ps1 -Help

# Preview the image names and current version.
./build-and-push.ps1 all -Build:$false -Push:$false

# Build one server locally with Docker.
./build-and-push.ps1 admin-panel -Executor docker -Push:$false

# Publish an image already built locally with Podman.
./build-and-push.ps1 api -Build:$false

# Increment the patch version once and publish every server in order.
./build-and-push.ps1 all -Increment:$true
```

`-Increment:$true` writes the next patch version to `props.xml` before processing any server, even when both build and push are disabled. All selected images share that version. A failed command stops the run. To retry the same release, omit `-Increment`.

## Optional panel stylesheet build

For a panel using Tailwind, add this property inside its map entry. Adjust the client folder and CSS paths. The hook runs only when building that server.

```powershell
BeforeBuild = {
    Push-Location -LiteralPath (Join-Path $PSScriptRoot 'Example.AdminPanel.Client')
    try {
        & npm ci
        if ($LASTEXITCODE -ne 0) { throw 'npm ci failed' }
        & npx '@tailwindcss/cli' -i tailwind.css -o wwwroot/css/app.css --minify
        if ($LASTEXITCODE -ne 0) { throw 'Tailwind build failed' }
    }
    finally {
        Pop-Location
    }
}
```
