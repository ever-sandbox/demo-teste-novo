# loja-api (.NET 8). Contexto do build = raiz do repositório (convenção do Hermes).
FROM mcr.microsoft.com/dotnet/sdk:11.0.101 AS build
WORKDIR /src
COPY apps/backend/loja-api/src/ src/
RUN dotnet publish src/Teste.LojaApi.Api/Teste.LojaApi.Api.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:11.0.1
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=8080
USER $APP_UID
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
  CMD ["dotnet", "Teste.LojaApi.Api.dll", "--saude"]
ENTRYPOINT ["dotnet", "Teste.LojaApi.Api.dll"]
