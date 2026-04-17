# Job Application Tracker API

A backend REST API built with ASP.NET Core to centralize and manage job application tracking across multiple platforms such as LinkedIn, Indeed, and others.

The goal of this project is to replace manual spreadsheets with a structured, scalable, and maintainable system for tracking the job application lifecycle.

---

## 🚀 Purpose

This system helps users:

- Centralize job applications in one place
- Track application status throughout the hiring process
- Organize applications by source, status, and date
- Analyze application progress with structured data

---

## 🏗️ Architecture

The project follows **Clean Architecture** principles to ensure separation of concerns and scalability:

- **Domain**  
  Contains core entities and business rules

- **Application**  
  Contains use cases, services, and interfaces

- **Infrastructure**  
  Handles data persistence using Entity Framework Core and SQL Server

- **API**  
  Exposes REST endpoints and handles HTTP requests

---

## 🧠 Key Features

- CRUD operations for job applications
- Application status workflow tracking
- SQL Server integration
- Entity Framework Core with migrations
- Swagger/OpenAPI documentation

---

## ⚙️ Tech Stack

- .NET 8 / .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Clean Architecture
- Dependency Injection

---

## 📌 Domain Model

Each job application includes:

- Vacancy title
- Company name
- Source (LinkedIn, Indeed, etc.)
- Status (Applied, Interview, Offer, Rejected, etc.)
- Salary range (optional)
- Timestamps (Created / Updated)

---

## 🧪 Future Improvements

- JWT Authentication and user management
- Role-based access control
- Advanced filtering with LINQ
- FluentValidation for input validation
- Logging with Serilog
- Notification system (email reminders)
- Dashboard with statistics

---

## 📊 Project Status

This project is currently under development as a learning exercise and portfolio project to demonstrate backend engineering skills with .NET and Clean Architecture.
