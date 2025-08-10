using Godot;
using System;

public partial class Fruit : Area2D {
	public int scoreWorth = 300;

	private int fallSpeed = 200;

	public override void _Process(double delta) {
		// É desejável que as frutas caiam com uma velocidade constante.
		Position += Vector2.Down * fallSpeed * (float)delta;
	}
}
