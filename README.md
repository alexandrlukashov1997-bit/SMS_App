# SMS App

A REST API for managing customers and SMS templates, sending SMS through MessageBird, and viewing message history.

## Getting started

You need the .NET 10 SDK, SQL Server, and `dotnet-ef` 10.x.

Set `ConnectionStrings:SmsService` in `src/SmsService.Api/appsettings.Development.json`. To send SMS, set `MessageBird:AccessKey` and `MessageBird:Originator`. The default provider URL is set in `MessageBird:BaseUrl` in `appsettings.json`.

Apply the database migrations and start the API from the project root.

```powershell
dotnet ef database update --project src/SmsService.Infrastructure --startup-project src/SmsService.Api -- --environment Development
dotnet run --project src/SmsService.Api --launch-profile http
```

Open Swagger at [http://localhost:5235/swagger](http://localhost:5235/swagger).
