using Godot;

public partial class Player : CharacterBody2D {
	// Velocidade do jogador
	private int movementSpeed = 400;

	// Pontuação do jogador, será usada no placar
	private int score = 0;
	// Nome do jogador, será usado no placar
	public string name;

	// Esta função é executada a cada frame. O valor [delta] é
	// o tempo, em segundos, desde o último frame.
	public override void _Process(double delta) {
		Vector2 velocity = Vector2.Zero;
		if (Input.IsActionPressed("ui_left")) {
			velocity = Vector2.Left;
		}

		if (Input.IsActionPressed("ui_right")) {
			velocity = Vector2.Right;
		}

		velocity *= movementSpeed;
		
		Position += velocity * (float) delta;
	}
}
