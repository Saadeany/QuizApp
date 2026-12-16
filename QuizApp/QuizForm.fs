module QuizApp.QuizForm

open System
open System.Drawing
open System.Windows.Forms
open QuizApp.Models
open QuizApp.QuizData
open QuizApp.Scoring

let createQuizForm () : Form =
    let questionArray = List.toArray questions
    let total = questionArray.Length

    // ---------- state (refs, because closures cannot capture 'let mutable') ----------
    let currentIndex = ref 0
    let answers : Map<int, UserAnswer> ref = ref Map.empty

    // ---------- fonts ----------
    let titleFont = new Font("Segoe UI", 12.0f, FontStyle.Bold)
    let bodyFont = new Font("Segoe UI", 11.0f)
    let questionFont = new Font("Segoe UI", 14.0f)
    let smallFont = new Font("Segoe UI", 9.5f, FontStyle.Italic)
    let reviewFont = new Font("Consolas", 10.0f)

    // ---------- form + panels ----------
    let form =
        new Form(
            Text = "F# Quiz Application",
            ClientSize = Size(700, 520),
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false
        )

    let quizPanel = new Panel(Location = Point(0, 0), Size = Size(700, 520))
    let resultPanel = new Panel(Location = Point(0, 0), Size = Size(700, 520), Visible = false)

    // ---------- quiz panel controls ----------
    let progressLabel = new Label(Location = Point(20, 15), Size = Size(300, 25), Font = titleFont)

    let scoreLabel =
        new Label(
            Location = Point(380, 15),
            Size = Size(300, 25),
            Font = titleFont,
            TextAlign = ContentAlignment.MiddleRight
        )

    let pointsLabel =
        new Label(Location = Point(20, 45), Size = Size(400, 20), Font = smallFont, ForeColor = Color.DimGray)

    let questionLabel = new Label(Location = Point(20, 75), Size = Size(660, 85), Font = questionFont)

    let radios =
        Array.init 4 (fun i ->
            new RadioButton(Location = Point(30, 175 + i * 45), Size = Size(640, 35), Font = bodyFont))

    let answerBox =
        new TextBox(
            Location = Point(30, 185),
            Size = Size(640, 30),
            Font = bodyFont,
            PlaceholderText = "Type your answer here",
            Visible = false
        )

    let prevButton = new Button(Text = "Previous", Location = Point(20, 455), Size = Size(120, 40), Font = bodyFont)
    let nextButton = new Button(Text = "Next", Location = Point(560, 455), Size = Size(120, 40), Font = bodyFont)

    // ---------- results panel controls ----------
    let resultTitle =
        new Label(
            Text = "Quiz Finished!",
            Location = Point(20, 15),
            Size = Size(660, 35),
            Font = new Font("Segoe UI", 18.0f, FontStyle.Bold)
        )

    let summaryLabel = new Label(Location = Point(20, 55), Size = Size(660, 30), Font = titleFont)
    let messageLabel = new Label(Location = Point(20, 85), Size = Size(660, 25), Font = bodyFont)

    let reviewBox =
        new TextBox(
            Location = Point(20, 120),
            Size = Size(660, 325),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = reviewFont,
            BackColor = Color.White
        )

    let retakeButton = new Button(Text = "Retake Quiz", Location = Point(20, 455), Size = Size(140, 40), Font = bodyFont)
    let closeButton = new Button(Text = "Close", Location = Point(540, 455), Size = Size(140, 40), Font = bodyFont)

    // ---------- helper functions ----------
    let updateScore () =
        let score = currentScore answerKey answers.Value questions
        scoreLabel.Text <- sprintf "Score: %d / %d" score (maxScore questions)

    /// Read the answer currently shown on screen and store it in the (immutable) answers Map.
    let saveCurrent () =
        let q = questionArray.[currentIndex.Value]

        let answer =
            match q.Kind with
            | MultipleChoice _ ->
                (match radios |> Array.tryFindIndex (fun r -> r.Checked) with
                 | Some i -> Selected i
                 | None -> Unanswered)
            | Written ->
                let t = answerBox.Text.Trim()
                if t = "" then Unanswered else Typed t

        answers.Value <- answers.Value |> Map.add q.Id answer

    /// Show the current question (restoring any previous answer).
    let loadQuestion () =
        let q = questionArray.[currentIndex.Value]
        let saved = answers.Value |> Map.tryFind q.Id |> Option.defaultValue Unanswered

        progressLabel.Text <- sprintf "Question %d of %d" (currentIndex.Value + 1) total
        questionLabel.Text <- q.Text
        pointsLabel.Text <- sprintf "(%d point%s)" q.Points (if q.Points = 1 then "" else "s")

        match q.Kind with
        | MultipleChoice opts ->
            answerBox.Visible <- false

            radios
            |> Array.iteri (fun i r ->
                if i < List.length opts then
                    r.Text <- List.item i opts
                    r.Visible <- true
                    r.Checked <- (saved = Selected i)
                else
                    r.Visible <- false
                    r.Checked <- false)
        | Written ->
            radios
            |> Array.iter (fun r ->
                r.Visible <- false
                r.Checked <- false)

            answerBox.Visible <- true
            answerBox.Text <- (match saved with
                               | Typed t -> t
                               | _ -> "")

        prevButton.Enabled <- currentIndex.Value > 0
        nextButton.Text <- if currentIndex.Value = total - 1 then "Finish" else "Next"

    /// Build and show the results screen.
    let showResults () =
        let result = calculateResult answerKey answers.Value questions

        summaryLabel.Text <- sprintf "Final score: %d / %d  (%.1f%%)" result.Score result.MaxScore result.Percentage
        messageLabel.Text <- gradeMessage result.Percentage

        reviewBox.Text <-
            result.Results
            |> List.mapi (fun i r ->
                let status = if r.IsCorrect then "CORRECT" else "WRONG"

                String.concat
                    Environment.NewLine
                    [ sprintf "Q%d. %s" (i + 1) r.Question.Text
                      sprintf "    Your answer   : %s" (describeAnswer r.Question r.Answer)
                      sprintf "    Correct answer: %s" (describeCorrect answerKey r.Question)
                      sprintf "    %s  (%d / %d)" status r.Earned r.Question.Points ])
            |> String.concat (Environment.NewLine + Environment.NewLine)

        quizPanel.Visible <- false
        resultPanel.Visible <- true

    // ---------- events ----------
    prevButton.Click.Add(fun _ ->
        saveCurrent ()
        updateScore ()
        currentIndex.Value <- currentIndex.Value - 1
        loadQuestion ())

    nextButton.Click.Add(fun _ ->
        saveCurrent ()
        updateScore ()

        if currentIndex.Value < total - 1 then
            currentIndex.Value <- currentIndex.Value + 1
            loadQuestion ()
        else
            let unanswered =
                questions
                |> List.filter (fun q ->
                    match Map.tryFind q.Id answers.Value with
                    | Some Unanswered
                    | None -> true
                    | Some _ -> false)
                |> List.length

            let proceed =
                unanswered = 0
                || MessageBox.Show(
                    sprintf "You left %d question(s) unanswered. Finish anyway?" unanswered,
                    "Finish quiz",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                   ) = DialogResult.Yes

            if proceed then showResults ())

    retakeButton.Click.Add(fun _ ->
        answers.Value <- Map.empty
        currentIndex.Value <- 0
        updateScore ()
        loadQuestion ()
        resultPanel.Visible <- false
        quizPanel.Visible <- true)

    closeButton.Click.Add(fun _ -> form.Close())

    // ---------- assemble UI ----------
    quizPanel.Controls.Add(progressLabel)
    quizPanel.Controls.Add(scoreLabel)
    quizPanel.Controls.Add(pointsLabel)
    quizPanel.Controls.Add(questionLabel)
    radios |> Array.iter (fun r -> quizPanel.Controls.Add(r))
    quizPanel.Controls.Add(answerBox)
    quizPanel.Controls.Add(prevButton)
    quizPanel.Controls.Add(nextButton)

    resultPanel.Controls.Add(resultTitle)
    resultPanel.Controls.Add(summaryLabel)
    resultPanel.Controls.Add(messageLabel)
    resultPanel.Controls.Add(reviewBox)
    resultPanel.Controls.Add(retakeButton)
    resultPanel.Controls.Add(closeButton)

    form.Controls.Add(quizPanel)
    form.Controls.Add(resultPanel)

    updateScore ()
    loadQuestion ()
    form
