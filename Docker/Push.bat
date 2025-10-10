@echo off
echo Iniciando push das imagens Docker...

set /p Confirmar="Efetuar Login? (S/N):"
if /i "%Confirmar%"=="S" (
    docker login ghcr.io -u eleisonchr@gmail.com || (
        echo Falha no login. Encerrando script.
        exit /b %errorlevel%
    )
) else (
    echo Login ignorado pelo usuario.
)

set /p Confirmar="Efetuar Push da imagem Disparador? (S/N): "
if /i "%Confirmar%"=="S" (
	docker push ghcr.io/eleisonchr/automec-nps/anps-disparador:1.0.0.0
	if %errorlevel% neq 0 exit /b %errorlevel%
)

set /p Confirmar="Efetuar Push da imagem API? (S/N): "
if /i "%Confirmar%"=="S" (
	docker push ghcr.io/eleisonchr/automec-nps/anps-api:1.0.0.0
	if %errorlevel% neq 0 exit /b %errorlevel%
)

set /p Confirmar="Efetuar Push da imagem Site? (S/N): "
if /i "%Confirmar%"=="S" (
	docker push ghcr.io/eleisonchr/automec-nps/anps-site:1.0.0.0
	if %errorlevel% neq 0 exit /b %errorlevel%
)

echo Todos os pushes foram realizados com sucesso!
pause
