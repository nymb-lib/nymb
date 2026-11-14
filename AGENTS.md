# Agent instructions

## Code and architecture

- Keep changes compatible with both target frameworks: `net10.0` and `net11.0`.
- When changing localized user messages, edit the `.resx` source file rather
  than the generated `UserMessages.Designer.cs`.

## Code quality

- Prefer clear names and straightforward control flow; make intent explicit.
- Keep methods and types focused. Extract helpers or introduce abstractions when
  they make the code easier to understand or maintain, not just to reduce line
  count.
- Avoid unnecessary duplication, but do not generalize code that serves
  unrelated purposes.
- Make state changes, side effects, and error handling explicit.
- Preserve the existing architecture and public API unless the task requires
  changing them.

## Workflow and quality gates

- Update documentation or examples when behavior changes in a user-visible way.

## Solution

- Use the .NET SDK selected by `global.json`.
- The solution is `Nymb.slnx`. Production code is in `src/`; tests are in
  `test/`.
- The test project uses xUnit v3 with Microsoft.Testing.Platform.
- Nullable reference types and implicit usings are enabled in both projects.
- For C# code, use the latest language features supported by the project's
  target framework and the .NET SDK selected by `global.json`; use older
  syntax only when compatibility requires it.

## Common commands

Run these from the repository root:

```sh
dotnet restore Nymb.slnx
dotnet build Nymb.slnx --no-restore
dotnet test Nymb.slnx --no-build
```

Run restore before using `--no-restore`, and build before using `--no-build`.
Omit those options when the corresponding step has not run or inputs have
changed.

## Tests

When adding or renaming tests, follow the test-writing skill in
[`.github/skills/test-writing/SKILL.md`](.github/skills/test-writing/SKILL.md).
Apply it to every test you create; do not introduce a competing naming
convention.

## GitHub issues

- Write GitHub issue titles and descriptions in English.

## Git conventions

- Format commit subjects as `<type>[optional scope][!]: <description>`.
- Use only these commit types: `feat`, `fix`, `docs`, `test`, `refactor`, and
  `chore`. Put `!` before the colon to mark a breaking change.
- Name branches `<type>/<short-kebab-case-description>`; common types include
  `feat`, `fix`, `chore`, `refactor`, `docs`, `test`, and `perf`. Ticket IDs are
  optional.
- Enable the repository's commit-msg hook in each clone with
  `git config core.hooksPath .githooks`.

Keep changes focused, preserve existing project conventions, and do not edit
generated build output under `bin/` or `obj/`.
