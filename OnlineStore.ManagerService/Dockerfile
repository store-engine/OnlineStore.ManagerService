#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
#EXPOSE 8585
EXPOSE 443

# Copy csproj and NuGet.config files and restore as distinct layers
#COPY *.csproj ./
#RUN dotnet restore

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OnlineStore.ManagerService.Api/OnlineStore.ManagerService.Api.csproj", "OnlineStore.ManagerService.Api/"]
COPY ["OnlineStore.ManagerService.Core/OnlineStore.ManagerService.Core.csproj", "OnlineStore.ManagerService.Core/"]
COPY ["OnlineStore.ManagerService.DataAccess/OnlineStore.ManagerService.DataAccess.csproj", "OnlineStore.ManagerService.DataAccess/"]
COPY ["OnlineStore.ManagerService.Models/OnlineStore.ManagerService.Models.csproj", "OnlineStore.ManagerService.Models/"]
COPY NuGet.config .
RUN dotnet restore "./OnlineStore.ManagerService.Api/OnlineStore.ManagerService.Api.csproj"
COPY . .
WORKDIR "/src/OnlineStore.ManagerService.Api"
RUN dotnet build "./OnlineStore.ManagerService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OnlineStore.ManagerService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
#EXPOSE 5003
#EXPOSE 7003
ENTRYPOINT ["dotnet", "OnlineStore.ManagerService.Api.dll"]