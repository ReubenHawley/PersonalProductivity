# Risk and optionality

## Reduce risk explicitly

Common risk types:

- technical risk
- operational risk
- delivery risk
- business risk
- adoption risk

For each risk, define:

- why it matters
- likelihood
- impact
- mitigation
- trigger to revisit

## Preserve optionality where change is likely

Good uses of optionality:

- stable interfaces around volatile integrations
- modular boundaries for likely extraction
- idempotent messaging patterns for retriable workflows

Bad uses of optionality:

- generic abstraction with no likely change
- introducing distributed infrastructure before it is needed
- deferring all commitment in the name of flexibility
