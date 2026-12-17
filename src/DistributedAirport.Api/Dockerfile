# Build from the repository root: docker build -f src/DistributedAirport.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/DistributedAirport.Api/DistributedAirport.Api.csproj src/DistributedAirport.Api/
COPY src/DistributedAirport.Application/DistributedAirport.Application.csproj src/DistributedAirport.Application/
COPY src/DistributedAirport.Domain/DistributedAirport.Domain.csproj src/DistributedAirport.Domain/
COPY src/DistributedAirport.Infrastructure/DistributedAirport.Infrastructure.csproj src/DistributedAirport.Infrastructure/
RUN dotnet restore src/DistributedAirport.Api/DistributedAirport.Api.csproj
COPY src/ src/
RUN dotnet publish src/DistributedAirport.Api/DistributedAirport.Api.csproj --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
# The Docker healthcheck calls /health/live with curl. The aspnet image has no HTTP client.
RUN apt-get update \
    && apt-get install --yes --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "DistributedAirport.Api.dll"]
