FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/SmsService.Api/SmsService.Api.csproj src/SmsService.Api/
COPY src/SmsService.Application/SmsService.Application.csproj src/SmsService.Application/
COPY src/SmsService.Domain/SmsService.Domain.csproj src/SmsService.Domain/
COPY src/SmsService.Infrastructure/SmsService.Infrastructure.csproj src/SmsService.Infrastructure/
RUN dotnet restore src/SmsService.Api/SmsService.Api.csproj

COPY src/ src/
RUN dotnet publish src/SmsService.Api/SmsService.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "SmsService.Api.dll"]
