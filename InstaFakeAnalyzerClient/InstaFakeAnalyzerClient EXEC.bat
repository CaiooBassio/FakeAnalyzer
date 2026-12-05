@echo off
setlocal
pushd "%~dp0" || exit /b 1

set "CLIENT_BUILD_DIR=bin\Exec"
call dotnet build "InstaFakeAnalyzerClient.csproj" -p:UseAppHost=false --output "%CLIENT_BUILD_DIR%"
if errorlevel 1 goto falha

call dotnet "%CLIENT_BUILD_DIR%\InstaFakeAnalyzerClient.dll"
if errorlevel 1 goto falha

popd
exit /b 0

:falha
echo.
echo Nao foi possivel iniciar ou manter o Client em execucao. Veja o erro acima.
pause
popd
exit /b 1
