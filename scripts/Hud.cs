using Godot;
using System;

public partial class Hud : Control
{
	Label scoreLabel;

	Label gameOverLabel;

	public override void _Ready()
	{
		base._Ready();
		gameOverLabel = GetNode<Label>("CenterContainer/GameOver");
		scoreLabel = GetNode<Label>("Score");
	}

	public void OnGameOver(int finalScore) {
		gameOverLabel.Visible = true;
	}

	public void OnScoreUpdate(int score) {
		scoreLabel.Text = $"Pontuação: {score}";
	}
}
