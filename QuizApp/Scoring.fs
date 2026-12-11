module QuizApp.Scoring

open System.Text.RegularExpressions
open QuizApp.Models

/// Trim, lower-case and collapse inner whitespace so "  List.MAP " matches "list.map".
let normalize (s: string) : string =
    Regex.Replace(s.Trim().ToLowerInvariant(), @"\s+", " ")

/// Compare one user answer against the stored correct answer (pattern matching).
let isCorrect (correct: CorrectAnswer) (answer: UserAnswer) : bool =
    match correct, answer with
    | CorrectChoice expected, Selected picked -> expected = picked
    | CorrectText accepted, Typed text ->
        let given = normalize text
        given <> "" && accepted |> List.exists (fun a -> normalize a = given)
    | _ -> false

/// Evaluate a single question against the user's answers.
let evaluateQuestion (key: Map<int, CorrectAnswer>) (answers: Map<int, UserAnswer>) (q: Question) : QuestionResult =
    let answer = answers |> Map.tryFind q.Id |> Option.defaultValue Unanswered
    let correct =
        match Map.tryFind q.Id key with
        | Some k -> isCorrect k answer
        | None -> false
    { Question = q
      Answer = answer
      IsCorrect = correct
      Earned = if correct then q.Points else 0 }

/// Maximum score achievable in the quiz.
let maxScore (qs: Question list) : int =
    qs |> List.sumBy (fun q -> q.Points)

/// Running score: counts only the questions that already have an answer.
let currentScore (key: Map<int, CorrectAnswer>) (answers: Map<int, UserAnswer>) (qs: Question list) : int =
    qs
    |> List.filter (fun q -> Map.containsKey q.Id answers)
    |> List.map (evaluateQuestion key answers)
    |> List.sumBy (fun r -> r.Earned)

/// Final result of the whole quiz.
let calculateResult (key: Map<int, CorrectAnswer>) (answers: Map<int, UserAnswer>) (qs: Question list) : QuizResult =
    let results = qs |> List.map (evaluateQuestion key answers)
    let score = results |> List.sumBy (fun r -> r.Earned)
    let maxS = maxScore qs
    { Results = results
      Score = score
      MaxScore = maxS
      Percentage = if maxS = 0 then 0.0 else float score / float maxS * 100.0 }

/// Message shown under the final score.
let gradeMessage (percentage: float) : string =
    match percentage with
    | p when p >= 90.0 -> "Excellent work!"
    | p when p >= 70.0 -> "Good job!"
    | p when p >= 50.0 -> "Not bad - keep practicing."
    | _ -> "Keep studying - you'll get there."

/// Text of the correct answer (for the results review).
let describeCorrect (key: Map<int, CorrectAnswer>) (q: Question) : string =
    match Map.tryFind q.Id key, q.Kind with
    | Some (CorrectChoice i), MultipleChoice opts -> List.item i opts
    | Some (CorrectText (first :: _)), _ -> first
    | _ -> "-"

/// Text of what the user answered (for the results review).
let describeAnswer (q: Question) (a: UserAnswer) : string =
    match a, q.Kind with
    | Selected i, MultipleChoice opts when i >= 0 && i < List.length opts -> List.item i opts
    | Typed t, _ when t.Trim() <> "" -> t.Trim()
    | _ -> "(no answer)"
