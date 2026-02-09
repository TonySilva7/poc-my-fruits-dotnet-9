FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY MyFruits.sln ./
COPY MyFruits.Domain/MyFruits.Domain.csproj MyFruits.Domain/
COPY MyFruits.Application/MyFruits.Application.csproj MyFruits.Application/
COPY MyFruits.Infrastructure/MyFruits.Infrastructure.csproj MyFruits.Infrastructure/
COPY MyFruits.API/MyFruits.API.csproj MyFruits.API/
RUN dotnet restore MyFruits.API/MyFruits.API.csproj
COPY . .
RUN dotnet publish MyFruits.API/MyFruits.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MyFruits.API.dll"]
