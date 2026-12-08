# syntax=docker/dockerfile:1.7

# ------------------------------------------------------------
# Stage 1: Base source image (shared)
# ------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:11.0-resolute AS source
WORKDIR /workspace

COPY src/Amiasea.Blazor.Host.Ui/ ./src/Amiasea.Blazor.Host.Ui/
COPY src/Amiasea.Blazor.Host.Ui.Client/ ./src/Amiasea.Blazor.Host.Ui.Client/
COPY src/Amiasea.Blazor.SourceGenerators/ ./src/Amiasea.Blazor.SourceGenerators/
COPY Entrypoint.ps1 ./


# ------------------------------------------------------------
# Stage 2: Aspire Debug / Test Image (Target: debug-runtime)
# ------------------------------------------------------------
FROM source AS debug-runtime
ENV Configuration=Debug
ENTRYPOINT ["pwsh", "./Entrypoint.ps1"]


# ------------------------------------------------------------
# Stage 3: Release Build & Deployment Image (Target: release-runtime)
# ------------------------------------------------------------
FROM source AS release-build

ARG CapabilityPackages

RUN --mount=type=secret,id=nugetconfig,target=/run/config/NuGet.Config \
    CONFIG_ARG="" && \
    if [ -f /run/config/NuGet.Config ]; then CONFIG_ARG="--configfile /run/config/NuGet.Config"; fi && \
    dotnet restore src/Amiasea.Blazor.Host.Ui/Amiasea.Blazor.Host.Ui.csproj \
        $CONFIG_ARG \
        -p:Configuration=Release \
        -p:CapabilityPackages="$CapabilityPackages" \
    && dotnet publish src/Amiasea.Blazor.Host.Ui/Amiasea.Blazor.Host.Ui.csproj \
        --configuration Release \
        --no-restore \
        --output /app/publish \
        -p:CapabilityPackages="$CapabilityPackages" \
        -p:DebugType=none \
        -p:DebugSymbols=false \
    && find /app/publish -type f -name "*.pdb" -delete

FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute AS release-runtime
WORKDIR /app

COPY --from=release-build /app/publish .

ENTRYPOINT ["dotnet", "Amiasea.Blazor.Host.Ui.dll"]