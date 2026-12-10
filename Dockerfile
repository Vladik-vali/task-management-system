# 1. Берем SDK для сборки
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копируем только файлы проектов, чтобы кэшировать restore
COPY ["src/TaskManagement.Api/TaskManagement.Api.csproj", "src/TaskManagement.Api/"]
COPY ["src/TaskManagement.Contracts/TaskManagement.Contracts.csproj", "src/TaskManagement.Contracts/"]
COPY ["src/TaskManagement.Tasks/TaskManagement.Tasks.csproj", "src/TaskManagement.Tasks/"]
COPY ["src/TaskManagement.Users/TaskManagement.Users.csproj", "src/TaskManagement.Users/"]

# Восстанавливаем зависимости
RUN dotnet restore "src/TaskManagement.Api/TaskManagement.Api.csproj"

# Копируем весь остальной код и собираем
COPY . .
WORKDIR "/src/src/TaskManagement.Api"
RUN dotnet publish "TaskManagement.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2. Финальный образ для запуска
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5191
EXPOSE 5191
ENTRYPOINT ["dotnet", "TaskManagement.Api.dll"]