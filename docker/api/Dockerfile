FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

COPY ["src/OneDayCloud.Api/OneDayCloud.Api.csproj", "OneDayCloud.Api/"]
RUN dotnet restore "OneDayCloud.Api/OneDayCloud.Api.csproj"

COPY ["src/OneDayCloud.Api/", "OneDayCloud.Api/"]

WORKDIR /src/OneDayCloud.Api
RUN dotnet publish "OneDayCloud.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "OneDayCloud.Api.dll"]