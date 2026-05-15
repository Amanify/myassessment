# UI Wireframe & User Flow – Kōwhai Bank (Sprint 1)

## 1. Layout wireframe (low-fidelity)

```
┌──────────────────────────────────────────────────────────────────────────────┐
│  ┌─────────────┐  Account Overview                                          │
│  │   ✦         │  Aroha Ngata  •  Customer  •  ×1.00 fees                   │
│  │  KŌWHAI     │                                                            │
│  │  Banking,…  │  ┌──────────────────────────────────────────────────────┐  │
│  │             │  │  Everyday Account            LAST TRANSACTION         │  │
│  │  ROLE       │  │  EVR-100001                  Deposit Successful: …    │  │
│  │  [ ] Staff  │  │                                                       │  │
│  │             │  │  AVAILABLE BALANCE                                    │  │
│  │  ACCOUNTS   │  │  $1,250.00                                            │  │
│  │  ┌────────┐ │  └──────────────────────────────────────────────────────┘  │
│  │  │Everyday│ │                                                            │
│  │  │Invest. │ │  QUICK ACTIONS                                             │
│  │  │Omni    │ │  Amount (NZD)                                              │
│  │  └────────┘ │  ┌────────────┐  ┌────────┐ ┌────────┐ ┌─────────────────┐ │
│  │             │  │  100.00    │  │ Deposit│ │Withdraw│ │ Apply Interest  │ │
│  │             │  └────────────┘  └────────┘ └────────┘ └─────────────────┘ │
│  │             │                                                            │
│  │             │  TRANSACTION HISTORY                                       │
│  │             │  ┌──────────────────────────────────────────────────────┐  │
│  │             │  │ 14:02:11 Deposit $100 on Everyday → Successful …     │  │
│  │             │  │ 14:01:48 Switched role → Customer                    │  │
│  │             │  │ …                                                    │  │
│  └─────────────┘  └──────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────────────────────┘
```

**Visual hierarchy**
1. **Sidebar (Deep Navy)** – brand identity + persistent navigation (role
   toggle, account list). Always visible so the user never loses context.
2. **Balance card (Deep Navy + Gold)** – the most prominent element; the
   number a customer cares about most is rendered in 32 pt gold.
3. **Quick Actions row** – primary CTA (`Deposit`) is gold-filled,
   secondary (`Withdraw`) is solid navy, tertiary (`Apply Interest`) is a
   navy-bordered ghost button.
4. **Transaction history** – chronological list at the bottom (newest first)
   in monospace for tabular readability.

## 2. User-flow diagram

```mermaid
flowchart TD
    A([Launch app]) --> B[Show MainForm<br/>default: Customer · Everyday]
    B --> C{User action}

    C -->|Toggle role| D[Switch Customer ↔ Staff<br/>Refresh account list]
    D --> B

    C -->|Select account from sidebar| E[Set active account<br/>Refresh balance card]
    E --> B

    C -->|Enter amount + Deposit| F[Account.Deposit&#40;amt&#41;]
    C -->|Enter amount + Withdraw| G[Account.Withdraw&#40;amt&#41;]
    C -->|Apply Interest| H[Account.CalculateInterest&#40;&#41;]

    F --> I[Update balance + status]
    G --> I
    H --> I
    I --> J[Append row to<br/>Transaction History ListBox]
    J --> B

    C -->|Close window| K([Exit])
```

## 3. Feedback states

| State | Visual cue |
|---|---|
| Successful transaction | Status line: *"Deposit Successful: +$100.00"*; balance label stays **gold**. |
| Insufficient funds (Everyday / Investment) | Status line: *"Withdrawal Failed: Insufficient Funds."* (+ fee for Investment). |
| Overdraft used (Omni) | Status appended with *"(using overdraft)"*; balance label turns **salmon** when negative. |
| Bad input | History row: *"Input error: please enter a valid numeric amount."* |
