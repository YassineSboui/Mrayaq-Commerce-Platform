# MRAYAQ

Brand site and back office for a Tunisian menswear label, built instead of paying for Shopify. Vue 3.5 + TypeScript over a .NET 8 minimal API and SQL Server: 16 endpoints, 9 behind JWT admin auth. An order carries only product IDs and quantities; every line is priced from the database. Admin passwords are hashed with PBKDF2-HMACSHA256, 100,000 iterations and a 16-byte per-user salt.

Case study and demo film: <https://yassinesboui.vercel.app/work/mrayaq>

## Structure

- `frontend` — Vue 3 + Vite (TypeScript)
- `backend` — ASP.NET Core .NET 8 minimal API

## Run (dev)

### Backend

```bash
cd backend
# If needed: dotnet dev-certs https --trust
# Set your connection string (recommended: user secrets)
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Server=YOUR_SERVER;Database=MraYaQ;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
# Restore then run
 dotnet restore
 dotnet run
```

The API will run on [https://localhost:5001](https://localhost:5001) by default.

### Frontend

```bash
cd frontend
npm install
npm run dev
```

The site runs on [http://localhost:5173](http://localhost:5173).

## API

All 16 routes are under `/api`. The 9 marked **admin** need the JWT returned by `POST /api/auth/login`, sent as `Authorization: Bearer <token>`, for an account with the `Admin` role.

| Method | Route | Access |
| --- | --- | --- |
| `GET` | `/api/health` | public |
| `POST` | `/api/auth/login` | public: returns the admin JWT |
| `POST` | `/api/contact` | public |
| `GET` | `/api/categories` | public |
| `POST` | `/api/categories` | admin |
| `PUT` | `/api/categories/{id}` | admin |
| `DELETE` | `/api/categories/{id}` | admin |
| `GET` | `/api/products?search=&categoryId=&minPrice=&maxPrice=` | public |
| `GET` | `/api/products/{id}` | public |
| `POST` | `/api/products` | admin |
| `PUT` | `/api/products/{id}` | admin |
| `DELETE` | `/api/products/{id}` | admin |
| `POST` | `/api/orders` | public: product IDs and quantities only, each line priced from the database |
| `GET` | `/api/orders?take=` | admin: the latest orders (10 by default, up to 50) |
| `GET` | `/api/orders/{id}` | admin |
| `PUT` | `/api/orders/{id}/status` | admin |

## Database

The contact form writes messages to SQL Server (table `ContactMessages`).
Products, categories, and orders are also stored in SQL Server.
If you prefer environment variables, set:

```bash
MRAYAQ_CONNECTION_STRING=Server=YOUR_SERVER;Database=MraYaQ;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True
```

### Optional env var

If you want a different API base URL, set:

```bash
VITE_API_BASE=https://localhost:5001
```
