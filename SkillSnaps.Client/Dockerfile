# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY ["SkillSnaps.Client/SkillSnaps.Client.csproj", "SkillSnaps.Client/"]
COPY ["SkillSnaps.Shared/SkillSnaps.Shared.csproj", "SkillSnaps.Shared/"]
RUN dotnet restore "SkillSnaps.Client/SkillSnaps.Client.csproj"

# Copy the rest of the source code
COPY . .
WORKDIR "/src/SkillSnaps.Client"

# Build and publish
RUN dotnet build "SkillSnaps.Client.csproj" -c Release -o /app/build
RUN dotnet publish "SkillSnaps.Client.csproj" -c Release -o /app/publish

# Serve stage using Nginx
FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html

# Copy custom Nginx configuration
COPY SkillSnaps.Client/nginx.conf /etc/nginx/nginx.conf

# Copy published Blazor WASM files to Nginx web root
COPY --from=build /app/publish/wwwroot .

EXPOSE 80
