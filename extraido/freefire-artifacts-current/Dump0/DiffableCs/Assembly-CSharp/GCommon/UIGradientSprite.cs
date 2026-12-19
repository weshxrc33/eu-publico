// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[ExecuteInEditMode]
[AddComponentMenu("UIGradientSprite Sprite")]
public class UIGradientSprite : UISprite // TypeDefIndex: 39367
{

	// Fields
	public UIGradientSprite.GradientDirection GradientDir; // 0x218

	// Methods

	// RVA: 0x72E8AA8 Offset: 0x72E8AA8 VA: 0x72E8AA8 Slot: 56
	protected override void SimpleFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x72E8E18 Offset: 0x72E8E18 VA: 0x72E8E18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GradientDirection // TypeDefIndex: 39366
{

	// Fields
	public int value__; // 0x0
	public const UIGradientSprite.GradientDirection TopBottom = 0;
	public const UIGradientSprite.GradientDirection LeftRight = 1;
}
