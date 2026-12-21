# Multi-stage Dockerfile for the ASP.NET Core 8 Web API
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for better layer caching
COPY InsuranceApp.sln ./
COPY src/InsuranceApp.Domain/InsuranceApp.Domain.csproj src/InsuranceApp.Domain/
COPY src/InsuranceApp.Application/InsuranceApp.Application.csproj src/InsuranceApp.Application/
COPY src/InsuranceApp.Infrastructure/InsuranceApp.Infrastructure.csproj src/InsuranceApp.Infrastructure/
COPY src/InsuranceApp.Api/InsuranceApp.Api.csproj src/InsuranceApp.Api/

RUN dotnet restore src/InsuranceApp.Api/InsuranceApp.Api.csproj

# Copy source code and publish release output
COPY src/ src/
RUN dotnet publish src/InsuranceApp.Api/InsuranceApp.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Run as the built-in non-root app user for security
COPY --from=build /app/publish .
USER $APP_UID

ENTRYPOINT ["dotnet", "InsuranceApp.Api.dll"]
