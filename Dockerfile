
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project files
COPY ["src/Shifa.API/Shifa.API.csproj", "src/Shifa.API/"]
COPY ["src/Shifa.Application/Shifa.Application.csproj", "src/Shifa.Application/"]
COPY ["src/Shifa.Domain/Shifa.Domain.csproj", "src/Shifa.Domain/"]
COPY ["src/Shifa.Infrastructure/Shifa.Infrastructure.csproj", "src/Shifa.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/Shifa.API/Shifa.API.csproj"

# Copy source code
COPY . .

# Publish API
WORKDIR /src/src/Shifa.API

RUN dotnet publish "Shifa.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["sh", "-c", "dotnet Shifa.API.dll --urls http://0.0.0.0:${PORT:-10000}"]
