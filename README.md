# 🧪 QA Automation Portfolio

![.NET](https://img.shields.io/badge/.NET%2010.0-%23512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-%23239120?style=for-the-badge&logo=csharp&logoColor=white)
![Playwright](https://img.shields.io/badge/-Playwright-%232EAD33?style=for-the-badge&logo=playwright&logoColor=white)
![Selenium](https://img.shields.io/badge/-Aquality.Selenium-%2343B02A?style=for-the-badge&logo=selenium&logoColor=white)
![SpecFlow](https://img.shields.io/badge/-SpecFlow-%23000000?style=for-the-badge&logo=cucumber&logoColor=white)
![NUnit](https://img.shields.io/badge/-NUnit-%2322B14C?style=for-the-badge&logo=nunit&logoColor=white)

> **Work in Progress:** This portfolio is actively being expanded. The **Playwright** suite builds and runs end-to-end against SauceDemo, while the **Selenium.Aquality** project also includes an early draft page object for Practice Software Testing that is not yet wired to tests.

QA Automation Engineer portfolio demonstrating dual-framework UI test automation in **C# (.NET 10)** using **Playwright for .NET** and **Aquality.Selenium**, with mirrored **SpecFlow (Gherkin)** BDD specifications and **NUnit** execution against the same target application.

---

## What This Project Demonstrates

| Skill | How It's Demonstrated |
|---|---|
| **Dual-Framework Parity** | Two parallel .NET test projects (`Playwright` and `Selenium.Aquality`) executing identical Gherkin scenarios |
| **BDD Specification** | Human-readable Gherkin `.feature` files, scenario outlines, data tables, and NUnit category tags wired via SpecFlow |
| **Design Patterns** | Page Object Model (POM) encapsulating selectors, interactions, and assertions per page |
| **Framework-Idiomatic Automation** | Native Playwright `ILocator` auto-waiting, `Expect(...)` assertions, and `SelectOptionAsync` vs. Aquality `Form` element wrappers |
| **Lifecycle & State Management** | Per-scenario browser setup/teardown in SpecFlow hooks using `ScenarioContext` (Playwright) and `AqualityServices` |
| **Configuration Management** | Externalized environment URLs (`Resources/Config.json`), `specflow.json`, and browser settings (`Resources/Settings.json`) |

---

## Architecture

```mermaid
graph TB
    subgraph "QAAutomationPortfolio (.NET 10 Solution)"
        SLN[QAAutomationPortfolio.slnx]

        subgraph "Playwright/"
            PW_FEAT[Framework/Features/*.feature]
            PW_HOOK[Framework/Hooks/Hooks.cs]
            PW_STEP[Framework/StepDefinitions/]
            PW_PAGE[Framework/Pages/]
            PW_CFG[specflow.json & Resources/Config.json]
        end

        subgraph "Selenium.Aquality/"
            AQ_FEAT[Framework/Features/*.feature]
            AQ_HOOK[Framework/Hooks/Hooks.cs]
            AQ_STEP[Framework/StepDefinitions/]
            AQ_PAGE[Framework/Pages/]
            AQ_CFG[Resources/Config.json & Settings.json]
        end
    end

    AUT[SauceDemo Web App<br/>https://www.saucedemo.com/]

    SLN --> PW_FEAT
    SLN --> AQ_FEAT

    PW_FEAT --> PW_STEP --> PW_PAGE
    PW_HOOK -->|ScenarioContext: IPlaywright / IBrowser / IPage| PW_STEP
    PW_PAGE -->|Headless Chromium| AUT

    AQ_FEAT --> AQ_STEP --> AQ_PAGE
    AQ_HOOK -->|AqualityServices.Browser| AQ_STEP
    AQ_PAGE -->|Chrome WebDriver| AUT
```

---

## Test Suites

Both suites target [SauceDemo](https://www.saucedemo.com/) and mirror the same **3 feature files (6 scenarios / 10 test executions)**.

### 🎭 Playwright — .NET E2E

**Pattern**: Page Object Model + SpecFlow BDD | **Browser**: Headless Chromium (`Microsoft.Playwright.NUnit`)

```text
QAAutomationPortfolio/Playwright/
├── Framework/
│   ├── Features/           → SaucedemoCatalog.feature, SaucedemoShoppingCart.feature, UserAuthentication.feature
│   ├── Hooks/              → Hooks.cs (IPlaywright, IBrowser, IBrowserContext, IPage via ScenarioContext)
│   ├── Pages/              → SauceDemoLogInPage.cs, SauceDemoInventoryPage.cs, SauceDemoCartPage.cs
│   └── StepDefinitions/    → SauceDemoLogInPageSteps.cs, SauceDemoInventorySteps.cs, SauceDemoShoppingCartSteps.cs
├── Resources/
│   └── Config.json         → Target base URL (sauceDemoUrl)
├── specflow.json           → SpecFlow culture configuration
└── Playwright.csproj
```

**Highlights**: Native Playwright `ILocator` auto-waiting, `SelectOptionAsync` by label for catalog sorting, `Expect(...)` web-first assertions, and async SpecFlow hooks/steps.

📂 [View code](QAAutomationPortfolio/Playwright/) · 📄 [View features](QAAutomationPortfolio/Playwright/Framework/Features/)

---

### 🔬 Aquality.Selenium — .NET E2E

**Pattern**: Page Object Model (`Form`) + SpecFlow BDD | **Driver**: Chrome (`Aquality.Selenium`)

```text
QAAutomationPortfolio/Selenium.Aquality/
├── Framework/
│   ├── Features/           → SaucedemoCatalog.feature, SaucedemoShoppingCart.feature, UserAuthentication.feature
│   ├── Hooks/              → Hooks.cs (AqualityServices.Browser setup & teardown)
│   ├── Pages/              → SauceDemoLogInPage.cs, SauceDemoInventoryPage.cs, SauceDemoCartPage.cs (+ WIP PracticeSoftwareTestingCartPage.cs)
│   └── StepDefinitions/    → SauceDemoLogInPageSteps.cs, SauceDemoInventorySteps.cs, SauceDemoShoppingCartSteps.cs
├── Resources/
│   ├── Config.json         → Target URLs
│   ├── Settings.json       → Chrome options, timeouts, retries, and logger settings
│   └── TestData.json       → Placeholder for future data-driven expansion
└── Selenium.Aquality.csproj
```

**Highlights**: Built on Aquality `Form` base classes and typed element interfaces (`ITextBox`, `IComboBox`, `IButton`, `ILabel`) with configured Chrome incognito options and conditional waits.

📂 [View code](QAAutomationPortfolio/Selenium.Aquality/) · 📄 [View features](QAAutomationPortfolio/Selenium.Aquality/Framework/Features/)

---

### Covered Scenarios (10 Executions per Suite)

| Feature | Scenario / Outline | Tags | Cases |
|---|---|---|---|
| **UserAuthentication** | Login with valid credentials on SauceDemo | `@authentication` `@sauceDemo` `@smoke` `@positive` | 1 |
| **UserAuthentication** | Login with invalid username on SauceDemo | `@authentication` `@sauceDemo` `@smoke` `@negative` | 1 |
| **UserAuthentication** | Login with invalid password on SauceDemo | `@authentication` `@sauceDemo` `@smoke` `@negative` | 1 |
| **CatalogSorting** | Sort products by Price (`low to high`, `high to low`) and Name (`A to Z`, `Z to A`) | `@catalog` `@sorting` `@sauceDemo` `@data-driven` | 4 |
| **ShoppingCart** | Add a single item to cart and verify badge count | `@cart` `@sauceDemo` `@smoke` `@positive` | 1 |
| **ShoppingCart** | Add multiple items to cart via Gherkin table and verify badge count | `@cart` `@sauceDemo` `@positive` | 1 |
| **ShoppingCart** | Remove item from cart and verify cart empties cleanly | `@cart` `@sauceDemo` `@functional` | 1 |

---

## Project Structure

```text
QA-Automation-Portfolio/
├── QAAutomationPortfolio/
│   ├── Playwright/                 # Playwright for .NET + SpecFlow + NUnit
│   ├── Selenium.Aquality/          # Aquality.Selenium + SpecFlow + NUnit
│   └── QAAutomationPortfolio.slnx  # .NET solution file
├── .gitattributes
├── .gitignore
└── README.md
```

---

## Running Locally

<details>
<summary><strong>Prerequisites</strong></summary>

| Tool | Verify |
|---|---|
| Git | `git --version` |
| .NET 10 SDK | `dotnet --version` |
| PowerShell (`pwsh`) | `pwsh --version` (for installing Playwright browsers) |
| Google Chrome | Installed locally (for `Selenium.Aquality`) |

</details>

<details>
<summary><strong>Installation</strong></summary>

```bash
# Clone the repository
git clone https://github.com/NikaKinkladze/QA-Automation-Portfolio.git
cd QA-Automation-Portfolio

# Restore and build the Playwright project
dotnet restore QAAutomationPortfolio/Playwright/Playwright.csproj
dotnet build QAAutomationPortfolio/Playwright/Playwright.csproj

# Install Playwright browser binaries
pwsh QAAutomationPortfolio/Playwright/bin/Debug/net10.0/playwright.ps1 install
```

</details>

<details>
<summary><strong>Running tests</strong></summary>

```bash
# Run all Playwright tests (10/10 SauceDemo scenarios)
dotnet test QAAutomationPortfolio/Playwright/Playwright.csproj

# List discovered tests without running them
dotnet test QAAutomationPortfolio/Playwright/Playwright.csproj --list-tests

# Filter by SpecFlow/NUnit category tags
dotnet test QAAutomationPortfolio/Playwright/Playwright.csproj --filter "TestCategory=smoke"
dotnet test QAAutomationPortfolio/Playwright/Playwright.csproj --filter "TestCategory=negative"
dotnet test QAAutomationPortfolio/Playwright/Playwright.csproj --filter "TestCategory=cart"
```

</details>

---

## Tech Stack

| Category | Technologies |
|---|---|
| **Language & Runtime** | C#, .NET 10.0 |
| **Browser Automation** | Playwright for .NET (`Microsoft.Playwright.NUnit`), Aquality.Selenium |
| **BDD & Test Runner** | SpecFlow (`3.9.74`), Gherkin, NUnit (`4.3.2`) |
| **Configuration** | `specflow.json`, JSON settings (`Config.json`, `Settings.json`) |
