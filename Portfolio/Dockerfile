# syntax=docker/dockerfile:1
# Portfolio API - .NET 10 build stage (build context is the Portfolio folder)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Portfolio.csproj ./
RUN dotnet restore Portfolio.csproj
COPY . ./
RUN dotnet publish Portfolio.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_RUNNING_IN_CONTAINER=true
EXPOSE 8080
# Listen on $PORT when the host provides one (Vercel and most PaaS do), otherwise 8080.
CMD ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} exec dotnet Portfolio.dll"]
