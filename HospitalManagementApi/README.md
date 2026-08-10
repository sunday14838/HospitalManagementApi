# 🏥 Hospital Management System API

A robust and scalable RESTful API built with **ASP.NET Core 8** for managing hospital operations such as patient registration, doctor management, appointment scheduling, medical records, authentication, authorization, email notifications, audit logging, and background jobs.

The project follows a clean layered architecture with Repository Pattern, Unit of Work, FluentValidation, Global Exception Handling, JWT Authentication, and Entity Framework Core.

---

# 🚀 Features

## Authentication & Authorization

- User Registration
- User Login
- JWT Authentication
- Role-Based Authorization
- Admin Role
- Doctor Role
- Patient Role

---

## Doctor Management

- Create Doctor
- Update Doctor
- Delete Doctor
- View All Doctors
- View Doctor by Id

---

## Patient Management

- Register Patient
- Update Patient Information
- Delete Patient
- View Patient Details
- View All Patients

---

## Appointment Management

- Book Appointment
- Cancel Appointment
- Reschedule Appointment
- Update Appointment Status
- Prevent Double Booking
- View Appointment History

---

## Medical Records

- Create Medical Record
- Update Medical Record
- Delete Medical Record
- View Medical Record
- View Patient Medical History

---

## Validation

- FluentValidation
- Automatic Model Validation
- Custom Validation Rules

---

## Exception Handling

- Global Exception Middleware
- Custom Exceptions
- Standard Error Responses

---

## Logging

- Built-in ASP.NET Core Logging
- Audit Trail
- User Activity Logging

---

## Email Notifications

- Appointment Confirmation Emails
- Appointment Reminder Emails
- Appointment Cancellation Emails

---

## Background Jobs

- Hangfire
- Scheduled Email Reminders
- Background Email Processing

---

## Testing

- Unit Testing using xUnit
- Moq
- Entity Framework InMemory Database

---

## API Documentation

- Swagger UI
- XML Documentation

---

# 🛠 Technologies Used

- ASP.NET Core 8
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- FluentValidation
- Hangfire
- AutoMapper
- Repository Pattern
- Unit of Work
- Dependency Injection
- xUnit
- Moq
- Swagger / OpenAPI
- Azure App Service
- Azure SQL Database
- Azure DevOps

---

# 📂 Project Structure

```
HospitalManagementApi
│
├── Controllers
├── Data
├── DTOs
├── Exceptions
├── Helpers
├── Interfaces
├── Middleware
├── Mappings
├── Migrations
├── Models
├── Repositories
├── Services
├── Validators
├── wwwroot
├── Program.cs
├── appsettings.json
└── README.md
```

---

# 🏗 Architecture

```
Client
   │
   ▼
Controllers
   │
   ▼
Services
   │
   ▼
Repositories
   │
   ▼
Unit Of Work
   │
   ▼
Entity Framework Core
   │
   ▼
SQL Server
```

---

# 🔐 Authentication

The API uses **JWT Bearer Authentication**.

Protected endpoints require a valid JWT token.

Example Header

```
Authorization: Bearer YOUR_JWT_TOKEN
```

---

# 👥 User Roles

| Role | Permissions |
|-------|-------------|
| Admin | Full Access |
| Doctor | Manage Appointments and Medical Records |
| Patient | View Personal Information and Appointments |

---

# 📋 Business Rules

### Appointment Booking

- Doctor must exist.
- Patient must exist.
- Doctor cannot have two appointments at the same time.
- Completed appointments cannot be cancelled.

### Medical Records

- Medical records are linked to both doctors and patients.
- Only authorized users can modify medical records.

---

# 📧 Email Notifications

The system automatically sends emails for:

- Appointment Confirmation
- Appointment Reminder
- Appointment Cancellation

SMTP is used for email delivery.

---

# ⏰ Background Jobs

Hangfire is used to process:

- Email Notifications
- Scheduled Appointment Reminders
- Background Processing Tasks

Dashboard

```
/hangfire
```

---

# 🧪 Running Unit Tests

Run all tests

```bash
dotnet test
```

---

# 📦 Installation

## 1 Clone Repository

```bash
git clone https://github.com/sunday14838/HospitalManagementApi.git
```

---

## 2 Navigate to Project

```bash
cd HospitalManagementApi
```

---

## 3 Restore Packages

```bash
dotnet restore
```

---

## 4 Update Connection String

Open

```
appsettings.json
```

Update

```json
"ConnectionStrings": {
  "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION_STRING"
}
```

---

## 5 Configure Email Settings

```json
"EmailSettings": {
  "SmtpServer": "smtp.gmail.com",
  "Port": 465,
  "SenderName": "Hospital Management",
  "SenderEmail": "sundayisaiah.as@gmail.com",
  "Username": "sundayisaiah.as@gmail.com",
  "Password": "puvdnpnlihwgnmtk"
  "EnableSsl": true
}
```

---

## 6 Apply Migrations

```bash
dotnet ef database update
```

---

## 7 Run the Project

```bash
dotnet run
```

---

# 🌐 Swagger

Once the application is running, open:

```
https://localhost:5001/swagger
```

or

```
https://localhost:5000/swagger
```

depending on your launch profile.

---

# 📌 Sample API Endpoints

## Authentication

| Method | Endpoint |
|---------|----------|
| POST | /api/Auth/register |
| POST | /api/Auth/login |

---

## Doctors

| Method | Endpoint |
|---------|----------|
| GET | /api/Doctor |
| GET | /api/Doctor/{id} |
| POST | /api/Doctor |
| PUT | /api/Doctor/{id} |
| DELETE | /api/Doctor/{id} |

---

## Patients

| Method | Endpoint |
|---------|----------|
| GET | /api/Patient |
| GET | /api/Patient/{id} |
| POST | /api/Patient |
| PUT | /api/Patient/{id} |
| DELETE | /api/Patient/{id} |

---

## Appointments

| Method | Endpoint |
|---------|----------|
| GET | /api/Appointment |
| GET | /api/Appointment/{id} |
| POST | /api/Appointment |
| PUT | /api/Appointment/{id}/reschedule |
| PUT | /api/Appointment/{id}/status |
| PUT | /api/Appointment/{id}/cancel |

---

## Medical Records

| Method | Endpoint |
|---------|----------|
| GET | /api/MedicalRecord |
| GET | /api/MedicalRecord/{id} |
| POST | /api/MedicalRecord |
| PUT | /api/MedicalRecord/{id} |
| DELETE | /api/MedicalRecord/{id} |

---

# 🔒 Security

- JWT Authentication
- Role-Based Authorization
- Password Hashing
- FluentValidation
- Global Exception Handling
- Audit Logging

---

# 🚀 Future Improvements

- SMS Notifications
- File Upload for Medical Reports
- Payment Integration
- Docker Compose
- Kubernetes Deployment
- Redis Caching
- SignalR for Real-Time Notifications
- Multi-Tenant Support

---

# 👨‍💻 Author

**Sunday Adegboye**

Backend Developer | ASP.NET Core | C# | SQL Server

GitHub: https://github.com/sunday14838

LinkedIn: https://www.linkedin.com/in/adegboye-sunday-88bbb9237

---
