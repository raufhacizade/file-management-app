FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY FileManagement.sln ./
COPY src/FileManagement.Api/FileManagement.Api.csproj src/FileManagement.Api/
COPY src/FileManagement.Application/FileManagement.Application.csproj src/FileManagement.Application/
COPY src/FileManagement.Domain/FileManagement.Domain.csproj src/FileManagement.Domain/
COPY src/FileManagement.Infrastructure/FileManagement.Infrastructure.csproj src/FileManagement.Infrastructure/
RUN dotnet restore FileManagement.sln

COPY . .
RUN dotnet publish src/FileManagement.Api/FileManagement.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FileManagement.Api.dll"]