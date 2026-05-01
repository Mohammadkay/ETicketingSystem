FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ETicketingSystem.API/ETicketingSystem.API.csproj", "ETicketingSystem.API/"]
COPY ["ETicketingSystem.Services/ETicketingSystem.Service.csproj", "ETicketingSystem.Services/"]
COPY ["ETicketingSystem.Repository/ETicketingSystem.Repository.csproj", "ETicketingSystem.Repository/"]
COPY ["ETicketingSystem.Domain/ETicketingSystem.Domain.csproj", "ETicketingSystem.Domain/"]
COPY ["ETicketingSystem.Shared/ETicketingSystem.Shared.csproj", "ETicketingSystem.Shared/"]
RUN dotnet restore "ETicketingSystem.API/ETicketingSystem.API.csproj"

COPY . .
WORKDIR "/src/ETicketingSystem.API"
RUN dotnet publish "ETicketingSystem.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ETicketingSystem.API.dll"]
