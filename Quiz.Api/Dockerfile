# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy only project files first (better layer cache)
COPY Quiz.Api.sln ./
COPY Quiz.Api/Quiz.Api.csproj Quiz.Api/
COPY Quiz.Application/Quiz.Application.csproj Quiz.Application/
COPY Quiz.Infrastructure/Quiz.Infrastructure.csproj Quiz.Infrastructure/
COPY Quiz.Domain/Quiz.Domain.csproj Quiz.Domain/

RUN dotnet restore Quiz.Api/Quiz.Api.csproj

# Copy the rest
COPY . ./

# Publish
RUN dotnet publish Quiz.Api/Quiz.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "Quiz.Api.dll"]
