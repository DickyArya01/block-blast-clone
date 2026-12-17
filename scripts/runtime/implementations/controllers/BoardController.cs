using Godot;
using DickyArya.BlockBlast.Runtime.Implementations.Models;

namespace DickyArya.BlockBlast.Runtime.Implementations.Controllers;


public partial class BoardController : Node
{
	#region Serialized vars
	[Export]
	private Vector2I _boardSize = new Vector2I(8, 8);
	[Export]
	private float _cellSize = 64f;
	[Export]
	private float _lineWidth = 2f;
	[Export(PropertyHint.Range, "0,1,0.01")]
	private float _offsetHor = .5f;
	[Export(PropertyHint.Range, "0,1,0.01")]
	private float _offsetVer = .33f;
	#endregion

 	#region private vars
	private Vector2 _offset;
	private Node2D _gizmo;
	private Board _board;
	private float _widthScreen;
	private float _heightScreen;
	#endregion


	public override void _Ready()
	{
		InitGridBoardViewportPos();

		_board = new Board();

		InitGizmo();

	}

	public override void _Process(double delta)
	{
		if (IsInstanceValid(_gizmo))
		{
			AdjustBoardPositionByOffset();
			_gizmo.QueueRedraw();
		}

	}

	public override void _ExitTree()
	{
		if (IsInstanceValid(_gizmo))
		{
			_gizmo.Draw -= OnGizmoDraw;
			_gizmo.QueueFree();
			_gizmo = null;
		}
	}


	private void InitGizmo()
	{
		_gizmo = new Node2D { Name = "DebugGizmo" };
		AddChild(_gizmo);
		_gizmo.Draw += OnGizmoDraw;
	}

	private void InitGridBoardViewportPos()
	{
		var vp = GetViewport().GetVisibleRect().Size;
		_widthScreen = vp.X;
		_heightScreen = vp.Y;

		AdjustBoardPositionByOffset();

	}

	private void AdjustBoardPositionByOffset()
	{
		_offset = new Vector2(
			_widthScreen * _offsetHor - (_cellSize * _boardSize.X * _offsetHor),
			_heightScreen * _offsetVer - (_cellSize * _boardSize.Y * _offsetVer)
		);
	}

	private void OnGizmoDraw()
	{
		if (!IsInstanceValid(_gizmo))
			return;


		_board.GenerateBoard(_boardSize, _cellSize, _offset, (pointPos, isFilled) =>
		{
			_gizmo.DrawRect(new Rect2()
			{
				Position = pointPos,
				Size = Vector2.One * _cellSize,
			}, Colors.Red, isFilled, !isFilled ? _lineWidth : -1, true);

		});

	}
}
