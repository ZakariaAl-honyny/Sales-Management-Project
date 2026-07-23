# Sales Management

A Windows Forms desktop application for managing sales operations, built with .NET 8.0.

## Overview

Sales Management is a comprehensive desktop application designed to handle sales-related operations including category management, user authentication, and business logic for sales tracking.

## Technology Stack

- **Framework**: .NET 8.0 Windows
- **UI**: Windows Forms
- **Database**: SQL Server (via Microsoft.Data.SqlClient)
- **Architecture**: Multi-layer architecture

## Project Structure

```
Sales Management/
├── SalesManagement/              # Main WinForms application
│   ├── Global Classes/           # Utility classes (validation, formatting, etc.)
│   └── Properties/               # Application resources
├── SalesManagement.Busniess/    # Business logic layer
├── SalesManagement.DataAccess/  # Data access layer
└── SalesManagement.UtilityClasses/ # Shared utilities
```

## Prerequisites

- .NET 9.0 SDK
- Windows OS (for WinForms)
- SQL Server (for database operations)

## Installation

1. Clone the repository
2. Open `SalesManagement.sln` in Visual Studio 2022 or later
3. Build the solution (Ctrl+Shift+B)
4. Run the application

## Building from Command Line

```bash
cd SalesManagement
dotnet build
```

## Features

- **User Authentication**: Login system with validation
- **Category Management**: Add/Update/Delete product categories
- **Sales Dashboard**: Main interface for sales operations
- **Data Validation**: Input validation and formatting utilities

## Configuration

Database connection settings can be configured in the application settings file.

## License

This project is for demonstration purposes.
