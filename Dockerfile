
# Imagem utilizada pelo Visual Studio durante o Debug
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

WORKDIR /app

EXPOSE 8080
EXPOSE 8081

# Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

COPY . .

RUN dotnet restore TakeXml.Api/TakeXml.Api.csproj

RUN dotnet build TakeXml.Api/TakeXml.Api.csproj \
    -c $BUILD_CONFIGURATION \
    -o /app/build \
    --no-restore

# Publish
FROM build AS publish

ARG BUILD_CONFIGURATION=Release

RUN dotnet publish TakeXml.Api/TakeXml.Api.csproj \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore

# Produção
FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "TakeXml.Api.dll"]
