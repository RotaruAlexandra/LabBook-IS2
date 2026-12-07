# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY LabBook/LabBook.csproj LabBook/
RUN dotnet restore LabBook/LabBook.csproj
COPY LabBook/ LabBook/
RUN dotnet publish LabBook/LabBook.csproj -c Release -o /app --no-restore

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "LabBook.dll"]
