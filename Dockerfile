# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/SportsCommunity.Domain/SportsCommunity.Domain.csproj", "src/SportsCommunity.Domain/"]
COPY ["src/SportsCommunity.Application/SportsCommunity.Application.csproj", "src/SportsCommunity.Application/"]
COPY ["src/SportsCommunity.Infrastructure/SportsCommunity.Infrastructure.csproj", "src/SportsCommunity.Infrastructure/"]
COPY ["src/SportsCommunity.API/SportsCommunity.API.csproj", "src/SportsCommunity.API/"]

RUN dotnet restore "src/SportsCommunity.API/SportsCommunity.API.csproj"

COPY src/ src/
RUN dotnet publish "src/SportsCommunity.API/SportsCommunity.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SportsCommunity.API.dll"]
