# Use the official .NET 8 runtime image as the base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use the official .NET 8 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
COPY ["TestDockerNet.csproj", "./"]
RUN dotnet restore "TestDockerNet.csproj"

# Copy the rest of the source code
COPY . .
WORKDIR "/src/"

# Build the application
RUN dotnet build "TestDockerNet.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "TestDockerNet.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage/image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

# Create a non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# Start the application
ENTRYPOINT ["dotnet", "TestDockerNet.dll"]
