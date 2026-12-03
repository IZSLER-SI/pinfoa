FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Ivf.Pinfoa.Web/Ivf.Pinfoa.Web.csproj", "Ivf.Pinfoa.Web/"]
COPY ["Ivf.Pinfoa.Data/Ivf.Pinfoa.Data.csproj", "Ivf.Pinfoa.Data/"]
RUN dotnet restore "Ivf.Pinfoa.Web/Ivf.Pinfoa.Web.csproj"
COPY . .
WORKDIR "/src/Ivf.Pinfoa.Web"
RUN dotnet build "Ivf.Pinfoa.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Ivf.Pinfoa.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Ivf.Pinfoa.Web.dll"]