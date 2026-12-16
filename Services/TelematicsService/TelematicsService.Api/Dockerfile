FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Shared/Shared.csproj", "Shared/"]
COPY ["Services/TelematicsService/TelematicsService.Domain/TelematicsService.Domain.csproj", "Services/TelematicsService/TelematicsService.Domain/"]
COPY ["Services/TelematicsService/TelematicsService.Application/TelematicsService.Application.csproj", "Services/TelematicsService/TelematicsService.Application/"]
COPY ["Services/TelematicsService/TelematicsService.Infrastructure/TelematicsService.Infrastructure.csproj", "Services/TelematicsService/TelematicsService.Infrastructure/"]
COPY ["Services/TelematicsService/TelematicsService.Api/TelematicsService.Api.csproj", "Services/TelematicsService/TelematicsService.Api/"]
RUN dotnet restore "Services/TelematicsService/TelematicsService.Api/TelematicsService.Api.csproj"
COPY . .
WORKDIR "/src/Services/TelematicsService/TelematicsService.Api"
RUN dotnet build "TelematicsService.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TelematicsService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TelematicsService.Api.dll"]
