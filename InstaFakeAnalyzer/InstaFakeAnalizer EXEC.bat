@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "ASPNETCORE_ENVIRONMENT=Development"
set "ASPNETCORE_URLS=http://localhost:5170"
set "PROMPT_ADMIN_INITIAL_PASSWORD=true"

call dotnet build "InstaFakeAnalyzer.csproj" -p:UseAppHost=false
if errorlevel 1 goto falha

call dotnet ".\bin\Debug\net8.0\InstaFakeAnalyzer.dll"
if errorlevel 1 goto falha

popd
exit /b 0

:falha
echo.
echo Nao foi possivel iniciar ou manter a API em execucao. Veja o erro acima.
pause
popd
exit /b 1
