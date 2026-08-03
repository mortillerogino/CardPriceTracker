FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/CardPriceTracker.Domain/CardPriceTracker.Domain.csproj src/CardPriceTracker.Domain/
COPY src/CardPriceTracker.Application/CardPriceTracker.Application.csproj src/CardPriceTracker.Application/
COPY src/CardPriceTracker.Infrastructure/CardPriceTracker.Infrastructure.csproj src/CardPriceTracker.Infrastructure/
COPY src/CardPriceTracker.Api/CardPriceTracker.Api.csproj src/CardPriceTracker.Api/
RUN dotnet restore src/CardPriceTracker.Api/CardPriceTracker.Api.csproj

COPY src/ src/
RUN dotnet publish src/CardPriceTracker.Api/CardPriceTracker.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_hostBuilder__reloadConfigOnChange=false
EXPOSE 10000
ENTRYPOINT ["/bin/sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-10000} dotnet CardPriceTracker.Api.dll"]
