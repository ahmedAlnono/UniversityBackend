University Management System - Complete README.md

# 🎓 University Management System

A comprehensive, enterprise-grade University Management System similar to Moodle, built with modern technologies to handle all academic and administrative operations.

![Version](https://img.shields.io/badge/version-1.0.0-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![License](https://img.shields.io/badge/license-MIT-green)
![Database](https://img.shields.io/badge/PostgreSQL-16-blue)
![Redis](https://img.shields.io/badge/Redis-7.2-red)

## 📋 Table of Contents
- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [System Architecture](#system-architecture)
- [Getting Started](#getting-started)
- [API Documentation](#api-documentation)
- [Database Schema](#database-schema)
- [Frontend Integration](#frontend-integration)
- [Deployment](#deployment)
- [Testing](#testing)
- [Contributing](#contributing)
- [License](#license)

---

## 🚀 Overview

The **University Management System** is a full-featured educational platform that manages students, doctors (instructors), courses, exams, assignments, grades, finances, libraries, and more. Built with **.NET 8** backend and supports any modern frontend framework (React, Angular, Vue).

### Key Statistics
- ✅ **50+ API Endpoints**
- ✅ **30+ Database Tables**
- ✅ **10+ Core Modules**
- ✅ **100% RESTful Architecture**
- ✅ **JWT Authentication with Refresh Tokens**
- ✅ **Redis Caching Support**
- ✅ **Docker Ready**

---

## ✨ Features

### 👨‍🎓 Student Features
- Browse and search courses
- Enroll in courses with prerequisite checking
- Submit assignments online
- Take online exams with timer
- View grades and GPA analytics
- Track attendance
- Access course materials
- View schedule and calendar
- Communicate with instructors
- Make online payments

### 👨‍🏫 Doctor (Instructor) Features
- Create and manage courses
- Upload course materials
- Create assignments and exams
- Grade submissions
- Track student progress
- Generate reports
- Communicate with students
- View analytics dashboard

### 👑 Admin Features
- Manage users (Students, Doctors, Admins)
- Manage departments and programs
- Configure academic calendar
- View system logs
- Generate financial reports
- Manage library system
- Configure system settings
- Backup and restore data

### 📚 Academic Features
- Course catalog management
- Prerequisite system
- Grade calculation with GPA
- Academic standing tracking
- Transcript generation
- Credit hour system
- Semester management

### 📝 Assessment Features
- Multiple question types (MCQ, True/False, Essay)
- Auto-grading for objective questions
- Assignment submission with file upload
- Plagiarism detection ready
- Rubric-based grading
- Exam timer and proctoring

### 💰 Financial Features
- Tuition calculation
- Payment processing
- Scholarship management
- Financial aid tracking
- Invoice generation
- Payment history

### 📊 Reporting & Analytics
- Interactive dashboards
- Grade distribution charts
- Enrollment trends
- Student performance analytics
- Export to PDF/Excel
- Custom report builder

---

## 🛠 Technology Stack

### Backend
| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 8.0 | Core Framework |
| C# | 12.0 | Programming Language |
| Entity Framework Core | 8.0 | ORM |
| PostgreSQL | 16 | Primary Database |
| Redis | 7.2 | Caching |
| Hangfire | 1.8 | Background Jobs |
| JWT | - | Authentication |
| AutoMapper | 12.0 | Object Mapping |
| FluentValidation | 11.0 | Validation |
| Serilog | 5.0 | Logging |
| Swagger/OpenAPI | 6.5 | API Documentation |

### Frontend (Recommended)
| Technology | Version | Purpose |
|------------|---------|---------|
| React | 18 | UI Framework |
| Next.js | 14 | SSR/SSG |
| Tailwind CSS | 3 | Styling |
| Redux Toolkit | 2 | State Management |
| React Query | 5 | Data Fetching |
| Recharts | 2 | Charts |
| Axios | 1 | HTTP Client |

### DevOps
| Technology | Purpose |
|------------|---------|
| Docker | Containerization |
| GitHub Actions | CI/CD |
| Azure/AWS | Cloud Hosting |
| Nginx | Reverse Proxy |

---

## 🏗 System Architecture

┌─────────────────────────────────────────────────────────────┐
│                     Client Applications                      │
│            (React/Angular/Vue, Mobile Apps)                 │
└───────────────────────────┬─────────────────────────────────┘
│ HTTPS / REST API
┌───────────────────────────▼─────────────────────────────────┐
│                      API Gateway / Nginx                     │
└───────────────────────────┬─────────────────────────────────┘
│
┌───────────────────────────▼─────────────────────────────────┐
│                    ASP.NET Core Web API                      │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐         │
│  │ Controllers │  │  Services   │  │  Middleware │         │
│  └─────────────┘  └─────────────┘  └─────────────┘         │
└───────────────────────────┬─────────────────────────────────┘
│
┌───────────────────────────▼─────────────────────────────────┐
│                      Data Access Layer                       │
│                  Entity Framework Core                       │
└───────────────────────────┬─────────────────────────────────┘
│
┌───────────────────────────▼─────────────────────────────────┐
│                        Databases                             │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐                  │
│  │PostgreSQL│  │  Redis   │  │ Blob     │                  │
│  │ Primary  │  │  Cache   │  │ Storage  │                  │
│  └──────────┘  └──────────┘  └──────────┘                  │
└─────────────────────────────────────────────────────────────┘

```

---

## 📦 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL 16+](https://www.postgresql.org/download/)
- [Redis 7.2+](https://redis.io/download) (optional)
- [Git](https://git-scm.com/)
- [Docker](https://docker.com) (optional)

### Installation

#### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/university-management-system.git
cd university-management-system
```

2. Configure Database

Update appsettings.json in the API project:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=UniversityDB;Username=postgres;Password=yourpassword",
    "Redis": "localhost:6379"
  },
  "Jwt": {
    "Key": "your-super-secret-key-with-at-least-32-characters",
    "Issuer": "UniversityApi",
    "Audience": "UniversityApiClient",
    "DurationInMinutes": 15
  }
}
```

3. Apply Migrations

```bash
cd University.API
dotnet ef database update
```

4. Seed Database (Optional)

```bash
dotnet run --seed
```

5. Run the Application

```bash
dotnet run
```

The API will be available at:

· HTTP: http://localhost:5209
· HTTPS: https://localhost:7209
· Swagger UI: https://localhost:7209/swagger

Docker Deployment

```bash
# Build and run with Docker Compose
docker-compose up -d

# Run migrations
docker exec university-api dotnet ef database update
```

---

📚 API Documentation

Authentication Endpoints

Method Endpoint Description
POST /api/auth/login Login with email/student number
POST /api/auth/refresh Refresh access token
POST /api/auth/logout Logout user
POST /api/auth/change-password Change password

Student Endpoints

Method Endpoint Description
GET /api/students/{id} Get student by ID
GET /api/students/me Get current student profile
PUT /api/students/{id} Update student
GET /api/students/{id}/enrollments Get student enrollments
GET /api/students/{id}/gpa Get student GPA
GET /api/students/{id}/upcoming-exams Get upcoming exams
GET /api/students/{id}/statistics Get student statistics

Course Endpoints

Method Endpoint Description
GET /api/courses Get all courses (paginated)
GET /api/courses/{id} Get course by ID
POST /api/courses Create course (Doctor/Admin)
PUT /api/courses/{id} Update course
DELETE /api/courses/{id} Delete course
GET /api/courses/{id}/students Get enrolled students
POST /api/courses/{id}/enroll Enroll in course
GET /api/courses/available Get available courses

Exam Endpoints

Method Endpoint Description
GET /api/exams Get all exams
GET /api/exams/{id} Get exam by ID
POST /api/exams Create exam (Doctor)
PUT /api/exams/{id} Update exam
POST /api/exams/{id}/start Start exam
POST /api/exams/{id}/submit Submit exam
GET /api/exams/{id}/results Get exam results

Assignment Endpoints

Method Endpoint Description
GET /api/assignments Get all assignments
GET /api/assignments/{id} Get assignment by ID
POST /api/assignments Create assignment
POST /api/assignments/{id}/submit Submit assignment
PUT /api/assignments/{id}/grade Grade assignment

Department Endpoints

Method Endpoint Description
GET /api/departments Get all departments
GET /api/departments/{id} Get department by ID
POST /api/departments Create department (Admin)
PUT /api/departments/{id} Update department
GET /api/departments/{id}/courses Get department courses
GET /api/departments/{id}/students Get department students

Example API Calls

Login

```bash
curl -X POST https://localhost:7209/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "student@university.com",
    "password": "password123"
  }'
```

Get Student Profile

```bash
curl -X GET https://localhost:7209/api/students/me \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

Enroll in Course

```bash
curl -X POST https://localhost:7209/api/courses/5/enroll \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "studentId": 1
  }'
```

---

🗄 Database Schema

Core Tables

Table Description
Students Student information, GPA, credits
Doctors Instructor/Doctor information
Admins Administrator accounts
Departments Academic departments
Faculties Faculty/College information
Programs Degree programs
Courses Course catalog
Enrollments Student course registrations
Exams Exam information
ExamResults Student exam scores
Assignments Assignment information
AssignmentSubmissions Student submissions
Schedules Class schedules
Attendances Student attendance records
Payments Financial transactions

Entity Relationships

```
Faculty (1) ──┬─→ (∞) Department
              │
Department (1) ──┬─→ (∞) Student
                 ├─→ (∞) Doctor
                 └─→ (∞) Course

Program (1) ────→ (∞) Course
Course (1) ──────→ (∞) Enrollment
Student (1) ─────→ (∞) Enrollment

Course (1) ──────→ (∞) Exam
Course (1) ──────→ (∞) Assignment
Exam (1) ────────→ (∞) ExamResult
Assignment (1) ──→ (∞) AssignmentSubmission
```

---

🎨 Frontend Integration

Sample Frontend Connection (React)

```javascript
// api.js - API Client
import axios from 'axios';

const api = axios.create({
  baseURL: 'https://localhost:7209/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add token to requests
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('accessToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Refresh token interceptor
api.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;
    if (error.response?.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;
      const refreshToken = localStorage.getItem('refreshToken');
      const response = await api.post('/auth/refresh', { refreshToken });
      localStorage.setItem('accessToken', response.data.accessToken);
      originalRequest.headers.Authorization = `Bearer ${response.data.accessToken}`;
      return api(originalRequest);
    }
    return Promise.reject(error);
  }
);

// Student Service
export const studentService = {
  getProfile: () => api.get('/students/me'),
  getEnrollments: () => api.get('/students/me/enrollments'),
  getGPA: () => api.get('/students/me/gpa'),
  getUpcomingExams: () => api.get('/students/me/upcoming-exams'),
};

// Course Service
export const courseService = {
  getAll: (params) => api.get('/courses', { params }),
  getById: (id) => api.get(`/courses/${id}`),
  enroll: (courseId) => api.post(`/courses/${courseId}/enroll`),
  getMaterials: (courseId) => api.get(`/courses/${courseId}/materials`),
};

// Exam Service
export const examService = {
  getUpcoming: () => api.get('/exams/upcoming'),
  start: (examId) => api.post(`/exams/${examId}/start`),
  submit: (examId, answers) => api.post(`/exams/${examId}/submit`, { answers }),
};
```

Authentication Flow Example

```javascript
// Login Component
const handleLogin = async (email, password) => {
  try {
    const response = await api.post('/auth/login', { email, password });
    localStorage.setItem('accessToken', response.data.accessToken);
    localStorage.setItem('refreshToken', response.data.refreshToken);
    localStorage.setItem('user', JSON.stringify(response.data.user));
    return response.data;
  } catch (error) {
    console.error('Login failed:', error.response?.data);
    throw error;
  }
};
```

---

🚢 Deployment

Production Deployment (Ubuntu/Linux)

1. Install Dependencies

```bash
# Install .NET 8
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0

# Install PostgreSQL
sudo apt-get install -y postgresql postgresql-contrib

# Install Redis
sudo apt-get install -y redis-server

# Install Nginx
sudo apt-get install -y nginx
```

2. Configure Nginx

```nginx
server {
    listen 80;
    server_name your-domain.com;
    
    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

3. Run as Systemd Service

```bash
# Create service file
sudo nano /etc/systemd/system/university-api.service
```

```ini
[Unit]
Description=University API
After=network.target

[Service]
WorkingDirectory=/var/www/university-api
ExecStart=/usr/bin/dotnet /var/www/university-api/University.API.dll
Restart=always
RestartSec=10
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production

[Install]
WantedBy=multi-user.target
```

```bash
sudo systemctl enable university-api
sudo systemctl start university-api
```

---

🧪 Testing

Run Unit Tests

```bash
cd University.Tests
dotnet test
```

Run Integration Tests

```bash
dotnet test --filter Category=Integration
```

Load Testing with K6

```bash
k6 run load-tests/smoke-test.js
```

---

📊 Monitoring

Health Check Endpoint

```bash
GET /health
```

Response:

```json
{
  "status": "Healthy",
  "database": "Connected",
  "redis": "Connected",
  "timestamp": "2024-01-01T00:00:00Z"
}
```

Application Insights

Configure in appsettings.json:

```json
{
  "ApplicationInsights": {
    "ConnectionString": "InstrumentationKey=your-key"
  }
}
```

---

🤝 Contributing

1. Fork the repository
2. Create a feature branch (git checkout -b feature/amazing-feature)
3. Commit changes (git commit -m 'Add amazing feature')
4. Push to branch (git push origin feature/amazing-feature)
5. Open a Pull Request

Coding Standards

· Follow C# coding conventions
· Write unit tests for new features
· Update documentation
· Use meaningful variable names

---

📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

---

🙏 Acknowledgments

· .NET Community
· Entity Framework Core Team
· All contributors and users

---

📞 Support

For support, email: support@universitysystem.com

---

🔗 Links

· API Documentation
· Issue Tracker
· Change Log

---

⭐ Show Your Support

If this project helped you, please give it a ⭐ on GitHub!

---

Built with ❤️ using .NET 8

```

This README.md file is comprehensive, professional, and provides all the information needed for:
- Developers to understand and set up the project
- Clients to evaluate the system
- Users to understand features
- Deployers to install and configure

The file includes badges, tables, code blocks, and clear sections to make it easy to navigate and read.
