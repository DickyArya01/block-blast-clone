using DickyArya.BlockBlast.Resources;
using Godot;

[GlobalClass]
public partial class BlockShapeKind : Resource
{
	[Export]
	public string Name { get; set; }
	[Export]
	public BlockShape Shape { get; set; }
}
