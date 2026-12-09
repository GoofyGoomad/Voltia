
using Godot;
using System.Numerics;
using System;
using System.Reflection.Metadata;

public partial class Equipped : Node2D
{
	public string equippedWeapon = "Hand";
	//AnimatedSprite2D child = GetNode<AnimatedSprite2D>($"{EquippedWeapon}");
	int maxDist = 1000;

	[Signal]
	public delegate void ChangeWeaponWithArgumentEventHandler(string equipWeapon);

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetNode<AnimatedSprite2D>("LR917").Hide();
		GetNode<AnimatedSprite2D>("Hand").Hide();
		GetNode<Label>("CurrentlyEquipped").Hide();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		//child = GetNode<AnimatedSprite2D>("../Equipped/Hand");
		//GD.Print($"Equipped weapon is: {EquippedWeapon}");
		//GD.Print(child);
		//var mousePos = GetLocalMousePosition();
		//var dir = Godot.Vector2.Zero.DirectionTo(mousePos);
		//var dist = mousePos.Length();
		var weapon = GetNode<AnimatedSprite2D>($"{GetNode<Label>("CurrentlyEquipped").Text}");
		//weapon.Position = dir * Math.Min(dist, maxDist);
		this.LookAt(GetGlobalMousePosition());

		if (Input.IsActionPressed("PrimaryWeapon"))
		{
			EmitSignal(SignalName.ChangeWeaponWithArgument,"LR917");
		}
		if (Input.IsActionPressed("MeleeWeapon"))
		{
			EmitSignal(SignalName.ChangeWeaponWithArgument, "Hand");
		}
	}
}
