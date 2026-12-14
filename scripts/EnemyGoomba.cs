using Godot;

namespace MarioGame;

public partial class EnemyGoomba : CharacterBody2D
{
	[Signal]
	public delegate void DefeatedEventHandler(int scoreValue);

	[Signal]
	public delegate void PlayerHitEventHandler(Player player);

	[Export] public float MoveSpeed { get; set; } = 55.0f;
	[Export] public float Gravity { get; set; } = 980.0f;
	[Export] public int ScoreValue { get; set; } = 100;
	[Export] public int Direction { get; set; } = -1;

	private bool _isDefeated;
	private float _animTimer;
	private Area2D? _hitbox;
	private Sprite2D? _visual;

	public override void _Ready()
	{
		AddToGroup("enemies");
		_hitbox = GetNodeOrNull<Area2D>("Hitbox");
		_visual = GetNodeOrNull<Sprite2D>("Visual");
		if (_hitbox != null)
		{
			_hitbox.BodyEntered += OnHitboxBodyEntered;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isDefeated)
		{
			return;
		}

		float dt = (float)delta;
		_animTimer += dt * 6.0f;
		if (_visual != null)
		{
			_visual.Frame = (int)_animTimer % 2;
		}

		Vector2 velocity = Velocity;

		if (!IsOnFloor())
		{
			velocity.Y += Gravity * dt;
		}

		velocity.X = Direction * MoveSpeed;
		Velocity = velocity;
		MoveAndSlide();

		if (IsOnWall())
		{
			Direction *= -1;
		}
	}

	private void OnHitboxBodyEntered(Node2D body)
	{
		if (_isDefeated || body is not Player player)
		{
			return;
		}

		bool isStomp = player.Velocity.Y > 0.0f && player.GlobalPosition.Y < GlobalPosition.Y - 4.0f;
		if (isStomp)
		{
			_isDefeated = true;
			player.Bounce();
			EmitSignal(SignalName.Defeated, ScoreValue);
			QueueFree();
		}
		else
		{
			EmitSignal(SignalName.PlayerHit, player);
		}
	}
}
