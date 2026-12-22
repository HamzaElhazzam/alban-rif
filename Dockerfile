# Build the site, then run it in a small runtime image.
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
# Restore first (cached while the packages do not change)
COPY AlbanStore/AlbanStore.csproj AlbanStore/
RUN dotnet restore AlbanStore/AlbanStore.csproj
COPY AlbanStore/ AlbanStore/
RUN dotnet publish AlbanStore/AlbanStore.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DataProtection__KeysPath=/keys
# Two folders that must survive a redeploy (mounted as volumes): uploaded pictures and login keys.
RUN mkdir -p /app/wwwroot/uploads /keys && chown -R $APP_UID /app/wwwroot/uploads /keys
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "AlbanStore.dll"]
