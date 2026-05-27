# KanbanBoard API

API REST para tablero Kanban desarrollada con Clean Architecture, C# y PostgreSQL.

## Tecnologías utilizadas

- .NET 8 — Framework backend
- ASP.NET Core Web API
- Clean Architecture — 4 capas separadas
- Entity Framework Core — ORM con migraciones
- PostgreSQL — Base de datos
- JWT — Autenticación
- BCrypt — Hasheo de contraseñas
- Swagger — Documentación de endpoints

## Arquitectura

- KanbanBoard.Domain — Entidades puras sin dependencias externas
- KanbanBoard.Application — Casos de uso, interfaces e repositorios, DTOs
- KanbanBoard.Infrastructure — Entity Framework, repositorios concretos, PostgreSQL
- KanbanBoard.API — Controllers, configuración, Program.cs

## Funcionalidades

- Registro e inicio de sesión con JWT
- CRUD de tableros por usuario
- CRUD de columnas con colores personalizables
- CRUD de cards con prioridad y fecha límite
- Actualización de posiciones para drag and drop persistido

## Cómo correrlo localmente

### Requisitos
- .NET 8 SDK
- PostgreSQL instalado
- Visual Studio 2022

### Pasos

1. Clonar el repositorio
2. Crear base de datos KanbanDB en PostgreSQL
3. Actualizar connection string en appsettings.json con tu servidor
4. Ejecutar migraciones con: Update-Database
5. Correr el proyecto desde Visual Studio

## Repositorio del frontend

https://github.com/josemamani-dev/kanbanboard-app
