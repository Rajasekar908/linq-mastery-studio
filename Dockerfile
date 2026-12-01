# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["LinqMastery.csproj", "./"]
RUN dotnet restore "LinqMastery.csproj"

COPY . .
RUN dotnet publish "LinqMastery.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# Default port for container hosts; Render/Cloud providers override via PORT env var
ENV PORT=8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV STORAGE_MODE=browser

EXPOSE 8080
ENTRYPOINT ["dotnet", "LinqMastery.dll"]
