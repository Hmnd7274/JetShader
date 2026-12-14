using Godot;
using System;

public partial class Movements2 : RigidBody3D
{
	[Export] private StaticBody3D sphere;
	[Export] private CollisionShape3D col;
	
	[Export]
	public int Speed { get; set; } = 20;
	[Export]
	public int JumpSpeed { get; set; } = 7;
	// The downward acceleration when in the air, in meters per second squared.
	[Export]
	public int FallAcceleration { get; set; } = 18;

	private float jumpVelo;

	private Transform3D initTransform;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		initTransform = Transform;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	// public override void _PhysicsProcess(double delta)
	// {
	// 	// We create a local variable to store the input direction.
	// 	var direction = Vector3.Zero;
	//
	// 	// We check for each move input and update the direction accordingly.
	// 	if (Input.IsActionPressed("move_right"))
	// 	{
	// 		direction.X += 1.0f;
	// 		GD.PrintErr("R");
	// 	}
	// 	if (Input.IsActionPressed("move_left"))
	// 	{
	// 		direction.X -= 1.0f;
	// 		GD.PrintErr("Q");
	// 	}
	// 	if (Input.IsActionPressed("move_back"))
	// 	{
	// 		// Notice how we are working with the vector's X and Z axes.
	// 		// In 3D, the XZ plane is the ground plane.
	// 		direction.Z += 1.0f;
	// 		GD.PrintErr("S");
	// 	}
	// 	if (Input.IsActionPressed("move_forward"))
	// 	{
	// 		direction.Z -= 1.0f;
	// 		GD.PrintErr("W");
	// 	}
	// 	
	// 	if (direction != Vector3.Zero)
	// 	{
	// 		direction = direction.Normalized();
	// 		ApplyCentralImpulse(direction*Speed);
	// 	}
	//
	// 	if (Input.IsActionJustPressed("ctrl"))
	// 	{
	// 		GD.PrintErr("CTRL");
	// 		// Rotate(Basis.X, float.Pi/2);
	// 		LookAtFromPosition(GlobalPosition, sphere.GlobalPosition);
	// 	}
	// 	
	// 	if (Input.IsActionJustPressed("alt"))
	// 	{
	// 		GD.PrintErr("ALT");
	// 		SetAngularVelocity(Vector3.Zero);
	// 		SetLinearVelocity(Vector3.Zero);
	// 		SetGlobalPosition(initTransform.Origin);
	// 	}
	//
	// 	if (Input.IsActionJustPressed("jump"))
	// 	{
	// 		SetAngularVelocity(Vector3.Zero);
	// 		SetLinearVelocity(Vector3.Zero);
	// 		ApplyCentralImpulse(Transform.LookingAt(sphere.GlobalPosition).Basis.Z * 3);
	// 		GD.PrintErr("JUMP");
	// 	}
	// 	ApplyCentralForce(-Transform.LookingAt(sphere.GlobalPosition).Basis.Z*FallAcceleration);
	// 	GD.PrintErr("GRAVITY");
	// 	
	// 	// Moving the character
	// 	SetLinearVelocity(_targetVelocity);
	// }
	
	public override void _PhysicsProcess(double delta)
	{
		var direction = Vector3.Zero;
		var _targetVelocity = Vector3.Zero;
		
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
			var maxAngle = 0.01f * 180 * (float)delta / float.Pi;
			angle = Mathf.Clamp(
				angle,
				-maxAngle,
				maxAngle
			);
			
			SetGlobalBasis(GlobalBasis.Rotated(cross, angle));
		}
		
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

		if (GetCollidingBodies().Count > 0)
		{
			if (Input.IsActionJustPressed("jump"))
			{
				GD.PrintErr("JUMP");
				jumpVelo = JumpSpeed;
			}

			else
				jumpVelo = 0;
		}

		if (GetCollidingBodies().Count == 0)
		{
			jumpVelo = Math.Clamp(jumpVelo - FallAcceleration * (float)delta, -FallAcceleration, 20);
		}
		
		_targetVelocity += GlobalBasis.Y * jumpVelo;
		ApplyCentralForce(direction * Speed * 20);
		
		SetLinearVelocity(_targetVelocity);
	}
}
