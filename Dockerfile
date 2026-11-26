FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["RestaurantPosSystem.Api/RestaurantPosSystem.Api.csproj", "RestaurantPosSystem.Api/"]
COPY ["RestaurantPosSystem.Application/RestaurantPosSystem.Application.csproj", "RestaurantPosSystem.Application/"]
COPY ["RestaurantPosSystem.Domain/RestaurantPosSystem.Domain.csproj", "RestaurantPosSystem.Domain/"]
COPY ["RestaurantPosSystem.Infrastructure/RestaurantPosSystem.Infrastructure.csproj", "RestaurantPosSystem.Infrastructure/"]

RUN dotnet restore "RestaurantPosSystem.Api/RestaurantPosSystem.Api.csproj"

COPY . .

RUN dotnet publish "RestaurantPosSystem.Api/RestaurantPosSystem.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "RestaurantPosSystem.Api.dll"]