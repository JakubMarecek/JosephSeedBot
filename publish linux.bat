@RD /S /Q "bin"
@RD /S /Q "JosephSeedBot\obj"
pause
dotnet publish -c Release
pause