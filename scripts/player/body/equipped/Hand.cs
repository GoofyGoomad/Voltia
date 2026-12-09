using Godot;
using System.Numerics;
using System;

public partial class Hand : AnimatedSprite2D
{
	[Export]
	private Player _player;

	[Export]
	private Equipped _equipped;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_equipped.ChangeWeaponWithArgument += _ChangeWeapon;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_equipped.GlobalRotation > 1.66 || _equipped.GlobalRotation < -1.7)
		{
			this.FlipV = true;
		} else
		{
			this.FlipV = false;
		}
	}

	private void _ChangeWeapon(string weapon)
	{
		if (weapon == this.Name)
		{
			Show();
			this.Position = _player.Position + new Godot.Vector2(79, 36);
			GetParent().GetNode<Label>("CurrentlyEquipped").Text = "Hand";
			if (_equipped.GlobalRotationDegrees > 90 || _equipped.GlobalRotationDegrees < 270)
			{
				this.FlipV = true;
			} else
			{
				this.FlipV = false;
			}
		} else
		{
			Hide();
		}
	}
}
