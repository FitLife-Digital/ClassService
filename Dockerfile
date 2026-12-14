# Trin 1: Byg
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/ClassService/ClassService.csproj src/ClassService/
RUN dotnet restore src/ClassService/ClassService.csproj
COPY src/ClassService/ src/ClassService/
RUN dotnet publish src/ClassService/ClassService.csproj -c Release -o /app/publish

# Trin 2: Kør
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ClassService.dll"]