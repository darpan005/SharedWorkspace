# SharedWorkspace

# Shared Workspace for Humans and AI Agents

A collaborative workspace where humans and AI agents can work together on the same document in real time. The application allows multiple users and AI agents to edit, update, and manage documents simultaneously.

## 🚀 Project Overview

The Shared Workspace provides a platform for real-time collaboration between human users and AI agents. It uses real-time communication to synchronize document changes and PostgreSQL to store documents and editing history.

The backend is developed using **ASP.NET Core Web API**, the frontend uses **React.js**, and **PostgreSQL** is used as the database.

## ✨ Features

- **Document Management:** Create, view, update, and delete documents.
- **Real-Time Collaboration:** Multiple users can collaborate on the same document.
- **AI Agent Integration:** Supports editing updates from both humans and AI agents.
- **Live Synchronization:** Uses SignalR to broadcast document updates.
- **Update History:** Stores document editing updates in the database.
- **Document Snapshots:** Supports storing document snapshots for recovery.
- **RESTful APIs:** Provides APIs for document management.

## 🛠️ Technology Stack

| Category | Technology |
|---|---|
| Frontend | React.js |
| Backend | ASP.NET Core Web API |
| Programming Language | C# |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Real-Time Communication | SignalR |
| API Testing | Postman |
| Version Control | Git & GitHub |

## 🏗️ Project Architecture

```text
             React Frontend
                   |
          HTTP Requests / SignalR
                   |
          ASP.NET Core Web API
                   |
       -------------------------
       |                       |
  Controllers             SignalR Hub
       |                       |
   Services              Real-Time Updates
       |
 Entity Framework Core
       |
    PostgreSQL
```

## 📂 Backend Project Structure

```text
SharedWorkspace.Api/
│
├── Controllers/
│   └── DocumentsController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── DTOs/
│   ├── CreateDocumentDto.cs
│   ├── UpdateDocumentDto.cs
│   └── DocumentResponseDto.cs
│
├── Hubs/
│   └── DocumentHub.cs
│
├── Interfaces/
│   └── IDocumentService.cs
│
├── Models/
│   ├── Document.cs
│   ├── DocumentUpdate.cs
│   └── DocumentSnapshot.cs
│
├── Services/
│   └── DocumentService.cs
│
├── Migrations/
│
├── appsettings.json
└── Program.cs
```

## ⚙️ Installation and Setup

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/SharedWorkspace.git
cd SharedWorkspace
```

### 2. Start PostgreSQL

You can use Docker to run PostgreSQL:

```bash
docker run --name sharedworkspace-db \
  -e POSTGRES_USER=workspace \
  -e POSTGRES_PASSWORD=workspace123 \
  -e POSTGRES_DB=sharedworkspace \
  -p 5432:5432 \
  -d postgres:17
```

### 3. Configure Database Connection

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=sharedworkspace;Username=workspace;Password=workspace123"
  }
}
```

### 4. Install Backend Dependencies

Navigate to the backend directory:

```bash
cd SharedWorkspace.Api
```

Install the required packages:

```bash
dotnet restore
```

### 5. Apply Database Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 6. Run the Backend

```bash
dotnet run
```

The ASP.NET Core API will start on the configured local URL.

### 7. Run
