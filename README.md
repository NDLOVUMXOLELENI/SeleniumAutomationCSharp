# 🧠 Selenium UI Automation Framework (C# + .NET)

This project is a **UI Automation Framework** built using **Selenium WebDriver** and **C# (.NET)**.  
It follows the **Page Object Model (POM)** design pattern to ensure clean, maintainable, and scalable test automation.  
The framework automates form submissions and checkbox interactions on [DemoQA](https://demoqa.com), simulating real-world automation scenarios.

---

## ⚙️ Tech Stack

-   **C# (.NET 8.0)**
-   **Selenium WebDriver**
-   **ChromeDriver**
-   **Page Object Model (POM)**
-   **Console Reporting**

---

## 🚀 Features

-   ✅ Automates filling out and submitting forms
-   ✅ Scrolls dynamically to hidden elements
-   ✅ Expands and selects all checkboxes
-   ✅ Validates expected vs actual output
-   ✅ Follows Page Object Model (POM) design pattern
-   ✅ Clean, modular, and easily extendable

---

## 🧱 Project Structure

SeleniumTests/
├── Models/
│ └── FormTestCase.cs # Data model for each test case
├── Pages/
│ ├── TextBoxPage.cs # Page Object for Text Box page
│ └── CheckboxPage.cs # Page Object for Checkbox page
└── Tests/
└── Program.cs # Main test runner

---

## 🏗 Design Pattern

This framework uses the **Page Object Model (POM)**:

-   Each page has its own class encapsulating locators and actions.
-   The test layer (`Program.cs`) focuses on test flow and validation logic.
-   Improves readability, reusability, and maintainability.

---

## ▶️ How to Run

### Prerequisites

-   .NET SDK 8.0 or later
-   Google Chrome browser installed

## ▶️ How to Run

### Prerequisites

-   .NET SDK 8.0 or later
-   Google Chrome browser installed

### Run Tests

```bash
git clone https://github.com/NDLOVUMXOLELENI/SeleniumAutomationCSharp.git
cd SeleniumAutomationCSharp/SeleniumTests
dotnet run
```

👤 Author
Mxoleleni Ndlovu
Quality Assurance Engineer | Manual & Automation Testing
(Cypress, Playwright, Selenium, C#, JavaScript, Python)
📍 South Africa
🔗 [LinkedIn](https://www.linkedin.com/in/mxoleleni-ndlovu-424686104/)
💻 [GitHub Portfolio](https://github.com/NDLOVUMXOLELENI)
