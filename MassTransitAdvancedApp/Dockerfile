FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/logs && chmod -R 777 /app/logs
ENTRYPOINT ["dotnet", "MassTransitAdvancedApp.dll"]
ENV ASPNETCORE_URLS=http://+:5000