# InventoryApi

Small ASP.NET Core Minimal API used as a lab for learning backend fundamentals and, right now, CI/CD.

## Why this repo exists

This is not a product. It is the app I run every DevOps experiment on, so the thing being studied is the pipeline, not the code. Same project, many times: build it, test it, containerize it, ship it.

## Stack

- .NET 10 Minimal API
- EF Core + SQL Server (local instance: .\SQLEXPRESS)
- xUnit tests
- Docker
- Git + GitHub

## Current focus: CI/CD

Each step is a small experiment done on this repo, then written up in DevOps/Module-2.md:

1. Build and test the solution from the command line, reproducibly.
2. First GitHub Actions workflow: restore, build, test on every push.
3. Publish the build output as an artifact.
4. Build a Docker image of the API.
5. Push that image to a registry.
6. Run the image against a real database.
7. Repeat the same pipeline in Azure DevOps and compare the two.

## Run locally

dotnet restore
dotnet build
dotnet test
dotnet run --project src/InventoryApi

## Status

Learning project. Breaking changes are expected.
