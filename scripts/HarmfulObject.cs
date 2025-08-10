using Godot;
using System;

public partial class HarmfulObject : Area2D
{
	private int fallSpeed = 200;

	public override void _Process(double delta) {
		// É desejável que as frutas caiam com uma velocidade constante.
		Position += Vector2.Down * fallSpeed * (float)delta;
	}

	[Signal]
	public delegate void CollisionEventHandler();

	public void OnVisibleOnScreenNotifier2dScreenExited() {
		QueueFree();
	}

	public void OnAreaEntered(Area2D area) {
		EmitSignal(SignalName.Collision);
		QueueFree();
	}
}
