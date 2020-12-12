# To-Do List (ASP.NET MVC)

A team to-do list web app. Employees create tasks, assign them to colleagues, track their status, comment, attach files and see statistics. Admins manage employee accounts. It is built with ASP.NET MVC 5, Entity Framework 6 and SQL Server.

## Features

- **Tasks**: create, edit and view tasks; set the status; choose whether a task is private or public, and see the public tasks of others.
- **Assignment**: assign a task to one or more employees.
- **Comments and files**: comment on a task, and upload or delete files attached to it.
- **Task log**: changes to a task, such as its scope, are written to a task log.
- **Statistics**: tasks by status, and expired tasks, with drill-down details.
- **Employees** (super admin): create, edit, lock and unlock employee accounts.
- Log in and log out, with roles; paginated lists.

## Architecture

```
ToDoList/
├── Controllers/    Account, Task, Employee, Statistical, SuperAdmin, Home
├── Services/       Business logic (tasks, employees, statistics, pagination)
├── Repositories/   Data access with a generic repository per entity
├── Models/         Entity Framework 6 model (database first) and models
├── ViewModel/      View models for the Razor views
├── Views/          Razor views
└── App_Start/      Routes and Unity dependency injection
ToDoList.sql        Database schema and seed data
```

The layers depend on each other in one direction: **Controller → Service → Repository → SQL Server**, wired together with the Unity DI container.

Database tables: `Employee`, `Role`, `Task`, `TaskStatus`, `Assignment`, `Comment`, `FileManager`, `TaskLog`.

## Tech stack

- C#, .NET Framework 4.6
- ASP.NET MVC 5, Razor
- Entity Framework 6 (database first)
- Unity (dependency injection)
- SQL Server
- Bootstrap, jQuery

## Getting started

1. Clone the repository:
   ```bash
   git clone https://github.com/nguyenhuuduc458/todo-list-aspnet.git
   ```
2. Run `ToDoList.sql` in SQL Server Management Studio to create the database and seed data.
3. Open `ToDoList.sln` in Visual Studio, and update the connection string in `ToDoList/Web.config` to point to your SQL Server.
4. Restore NuGet packages, then run the `ToDoList` project.

## Git flow

1. Start from the develop branch: `git checkout develop`
2. Create a feature branch: `git checkout -b feature/{feature_name}`
3. When the feature is done, merge it into develop with `git merge --no-ff feature/{feature_name}` to keep the branch history.
4. Delete the old branch: `git branch -d feature/{feature_name}`
5. Push: `git push origin develop`

## Team

- Nguyễn Hữu Đức
- Mạc Vĩ Hào
- Phạm Minh Hiển
- Trần Tiến

## License

[MIT](LICENSE) © 2020 Nguyễn Hữu Đức
