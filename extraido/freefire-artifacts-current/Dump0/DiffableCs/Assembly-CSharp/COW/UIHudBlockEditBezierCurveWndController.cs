// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBlockEditBezierCurveWndController : UIPopupWindowController // TypeDefIndex: 13865
{

	// Fields
	private UIHudBlockEditBezierCurveWndView m_View; // 0xF0
	private EONFPLCENNK m_BezierTexture; // 0xF8
	private AnimationCurve m_Curve; // 0x100
	public Action<DLCEENHCKND> onConfirmPreset; // 0x108
	public Action<string, AnimationCurve> onConfirmCurve; // 0x110
	private const float TangentLength = 80;
	private int selectedPointIndex; // 0x118
	private int selectedKeyframIndex; // 0x11C
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0x120

	// Methods

	// RVA: 0x6C6BF5C Offset: 0x6C6BF5C VA: 0x6C6BF5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x6C6C008 Offset: 0x6C6C008 VA: 0x6C6C008 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6C6D52C Offset: 0x6C6D52C VA: 0x6C6D52C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x6C6D5AC Offset: 0x6C6D5AC VA: 0x6C6D5AC
	private void OnMaskClick() { }

	// RVA: 0x6C6D640 Offset: 0x6C6D640 VA: 0x6C6D640
	public void SetCurve(string curveName, AnimationCurve curve) { }

	// RVA: 0x6C6CDEC Offset: 0x6C6CDEC VA: 0x6C6CDEC
	private void RefreshBoard() { }

	// RVA: 0x6C6D848 Offset: 0x6C6D848 VA: 0x6C6D848
	private void RefreshControlPoints() { }

	// RVA: 0x6C6DFC0 Offset: 0x6C6DFC0 VA: 0x6C6DFC0
	public void SetPos(Vector3 pos) { }

	[IteratorStateMachine]
	// RVA: 0x6C6E064 Offset: 0x6C6E064 VA: 0x6C6E064
	private IEnumerator SetPosition(Vector3 Pos) { }

	// RVA: 0x6C6E170 Offset: 0x6C6E170 VA: 0x6C6E170
	private Vector2 GetBoardSize() { }

	// RVA: 0x6C6E1EC Offset: 0x6C6E1EC VA: 0x6C6E1EC
	private void OnDragControlPoint1(GameObject go, Vector2 delta) { }

	// RVA: 0x6C6E77C Offset: 0x6C6E77C VA: 0x6C6E77C
	private void OnDragControlPoint2(GameObject go, Vector2 delta) { }

	// RVA: 0x6C6DC00 Offset: 0x6C6DC00 VA: 0x6C6DC00
	private float slope2Degree(float slope) { }

	// RVA: 0x6C6EC5C Offset: 0x6C6EC5C VA: 0x6C6EC5C
	private void OnDragTangentPoint1(GameObject go, Vector2 delta) { }

	// RVA: 0x6C6F054 Offset: 0x6C6F054 VA: 0x6C6F054
	private void OnDragTangentPoint2(GameObject go, Vector2 delta) { }

	// RVA: 0x6C6DD9C Offset: 0x6C6DD9C VA: 0x6C6DD9C
	private void CheckBoundary(int pointIndex = 0) { }

	// RVA: 0x6C6E6CC Offset: 0x6C6E6CC VA: 0x6C6E6CC
	private void OnControlPointDragStart() { }

	// RVA: 0x6C6F3CC Offset: 0x6C6F3CC VA: 0x6C6F3CC
	private void OnControlPointDragEnd(GameObject go) { }

	// RVA: 0x6C6EFD4 Offset: 0x6C6EFD4 VA: 0x6C6EFD4
	private void OnTangentPointDragStart() { }

	// RVA: 0x6C6F474 Offset: 0x6C6F474 VA: 0x6C6F474
	private void OnTangentPointDragEnd(GameObject go) { }

	// RVA: 0x6C6F4F4 Offset: 0x6C6F4F4 VA: 0x6C6F4F4
	private void OnSelectControlPoint1(GameObject go, bool state) { }

	// RVA: 0x6C6F828 Offset: 0x6C6F828 VA: 0x6C6F828
	private void OnSelectControlPoint2(GameObject go, bool state) { }

	// RVA: 0x6C6FB5C Offset: 0x6C6FB5C VA: 0x6C6FB5C
	private float degree2Slope(float degree) { }

	// RVA: 0x6C6FBE0 Offset: 0x6C6FBE0 VA: 0x6C6FBE0
	private void RecalcCurveOnSubmit() { }

	// RVA: 0x6C6DC80 Offset: 0x6C6DC80 VA: 0x6C6DC80
	private void SetAngleInputValue(float angle) { }

	// RVA: 0x6C6CFB8 Offset: 0x6C6CFB8 VA: 0x6C6CFB8
	private void InternalAddPreset(DLCEENHCKND preset) { }

	// RVA: 0x6C70178 Offset: 0x6C70178 VA: 0x6C70178
	private void OnClickPreset(DLCEENHCKND preset) { }

	// RVA: 0x6C6D4B4 Offset: 0x6C6D4B4 VA: 0x6C6D4B4
	private void RefreshGrid() { }

	// RVA: 0x6C701F8 Offset: 0x6C701F8 VA: 0x6C701F8
	public void .ctor() { }

	// RVA: 0x6C70208 Offset: 0x6C70208 VA: 0x6C70208
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6C70210 Offset: 0x6C70210 VA: 0x6C70210
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13862
{

	// Fields
	public static readonly UIHudBlockEditBezierCurveWndController.<>c <>9; // 0x0
	public static Converter<double, float> <>9__35_1; // 0x8

	// Methods

	// RVA: 0x6C70218 Offset: 0x6C70218 VA: 0x6C70218
	private static void .cctor() { }

	// RVA: 0x6C7027C Offset: 0x6C7027C VA: 0x6C7027C
	public void .ctor() { }

	// RVA: 0x6C70284 Offset: 0x6C70284 VA: 0x6C70284
	internal float <InternalAddPreset>b__35_1(double num) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 13863
{

	// Fields
	public UIHudBlockEditBezierCurveWndController <>4__this; // 0x10
	public DLCEENHCKND preset; // 0x18

	// Methods

	// RVA: 0x6C70170 Offset: 0x6C70170 VA: 0x6C70170
	public void .ctor() { }

	// RVA: 0x6C7028C Offset: 0x6C7028C VA: 0x6C7028C
	internal void <InternalAddPreset>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13864
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBlockEditBezierCurveWndController <>4__this; // 0x20
	public Vector3 Pos; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6C6E144 Offset: 0x6C6E144 VA: 0x6C6E144
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6C70310 Offset: 0x6C70310 VA: 0x6C70310 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6C70314 Offset: 0x6C70314 VA: 0x6C70314 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6C70500 Offset: 0x6C70500 VA: 0x6C70500 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6C70508 Offset: 0x6C70508 VA: 0x6C70508 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6C70548 Offset: 0x6C70548 VA: 0x6C70548 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
