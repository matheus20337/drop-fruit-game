using Godot;
using System;

public partial class SaveScoreScreen : MarginContainer
{
	public int Score { get; set; }

	private string name;

	LineEdit nameTxtBox;

	public override void _Ready()
	{
		base._Ready();
		nameTxtBox = GetNode<LineEdit>("VBoxContainer/Nome");
	}

	public void OnSave() {
		name = nameTxtBox.Text;
		if (name == "") {
			GD.Print("Empty name!");
			return;
		}

		HighScoreManager.Instance.AddRecord(name, Score);
		HighScoreManager.Instance.SaveScores();

		GetTree().ChangeSceneToFile("res://scenes/main_menu.tscn");
	}

	public void OnNotSave() {
		GetTree().ChangeSceneToFile("res://scenes/main_menu.tscn");
	}
}
