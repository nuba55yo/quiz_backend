# 🚀 Quiz Backend API (.NET + PostgreSQL + Docker)

Backend API สำหรับระบบทำข้อสอบ (Quiz System) รองรับการดึงข้อสอบ, ส่งคำตอบ, คำนวณคะแนน และบันทึกผลการสอบ

ออกแบบโดยใช้แนวคิด Layered / Clean-ish Architecture เพื่อให้ maintain และ scale ได้ง่าย

---

# 🧠 Tech Stack

- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Docker
- MediatR / CQRS (ถ้าใช้)
- Middleware Logging
- CORS Enabled

---

# 📁 Project Structure

```
Quiz.Api.sln
│
├── Quiz.Api                → Presentation Layer (API)
│   ├── Endpoints / Controllers
│   ├── Middleware
│   ├── Program.cs
│   └── appsettings.json
│
├── Quiz.Application       → Business Logic / Use Cases
│
├── Quiz.Domain            → Entities / Domain Models
│
└── Quiz.Infrastructure    → Database / External Services
```

### Responsibility

## ✅ Quiz.Api
- HTTP Pipeline  
- Dependency Injection  
- Swagger  
- Middleware  
- CORS  

## ✅ Quiz.Application
- Commands / Queries  
- Scoring Logic  
- Validation  

## ✅ Quiz.Domain
- Entities  
- Business Rules  

## ✅ Quiz.Infrastructure
- EF Core  
- DbContext  
- Repository  

---

# ⚡ Features

✅ Get Exam with Questions  
✅ Submit Exam Attempt  
✅ Auto Score Calculation  
✅ Attempt History  
✅ Answer Tracking  
✅ Health Check Endpoint  

---

# 🌐 API Endpoints

## Health Check
```
GET /health
```

---

## Get Exam
```
GET /api/exams/{examId}
```

---

## Submit Attempt
```
POST /api/exams/{examId}/attempts
```

### Payload

```json
{
  "exam_id": "uuid",
  "full_name": "anutep h",
  "answers": [
    {
      "question_id": "uuid",
      "option_id": "uuid"
    }
  ]
}
```

---

# ▶️ Run Locally

## Requirements
- .NET SDK
- PostgreSQL

---

## Restore + Run

```bash
dotnet restore
dotnet build
dotnet run --project Quiz.Api
```

Swagger:

```
https://localhost:{port}/swagger
```

---

# 🐳 Run With Docker

## Build Image

```bash
docker build -t quiz-backend .
```

## Run Container

```bash
docker run -d -p 8080:8080 --name quiz-backend quiz-backend
```

Health check:

```
http://localhost:8080/health
```

---

# 🔐 Configuration (IMPORTANT)

❗ **Do NOT commit secrets**

Use:

```
appsettings.Development.json
```

and ignore it via `.gitignore`

---

## Example Template

Create:

```
appsettings.Template.json
```

```json
{
  "ConnectionStrings": {
    "QuizDb": "Host=localhost;Port=5432;Database=quiz;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

---

## ⭐ Recommended (Production Style)

Use Environment Variables:

```
ConnectionStrings__QuizDb
```

.NET will automatically map it.

---

# 🗄️ Database (PostgreSQL)

---

## Enable UUID Extension

```sql
create extension if not exists pgcrypto;
```

---

# 📊 Database Schema

## Exams
Stores master exam data.

## Exam Versions
Supports versioning for exams.

## Questions
Questions belong to a specific version.

## Options
Multiple choices with correct answer flag.

## Attempts
User exam submissions.

## Attempt Answers
Stores selected answers + scoring.

---

# 🧱 Create Tables

```sql
-- exams
create table exams (
  exam_id uuid primary key,
  exam_code varchar(50) not null unique,
  title varchar(200) not null,
  is_active boolean not null default true,
  created_at timestamptz not null default now()
);

-- exam_versions
create table exam_versions (
  exam_version_id uuid primary key,
  exam_id uuid not null references exams(exam_id),
  version_no int not null,
  status varchar(20) not null default 'draft',
  published_at timestamptz null,
  created_at timestamptz not null default now(),
  unique (exam_id, version_no)
);

create index ix_exam_versions_exam_status 
on exam_versions(exam_id, status);

-- questions
create table questions (
  question_id uuid primary key,
  exam_version_id uuid not null references exam_versions(exam_version_id),
  question_no int not null,
  question_text text not null,
  question_type varchar(20) not null default 'single_choice',
  score int not null default 1,
  is_active boolean not null default true,
  created_at timestamptz not null default now(),
  unique (exam_version_id, question_no)
);

-- options
create table options (
  option_id uuid primary key,
  question_id uuid not null references questions(question_id),
  option_no int not null,
  option_text varchar(500) not null,
  is_correct boolean not null default false,
  created_at timestamptz not null default now(),
  unique (question_id, option_no)
);

-- attempts
create table attempts (
  attempt_id uuid primary key,
  exam_version_id uuid not null references exam_versions(exam_version_id),
  full_name varchar(200) not null,
  total_questions int not null,
  total_score int not null,
  started_at timestamptz not null default now(),
  submitted_at timestamptz null,
  duration_seconds int null,
  client_ip varchar(50) null,
  user_agent varchar(255) null
);

-- attempt_answers
create table attempt_answers (
  attempt_answer_id uuid primary key,
  attempt_id uuid not null references attempts(attempt_id) on delete cascade,
  question_id uuid not null references questions(question_id),
  selected_option_id uuid not null references options(option_id),
  is_correct boolean not null,
  earned_score int not null,
  answered_at timestamptz not null default now(),
  unique (attempt_id, question_id)
);
```

---

# 🌱 Seed Data

Creates a sample exam **IT 10-1 Quiz**

```sql
INSERT INTO exams (
    exam_id,
    exam_code,
    title,
    is_active
)
VALUES (
    gen_random_uuid(),
    'IT10',
    'IT 10-1 Quiz',
    true
);

INSERT INTO exam_versions (
    exam_version_id,
    exam_id,
    version_no,
    status,
    published_at
)
VALUES (
    gen_random_uuid(),
    (SELECT exam_id FROM exams WHERE exam_code = 'IT10'),
    1,
    'Active',
    now()
);
```

(เพิ่ม questions/options ได้ตามต้องการ)

---

# 🔥 Production Notes

✅ Never commit secrets  
✅ Use environment variables  
✅ Enable retry strategy for DB  
✅ Add global exception middleware  
✅ Prefer docker-compose for full stack  

---

# ⭐ Future Improvements

- JWT Authentication  
- Redis Cache  
- Rate Limiting  
- CI/CD  
- Auto Migration  
- OpenTelemetry  
- Nginx Reverse Proxy  

---

# 👨‍💻 Author

**anutep h**

---

# 📄 License
MIT
