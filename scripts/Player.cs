using Godot;
using Microsoft.VisualBasic;
using System;

public partial class Player : Node2D
{
	public static Player Instance { get; private set; }
	public int shield = 500;
	public int armour = 10;
	public int health = 3;
	public string equippedWeapon { get; set; } = "Hand";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
