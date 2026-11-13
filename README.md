# Nymb

Write your filter logic — not a parser

## Project Overview

This project aims to deliver an enterprise-ready, extensible .NET library that translates user-friendly filter query strings into a strongly typed Abstract Syntax Tree (AST), which can then be transformed into LINQ or SQL expressions.

The goal is to provide a clean, predictable, and maintainable parsing pipeline that turns natural filter syntax into structured, reusable logic while preserving type safety and supporting developer-friendly diagnostics.

---

### Core Architecture

The library is built around three foundational pillars:

#### 1. The Lexer
The lexer is intentionally free of domain-specific rules and operator logic. Its responsibility is to scan the raw input string efficiently and split it into a stream of elementary tokens.

This makes the lexer:
- resource-efficient
- easy to test
- independent from business rules
- reusable for different parsing scenarios

#### 2. The Parser
The parser is the context-aware component of the system. It uses recursive descent parsing with lookahead (Peek) to interpret token sequences based on grammar order and surrounding context.

Rather than blindly matching tokens, it determines whether each token sequence represents:
- a field
- an operator
- a value
- a macro
- a logical expression
- a grouped subexpression

This contextual interpretation is central to correctly handling many real-world query patterns.

#### 3. The Operator Registry
The operator registry acts as the central, runtime-configurable definition of allowed operators and macros.

It enables:
- centralized rule management
- runtime extensibility
- clean validation behavior
- intelligent error correction and suggestion generation

This design avoids hardcoding operator semantics into the lexer and keeps the system flexible for future language features or domain-specific additions.

---

### Detailed Parser Requirements

The parser is designed to satisfy both functional and technical requirements:

#### 1. Support for Different AST Node Types
The parser must be able to distinguish different node shapes based on token sequences and lookahead without ambiguity.

It supports:
- Unary nodes: single terms or multi-word macros such as ActiveUsers or My Issues
- Binary nodes: implicit property + value expressions such as Status Active
- Ternary nodes: classic filters such as Status == "Active" or Age -eq 18
- Logical expressions: AND / OR combinations
- Grouping: nested expressions using parentheses and GroupNode / LogicalExpressionNode

This allows the parser to model even complex filter expressions as a structured AST.

#### 2. Flexible Operator Handling
Operators are not hardcoded into the lexer. Instead, the parser matches candidate operator words or symbols dynamically against the injected OperatorRegistry at runtime.

This architecture provides:
- configurable operators
- extensibility without parser rewrites
- compatibility with custom operator sets
- reduced coupling between parsing and operator semantics

If a field name collides with an operator name, grammar order resolves the ambiguity:
- property
- operator
- value

This ensures deterministic interpretation and reduces unexpected parsing errors.

#### 3. Intelligent Error Handling and Smart Suggestions
The parser must provide meaningful feedback when users omit quotes around multi-word macros or field names, such as:

- My Issues
- Active Users

In these cases, the parser detects adjacent tokens, combines them, checks the result against the registry, and raises a precise, actionable error message.

Example behavior:
- detect likely missing quoting
- compare candidate phrases against registered macros and fields
- produce a helpful suggestion such as:
  “Did you mean 'My Issues'?”

This creates a much better developer and end-user experience and reduces confusion when query syntax is close to valid but not quite correct.

---

### Summary

This project is designed to make filter-query parsing both robust and developer-friendly:

- a lightweight lexer handles tokenization cleanly
- a context-aware parser interprets expressions correctly
- a centralized operator registry enables runtime flexibility
- intelligent validation improves usability and reduces friction

## Commit messages

Commit subjects must follow the Conventional Commits format:

```text
<type>[optional scope][!]: <description>
```

Allowed types are `feat`, `fix`, `docs`, `test`, `refactor`, and `chore`.
For example: `feat(lexer): support escaped characters`. The `!` marker before
the colon indicates a breaking change. The `.githooks/commit-msg` Git hook
checks each commit subject. Git for Windows runs it using its bundled `sh`
shell, so no additional runtime is needed. Enable the hook once in each clone
with:

```sh
git config core.hooksPath .githooks
```

GitHub Actions also checks commit messages on pushes and pull requests using
`commitlint.config.mjs`.

## Branch names

Use `<type>/<short-kebab-case-description>` for branch names, for example
`feat/login-page`, `fix/navbar-overflow`, or `chore/update-dependencies`.
Common types include `feat`, `fix`, `chore`, `refactor`, `docs`, `test`, and
`perf`. Ticket IDs are optional, e.g. `feat/#142-user-profile`.
