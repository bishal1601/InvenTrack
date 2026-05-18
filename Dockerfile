# ---------------- BASE IMAGE ----------------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

# ---------------- BUILD IMAGE ----------------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY . .

WORKDIR /src/InvenTrack

RUN dotnet restore "InvenTrack.csproj"
RUN dotnet build "InvenTrack.csproj" -c Release -o /app/build

# ---------------- PUBLISH IMAGE ----------------
FROM build AS publish
RUN dotnet publish "InvenTrack.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ---------------- FINAL IMAGE ----------------
FROM base AS final
WORKDIR /app

COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "InvenTrack.dll"]