# Dapper Practice

A small C# console application for learning how to work with MySQL using Dapper. The project explores repositories, asynchronous database operations, parameterized SQL queries, and mapping database rows to C# objects.

## Features

- List all cars and search for a car by name.
- Add a car, change its name, and delete it.
- Store each car's ID, name, and maximum speed.
- Practice CRUD operations with Dapper and MySqlConnector.

The console menu is in Ukrainian. Search, update, and delete use the first matching car ordered by ID when multiple cars have the same name.

## Requirements

- .NET 10 SDK
- A running MySQL server
- A MySQL user with access to the practice database

The project uses the Dapper and MySqlConnector NuGet packages, restored automatically by the .NET CLI.

## Database setup

Connect to MySQL using an account allowed to create databases and tables. For example:

```bash
mysql --protocol=TCP -h 127.0.0.1 -P 3306 -u root -p
```

In the MySQL console, create the database and table:

```sql
CREATE DATABASE dapper_practice;
USE dapper_practice;

CREATE TABLE cars (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    MaxSpeed DOUBLE NOT NULL
);
```

If the database or table already exists, use the existing objects after checking that their schema matches the one above. Enter `exit` to leave the MySQL console.

## Run

From the solution directory, run:

```bash
dotnet run --project DapperPractice.Console
```

Enter the database name (for example, `dapper_practice`), MySQL user, and password when prompted. Press Enter at the username prompt to use `root`. The application connects to `localhost` on port `3306`; change the connection settings in `Program.cs` if your server uses a different address or port.

Choose a menu option to list, find, add, update, or delete a car. Enter `0` to exit. The password is entered through the console and is not hidden while typing.

## Project structure

- `DapperPractice.slnx` — solution file.
- `DapperPractice.Console/Program.cs` — console menu and connection settings.
- `DapperPractice.Console/Car.cs` — car model.
- `DapperPractice.Console/ICarRepository.cs` — repository interface.
- `DapperPractice.Console/CarRepository.cs` — Dapper queries and CRUD methods.
- `DapperPractice.Console/BaseRepository.cs` — shared connection creation.
