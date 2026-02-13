# Glossary Management System

Full-stack glossary management application built with:

- Backend: ASP.NET Core Web API (.NET 8)
- Frontend: Angular
- Database: SQL Server
- Authentication: JWT

---

## Features

- User authentication (JWT)
- Create glossary term (Draft by default)
- Publish term (with validation rules)
- Archive published term
- Delete only own draft term
- Public view of published terms (alphabetically sorted)
- Unit tests for domain logic

---

## Domain Rules

### Creating a Term
- New terms are created with status Draft.
- Author is taken from authenticated user.

### Publishing a Term
A term can be published only if:
- Term is not empty.
- Definition has at least 30 characters.
- Definition does not contain forbidden words:
  - lorem
  - test
  - sample

### Archiving
- Only Published terms can be archived.

### Deleting
- Only Draft terms can be deleted.
- User can delete only their own draft terms.
- Published terms cannot be deleted.

---

## Project Structure

backend/ → ASP.NET Core Web API  
frontend/ → Angular application  

---

## How to Run

### Backend

cd backend  
dotnet restore  
dotnet ef database update  
dotnet run  

Swagger available at:
https://localhost:<port>/swagger

---

### Frontend

cd frontend  
npm install  
ng serve  

Open:
http://localhost:4200

---

## Default Seed User

username: admin  
password: admin  

---

## Run Tests

dotnet test

---

## Notes

- Clean separation of Controllers, Services and Data layer.
- Global exception middleware implemented.
- JWT authentication with token validation.
- Alphabetical sorting handled at database level.

