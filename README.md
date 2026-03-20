
# GroupHub  
### Full-Stack Mobile Group Finder Platform

![Platform](https://img.shields.io/badge/Platform-.NET%20MAUI-blue)
![Backend](https://img.shields.io/badge/Backend-ASP.NET%20Core-green)
![Database](https://img.shields.io/badge/Database-PostgreSQL-blue)
![Cloud](https://img.shields.io/badge/Cloud-AWS-orange)
![Testing](https://img.shields.io/badge/Testing-xUnit-purple)

GroupHub is a full-stack application built with **.NET MAUI**, **ASP.NET Core Web API**, **PostgreSQL**, and **AWS** that allows users to create, search, and join gaming groups. It was developed as a portfolio project to demonstrate mobile development, backend engineering, secure authentication, relational database design, and cloud deployment.

---

## Overview

GroupHub consists of two main applications:

- **GroupHub Client** — a .NET MAUI frontend
- **GroupFinderApi** — an ASP.NET Core Web API backend

The application allows users to browse group listings, create their own groups, and join others through a secure authenticated workflow.

---

## Core Features

- User registration and login
- Secure password hashing
- JWT authentication and protected endpoints
- Group creation and membership management
- Search and filtering functionality
- Pagination support
- DTO and mapping layers
- PostgreSQL persistence with EF Core
- Secure client token storage
- Unit testing with xUnit

---

## Tech Stack

### Frontend
- .NET MAUI
- C#
- XAML

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- JWT Authentication
- Dependency Injection
- DTO / Mapping Pattern

### Database / Infrastructure
- PostgreSQL
- AWS RDS
- AWS Elastic Beanstalk
- AWS RDS Proxy
- AWS Secrets Manager

### Testing / Tooling
- xUnit
- Visual Studio
- Postman
- Git / GitHub

---

## Architecture

```text
GroupHub (.NET MAUI Client)
        │
        ▼
ASP.NET Core Web API
        │
        ▼
PostgreSQL Database (AWS RDS)
