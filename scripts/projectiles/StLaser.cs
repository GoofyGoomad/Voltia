using Godot;
using System.Numerics;
using System.Threading.Tasks;
using System;

public partial class StLaser : Area2D
{
	const double bulletSpeed = 8000;
	const double maxRange = 50000;
	double distancePassed = 0;
	double damage = 80;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//Area2D _stlaser = this;
		//Connect("body_entered", damage);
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
	private void OnBodyEntered(Node2D body)
	{
		QueueFree();
		if (body.HasMethod("TakeDamage"))
		{
			body.TakeDamage(damage);
		}
	}
}
