using Godot;
using System;

public partial class Movements : CharacterBody3D
{
	[Export] private StaticBody3D sphere;
	[Export] private CollisionShape3D col;
	[Export] private Node3D camDisk;
	
	public int Speed { get; set; } = 20;
	public int JumpSpeed { get; set; } = 7;
	public int FallAcceleration { get; set; } = 18;

	private float jumpVelo;
	private Vector3 _targetVelocity = Vector3.Zero;

	private float rotationX;
	private float rotationY;
	
	private float HorizontalSensitivity = 0.005f;
	private float VerticalSensitivity = 0.005f;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.SetMouseMode(Input.MouseModeEnum.Captured);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	public override void _PhysicsProcess(double delta)
	{
		var direction = Vector3.Zero;
		_targetVelocity = Vector3.Zero;
		
		var planetDir = (sphere.GlobalPosition - GlobalPosition).Normalized();
		
		//
		// ORIENTATION
		//
		
		var currentUp = GlobalBasis.Y.Normalized();
		var targetUp = -planetDir;
		
		var cross = GlobalBasis.Y.Cross(planetDir);
		if (cross.LengthSquared() > 0.000001f)
		{
			cross = cross.Normalized();
			
			var angle = currentUp.SignedAngleTo(targetUp, cross);
			// var maxAngle = 0.01f * 180 * (float)delta / float.Pi;
			// angle = Mathf.Clamp(
			// 	angle,
			// 	-maxAngle,
			// 	maxAngle
			// );
			
			SetGlobalBasis(GlobalBasis.Rotated(cross, angle));
		}
		
		SetUpDirection(GlobalBasis.Y);
		
		//
		// MOVEMENTS
		//

		if (Input.IsActionPressed("move_right"))
			direction += GlobalBasis.X;
		
		if (Input.IsActionPressed("move_left"))
			direction -= GlobalBasis.X;
		
		if (Input.IsActionPressed("move_back")) 
			direction += GlobalBasis.Z;
		
		if (Input.IsActionPressed("move_forward"))
			direction -= GlobalBasis.Z;
		
		if (direction != Vector3.Zero)
			direction = direction.Normalized();
		
		//
		// GRAVITY
		//

		if (IsOnFloor())
		{
			if (Input.IsActionJustPressed("jump"))
			{
				GD.PrintErr("JUMP");
				jumpVelo = JumpSpeed;
			}

			else
				jumpVelo = 0;
		}

		if (!IsOnFloor())
		{
			jumpVelo = Math.Clamp(jumpVelo - FallAcceleration * (float)delta, -FallAcceleration, 20);
		}
		
		_targetVelocity += GlobalBasis.Y * jumpVelo;
		_targetVelocity += direction * Speed;
		
		Velocity = _targetVelocity;
		MoveAndSlide();
	}

	public override void _UnhandledInput(InputEvent rawEvent)
	{
		if (rawEvent is InputEventMouseMotion mouseMotion)
		{
			rotationY -= mouseMotion.Relative.X * HorizontalSensitivity;
			rotationX -= mouseMotion.Relative.Y * VerticalSensitivity;
			rotationX = Math.Clamp(rotationX, -float.Pi/2, float.Pi/2);
			
			SetRotation(new Vector3(0, rotationY, 0));
			// camDisk.SetRotation(new Vector3(0, rotationY, 0)); // Left / Right (rotate the whole player)
			camDisk.SetRotation(new Vector3(rotationX, 0, 0)); // Up / Down (Rotate camera disk)
		}
	}
}
