FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/CurrencyRates.RatesWorker/CurrencyRates.RatesWorker.csproj", "src/CurrencyRates.RatesWorker/"]
RUN dotnet restore "./src/CurrencyRates.RatesWorker/CurrencyRates.RatesWorker.csproj"
COPY . .
WORKDIR "/src/src/CurrencyRates.RatesWorker"
RUN dotnet build "./CurrencyRates.RatesWorker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CurrencyRates.RatesWorker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CurrencyRates.RatesWorker.dll"]
