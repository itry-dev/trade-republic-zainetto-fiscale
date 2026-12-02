# StockTrading

**Zainetto fiscale per Trade Republic** – scopri quante minusvalenze puoi ancora recuperare e quando scadono. Importi il CSV delle transazioni di Trade Republic e l'app calcola plusvalenze, minusvalenze e zainetto fiscale secondo le regole italiane.

> Independent project, **not affiliated with Trade Republic Bank GmbH**.
>
> Website: <https://itry-dev.github.io/trade-republic-zainetto-fiscale/>

StockTrading is a personal tool for people who buy and sell stocks, ETFs, ETCs and other financial instruments, built first of all for Italian Trade Republic customers. It does two things.

1. **Shows what you actually gained and lost.** You import the transaction history from your broker, or enter trades by hand, and the app works out the realized gain or loss of every sale, year by year and platform by platform.
2. **Shows the capital losses you can still recover under Italian tax rules.** This is the main reason the project exists.

## Why it matters for Italian investors

In Italy, capital gains on financial instruments are taxed at **26%**. Capital losses are not thrown away. They go into a *tax backpack* (*zainetto fiscale*) and can offset future gains **until 31 December of the fourth year after the year of the loss**. Once that date passes, the loss is gone for good, and so is the tax it could have saved.

Brokers often show this information only partially. Many investors have no clear idea how much loss they have built up, when each part of it expires, or which gains can absorb it. The rules are also less simple than they look:

- **Not every gain can absorb a loss.** Gains on stocks, bonds, ETCs and ETNs count as *redditi diversi* and can offset losses. Gains on ETFs and other UCITS funds count as *redditi di capitale*, so they are always taxed in full, even though losses on those same ETFs still go into the backpack.
- **Each broker keeps its own backpack** under the *regime amministrato*.
- **Gains are measured at weighted average cost** per instrument (ISIN). Fees count as part of the cost; the financial transaction tax (Tobin tax) does not.

StockTrading applies these rules and shows:

- total gains, total losses and the net realized result
- losses already used, losses **still available**, and losses that have **expired**
- every loss lot with its **expiry date**, so you know which ones to use first
- the **tax you can still save** with the losses you have available
- warnings when your history looks incomplete, for example a sale with no matching purchase

With this information you can plan a sale before a loss expires instead of finding out too late.

## Features

- Import broker CSV exports. Trade Republic is supported today, and the importer design makes it easy to add other platforms. Duplicate imports are detected.
- Add, edit and delete trades by hand, with filters and pagination.
- Tax backpack summary for each platform or for all platforms together.
- Light and dark theme.

## Tech stack

- **API:** ASP.NET Core (.NET 11), Entity Framework Core, MySQL
- **Web:** Vue 3 + TypeScript + Vite, Bootstrap
- **Deployment:** a single Docker image that serves both the web app and the API

## Quick start (Docker)

You need Docker with Docker Compose.

```bash
cp .env.example .env        # then choose MYSQL_PASSWORD and MYSQL_ROOT_PASSWORD
docker compose up -d --build
```

Open <http://localhost:5080>. The stack starts the app and a MySQL database whose data is kept in the `db-data` volume. Database migrations run automatically at startup.

### Try it with demo data

`samples/trade-republic-demo.csv` is a Trade Republic export with made-up trades. It shows every rule: a loss that has already expired, a loss that expires at the end of 2026, ETF gains that cannot be offset, and ETC gains that can. To try it without touching your own data, start a separate demo instance with its own database:

```bash
docker compose -p stocktrading-demo -f docker-compose.yml --env-file samples/demo.env up -d --build
```

Open <http://localhost:5081> and import the file from the "Import" page. To remove the demo and its data, run `docker compose -p stocktrading-demo -f docker-compose.yml down -v`.

### Using an existing MySQL server

Create a `docker-compose.override.yml` next to `docker-compose.yml`. Docker Compose reads it automatically, and git ignores it.

```yaml
services:
  app:
    environment:
      ConnectionStrings__Default: ${STOCKTRADING_DB_CONNECTION:?Set STOCKTRADING_DB_CONNECTION in .env}
    depends_on: !reset {}
    extra_hosts:
      - "host.docker.internal:host-gateway"   # reach a MySQL published on the host
  db:
    profiles: ["bundled-db"]                  # do not start the bundled database
```

Then add the connection string to `.env`:

```bash
STOCKTRADING_DB_CONNECTION=server=host.docker.internal;port=3306;database=stock_trading;user=...;password=...
```

The database is created automatically if the user has the rights to create it.

## Security

**The app has no login.** Anyone who can open the page can see and change your trades. For this reason the Docker setup publishes it on `127.0.0.1` only, so it is reachable from your own machine and not from the network.

If you want to use it from other devices, do not open the port to the internet. Put it behind a VPN (for example WireGuard or Tailscale) or a reverse proxy that requires authentication.

## Running without Docker (development)

- API: set the connection string with `dotnet user-secrets set "ConnectionStrings:Default" "<connection string>" --project src/StockTrading.Api`, then `dotnet run --project src/StockTrading.Api`.
- Web: `cd web && pnpm install && pnpm dev`, then open <http://localhost:5173>.
- Tests: `dotnet test` and `cd web && pnpm test`.

## Disclaimer

This project is a support tool and is **not tax advice**. Always check the figures against the statements from your broker and, if you have doubts, ask a tax professional.

## License

[MIT](LICENSE)
