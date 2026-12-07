# SMS App

A REST API for managing customers and SMS templates, sending SMS through MessageBird, and viewing message history.

Choose [Docker Compose](#run-with-docker-compose) or the [alternative local setup](#alternative-run-without-docker) with the .NET SDK and SQL Server.

## Run with Docker Compose

Start Docker Desktop on Windows or the Docker Engine on Linux. Use Linux containers on an x86-64 machine. Open a terminal in the cloned repository folder that contains `compose.yaml` and run:

```sh
docker compose up --build
```

Compose starts SQL Server and the API applies the EF Core migrations. When the API logs show `Now listening on`, open [Swagger](http://localhost:5235/swagger). The first run may take a few minutes while Docker downloads the images.

To check container status or view the API logs, open a second terminal in the same folder:

```sh
docker compose ps
docker compose logs api
```

Stop the stack with `docker compose down`. SQL Server data is kept in a named volume.

The containers have local demo defaults. To use a different host port, set `SMS_API_PORT` in a `.env` file at the repository root. To send real SMS, set `MESSAGEBIRD_ACCESS_KEY` and `MESSAGEBIRD_ORIGINATOR` there. Compose passes these settings at runtime. The Docker build excludes local `appsettings*.json` files.

## Try the API in Swagger

Use **Try it out** and **Execute** for each request. The preview exercises the API, database, and template rendering without sending an SMS or requiring a MessageBird key.

1. Create a customer with `POST /api/Customers` and copy the `id` from the response. Use a new `creditNumber` if you repeat the walkthrough.

   ```json
   {
     "creditNumber": "DEMO-001",
     "phoneNumber": "+12025550123",
     "name": "Alex",
     "amount": 125.50,
     "dueDate": "2027-01-15"
   }
   ```

2. Create a template with `POST /api/SmsTemplates` and copy the `id` from the response.

   ```json
   {
     "name": "Payment reminder",
     "body": "Hello {Name}, your payment is due on {DueDate}."
   }
   ```

3. Call `POST /api/SmsMessages/preview` with the customer and template IDs you copied.

   ```json
   {
     "customerId": "<customer-id>",
     "smsTemplateId": "<template-id>"
   }
   ```

   Expect HTTP `200` and the rendered message `Hello Alex, your payment is due on 15.01.2027.`

## Alternative: Run without Docker

### Prerequisites

- .NET 10 SDK
- SQL Server or SQL Server LocalDB on Windows
- `dotnet-ef` 10.x. If needed, install it with `dotnet tool install --global dotnet-ef --version 10.0.15`.

### Configuration

> **Required before running locally:** Open `src/SmsService.Api/appsettings.Development.json` and add or update `ConnectionStrings:SmsService` with your SQL Server connection string. Use the example below if you have Windows LocalDB.

```json
{
  "ConnectionStrings": {
    "SmsService": "Server=(localdb)\\MSSQLLocalDB;Database=SmsService;Trusted_Connection=True;"
  },
  "MessageBird": {
    "BaseUrl": "https://rest.messagebird.com/",
    "AccessKey": "",
    "Originator": ""
  }
}
```

For real SMS sending, fill in `MessageBird:Originator` with your sender name or number and supply `MessageBird:AccessKey` through the `MessageBird__AccessKey` environment variable or in your local settings file. Keep real keys out of Git. These values can stay empty for CRUD and SMS preview. The default `MessageBird:BaseUrl` is already set in `appsettings.json`.

### Start the API

Apply the migrations and start the API from the repository root.

```powershell
dotnet ef database update --project src/SmsService.Infrastructure --startup-project src/SmsService.Api -- --environment Development
dotnet run --project src/SmsService.Api --launch-profile http
```

Open Swagger at [http://localhost:5235/swagger](http://localhost:5235/swagger).

## Tests

Run the tests with `dotnet test SMS_App.slnx`.

## Architecture and code style

I started this application from one of several local .NET starter projects I keep for different architectures. I chose this scaffold because I wanted to keep the SMS workflow separate from SQL Server and MessageBird. The API handles HTTP requests, the Application layer coordinates use cases, the Domain layer holds the core entities, and Infrastructure implements persistence and SMS delivery. This makes it possible to test the application services without a database or a live SMS provider.

I kept the scaffold’s C# conventions. Primary constructors make injected dependencies visible in the class declaration, `required` and `init` express which request properties must be supplied at initialization, and block-scoped namespaces keep the source files consistent. The customer and SMS template features follow the same controller, service, and repository structure, as a result CRUD methods look similar.
