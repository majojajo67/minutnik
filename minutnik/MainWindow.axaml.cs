using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly List<string> _history = new();
    private int _remainingSeconds;
    private bool _isRunning;
    private bool _isWorkPhase = true;
    private int _completedCycles;

    public MainWindow()
    {
        InitializeComponent();

        WorkMinutesUpDown.ValueChanged += OnDurationChanged;
        BreakMinutesUpDown.ValueChanged += OnDurationChanged;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;

        LoadRemainingFromCurrentPhase();
        UpdateDisplay();
    }

    private void OnStartPauseClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isRunning)
        {
            PauseTimer();
            return;
        }

        if (_remainingSeconds <= 0)
        {
            LoadRemainingFromCurrentPhase();
        }

        _isRunning = true;
        _timer.Start();
        StartPauseButton.Content = "Pauza";
        WorkMinutesUpDown.IsEnabled = false;
        BreakMinutesUpDown.IsEnabled = false;
    }

    private void OnResetClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PauseTimer();
        _isWorkPhase = true;
        _completedCycles = 0;
        LoadRemainingFromCurrentPhase();
        UpdateDisplay();
    }

    private void OnDurationChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (_isRunning)
        {
            return;
        }

        LoadRemainingFromCurrentPhase();
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _remainingSeconds--;
        if (_remainingSeconds > 0)
        {
            UpdateDisplay();
            return;
        }

        if (_isWorkPhase)
        {
            _completedCycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_completedCycles}");
            HistoryList.ItemsSource = _history.ToArray();
            _isWorkPhase = false;
            LoadRemainingFromCurrentPhase();
            UpdateDisplay();
            return;
        }

        _isWorkPhase = true;
        LoadRemainingFromCurrentPhase();
        PauseTimer();
        UpdateDisplay();
    }

    private void PauseTimer()
    {
        _isRunning = false;
        _timer.Stop();
        StartPauseButton.Content = "Start";
        WorkMinutesUpDown.IsEnabled = true;
        BreakMinutesUpDown.IsEnabled = true;
    }

    private void LoadRemainingFromCurrentPhase()
    {
        int minutes = _isWorkPhase
            ? GetMinutes(WorkMinutesUpDown, 25)
            : GetMinutes(BreakMinutesUpDown, 5);
        _remainingSeconds = minutes * 60;
    }

    private static int GetMinutes(NumericUpDown control, int fallback)
    {
        if (control.Value is null)
        {
            return fallback;
        }

        int minutes = (int)control.Value;
        return minutes < 1 ? fallback : minutes;
    }

    private void UpdateDisplay()
    {
        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;
        TimeTextBlock.Text = $"{minutes:00}:{seconds:00}";
        PhaseTextBlock.Text = _isWorkPhase ? "Praca" : "Przerwa";
        CyclesTextBlock.Text = $"Cykle: {_completedCycles}";
    }
}
