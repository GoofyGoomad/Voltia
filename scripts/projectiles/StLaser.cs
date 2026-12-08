using Godot;
using System.Numerics;
using System.Threading.Tasks;
using System;

public partial class StLaser : Node2D
{
	const double bulletSpeed = 5000;
	const double maxRange = 4000;
	double distancePassed = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void ProjectileTimeout()
	{
		this.QueueFree();
	}

	public override void _PhysicsProcess(double delta)
	{
		var direction = new Godot.Vector2(1, 0).Rotated(Rotation);
		Position = Position + direction * (float)delta * (float)bulletSpeed;

		distancePassed += bulletSpeed * delta;

		if (distancePassed > maxRange)
		{
			ProjectileTimeout();
		}
	}

	public void _on_body_entered(Node2D body)
	{
		GD.Print("Bruh");
	}
}
