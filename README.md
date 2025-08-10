# TrainAppAspNet - WMATA API Wrapper

![.NET Version](https://img.shields.io/badge/.NET-8.0-blue)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

A .NET 8.0 web API wrapper for WMATA (Washington Metropolitan Area Transit Authority) APIs, built to serve as a backend for https://github.com/ssgwendigo/TrainAppFE and to demostrate how this API can be built using Python.

## Features

- Station list with optional line filtering
- Real-time train predictions by station
- API key validation endpoint
- Swagger/OpenAPI documentation
- Runs on port 8000

## Project Structure
```
TrainAppAspNet/
├── Controllers/
│ ├── StationController.cs
│ └── TrainController.cs
├── Helpers/
│ └── WMATAHelper.cs
├── appsettings.json
├── Program.cs
└── TrainAppAspNet.csproj
```

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- WMATA API key (sign up at https://developer.wmata.com/)

## Setup Instructions

### 1. Clone the repository

```bash
git clone <path_to_your_fork>
cd TrainAppAspNet
```

### 2. Configure Api Keys
Create or Edit appsettings.json and insert your own WMATA api keys into the appropriate variables here

```
{
  "WMATA": {
    "PrimaryApiKey": "your_api_key_here",
    "SecondaryApiKey": "your_backup_key_here"
  }
}
```

## Troubleshooting program build issues:

### Make sure that you have the .net SDK installed from here https://dotnet.microsoft.com/en-us/download

### Clean, Restore, Rebuild

```
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore

# Build project
dotnet build
```