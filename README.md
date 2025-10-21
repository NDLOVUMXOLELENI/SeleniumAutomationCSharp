# 🧠 Selenium UI Automation Framework (C# + .NET)

This project is a **UI Automation Framework** built using **Selenium WebDriver** and **C# (.NET)**.  
It follows the **Page Object Model (POM)** design pattern to ensure clean, maintainable, and scalable test code.  
The framework automates form and checkbox interactions on [DemoQA](https://demoqa.com) — simulating real-world automation tasks.

---

## ⚙️ Tech Stack
- **C# (.NET 8.0)**
- **Selenium WebDriver**
- **ChromeDriver**
- **Page Object Model (POM)**
- **Console Reporting**

---

## 🚀 Features
✅ Automates filling out and submitting forms  
✅ Scrolls to hidden elements dynamically  
✅ Expands and selects all checkboxes  
✅ Validates expected vs actual output  
✅ Demonstrates Page Object Model structure  
✅ Clean, modular, and easily extendable  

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

## ▶️ How to Run
### Prerequisites
- .NET SDK 8.0 or later
- Google Chrome browser installed

### Run tests
```bash
git clone https://github.com/<your-username>/SeleniumTests.git
cd SeleniumTests
dotnet run

Design Pattern: Page Object Model (POM)
This framework follows the POM pattern:
Each page has its own class that encapsulates locators and actions.
The test layer (Program.cs) focuses only on test flow and validation logic.
Improves readability, reusability, and reduces code duplication.

👤 Author

Mxoleleni Ndlovu
Quality Assurance Engineer | Manual & Automation Testing
(Cypress, Playwright, Selenium, C#, JavaScript, Python)
📍 South Africa
🔗 https://www.linkedin.com/in/mxoleleni-ndlovu-424686104/

💻 GitHub Portfolio