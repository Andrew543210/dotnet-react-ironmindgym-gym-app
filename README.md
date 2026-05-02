# IronMind

A training journal: workouts, nutrition, goals, personal records and progress shared with friends.

## Run it

You need the .NET 10 SDK and Docker, and Node.js 24 for the client.

```bash
docker compose up -d db
dotnet run --project IronMindGym
```

The first command starts PostgreSQL on this computer, the second one starts the application on http://localhost:5270.

The client runs next to it on http://localhost:5173 and passes its requests on to the API:

```bash
cd client
npm ci
npm run dev
```
