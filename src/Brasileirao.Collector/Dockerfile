FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore src/Brasileirao.Collector/Brasileirao.Collector.csproj
RUN dotnet publish src/Brasileirao.Collector/Brasileirao.Collector.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Brasileirao.Collector.dll"]
