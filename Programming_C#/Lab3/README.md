# Quiz Configurator — Lab 3

A Windows desktop quiz application built with **C#**, **WPF**, and **XAML**. It lets a user create and manage question packs, edit multiple-choice questions, play a timed quiz, and import questions from the **Open Trivia Database**.

The application uses the **Model–View–ViewModel (MVVM)** pattern to separate quiz data, application logic, and the user interface.

---

## 1. What the application does

### Question-pack management

- Create a new question pack.
- Select an existing pack.
- Rename a pack.
- Set the pack difficulty.
- Set the time limit for each question.
- Delete a pack after confirmation.

### Question editor

Each question contains:

- A question text.
- Four answer choices.
- One answer marked as correct.

In the configuration view, select a question to edit its text and four answers. Use the **Correct answer** list to choose which answer is correct. Add or remove questions using the buttons in the editor.

Changes are saved automatically to local JSON storage.

### Quiz player

Select **Play** or **Start quiz** to begin a quiz using the active question pack.

During a quiz, the application:

- Randomizes the order of the questions.
- Randomizes the order of the four answer choices for each question.
- Displays the current question number and total number of questions.
- Displays a countdown for the current question.
- Locks the answer choices after an answer is submitted or the timer expires.
- Shows whether the answer was correct and displays the correct answer.
- Updates the score and displays the final result when the quiz is complete.

After feedback is shown, the application moves automatically to the next question. The quiz can be started again using **Play again**. Use **Back to editor** to return to configuration mode.

### Open Trivia Database import (VG extension)

The import dialog connects to the public Open Trivia Database API:

<https://opentdb.com/>

It supports:

- Loading the available trivia categories.
- Selecting a category, or leaving the category unselected.
- Selecting a difficulty: Any, Easy, Medium, or Hard.
- Choosing how many questions to import (1–50).
- Importing multiple-choice questions into the active question pack.

The API requests run asynchronously. The application displays messages for network errors, timeouts, invalid responses, and API response codes. Imported HTML-encoded text is decoded before it is added to the question pack.

An internet connection is required for this import feature. The rest of the application can be used with locally saved question packs.

---

## 2. Technology

| Area | Technology |
|---|---|
| Programming language | C# |
| Desktop user interface | Windows Presentation Foundation (WPF) |
| UI markup | XAML |
| Application architecture | Model–View–ViewModel (MVVM) |
| Target framework | .NET 8 (`net8.0-windows`) |
| Local data storage | JSON using `System.Text.Json` |
| Online question source | Open Trivia Database API |
| Asynchronous operations | `async` / `await`, asynchronous file and HTTP operations |

**No database server is used.** The application stores question packs in a local JSON file. SQL Server and SQL Server Management Studio are not required.

---

## 3. Project structure

```text
QuizConfigurator/
│
├── QuizConfigurator.sln
├── QuizConfigurator.csproj
├── App.xaml
├── App.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── README.md
│
├── Models/
│   ├── Difficulty.cs
│   ├── Question.cs
│   └── QuestionPack.cs
│
├── ViewModels/
│   ├── AnswerViewModel.cs
│   ├── ImportDialogViewModel.cs
│   ├── MainWindowViewModel.cs
│   ├── QuestionViewModel.cs
│   ├── RelayCommand.cs
│   └── ViewModelBase.cs
│
├── Views/
│   ├── MenuView.xaml
│   ├── ConfigurationView.xaml
│   └── PlayerView.xaml
│
├── Dialogs/
│   ├── CreateNewPackDialog.xaml
│   ├── PackOptionsDialog.xaml
│   └── ImportQuestionsDialog.xaml
│
├── Services/
│   ├── PackStorageService.cs
│   └── OpenTriviaService.cs
│
└── Converters/
    └── InverseBooleanToVisibilityConverter.cs
```

### Main parts of the code

- **Models** — define the question, question pack, and difficulty data.
- **ViewModels** — hold the UI state and commands, including question editing, quiz progression, scoring, and import-dialog state.
- **Views** — provide the menu, configuration screen, and quiz-player screen.
- **Dialogs** — provide separate windows for creating packs, editing pack options, and importing questions.
- **Services** — handle JSON persistence and communication with the trivia API.
- **Converters** — convert Boolean values into WPF visibility values.

---

## 4. Requirements

To build and run the project, use:

- Windows 10 or Windows 11.
- Visual Studio 2022.
- The **.NET desktop development** workload in Visual Studio Installer.
- The .NET 8 SDK.

The project targets `net8.0-windows` and uses WPF. It does not require a separate SQL database or third-party NuGet package.

---

## 5. How to run the application in Visual Studio

1. Download or clone the project repository.
2. If downloaded as a ZIP file, extract the complete project folder.
3. Open `QuizConfigurator.sln` in Visual Studio 2022.
4. Wait for Visual Studio to load the project and restore dependencies.
5. In the toolbar, select **Debug** and **Any CPU**.
6. Set `QuizConfigurator` as the startup project if it is not already selected.
7. Press **F5** to build and run with the debugger, or **Ctrl+F5** to run without debugging.

