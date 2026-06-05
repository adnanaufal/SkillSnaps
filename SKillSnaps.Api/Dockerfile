# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY ["SKillSnaps.Api/SkillSnaps.Api.csproj", "SKillSnaps.Api/"]
COPY ["SkillSnaps.Shared/SkillSnaps.Shared.csproj", "SkillSnaps.Shared/"]
RUN dotnet restore "SKillSnaps.Api/SkillSnaps.Api.csproj"

# Copy the rest of the source code
COPY . .
WORKDIR "/src/SKillSnaps.Api"

# Build and publish
RUN dotnet build "SkillSnaps.Api.csproj" -c Release -o /app/build
RUN dotnet publish "SkillSnaps.Api.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Expose ports
EXPOSE 8080

ENTRYPOINT ["dotnet", "SkillSnaps.Api.dll"]
