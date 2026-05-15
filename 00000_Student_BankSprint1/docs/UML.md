# UML Class Diagram – Kōwhai Bank (Sprint 1)

The diagram below uses Mermaid (renders natively on GitHub).
For your PDF submission, paste this into [mermaid.live](https://mermaid.live)
and export as PNG/SVG at high resolution.

```mermaid
classDiagram
    direction LR

    class Person {
        <<abstract>>
        -customerNumber : string
        -name : string
        -contactDetails : string
        +CustomerNumber : string
        +Name : string
        +ContactDetails : string
        +FeeMultiplier : decimal*
        +Role : string*
        +ToString() string
    }

    class Customer {
        -accounts : List~Account~
        +Accounts : IReadOnlyList~Account~
        +FeeMultiplier : decimal = 1.0
        +Role : string = "Customer"
        +Customer(id, name, contact)
    }

    class Staff {
        -accounts : List~Account~
        +Accounts : IReadOnlyList~Account~
        +FeeMultiplier : decimal = 0.5
        +Role : string = "Staff"
        +Staff(id, name, contact)
    }

    class Account {
        <<abstract>>
        -accountId : string
        -accountName : string
        -lastTransactionStatus : string
        #balance : decimal
        #owner : Person
        +AccountId : string
        +AccountName : string
        +Balance : decimal
        +LastTransactionStatus : string
        +Deposit(amount) void
        +Withdraw(amount) void*
        +CalculateInterest() decimal
        #SetStatus(status) void
        +ToString() string
    }

    class EverydayAccount {
        +Withdraw(amount) void  «override»
    }

    class InvestmentAccount {
        -interestRate : decimal
        -failedTransactionFee : decimal
        +InterestRate : decimal
        +Withdraw(amount) void  «override»
        +CalculateInterest() decimal  «override»
    }

    class OmniAccount {
        -interestRate : decimal
        -failedTransactionFee : decimal
        -overdraftLimit : decimal
        -InterestThreshold : decimal = 1000
        +OverdraftLimit : decimal
        +Withdraw(amount) void  «override»
        +CalculateInterest() decimal  «override»
    }

    Person <|-- Customer
    Person <|-- Staff
    Account <|-- EverydayAccount
    Account <|-- InvestmentAccount
    Account <|-- OmniAccount

    Customer "1" *-- "1..*" Account : composes
    Staff    "1" *-- "1..*" Account : composes
    Account  "*" --> "1" Person : owned by
```

**Legend**
- `<<abstract>>` — cannot be instantiated directly.
- `*` after a method name — abstract method, must be overridden.
- `«override»` — concrete override of a virtual/abstract member.
- Filled diamond (`*--`) — composition: when a `Customer` is deleted, its
  `Account`s are deleted too.
- Open arrow (`-->`) — directed association: each `Account` references its
  owning `Person` (so it can read `FeeMultiplier`).
