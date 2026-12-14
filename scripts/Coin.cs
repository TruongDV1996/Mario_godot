using Godot;

namespace MarioGame;

public partial class Coin : Area2D
{
	[Signal]
	public delegate void CollectedEventHandler(int coinValue, int scoreValue);

	[Export] public int CoinValue { get; set; } = 1;
	[Export] public int ScoreValue { get; set; } = 200;

	private bool _collected;

	public override void _Ready()
	{
		AddToGroup("coins");
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (_collected || body is not Player)
		{
			return;
		}

		_collected = true;
		EmitSignal(SignalName.Collected, CoinValue, ScoreValue);
		QueueFree();
	}
}
