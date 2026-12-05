FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY DevOpsFinal.Web.csproj ./
RUN dotnet restore DevOpsFinal.Web.csproj

COPY . .
RUN dotnet publish DevOpsFinal.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "DevOpsFinal.Web.dll"]