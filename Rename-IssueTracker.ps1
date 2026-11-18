#Requires -Version 5.1
<#
.SYNOPSIS
    Creates a renamed copy of the IssueTracker .NET solution.

.EXAMPLE
    .\Rename-IssueTracker.ps1 -NewName LearningPlatform

.EXAMPLE
    .\Rename-IssueTracker.ps1 -NewName MyProject -SourcePath 'D:\Projects\IssueTracker'

.EXAMPLE
    .\Rename-IssueTracker.ps1 -NewName MyProject -SourcePath 'D:\Projects\IssueTracker' -DestinationPath 'D:\Projects\MyProject' -Build
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true, Position = 0)]
    [ValidatePattern('^[A-Za-z_][A-Za-z0-9_]*$')]
    [string]$NewName,

    [Parameter()]
    [string]$SourcePath = '',

    [Parameter()]
    [string]$DestinationPath = '',

    [Parameter()]
    [switch]$Build
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$oldName = 'IssueTracker'
$excludedDirectories = @('.git', '.idea', '.vs', '.vscode', 'bin', 'obj', 'node_modules', 'TestResults', '.fleet')
$excludedFiles = @('.env', 'settings.local.json')
$textExtensions = @(
    '.cs', '.csproj', '.sln', '.slnx', '.props', '.targets',
    '.json', '.jsonc', '.xml', '.config', '.resx',
    '.md', '.txt', '.sql', '.http', '.yml', '.yaml',
    '.razor', '.cshtml', '.xaml', '.ps1', '.psm1',
    '.cmd', '.bat', '.sh', '.runsettings', '.ruleset',
    '.editorconfig', '.globalconfig', '.gitignore', '.example'
)
$textNames = @('.editorconfig', '.globalconfig', '.gitignore', '.env.example', 'Dockerfile')

# The argument is used as a C# namespace and project name.
$csharpKeywords = @(
    'abstract', 'as', 'base', 'bool', 'break', 'byte', 'case', 'catch', 'char',
    'checked', 'class', 'const', 'continue', 'decimal', 'default', 'delegate',
    'do', 'double', 'else', 'enum', 'event', 'explicit', 'extern', 'false',
    'finally', 'fixed', 'float', 'for', 'foreach', 'goto', 'if', 'implicit',
    'in', 'int', 'interface', 'internal', 'is', 'lock', 'long', 'namespace',
    'new', 'null', 'object', 'operator', 'out', 'override', 'params', 'private',
    'protected', 'public', 'readonly', 'ref', 'return', 'sbyte', 'sealed',
    'short', 'sizeof', 'stackalloc', 'static', 'string', 'struct', 'switch',
    'this', 'throw', 'true', 'try', 'typeof', 'uint', 'ulong', 'unchecked',
    'unsafe', 'ushort', 'using', 'virtual', 'void', 'volatile', 'while'
)
if ($csharpKeywords -ccontains $NewName) {
    throw "The name '$NewName' is a reserved C# keyword."
}
if ($NewName -ieq $oldName) {
    throw "Specify a new name, different from '$oldName'."
}

