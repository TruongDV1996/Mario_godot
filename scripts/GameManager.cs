using Godot;

namespace MarioGame;

public partial class GameManager : Node2D
{
    [Export] public int InitialLives { get; set; } = 3;
    [Export] public float LevelTimeSeconds { get; set; } = 300.0f;
    [Export]
    public string[] LevelPaths { get; set; } =
    [
        "res://scenes/levels/Level1.tscn",
        "res://scenes/levels/Level2.tscn",
        "res://scenes/levels/Level3.tscn",
        "res://scenes/levels/Level4.tscn"
    ];

    private int _score;
    private int _coins;
    private int _lives;
    private int _currentLevelIndex;
    private float _timeRemaining;
    private bool _hasStarted;
    private bool _isGameEnded;
    private bool _isTransitioning;
    private float _damageCooldown;

    private HUD? _hud;
    private AudioManager? _audio;
    private Node2D? _currentLevel;
    private Marker2D? _playerSpawn;

    public override void _Ready()
    {
        _lives = InitialLives;
        _hud = GetNodeOrNull<HUD>("HUD");
        _audio = GetNodeOrNull<AudioManager>("AudioManager");

        if (_hud != null)
        {
            _hud.StartGameRequested += OnStartGameRequested;
        }

        if (GetNodeOrNull<Node2D>("Level1") is Node2D existingLevel)
        {
            RemoveChild(existingLevel);
            existingLevel.QueueFree();
        }

        LoadLevel(0);
        SetCurrentPlayerActive(false);
        _hud?.ShowStartScreen();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
        {
            if (keyEvent.Keycode == Key.F11 || (keyEvent.Keycode == Key.Enter && keyEvent.AltPressed))
            {
                ToggleFullscreen();
            }
        }
    }

    private void ToggleFullscreen()
    {
        Window window = GetWindow();
        window.Mode = window.Mode == Window.ModeEnum.Fullscreen
            ? Window.ModeEnum.Windowed
            : Window.ModeEnum.Fullscreen;
    }

    public override void _Process(double delta)
    {
        if (!_hasStarted)
        {
            if (Input.IsKeyPressed(Key.Enter) || Input.IsKeyPressed(Key.KpEnter) || Input.IsActionJustPressed("jump"))
            {
                OnStartGameRequested();
            }
            return;
        }

        if (_isGameEnded)
        {
            if (Input.IsKeyPressed(Key.R))
            {
                GetTree().ReloadCurrentScene();
            }
            return;
        }

        if (_isTransitioning)
        {
            return;
        }

        float dt = (float)delta;
        if (_damageCooldown > 0.0f)
        {
            _damageCooldown = Mathf.Max(0.0f, _damageCooldown - dt);
        }

        int previousSecond = Mathf.CeilToInt(_timeRemaining);
        _timeRemaining = Mathf.Max(0.0f, _timeRemaining - dt);
        int currentSecond = Mathf.CeilToInt(_timeRemaining);

        if (currentSecond != previousSecond)
        {
            RefreshHud();
        }

        if (_timeRemaining <= 0.0f)
        {
            TriggerGameOver("TIME UP! - Press R to Restart");
        }
    }

    private void LoadLevel(int index)
    {
        if (index < 0 || index >= LevelPaths.Length)
        {
            return;
        }

        if (_currentLevel != null)
        {
            RemoveChild(_currentLevel);
            _currentLevel.QueueFree();
            _currentLevel = null;
        }

        PackedScene? levelScene = GD.Load<PackedScene>(LevelPaths[index]);
        if (levelScene == null)
        {
            GD.PushError($"Failed to load level scene: {LevelPaths[index]}");
            return;
        }

        _currentLevelIndex = index;
        _timeRemaining = LevelTimeSeconds;
        _damageCooldown = 0.0f;
        _isTransitioning = false;

        _currentLevel = levelScene.Instantiate<Node2D>();
        AddChild(_currentLevel);
        MoveChild(_currentLevel, 0);

        _playerSpawn = _currentLevel.GetNodeOrNull<Marker2D>("PlayerSpawn");
        ConnectLevelSignals(_currentLevel);
        _hud?.HideStatus();
        RefreshHud();
    }

