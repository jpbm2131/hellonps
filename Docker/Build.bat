@echo off
echo Iniciando build das imagens Docker...

set /p Confirmar="Deseja construir a imagem Disparador? (S/N): "
if /i "%Confirmar%"=="S" (
    docker build --no-cache -f Dockerfile-Disparador --build-context nuget_ctx="D:\pnukee-nugets" -t ghcr.io/eleisonchr/automec-nps/anps-disparador:1.0.0.0 ../
    if %errorlevel% neq 0 exit /b %errorlevel%
)

set /p Confirmar="Deseja construir a imagem API? (S/N): "
if /i "%Confirmar%"=="S" (
    docker build --no-cache -f Dockerfile-API --build-context nuget_ctx="D:\pnukee-nugets" -t ghcr.io/eleisonchr/automec-nps/anps-api:1.0.0.0 ../  
    if %errorlevel% neq 0 exit /b %errorlevel%
)

set /p Confirmar="Deseja construir a imagem Site? (S/N): "
if /i "%Confirmar%"=="S" (
    docker build --no-cache -f Dockerfile-Site --build-context nuget_ctx="D:\pnukee-nugets" -t ghcr.io/eleisonchr/automec-nps/anps-site:1.0.0.0 ../  
    if %errorlevel% neq 0 exit /b %errorlevel%
)

echo Todas as imagens foram processadas.
pause