FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base

ARG APP_ENV=Production
ENV APP_ENV=$APP_ENV

WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
ARG APP_ENV=Production
WORKDIR /src
COPY . .
WORKDIR "/src/Web"
RUN dotnet build "Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_ENVIRONMENT=$APP_ENV
ENTRYPOINT ["dotnet", "Web.dll"]
