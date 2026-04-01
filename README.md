# IronMind

A training journal: workouts, nutrition, goals, personal records and progress shared with friends.

## Run it

You need the .NET 10 SDK and Docker.

```bash
docker compose up -d db
dotnet run --project IronMindGym
```

The first command starts PostgreSQL on this computer, the second one starts the application on http://localhost:5270.
