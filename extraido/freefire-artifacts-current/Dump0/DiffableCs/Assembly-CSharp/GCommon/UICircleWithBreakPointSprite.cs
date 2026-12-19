// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("CircleWithBreakPointSprite")]
[ExecuteInEditMode]
public class UICircleWithBreakPointSprite : UISprite // TypeDefIndex: 39346
{

	// Fields
	protected float m_MaxAngle; // 0x218
	public uint m_BreakPointNum; // 0x21C
	protected float m_OneBreakPointAngle; // 0x220
	protected float m_FillPercent; // 0x224
	protected BetterList<float> m_SubLevelStartAngles; // 0x228
	protected float m_OnePartAngle; // 0x230
	protected float m_Radius; // 0x234
	protected float m_RadiusUV; // 0x238
	protected Vector2 m_CenterPos; // 0x23C
	protected Vector2 m_CenterUVs; // 0x244
	protected BetterList<BetterList<UICircleWithBreakPointSprite.ClipRect>> m_SubLevelSectorRect; // 0x250
	protected BetterList<BetterList<UICircleWithBreakPointSprite.ClipRect>> m_FilledSubLevelSectorRect; // 0x258
	protected Vector4 m_DrawingUVs; // 0x260
	private uint m_SplitNumForOneSector; // 0x270

	// Methods

	// RVA: 0x72DBF94 Offset: 0x72DBF94 VA: 0x72DBF94
	public void SetViewData(float maxAngle, uint breakPointNum, float onePointAngle, float fillPercent) { }

	// RVA: 0x72DC324 Offset: 0x72DC324 VA: 0x72DC324
	private void CreatSubLevelSector() { }

	// RVA: 0x72DC9D8 Offset: 0x72DC9D8 VA: 0x72DC9D8
	private void SetFillAmount() { }

	// RVA: 0x72DC614 Offset: 0x72DC614 VA: 0x72DC614
	private BetterList<UICircleWithBreakPointSprite.ClipRect> GetSplitSectorRect(float startAngle, float endAngle, uint SplitNum) { }

	// RVA: 0x72DC23C Offset: 0x72DC23C VA: 0x72DC23C
	private BetterList<float> GenerateSublevelStartAngleList() { }

	// RVA: 0x72DCC0C Offset: 0x72DCC0C VA: 0x72DCC0C Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x72DD48C Offset: 0x72DD48C VA: 0x72DD48C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClipRect // TypeDefIndex: 39345
{

	// Fields
	public Vector2[] TempPos; // 0x10
	public Vector2[] TempUVs; // 0x18

	// Methods

	// RVA: 0x72DCB80 Offset: 0x72DCB80 VA: 0x72DCB80
	public void .ctor() { }
}
