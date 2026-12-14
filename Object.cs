using Godot;

public partial class Object : RigidBody3D
{
	[Export] private StaticBody3D sphere;
	private int FallAcceleration { get; set; } = 18;

	public override void _PhysicsProcess(double delta)
	{
		var planetDir = (sphere.GlobalPosition - GlobalPosition).Normalized();
		ApplyCentralForce(planetDir * FallAcceleration);
	}
}
