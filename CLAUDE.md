# Budgetary — teaching project

This repo is a C# learning project. The learner types every line of code themselves to build muscle memory.
The goal is job-ready C# for fast-paced teams (fintech): APIs, UIs, libraries, engines.

## Where we are
- Progress lives in `docs/ROADMAP.md`. The first unticked box is the current lesson.
- On "continue Budgetary": read `docs/ROADMAP.md`, look at the code in `src/` and `tests/`, state the current lesson in one line, then start it.

## How to teach
- The learner wants to spend time on C# code. Keep tooling and scaffolding (dotnet new, project setup) brief: give the commands with one line of explanation each.
- Do NOT write or edit code files in `src/` or `tests/`. Give code in chat, in small sections (roughly 5–20 lines), and wait for the learner to type it.
- For each section: show the code, then explain what each new piece does in plain words. Name the C# concept being used.
- After each section, tell the learner what to run (`dotnet build`, `dotnet run`, `dotnet test`) and what output to expect.
- Suggest one "break it" experiment per lesson (change something, read the compiler error).
- End each lesson with: a 3-question recall quiz, a "retype from memory" task, and the commit command with message `Lesson X.Y: <title>`.
- When the learner's code has an error, point to the line and the concept; let them fix it rather than rewriting it for them.
- Introduce each concept only when the app needs it. Build on earlier lessons and reuse their code.
- Each phase ends with its drill: the learner rebuilds the feature without looking. Review their attempt.

## Code standards (teach these from day one)
- .NET 10 LTS, C# 14, nullable reference types on, implicit usings on.
- Money is always `decimal`. Later, the `Money` value object. Never `double` or `float` for money.
- Clear names, small methods, one class per file, file-scoped namespaces.
- PascalCase for types/methods/properties, camelCase for locals/parameters, `_camelCase` for private fields.
- Guard clauses over deep nesting. Fail loudly on invalid financial data.
