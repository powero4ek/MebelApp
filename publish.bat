@echo off
rem Build executable into .\publish (requires .NET 8 SDK)
dotnet publish Komfort\Komfort.csproj -c Release -r win-x64 --self-contained false -o publish
echo.
echo Done. Run: publish\Komfort.exe
pause
