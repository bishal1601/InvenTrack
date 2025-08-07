# ---------------- BASE IMAGE ----------------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

# ---------------- BUILD IMAGE ----------------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release

WORKDIR /src
COPY ["InvenTrack.csproj", "."]
RUN dotnet restore "InvenTrack.csproj"
COPY . .
# Removed WORKDIR "/src/InvenTrack" because csproj is in /src

RUN dotnet build "InvenTrack.csproj" -c $BUILD_CONFIGURATION -o /app/build

# ---------------- PUBLISH IMAGE ----------------
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "InvenTrack.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ---------------- FINAL IMAGE ----------------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InvenTrack.dll"]
