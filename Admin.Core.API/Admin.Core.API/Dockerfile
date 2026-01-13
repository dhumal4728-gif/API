# ============================
#       BUILD STAGE
# ============================
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build

WORKDIR /src

# Copy only csproj files first (better caching)
COPY Admin.Core.API/*.csproj ./Admin.Core.API/
COPY Admin.Core.Domain/*.csproj ./Admin.Core.Domain/

# Restore
RUN dotnet restore ./Admin.Core.API/Admin.Core.API.csproj

# Copy full source
COPY . .

# Publish
RUN dotnet publish ./Admin.Core.API/Admin.Core.API.csproj -c Release -o /app/publish

# ============================
#       RUNTIME STAGE
# ============================
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS final

WORKDIR /app

# Set timezone to IST (Asia/Kolkata)
ENV TZ=Asia/Kolkata

RUN apt-get update && apt-get install -y tzdata \
    && ln -snf /usr/share/zoneinfo/$TZ /etc/localtime \
    && echo $TZ > /etc/timezone \
    && dpkg-reconfigure -f noninteractive tzdata

# Copy published output
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Entry
ENTRYPOINT ["dotnet", "Admin.Core.API.dll"]
