using Godot;
using System.Numerics;
using System;

public partial class Equipped : Node2D
{
	// For singletons
	//public static Equipped Inst { get; private set; }
	public static string EquippedWeapon { get; set; } = "Hand";
	

	//AnimatedSprite2D child = GetNode<AnimatedSprite2D>($"{EquippedWeapon}");
	int maxDist = 50;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		//child = GetNode<AnimatedSprite2D>("../Equipped/Hand");
		GD.Print($"Equipped weapon is: {EquippedWeapon}");
		//GD.Print(child);
		var mousePos = GetLocalMousePosition();
		var dir = Godot.Vector2.Zero.DirectionTo(mousePos);
		var dist = mousePos.Length();
		GetNode<AnimatedSprite2D>($"./{EquippedWeapon}").Position = dir * Math.Min(dist, maxDist);
	}
}
// Mouse following copied from tutorial: https://www.youtube.com/watch?v=DkLJythX7IU
