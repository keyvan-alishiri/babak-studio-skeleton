# BabakStudio Skeleton Architecture

یک معماری پایه‌ای و صحیح برای ایجاد نسخه standalone استودیو بابک با React frontend و ASP.NET Core backend.

## ساختار پروژه

```
BabakStudio.Skeleton/
├── backend/
│   ├── BabakStudio.sln
│   ├── BabakStudio.Core/
│   │   ├── Entities/
│   │   │   └── Project.cs
│   │   └── BabakStudio.Core.csproj
│   ├── BabakStudio.Infrastructure/
│   │   ├── Data/
│   │   │   └── BabakStudioDbContext.cs
│   │   ├── Repositories/
│   │   │   ├── IRepository.cs
│   │   │   └── Repository.cs
│   │   └── BabakStudio.Infrastructure.csproj
│   ├── BabakStudio.Application/
│   │   ├── Services/
│   │   │   └── ProjectService.cs
│   │   └── BabakStudio.Application.csproj
│   └── BabakStudio.API/
│       ├── Controllers/
│       │   └── ProjectsController.cs
│       ├── Program.cs
│       ├── appsettings.json
│       ├── Properties/
│       │   └── launchSettings.json
│       └── BabakStudio.API.csproj
└── frontend/
    ├── package.json
    ├── vite.config.js
    ├── index.html
    ├── .env.example
    └── src/
        ├── main.jsx
        ├── App.jsx
        ├── App.css
        ├── index.css
        ├── api/
        │   ├── client.js
        │   └── projectApi.js
        └── components/
            ├── ProjectList.jsx
            └── ProjectList.css
```

## معماری Backend

### لایه‌بندی:

1. **Core** - تعریف Entity‌ها و Interface‌های اصلی
2. **Infrastructure** - پیاده‌سازی DbContext، Repository، و database configuration
3. **Application** - Service layer با business logic
4. **API** - Controllers و HTTP endpoints

### مثال Entity (Project):

```csharp
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

### Dependency Injection:

```csharp
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProjectService, ProjectService>();
```

## معماری Frontend

### API Client:
- `src/api/client.js` - پیکربندی axios با backend URL
- `src/api/projectApi.js` - کال‌های HTTP برای resources

### Components:
- `ProjectList.jsx` - نمونه component که از API استفاده می‌کند
- RTL layout و Farsi labels پیش‌فرض

## شروع کار

### Backend:

```bash
cd backend
dotnet restore
dotnet build
dotnet run --project BabakStudio.API
```

Backend بر روی `http://localhost:5000` اجرا می‌شود.

### Frontend:

```bash
cd frontend
npm install
npm run dev
```

Frontend بر روی `http://localhost:3000` اجرا می‌شود.

## پیکربندی Backend URL

فایل `frontend/.env` را ایجاد کنید:

```env
VITE_API_URL=http://localhost:5000/api
```

یا در production:

```env
VITE_API_URL=https://api.yourdomain.com/api
```

## الگوی Repository و Service

### استفاده از Service در Controller:

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<Project>>> GetAll()
{
    var projects = await _projectService.GetAllProjectsAsync();
    return Ok(projects);
}
```

### استفاده از API در Component:

```javascript
useEffect(() => {
  projectApi.getAll()
    .then(data => setProjects(data))
    .catch(err => setError(err));
}, []);
```

## مایگریشن کد موجود

### اضافه کردن Entity جدید:

1. تعریف Entity در `Core/Entities/`
2. اضافه کردن DbSet به `BabakStudioDbContext`
3. ایجاد Service در `Application/Services/`
4. ایجاد Controller در `API/Controllers/`

### مثال - اضافه کردن Design Entity:

**Core/Entities/Design.cs:**
```csharp
public class Design
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**Infrastructure/Data/BabakStudioDbContext.cs:**
```csharp
public DbSet<Design> Designs { get; set; }
```

**Application/Services/DesignService.cs:**
```csharp
public class DesignService : IDesignService
{
    private readonly IRepository<Design> _repository;
    // ... implementation
}
```

**API/Controllers/DesignController.cs:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class DesignController : ControllerBase
{
    private readonly IDesignService _service;
    // ... endpoints
}
```

## تنظیمات Database

SQLite database به‌طور خودکار در `babak_studio.db` ایجاد می‌شود.

پیکربندی connection string در `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=babak_studio.db"
  }
}
```

## Swagger API Documentation

Swagger بر روی `http://localhost:5000/swagger` در development mode فعال است.

## CORS Configuration

Backend تمام درخواست‌های CORS را پذیرفته‌ای می‌کند (برای development).

برای production، محدود کنید:

```csharp
options.AddPolicy("AllowSpecific", policy =>
{
    policy.WithOrigins("https://yourdomain.com")
          .AllowAnyMethod()
          .AllowAnyHeader();
});
```

## توجهات مهم

- Database migrations خودکار انجام می‌شود (`EnsureCreated`)
- Logging در console و debug فعال است
- RTL layout پیش‌فرض برای جلوی‌های Farsi
- API client با interceptors برای error handling
- Entity relationships می‌توانند مدل‌سازی شوند

## نکات اضافی

- برای اضافه کردن Authentication، استفاده از JWT tokens
- برای production، HTTPS فعال کنید
- Database logging و performance monitoring را فعال کنید
- API versioning را در future routes در نظر بگیرید

---

**نسخه:** 1.0.0  
**تاریخ:** 1405/09/22
