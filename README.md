# LINQ Mastery Studio

Interactive C# LINQ learning web application powered by **.NET 9**, **Roslyn**, and **Monaco Editor**.

## Features
- 21 step-by-step LINQ topics (in **English** and **Thanglish**) using realistic E-Commerce models (`Customer`, `Order`, `OrderItem`, `Product`, `Category`), including modern .NET 9 operators (`CountBy`, `AggregateBy`, `Index`), `IEnumerable<T>` vs `IQueryable<T>`, and Deferred vs Immediate execution / `.ToList()` best practices.
- Full C# method editor (Monaco / VS Code) with live compiler diagnostics.
- Sandboxed in-memory Roslyn evaluation (`CollectibleUserAssemblyLoadContext`, API restrictions, and execution timeout).
- Per-user local progress persistence:
  - **Web Mode:** Each user's progress and solutions are saved locally in their own browser (`localStorage`), plus **Export / Import JSON** buttons for portable local backups.
  - **Local Desktop Mode:** When running locally in `Development`, progress also auto-saves to `user_progress.json`.

## Run Locally
```bash
dotnet run --launch-profile http
```
Open `http://localhost:5022`.

Run automated curriculum self-tests:
```bash
dotnet run -- --test
```

## Deploy to the Web for Free (Render)
1. Push this folder to a **GitHub** repository (free account).
2. Create a free account at **https://render.com** (no credit card required for free Web Services).
3. Click **New +** -> **Web Service** -> connect your GitHub repository.
4. Render detects `Dockerfile` (and `render.yaml`) automatically. Choose the **Free** plan and click **Create Web Service**.
5. Wait ~2-3 minutes for the Docker build to finish and open your public `https://<your-app>.onrender.com` URL!

### Hugging Face Spaces (Alternative Free Host)
1. Create a new **Space** on https://huggingface.co/spaces using the **Docker** SDK (Blank template).
2. Upload/push these files and set the Space port to `8080` in Space Settings (or add `app_port: 8080` to the Space `README.md` YAML header).
