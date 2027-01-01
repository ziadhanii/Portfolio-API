# syntax=docker/dockerfile:1
# Portfolio API - build stage (build context is the Portfolio folder)
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY Portfolio.csproj ./
RUN dotnet restore Portfolio.csproj
COPY . ./
RUN dotnet publish Portfolio.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
# Uploaded images and PDFs are written under wwwroot, so the app user has to own it.
RUN mkdir -p /app/wwwroot/Images /app/wwwroot/Pdfs && chown -R $APP_UID:$APP_UID /app
USER $APP_UID
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_RUNNING_IN_CONTAINER=true
EXPOSE 8080
# Listen on $PORT when the host provides one (Vercel and most PaaS do), otherwise 8080.
CMD ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} exec dotnet Portfolio.dll"]
