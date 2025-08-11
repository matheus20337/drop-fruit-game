public partial class HighScoreEntry {
	public string Username { get; set; }
	public int Score { get; set; }

	public HighScoreEntry(string username, int score) {
		Username = username;
		Score = score;
	}
}
