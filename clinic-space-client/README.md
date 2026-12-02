# Clinic Space

The React and TypeScript user interface for the Clinic Space application. It allows
authorized staff to submit clinical space requests and admin staff to review
and update those requests.

## Features

- JWT-Token based authentication
- Protected routes for dashboard and request pages
- Requester view of submitted clinic space requests
- Admin view of all active requests
- Request approval and rejection with status notes
- Region, site, building, budget, and date selection for new requests

## Technology

- React 19
- TypeScript 4.9
- React Router 7
- JWT bearer authentication

## Prerequisites

- Node.js and npm
- A running Clinic Space API at `http://localhost:5190`
- PostgreSQL and the API's database configuration
- Optional: Docker for the local SMTP development server

## Install

From the repository root:

```bash
cd clinic-space-client
npm install
```

The endpoint of Backend For the Frontend `/api` is configured in `package.json` as `http://localhost:5190`

## Run locally

Start the API from the repository root:

```bash
cd ClinicSpaceService
dotnet run --project src/ClinicSpace.API
```

Then run the client in another terminal:

```bash
cd clinic-space-client
npm start
```

Open [http://localhost:3000](http://localhost:3000). The API normally runs at
`http://localhost:5190`, with its OpenAPI documentation available at
`/scalar/v1` or `/swagger` in Development.

To start the local SMTP server used for email development:

```bash
docker compose up -d smtp4dev
```

smtp4dev is available at [http://localhost:5000](http://localhost:5000).


## Routes

| Route | Access | Purpose |
| --- | --- | --- |
| `/login` | Public | Sign in |
| `/dashboard` | Authenticated | View requests and open request details |
| `/requests/new` | Authenticated | Submit a clinic space request |

## API configuration

The client calls the API through relative paths such as
`/api/v1/space-request`, `/api/v1/location/region`, and `/api/v1/budget`.
Keep the API running locally and leave the development proxy enabled.

For a production deployment, configure the API base URL or reverse proxy so
that the relative `/api` paths reach the Clinic Space API.

## Available scripts

### `npm start`

Starts the development server with live reloading.

### `npm run build`

Creates an optimised production build in `build/`.