module QuizApp.Models

/// What the correct answer looks like (stored separately from the questions).
type CorrectAnswer =
    | CorrectChoice of int          // index of the right option
    | CorrectText of string list    // every accepted spelling of a written answer

/// The two kinds of questions in the quiz.
type QuestionKind =
    | MultipleChoice of options: string list
    | Written

/// A question is an immutable record.
type Question =
    { Id: int
      Text: string
      Kind: QuestionKind
      Points: int }


/// What the user typed / picked for one question.
type UserAnswer =
    | Selected of int
    | Typed of string
    | Unanswered

/// The evaluation of a single question.
type QuestionResult =
    { Question: Question
      Answer: UserAnswer
      IsCorrect: bool
      Earned: int }

/// The evaluation of the whole quiz.
type QuizResult =
    { Results: QuestionResult list
      Score: int
      MaxScore: int
      Percentage: float }