The main window should open. On the first launch, the application creates a sample **General Knowledge** question pack if no saved packs are found. This sample makes it possible to try the quiz player immediately.

### Run from a terminal

Open PowerShell in the folder containing `QuizConfigurator.csproj`, then run:

```powershell
dotnet restore
dotnet build
dotnet run
```

If the `dotnet` command is not recognized, install the .NET 8 SDK and reopen the terminal.

---

## 6. How to use the application

### A. Create and configure a question pack

1. Start the application.
2. Select **New pack**.
3. Enter a name for the pack.
4. Select the new pack in the Question Packs list.
5. Select **Pack Options** to change its name, difficulty, and time limit.

### B. Add and edit questions

1. Select **+ Add**.
2. Select the new question in the Questions list.
3. Enter the question text.
4. Enter all four answer choices.
5. Choose the correct answer from the **Correct answer** list.
6. Select another question or continue editing. Changes are saved automatically.

To remove a question, select it and choose **Remove**.

### C. Play a quiz

1. Select the question pack you want to use.
2. Make sure the pack contains at least one question.
3. Select **Play** or **Start quiz**.
4. Select one of the four answer choices before the countdown reaches zero.
5. Read the feedback and the displayed correct answer.
6. Continue through the quiz until the final score appears.
7. Select **Play again** to restart, or **Back to editor** to make changes.

### D. Import questions from the API

1. Make sure the computer has an internet connection.
2. Select **File → Import Questions (VG)**.
3. Wait for the category list to load.
4. Choose a category, difficulty, and question amount.
5. Start the import.
6. When the import succeeds, the questions are added to the active pack.

If the API cannot be reached or does not have enough questions for the selected filters, read the status message in the import dialog and try again with different settings.

---

## 7. Keyboard shortcuts

| Shortcut | Action |
|---|---|
| `Ctrl + N` | Create a new question pack |
| `Ctrl + Q` | Add a question |
| `Delete` | Remove the selected question |
| `Ctrl + O` | Open pack options |
| `Ctrl + P` | Switch to quiz mode |
| `Ctrl + E` | Return to the editor |

The menu also provides the same main actions under **File**, **Edit**, and **View**.

---

## 8. Where the application saves data

Question packs are stored in:

```text
%LOCALAPPDATA%\QuizConfigurator\question-packs.json
```

On a typical Windows installation, this resolves to a path similar to:

```text
C:\Users\<your-windows-user>\AppData\Local\QuizConfigurator\question-packs.json
```

The application creates the folder and JSON file when it saves data for the first time. Existing packs are loaded when the application starts.

To back up your quiz data, close the application and copy `question-packs.json` to another location. To restore it, close the application and put the file back in the same folder.

---

## 9. Testing checklist

Use this checklist to verify the main workflows:

- [ ] Start the application and confirm that the sample pack is available on first launch.
- [ ] Create a new question pack.
- [ ] Change the pack name, difficulty, and time limit.
- [ ] Add a question and enter four answer choices.
- [ ] Select the correct answer.
- [ ] Edit an existing question.
- [ ] Remove a question.
- [ ] Delete a question pack.
- [ ] Close and reopen the application; confirm that saved packs are loaded.
- [ ] Start a quiz and check that the question and answer orders are randomized.
- [ ] Submit a correct answer and check the feedback.
- [ ] Submit an incorrect answer and check that the correct answer is revealed.
- [ ] Allow the timer to expire and check the timeout feedback.
- [ ] Complete a quiz and check the final score.
- [ ] Try the Open Trivia Database import with an internet connection.
- [ ] Try the import without an internet connection and confirm that an error message is shown.

---

## 10. Notes

- The sample question pack is starter data, not a result from the online API.
- API import requires internet access; locally stored packs do not.
- Question-pack data is stored locally on the current Windows user account.
- The project does not use SQL Server, SSMS, or a remote database.
- The project should be built and tested in Visual Studio before submission.

## 11. GitHub submission

Commit the source code and this README to your GitHub repository. The Lab 3 instructions ask for at least **10 meaningful commits**, so make commits as you develop and test separate parts of the application rather than putting the entire project into one commit.

Example commit messages:

1. `Create WPF solution and project structure`
2. `Add question and question pack models`
3. `Implement MVVM base classes and commands`
4. `Create main menu and configuration view`
5. `Add question pack creation and options dialogs`
6. `Implement question editing and validation`
7. `Add asynchronous JSON storage`
8. `Implement quiz player and randomized questions`
9. `Add countdown timer and answer feedback`
10. `Integrate Open Trivia Database import`
11. `Improve error handling and update documentation`

---

**Project:** Quiz Configurator — Lab 3  
**Framework:** .NET 8 WPF  
**Language:** C# / XAML
