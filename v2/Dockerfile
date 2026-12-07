## .NET SDK 10.0 image
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS restore

# Sets PWD to /src
WORKDIR /src

# Copies all csprojs to PWD
COPY API/*.csproj .

# Restores all NuGet packages
RUN dotnet restore

## restore results image
FROM restore AS build

COPY API/. .

# Publishes application on target arch, saves result in /app
RUN dotnet publish --no-restore -o /app

## ASP.NET image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

# Expose 8080 port
EXPOSE 8080

WORKDIR /app

COPY --from=build /app .

# Run executable
ENTRYPOINT ["dotnet", "API.dll"]
