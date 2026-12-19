// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[ExecuteInEditMode]
[AddComponentMenu("Triangle Sprite")]
public class UITriangleSprite : UISprite // TypeDefIndex: 39410
{

	// Fields
	public UITriangleSprite.Verts IngoreVert; // 0x218

	// Methods

	// RVA: 0x72FA18C Offset: 0x72FA18C VA: 0x72FA18C Slot: 56
	protected override void SimpleFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x72FA6B4 Offset: 0x72FA6B4 VA: 0x72FA6B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Verts // TypeDefIndex: 39409
{

	// Fields
	public int value__; // 0x0
	public const UITriangleSprite.Verts LeftBottom = 0;
	public const UITriangleSprite.Verts LeftTop = 1;
	public const UITriangleSprite.Verts RightTop = 2;
	public const UITriangleSprite.Verts RightBottom = 3;
}
