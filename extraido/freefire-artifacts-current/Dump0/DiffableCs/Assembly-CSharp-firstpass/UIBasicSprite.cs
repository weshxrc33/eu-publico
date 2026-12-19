// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public abstract class UIBasicSprite : UIWidget // TypeDefIndex: 41642
{

	// Fields
	protected Rect mInnerUV; // 0x168
	protected Rect mOuterUV; // 0x178
	[SerializeField]
	[HideInInspector]
	protected Color mGradientTop; // 0x188
	[SerializeField]
	[HideInInspector]
	protected Color mGradientBottom; // 0x198
	[HideInInspector]
	[SerializeField]
	protected Vector2 mCenterPos; // 0x1A8
	[SerializeField]
	[HideInInspector]
	protected UIBasicSprite.Type mType; // 0x1B0
	[SerializeField]
	[HideInInspector]
	protected UIBasicSprite.FillDirection mFillDirection; // 0x1B4
	[SerializeField]
	[HideInInspector]
	[Range(0, 1)]
	protected float mFillAmount; // 0x1B8
	[HideInInspector]
	[Range(2, 20)]
	[SerializeField]
	protected int mPieceCount; // 0x1BC
	[SerializeField]
	[HideInInspector]
	protected UIBasicSprite.Flip mFlip; // 0x1C0
	[HideInInspector]
	[SerializeField]
	protected UIBasicSprite.ApplyGradient mApplyGradient; // 0x1C4
	public UIBasicSprite.AdvancedType centerType; // 0x1C8
	public UIBasicSprite.AdvancedType leftType; // 0x1CC
	public UIBasicSprite.AdvancedType rightType; // 0x1D0
	public UIBasicSprite.AdvancedType bottomType; // 0x1D4
	public UIBasicSprite.AdvancedType topType; // 0x1D8
	[HideInInspector]
	[SerializeField]
	protected bool mInvert; // 0x1DC
	public static bool fixNGUINaNInFillAmount; // 0x0
	protected static Vector2[] mTempPos; // 0x8
	protected static Vector2[] mTempUVs; // 0x10

	// Properties
	public virtual UIBasicSprite.Type type { get; set; }
	public UIBasicSprite.Flip flip { get; set; }
	public UIBasicSprite.FillDirection fillDirection { get; set; }
	public float fillAmount { get; set; }
	public override int minWidth { get; }
	public override int minHeight { get; }
	public bool invert { get; set; }
	public bool hasBorder { get; }
	public virtual bool premultipliedAlpha { get; }
	public virtual float pixelSize { get; }
	protected Vector4 drawingUVs { get; }
	protected Color drawingColor { get; }

	// Methods

	// RVA: 0x14C604C Offset: 0x14C604C VA: 0x14C604C Slot: 52
	public virtual UIBasicSprite.Type get_type() { }

	// RVA: 0x14C6054 Offset: 0x14C6054 VA: 0x14C6054 Slot: 53
	public virtual void set_type(UIBasicSprite.Type value) { }

	// RVA: 0x14C60A0 Offset: 0x14C60A0 VA: 0x14C60A0
	public UIBasicSprite.Flip get_flip() { }

	// RVA: 0x14C60A8 Offset: 0x14C60A8 VA: 0x14C60A8
	public void set_flip(UIBasicSprite.Flip value) { }

	// RVA: 0x14C60F4 Offset: 0x14C60F4 VA: 0x14C60F4
	public UIBasicSprite.FillDirection get_fillDirection() { }

	// RVA: 0x14C60FC Offset: 0x14C60FC VA: 0x14C60FC
	public void set_fillDirection(UIBasicSprite.FillDirection value) { }

	// RVA: 0x14C6118 Offset: 0x14C6118 VA: 0x14C6118
	public float get_fillAmount() { }

	// RVA: 0x14C6120 Offset: 0x14C6120 VA: 0x14C6120
	public void set_fillAmount(float value) { }

	// RVA: 0x14C63C8 Offset: 0x14C63C8 VA: 0x14C63C8 Slot: 47
	public override int get_minWidth() { }

	// RVA: 0x14C65B4 Offset: 0x14C65B4 VA: 0x14C65B4 Slot: 48
	public override int get_minHeight() { }

	// RVA: 0x14C67A0 Offset: 0x14C67A0 VA: 0x14C67A0
	public bool get_invert() { }

	// RVA: 0x14C67A8 Offset: 0x14C67A8 VA: 0x14C67A8
	public void set_invert(bool value) { }

	// RVA: 0x14C67C4 Offset: 0x14C67C4 VA: 0x14C67C4
	public bool get_hasBorder() { }

	// RVA: 0x14C6820 Offset: 0x14C6820 VA: 0x14C6820 Slot: 54
	public virtual bool get_premultipliedAlpha() { }

	// RVA: 0x14C6828 Offset: 0x14C6828 VA: 0x14C6828 Slot: 55
	public virtual float get_pixelSize() { }

	// RVA: 0x14C6830 Offset: 0x14C6830 VA: 0x14C6830
	protected Vector4 get_drawingUVs() { }

	// RVA: 0x14C68BC Offset: 0x14C68BC VA: 0x14C68BC
	protected Color get_drawingColor() { }

	// RVA: 0x14C6984 Offset: 0x14C6984 VA: 0x14C6984
	protected void Fill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, Rect outer, Rect inner) { }

	// RVA: 0x14CB050 Offset: 0x14CB050 VA: 0x14CB050 Slot: 56
	protected virtual void SimpleFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x14C6AF8 Offset: 0x14C6AF8 VA: 0x14C6AF8
	private void SlicedFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14CB6A0 Offset: 0x14CB6A0 VA: 0x14CB6A0
	protected void AddVertexColours(BetterList<Color> cols, ref Color color, int x, int y) { }

	// RVA: 0x14C9688 Offset: 0x14C9688 VA: 0x14C9688
	private void TiledFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x14C75F8 Offset: 0x14C75F8 VA: 0x14C75F8
	private void FilledFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x14C9CBC Offset: 0x14C9CBC VA: 0x14C9CBC
	private void AdvancedFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x14CABA0 Offset: 0x14CABA0 VA: 0x14CABA0
	private void FitFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x14CB7E8 Offset: 0x14CB7E8 VA: 0x14CB7E8
	private static bool RadialCut(Vector2[] xy, Vector2[] uv, float fill, bool invert, int corner) { }

	// RVA: 0x14CBB20 Offset: 0x14CBB20 VA: 0x14CBB20
	private static void RadialCut(Vector2[] xy, float cos, float sin, bool invert, int corner) { }

	// RVA: 0x14CB91C Offset: 0x14CB91C VA: 0x14CB91C
	private static void Fill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, float v0x, float v1x, float v0y, float v1y, float u0x, float u1x, float u0y, float u1y, Color col) { }

	// RVA: 0x14CBF38 Offset: 0x14CBF38 VA: 0x14CBF38
	protected void .ctor() { }

	// RVA: 0x14CBFF8 Offset: 0x14CBFF8 VA: 0x14CBFF8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Type // TypeDefIndex: 41636
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSprite.Type Simple = 0;
	public const UIBasicSprite.Type Sliced = 1;
	public const UIBasicSprite.Type Tiled = 2;
	public const UIBasicSprite.Type Filled = 3;
	public const UIBasicSprite.Type Advanced = 4;
	public const UIBasicSprite.Type Fit = 5;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum FillDirection // TypeDefIndex: 41637
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSprite.FillDirection Horizontal = 0;
	public const UIBasicSprite.FillDirection Vertical = 1;
	public const UIBasicSprite.FillDirection Radial90 = 2;
	public const UIBasicSprite.FillDirection Radial180 = 3;
	public const UIBasicSprite.FillDirection Radial360 = 4;
	public const UIBasicSprite.FillDirection VerticalSideToCenter = 5;
	public const UIBasicSprite.FillDirection Circle = 6;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum AdvancedType // TypeDefIndex: 41638
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSprite.AdvancedType Invisible = 0;
	public const UIBasicSprite.AdvancedType Sliced = 1;
	public const UIBasicSprite.AdvancedType Tiled = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Flip // TypeDefIndex: 41639
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSprite.Flip Nothing = 0;
	public const UIBasicSprite.Flip Horizontally = 1;
	public const UIBasicSprite.Flip Vertically = 2;
	public const UIBasicSprite.Flip Both = 3;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum BlendType // TypeDefIndex: 41640
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSprite.BlendType Normal = 0;
	public const UIBasicSprite.BlendType Screen = 1;
	public const UIBasicSprite.BlendType Addtive = 2;
	public const UIBasicSprite.BlendType Multiply = 3;
	public const UIBasicSprite.BlendType Multiply2x = 4;
	public const UIBasicSprite.BlendType Darken = 5;
	public const UIBasicSprite.BlendType Lighten = 6;
	public const UIBasicSprite.BlendType LinearDodge = 7;
	public const UIBasicSprite.BlendType InnerOutLine = 8;
	public const UIBasicSprite.BlendType Tint = 9;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum ApplyGradient // TypeDefIndex: 41641
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSprite.ApplyGradient None = 0;
	public const UIBasicSprite.ApplyGradient TopBottom = 1;
	public const UIBasicSprite.ApplyGradient LeftRight = 2;
}
