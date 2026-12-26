# ACTS UI

The Angular front end for the Astronaut Career Tracking System. It shows every career on one timeline. Open a person to see each duty, add a new duty, record a retirement, or change their name.

## Run it

You need Node.js 24 LTS, and the ACTS API running at `http://localhost:5252`.

```powershell
npm install
npm start
```

The page opens at `http://localhost:4200`. In development, calls to `/Person` and `/AstronautDuty` are passed to the API by `proxy.conf.json`, so the API needs no CORS setup.

## Commands

| Command | What it does |
|---|---|
| `npm start` | Runs the app and reloads on changes |
| `npm test` | Runs the unit tests |
| `npm run build` | Builds for production into `dist/acts-ui/browser` |

## Where things are

| File | Purpose |
|---|---|
| `src/app/acts-api.ts` | Every call to the API, and error messages |
| `src/app/career-store.ts` | What is on screen, and the progress of each call |
| `src/app/roster/` | The list, filters and timeline |
| `src/app/add-person/`, `src/app/add-duty/` | The two main forms |
| `src/app/rename-person/` | Changes a person's name |
| `src/app/time-axis.ts` | Places dates on the timeline |
| `src/app/dates.ts` | Dates as whole days, unaffected by time zones |
