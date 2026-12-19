
# C# Software Quality & Reliability Testing

![CI](https://github.com/marialenakrxl/csharp-software-quality-testing/actions/workflows/ci.yml/badge.svg)

A C# software quality and reliability project focused on systematic unit testing, regression testing, defect identification, code coverage analysis, and maintainability improvements in a product management library.

## Technologies

- C#
- .NET 10
- MSTest 4.0.1
- Microsoft.Testing.Platform
- Microsoft Code Coverage
- ReportGenerator
- GitHub Actions
- Git
- Linux / WSL

## Project Overview

The library implements seven product management operations:

| Method | Description |
|---|---|
| `CheckBarcode` | EAN-13 format and checksum validation |
| `FindCountry` | Barcode prefix lookup using coursework reference data |
| `CheckZipCode` | Postal code validation and regional classification |
| `CalculateCost` | Cost calculation with VAT and discounts |
| `CalculateTotalCost` | Total product cost calculation |
| `AmountofProducts` | Product counting by country |
| `ProductsToOrder` | Identification of products requiring restocking |

## Software Testing Methodology

The testing process includes:

- Equivalence Partitioning
- Boundary Value Analysis
- Parameterized Unit Testing
- Positive and Negative Testing
- Regression Testing
- Defect Reproduction and Resolution
- Code Coverage Analysis
- Cyclomatic Complexity Analysis

The test suite covers valid and invalid inputs, null references, boundary conditions, malformed barcodes, non-ASCII digits, calculation scenarios, and stock management operations.

## Quality Improvements

The original academic test suite contained 74 individual test scenarios.

During the portfolio refinement:

- Migrated the project to .NET 10.
- Organized test scenarios into independently executable parameterized tests.
- Resolved compiler and nullable reference warnings.
- Added seven regression cases that exposed input validation defects.
- Resolved incorrect barcode validation and unexpected runtime exceptions.
- Added 20 additional barcode prefix boundary and lookup tests.
- Refactored a high-complexity conditional lookup into a dictionary-based implementation.
- Integrated automated testing and code coverage collection into a CI workflow.

## Test Results

| Metric | Baseline | Improved |
|---|---:|---:|
| Test cases | 81 | 101 |
| Line coverage | 70.2% | 100% |
| Branch coverage | 59.2% | 97.7% |
| Uncovered lines | 78 | 0 |
| Uncovered branches | 162 | 3 |

All 101 test cases passed in the local Linux development environment.

The coverage improvements reflect both additional test cases and structural refactoring.

## Before and After Refactoring

### Baseline Coverage

![Baseline coverage](docs/screenshots/coverage-before-refactoring.png)

### Improved Coverage

![Improved coverage](docs/screenshots/coverage-after1.png)

The initial coverage analysis identified `FindCountry()` as a major maintainability hotspot, with a reported cyclomatic complexity of 286.

Following data-driven refactoring, the method was no longer listed among the reported risk hotspots.

![Risk hotspot analysis](docs/screenshots/coverage-after2.png)

## Continuous Integration

The GitHub Actions workflow is configured to automatically:

1. Restore project dependencies.
2. Build the project with warnings treated as errors.
3. Execute the automated test suite.
4. Collect Cobertura code coverage data.
5. Upload the coverage report as a workflow artifact.

## Running Locally

### Prerequisites

- .NET 10 SDK
- Git

### Clone and Build

```bash
git clone https://github.com/marialenakrxl/csharp-software-quality-testing.git
cd csharp-software-quality-testing
dotnet restore
dotnet build -warnaserror
```

### Run Tests

```bash
dotnet run --project tests/ManageProductsLib.Tests
```

### Collect Code Coverage

```bash
mkdir -p coverage-report

dotnet run --project tests/ManageProductsLib.Tests -- \
  --coverage \
  --coverage-output-format cobertura \
  --coverage-output "$PWD/coverage-report/coverage.cobertura.xml"
```

## Project Structure

```text
csharp-software-quality-testing/
├── .github/
│   └── workflows/
│       └── ci.yml
├── docs/
│   └── screenshots/
├── src/
│   └── ManageProductsLib/
│       └── ManageProducts.cs
├── tests/
│   └── ManageProductsLib.Tests/
│       └── UnitTest1.cs
└── README.md
```

## Scope and Limitations

This project was developed for educational software testing purposes.

Barcode prefix mappings, postal code classifications, localized Greek labels, and VAT rules are retained from the original coursework. They are not intended to serve as authoritative or production-ready reference data.

High code coverage demonstrates test execution coverage, but does not guarantee defect-free software.

## Academic Context and Contribution

Originally developed as part of the Software Quality and Reliability course at the University of West Attica.

The original coursework was a group assignment. My individual contribution focused on the practical implementation, unit test development, test execution, and defect investigation.

The subsequent portfolio version includes AI-assisted modernization, regression testing improvements, refactoring, coverage analysis, and CI configuration.

**Author:** Maria-Eleni Karachaliou