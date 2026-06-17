using Godot;
using System;

public partial class Main : Control
{
	[Export]
	public CollisionPolygon2D CollisionPolygon;

	[Export]
	public PopupMenu PopupMenu;

	public override void _Ready()
	{
		base._Ready();

		Vector2[] points = CollisionPolygon.Polygon;
		DisplayServer.WindowSetMousePassthrough(points);

		PopupMenu.IdPressed += delegate (long id)
		{
			if (id == 0)
			{
				SceneTree tree = GetTree();
				tree.Quit();
			}
		};

	}
}
