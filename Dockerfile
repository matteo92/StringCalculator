FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY *.sln .
COPY src/StringCalculator.Domain/*.csproj src/StringCalculator.Domain/
COPY src/StringCalculator.Application/*.csproj src/StringCalculator.Application/
COPY src/StringCalculator.ConsoleApp/*.csproj src/StringCalculator.ConsoleApp/
COPY tests/StringCalculator.Tests/*.csproj tests/StringCalculator.Tests/

# Restore dependencies
RUN dotnet restore

# Copy the rest of the source code
COPY . .

# Build and publish
WORKDIR /src/src/StringCalculator.ConsoleApp
RUN dotnet publish -c Release -o /app/publish

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "StringCalculator.ConsoleApp.dll"]
