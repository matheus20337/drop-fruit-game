using Godot;
using System;

public partial class Hud : Control
{
	Label label;

	public override void _Ready()
	{
		base._Ready();

		label = GetNode<Label>("Label");
	}

	public void OnScoreUpdate(int score) {
		label.Text = $"Pontuação: {score}";
	}
}
