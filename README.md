# ImageProcessor

CLI-приложение для пакетной обработки изображений (`.jpg`) на базе **OpenCvSharp**.  
Проект кроссплатформенный и запускается одинаково на **Windows** и **Linux (Ubuntu 22.04)**.

---

## Требования

### Общие
- **.NET 8 SDK**

Сборка и запуск
Все команды выполняются из корня репозитория.

1. Восстановление зависимостей
```
dotnet restore ./ImageProcessor.Cli/ImageProcessor.Cli.csproj
```
3. Сборка
```
dotnet build ./ImageProcessor.Cli/ImageProcessor.Cli.csproj -c Release
```
4. Запуск
```
dotnet run --project ./ImageProcessor.Cli/ImageProcessor.Cli.csproj --input "<INPUT_DIR>" --output "<OUTPUT_DIR>"
```
