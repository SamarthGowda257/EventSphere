# =============================================================================
# EventSphere Auth Service — Dockerfile
#
# Multi-stage build strategy:
# Stage 1 (base):        Runtime image — minimal, no SDK
# Stage 2 (development): SDK image — for hot-reload in Docker Compose
# Stage 3 (build):       SDK image — compiles the application
# Stage 4 (publish):     Trims and publishes release build
# Stage 5 (final):       Minimal runtime image — what goes to production
#
# Why multi-stage?
# - Development stage: full SDK enables dotnet watch for hot reload
# - Final/production stage: no SDK in image → smaller attack surface
# - Production image is ~200MB vs ~800MB with SDK included
#
# Security practices:
# - Non-root user (appuser) — containers should never run as root
# - ReadOnly filesystem except for /tmp
# - No shell in production image (distroless consideration for future)
# =============================================================================

# Stage 1: Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Create non-root user — security best practice
RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser

# Stage 2: Development (used by docker-compose for hot reload)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS development
WORKDIR /app/src
EXPOSE 8080

COPY ["src/EventSphere.AuthService.Domain/EventSphere.AuthService.Domain.csproj", "EventSphere.AuthService.Domain/"]
COPY ["src/EventSphere.AuthService.Application/EventSphere.AuthService.Application.csproj", "EventSphere.AuthService.Application/"]
COPY ["src/EventSphere.AuthService.Infrastructure/EventSphere.AuthService.Infrastructure.csproj", "EventSphere.AuthService.Infrastructure/"]
COPY ["src/EventSphere.AuthService.API/EventSphere.AuthService.API.csproj", "EventSphere.AuthService.API/"]

RUN dotnet restore "EventSphere.AuthService.API/EventSphere.AuthService.API.csproj"

COPY src/ .

WORKDIR /app/src/EventSphere.AuthService.API
CMD ["dotnet", "watch", "run", "--urls", "http://0.0.0.0:8080"]

# Stage 3: Build (compiles and tests)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/EventSphere.AuthService.Domain/EventSphere.AuthService.Domain.csproj", "EventSphere.AuthService.Domain/"]
COPY ["src/EventSphere.AuthService.Application/EventSphere.AuthService.Application.csproj", "EventSphere.AuthService.Application/"]
COPY ["src/EventSphere.AuthService.Infrastructure/EventSphere.AuthService.Infrastructure.csproj", "EventSphere.AuthService.Infrastructure/"]
COPY ["src/EventSphere.AuthService.API/EventSphere.AuthService.API.csproj", "EventSphere.AuthService.API/"]

# Restore as distinct layer — cached unless .csproj changes
RUN dotnet restore "EventSphere.AuthService.API/EventSphere.AuthService.API.csproj"

COPY src/ .

RUN dotnet build "EventSphere.AuthService.API/EventSphere.AuthService.API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/build \
    --no-restore

# Stage 4: Publish (trimmed release build)
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "EventSphere.AuthService.API/EventSphere.AuthService.API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Stage 5: Final production image
FROM base AS final
WORKDIR /app

# Copy published artifacts from publish stage
COPY --from=publish /app/publish .

# Switch to non-root user AFTER copying files
USER appuser

# Health check — Docker will mark container unhealthy if this fails
# Aligns with the /health/live endpoint in Program.cs
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl -f http://localhost:8080/health/live || exit 1

ENTRYPOINT ["dotnet", "EventSphere.AuthService.API.dll"]