    private void ConnectLevelSignals(Node level)
    {
        foreach (Node node in GetTree().GetNodesInGroup("coins"))
        {
            if (node is Coin coin && level.IsAncestorOf(coin))
            {
                coin.Collected += OnCoinCollected;
            }
        }

        foreach (Node node in GetTree().GetNodesInGroup("question_blocks"))
        {
            if (node is QuestionBlock block && level.IsAncestorOf(block))
            {
                block.BlockHit += OnQuestionBlockHit;
            }
        }

        foreach (Node node in GetTree().GetNodesInGroup("enemies"))
        {
            if (node is EnemyGoomba enemy && level.IsAncestorOf(enemy))
            {
                enemy.Defeated += OnEnemyDefeated;
                enemy.PlayerHit += OnPlayerDamaged;
            }
        }

        if (level.GetNodeOrNull<KillZone>("KillZone") is KillZone killZone)
        {
            killZone.PlayerFell += OnPlayerFell;
        }

        if (level.GetNodeOrNull<GoalFlag>("GoalFlag") is GoalFlag goalFlag)
        {
            goalFlag.GoalReached += OnGoalReached;
        }

        if (level.GetNodeOrNull<Player>("Player") is Player player)
        {
            player.Jumped += OnPlayerJumped;
        }
    }

    private void OnPlayerJumped()
    {
        _audio?.PlayJump();
    }

    private void OnCoinCollected(int coinValue, int scoreValue)
    {
        _audio?.PlayCoin();
        AddCoins(coinValue);
        AddScore(scoreValue);
    }

    private void OnQuestionBlockHit(int rewardCoins, int rewardScore)
    {
        _audio?.PlayCoin();
        AddCoins(rewardCoins);
        AddScore(rewardScore);
    }

    private void OnEnemyDefeated(int scoreValue)
    {
        _audio?.PlayStomp();
        AddScore(scoreValue);
    }

    private void OnPlayerDamaged(Player player)
    {
        if (_damageCooldown > 0.0f || _isGameEnded)
        {
            return;
        }

        _damageCooldown = 1.0f;
        HandlePlayerLifeLost(player);
    }

    private void OnPlayerFell(Player player)
    {
        if (_isGameEnded)
        {
            return;
        }

        HandlePlayerLifeLost(player);
    }

    private void OnStartGameRequested()
    {
        if (_hasStarted)
        {
            return;
        }

        _hasStarted = true;
        _hud?.HideStartScreen();
        SetCurrentPlayerActive(true);
    }

    private void SetCurrentPlayerActive(bool active)
    {
        if (_currentLevel?.GetNodeOrNull<Player>("Player") is Player player)
        {
            player.SetPhysicsProcess(active);
        }
    }

    private void HandlePlayerLifeLost(Player player)
    {
        _lives = Mathf.Max(0, _lives - 1);
        RefreshHud();

        if (_lives <= 0)
        {
            player.SetPhysicsProcess(false);
            TriggerGameOver("GAME OVER - Press R to Restart");
            return;
        }

        _damageCooldown = 1.2f;
        _audio?.PlayHurt();
        if (_playerSpawn != null)
        {
            player.GlobalPosition = _playerSpawn.GlobalPosition;
            player.Velocity = Vector2.Zero;
        }
        player.PlayHurtBlink(1.2f);
    }

    private void OnGoalReached(Player player)
    {
        if (_isGameEnded || _isTransitioning)
        {
            return;
        }

        _audio?.PlayStageClear();
        int timeBonus = Mathf.CeilToInt(_timeRemaining) * 10;
        _score += timeBonus;
        player.SetPhysicsProcess(false);
        RefreshHud();

        int nextLevelIndex = _currentLevelIndex + 1;
        if (nextLevelIndex < LevelPaths.Length)
        {
            _isTransitioning = true;
            _hud?.ShowStatus($"STAGE 1-{_currentLevelIndex + 1} CLEAR!");
            SceneTreeTimer timer = GetTree().CreateTimer(1.5f);
            timer.Timeout += () => LoadLevel(nextLevelIndex);
            return;
        }

        _isGameEnded = true;
        _hud?.ShowStatus("VICTORY! - Press R to Play Again");
    }

    private void TriggerGameOver(string message)
    {
        _isGameEnded = true;
        _audio?.PlayGameOver();
        if (_currentLevel?.GetNodeOrNull<Player>("Player") is Player player)
        {
            player.SetPhysicsProcess(false);
        }

        _hud?.ShowStatus(message);
    }

    private void AddCoins(int amount)
    {
        _coins += amount;
        if (_coins >= 100)
        {
            _coins -= 100;
            _lives += 1;
        }
        RefreshHud();
    }

    private void AddScore(int amount)
    {
        _score += amount;
        RefreshHud();
    }

    private void RefreshHud()
    {
        _hud?.UpdateStats(_currentLevelIndex + 1, _score, _coins, _lives, Mathf.CeilToInt(_timeRemaining));
    }
}
