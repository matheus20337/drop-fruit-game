using Godot;
using System;

public partial class Fruit : Area2D {
	public int scoreWorth = 300;

	private int fallSpeed = 200;

	public override void _Process(double delta) {
		// É desejável que as frutas caiam com uma velocidade constante.
		Position += Vector2.Down * fallSpeed * (float)delta;
	}

	// Este sinal é acionado sempre que a fruta sair da tela.
	[Signal]
	public delegate void LostFruitEventHandler(int points);

	[Signal]
	public delegate void CollectedFruitEventHandler(int points);

	public void OnVisibleOnScreenNotifier2dScreenExited() {
		// Emite o sinal de que a fruta foi perdida
		EmitSignal(SignalName.LostFruit, scoreWorth);
		// Remove a fruta
		QueueFree();
	}

	public void OnAreaEntered(Area2D area) {
		EmitSignal(SignalName.CollectedFruit, scoreWorth);
		QueueFree();
	}
}
