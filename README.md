<div align="center">
  <img src="https://img.icons8.com/color/96/000000/blazor.png" alt="Blazor Logo" width="80" />
  <h1>⚡ SkillSnap Portfolio Platform</h1>
  <p>A modern, full-stack developer portfolio platform built with <strong>Blazor WebAssembly</strong> and <strong>ASP.NET Core 9 Web API</strong>.</p>
</div>

<hr />

## ✨ Key Features

- 🎨 **Premium Dark Mode UI**: Sleek, modern interface using the Inter font family, vibrant gradients, and glassmorphism effects.
- 🔒 **Secure JWT Authentication**: Role-based access control (Admin vs User) with stateless JWT tokens and `localStorage` session management.
- 🗄️ **PostgreSQL Database**: Robust data storage managed by Entity Framework Core with automatic migrations.
- 🐳 **Docker Containerization**: Multi-stage Dockerfiles and `docker-compose` setup for isolated, reproducible deployments.
- 🚀 **Performance Optimized**: Features real-time search, debounced inputs, pagination, and GZIP compression via Nginx Alpine.
- 🔔 **Interactive UX**: Built-in Toast notification system, loading states, custom progress bars for skills, and delete confirmation dialogs.

## 🏗️ Architecture

```text
docker-compose
├── skillsnaps_api    (:7259)  ← ASP.NET Core 9 Web API
├── skillsnaps_client (:5037)  ← Nginx Alpine serving Blazor WASM
└── db_data (volume)           ← PostgreSQL Persistence
```

## 🚀 Getting Started with Docker

Deploy the entire stack with a single command using Docker.

1. **Clone the repository:**
   ```bash
   git clone https://github.com/adnanaufal/SkillSnaps.git
   cd SkillSnaps
   ```

2. **Set up Environment Variables:**
   Copy the example environment file and update it with your secure credentials.
   ```bash
   cp .env.example .env
   ```
   *(Ensure `JWT_KEY` is at least 32 characters long).*

3. **Start the Containers:**
   ```bash
   docker-compose up -d --build
   ```

4. **Access the Application:**
   - **Frontend UI:** `http://localhost:5037`
   - **API / Swagger UI:** `http://localhost:7259/swagger`

## 👨‍💻 Local Development (Without Docker)

If you prefer to run the applications locally without Docker:

1. Ensure you have the **.NET 9 SDK** and a running instance of **PostgreSQL**.
2. Update the `DefaultConnection` string in `SKillSnaps.Api/appsettings.Development.json` to point to your local PostgreSQL instance.
3. Open a terminal and start the API:
   ```bash
   cd SKillSnaps.Api
   dotnet run
   ```
4. Open a second terminal and start the Blazor Client:
   ```bash
   cd SkillSnaps.Client
   dotnet run
   ```

## 🛠️ Tech Stack
- **Frontend**: Blazor WebAssembly, HTML5, CSS3, Bootstrap
- **Backend**: ASP.NET Core 9 Web API, Entity Framework Core
- **Database**: PostgreSQL
- **Infrastructure**: Docker, Docker Compose, Nginx

<br />
<div align="center">
  <i>Developed by Adnan Naufal.</i>
</div>
