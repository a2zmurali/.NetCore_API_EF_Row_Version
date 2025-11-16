$folder = "Migrations\SQL"
$prefix = "SQL_V"
$extension = ".sql"

# Find all SQL_V*.sql files and extract the max version
$existing = Get-ChildItem -Path $folder -Filter "$prefix*.sql" -ErrorAction SilentlyContinue
$maxVersion = 0

foreach ($file in $existing) {
    if ($file.Name -match "${prefix}(\d+)\.sql") {
        $v = [int]$matches[1]
        if ($v -gt $maxVersion) { $maxVersion = $v }
    }
}

# Next version
$nextVersion = $maxVersion + 1
$outputPath = "$folder\${prefix}$nextVersion$extension"

Write-Host "Generating SQL script: $outputPath"
dotnet ef migrations script --output $outputPath
