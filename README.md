# F# Quiz Application (PL3)

A quiz program written in **F#** with a **Windows Forms** UI.
It has multiple-choice questions, written questions, a stored answer key, a running score, a results screen with a per-question review, and tests.

## Folder structure

```
QuizApp_Project/
├── README.md
├── QuizApp/                    <- the application (Windows Forms)
│   ├── QuizApp.fsproj
│   ├── Models.fs               <- records + discriminated unions (Question, UserAnswer, ...)
│   ├── QuizData.fs             <- the questions (list of records) + answer key (Map)
│   ├── Scoring.fs              <- pure functions: isCorrect, calculateResult, currentScore, ...
│   ├── QuizForm.fs             <- Windows Forms UI
│   └── Program.fs              <- entry point
└── QuizApp.Tests/              <- console test runner (no UI)
    ├── QuizApp.Tests.fsproj
    └── Tests.fs
```

Order of files in `QuizApp.fsproj` matters in F#: `Models -> QuizData -> Scoring -> QuizForm -> Program`.

## Requirements

- **Windows** (Windows Forms only runs on Windows)
- **.NET 8 SDK** - check with `dotnet --version` (see Section 2)
- Optional: Visual Studio Code + the **Ionide-F#** extension

> If you have a different SDK (for example .NET 9), change `net8.0-windows` to `net9.0-windows`
> in `QuizApp/QuizApp.fsproj` and `net8.0` to `net9.0` in `QuizApp.Tests/QuizApp.Tests.fsproj`.

## How to run the quiz

Open a terminal in the `QuizApp_Project` folder, then:

```
cd QuizApp
dotnet run
```

The quiz window opens. Answer each question, use **Previous / Next** to move, and press **Finish** on the last question to see your results.

## How to run the tests

```
cd QuizApp.Tests
dotnet run
```

Each test prints `[PASS]` or `[FAIL]`, then a summary line. The exit code is `0` when every test passes.

## How the project covers the requirements

| Requirement | Where |
|---|---|
| Multiple-choice questions | `QuizData.fs` - questions 1-6 (`MultipleChoice` kind, 1 point each) |
| Written questions | `QuizData.fs` - questions 7-10 (`Written` kind, 2 points each) |
| Store correct answers | `QuizData.fs` - `answerKey : Map<int, CorrectAnswer>` |
| Questions stored as Records | `Models.fs` - `Question` record; `QuizData.fs` - `questions` list |
| Track score while answering | `QuizForm.fs` - score label updates after every answer (`updateScore`) |
| Score calculation functions | `Scoring.fs` - `isCorrect`, `evaluateQuestion`, `currentScore`, `calculateResult` |
| Display results | `QuizForm.fs` - `showResults` (final score, percentage, message, answer review) |
| Windows Forms UI | `QuizForm.fs` + `Program.fs` |
| Test the quiz | `QuizApp.Tests/Tests.fs` |

Functional concepts used: immutable data (records, `Map`, lists), first-class functions
(`List.map`, `List.filter`, `Array.iteri`, ...), and pattern matching (`isCorrect`, `saveCurrent`, `loadQuestion`, `gradeMessage`).

## Adding or editing questions

1. Add a new record to the `questions` list in `QuizData.fs` with a **new unique `Id`**.
2. Add its answer to the `answerKey` Map:
   - multiple choice: `11, CorrectChoice 2` (index of the correct option, starting from 0; up to 4 options)
   - written: `11, CorrectText [ "answer"; "other accepted spelling" ]` (case and extra spaces are ignored)
3. Update the "Max score" test in `Tests.fs` if the total points change.

## Git / GitHub reminder (Section 4)

Every team member must use Git and GitHub for the project:

```
git init
git add .
git commit -m "Quiz application"
git remote add origin <your-repo-url>
git push -u origin master
```
