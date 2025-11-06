# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Define environment variable for application user ID
ENV APP_UID=1000

# Create a non-root user and group
RUN groupadd -g $APP_UID appuser && \
    useradd -u $APP_UID -g appuser -m appuser

# Copy dependent projects
COPY School.API /source/School.API
COPY School.Core /source/School.Core
COPY School.Data /source/School.Data
COPY School.DB /source/School.DB
COPY School.JWT /source/School.JWT
COPY School.Master.Service /source/School.Master.Service
COPY School.Repository /source/School.Repository
COPY School.Send /source/School.Send
COPY School.Service /source/School.Service
COPY KW.FaceAuth /source/KW.FaceAuth

# Set working directory
WORKDIR /source/School.API

# Expose application port
EXPOSE 9000

# Build the application
RUN dotnet publish --use-current-runtime --self-contained false -o /app

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS final

# Install runtime dependencies
RUN apk add --no-cache icu-libs

# Create a non-root user and group
RUN addgroup -g 1000 appuser && \
    adduser -D -u 1000 -G appuser appuser

# Set working directory
WORKDIR /app

# Copy built application from build stage
COPY --from=build /app .
COPY School.API/template /app/template

# Ensure the application directory has the right permissions
RUN chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Set entry point for the container
ENTRYPOINT ["dotnet", "School.API.dll", "--server.urls", "http://+:9000"]

# Health check to verify the application is running
HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:9090/health || exit 1
