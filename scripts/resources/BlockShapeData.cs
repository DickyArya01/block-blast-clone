using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class BlockShapeData : Resource
{
	[Export]
	public Array<BlockShapeKind> Kinds { get; set; } = new();
}
