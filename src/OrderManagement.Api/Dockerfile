FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["OrderManagement.Api.csproj", "./"]
RUN dotnet restore "OrderManagement.Api.csproj"

COPY . .
RUN dotnet publish "OrderManagement.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "OrderManagement.Api.dll"]