using Godot;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public partial class HighScoreManager : Node {
	public static HighScoreManager Instance { get; private set; }
	private const int maxScores = 10;
	private const string savePath = "user://scores.json";

	public List<HighScoreEntry> HighScores { get; private set; } = [];

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		LoadScores();
	}

	public void LoadScores() {
		if (!FileAccess.FileExists(savePath)) {
			return;
		}

		using FileAccess saveFile = FileAccess.Open(savePath, FileAccess.ModeFlags.Read);

		HighScores = JsonSerializer.Deserialize<List<HighScoreEntry>>(saveFile.GetAsText()) ?? [];
	}

	public void AddRecord(string name, int score) {
		HighScores.Add(new HighScoreEntry(name, score));
		SortAndTrim();
	}

	private void SortAndTrim() {
		HighScores = [.. HighScores.OrderByDescending(entry => entry.Score).Take(maxScores)];
	}

	public void SaveScores() {
		using FileAccess saveFile = FileAccess.Open(savePath, FileAccess.ModeFlags.Write);

		string jsonString = JsonSerializer.Serialize(HighScores);

		saveFile.StoreString(jsonString);
	}
}
