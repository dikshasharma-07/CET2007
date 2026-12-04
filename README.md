# CET2007 - Login Security Monitoring System

Name: Diksha Sharma
Student ID: bi88hs
Module: CET2007 Functional Application Design and Development (Scenario 2)

## What is this project?

This is a console app written in C# (Visual Studio 2026, .NET 10). It is for a small organisation that wants to check its login data for suspicious activity. The login attempts are not real, they come from a JSON file that is provided (`Data/logins.json`). There is no real login or password system in the project.

Each login attempt has a username, a date and time, an IP address and a result (success or failed).

The menu has these options:

1. Load login data (from JSON)
2. Analyse login activity
3. Search login attempts (by username or IP address)
4. Sort login data (by username, date/time or number of failed attempts)
5. View security report
6. Exit

## Security rules

The analysis uses three rules:

- Rule 1: three or more failed login attempts for the same user.
- Rule 2: a successful login after 3 or more failed attempts in a row for the same user.
- Rule 3: more than 10 login attempts from the same IP address.

The security report lists everything that was flagged and says why it was flagged. The results are also written to `Data/monitoring_log.txt`.

## How to run it

1. Open `LoginMonitor.slnx` in Visual Studio 2026.
2. Set `LoginMonitor` as the startup project.
3. Press Ctrl+F5 to run it.
4. Choose 1 to load the data (press Enter to use `logins.json`), then 2 to analyse and 5 to see the report.

To run the unit tests use Test > Run All Tests.

To try the error handling, load `sample_malformed.json` (broken JSON), `sample_invalid_records.json` (some bad records are skipped) or a file name that does not exist.

## Project structure

- `Models` - `LoginAttempt`
- `Rules` - `SecurityRule` (abstract) and the three rule classes
- `Services` - `SecurityMonitor` (load, analyse, search, sort, report)
- `Storage` - `IRepository<T>` and `JsonRepository<T>`
- `Logging` - `Logger`
- `Menu` - `MenuApp` (the console menu)
- `Exceptions` - `LoginDataException`
- `Data` - JSON data files and the text log
- `LoginMonitor.Tests` - the MSTest unit tests (39 tests)

## Design choices

- Each rule is a child class of the abstract class `SecurityRule` and overrides `Check`. `SecurityMonitor` keeps a list of rules and calls them all the same way (polymorphism). A new rule can be added without changing the rest.
- `Logger` is a Singleton so that the whole program writes to the same log file.
- `JsonRepository<T>` is generic and uses the `IRepository<T>` interface, so the tests can use a fake in-memory repository.
- Search is a linear search. Sorting is a bubble sort written by hand.
- Data problems (missing file, broken JSON, invalid records) are handled with my own `LoginDataException`, so the program does not crash.
- `Program.cs` only starts `MenuApp`.
