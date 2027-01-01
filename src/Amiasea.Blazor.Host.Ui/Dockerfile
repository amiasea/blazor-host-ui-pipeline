# syntax=docker/dockerfile:1.7

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY NuGet.Config /root/.nuget/NuGet/NuGet.Config
COPY . .

RUN --mount=type=secret,id=nuget_token \
    set -eu; \
    export NUGET_AUTH_TOKEN="$(cat /run/secrets/nuget_token)"; \
    test -n "$NUGET_AUTH_TOKEN"; \
    dotnet restore \
      blazor/Amiasea.Tannin.Host.Ui/Amiasea.Tannin.Host.Ui.csproj \
      -p:Configuration=Release

RUN dotnet publish \
    blazor/Amiasea.Tannin.Host.Ui/Amiasea.Tannin.Host.Ui.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Amiasea.Tannin.Host.Ui.dll"]