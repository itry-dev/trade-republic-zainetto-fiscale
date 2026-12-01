# One image for web + API: the Vue build is served by the ASP.NET Core app from wwwroot,
# so the API is called on the same address as the page (no CORS, no API url to configure).
# Build from the repository root: docker compose build

# ---- 1. Vue frontend ------------------------------------------------------------------------
FROM node:24-alpine AS web
# Same pnpm version used for development, so pnpm-lock.yaml is read the same way.
RUN npm install -g pnpm@12.16.1
WORKDIR /repo/web

# Dependencies first: this layer is reused until the lockfile changes.
COPY web/package.json web/pnpm-lock.yaml web/pnpm-workspace.yaml web/.npmrc ./
RUN pnpm install --frozen-lockfile

COPY web/ ./
# vite.config.ts writes the build to ../src/StockTrading.Api/wwwroot, i.e. /repo/src/StockTrading.Api/wwwroot.
RUN pnpm run build

# ---- 2. ASP.NET Core API ----------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS api
WORKDIR /repo

# Restore first: this layer is reused until the project file changes.
COPY src/StockTrading.Api/StockTrading.Api.csproj src/StockTrading.Api/
RUN dotnet restore src/StockTrading.Api/StockTrading.Api.csproj

COPY src/StockTrading.Api/ src/StockTrading.Api/
COPY --from=web /repo/src/StockTrading.Api/wwwroot/ src/StockTrading.Api/wwwroot/
RUN dotnet publish src/StockTrading.Api/StockTrading.Api.csproj -c Release -o /app --no-restore

# ---- 3. Runtime -------------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=api /app ./

# The aspnet image listens on 8080 over plain HTTP and runs as the non-root "app" user.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app

ENTRYPOINT ["dotnet", "StockTrading.Api.dll"]
