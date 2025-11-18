# HairBraiding.API

The **HairBraiding API** is a RESTful backend built with **ASP.NET Core 8**, designed for managing a modern hair braiding booking system — connecting **clients** and **braiders** with features like service listings, appointments, reviews, and notifications.

---

## 🚀 Features

- 🔐 **JWT Authentication & Role-based Access**
- 💅 **Service Management**
- 📅 **Appointment Scheduling**
- 💬 **Email Notifications**
- ⭐ **Reviews & Ratings**
- 🧠 **Entity Framework Core Integration**

---

## 🧰 Tech Stack

| Layer | Technology |
|-------|-------------|
| Backend | ASP.NET Core 8 (C#) |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Auth | JWT Bearer Tokens |
| Hosting | IIS / Docker / Azure-ready |

---

## ⚙️ Setup Instructions

### 1. Clone the repository
```bash
git clone https://github.com/your-username/HairBraiding-Backend.git
cd HairBraiding-Backend/HairBraiding.API
```

### 2. Restore dependencies
```bash
dotnet restore
```

### 3. Configure the environment

Update **appsettings.json**.

### 4. Run
```bash
dotnet run
```

---

## 🧾 Example Endpoints

| Method | Endpoint | Description | Auth |
|--------|-----------|-------------|--------|
| POST | /api/auth/register | Register user | ❌ |
| POST | /api/auth/login | Login | ❌ |
| GET | /api/services | List services | ❌ |
| POST | /api/services | Create service | ✔ Braider |
| POST | /api/appointments | Create appointment | ✔ Client |
| PUT | /api/appointments/{id}/status | Update appointment status | ✔ Braider |

---

## 🧑‍💻 Author

**Richard Ashley**  
Freelance Developer | .NET & Flutter  
Based in Brazil

---

## 🪪 License

This project is licensed under the MIT License.
