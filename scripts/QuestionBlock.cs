using Godot;

namespace MarioGame;

public partial class QuestionBlock : StaticBody2D
{
    [Signal]
    public delegate void BlockHitEventHandler(int rewardCoins, int rewardScore);

    [Export] public int RewardCoins { get; set; } = 1;
    [Export] public int RewardScore { get; set; } = 200;

    private bool _used;
    private Area2D? _bumpDetector;
    private Sprite2D? _boxVisual;

    public override void _Ready()
    {
        AddToGroup("question_blocks");
        _bumpDetector = GetNodeOrNull<Area2D>("BumpDetector");
        _boxVisual = GetNodeOrNull<Sprite2D>("Visual");

        if (_bumpDetector != null)
        {
            _bumpDetector.BodyEntered += OnBumpBodyEntered;
        }
    }

    private void OnBumpBodyEntered(Node2D body)
    {
        if (_used || body is not Player player)
        {
            return;
        }

        if (player.Velocity.Y >= 0.0f)
        {
            return;
        }

        _used = true;
        if (_boxVisual != null)
        {
            _boxVisual.Texture = GD.Load<Texture2D>("res://assets/sprites/question_block_used.png");
        }

        PlayBumpAnimation();
        EmitSignal(SignalName.BlockHit, RewardCoins, RewardScore);
    }

    private void PlayBumpAnimation()
    {
        float startY = Position.Y;
        Tween tween = CreateTween();
        tween.TweenProperty(this, "position:y", startY - 6.0f, 0.08f);
        tween.TweenProperty(this, "position:y", startY, 0.08f);
    }
}
