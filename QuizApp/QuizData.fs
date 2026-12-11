module QuizApp.QuizData

open QuizApp.Models

/// All quiz questions: 6 multiple-choice (1 point each) + 4 written (2 points each).
let questions : Question list =
    [ // ---------- Multiple choice ----------
      { Id = 1
        Text = "Which keyword is used to define a variable in F#?"
        Kind = MultipleChoice [ "var"; "let"; "def"; "dim" ]
        Points = 1 }
      { Id = 2
        Text = "By default, variables in F# are ..."
        Kind = MultipleChoice [ "Dynamic"; "Mutable"; "Volatile"; "Immutable" ]
        Points = 1 }
      { Id = 3
        Text = "Which operator composes functions from left to right?"
        Kind = MultipleChoice [ ">>"; "<<"; "|>"; "::" ]
        Points = 1 }
      { Id = 4
        Text = "Which keyword stores the result of an asynchronous task inside an async { } block?"
        Kind = MultipleChoice [ "do!"; "yield!"; "let!"; "match!" ]
        Points = 1 }
      { Id = 5
        Text = "Which type expresses only the presence or absence of a value (Some / None)?"
        Kind = MultipleChoice [ "Result"; "Option"; "Set"; "Record" ]
        Points = 1 }
      { Id = 6
        Text = "Which F# data structure stores immutable key-value pairs ordered by key?"
        Kind = MultipleChoice [ "List"; "Array"; "Tuple"; "Map" ]
        Points = 1 }

      // ---------- Written ----------
      { Id = 7
        Text = "Which keyword makes an F# variable changeable (its value can be updated)?"
        Kind = Written
        Points = 2 }
      { Id = 8
        Text = "Which List function applies a given function to every element of a list?"
        Kind = Written
        Points = 2 }
      { Id = 9
        Text = "What is it called when you supply only some of a function's arguments to get a new function back?"
        Kind = Written
        Points = 2 }
      { Id = 10
        Text = "Which case of the Result type represents a failure?"
        Kind = Written
        Points = 2 } ]

/// The answer key: a Map from question Id to its correct answer.
let answerKey : Map<int, CorrectAnswer> =
    Map.ofList
        [ 1, CorrectChoice 1
          2, CorrectChoice 3
          3, CorrectChoice 0
          4, CorrectChoice 2
          5, CorrectChoice 1
          6, CorrectChoice 3
          7, CorrectText [ "mutable" ]
          8, CorrectText [ "List.map"; "map" ]
          9, CorrectText [ "partial application"; "currying" ]
          10, CorrectText [ "Error" ] ]
