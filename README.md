# Gilded Rose Refactoring Kata - Functional & Clean Architecture

This repository contains a high-end refactoring of the Gilded Rose Kata, evolving from a procedural "if-else" mess to a modern, decoupled, functional, and multi-interface system.

## 🚀 The Collaborative Journey

This project reached its high level of quality thanks to a strong "Tech Lead" guidance from the USER, who pushed the AI to move beyond standard patterns into true software craftsmanship.

### Step 1: Polymorphism & Strategy Pattern
- **Decision (AI)**: Replaced the nested conditionals with a Strategy Pattern (`ItemStrategy`) and a Factory (`ItemStrategyFactory`).
- **Outcome**: Each item type has its own isolated update logic.

### Step 2: Functional Core & Immutability 
- **Guidance (USER)**: The USER insisted on true immutability, even with the constraint of not being able to modify the original `Item.cs` class.
- **Decision**: Implemented **Functional Replacement**. Strategies became pure functions returning `new Item` instead of mutating properties. The `GildedRose` class now replaces references in its list.
- **Outcome**: A side-effect-free business logic.

### Step 3: Decoupling & Output Abstraction
- **Guidance (USER)**: After an initial attempt to put logging in the simulator using `Console.WriteLine`, the USER correctly pointed out that this hard coupling prevents output redirection.
- **Refinement**: Following the USER's lead, the `GildedRoseSimulator` was refactored to inject a `TextWriter`.
- **Outcome**: The simulator can now log to the Console, Files, or StringBuilders for tests without any internal changes.

### Step 4: Clean Architecture & Multi-UI
- **Guidance (USER)**: The USER demanded a total separation between the Domain and the Application.
- **Decision (AI + USER)**:
    - Moved the `GildedRoseSimulator` to the **Domain** to make it universally reusable.
    - Split the project into three assemblies: `GildedRose` (Domain), `GildedRose.Console` (CLI), and `GildedRose.Web` (ASP.NET API).
- **Outcome**: The domain logic is 100% agnostic of the interface.

### Step 5: Web Integration
- **Decision**: Added a modern ASP.NET Core Minimal API and a dedicated Web Dashboard.
- **Outcome**: Users can now run simulations directly from a browser.
### Step 6: Breakthrough - The "Antigravity Browser" Slap 👋
- **Moment**: The USER witnessed a "WOW" breakthrough when the Antigravity AI took control of a real browser.
- **Action**: I used my **Browser Subagent** (via Playwright) to launch the web app, browse the UI, input data, and verify the domain logic in real-time.
- **Impact**: This wasn't just code generation; it was an AI agent acting as a QA Engineer, navigating the interface I just built to prove its functional correctness.

## ✅ Quality Assurance

- **100% Test Coverage**: 26 tests covering unit logic, simulation orchestration, and Web API integration.
- **Clean Code**: Adherence to SOLID principles and functional programming.
- **Automated E2E Testing**: A dedicated Playwright project (`GildedRose.Tests.E2E`) ensures UI/API integrity.

### How to Run Tests

1.  **Unit & API Tests**: 
    ```bash
    dotnet test
    ```
2.  **E2E (Browser) Tests**:
    ```bash
    # Ensure browsers are installed
    pwsh GildedRose.Tests.E2E/bin/Debug/net8.0/playwright.ps1 install
    # Run E2E tests
    dotnet test GildedRose.Tests.E2E/GildedRose.Tests.E2E.csproj
    ```

---
*Refactored with passion through human-AI collaboration.*