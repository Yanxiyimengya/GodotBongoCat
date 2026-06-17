using Godot;
using System;

public partial class GameConfig : Node
{
	const string FILE_PATH = "user://config.ini";

	private static readonly GameConfig _instance = new GameConfig();
	private GameConfig() { }

	public static GameConfig Instance => _instance;

	public Vector2I WindowPosition = Vector2I.Zero;

	public override void _EnterTree()
	{
		base._EnterTree();

		ConfigFile config = new();
		if (config.Load(FILE_PATH) == Error.Ok)
		{
			WindowPosition = config.GetValue("General", "WindowPosition").AsVector2I();
			this.GetWindow().Position = WindowPosition;
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();

		WindowPosition = this.GetWindow().Position;

		ConfigFile config = new();
		config.SetValue("General", "WindowPosition", WindowPosition);
		config.Save(FILE_PATH);
	}

}
