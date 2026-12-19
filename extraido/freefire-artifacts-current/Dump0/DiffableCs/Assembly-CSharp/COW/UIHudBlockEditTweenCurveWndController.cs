// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBlockEditTweenCurveWndController : UIPopupWindowController // TypeDefIndex: 13889
{

	// Fields
	private UIHudBlockEditTweenCurveWndView m_View; // 0xF0
	private EONFPLCENNK m_BezierTexture; // 0xF8
	private HGNDBGCEFCM m_Curve; // 0x100
	public Action<GAKIGOOMCBC> onConfirmPreset; // 0x108
	public Action<HGNDBGCEFCM> onConfirmCurve; // 0x110
	private bool m_Pressed; // 0x118
	private GAKIGOOMCBC m_PressedPreset; // 0x120
	private Vector2 m_TouchPos; // 0x128
	private float m_PressedTime; // 0x130
	private bool m_PresetOpVisible; // 0x134
	private List<UIHudBlockEditTweenCurveWndController.PresetBinding> m_PresetBindings; // 0x138

	// Methods

	// RVA: 0x6D90B40 Offset: 0x6D90B40 VA: 0x6D90B40
	public static ResourceID GetResourceID() { }

	// RVA: 0x6D90BE4 Offset: 0x6D90BE4 VA: 0x6D90BE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6D91900 Offset: 0x6D91900 VA: 0x6D91900
	private void RecalcCurveOnInput() { }

	// RVA: 0x6D91C20 Offset: 0x6D91C20 VA: 0x6D91C20
	private void OnClickOperationMask() { }

	// RVA: 0x6D9144C Offset: 0x6D9144C VA: 0x6D9144C
	private void InternalAddPreset(GAKIGOOMCBC preset) { }

	// RVA: 0x6D91A84 Offset: 0x6D91A84 VA: 0x6D91A84
	private void RefreshControlPoints() { }

	// RVA: 0x6D91CA8 Offset: 0x6D91CA8 VA: 0x6D91CA8
	public void SetCurve(HGNDBGCEFCM curve) { }

	// RVA: 0x6D91EE8 Offset: 0x6D91EE8 VA: 0x6D91EE8
	private void OnMaskClick() { }

	// RVA: 0x6D920C0 Offset: 0x6D920C0 VA: 0x6D920C0
	private void OnPressPreset(GameObject go, bool pressed, GAKIGOOMCBC preset) { }

	// RVA: 0x6D9222C Offset: 0x6D9222C VA: 0x6D9222C
	private void Update() { }

	// RVA: 0x6D922D0 Offset: 0x6D922D0 VA: 0x6D922D0
	private void ShowPresetOp(GAKIGOOMCBC preset) { }

	// RVA: 0x6D91F98 Offset: 0x6D91F98 VA: 0x6D91F98
	private void HidePresetOp() { }

	// RVA: 0x6D9258C Offset: 0x6D9258C VA: 0x6D9258C
	private void OnRenamePreset(GAKIGOOMCBC preset) { }

	// RVA: 0x6D92850 Offset: 0x6D92850 VA: 0x6D92850
	private void OnDeletePreset(GAKIGOOMCBC preset) { }

	// RVA: 0x6D91888 Offset: 0x6D91888 VA: 0x6D91888
	private void RefreshGrid() { }

	// RVA: 0x6D92A84 Offset: 0x6D92A84 VA: 0x6D92A84
	private void OnClickAddPresetBtn() { }

	// RVA: 0x6D92C00 Offset: 0x6D92C00 VA: 0x6D92C00
	private void OnClickPreset(GAKIGOOMCBC preset) { }

	// RVA: 0x6D92D1C Offset: 0x6D92D1C VA: 0x6D92D1C
	private Vector2 GetBoardSize() { }

	// RVA: 0x6D92D98 Offset: 0x6D92D98 VA: 0x6D92D98
	private void OnDragControlPoint2(GameObject go, Vector2 delta) { }

	// RVA: 0x6D92FF0 Offset: 0x6D92FF0 VA: 0x6D92FF0
	private void OnDragControlPoint1(GameObject go, Vector2 delta) { }

	// RVA: 0x6D913E4 Offset: 0x6D913E4 VA: 0x6D913E4
	private void RefreshBoard() { }

	// RVA: 0x6D93248 Offset: 0x6D93248 VA: 0x6D93248 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x6D932DC Offset: 0x6D932DC VA: 0x6D932DC
	public void .ctor() { }

	// RVA: 0x6D93368 Offset: 0x6D93368 VA: 0x6D93368
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6D93370 Offset: 0x6D93370 VA: 0x6D93370
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PresetBinding // TypeDefIndex: 13884
{

	// Fields
	public GAKIGOOMCBC m_Preset; // 0x10
	public GameObject m_Go; // 0x18

	// Methods

	// RVA: 0x6D91CA0 Offset: 0x6D91CA0 VA: 0x6D91CA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 13885
{

	// Fields
	public UIHudBlockEditTweenCurveWndController <>4__this; // 0x10
	public GAKIGOOMCBC preset; // 0x18

	// Methods

	// RVA: 0x6D91C98 Offset: 0x6D91C98 VA: 0x6D91C98
	public void .ctor() { }

	// RVA: 0x6D93378 Offset: 0x6D93378 VA: 0x6D93378
	internal void <InternalAddPreset>b__0() { }

	// RVA: 0x6D93398 Offset: 0x6D93398 VA: 0x6D93398
	internal void <InternalAddPreset>b__1(GameObject go, bool state) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 13886
{

	// Fields
	public UIHudBlockEditTweenCurveWndController <>4__this; // 0x10
	public GAKIGOOMCBC preset; // 0x18

	// Methods

	// RVA: 0x6D92584 Offset: 0x6D92584 VA: 0x6D92584
	public void .ctor() { }

	// RVA: 0x6D933B8 Offset: 0x6D933B8 VA: 0x6D933B8
	internal void <ShowPresetOp>b__0() { }

	// RVA: 0x6D933D8 Offset: 0x6D933D8 VA: 0x6D933D8
	internal void <ShowPresetOp>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 13887
{

	// Fields
	public GAKIGOOMCBC preset; // 0x10
	public UIInput input; // 0x18

	// Methods

	// RVA: 0x6D92848 Offset: 0x6D92848 VA: 0x6D92848
	public void .ctor() { }

	// RVA: 0x6D933F8 Offset: 0x6D933F8 VA: 0x6D933F8
	internal bool <OnRenamePreset>b__0(UIHudBlockEditTweenCurveWndController.PresetBinding x) { }

	// RVA: 0x6D9341C Offset: 0x6D9341C VA: 0x6D9341C
	internal void <OnRenamePreset>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 13888
{

	// Fields
	public GAKIGOOMCBC preset; // 0x10

	// Methods

	// RVA: 0x6D92A7C Offset: 0x6D92A7C VA: 0x6D92A7C
	public void .ctor() { }

	// RVA: 0x6D93460 Offset: 0x6D93460 VA: 0x6D93460
	internal bool <OnDeletePreset>b__0(UIHudBlockEditTweenCurveWndController.PresetBinding x) { }

	// RVA: 0x6D93484 Offset: 0x6D93484 VA: 0x6D93484
	internal bool <OnDeletePreset>b__1(UIHudBlockEditTweenCurveWndController.PresetBinding x) { }
}
