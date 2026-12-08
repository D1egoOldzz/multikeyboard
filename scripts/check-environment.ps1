$ErrorActionPreference = 'Continue'
Write-Host '=== MultiKeyboard environment ==='
Write-Host "OS: $([Environment]::OSVersion.VersionString)"
Write-Host "Architecture: $env:PROCESSOR_ARCHITECTURE"
Write-Host "PowerShell: $($PSVersionTable.PSVersion)"
if (Get-Command dotnet -ErrorAction SilentlyContinue) { dotnet --info; dotnet --list-sdks } else { Write-Warning 'dotnet não encontrado' }
if (Get-Command git -ErrorAction SilentlyContinue) { git --version } else { Write-Warning 'git não encontrado' }
Write-Host 'Drivers (consulta pode exigir privilégios):'
try { Get-PnpDevice -PresentOnly -Class Keyboard | Select-Object Status,FriendlyName,InstanceId | Format-Table } catch { Write-Warning $_ }
Write-Host 'ViGEm/Interception não são instalados por este script.'
