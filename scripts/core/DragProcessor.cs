using Godot;
using System;

public partial class DragProcessor : Node
{
	private bool _isDragging = false;
	private Vector2I _draggingRelativePosition = Vector2I.Zero;

	public override void _Process(double delta)
	{
		base._Process(delta);

		if (_isDragging)
		{
			Window currentWindow = this.GetWindow();
			currentWindow.Position = DisplayServer.MouseGetPosition() - _draggingRelativePosition;
		}
	}

	public override void _Input(InputEvent @event)
	{
		base._Input(@event);

		InputEventMouseButton mouseButtonEvent = @event as InputEventMouseButton;
		if (mouseButtonEvent != null)
		{
			if (mouseButtonEvent.ButtonIndex == MouseButton.Left)
			{
				if (mouseButtonEvent.IsPressed())
				{
					_isDragging = true;
					Window currentWindow = this.GetWindow();
					_draggingRelativePosition = DisplayServer.MouseGetPosition() - currentWindow.Position;
				}
				else
				{
					_isDragging = false;
				}
			}
		}

	}

}
