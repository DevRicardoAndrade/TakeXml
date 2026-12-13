
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore TakeXml.Api/TakeXml.Api.csproj

RUN dotnet publish TakeXml.Api/TakeXml.Api.csproj \
    -c Debug \
    -o /app/publish \
    --no-restore


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "TakeXml.Api.dll"]
