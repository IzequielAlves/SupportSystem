
# Etapa 1: Compilação
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["SupportSystem.API.csproj", "./"]

RUN dotnet restore "SupportSystem.API.csproj"

COPY . .

RUN dotnet publish "SupportSystem.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# Etapa 2: Execução
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "SupportSystem.API.dll"]
