# Payment Rails Demo

A small console application built to explore some of the concepts commonly found in payment systems.

The goal of this project was to model how a transaction moves through validation, routing, processing, and completion while keeping the implementation intentionally simple.

## What This Demo Covers

* Transaction state transitions
* Payment rail selection
* Domestic vs cross-border payments
* Basic corridor validation
* BIC and IBAN validation
* FX rate locking
* Returned and reversed payments

## Transaction Flow

A transaction moves through the following states:

```text
Created
→ Validated
→ Routed
→ Processing
→ Completed
```

Possible terminal states:

```text
Processing → Failed

Completed → Returned

Completed → Reversed
```

One thing I wanted to model explicitly was the difference between a failed payment and a returned payment.

* Failed = the payment never successfully settled.
* Returned = the payment settled but later came back.
* Reversed = the payment settled and then had to be corrected.

## Payment Rails

The routing logic is intentionally simple:

* Domestic payments under $10,000 use ACH.
* Domestic payments over $10,000 use Wire.
* Cross-border payments use SWIFT.

This is only demonstration logic and does not represent real banking rules.

## Validation

Before routing occurs, transactions pass a validation step.

Examples include:

* Country eligibility checks
* Corridor currency checks
* BIC validation
* IBAN validation

The idea is to reject invalid requests before they reach expensive processing steps.

## FX Rate Locking

For cross-border payments, an FX rate is retrieved and stored on the transaction when routing occurs.

Once locked, the rate is not recalculated later in the workflow.

This simulates the concept of taking a snapshot of an exchange rate at a specific point in time.

## Demo Scenarios

### Scenario 1

Domestic payment:

```text
Created
→ Validated
→ Routed (ACH)
→ Processing
→ Completed
```

### Scenario 2

Cross-border payment:

```text
Created
→ Validated
→ Routed (SWIFT)
→ FX Rate Locked
→ Processing
→ Completed
→ Returned
```

### Scenario 3

Invalid BIC:

```text
Created
→ Rejected During Validation
```

## Project Structure

```text
PaymentRailsDemo
│
├── Program.cs
├── Transaction.cs
├── TransactionState.cs
├── PaymentRail.cs
├── Corridor.cs
│
├── Services
│   ├── RoutingService.cs
│   └── FxRateProvider.cs
│
└── Validators
    ├── CorridorValidator.cs
    └── SwiftFieldValidator.cs
```

## Limitations

This project intentionally does not include:

* Database persistence
* External payment providers
* Retry handling
* Reconciliation
* Idempotency
* Message queues
* Settlement processing

The focus was on understanding payment flow concepts and transaction lifecycle management rather than building a production-ready payment platform.
