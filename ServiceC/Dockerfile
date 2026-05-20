FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ServiceC/ServiceC.csproj ServiceC/
RUN dotnet restore ServiceC/ServiceC.csproj

COPY ServiceC/ ServiceC/
RUN dotnet publish ServiceC/ServiceC.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ServiceC.dll"]
