@echo off
set /p copyDll=Do you want to continue? (Y/N)
if -%copyDll%-==-Y- call:copyDll
if -%copyDll%-==-N- call:copyFiles
goto :eof

:copyDll
dotnet build .\BepInExPluginProject\Plugin.csproj -p:CopyDll=true
goto :eof

:copyFiles
dotnet build .\BepInExPluginProject\Plugin.csproj -p:CopyDll=false
goto :eof
