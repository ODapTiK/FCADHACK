#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

# Указываем базовый образ для сборки
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем файлы .csproj для всех проектов
COPY FCADHACK.Application/FCADHACK.Application.csproj ./FCADHACK.Application/
COPY FCADHACK.Persistence/FCADHACK.Persistence.csproj ./FCADHACK.Persistence/
COPY FCADHACK.WebAPI/FCADHACK.WebAPI.csproj ./FCADHACK.WebAPI/

# Восстанавливаем зависимости
RUN dotnet restore ./FCADHACK.WebAPI/FCADHACK.WebAPI.csproj

# Копируем все остальные файлы
COPY . .

# Собираем проект
RUN dotnet build -c Release -o /app ./FCADHACK.WebAPI/FCADHACK.WebAPI.csproj

# Публикуем проект
FROM build AS publish
RUN dotnet publish -c Release -o /app ./FCADHACK.WebAPI/FCADHACK.WebAPI.csproj

# Финальный образ
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app .
ENTRYPOINT ["dotnet", "FCADHACK.WebAPI.dll"]