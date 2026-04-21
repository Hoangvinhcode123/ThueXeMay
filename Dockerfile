FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Thuexemay/Thuexemay.csproj", "Thuexemay/"]
RUN dotnet restore "Thuexemay/Thuexemay.csproj"
COPY . .
WORKDIR "/src/Thuexemay"
RUN dotnet build "Thuexemay.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Thuexemay.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
RUN mkdir -p /app/wwwroot/img/uploads
ENTRYPOINT ["dotnet", "Thuexemay.dll"]
