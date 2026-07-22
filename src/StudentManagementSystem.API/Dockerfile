# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/StudentManagementSystem.API/StudentManagementSystem.API.csproj", "src/StudentManagementSystem.API/"]
COPY ["src/StudentManagementSystem.Core/StudentManagementSystem.Core.csproj", "src/StudentManagementSystem.Core/"]
COPY ["src/StudentManagementSystem.Infrastructure/StudentManagementSystem.Infrastructure.csproj", "src/StudentManagementSystem.Infrastructure/"]
COPY ["src/StudentManagementSystem.Service/StudentManagementSystem.Service.csproj", "src/StudentManagementSystem.Service/"]
RUN dotnet restore "src/StudentManagementSystem.API/StudentManagementSystem.API.csproj"

COPY . .
WORKDIR "/src/src/StudentManagementSystem.API"
RUN dotnet build "StudentManagementSystem.API.csproj" -c Release -o /app/build

# ---------- Publish stage ----------
FROM build AS publish
RUN dotnet publish "StudentManagementSystem.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "StudentManagementSystem.API.dll"]
