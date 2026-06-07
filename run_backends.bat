@echo off
setlocal
title Restaurant Microservices Launcher

:: Add local dotnet path to session if it exists (from previous installation)
if exist "%LOCALAPPDATA%\Microsoft\dotnet" (
    set "PATH=%LOCALAPPDATA%\Microsoft\dotnet;%PATH%"
)

echo.
echo ==========================================
echo   Iniciando Microsservicos do Restaurante
echo ==========================================
echo.

echo [1/3] Iniciando ProductService (Porta 5001)...
start "ProductService (5001)" cmd /k "cd ProductService && dotnet run"

echo [2/3] Iniciando InventoryService (Porta 5002)...
start "InventoryService (5002)" cmd /k "cd InventoryService && dotnet run"

echo [3/3] Iniciando OrderService (Porta 5003)...
start "OrderService (5003)" cmd /k "cd OrderService && dotnet run"

echo.
echo Abrindo o Swagger no navegador...
timeout /t 5 /nobreak > nul
start http://localhost:5001/swagger
start http://localhost:5002/swagger
start http://localhost:5003/swagger

echo.
echo Todos os servicos foram disparados em novas janelas.
echo Voce pode monitorar os logs em cada uma delas.
echo.
pause