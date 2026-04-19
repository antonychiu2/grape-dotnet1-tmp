FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src
COPY GrapeDotnet1.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine
WORKDIR /app
RUN addgroup -S app && adduser -S -G app app
COPY --from=build /app .
USER app
EXPOSE 8088
ENV ASPNETCORE_URLS=http://+:8088
HEALTHCHECK --interval=10s --timeout=3s CMD wget -q -O - http://localhost:8088/health || exit 1
ENTRYPOINT ["dotnet", "GrapeDotnet1.dll"]
