param(
    [Parameter(Mandatory)][string] $Server,
    [Parameter(Mandatory)][string] $Database,
    [switch] $TrustServerCertificate
)
$ErrorActionPreference = 'Stop'
$databaseRoot = Split-Path $PSScriptRoot
$temporaryScript = [IO.Path]::GetTempFileName()
try {
    $sql = @'
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF COL_LENGTH('dbo.AspNetUsers', 'ProfilePicture') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD ProfilePicture VARBINARY(MAX) NULL;
IF COL_LENGTH('dbo.AspNetUsers', 'ProfilePictureContentType') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD ProfilePictureContentType VARCHAR(32) NULL;
GO
'@
    foreach ($procedure in @('Auth_UserPictureGet', 'Auth_UserPictureSet', 'Auth_UserGetById')) {
        $definition = [IO.File]::ReadAllText((Join-Path $databaseRoot "Stored Procedures/$procedure.sql"))
        $sql += "`r`n" + ($definition -replace '(?im)^CREATE PROCEDURE', 'CREATE OR ALTER PROCEDURE') + "`r`nGO`r`n"
    }
    $sql += @'
IF EXISTS (SELECT 1 FROM sys.sql_modules WHERE object_id=OBJECT_ID('dbo.Auth_UserPictureSet') AND (uses_quoted_identifier=0 OR uses_ansi_nulls=0))
    THROW 51000, 'Profile picture procedure requires QUOTED_IDENTIFIER and ANSI_NULLS.', 1;
GO
'@
    [IO.File]::WriteAllText($temporaryScript, $sql, [Text.UTF8Encoding]::new($false))
    $arguments = @('-S', $Server, '-d', $Database, '-E', '-I', '-b', '-i', $temporaryScript)
    if ($TrustServerCertificate) { $arguments += '-C' }
    & sqlcmd @arguments
    if ($LASTEXITCODE -ne 0) { throw 'Profile picture schema update failed.' }
    Write-Host 'Profile picture support deployed with the required SQL module settings.'
} finally {
    Remove-Item -LiteralPath $temporaryScript -Force -ErrorAction SilentlyContinue
}
