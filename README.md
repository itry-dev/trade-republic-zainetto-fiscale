# StockTrading

StockTrading is a personal tool for people who buy and sell stocks, ETFs, ETCs and other financial instruments. It does two things.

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

```bash
cp .env.example .env        # then set STOCKTRADING_DB_CONNECTION
docker compose up -d --build
```

Open <http://localhost:5080>. Database migrations run automatically at startup.

## Disclaimer

This project is a support tool and is **not tax advice**. Always check the figures against the statements from your broker and, if you have doubts, ask a tax professional.
