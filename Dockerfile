FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER app
WORKDIR /app
EXPOSE 8080 


FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src


COPY ["src/ECommerceAuction.FulfillmentService.Api/ECommerceAuction.FulfillmentService.Api.csproj", "src/ECommerceAuction.FulfillmentService.Api/"]
COPY ["src/ECommerceAuction.FulfillmentService.Application/ECommerceAuction.FulfillmentService.Application.csproj", "src/ECommerceAuction.FulfillmentService.Application/"]
COPY ["src/ECommerceAuction.FulfillmentService.Domain/ECommerceAuction.FulfillmentService.Domain.csproj", "src/ECommerceAuction.FulfillmentService.Domain/"]
COPY ["src/ECommerceAuction.FulfillmentService.Infrastructure/ECommerceAuction.FulfillmentService.Infrastructure.csproj", "src/ECommerceAuction.FulfillmentService.Infrastructure/"]
COPY ["src/ECommerceAuction.FulfillmentService.Persistence/ECommerceAuction.FulfillmentService.Persistence.csproj", "src/ECommerceAuction.FulfillmentService.Persistence/"]


RUN dotnet restore "src/ECommerceAuction.FulfillmentService.Api/ECommerceAuction.FulfillmentService.Api.csproj"

COPY . .
WORKDIR "/src/src/ECommerceAuction.FulfillmentService.Api"

# Build project
RUN dotnet build "ECommerceAuction.FulfillmentService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build


FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ECommerceAuction.FulfillmentService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "ECommerceAuction.FulfillmentService.Api.dll"]