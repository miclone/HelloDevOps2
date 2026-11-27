# ---------------------- Stage 1: Build the application ----------------------
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY  src/HelloDevOps2.Api/HelloDevOps2.Api.csproj src/HelloDevOps2.Api/
RUN dotnet restore src/HelloDevOps2.Api/HelloDevOps2.Api.csproj

COPY src/ src/
RUN dotnet publish src/HelloDevOps2.Api/HelloDevOps2.Api.csproj -c Release -o /app/publish --no-restore

# ---------------------- Stage 2: Create the runtime image ----------------------
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "HelloDevOps2.Api.dll"]

