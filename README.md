CinemaTickets



!CI



Project Overview



CinemaTickets is an ASP.NET Core MVC web application for managing movies, actors, producers, cinemas and movie tickets.



The project uses Entity Framework Core for database operations and SQL Server as its database provider.



Technologies

C#

.NET 10

ASP.NET Core MVC

Entity Framework Core 10

SQL Server

xUnit

GitHub Actions

Project Structure

Controllers/ – MVC controllers.

Models/ – application models.

Data/ – database context and data services.

Views/ – Razor views.

wwwroot/ – static files.

tests/ – automated tests.

.github/workflows/ – CI configuration.

Improvements and Refactoring



The project was reviewed and improved with the following changes:



Updated the application to .NET 10.

Improved Dependency Injection registrations.

Added global antiforgery protection.

Improved asynchronous database operations.

Added automated testing infrastructure.

Configured GitHub Actions for continuous integration.

Added Dependabot for dependency updates.

Running the Application

Install the .NET 10 SDK.

Configure the DefaultConnection connection string.

Restore dependencies:

bash

dotnet restore



Apply database migrations and start the application:

bash

dotnet run



Running Tests



Run all tests using:



bash

dotnet test --configuration Release



Continuous Integration



GitHub Actions automatically runs formatting checks, builds the application and executes tests on pushes and pull requests targeting main.



Configuration



Database credentials should not be committed to the repository.



Use .NET User Secrets for local development and environment variables for CI and production.



Example environment variable:



ConnectionStrings\_\_DefaultConnection



Development Status



The project is undergoing refactoring, testing and CI improvements as part of its development process.

