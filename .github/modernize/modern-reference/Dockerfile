# Modernized: multi-stage container build replaces IIS/System.Web hosting.
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY BlueHorizon.BookingApi.csproj .
RUN dotnet restore BlueHorizon.BookingApi.csproj
COPY . .
RUN dotnet publish BlueHorizon.BookingApi.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "BlueHorizon.BookingApi.dll"]
