# Movies MVC

ASP.NET Core MVC project for the CTIS-479 course, based on the Movies diagram.

## Features

- **CRUD** operations for movies, directors, genres, users and roles
- **Cookie authentication** with register, login and logout
- **Role based authorization** for the `Admin` and `User` roles
- **Session** based favorite movies list for each user

## Technologies

.NET 8, ASP.NET Core MVC, Entity Framework Core, SQLite, Bootstrap, jQuery

## Solution Structure

| Project | Responsibility |
| --- | --- |
| `CORE` | Reusable base classes: entity, CRUD service, cookie authentication and session services |
| `APP` | Entities, database context, migrations, request / response models and business services |
| `MoviesMVC` | Controllers, views and application configuration |

## Entities

```mermaid
erDiagram
    Director ||--o{ Movie : directs
    Movie ||--o{ MovieGenre : has
    Genre ||--o{ MovieGenre : has
    User ||--o{ UserRole : has
    Role ||--o{ UserRole : has
```

## Authorization

| Page | Everyone | User | Admin |
| --- | :---: | :---: | :---: |
| Movie list | ✓ | ✓ | ✓ |
| Movie details, directors | | ✓ | ✓ |
| Favorite movies | | ✓ | ✓ |
| Own account | | ✓ | ✓ |
| Create, edit and delete movies and directors | | | ✓ |
| Genres, users and roles | | | ✓ |

## Getting Started

The .NET 8 SDK is required. The SQLite database (`MoviesMVC/Db.db`) is included in the repository.

```bash
git clone https://github.com/isikdonger/MoviesMVC.git
cd MoviesMVC/MoviesMVC
dotnet run --launch-profile http
```

Then open <http://localhost:5198>.

| User Name | Password | Role |
| --- | --- | --- |
| `admin` | `admin` | Admin |
| `user` | `user` | User |

An admin can visit `/SeedDb` to delete all of the data and insert the initial data again.
