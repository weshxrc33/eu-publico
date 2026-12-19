// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/NGUI Hollow Sprite")]
public class UIHollowSprite : UISprite // TypeDefIndex: 41658
{

	// Fields
	[SerializeField]
	protected UIWidget mCenterWidget; // 0x218
	[SerializeField]
	protected UIHollowSprite.HollowType mHollowType; // 0x220
	[Range(8, 256)]
	[SerializeField]
	protected int mEllipseSegments; // 0x224
	protected static object[] mHollowXIndex; // 0x0
	protected static object[] mHollowYIndex; // 0x8
	private List<UIWidget> mAdditionalCenterWidgets; // 0x228
	private List<Vector4> mMultiHollowRegions; // 0x230
	private List<float> mGridXCoords; // 0x238
	private List<float> mGridYCoords; // 0x240

	// Properties
	public UIHollowSprite.HollowType hollowType { get; set; }
	public int ellipseSegments { get; set; }

	// Methods

	// RVA: 0x14D9688 Offset: 0x14D9688 VA: 0x14D9688
	public UIHollowSprite.HollowType get_hollowType() { }

	// RVA: 0x14D9690 Offset: 0x14D9690 VA: 0x14D9690
	public void set_hollowType(UIHollowSprite.HollowType value) { }

	// RVA: 0x14D96DC Offset: 0x14D96DC VA: 0x14D96DC
	public int get_ellipseSegments() { }

	// RVA: 0x14D96E4 Offset: 0x14D96E4 VA: 0x14D96E4
	public void set_ellipseSegments(int value) { }

	// RVA: 0x14D9748 Offset: 0x14D9748 VA: 0x14D9748
	public void AddCenterWidget(UIWidget w) { }

	// RVA: 0x14D98C0 Offset: 0x14D98C0 VA: 0x14D98C0
	public void RemoveCenterWidget(UIWidget w) { }

	// RVA: 0x14D9954 Offset: 0x14D9954 VA: 0x14D9954
	public void ClearAdditionalCenters() { }

	// RVA: 0x14D99F4 Offset: 0x14D99F4 VA: 0x14D99F4 Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x14D9CBC Offset: 0x14D9CBC VA: 0x14D9CBC
	protected void Fill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, Rect outer, Rect inner) { }

	// RVA: 0x14DA964 Offset: 0x14DA964 VA: 0x14DA964
	private bool HasValidAdditionalCenterWidget() { }

	// RVA: 0x14DBE40 Offset: 0x14DBE40 VA: 0x14DBE40
	private Vector4 ComputeWidgetIntersection(UIWidget widget, Vector4 outer) { }

	// RVA: 0x14DC078 Offset: 0x14DC078 VA: 0x14DC078
	private void CollectHollowIntersections(Vector4 outer, List<Vector4> result) { }

	// RVA: 0x14DAAD4 Offset: 0x14DAAD4 VA: 0x14DAAD4
	private void FillMultiRectHollow(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, Vector4 v) { }

	// RVA: 0x14DC444 Offset: 0x14DC444 VA: 0x14DC444
	private static void RemoveAdjacentDuplicates(List<float> list) { }

	// RVA: 0x14DB634 Offset: 0x14DB634 VA: 0x14DB634
	private void FillEllipseHollow(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, Vector4 v, float iL, float iR, float iB, float iT, Vector4 u, Color c) { }

	// RVA: 0x14DC59C Offset: 0x14DC59C VA: 0x14DC59C
	private static void AddNormalizedAngle(List<float> list, float raw) { }

	// RVA: 0x14DC684 Offset: 0x14DC684 VA: 0x14DC684
	private static void RayRectIntersect(float ox, float oy, float dx, float dy, float left, float bottom, float right, float top, out float hitX, out float hitY) { }

	// RVA: 0x14DC8D8 Offset: 0x14DC8D8 VA: 0x14DC8D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum HollowType // TypeDefIndex: 41657
{

	// Fields
	public int value__; // 0x0
	public const UIHollowSprite.HollowType Rectangle = 0;
	public const UIHollowSprite.HollowType Ellipse = 1;
}
