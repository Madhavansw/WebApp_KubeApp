FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY WebApp_KubeApp.csproj ./
RUN dotnet restore WebApp_KubeApp.csproj

COPY . ./
RUN dotnet publish WebApp_KubeApp.csproj \
    -c Release \
    --no-restore \
    -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

ENTRYPOINT ["dotnet", "WebApp_KubeApp.dll"]