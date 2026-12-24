# SauceDemo & Restful-Booker Test Automation Framework

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white)
![Playwright](https://img.shields.io/badge/Playwright-v1.65+-2EAD33?logo=playwright&logoColor=white)
![RestSharp](https://img.shields.io/badge/RestSharp-API%20Client-blue)
![NUnit](https://img.shields.io/badge/NUnit-4.0%2B-C21325)
![SQLite](https://img.shields.io/badge/SQLite-In--Memory-003B57?logo=sqlite&logoColor=white)
![Dapper](https://img.shields.io/badge/Dapper-Micro--ORM-e05d44)
![Allure](https://img.shields.io/badge/Allure%20Report-2.15-orange)
![CI/CD](https://img.shields.io/badge/GitHub%20Actions-Configured-2088FF?logo=github-actions)

> A comprehensive, production-ready Test Automation Framework built with **C# (.NET 10)** covering **Web UI (Playwright)**, **RESTful API (RestSharp)**, and **Database Integration (SQLite + Dapper)** layers with advanced reporting via **Allure**.

---

## 📊 Test Execution Dashboard (Allure Report)

>
![Allure Dashboard](docs/allure-dashboard.png)

---

## 🏗️ Architecture & Key Features

### 🌐 1. UI Automation (SauceDemo)
* **Design Pattern:** Pure **Page Object Model (POM)** isolating locators and page interactions from test logic.
* **Smart Artifact Management (ShadowPlay):**
  * Videos are captured in high resolution (720p).
  * Video streams are finalized cleanly via `Context.CloseAsync()`.
  * **On-failure retention:** Videos and full-page screenshots are preserved and attached to Allure only on test failures. Videos for passed tests are automatically deleted via `Page.Video.DeleteAsync()` to save disk space and CI storage.
* **Math & Business Logic Verification:**
  * Uses C# LINQ to extract and sum up individual shopping cart items.
  * Asserts: `Sum(Item Prices) == Subtotal` and `Subtotal + Tax == Total` with invariant culture parsing.
* **Defect Testing (`error_user`):**
  * Captures unhandled browser JavaScript console exceptions via `Page.PageError`.
  * Verifies real business application bugs (broken add-to-cart badges, blocked form fields).
* **Data-Driven Testing:**
  * Authentication positive and negative matrices using NUnit `[TestCase]`.
  * Checkout validation for missing mandatory fields (First Name, Last Name, Postal Code).

### ⚡ 2. API Automation (Restful-Booker)
* **Architecture Pattern:** **API Client Pattern** (`BookingClient`, `AuthClient`) abstracting endpoints, base URLs, and common headers.
* **Full CRUD Lifecycle:**
  * **Create (POST):** Creates records with dynamic payloads and verifies schema/status.
  * **Read (GET):** Fetches records by ID without hardcoded fragile identifiers.
  * **Update (PUT):** Updates records using session token authentication via `Cookie` headers.
  * **Delete (DELETE):** Deletes records and explicitly asserts subsequent `404 Not Found` response.
* **Data Transfer Objects (DTO):** Strongly-typed request/response models using modern `System.Text.Json` attributes (`[JsonPropertyName]`).
* **Test Data Factory:** Static factory (`BookingDataFactory`) with default parameter fallbacks for clean, boilerplate-free test setups.

### 🗄️ 3. Database Integration Testing (SQLite & Dapper)
* **In-Memory DB Isolation:** Utilizes an in-memory SQLite database providing lightning-fast execution, zero local disk footprint, and automatic test data isolation.
* **Architecture Pattern:** Inherits from `DatabaseTestBase` managing connection lifecycle, schema initialization, and teardown disposal.
* **Data Seeding & DTO Mapping:** Uses Dapper for parameterized SQL queries (`@Id`), preventing injection vulnerabilities and mapping relational rows directly into strongly-typed `ProductDto` models.

---

## 📁 Project Structure

```text
SauceDemo.Automation/
├── Api/
│   ├── Clients/           # API Services (BookingClient, AuthClient)
│   ├── Models/            # Strongly-typed DTOs (System.Text.Json)
│   └── TestData/          # Test Data Factories (BookingDataFactory)
├── Pages/                 # UI Page Objects (LoginPage, InventoryPage, CartPage, CheckoutPage)
├── Tests/
│   ├── Api/               # API Integration Tests (BookingApiTests)
│   ├── BaseTest.cs        # Playwright Test Base (Video, Screenshots, Allure Hooks)
│   ├── DatabaseTestBase.cs# SQLite In-Memory setup, schema creation, and disposal
│   ├── DatabaseTests.cs   # Dapper CRUD and database state verification tests
│   ├── LoginTests.cs      # Positive/Negative Data-driven UI tests
│   ├── E2ECheckoutTests.cs# End-to-End purchase flows with LINQ validations
│   ├── LohiTests.cs       # Catalog sorting verification
│   └── ErrorTests.cs      # Defect-oriented tests for buggy user personas
├── docs/                  # Screenshots and assets for README
├── .github/workflows/     # CI/CD pipelines (GitHub Actions)
└── run-report.ps1         # Smart launcher with auto-installation for OpenJDK & Allure
```

---

## 🚀 Getting Started

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* Java 11+ (Required by Allure CLI to generate reports; automatically handled by `run-report.ps1`)
* PowerShell 7+ or Windows PowerShell

### Installation & Test Execution

1. **Clone the repository:**
   ```bash
   git clone https://github.com/menemorofaan/SauceDemo.Automation.git
   cd SauceDemo.Automation
   ```

2. **Restore dependencies & Install Playwright Browsers:**
   ```bash
   dotnet restore
   dotnet build
   pwsh bin/Debug/net10.0/playwright.ps1 install
   ```

3. **Run all tests (UI + API):**
   ```bash
   dotnet test
   ```

4. **Generate & View Allure Report:**
   * Double-click `run-report.bat` or run:
   ```powershell
   ./run-report.ps1
   ```
   *(The script automatically detects or installs Java and serves the interactive HTML report)*