# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Intranet/Api/MeuCaixa.Core/MeuCaixa.Core.csproj Intranet/Api/MeuCaixa.Core/
COPY Intranet/Api/MeuCaixa.Infra/MeuCaixa.Infra.csproj Intranet/Api/MeuCaixa.Infra/
COPY Intranet/Api/MeuCaixa.Application/MeuCaixa.Application.csproj Intranet/Api/MeuCaixa.Application/
COPY Intranet/Api/MeuCaixa.Service/MeuCaixa.Service.csproj Intranet/Api/MeuCaixa.Service/

RUN dotnet restore Intranet/Api/MeuCaixa.Service/MeuCaixa.Service.csproj

COPY Intranet/Api/ Intranet/Api/

RUN dotnet publish Intranet/Api/MeuCaixa.Service/MeuCaixa.Service.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "MeuCaixa.Service.dll"]
