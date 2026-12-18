using Godot;
using System;

public partial class VidPlayer : RigidBody3D
{
    [Export] public float acceleration = 100f;
    [Export] public float maxSpeed = 5f;
    [Export] public ShapeCast3D GroundCast;

    public bool IsGrounded => GroundCast.IsColliding();
    [Export] public float airMovementModifier = 0.2f;
    [Export] public float jumpImpulse = 12;

    // Mouse controls
    private Vector2 _mouseDelta;
    [Export] public float mouseSensitivity = 0.5f;
    private float _cameraXRotation;
    [Export] public Camera3D camera;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        var direction = Vector3.Zero;
        var forward = -GlobalBasis.Z;
        var left = -GlobalBasis.X;

        if (Input.IsActionPressed("Forward"))
        {
            direction += forward;
        }
        if (Input.IsActionPressed("Backward"))
        {
            direction -= forward;
        }
        if (Input.IsActionPressed("Left"))
        {
            direction += left;
        }
        if (Input.IsActionPressed("Right"))
        {
            direction -= left;
        }

        direction = direction.Normalized();

        if (IsGrounded)
        {
            var projectVelocity = direction == Vector3.Zero ? LinearVelocity : LinearVelocity.Project(direction);
            var currentSpeed = LinearVelocity.Length();

            if (direction != Vector3.Zero && currentSpeed > maxSpeed && LinearVelocity.AngleTo(direction) < Math.PI / 2f)
            {
                direction -= (currentSpeed / maxSpeed) * direction.Project(LinearVelocity.Normalized());
            }
            else
            {
                direction *= airMovementModifier;
            }

            this.ApplyCentralForce(direction * acceleration * this.Mass);

            if (Input.IsActionJustPressed("Jump") && IsGrounded)
            {
                this.ApplyCentralImpulse(Vector3.Up * jumpImpulse);
            }

            this.PhysicsMaterialOverride.Friction = IsGrounded ? 1 : 0;

            
        }

        ProcessLook();
    }

    private void ProcessLook()
    {
        var deltaX = _mouseDelta.Y * mouseSensitivity;
        var deltaY = -_mouseDelta.X * mouseSensitivity;

        RotateObjectLocal(Vector3.Up, Mathf.DegToRad(deltaY));
        if (-_cameraXRotation + deltaX > -90 && _cameraXRotation < 90)
        {
            camera.RotateX(Mathf.DegToRad(-deltaX));
            _cameraXRotation += deltaX;
        }

        _mouseDelta = Vector2.Zero;
    }

    public override void _Input(InputEvent @event)
    {
        base._Input(@event);

        if (@event is InputEventMouseMotion mouseMotion)
        {
            _mouseDelta += mouseMotion.Relative;
        }
    }
}
