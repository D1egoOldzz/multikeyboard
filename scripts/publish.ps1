$root = Split-Path $PSScriptRoot -Parent
dotnet publish "$root\src\MultiKeyboard.App\MultiKeyboard.App.csproj" -c Release -r win-x64 --self-contained true -o "$root\artifacts\publish\win-x64"
