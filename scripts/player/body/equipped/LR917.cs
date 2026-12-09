using Godot;
using System.Threading.Tasks;
using System;
using System.Numerics;

public partial class LR917 : AnimatedSprite2D
{
	bool active = false;
	[Export]
	private Player _player;

	[Export]
	private Equipped _equipped;
	[Export]
	private CurrentlyEquipped _currentlyEquipped;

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
		}
		else
		{
			this.FlipV = false;
		}
		
		if (Input.IsActionPressed("Attack"))
		{
			if (this.Name == GetNode<Label>("../Equipped/CurrentlyEquipped").Text & active == true)
			{
				var stlaserScene = GD.Load<PackedScene>("res://scenes/projectiles/ST-laser.tscn");
				StLaser stlaser = (StLaser)stlaserScene.Instantiate();
				//this.AddChild(stlaser);
				//GetNode<Node2D>("laser").TopLevel = true;
				stlaser.GlobalPosition = GetNode<Marker2D>("Barrel").GlobalPosition + new Godot.Vector2(0, -10);
				stlaser.GlobalRotation = GetNode<Marker2D>("Barrel").GlobalRotation;
				GetNode<Marker2D>("Barrel").AddChild(stlaser);
				active = false;
				WeaponCooldown(stlaser);
			}
		}
	}
	public async Task WeaponCooldown(Node2D projectile)
	{
		await ToSignal(GetTree().CreateTimer(0.25f), SceneTreeTimer.SignalName.Timeout);
		active = true;
		projectile.QueueFree();
	}

	private void _ChangeWeapon(string weapon)
	{
		if (weapon == this.Name)
		{
			Show();
			this.Position = _player.Position + new Godot.Vector2(116, 4);
			GetNode<Label>("CurrentlyEquipped").Text = this.Name;
			active = true;
		} else
		{
			Hide();
			active = false;
		}
	}
}
