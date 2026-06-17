using Godot;
using System;

public partial class Cat : Control
{
	[Export]
	public TextureRect CatBodyTextureRect { get; set; }

	[Export]
	public TextureRect CatArmTextureRect { get; set; }

	[Export]
	public Texture2D BodyTextureNormal { get; set; }
	[Export]
	public Texture2D BodyTexturePressed { get; set; }
	[Export]
	public Texture2D ArmTextureNormal { get; set; }
	[Export]
	public Texture2D ArmTexturePressed { get; set; }

	private int status = 0; // 状态

	public override void _Input(InputEvent @event)
	{
		base._Input(@event);

		InputEventMouse mouseEvent = @event as InputEventMouse;
		if (mouseEvent != null)
		{
			if (mouseEvent.IsPressed())
			{
				SetCatPressed(true);
			}
			else if (mouseEvent.IsReleased())
			{
				SetCatPressed(false);
			}
		}
	}

	public void SetCatPressed(bool pressed)
	{
		if (pressed)
		{
			switch (status)
			{
				case 0:
					CatBodyTextureRect.Texture = BodyTexturePressed;
					CatArmTextureRect.Texture = ArmTextureNormal;
					break;
				case 1:
					CatBodyTextureRect.Texture = BodyTextureNormal;
					CatArmTextureRect.Texture = ArmTexturePressed;
					break;
			}
			status = status == 0 ? 1 : 0;
		}
		else
		{
			CatBodyTextureRect.Texture = BodyTextureNormal;
			CatArmTextureRect.Texture = ArmTextureNormal;
		}
	}
}
