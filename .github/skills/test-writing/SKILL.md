---
name: test-writing
description: Use when creating or changing automated tests, to guide test design, naming, and tutorial-style organization.
---

# Writing and naming tests

Write tests for observable behavior, not implementation details. Keep each test
focused on one meaningful behavior and make it deterministic and independent of
other tests.

## Names

- Use a clear statement of the behavior, understandable to someone familiar
  with the problem domain. Prefer plain English and separate words with
  underscores.
- Describe the scenario and its observable outcome specifically, and state a
  fact rather than an intention. For example:
  `Delivery_with_a_past_date_is_invalid`.
- Avoid a fixed `Method_Scenario_Result` template and names coupled to
  implementation details. Mention a system-under-test method only when
  describing behavior is impractical, such as for simple utility code.
- Keep names concise without losing meaning. Give test classes a recognizable
  subject name, commonly ending in `Tests`; a class is an organizational entry
  point, and its tests may cover behavior involving multiple production
  classes.
- Keep naming consistent across the test suite: use the same terminology for
  the same concepts and follow established conventions for test and variable
  names.
- Place tests under the test root namespace, followed by the production
  namespace's subnamespace. For example, tests for `Nymb.Lexer` belong in
  `Nymb.Tests.Lexer`, with a class such as `LexerTests`. If a test covers
  behavior across multiple production namespaces, use the subnamespace of its
  primary subject.

## Test quality

- Use xUnit v3 conventions and attributes supported by this repository's
  Microsoft.Testing.Platform runner.
- Make tests repeatable: do not depend on execution order, shared mutable state,
  wall-clock timing, or external services unless the test explicitly exercises
  that integration.
- Keep tests isolated and focused so a small behavior change ideally fails only
  the test for that behavior; its name should make the changed behavior clear.
- Assert externally observable results. Keep setup and actions easy to find;
  use Arrange/Act/Assert structure when it improves clarity, not as a rigid
  template.
- Keep assertions easy to read as plain-English statements. Assign nontrivial
  expected values to descriptively named variables instead of constructing
  them inline in an assertion.
- Use a theory when several inputs illustrate the same behavior; use separate
  facts when the scenarios verify meaningfully different behavior.
- Keep tests easy to debug, even when that takes a few more lines. Store
  intermediate results in descriptively named local variables instead of
  nesting meaningful operations inside assertions. For example, assign the
  tokenization result to `tokens` before asserting that it contains one token;
  this makes the complete result easy to inspect in a debugger.

## Tests as tutorials

- For test classes intended to teach a behavior, write the tests as
  documentation and learning material, not only as regression checks.
- Order those tests from the simplest concept to progressively more difficult
  cases so a reader can work through the file from top to bottom.
- Make each test's name and any necessary short explanation clarify what the
  example teaches and why the behavior matters.
- When a component has several substantial responsibilities, give each
  responsibility its own focused test class. For example, keep lexer escaping
  tests separate from bare-token tests.

Source: [You are naming your tests wrong!](https://enterprisecraftsmanship.com/posts/you-naming-tests-wrong/)
