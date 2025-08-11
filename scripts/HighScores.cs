using Godot;
using System;
using System.Collections.Generic;
using System.Net.Sockets;

public partial class HighScores : Control {
	private VBoxContainer scoreTable;

	public override void _Ready() {
		base._Ready();
		scoreTable = GetNode<VBoxContainer>("CenterContainer/scores");

		UpdateScores();

	}

	private void ClearScores() {
		Godot.Collections.Array<Node> children = scoreTable.GetChildren();
		foreach (Node child in children) {
			child.QueueFree();
		}
	}

	private void UpdateScores() {
		ClearScores();

		List<HighScoreEntry> scores = HighScoreManager.Instance.HighScores;

		foreach (HighScoreEntry score in scores) {
			HBoxContainer container = new();
			Label labelName = new();
			Label labelScore = new();

			labelName.Text = score.Username;
			labelScore.Text = score.Score.ToString();

			container.AddChild(labelName);
			container.AddChild(labelScore);

			scoreTable.AddChild(container);
		}
	}

	public void OnLeave() {
		GetTree().ChangeSceneToFile("res://scenes/main_menu.tscn");
	}
}
