# Technical Justification (≈ 285 words)

The Kōwhai Bank prototype is built around two parallel inheritance hierarchies
that mirror the real-world banking scenario: **`Person → {Customer, Staff}`**
and **`Account → {EverydayAccount, InvestmentAccount, OmniAccount}`**. Both
parents are declared `abstract` because the problem domain has no meaningful
"generic person" or "generic account" — instantiating one would represent an
ill-defined entity and violate the Liskov Substitution Principle. Making them
abstract forces every concrete subtype to commit to its own specialised
contract (e.g. `Withdraw` is `abstract` on `Account`, so each product *must*
encode its own overdraft and fee rules).

**Inheritance vs. composition.** I used **inheritance** for the account
hierarchy because the three products share genuine structural state (id,
name, balance, last-transaction status) and behaviour (the default `Deposit`
implementation is identical for all of them). I used **composition** for the
relationship between `Customer`/`Staff` and their accounts (`List<Account>`)
because an account "is owned by" rather than "is a kind of" a person. This
gives each principal a heterogeneous portfolio that the GUI can iterate over
polymorphically.

**Method overrides** carry the business rules: `EverydayAccount.Withdraw`
fails silently when funds are short (no fee, no overdraft);
`InvestmentAccount.Withdraw` charges a fixed failed-transaction fee and
overrides `CalculateInterest` to compound at a variable rate; `OmniAccount`
overrides both to permit a configurable overdraft and to pay interest only on
balances above $1,000.

**Encapsulation and fee policy.** Balance is `protected`; status is `private`
with a `protected SetStatus` helper, so subclasses can update state without
exposing it. The 50% staff discount is implemented as an abstract
`FeeMultiplier` property on `Person`, read by each `Account` at the moment a
fee is charged — the discount therefore "follows" the owner automatically and
the GUI never needs to know about it.
