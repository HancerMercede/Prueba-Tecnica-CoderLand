FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["MarcasAutos.API/MarcasAutos.API.csproj", "MarcasAutos.API/"]
COPY ["MarcasAutos.InfraStructure/MarcasAutos.InfraStructure.csproj", "MarcasAutos.InfraStructure/"]
COPY ["MarcasAutos.Domain/MarcasAutos.Domain.csproj", "MarcasAutos.Domain/"]
COPY ["MarcasAutos.Application/MarcasAutos.Application.csproj", "MarcasAutos.Application/"]
RUN dotnet restore "MarcasAutos.API/MarcasAutos.API.csproj"
COPY . .
WORKDIR "/src/MarcasAutos.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MarcasAutos.API.dll"]