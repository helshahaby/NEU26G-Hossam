using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using QuizConfigurator.Dialogs;
using QuizConfigurator.Models;
using QuizConfigurator.Services;

namespace QuizConfigurator.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly PackStorageService storage = new();
    private readonly OpenTriviaService trivia = new();
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private QuestionPack? activePack;
    private QuestionViewModel? selectedQuestion;
    private bool isPlayMode;
    private string statusMessage = "Ready";
    private List<Question> playQuestions = new();
    private int currentIndex;
    private int score;
    private int remainingTime;
    private bool isAnswerLocked;
    private bool isQuizFinished;
    private string feedbackMessage = "";
    private List<AnswerViewModel> currentAnswers = new();

    public MainWindowViewModel()
    {
        Packs = new ObservableCollection<QuestionPack>();
        Questions = new ObservableCollection<QuestionViewModel>();
        Answers = new ObservableCollection<AnswerViewModel>();
        AddQuestionCommand = new RelayCommand(_ => AddQuestion(), _ => ActivePack != null && !IsPlayMode);
        RemoveQuestionCommand = new RelayCommand(_ => RemoveQuestion(), _ => SelectedQuestion != null && !IsPlayMode);
        NewPackCommand = new RelayCommand(_ => CreatePack(), _ => !IsPlayMode);
        DeletePackCommand = new RelayCommand(_ => DeletePack(), _ => ActivePack != null && !IsPlayMode);
        PackOptionsCommand = new RelayCommand(_ => EditPackOptions(), _ => ActivePack != null && !IsPlayMode);
        ShowEditCommand = new RelayCommand(_ => IsPlayMode = false);
        ShowPlayCommand = new RelayCommand(_ => StartQuiz(), _ => ActivePack?.Questions.Count > 0);
        StartQuizCommand = new RelayCommand(_ => StartQuiz(), _ => ActivePack?.Questions.Count > 0);
        AnswerCommand = new RelayCommand(p => SubmitAnswer(p as AnswerViewModel), _ => !IsAnswerLocked && !IsQuizFinished);
        NextQuestionCommand = new RelayCommand(_ => NextQuestion(), _ => IsAnswerLocked && !IsQuizFinished);
        ImportQuestionsCommand = new RelayCommand(_ => ImportQuestions(), _ => !IsPlayMode);
        ExitCommand = new RelayCommand(_ => Application.Current.Shutdown());
        timer.Tick += Timer_Tick;
        _ = InitializeAsync();
    }

    public ObservableCollection<QuestionPack> Packs { get; }
    public ObservableCollection<QuestionViewModel> Questions { get; }
    public ObservableCollection<AnswerViewModel> Answers { get; }
    public Array Difficulties => Enum.GetValues<Difficulty>().Where(d => d != Difficulty.Any).ToArray();

    public QuestionPack? ActivePack
    {
        get => activePack;
        set
        {
            activePack = value;
            Questions.Clear();
            if (value != null)
                foreach (var q in value.Questions)
                {
                    var questionVm = new QuestionViewModel(q);
                    questionVm.PropertyChanged += QuestionVm_PropertyChanged;
                    Questions.Add(questionVm);
                }
            SelectedQuestion = Questions.FirstOrDefault();
            OnPropertyChanged();
            RefreshCommands();
        }
    }
    public QuestionViewModel? SelectedQuestion
    {
        get => selectedQuestion;
        set { selectedQuestion = value; OnPropertyChanged(); RefreshCommands(); }
    }
    public bool IsPlayMode { get => isPlayMode; set { isPlayMode = value; OnPropertyChanged(); RefreshCommands(); } }
    public string StatusMessage { get => statusMessage; set { statusMessage = value; OnPropertyChanged(); } }
    public int CurrentQuestionNumber => Math.Min(currentIndex + 1, Math.Max(1, playQuestions.Count));
    public string CurrentQuestionText => !IsQuizFinished && currentIndex < playQuestions.Count
        ? playQuestions[currentIndex].Text : (IsQuizFinished ? "Quiz completed" : "Press Play to begin.");
    public int TotalQuestions => playQuestions.Count;
    public int Score { get => score; set { score = value; OnPropertyChanged(); } }
    public int RemainingTime { get => remainingTime; set { remainingTime = value; OnPropertyChanged(); } }
    public bool IsAnswerLocked { get => isAnswerLocked; set { isAnswerLocked = value; OnPropertyChanged(); } }
    public bool IsQuizFinished { get => isQuizFinished; set { isQuizFinished = value; OnPropertyChanged(); OnPropertyChanged(nameof(QuizResult)); } }
    public string QuizResult => $"Your score: {Score} / {TotalQuestions}";
    public string FeedbackMessage { get => feedbackMessage; set { feedbackMessage = value; OnPropertyChanged(); } }

    public RelayCommand AddQuestionCommand { get; }
    public RelayCommand RemoveQuestionCommand { get; }
    public RelayCommand NewPackCommand { get; }
    public RelayCommand DeletePackCommand { get; }
    public RelayCommand PackOptionsCommand { get; }
    public RelayCommand ShowEditCommand { get; }
    public RelayCommand ShowPlayCommand { get; }
    public RelayCommand StartQuizCommand { get; }
    public RelayCommand AnswerCommand { get; }
    public RelayCommand NextQuestionCommand { get; }
    public RelayCommand ImportQuestionsCommand { get; }
    public RelayCommand ExitCommand { get; }

    private async Task InitializeAsync()
    {
        try
        {
            var loaded = await storage.LoadAsync();
            foreach (var pack in loaded) Packs.Add(pack);
            if (Packs.Count == 0)
            {
                var sample = CreateSamplePack();
                Packs.Add(sample);
                ActivePack = sample;
                await SaveAsync();
            }
            else ActivePack = Packs[0];
            StatusMessage = $"Loaded {Packs.Count} question pack(s).";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
            if (Packs.Count == 0)
            {
                var sample = CreateSamplePack();
                Packs.Add(sample);
                ActivePack = sample;
            }
        }
    }

    private static QuestionPack CreateSamplePack() => new()
    {
        Name = "General Knowledge",
        Difficulty = Difficulty.Easy,
        TimeLimitInSeconds = 20,
        Questions = new List<Question>
        {
            new() { Text = "Which planet is known as the Red Planet?", Answers = new() { "Venus", "Mars", "Jupiter", "Mercury" }, CorrectAnswerIndex = 1 },
            new() { Text = "What is the capital of France?", Answers = new() { "Rome", "Madrid", "Paris", "Berlin" }, CorrectAnswerIndex = 2 },
            new() { Text = "How many sides does a hexagon have?", Answers = new() { "Five", "Six", "Seven", "Eight" }, CorrectAnswerIndex = 1 }
        }
    };

    private void AddQuestion()
    {
        if (ActivePack == null) return;
        var q = new QuestionViewModel { Text = "New question", Answer1 = "Answer 1", Answer2 = "Answer 2", Answer3 = "Answer 3", Answer4 = "Answer 4" };
        q.PropertyChanged += QuestionVm_PropertyChanged;
        Questions.Add(q);
        SelectedQuestion = q;
        _ = SyncAndSaveAsync();
    }

    private void RemoveQuestion()
    {
        if (SelectedQuestion == null) return;
        var index = Questions.IndexOf(SelectedQuestion);
        SelectedQuestion.PropertyChanged -= QuestionVm_PropertyChanged;
        Questions.Remove(SelectedQuestion);
        SelectedQuestion = Questions.ElementAtOrDefault(Math.Max(0, index - 1));
        _ = SyncAndSaveAsync();
    }

    private void CreatePack()
    {
        var dialog = new CreateNewPackDialog { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true || string.IsNullOrWhiteSpace(dialog.PackName)) return;
        var pack = new QuestionPack { Name = dialog.PackName.Trim() };
        Packs.Add(pack);
        ActivePack = pack;
        _ = SaveAsync();
    }

    private void DeletePack()
    {
        if (ActivePack == null) return;
        if (MessageBox.Show($"Delete '{ActivePack.Name}'?", "Delete pack", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        Packs.Remove(ActivePack);
        ActivePack = Packs.FirstOrDefault();
        _ = SaveAsync();
    }

    private void EditPackOptions()
    {
        if (ActivePack == null) return;
        var dialog = new PackOptionsDialog(ActivePack) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() == true)
        {
            ActivePack.Name = dialog.PackName;
            ActivePack.Difficulty = dialog.SelectedDifficulty;
            ActivePack.TimeLimitInSeconds = dialog.TimeLimit;
            OnPropertyChanged(nameof(ActivePack));
            _ = SaveAsync();
        }
    }

    private void ImportQuestions()
    {
        var vm = new ImportDialogViewModel(trivia);
        var dialog = new ImportQuestionsDialog(vm) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() == true && ActivePack != null)
        {
            foreach (var question in vm.ImportedQuestions) Questions.Add(new QuestionViewModel(question));
            _ = SyncAndSaveAsync();
            StatusMessage = $"Imported {vm.ImportedQuestions.Count} questions into '{ActivePack.Name}'.";
        }
    }

    private void StartQuiz()
    {
        if (ActivePack == null || ActivePack.Questions.Count == 0) return;
        SyncPackFromViewModels();
        playQuestions = ActivePack.Questions.OrderBy(_ => Random.Shared.Next()).ToList();
        currentIndex = 0;
        Score = 0;
        IsQuizFinished = false;
        IsPlayMode = true;
        ShowCurrentQuestion();
    }

    private void ShowCurrentQuestion()
    {
        if (currentIndex >= playQuestions.Count)
        {
            timer.Stop();
            IsQuizFinished = true;
            Answers.Clear();
            FeedbackMessage = QuizResult;
            OnPropertyChanged(nameof(CurrentQuestionNumber));
            OnPropertyChanged(nameof(CurrentQuestionText));
            return;
        }
        var q = playQuestions[currentIndex];
        Answers.Clear();
        foreach (var pair in q.Answers.Select((answer, index) => new { answer, index }).OrderBy(_ => Random.Shared.Next()))
            Answers.Add(new AnswerViewModel(pair.answer, pair.index == q.CorrectAnswerIndex));
        RemainingTime = Math.Max(5, ActivePack?.TimeLimitInSeconds ?? 30);
        IsAnswerLocked = false;
        FeedbackMessage = "";
        OnPropertyChanged(nameof(CurrentQuestionNumber));
        OnPropertyChanged(nameof(CurrentQuestionText));
        OnPropertyChanged(nameof(TotalQuestions));
        timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        RemainingTime--;
        if (RemainingTime <= 0) SubmitAnswer(null);
    }

    private async void SubmitAnswer(AnswerViewModel? answer)
    {
        if (IsAnswerLocked || IsQuizFinished) return;
        timer.Stop();
        IsAnswerLocked = true;
        if (answer != null)
        {
            answer.IsSelected = true;
        }
        if (answer?.IsCorrect == true)
        {
            Score++;
            FeedbackMessage = "Correct!";
        }
        else
        {
            FeedbackMessage = answer == null ? "Time is up!" : "Incorrect.";
        }
        foreach (var item in Answers) item.ShowFeedback = true;
        var correct = Answers.FirstOrDefault(a => a.IsCorrect)?.Text ?? "";
        FeedbackMessage += $" Correct answer: {correct}";
        await Task.Delay(1400);
        NextQuestion();
    }

    private void NextQuestion()
    {
        if (IsQuizFinished) return;
        currentIndex++;
        ShowCurrentQuestion();
    }

    private void QuestionVm_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        _ = SyncAndSaveAsync();
    }

    private async Task SyncAndSaveAsync()
    {
        SyncPackFromViewModels();
        await SaveAsync();
    }

    private void SyncPackFromViewModels()
    {
        if (ActivePack != null) ActivePack.Questions = Questions.Select(q => q.ToModel()).ToList();
    }

    private async Task SaveAsync()
    {
        try { SyncPackFromViewModels(); await storage.SaveAsync(Packs); }
        catch (Exception ex) { StatusMessage = ex.Message; }
    }

    private void RefreshCommands()
    {
        AddQuestionCommand?.NotifyCanExecuteChanged();
        RemoveQuestionCommand?.NotifyCanExecuteChanged();
        NewPackCommand?.NotifyCanExecuteChanged();
        DeletePackCommand?.NotifyCanExecuteChanged();
        PackOptionsCommand?.NotifyCanExecuteChanged();
        ShowPlayCommand?.NotifyCanExecuteChanged();
        StartQuizCommand?.NotifyCanExecuteChanged();
        ImportQuestionsCommand?.NotifyCanExecuteChanged();
        AnswerCommand?.NotifyCanExecuteChanged();
        NextQuestionCommand?.NotifyCanExecuteChanged();
    }
}
