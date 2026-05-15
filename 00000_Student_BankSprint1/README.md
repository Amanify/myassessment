# Kōwhai Bank — Sprint 1

A C# / WinForms banking prototype that demonstrates the Sprint 1 domain model
(Customer / Staff with a collection of three account types) and a modern,
fintech-inspired GUI.

> Solution name: **`00000_Student_BankSprint1`** — rename the folder and
> `.sln` to match your own `StudentID_StudentName_BankSprint1` before
> submitting.

---

## 1. Brand

| | |
|---|---|
| **Name** | Kōwhai Bank |
| **Tagline** | *Banking, naturally.* |
| **Palette** | Deep Navy `#0A1F44` • Gold `#D4AF37` • Ivory `#F5F3EB` • Slate `#3C465A` |
| **Logo glyph** | ✦ (rendered in gold on the navy sidebar) |
| **Type** | Segoe UI / Segoe UI Semibold |

---

## 2. How to run

**Requirements**
- Visual Studio 2022 (17.8+) **or** the .NET 8 SDK on Windows
- Workload: *.NET desktop development*

**Open and run**
```bash
git clone <your-repo-url>
cd 00000_Student_BankSprint1
start BankSprint1.sln       # or: dotnet run --project BankSprint1
```

Press **F5** in Visual Studio to launch the WinForms app.

---

## 3. Project layout

```
00000_Student_BankSprint1/
├── BankSprint1.sln
├── BankSprint1/
│   ├── BankSprint1.csproj
│   ├── Program.cs
│   ├── Domain/
│   │   ├── Person.cs            (abstract)
│   │   ├── Customer.cs
│   │   ├── Staff.cs             (50% fee discount)
│   │   ├── Account.cs           (abstract)
│   │   ├── EverydayAccount.cs   (no fees, no overdraft, no interest)
│   │   ├── InvestmentAccount.cs (variable interest, failed-tx fee)
│   │   └── OmniAccount.cs       (interest >$1000, overdraft, fee)
│   └── Forms/
│       ├── MainForm.cs           (event handlers only — no business logic)
│       └── MainForm.Designer.cs  (UI layout)
├── docs/
│   ├── UML.md
│   ├── Wireframe.md
│   └── TechnicalJustification.md
├── .gitignore
└── README.md
```

---

## 4. Separation of concerns

All banking calculations — deposit, withdrawal, interest, fees, overdraft —
live exclusively inside the `Domain` classes. `MainForm` only:

1. reads user input from the textbox,
2. calls a public method on the selected `Account`, and
3. renders `account.Balance` and `account.LastTransactionStatus`.

This is enforced by encapsulation: balance is `protected`, status is `private`,
and there are no public setters.

---

## 5. GitHub workflow (Task 4)

Create a **private** repo and add your lecturer/tutor as a collaborator.

Suggested commit history (matches the rubric's "≥ 3 meaningful commits"):

```bash
git init
git add docs/UML.md docs/TechnicalJustification.md
git commit -m "Task 1: Initial UML and technical justification"

git add BankSprint1/Domain/ BankSprint1/Program.cs BankSprint1.sln BankSprint1/BankSprint1.csproj
git commit -m "Task 2: Account domain model with inheritance and constructor chaining"

git add BankSprint1/Forms/ docs/Wireframe.md
git commit -m "Task 3: WinForms GUI framework and Kōwhai brand"

git add README.md .gitignore
git commit -m "Task 4: Project documentation and repo hygiene"

git branch -M main
git remote add origin https://github.com/<you>/00000_Student_BankSprint1.git
git push -u origin main
```

Then on GitHub: **Settings → Collaborators → Add people →** enter your
lecturer's GitHub username.

---

## 6. Sprint 1 deliverable checklist

- [x] UML class diagram (`docs/UML.md`)
- [x] UI wireframe / user flow (`docs/Wireframe.md`)
- [x] 250–300 word technical justification (`docs/TechnicalJustification.md`)
- [x] Domain implementation with abstract base + 3 concrete account types
- [x] WinForms GUI with branded styling and live transaction history
- [x] `.gitignore` for clean repo
- [ ] Private GitHub repo with ≥3 commits and lecturer added as collaborator *(do this from your machine)*
