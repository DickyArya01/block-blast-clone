using Godot;

namespace DickyArya.BlockBlast.Runtime.Implementations.Controllers;

public partial class ShapeProviderController : Node
{
	#region Serialized vars
	[Export(PropertyHint.Range, "0,1,0.01")]
	private float _offsetHor = .5f; 

	[Export(PropertyHint.Range, "0,1,0.01")]
	private float _offsetVer = .85f; 

	[Export]
	public BlockShapeData _shapes  { get; private set; }

	#endregion


 	#region Private vars 
	private Vector2 _offset;
	private Node2D _drawGizmo;

	private const int PROVIDED_SHAPES_COUNT = 3;
	#endregion

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		InitShapeProviderViewportPos();

		InitGizmo();

		InitBlockBlast();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (IsInstanceValid(_drawGizmo))
		{
			_drawGizmo.QueueRedraw();
		}
	}

	public override void _ExitTree()
	{
		if (IsInstanceValid(_drawGizmo))
		{
			_drawGizmo.Draw -= OnGizmoDraw;
			_drawGizmo.QueueFree();
			_drawGizmo = null;

		}
	}

	private void OnGizmoDraw()
	{
		if (!IsInstanceValid(_drawGizmo))
			return;

		_drawGizmo.DrawCircle(_offset, 10f, Colors.Red, filled: true);
	}

	private void InitGizmo()
	{
		_drawGizmo = new Node2D() { Name = "ShapeProvider" };
		AddChild(_drawGizmo);

		_drawGizmo.Draw += OnGizmoDraw;
	}

	private void InitShapeProviderViewportPos()
	{
		var vp = GetViewport().GetVisibleRect().Size;
		var width = vp.X;
		var height = vp.Y;

		_offset = new Vector2(
			width * _offsetHor,
			height * _offsetVer
		);
	}

	private void InitBlockBlast()
	{
		if (_shapes == null || _shapes.Kinds.Count < 3)
			throw new System.Exception("Shapes is empty or insufficient shapes kind");
		
		
		
	}

}
