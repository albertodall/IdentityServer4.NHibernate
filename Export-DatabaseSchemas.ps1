Param(
    [Parameter(Mandatory=$true)]
    [ValidateNotNullOrEmpty()]
    [string] $PublishPath,

    [Parameter(Mandatory=$true)]
    [ValidateNotNullOrEmpty()]
    [string] $OutputPath
)

$storageAssembly = Join-Path $PublishPath "IdentityServer4.NHibernate.Storage.dll"
$nhibernateAssembly = Join-Path $PublishPath "NHibernate.dll"

if (Test-Path -Path $storageAssembly -PathType Leaf) {
    Write-Host "Assembly $storageAssembly found. Adding types..."
    Add-Type -Path $storageAssembly
}

if (Test-Path -Path $nhibernateAssembly -PathType Leaf) {
    Write-Host "Assembly $nhibernateAssembly found. Adding types..."
    Add-Type -Path $nhibernateAssembly
}

$configStoreOptions = New-Object IdentityServer4.NHibernate.Options.ConfigurationStoreOptions
$opStoreOptions = New-Object IdentityServer4.NHibernate.Options.OperationalStoreOptions

$bindingFlags= [Reflection.BindingFlags] "Public,Static"
$exportableConfigurations = [IdentityServer4.NHibernate.Database.Databases].GetMethods($bindingFlags) `
    | Where-Object { ($_.Name -inotlike '*equals*') -and ($_.Name -inotlike '*memory*')}

if ($exportableConfigurations -eq $null) {
    Write-Host "No database configurations found in assembly $storageAssembly"
} else {
    Write-Host Found ($exportableConfigurations | Measure-Object).Count configurations

    if (!(Test-Path -Path $OutputPath)) {
        Write-Host Folder $OutputPath does not exist. Creating it...
        New-Item -ItemType Directory -Path $OutputPath
    }

    $exportableConfigurations | ForEach-Object {
        $fileName = $_.Name
        $currentConfiguration = $_.Invoke($null, $null)
        Write-Host "Creating script $fileName.sql in $OutputPath..."
        [IdentityServer4.NHibernate.Database.Schema.ScriptCreator]::CreateSchemaScriptForDatabase($(Join-Path $OutputPath "$fileName.sql"), $currentConfiguration, $configStoreOptions, $opStoreOptions)
    }
}


