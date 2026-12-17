using Godot;
using System;

namespace DickyArya.BlockBlast.Resources;

[GlobalClass]
public partial class BlockShape : Resource
{
	[Export]
	public Godot.Collections.Array<Vector2I> Cells	 { get; set; } = new();

	public BlockShape() {}

}
