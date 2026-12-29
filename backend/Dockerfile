# Multi-stage build for the API.
# Build context: backend/  (docker build -f Dockerfile -t ethiopian-legal-api .)

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/EthiopianLegal.Domain/*.csproj src/EthiopianLegal.Domain/
COPY src/EthiopianLegal.Application/*.csproj src/EthiopianLegal.Application/
COPY src/EthiopianLegal.Infrastructure/*.csproj src/EthiopianLegal.Infrastructure/
COPY src/EthiopianLegal.API/*.csproj src/EthiopianLegal.API/

RUN dotnet restore src/EthiopianLegal.API/EthiopianLegal.API.csproj

COPY src/ src/

RUN dotnet publish src/EthiopianLegal.API/EthiopianLegal.API.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_NOLOGO=true \
    DOTNET_CLI_TELEMETRY_OPTOUT=true

COPY --from=build /app/publish .

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "EthiopianLegal.API.dll"]
