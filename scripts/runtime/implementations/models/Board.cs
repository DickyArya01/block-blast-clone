using System;
using System.Collections.Generic;
using Godot;

namespace DickyArya.BlockBlast.Runtime.Implementations.Models;

public class Board
{
	private Vector2[] _pointPositions = Array.Empty<Vector2>();

	private int[] _cells = Array.Empty<int>();

	int _horSize, _vertSize, _totalSize;
	private float _cellSize;
	Vector2 _offset;

	private readonly List<int> _fullRows = new List<int>();
	private readonly List<int> _fullCols = new List<int>();

	public void GenerateBoard(Vector2I boardSize, float cellSize, Vector2 offset, Action<Vector2, bool> OnGenerated = null)
	{
		_horSize = boardSize.X;
		_vertSize = boardSize.Y;
		_totalSize = _horSize * _vertSize;
		_cellSize = cellSize;
		_offset = offset;

		if (_cells.Length != _totalSize)
		{
			_cells = new int[_totalSize];
		}

		if (_pointPositions.Length != _totalSize)
		{
			_pointPositions = new Vector2[_totalSize];
		}

		for (int y = 0; y < _vertSize; y++)
		{
			float py = y * _cellSize + _offset.Y;
			int rowOffset = y * _horSize;

			for (int x = 0; x < boardSize.X; x++)
			{

				float px = x * _cellSize + _offset.X;

				Vector2 pointPos = new Vector2(px, py);

				_pointPositions[rowOffset + x] = pointPos;

				bool isFilled = _cells[rowOffset + x] != 0;

				OnGenerated?.Invoke(pointPos, isFilled);
			}
		}
	}

	public int ToCellIndex(int x, int y) => y * _horSize + x;

	public bool IsInsideBounds(int x, int y) => x >= 0 && x < _horSize && y >= 0 && y < _vertSize;

	public bool IsInsideBounds(Vector2I coord) => IsInsideBounds(coord.X, coord.Y);

	public Vector2 GridToWorld(int x, int y) => new Vector2(
		x * _horSize + _offset.X, y * _vertSize + _offset.Y);

	public Vector2 GridToWorld(Vector2I coord) => GridToWorld(coord.X, coord.Y);

	public bool TryWorldToGrid(Vector2 worldPos, out Vector2I coord)
	{
		int gx = Mathf.FloorToInt((worldPos.X - _offset.X) / _cellSize);
		int gy = Mathf.FloorToInt((worldPos.Y - _offset.Y) / _cellSize);

		coord = new Vector2I(gx, gy);

		return IsInsideBounds(coord);
	}

	public bool IsOccupied(int x, int y)
	{
		if (!IsInsideBounds(x, y))
			return true;

		return false;
	}

	public bool TrySetOccupy(int x, int y, int valueId = 1)
	{
		if (!IsInsideBounds(x, y) || valueId == 0)
			return false;

		int idx = ToCellIndex(x, y);

		if (_cells[idx] != 0)
			return false;

		_cells[idx] = valueId;
		return true;
	}

	public bool TrySetOccupy(Vector2I[] toFillCell, int valueId = 1)
	{
		foreach (var item in toFillCell)
		{
			if (!TrySetOccupy(item.X, item.Y, valueId))
				return false;
		}

		return true;
	}

	public int ClearCompletedLines(List<Vector2I> clearedColored = null)
	{
		clearedColored?.Clear();
		_fullRows.Clear();
		_fullCols.Clear();

		//check row
		for (int y = 0; y < _vertSize; y++)
		{
			bool isRowFull = true;

			for (int x = 0; x < _horSize; x++)
			{
				if (_cells[y * _horSize + x] == 0)
				{
					isRowFull = false;
					break;
				}
			}

			if (isRowFull)
				_fullRows.Add(y);
		}

		//check col
		for (int x = 0; x < _horSize; x++)
		{
			bool isColFull = true;

			for (int y = 0; y < _vertSize; y++)
			{
				if (_cells[y * _horSize + x] == 0)
				{
					isColFull = false;
					break;
				}
			}

			if (isColFull)
				_fullCols.Add(x);

		}

		int linesCleared = _fullCols.Count + _fullRows.Count;

		if (linesCleared == 0)
			return 0;

		//clear all cell on full row
		foreach (int y in _fullRows)
		{
			for (int x = 0; x < _horSize; x++)
			{
				int idx = y * _horSize + x;
				if (_cells[idx] != 0)
				{
					_cells[idx] = 0;
					clearedColored?.Add(new Vector2I(x, y));
				}
			}
		}

		//clear all cell on full col
		foreach (int x in _fullCols)
		{
			for (int y = 0; y < _vertSize; y++)
			{
				int idx = y * _horSize + x;
				if (_cells[idx] != 0)
				{
					_cells[idx] = 0;
					clearedColored?.Add(new Vector2I(x, y));
				}
			}
		}

		return linesCleared;
	}

}
