// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCubicMapController : UIMapBaseController // TypeDefIndex: 21301
{

	// Fields
	private UIHudCubicMapView m_View; // 0xC0
	private KBJJHCPIMAE m_CubicMapDummy; // 0xC8
	private Coroutine m_CubicMapMomentCoroutine; // 0xD0
	private float m_MomentDuration; // 0xD8
	private float m_fEndRotationDuration; // 0xDC
	private Vector3 m_vMomentPositionOffset; // 0xE0
	private float m_fEulerAnglesX; // 0xEC
	private float m_fMoveFact; // 0xF0
	private Vector3 m_vStartPosition; // 0xF4
	private float m_fMaxValue; // 0x100
	private float m_fMinValue; // 0x104
	private float m_fMaxHeightLimitEulerAngle; // 0x108
	private float m_fEulerAngleXAniDuration; // 0x10C
	private float m_fLimitRotateAnglesY; // 0x110
	private uint m_CurveTicket; // 0x114
	private float m_ScaleDest; // 0x118
	private uint m_uDelayHideAirLine; // 0x11C
	private float m_ScreenHeight; // 0x120
	private float m_ScreenWidth; // 0x124
	private const int ZoomStep = 9;

	// Methods

	// RVA: 0x34B3598 Offset: 0x34B3598 VA: 0x34B3598
	public static ResourceID GetResourceID() { }

	// RVA: 0x34B364C Offset: 0x34B364C VA: 0x34B364C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34B37C8 Offset: 0x34B37C8 VA: 0x34B37C8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x34B3868 Offset: 0x34B3868 VA: 0x34B3868
	private void InitMapContentCtrl() { }

	// RVA: 0x34B3C54 Offset: 0x34B3C54 VA: 0x34B3C54
	private void InitEvents() { }

	// RVA: 0x34B3904 Offset: 0x34B3904 VA: 0x34B3904
	private void InitUIElements() { }

	// RVA: 0x34B3D24 Offset: 0x34B3D24 VA: 0x34B3D24
	private void InitData() { }

	// RVA: 0x34B3F74 Offset: 0x34B3F74 VA: 0x34B3F74
	private void InitAirLine() { }

	// RVA: 0x34B4170 Offset: 0x34B4170 VA: 0x34B4170 Slot: 57
	protected override void RegisterEvents() { }

	// RVA: 0x34B4360 Offset: 0x34B4360 VA: 0x34B4360 Slot: 58
	protected override void UnRegisterEvents() { }

	// RVA: 0x34B4550 Offset: 0x34B4550 VA: 0x34B4550
	private void Update() { }

	// RVA: 0x34B46B4 Offset: 0x34B46B4 VA: 0x34B46B4
	private void Update2DMap() { }

	// RVA: 0x34B4AB0 Offset: 0x34B4AB0 VA: 0x34B4AB0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34B4D40 Offset: 0x34B4D40 VA: 0x34B4D40 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x34B52B8 Offset: 0x34B52B8 VA: 0x34B52B8
	public void CloseCubicMap() { }

	// RVA: 0x34B4FC8 Offset: 0x34B4FC8 VA: 0x34B4FC8
	public void ExitCubicMap() { }

	// RVA: 0x34B532C Offset: 0x34B532C VA: 0x34B532C
	protected void OnBtnCloseClick() { }

	// RVA: 0x34B5474 Offset: 0x34B5474 VA: 0x34B5474
	protected void OnBtnZoomInClick() { }

	// RVA: 0x34B5520 Offset: 0x34B5520 VA: 0x34B5520
	protected void OnBtnZoomOutClick() { }

	// RVA: 0x34B55CC Offset: 0x34B55CC VA: 0x34B55CC
	protected void OnFindClick() { }

	// RVA: 0x34B57C0 Offset: 0x34B57C0 VA: 0x34B57C0
	protected void OnSliderChange() { }

	// RVA: 0x34B5958 Offset: 0x34B5958 VA: 0x34B5958
	private void OnShowMap() { }

	// RVA: 0x34B5F10 Offset: 0x34B5F10 VA: 0x34B5F10
	private void SetSliderValue(float fValue) { }

	[IteratorStateMachine]
	// RVA: 0x34B53C4 Offset: 0x34B53C4 VA: 0x34B53C4
	private IEnumerator CubicMapHideCoroutine() { }

	// RVA: 0x34B4DDC Offset: 0x34B4DDC VA: 0x34B4DDC
	private void OnEditAndDebugParam() { }

	// RVA: 0x34B5FE8 Offset: 0x34B5FE8 VA: 0x34B5FE8
	private void OnUpdateMapMark(UiUpdatemapmarkContext ctx) { }

	// RVA: 0x34B6318 Offset: 0x34B6318 VA: 0x34B6318
	private void OnRemoveMapMark(UiRemovemapmarkContext ctx) { }

	// RVA: 0x34B64C0 Offset: 0x34B64C0 VA: 0x34B64C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34B658C Offset: 0x34B658C VA: 0x34B658C
	private void <InitData>b__25_0(uint ticket, bool succeeded, Object obj) { }

	[CompilerGenerated]
	// RVA: 0x34B6758 Offset: 0x34B6758 VA: 0x34B6758
	private void <InitAirLine>b__26_0() { }

	// RVA: 0x34B6850 Offset: 0x34B6850 VA: 0x34B6850
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34B6858 Offset: 0x34B6858 VA: 0x34B6858
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x34B6860 Offset: 0x34B6860 VA: 0x34B6860
	public void <>iFixBaseProxy_RegisterEvents() { }

	// RVA: 0x34B6868 Offset: 0x34B6868 VA: 0x34B6868
	public void <>iFixBaseProxy_UnRegisterEvents() { }

	// RVA: 0x34B6870 Offset: 0x34B6870 VA: 0x34B6870
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x34B6878 Offset: 0x34B6878 VA: 0x34B6878
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CubicMapHideCoroutine>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21300
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCubicMapController <>4__this; // 0x20
	private Vector3 <pos>5__2; // 0x28
	private Vector3 <posEnd>5__3; // 0x34
	private Quaternion <rotEnd>5__4; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x34B5FBC Offset: 0x34B5FBC VA: 0x34B5FBC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x34B6880 Offset: 0x34B6880 VA: 0x34B6880 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x34B6884 Offset: 0x34B6884 VA: 0x34B6884 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x34B6C30 Offset: 0x34B6C30 VA: 0x34B6C30 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x34B6C38 Offset: 0x34B6C38 VA: 0x34B6C38 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x34B6C78 Offset: 0x34B6C78 VA: 0x34B6C78 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
