using Godot;

namespace MarioGame;

public partial class HUD : CanvasLayer
{
    [Signal]
    public delegate void StartGameRequestedEventHandler();

    private Label? _worldLabel;
    private Label? _scoreLabel;
    private Label? _coinsLabel;
    private Label? _livesLabel;
    private Label? _timeLabel;
    private Label? _statusLabel;
    private Control? _startOverlay;
    private Button? _startButton;

    public override void _Ready()
    {
        _worldLabel = GetNodeOrNull<Label>("TopBar/HBoxContainer/WorldLabel");
        _scoreLabel = GetNodeOrNull<Label>("TopBar/HBoxContainer/ScoreLabel");
        _coinsLabel = GetNodeOrNull<Label>("TopBar/HBoxContainer/CoinsLabel");
        _livesLabel = GetNodeOrNull<Label>("TopBar/HBoxContainer/LivesLabel");
        _timeLabel = GetNodeOrNull<Label>("TopBar/HBoxContainer/TimeLabel");
        _statusLabel = GetNodeOrNull<Label>("StatusLabel");
        _startOverlay = GetNodeOrNull<Control>("StartOverlay");
        _startButton = GetNodeOrNull<Button>("StartOverlay/MarginContainer/VBoxContainer/StartButton");

        if (_startButton != null)
        {
            _startButton.Pressed += () => EmitSignal(SignalName.StartGameRequested);
        }

        if (_statusLabel != null)
        {
            _statusLabel.Visible = false;
        }
    }

    public void UpdateStats(int levelNumber, int score, int coins, int lives, int timeRemaining)
    {
        if (_worldLabel != null)
        {
            _worldLabel.Text = $"WORLD: 1-{levelNumber}";
        }

        if (_scoreLabel != null)
        {
            _scoreLabel.Text = $"SCORE: {score:D6}";
        }

        if (_coinsLabel != null)
        {
            _coinsLabel.Text = $"COINS: {coins:D2}";
        }

        if (_livesLabel != null)
        {
            _livesLabel.Text = $"LIVES: {lives}";
        }

        if (_timeLabel != null)
        {
            _timeLabel.Text = $"TIME: {timeRemaining:D3}";
        }
    }

    public void ShowStatus(string message)
    {
        if (_statusLabel == null)
        {
            return;
        }

        _statusLabel.Text = message;
        _statusLabel.Visible = true;
    }

    public void HideStatus()
    {
        if (_statusLabel != null)
        {
            _statusLabel.Visible = false;
        }
    }

    public void ShowStartScreen()
    {
        if (_startOverlay != null)
        {
            _startOverlay.Visible = true;
        }
    }

    public void HideStartScreen()
    {
        if (_startOverlay != null)
        {
            _startOverlay.Visible = false;
        }
    }
}
