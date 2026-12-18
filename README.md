# Restful Booker – API Test Automation

![API Tests](https://github.com/denisalyaydin/restful-booker-api-tests/actions/workflows/api-tests.yml/badge.svg)

Automated API tests for **[Restful Booker](https://restful-booker.herokuapp.com/apidoc/index.html)**, a public hotel booking API
made for testing practice. Written in **C# with RestSharp and NUnit**, plus a **Postman** collection run with **Newman**,
all executed automatically in **GitHub Actions**.

## Results

| | |
|---|---|
| Automated C# tests | **28 regression tests** (Auth, Create, Read, Update, Delete, Smoke) |
| Known-bug tests | **12** (describe the correct behaviour, fail until the bug is fixed) |
| Postman requests | **15** in 4 folders, incl. JSON schema validation |
| Bugs found | **11** – see [docs/bug-reports.md](docs/bug-reports.md) |

## What is tested

- **Authentication:** token for valid and invalid credentials; access with token, with Basic auth, without auth and with an invalid token (**403**)
- **CRUD:** create → read → find by name → full update (PUT) → partial update (PATCH) → delete → 404 after delete
- **Data checks:** every field returned matches what was sent; PATCH changes only the sent fields
- **Negative cases:** missing fields, malformed JSON, non-existing ids (0, -1, 999999999), wrong credentials
- **Non-functional:** response time under 3 seconds; JSON schema of the booking (Postman)

## Bugs found

The most important findings (all 11 are in [docs/bug-reports.md](docs/bug-reports.md)):

- A missing required field or an empty body crashes the API with **500** instead of returning **400**
- **Negative prices**, **check-out before check-in** and **invalid dates** (saved as `"0NaN-aN-aN"`) are accepted
- Wrong credentials return **200** instead of **401**; a deleted booking returns **405** instead of **404**

Each bug has a test in [`KnownBugTests.cs`](Tests/KnownBugTests.cs). These tests run in a
separate CI step marked *continue-on-error*, so the main suite stays green and the bugs stay visible.

## Project structure

```
restful-booker-api-tests/
├── Clients/BookingApiClient.cs       # all HTTP calls in one place (RestSharp)
├── Models/Booking.cs                 # request / response models
├── Utils/TestData.cs                 # test data with unique names
├── Tests/                            # Auth, Create, Get, Update, Delete, HealthCheck, KnownBug
├── postman/                          # collection + environment for Postman / Newman
├── docs/bug-reports.md               # 11 bug reports
└── .github/workflows/api-tests.yml   # CI: on every push and every Monday
```

**Design decisions**

- `BookingApiClient` hides how requests are built, so the tests read like test cases.
- Every test creates **its own data** with a unique last name and **deletes it** afterwards (`BaseTest`),
  because the API is public and shared with other people.
- Tests are grouped with NUnit categories (`Smoke`, `Auth`, `Create`, `Read`, `Update`, `Delete`, `KnownBug`).

## How to run

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download). For Postman tests: Node.js.

```bash
# all regression tests
dotnet test --filter "TestCategory!=KnownBug"

# only the known-bug tests (they are expected to fail)
dotnet test --filter "TestCategory=KnownBug"

# Postman collection with Newman
npm install -g newman newman-reporter-htmlextra
newman run postman/RestfulBooker.postman_collection.json -e postman/RestfulBooker.postman_environment.json -r cli,htmlextra
```

The tests can also be run from **Visual Studio → Test Explorer**.

## Tech stack

C# · .NET 8 · NUnit · RestSharp · Postman · Newman · GitHub Actions
