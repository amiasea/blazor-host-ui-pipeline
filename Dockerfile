# syntax=docker/dockerfile:1.7
FROM mcr.microsoft.com/dotnet/sdk:11.0-resolute

COPY NuGet.Config /root/.nuget/NuGet/NuGet.Config
WORKDIR /workspace

COPY src/Amiasea.Blazor.Host.Ui/ ./src/Amiasea.Blazor.Host.Ui/
COPY src/Amiasea.Blazor.Host.Ui.Client/ ./src/Amiasea.Blazor.Host.Ui.Client/
COPY src/Amiasea.Blazor.SourceGenerators/ ./src/Amiasea.Blazor.SourceGenerators/
COPY Entrypoint.ps1 ./

ENTRYPOINT ["pwsh", "./Entrypoint.ps1"]
