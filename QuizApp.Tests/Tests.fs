module QuizApp.Tests

open QuizApp.Models
open QuizApp.QuizData
open QuizApp.Scoring

let mutable passed = 0
let mutable failed = 0

let check (name: string) (condition: bool) =
    if condition then
        passed <- passed + 1
        printfn "[PASS] %s" name
    else
        failed <- failed + 1
        printfn "[FAIL] %s" name

/// Builds an answers Map where every question is answered correctly.
let perfectAnswers : Map<int, UserAnswer> =
    questions
    |> List.map (fun q ->
        let a =
            match Map.find q.Id answerKey with
            | CorrectChoice i -> Selected i
            | CorrectText (first :: _) -> Typed first
            | CorrectText [] -> Unanswered
        (q.Id, a))
    |> Map.ofList

[<EntryPoint>]
let main _ =
    printfn "Running quiz tests..."
    printfn ""

    // ---- data integrity ----
    check "Every question has an entry in the answer key"
        (questions |> List.forall (fun q -> Map.containsKey q.Id answerKey))

    check "Question ids are unique"
        ((questions |> List.map (fun q -> q.Id) |> List.distinct |> List.length) = List.length questions)

    check "Every multiple-choice answer index is inside its options"
        (questions
         |> List.forall (fun q ->
             match q.Kind, Map.find q.Id answerKey with
             | MultipleChoice opts, CorrectChoice i -> i >= 0 && i < List.length opts
             | Written, CorrectText accepted -> not (List.isEmpty accepted)
             | _ -> false))

    check "Quiz has both multiple-choice and written questions"
        ((questions |> List.exists (fun q -> match q.Kind with MultipleChoice _ -> true | _ -> false))
         && (questions |> List.exists (fun q -> q.Kind = Written)))

    // ---- scoring ----
    check "Max score is 14 (6 x 1 + 4 x 2)" (maxScore questions = 14)

    let perfect = calculateResult answerKey perfectAnswers questions
    check "All correct answers give the full score" (perfect.Score = perfect.MaxScore)
    check "All correct answers give 100%" (perfect.Percentage = 100.0)

    let none = calculateResult answerKey Map.empty questions
    check "No answers give a score of 0" (none.Score = 0)
    check "No answers give 0%" (none.Percentage = 0.0)

    let wrongChoice = Map.ofList [ 1, Selected 0 ]
    check "A wrong multiple-choice answer earns 0 points"
        ((evaluateQuestion answerKey wrongChoice (List.head questions)).Earned = 0)

    let rightChoice = Map.ofList [ 1, Selected 1 ]
    check "A correct multiple-choice answer earns its points"
        ((evaluateQuestion answerKey rightChoice (List.head questions)).Earned = 1)

    let onlyChoices =
        perfectAnswers
        |> Map.filter (fun id _ ->
            match (questions |> List.find (fun q -> q.Id = id)).Kind with
            | MultipleChoice _ -> true
            | Written -> false)

    check "Only multiple-choice correct gives 6 points"
        ((calculateResult answerKey onlyChoices questions).Score = 6)

    // ---- written answers ----
    check "Written answer ignores case and extra spaces" (isCorrect (CorrectText [ "mutable" ]) (Typed "  MUTABLE "))
    check "Written answer accepts an alternative spelling" (isCorrect (CorrectText [ "partial application"; "currying" ]) (Typed "Currying"))
    check "Inner whitespace is normalised" (isCorrect (CorrectText [ "partial application" ]) (Typed "partial    application"))
    check "Wrong written answer is rejected" (not (isCorrect (CorrectText [ "mutable" ]) (Typed "immutable")))
    check "Empty written answer is rejected" (not (isCorrect (CorrectText [ "mutable" ]) (Typed "   ")))
    check "Typed answer on a choice question is rejected" (not (isCorrect (CorrectChoice 1) (Typed "1")))
    check "Unanswered is never correct" (not (isCorrect (CorrectChoice 0) Unanswered))

    // ---- running score ----
    check "Running score only counts answered questions"
        (currentScore answerKey (Map.ofList [ 1, Selected 1; 2, Selected 0 ]) questions = 1)

    printfn ""
    printfn "Passed: %d   Failed: %d" passed failed
    if failed = 0 then 0 else 1
