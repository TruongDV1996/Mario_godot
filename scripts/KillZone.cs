using Godot;

namespace MarioGame;

public partial class KillZone : Area2D
{
    [Signal]
    public delegate void PlayerFellEventHandler(Player player);

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            EmitSignal(SignalName.PlayerFell, player);
        }
    }
}
