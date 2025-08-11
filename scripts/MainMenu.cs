using Godot;
using System;

public partial class MainMenu : Control
{
	public void OnNewGamePress() {
		GetTree().ChangeSceneToFile("res://scenes/game.tscn");
	}

	public void OnLeaderboardPress() {
		GetTree().ChangeSceneToFile("res://scenes/high_scores.tscn");
	}
}
