# Etapa 1: Compilación
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Progreso.Api/Progreso.Api.csproj", "Progreso.Api/"]
COPY ["Progreso.Core/Progreso.Core.csproj", "Progreso.Core/"]
RUN dotnet restore "Progreso.Api/Progreso.Api.csproj"
COPY Progreso.Api/ Progreso.Api/
COPY Progreso.Core/ Progreso.Core/
WORKDIR "/src/Progreso.Api"
RUN dotnet publish "Progreso.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["sh", "-c", "dotnet Progreso.Api.dll --urls http://0.0.0.0:${PORT:-10000}"]