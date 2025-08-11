using Godot;
using System;

public partial class Game : Node2D
{
	private Player player;
	private int screenWidth;

	private bool itsSoOver = false;

	private int finalScore = 0;

	private Random rng = new();

	private PackedScene fruitScene;
	private PackedScene harmfulObjectScene;

	public override void _Ready()
	{
		base._Ready();
		fruitScene = GD.Load<PackedScene>("res://scenes/fruit.tscn");
		harmfulObjectScene = GD.Load<PackedScene>("res://scenes/HarmfulObject.tscn");
		player = GetNode<Player>("Player");
		screenWidth = (int) GetViewportRect().Size.X;
	}

	public override void _Input(InputEvent @event)
	{
		base._Input(@event);
		if (itsSoOver && @event.IsPressed() && !@event.IsEcho()) {
			moveOn();
		}
	}

	private Vector2 GenRandomPos() {
		return new Vector2(
			y: 0,
			x: rng.Next(0, screenWidth + 1)
		);
	}

	public void OnFruitTimeout() {
		Vector2 fruitPosition = GenRandomPos();

		CreateFruit(fruitPosition);
	}

	public void OnHarmfulObjectTimeout() {
		Vector2 harmfulObjectPosition = GenRandomPos();

		CreateHarmfulOjbect(harmfulObjectPosition);
	}

	private void CreateFruit(Vector2 pos) {
		Fruit fruit = (Fruit) fruitScene.Instantiate();

		fruit.GlobalPosition = pos;

		if (!itsSoOver) {
			fruit.LostFruit += player.OnLostFruit;
			fruit.CollectedFruit += player.OnCollectFruit;
		}

		AddChild(fruit);
	}

	private void CreateHarmfulOjbect(Vector2 pos) {
		HarmfulObject harmfulObject = (HarmfulObject) harmfulObjectScene.Instantiate();

		harmfulObject.GlobalPosition = pos;

		if (!itsSoOver) {
			harmfulObject.Collision += player.OnHarmfulCollision;
		}

		AddChild(harmfulObject);
	}

	private void OnGameOver(int finalScore) {
		this.finalScore = finalScore;
		itsSoOver = true;
	}

	private void moveOn() {
		SaveScoreScreen scoreScreen = (SaveScoreScreen) GD.Load<PackedScene>("res://scenes/SaveScoreScreen.tscn").Instantiate();

		scoreScreen.Score = finalScore;

		SceneTree tree = GetTree();

		Node curScene = tree.CurrentScene;
		tree.Root.AddChild(scoreScreen);
		tree.Root.RemoveChild(curScene);
		tree.CurrentScene = scoreScreen;
		curScene.QueueFree();
	}
}
