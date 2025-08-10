using Godot;
using System;

public partial class Game : Node2D
{
	private Player player;
	private int screenWidth;

	private Random rng = new();

	private PackedScene fruitScene;

	public override void _Ready()
	{
		base._Ready();
		fruitScene = GD.Load<PackedScene>("res://scenes/fruit.tscn");
		player = GetNode<Player>("Player");
		screenWidth = (int) GetViewportRect().Size.X;
	}

	public void OnFruitTimeout() {
		Vector2 fruitPosition = new Vector2(
			y: 0,
			x: rng.Next(0, screenWidth + 1)
		);

		CreateFruit(fruitPosition);
	}

	private void CreateFruit(Vector2 pos) {
		Fruit fruit = (Fruit) fruitScene.Instantiate();

		fruit.GlobalPosition = pos;

		fruit.LostFruit += player.OnLostFruit;
		fruit.CollectedFruit += player.OnCollectFruit;

		AddChild(fruit);
	}
}
