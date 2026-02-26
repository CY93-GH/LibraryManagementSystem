# 📚 Library Management System API

A secure and scalable **Library Management System Web API** built with:

- ✅ .NET 8
- ✅ ASP.NET Core Web API
- ✅ Entity Framework Core 8
- ✅ SQL Server
- ✅ JWT Authentication
- ✅ Role-Based Authorization
- ✅ Pagination
- ✅ Swagger

---

# 🚀 Features

- User Registration & Login (JWT)
- Role-based Access Control (Admin, Librarian, Member)
- Book Management
- Member Management
- Borrow & Return Books
- Pagination Support
- SQL Server Integration
- Automatic Role Seeding

---

# 🏗️ Project Architecture

```
LibraryManagementSystem
│
├── Controllers
│   ├── AuthController.cs
│   ├── BooksController.cs
│   ├── MembersController.cs
│   └── BorrowingsController.cs
│
├── Data
│   └── LibraryDbContext.cs
│
├── Models
│   ├── ApplicationUser.cs
│   ├── Book.cs
│   ├── Member.cs
│   └── Borrowing.cs
│
├── Helpers
│   └── PagedResult.cs
│
├── Program.cs
└── appsettings.json
```

---

# ⚙️ Prerequisites

Make sure you have installed:

- .NET 8 SDK
- SQL Server (LocalDB / SQL Server Express / Full SQL Server)
- Visual Studio 2022+ or VS Code

Check version:

```bash
dotnet --version
```

---

# 🛠️ Setup Guide

## 1️⃣ Clone Repository

```bash
git clone https://github.com/your-username/LibraryManagementSystem.git
cd LibraryManagementSystem
```

---

## 2️⃣ Configure Database

Open `appsettings.json`

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Update server name if needed.

---

## 3️⃣ Configure JWT Settings

```json
"Jwt": {
  "Key": "THIS_IS_SUPER_SECRET_KEY_123456",
  "Issuer": "LibraryAPI",
  "Audience": "LibraryAPIUsers"
}
```

⚠️ In production, store JWT secrets in environment variables.

---

## 4️⃣ Install Dependencies

```bash
dotnet restore
```

---

## 5️⃣ Run Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This will create:

- Identity tables
- Books table
- Members table
- Borrowings table

---

## 6️⃣ Run Application

```bash
dotnet run
```

Swagger will open at:

```
https://localhost:5001/swagger
```

---

# 🔐 Authentication Flow

## Register User

```
POST /api/auth/register
```

Parameters:

- email
- password
- role (Admin / Librarian / Member)

---

## Login

```
POST /api/auth/login
```

Returns:

```json
{
  "token": "JWT_TOKEN_HERE"
}
```

---

## Use JWT Token

In Swagger:

1. Click **Authorize**
2. Enter:

```
Bearer YOUR_TOKEN_HERE
```

---

# 👮 Role Permissions

| Role       | Permissions |
|------------|------------|
| Admin      | Full Access |
| Librarian  | Manage Books |
| Member     | Borrow Books |

---

# 📚 API Endpoints

## Books

| Method | Endpoint | Role |
|--------|----------|------|
| GET | /api/books | All |
| POST | /api/books | Admin, Librarian |

Supports pagination:

```
GET /api/books?pageNumber=1&pageSize=10
```

---

## Members

| Method | Endpoint | Role |
|--------|----------|------|
| GET | /api/members | Admin |

---

## Borrowings

| Method | Endpoint | Role |
|--------|----------|------|
| POST | /api/borrowings/borrow | Member |
| POST | /api/borrowings/return/{id} | Member |

---

# 📄 Pagination Response Example

```json
{
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 50,
  "data": [ ... ]
}
```

---

# 🗄️ Database Tables Created

- AspNetUsers
- AspNetRoles
- AspNetUserRoles
- Books
- Members
- Borrowings

---

# 🔄 Automatic Role Seeding

On startup, the system creates:

- Admin
- Librarian
- Member

No manual setup required.

---

# 🛡️ Security Best Practices

For Production:

- Store JWT secret in environment variable
- Enable HTTPS
- Enable CORS properly
- Use Refresh Tokens
- Add Rate Limiting
- Add Logging & Monitoring

---

# 🧪 Testing

You can test API using:

- Swagger
- Postman
- curl

Example:

```bash
curl -H "Authorization: Bearer TOKEN" https://localhost:5001/api/books
```

---

# 🐳 Optional: Docker Support

To add Docker:

```bash
docker build -t library-api .
docker run -p 5001:80 library-api
```

---

# 📦 Future Improvements

- Refresh Tokens
- Fine Calculation
- Audit Trail
- Soft Delete
- Redis Cache
- Clean Architecture (DDD)
- CQRS Pattern
- Unit & Integration Testing

---

# 👨‍💻 Author

Your Name  
Your Company  
Year 2026

---

# 📜 License

MIT License

---
