# QA Automation Portfolio

`C# (.NET)` `Aquality.Selenium` `Playwright (.NET)` `SpecFlow / Reqnroll` `NUnit` `Allure` `GitHub Actions`

> **Work in Progress:** This portfolio is **not finished yet** and is under active development. I am still adding tests, refining scenarios, and updating the framework structure—some files, test cases, or configurations may change or be incomplete.

Automated UI and end-to-end test automation portfolio built with C# and .NET, demonstrating BDD scenario design, Page Object Model encapsulation, dual-framework coverage, JSON-driven test data, and CI/CD execution with GitHub Actions.

---

## What This Project Demonstrates

| Area | How It's Demonstrated |
| :--- | :--- |
| **Dual-Framework UI Testing** | Parallel test suites in C# using `Aquality.Selenium` and Playwright for .NET (`Microsoft.Playwright.NUnit`) |
| **BDD & Test Runner** | Gherkin feature specifications wired with SpecFlow / Reqnroll and executed on NUnit |
| **Design Patterns** | Page Object Model (POM), element wrappers (`ITextBox`, `IComboBox`, `IButton`), and centralized test data providers |
| **Data-Driven Testing** | Externalized JSON test data (`Resources/testdata.json`) mapped to strongly typed model classes |
| **Reporting** | Allure test execution reports with step logs and failure diagnostics |
| **CI/CD** | Automated `.NET` build and test runs via GitHub Actions on pushes and pull requests |

---

## Architecture

```text
QA Automation Portfolio (.NET)
├── Features/              → Gherkin scenarios (.feature)
├── Pages/                 → Page Objects & UI element locators (Aquality.Selenium / Playwright)
├── Steps/                 → SpecFlow / Reqnroll [Binding] step definitions
├── Models/                → Strongly typed test data & domain models
├── Utils/                 → TestDataProvider, configuration & helpers
├── Resources/             → testdata.json, specflow.json, aquality settings
└── .github/workflows/     → GitHub Actions CI pipeline
```

---

## Test Suites

### 1. SauceDemo — Core E-Commerce Flows
* **Pattern:** Page Object Model + Gherkin BDD (`NUnit`)
* **Coverage:** Authentication, product sorting, adding/removing cart items, cart badge count verification, and checkout flows
* **Data:** Driven from `Resources/testdata.json` via `TestDataProvider`

### 2. Practice Software Testing — Catalog & Checkout
* **Pattern:** Page Object Model + Granular BDD Steps
* **Coverage:** Product search/selection, cart navigation, authenticated checkout login, billing address input & dropdown selection, payment method selection, and order confirmation

### 3. Dual-Framework Parity (`Aquality.Selenium` & Playwright .NET)
* **Pattern:** Mirrored end-to-end scenarios across `Selenium.Aquality` and `Microsoft.Playwright.NUnit`
* **Reporting:** Allure results and HTML report generation

---

## CI/CD

GitHub Actions runs `.NET` restore, build, and test execution on repository updates:

```text
.github/workflows/
└── dotnet-tests.yml → Restore NuGet → Build solution → Run NUnit tests → Publish Allure / test artifacts
```

---

## Project Structure

```text
your-repo-name/
├── .github/workflows/     # GitHub Actions CI pipelines
├── Features/              # Gherkin .feature files
├── Models/                # Test data models (e.g., BillingAddress, TestDataRoot)
├── Pages/                 # Page Object classes
├── Resources/             # testdata.json and framework config files
├── Steps/                 # SpecFlow / Reqnroll step definitions
├── Utils/                 # TestDataProvider and utility classes
├── specflow.json          # SpecFlow configuration
└── *.csproj               # .NET test project file
```

---

## Running Locally

### Prerequisites

| Tool | Check Command |
| :--- | :--- |
| .NET SDK (8.0 / 10.0) | `dotnet --version` |
| Git | `git --version` |
| Chrome / Playwright Browsers | Installed locally or via Playwright CLI |

### Setup

```bash
git clone [https://github.com/YOUR-USERNAME/YOUR-REPO-NAME.git](https://github.com/YOUR-USERNAME/YOUR-REPO-NAME.git)
cd YOUR-REPO-NAME
dotnet restore
```

If using Playwright for .NET, install browser binaries after building:

```bash
pwsh bin/Debug/net8.0/playwright.ps1 install
```

### Running Tests

```bash
# Run the full test suite
dotnet test

# Run tests by filter or category
dotnet test --filter "FullyQualifiedName~Checkout"
dotnet test --filter "TestCategory=smoke"

# Generate / open Allure report (if Allure CLI is installed)
allure serve allure-results
```

---

## Tech Stack

| Category | Technologies |
| :--- | :--- |
| **Language & Runtime** | C#, .NET |
| **Browser Automation** | Aquality.Selenium (Selenium WebDriver), Playwright for .NET |
| **BDD & Test Framework** | SpecFlow / Reqnroll (Gherkin), NUnit |
| **Reporting** | Allure |
| **Version Control & CI** | Git, GitHub, GitHub Actions |