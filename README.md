# EstotyTask - AltTester Unity SDK Automated Tests

> Automated testing project for Estoty QA Engineer assessment using AltTester Unity SDK

## About

This project contains automated test scenarios for the **QA Engineer Test assignment** using [AltTester Community Edition](https://alttester.com/). Tests validate counter button functionality in a Unity application.

**Test Target**: [qa-engineer-test](https://github.com/Estoty/qa-engineer-test)

## Test Scenarios

| Test Case | Description | Expected Result |
|-----------|-------------|-----------------|
| **Button Interactability** | Verifies button is clickable | Button responds to interaction |
| **Count Increment** | Validates count increases by 1 | Count increases after click |
| **Exact Count Validation** | Confirms count equals 10 after 10 clicks | Final count equals 10 |

## Prerequisites

- **Unity** 2020.3 LTS+ ([download](https://unity.com/download))
- **.NET SDK** 6.0+ ([download](https://dotnet.microsoft.com/download))
- **AltTester Unity SDK** + **AltTester Desktop** ([download](https://alttester.com/))
- **IDE**: Visual Studio, VS Code, or Rider

**System**: Windows 10+/macOS 10.15+/Ubuntu 18.04+, 4GB RAM, 3GB storage

## Setup

### 1. Setup Unity Application
```bash
git clone https://github.com/Estoty/qa-engineer-test.git
cd qa-engineer-test
```
- Open in Unity Hub
- Import AltTester Unity SDK package
- Add AltTester Prefab to scene (port 13000)
- Build application

### 2. Setup Test Project
```bash
git clone https://github.com/MaksimLiV/EstotyTask.git
cd EstotyTask
dotnet restore
dotnet build
```

### 3. Configuration
Update application path in test configuration:
```csharp
private static string appPath = @"C:\Path\To\Your\Built\Unity\App.exe";
```

## Usage

### Running Tests
```bash
# Run all tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific test
dotnet test --filter "TestMethod=ButtonInteractabilityTest"
```

### Before Running
- [ ] Start AltTester Desktop
- [ ] Launch Unity build
- [ ] Ensure port 13000 is available

## Project Structure
```
EstotyTask/
├── Tests/
│   ├── CounterTests.cs          # Main tests
│   └── TestBase.cs              # Setup/teardown
├── EstotyTask.csproj            # Project file
└── README.md                    # This file
```

## Expected Results
```
ButtonInteractabilityTest     PASSED
CountIncrementTest            PASSED  
ExactCountValidationTest      PASSED

Total: 3 Passed, 0 Failed
```

## Troubleshooting

**Connection Issues**: Start AltTester Desktop, launch Unity build, check port 13000

**Element Not Found**: Verify AltTester prefab added, check element names

**Build Issues**: Run `dotnet restore`, verify .NET 6.0+ installed

**Performance**: Keep Unity window visible, increase timeouts if needed

## Tech Stack
- **Framework**: NUnit 3.x
- **Automation**: AltTester Unity SDK Community Edition  
- **Language**: C# (.NET 6.0+)
