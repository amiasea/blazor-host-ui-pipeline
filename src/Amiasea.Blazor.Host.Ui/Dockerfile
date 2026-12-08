# syntax=docker/dockerfile:1.7

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY nuget.config ./
COPY . .

RUN --mount=type=secret,id=codeartifact_token \
    set -eu; \
    CONFIG=/tmp/nuget.config; \
    trap 'rm -f "$CONFIG"' EXIT; \
    cp /src/nuget.config "$CONFIG"; \
    TOKEN="$(cat /run/secrets/codeartifact_token)"; \
    test -n "$TOKEN"; \
    dotnet nuget update source "orchard" \
      --username aws \
      --password "$TOKEN" \
      --store-password-in-clear-text \
      --configfile "$CONFIG"; \
    unset TOKEN; \
    dotnet restore \
      blazor/Amiasea.Tannin.Host.Ui/Amiasea.Tannin.Host.Ui.csproj \
      --configfile "$CONFIG" \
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