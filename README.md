# Stargate
# Astronaut Career Tracking System (ACTS)

A REST API that keeps a record of people and their astronaut duties. Not everyone in the system is an astronaut: a person gets astronaut records only when they receive their first duty.

**Built with:** ASP.NET Core (.NET 9), Entity Framework Core, SQL Server / Azure SQL, AutoMapper, xUnit and Moq

## Getting started

You need the .NET 9 SDK and a SQL Server database. LocalDB, which can be installed with Visual Studio, is enough.

**1. Set the connection string.** It is kept in user secrets and is never committed.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=Acts;Trusted_Connection=True;" --project ACTS.API
```

**2. Create the database and seed data.**

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update --project ACTS.API
```

**3. Run the API.**

```powershell
dotnet run --project ACTS.API --launch-profile http
```

The API runs at `http://localhost:5252`, with interactive documentation at `http://localhost:5252/scalar`.

## Endpoints

| Method | Route | Purpose | Success |
|---|---|---|---|
| GET | `/Person` | Retrieve all people | 200 |
| GET | `/Person/{name}` | Retrieve a person by name | 200 |
| POST | `/Person` | Add a person | 201 |
| GET | `/AstronautDuty/{name}` | Retrieve a person and their duties | 200 |
| POST | `/AstronautDuty` | Add an astronaut duty | 201 |
| PUT | `/Person/{name}` | Rename a person | 200 |

Add a person:

```json
{ "name": "Tom Reed" }
```

Add a duty:

```json
{
  "name": "Tom Reed",
  "rank": "1LT",
  "dutyTitle": "Pilot",
  "dutyStartDate": "2024-01-15"
}
```

Errors use standard HTTP status codes:

| Status | Meaning |
|---|---|
| 400 | Invalid input |
| 404 | No person with that name |
| 409 | Duplicate name, or a duty rule was broken |
| 500 | Unexpected error. Details are logged, not returned |

## How the rules are enforced

| # | Rule | Where |
|---|---|---|
| 1 | A person is uniquely identified by name | Unique, case-insensitive index, plus a check in `PersonRepository` |
| 2 | No astronaut records without an assignment | `AstronautDetail` is created with the first duty |
| 3 | Only one current duty at a time | Unique index on `PersonId` where `DutyEndDate` is null |
| 4 | The current duty has no end date | `AstronautRepository` |
| 5 | The previous duty ends the day before the new one starts | `AstronautRepository` |
| 6 | A duty titled `RETIRED` means the person is retired | `AstronautRepository`, ignoring case |
| 7 | The career ends the day before retirement starts | `AstronautRepository` |

The code returns clear error messages. The database indexes still protect rules 1 and 3 if two requests arrive at the same time.

## Design

```
Request -> ProcessLoggingMiddleware -> Controller -> Repository -> Database
```

- **Repositories instead of MediatR.** With only a few endpoints, a request, handler and result class for each action added more files than value. In a larger system, MediatR would be a reasonable choice.
- **EF Core only.** Replacing the hand-written Dapper SQL means every query is parameterized.
- **Separate request and response classes.** Callers can only send the fields they are allowed to set.
- **`AstronautDetail` is kept as a table.** It repeats data that could be calculated from the duties, but the specification requires it. The detail and the duties are updated in one transaction so they stay in step.

## Process logging

`ProcessLoggingMiddleware` records every API call in the `ProcessLog` table, both successes and errors, including exception details. Logs are written through their own database context, so an error is still recorded when the request's transaction is rolled back.

## Tests

```powershell
dotnet test ACTS.API.UnitTestings
```

The controller tests use mocked repositories, so they don't need a database.

## Flaws found and fixed

| Flaw | Fix |
|---|---|
| SQL injection: the name was placed directly into the SQL text | EF Core parameterized queries |
| The duplicate-duty check ignored the person, so two astronauts could not start the same title on the same day | Checks only that person's duties |
| A first duty of `RETIRED` set the career end to the start date, not the day before | Rule 7 is applied in every case |
| A backdated duty could give the previous duty an end date before its start | Rejected with a clear message |
| Nothing in the database enforced unique names or a single current duty | Unique indexes |
| Every exception returned a 500 with the raw error message | Correct status codes, and no internal details in unexpected errors |
| Seed data used the current time, so the EF model changed on every build | Fixed dates |

## Assumptions

- A retired person cannot receive a new duty.
- A new duty must start after the current duty starts, so backdated duties are rejected.
- `RETIRED` is accepted as a first duty. Rule 7 then puts the career end one day before the career start.
- Names match exactly, ignoring case. There is no partial search.
- There is no delete endpoint, because the system is a record of career history.

## Next steps

- Repository tests covering the duty rules
- Angular user interface
- Authentication for the endpoints that add data
