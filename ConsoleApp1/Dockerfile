# ---------- BUILD STAGE ----------
    FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
    WORKDIR /src

    # copy project file and restore (improves build caching)
    COPY *.csproj ./
    RUN dotnet restore

    # copy all source and build
    COPY . .
    RUN dotnet publish -c Release -o /app/publish

    # ---------- RUNTIME STAGE ----------
    FROM mcr.microsoft.com/dotnet/runtime:9.0 AS final
    WORKDIR /app

    COPY --from=build /app/publish .

    # run the console app
    ENTRYPOINT ["dotnet", "ConsoleApp1.dll"]