# Can be placed inside the IssueTracker folder or next to it.
if ([string]::IsNullOrWhiteSpace($SourcePath)) {
    if (Test-Path -LiteralPath (Join-Path $PSScriptRoot "$oldName.sln") -PathType Leaf) {
        $SourcePath = $PSScriptRoot
    }
    else {
        $SourcePath = Join-Path $PSScriptRoot $oldName
    }
}
$sourceRoot = [System.IO.Path]::GetFullPath($SourcePath).TrimEnd([char[]]@('\', '/'))
if (-not (Test-Path -LiteralPath $sourceRoot -PathType Container)) {
    throw "Source folder not found: $sourceRoot"
}
if (-not (Test-Path -LiteralPath (Join-Path $sourceRoot "$oldName.sln") -PathType Leaf)) {
    throw "Expected $oldName.sln in the source folder: $sourceRoot"
}

if ([string]::IsNullOrWhiteSpace($DestinationPath)) {
    $DestinationPath = Join-Path (Split-Path -Parent $sourceRoot) $NewName
}
$destinationRoot = [System.IO.Path]::GetFullPath($DestinationPath).TrimEnd([char[]]@('\', '/'))
if ([string]::Equals($sourceRoot, $destinationRoot, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw 'The destination must be different from the source.'
}
$separator = [System.IO.Path]::DirectorySeparatorChar
if ($destinationRoot.StartsWith($sourceRoot + $separator, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw 'The destination cannot be inside the IssueTracker folder.'
}
if (Test-Path -LiteralPath $destinationRoot) {
    throw "Destination already exists, nothing overwritten: $destinationRoot"
}
$destinationParent = Split-Path -Parent $destinationRoot
if (-not (Test-Path -LiteralPath $destinationParent -PathType Container)) {
    throw "Destination parent folder does not exist: $destinationParent"
}

$script:copiedFiles = 0
$script:changedTextFiles = 0
$script:renamedPaths = 0

function Copy-RenamedTree {
    param([string]$From, [string]$To)

    foreach ($item in (Get-ChildItem -LiteralPath $From -Force)) {
        if (($item.Attributes -band [System.IO.FileAttributes]::ReparsePoint) -ne 0) {
            throw "Symbolic links and junctions are unsupported: $($item.FullName)"
        }
        if ($item.PSIsContainer -and $excludedDirectories -contains $item.Name) {
            continue
        }
        if (-not $item.PSIsContainer -and $excludedFiles -contains $item.Name) {
            continue
        }

        $renamed = $item.Name.Replace($oldName, $NewName)
        if ($renamed -cne $item.Name) { $script:renamedPaths++ }
        $target = Join-Path $To $renamed

        if ($item.PSIsContainer) {
            [void][System.IO.Directory]::CreateDirectory($target)
            Copy-RenamedTree -From $item.FullName -To $target
            continue
        }

        $isText = ($textExtensions -contains $item.Extension) -or ($textNames -contains $item.Name)
        if ($isText) {
            $bytes = [System.IO.File]::ReadAllBytes($item.FullName)
            $hasBom = $bytes.Length -ge 3 -and
                $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
            $encoding = [System.Text.UTF8Encoding]::new($hasBom)
            $content = [System.IO.File]::ReadAllText($item.FullName, [System.Text.Encoding]::UTF8)
            $updated = $content.Replace($oldName, $NewName)

            # Only the example connection string is updated; no other 'template' words are changed.
            if ($item.Name -eq '.env.example') {
                $updated = $updated.Replace('Database=template;', "Database=$($NewName.ToLowerInvariant());")
            }

            if ($updated -cne $content) { $script:changedTextFiles++ }
            if ($updated -ceq $content) {
                [System.IO.File]::Copy($item.FullName, $target)
            }
            else {
                [System.IO.File]::WriteAllText($target, $updated, $encoding)
            }
        }
        else {
            [System.IO.File]::Copy($item.FullName, $target)
        }
        $script:copiedFiles++
    }
}

Write-Host "Source:      $sourceRoot"
Write-Host "Destination: $destinationRoot"
[void][System.IO.Directory]::CreateDirectory($destinationRoot)
try {
    Copy-RenamedTree -From $sourceRoot -To $destinationRoot

    $solution = Join-Path $destinationRoot "$NewName.sln"
    if (-not (Test-Path -LiteralPath $solution -PathType Leaf)) {
        throw "Renamed solution not found: $solution"
    }
    $projectFiles = @(Get-ChildItem -LiteralPath $destinationRoot -Recurse -File -Filter '*.csproj')
    if ($projectFiles.Count -eq 0) {
        throw 'No .csproj files found in the renamed solution.'
    }

    Write-Host "Renamed paths: $script:renamedPaths"
    Write-Host "Edited files:  $script:changedTextFiles"
    Write-Host "Copied files: $script:copiedFiles"
    Write-Host "Projects:     $($projectFiles.Count)"

    Write-Host "Done. Open: $solution" -ForegroundColor Green
    Write-Host 'Local .env and settings.local.json files were not copied.'
}
catch {
    # Remove a partially copied destination, but do not touch the source.
    if (Test-Path -LiteralPath $destinationRoot -PathType Container) {
        Remove-Item -LiteralPath $destinationRoot -Recurse -Force
    }
    throw
}

# Compilation errors should not destroy the successfully copied project.
if ($Build) {
    $dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
    if ($null -eq $dotnet) {
        throw '.NET SDK is not available: dotnet was not found on PATH.'
    }
    $solution = Join-Path $destinationRoot "$NewName.sln"
    & dotnet build $solution
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet build failed with exit code $LASTEXITCODE. Renamed files are kept at $destinationRoot"
    }
}
else {
    Write-Host 'Build was not run. Use -Build to compile the copied solution.'
}
