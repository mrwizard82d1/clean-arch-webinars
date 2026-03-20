# Webinar - Clean Architecture V7.0

## Motivation

"The goal of software architecture is to **minimize** the **human**
resources required to **build** and **maintain** the required **system**"
- Robert C. Martin _Clean Architecture_

Deliver initial requirements **and** future requirements

## Agenda

- Overview
- What's in template
- Prerequisites
- H2 install templates
- Demo
  - Included Projects
  - Breaking them out
  - Additional samples
- Additional resources
- Contact info

## Clean Architecture Overview

- Closely related to
  - Onion Architecture
  - Hexagonal Architecture ("Ports and Adapters")
  - Data, Context, and Interaction (DCI)
  - Boundary Control Entity (BCE)
- **Business logic** is **separated** from **technical decisions**

## Clean Architecture Diagram

(Different terminology from "Uncle Bob")

- Enterprise business rules
- Applicaiton business logic
- Interface adapters
- Frameworks and drivers

In addition, all dependency point

- Into center (Enterprise business rules)
- Upward (with linear layout)

## Ardalis' Approach to Clean Architecture

- An **opinionated approach** to clean architecture
- Some design decisions already incorporated
- Incorporating some features from Domain-Driven Developemnt
- Layers
  - Core
  - SharedKernel
  - Infrastructure
  - Web
 
## Prerequisites

- .NET 7 (or higher) (tagged `dotnet-6`?)

## What's Included?

- Loosely coupled, testable code
- Passing tests
- "Choose your own adventure" to-do application themed **Template**
  - APIs - with Swagger
    - API Endpoints
    - FastEndpoints / Minimal APIs
    - Controller
  - Pages
    - Razor Pages
    - MVC

- Remember
  - At first glance, it may **look complete** 
  - But it **is not**
    - Tests all work
    - All pieces present
    - But intended to be customized
    
- Webinar will include a fully-fleshed out application

## Core project

- Has **few to no external dependencies**
- Common things in project
  - DTOs
  - Interfaces
  - Specifications
  - Entities
  - Aggregates
  - Domain services
  - Event handlers
  
## SharedKernel project

- Concept from Domain-Driven Development
- Code shared between multiple bounded contexts
- May be better as a separate solution and NuGet package
- Parts of a model that are shared across
  - Multiple bounded contexts within a domain
- Can lead to tight coupling between contexts
 
## Infrastructure project

- **Implements** interfaces defined in `Core`
- Includes
  - Data access
    - Blog post discusses PostgreSQL implementation
  - Domain events
- May also include
  - File access
  - Web API clients
  - Email providers

## Web project

- Better named UI layer
- Template includes a console application
- Configuration uses `appsettings.json`
- Makes use of environment variables
- `Infrastructure` handles **dependency injection** using Autofac

## H2 install the template

- Use the `dotnet` CLI template
  - Maintained by Steve Smith (@ardalis)
- Download the source from GitHub

- Common tasks
  - Lists all templates
    - `dotnet new list`
    - Optionally pipe this output into `less` or `page`
  - Lists all currently installed templates
    - `dotnet new uninstall`
  - Install latest
    - `dotnet new install Ardalis.CleanArchitecuture.Template`
  - Install specific version
    - `dotnet new install Ardalis.CleanArchitecuture.Template::7.1.0`
    - To find available versions
      - Navigate to NuGet
      - Search for "Ardalis.CleanArchitecture.Template"
      - Select appropriate package in returned list
      - Review versions
      
- Variations for the minimal clean architecture template
  - Lists all templates
    - `dotnet new list`
    - Optionally pipe this output into `less` or `page`
  - Lists all currently installed templates
    - `dotnet new uninstall`
  - Install latest
    - `dotnet new install Ardalis.MinimalClean.Template`
  - Install specific version
    - `dotnet new install Ardalis.MinimalClean.Template::1.0.1`
    - To find available versions
      - Navigate to NuGet
      - Search for "Ardalis.MinimalClean.Template"
      - Select appropriate package in returned list
      - Review versions
  - BEWARE
    - The minimal clean template seems to have only been available 
    corresponding to version 11.0.0 of the full clean architecture 
    template; that is, the earliest version seems to have been 
    released approximately in 2025-11.

## Install the template via dotnet CLI

- For the latest, template 
  - `dotnet new install Ardalis.CleanArchitecuture.Template`
- For a specific version of the template (v7.1.0, for example)
  - `dotnet new install Ardalis.CleanArchitecuture.Template::7.1.0`
- To the available versions
  - Navigate to NuGet
  - Search for "Ardalis.Clean.Architecture.Template"
  - Review available versions (you may need to navigate to other pages)
  - Select appropriate package in returned list
- Confirm the correct version of the template is installed by
  - `dotnet new list`
    - This command does not acttually display versions
      - To display **installed versions**, run
        - `dotnet new uninstall`

## Using the template

- Create a solution from the installed template by executing:
  - `dotnet new clean-arch -o "Generated"`
    - BEWARE!
      - Including dashes (`-`) in the solution name will produce
        "odd errors" typically after the installation
- Restore the dependencies
  - `cd Generated`
  - `dotnet restore`

## What's included

- `src`
  - `Core`
  - `Infrastructure`
  - `SharedKernel`
  - `Web`
- `test`
  - `FunctionalTests`
  - `IntegrationTests`
  - `UnitTests`
  
## Demo

### Install the template

- Execute the command `dotnet new install Ardalis.CleanArchitecture.Template`

### What happens if I have a dash in my created solution name

- Remember
  - Do not include dashes, `-`, in your solution name.
  - The `dotnet` command will "work", but the created solution 
  **will not build**

### Create a new solution

- `dotnet new clean-arch -o CJLEnterprises.Demo`

### Run the tests

- `dotnet test`

This command eventually worked, but I needed to install 

- .NET 7 runtime
- .NET 7 SDK

(I may have only needed the SDK.)

