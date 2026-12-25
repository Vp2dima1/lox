FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Warehouse.Api/Warehouse.Api.csproj Warehouse.Api/
RUN dotnet restore Warehouse.Api/Warehouse.Api.csproj
COPY Warehouse.Api/ Warehouse.Api/
RUN dotnet publish Warehouse.Api/Warehouse.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "Warehouse.Api.dll"]
