using Godot;

namespace MarioGame;

public partial class Player : CharacterBody2D
{
    [Signal]
    public delegate void JumpedEventHandler();

    [ExportGroup("Movement")]
    [Export] public float WalkSpeed { get; set; } = 140.0f;
    [Export] public float RunSpeed { get; set; } = 230.0f;
    [Export] public float Acceleration { get; set; } = 900.0f;
    [Export] public float Friction { get; set; } = 1100.0f;
    [Export] public float AirAcceleration { get; set; } = 650.0f;

    [ExportGroup("Jump & Gravity")]
    [Export] public float JumpVelocity { get; set; } = -340.0f;
    [Export] public float JumpCutMultiplier { get; set; } = 0.5f;
    [Export] public float Gravity { get; set; } = 980.0f;
    [Export] public float FallGravityMultiplier { get; set; } = 1.35f;
    [Export] public float MaxFallSpeed { get; set; } = 520.0f;
    [Export] public float CoyoteTime { get; set; } = 0.1f;
    [Export] public float JumpBufferTime { get; set; } = 0.1f;

    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private float _animTimer;
    private int _facingDirection = 1;
    private Sprite2D? _visual;
    private Tween? _blinkTween;

    public override void _Ready()
    {
        _visual = GetNodeOrNull<Sprite2D>("Visual");
        AddToGroup("player");
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        Vector2 velocity = Velocity;

        UpdateTimers(dt);
        ApplyGravity(ref velocity, dt);
        HandleJump(ref velocity);
        HandleHorizontalMovement(ref velocity, dt);

        Velocity = velocity;
        MoveAndSlide();
        UpdateAnimation(dt);
    }

    private void UpdateTimers(float dt)
    {
        if (IsOnFloor())
        {
            _coyoteTimer = CoyoteTime;
        }
        else
        {
            _coyoteTimer = Mathf.Max(0.0f, _coyoteTimer - dt);
        }

        if (Input.IsActionJustPressed("jump"))
        {
            _jumpBufferTimer = JumpBufferTime;
        }
        else
        {
            _jumpBufferTimer = Mathf.Max(0.0f, _jumpBufferTimer - dt);
        }
    }

    private void ApplyGravity(ref Vector2 velocity, float dt)
    {
        if (IsOnFloor())
        {
            return;
        }

        float currentGravity = velocity.Y > 0.0f
            ? Gravity * FallGravityMultiplier
            : Gravity;

        velocity.Y = Mathf.Min(velocity.Y + currentGravity * dt, MaxFallSpeed);
    }

    private void HandleJump(ref Vector2 velocity)
    {
        if (_jumpBufferTimer > 0.0f && _coyoteTimer > 0.0f)
        {
            velocity.Y = JumpVelocity;
            _coyoteTimer = 0.0f;
            _jumpBufferTimer = 0.0f;
            EmitSignal(SignalName.Jumped);
        }

        if (Input.IsActionJustReleased("jump") && velocity.Y < 0.0f)
        {
            velocity.Y *= JumpCutMultiplier;
        }
    }

    private void HandleHorizontalMovement(ref Vector2 velocity, float dt)
    {
        float direction = Input.GetAxis("move_left", "move_right");
        bool isRunning = Input.IsActionPressed("run");
        float targetSpeed = isRunning ? RunSpeed : WalkSpeed;

        if (!Mathf.IsZeroApprox(direction))
        {
            float accel = IsOnFloor() ? Acceleration : AirAcceleration;
            velocity.X = Mathf.MoveToward(velocity.X, direction * targetSpeed, accel * dt);

            int newFacing = direction > 0.0f ? 1 : -1;
            if (newFacing != _facingDirection)
            {
                _facingDirection = newFacing;
                if (_visual != null)
                {
                    _visual.FlipH = _facingDirection < 0;
                }
            }
        }
        else if (IsOnFloor())
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0.0f, Friction * dt);
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0.0f, AirAcceleration * 0.4f * dt);
        }
    }

    private void UpdateAnimation(float dt)
    {
        if (_visual == null)
        {
            return;
        }

        if (!IsOnFloor())
        {
            _visual.Frame = 3;
            return;
        }

        if (Mathf.Abs(Velocity.X) > 12.0f)
        {
            _animTimer += dt * (Mathf.Abs(Velocity.X) * 0.06f);
            _visual.Frame = ((int)_animTimer % 2) + 1;
        }
        else
        {
            _animTimer = 0.0f;
            _visual.Frame = 0;
        }
    }

    public void Bounce(float bounceVelocity = -240.0f)
    {
        Velocity = new Vector2(Velocity.X, bounceVelocity);
    }

    public void PlayHurtBlink(float duration = 1.2f)
    {
        if (_visual == null)
        {
            return;
        }

        _blinkTween?.Kill();
        _visual.Modulate = Colors.White;

        int loops = Mathf.Max(1, Mathf.RoundToInt(duration / 0.16f));
        _blinkTween = CreateTween();
        _blinkTween.SetLoops(loops);
        _blinkTween.TweenProperty(_visual, "modulate:a", 0.2f, 0.08f);
        _blinkTween.TweenProperty(_visual, "modulate:a", 1.0f, 0.08f);
        _blinkTween.Finished += () =>
        {
            if (_visual != null)
            {
                _visual.Modulate = Colors.White;
            }
        };
    }
}
