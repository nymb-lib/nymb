# Nymb

Write your filter logic — not a parser

## Project Overview

This project is an extensible .NET library that translates user-friendly filter query strings into a strongly typed Abstract Syntax Tree (AST). The AST can then be transformed into LINQ expressions or SQL.

The goal is to provide a clean, predictable, and maintainable parsing pipeline that turns natural filter syntax into structured, reusable logic while preserving type safety and supporting developer-friendly diagnostics.

---

### Core Architecture

The library is built around four foundational pillars:

#### 1. The Lexer
The lexer is intentionally free of domain-specific rules and operator logic. Its responsibility is to scan the raw input string efficiently and split it into a stream of elementary tokens.

This makes the lexer:
- resource-efficient
- easy to test
- independent of business rules
- reusable for different parsing scenarios

#### 2. The Parser
The parser is the context-aware component of the system. It uses recursive descent parsing with lookahead (Peek) to interpret token sequences based on grammar order and surrounding context.

Rather than blindly matching tokens, it determines whether each token sequence represents:
- a field
- an operator
- a value
- a logical expression
- a grouped subexpression

This contextual interpretation is central to correctly handling many real-world query patterns.

#### 3. The Query Catalog
The query catalog acts as the central, runtime-configurable definition of allowed filter predicates.

It enables:
- centralized rule management
- runtime extensibility
- clean validation behavior
- intelligent error correction and suggestion generation

This design avoids hardcoding operator semantics into the lexer and keeps the system flexible for future language features or domain-specific additions.

#### 4. Filter Predicates
Applications define the filter language by implementing filter predicate types. Each predicate has a `Name` used to identify it in the filter string. The API separates predicates by backend and input shape:

| Input shape | Expression tree (sync / async) | SQL (sync / async) |
|---|---|---|
| Name only, such as `MyIssues` | `ExpressionNamedFilterPredicate<TModel>` / `AsyncExpressionNamedFilterPredicate<TModel>` | `SqlNamedFilterPredicate` / `AsyncSqlNamedFilterPredicate` |
| Name and value, such as `Status Active` | `ExpressionValueFilterPredicate<TModel, TValue>` / `AsyncExpressionValueFilterPredicate<TModel, TValue>` | `SqlValueFilterPredicate<TValue>` / `AsyncSqlValueFilterPredicate<TValue>` |
| Name, operator, and value, such as `Country == AT` | `ExpressionComparisonFilterPredicate<TModel, TValue>` / `AsyncExpressionComparisonFilterPredicate<TModel, TValue>` | `SqlComparisonFilterPredicate<TValue>` / `AsyncSqlComparisonFilterPredicate<TValue>` |
| Automatically applied to every query | `ExpressionAlwaysAppliedFilterPredicate<TModel>` / `AsyncExpressionAlwaysAppliedFilterPredicate<TModel>` | `SqlAlwaysAppliedFilterPredicate` / `AsyncSqlAlwaysAppliedFilterPredicate` |

Expression-tree predicates for a query use the same `TModel`, so their results can be combined into one expression. SQL predicates do not require a model type. Expression and SQL predicates are separate extension points; an application implements the backend it uses.

Choose either a synchronous predicate base or its asynchronous `Async...` counterpart. The asynchronous bases expose `GetPredicateAsync` methods returning `Task<T>` and accepting an optional `CancellationToken`, which implementations should observe when performing cancellable asynchronous work. These are predicate-definition extension points; the current parser does not execute or await them.

Comparison predicates declare their supported operators. `FilterOperators` accepts either one operator or an immutable list:

```csharp
public sealed class CountryFilterPredicate : SqlComparisonFilterPredicate<string>
{
    public override string Name => "Country";
    public override FilterOperators Operators => FilterOperators.From("==", "!=");

    public override SqlPredicateResult GetPredicate(string @operator, string value)
    {
        var sqlOperator = @operator switch
        {
            "==" => "=",
            "!=" => "<>",
            _ => throw new ArgumentException($"Unsupported operator: {@operator}")
        };

        return SqlPredicate.From(
            $"Country {sqlOperator} @country",
            new Dictionary<string, object> { ["country"] = value });
    }
}
```

The parser checks that an operator is declared before calling `GetPredicate`. The predicate implementation is responsible for handling every operator it declares. SQL values should be passed as parameters rather than interpolated into SQL.

Predicates parsed from user input return either an expression/SQL result or `DiscardedPredicate`. This allows an implementation to intentionally ignore a recognized filter. Always-applied predicates are registered and evaluated separately; they return a result directly and are combined with the user's filter as `alwaysAppliedFilter AND (userFilter)`.

The common `FilterPredicate` base provides the predicate name. Its internal constructor prevents consumers from deriving directly from it; consumers derive from the supported backend- and shape-specific abstract types instead.

Concrete predicate implementations are discovered from consumer assemblies and registered through dependency injection. Expression, SQL, and always-applied predicates are collected through their respective base types, keeping the execution paths separate.

---

### Detailed Parser Requirements

#### 1. Predicate Shapes
The parser distinguishes named, value, and comparison predicates based on token sequences and lookahead. Logical expressions support AND / OR combinations; parentheses allow nested groups.

#### 2. Flexible Operator Handling
Operators are not hardcoded into the lexer. Instead, the parser matches candidate operator words or symbols dynamically against the injected QueryCatalog at runtime.

This architecture provides:
- configurable operators
- extensibility without parser rewrites
- compatibility with custom operator sets
- reduced coupling between parsing and operator semantics

If a predicate name collides with an operator name, grammar order resolves the ambiguity:
- predicate name
- operator
- value

This ensures deterministic interpretation and reduces unexpected parsing errors.

#### 3. Intelligent Error Handling and Smart Suggestions
The parser must provide meaningful feedback when users omit quotes around multi-word macros or field names, such as:

- My Issues
- Active Users

In these cases, the parser detects adjacent tokens, combines them, checks the result against the query catalog, and raises a precise, actionable error message.

Example behavior:
- detect likely missing quoting
- compare candidate phrases against registered filter predicates in the query catalog
- produce a helpful suggestion such as:
  “Did you mean 'My Issues'?”

This creates a much better developer and end-user experience and reduces confusion when query syntax is close to valid but not quite correct.

---

### Summary

The design aims to make filter-query parsing robust and developer-friendly:

- a lightweight lexer handles tokenization cleanly
- a context-aware parser interprets expressions correctly
- a centralized query catalog enables runtime flexibility
- application-defined predicates provide the query language and its LINQ or SQL behavior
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
