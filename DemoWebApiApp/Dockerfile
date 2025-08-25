FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env
WORKDIR /app

# Expose 80 for http and 443 for https
EXPOSE 80
EXPOSE 443

# Copy the csproj into the conatiner dir
COPY *.csproj ./
RUN dotnet restore

# Copy the rest of application into the conatiner
COPY . ./

# publish the application in release mode by creating a folder called out
RUN dotnet publish -c Release -o out

# Create a final build image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final-env
WORKDIR /app

COPY --from=build-env /app/out .

# Executes when the application starts
ENTRYPOINT ["dotnet","DemoWebApiApp.dll"]

