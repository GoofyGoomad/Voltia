using System;
using Godot;
using System.Numerics;

public partial class Chomper : CharacterBody2D
{
	int health = 100;
	int damage = 100;
	int speed = 1001;
	int[] inRange = [];
	string facing = "left";
	public override void _Ready()
	{
	}
	public override void _Process(double delta)
	{
		CharacterBody2D player = GetParent().GetNode<CharacterBody2D>("Player/Body");
		if (player.GlobalPosition.X >= GlobalPosition.X)
		{
			if (facing != "right")
			{
				ApplyScale(new Godot.Vector2(-1, 1));
				facing = "right";
			}
		} else {
			if (facing != "left")
			{
				ApplyScale(new Godot.Vector2(1, 1));
				facing = "left";
			}
		}
	}
	public void TakeDamage(int damage)
	{
		health -= damage;
		if (health <= 0)
		{
			GD.Print($"Chomper died at {health} health.");
			QueueFree();
		}
	}
	public void BasicDeath()
	{
	}
	public override void _PhysicsProcess(double delta)
	{
		CharacterBody2D player = GetParent().GetNode<CharacterBody2D>("Player/Body");
		var direction = GlobalPosition.DirectionTo(player.GlobalPosition);
		Velocity = direction * speed;
		MoveAndSlide();
	}
	public void OnAttackAreaEntered(Player body)
	{
		if (body is Player player)
		{
			player.Hurt(damage);
		}
	}
}
