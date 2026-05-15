# PRD — Kōwhai Bank (Sprint 1 Assessment)

## Original problem statement
Sprint 1 of a C# / WinForms bank-account-management prototype. Must include:
1. UML class diagram (inheritance, composition, abstract classes, overrides)
2. Domain implementation with encapsulation + constructor chaining
3. Professional branded GUI with wireframe + separation of concerns
4. GitHub repo with ≥3 meaningful commits and lecturer as collaborator

## Architecture
- **Stack:** .NET 8 WinForms (Windows-only). Solution `00000_Student_BankSprint1`.
- **Domain layer (`BankSprint1/Domain/`):** abstract `Person` → `Customer`, `Staff`; abstract `Account` → `EverydayAccount`, `InvestmentAccount`, `OmniAccount`. Composition: `Customer`/`Staff` hold `List<Account>`. Each `Account` references its owning `Person` to read `FeeMultiplier` (1.0 customer / 0.5 staff).
- **GUI layer (`BankSprint1/Forms/MainForm`):** event handlers only; all calculations live in the domain.
- **Brand:** "Kōwhai Bank", palette Deep Navy `#0A1F44` + Gold `#D4AF37`.

## Personas
- Regular customer — pays full fees, runs three product accounts.
- Bank staff — same UI, 50% transaction-fee discount automatic via `FeeMultiplier`.

## Implemented (2026-01)
- UML class diagram (`docs/UML.md`, Mermaid).
- Wireframe + user-flow (`docs/Wireframe.md`).
- 283-word technical justification (`docs/TechnicalJustification.md`).
- Full C# domain: encapsulated fields, `base(...)` constructor chaining, virtual/abstract `Deposit`/`Withdraw`/`CalculateInterest`, per-type business rules (no-fee/no-overdraft Everyday; failed-tx fee + variable interest Investment; overdraft + interest-above-$1000 Omni).
- WinForms `MainForm` with sidebar nav, role toggle, balance card, deposit/withdraw/interest buttons, live transaction history ListBox.
- README with build instructions and suggested commit log for Task 4.
- `.gitignore` for Visual Studio output.
- Distributable: `/app/00000_Student_BankSprint1/00000_Student_BankSprint1.zip`.

## Backlog (post-Sprint 1)
- P1: Add multiple customers + customer selector screen.
- P1: Persist accounts to JSON / SQLite between launches.
- P2: Unit-test project (`xUnit`) covering each account's edge cases.
- P2: Theme toggle (light / dark) + accessibility (high-contrast).
- P3: Statement export (CSV / PDF).
