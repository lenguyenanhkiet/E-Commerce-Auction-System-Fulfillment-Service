FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore "ECommerceAuction.FulfillmentService.sln"
RUN dotnet publish "src/Presentation/ECommerceAuction.FulfillmentService.Api/ECommerceAuction.FulfillmentService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
EXPOSE 8081

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ECommerceAuction.FulfillmentService.Api.dll"]
