FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Contracts/Contracts.csproj Contracts/
COPY ServiceA/ServiceA.csproj ServiceA/
COPY ServiceC/Protos/ ServiceC/Protos/
RUN dotnet restore ServiceA/ServiceA.csproj

COPY Contracts/ Contracts/
COPY ServiceA/ ServiceA/
RUN dotnet publish ServiceA/ServiceA.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ServiceA.dll"]
