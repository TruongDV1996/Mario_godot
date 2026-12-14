using Godot;

namespace MarioGame;

public partial class GoalFlag : Area2D
{
    [Signal]
    public delegate void GoalReachedEventHandler(Player player);

    private bool _triggered;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (_triggered)
        {
            return;
        }

        if (body is Player player)
        {
            _triggered = true;
            EmitSignal(SignalName.GoalReached, player);
        }
    }
}
