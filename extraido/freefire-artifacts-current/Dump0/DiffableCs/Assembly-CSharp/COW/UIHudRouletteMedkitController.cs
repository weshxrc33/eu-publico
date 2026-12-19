// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudRouletteMedkitController : UIBaseController // TypeDefIndex: 21965
{

	// Fields
	private static float MaxMoveDis; // 0x0
	private static float CancelRadius; // 0x4
	private static float CancelRadiusSquare; // 0x8
	private UIHudRouletteMedkitView m_View; // 0xB0
	private List<UIHudMedkitItem> m_ItemList; // 0xB8
	private UIHudMedkitItem m_SelectItem; // 0xC0
	private int m_SelectIndex; // 0xC8
	private float m_FixedRatio; // 0xCC

	// Methods

	// RVA: 0x38A021C Offset: 0x38A021C VA: 0x38A021C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38A02C8 Offset: 0x38A02C8 VA: 0x38A02C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38A0550 Offset: 0x38A0550 VA: 0x38A0550 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x38A0A24 Offset: 0x38A0A24 VA: 0x38A0A24 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x38A0A88 Offset: 0x38A0A88 VA: 0x38A0A88 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38A0AEC Offset: 0x38A0AEC VA: 0x38A0AEC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38A0C54 Offset: 0x38A0C54 VA: 0x38A0C54
	private void RefreshItemInfo() { }

	// RVA: 0x38A0D34 Offset: 0x38A0D34 VA: 0x38A0D34
	public void SetViewData(Vector3 curDirection, bool isShow, bool globalStop) { }

	// RVA: 0x38A12F4 Offset: 0x38A12F4 VA: 0x38A12F4
	private void SetSelectItem(UIHudMedkitItem item) { }

	[IteratorStateMachine]
	// RVA: 0x38A1500 Offset: 0x38A1500 VA: 0x38A1500
	private IEnumerator DoShowHint(Vector3 targetPos) { }

	// RVA: 0x38A160C Offset: 0x38A160C VA: 0x38A160C Slot: 37
	protected override void SetControllerCursorEvent(Action OnShowOrCreate, Action OnHideOrDestory) { }

	// RVA: 0x38A1804 Offset: 0x38A1804 VA: 0x38A1804
	public void .ctor() { }

	// RVA: 0x38A189C Offset: 0x38A189C VA: 0x38A189C
	private static void .cctor() { }

	// RVA: 0x38A18FC Offset: 0x38A18FC VA: 0x38A18FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38A1904 Offset: 0x38A1904 VA: 0x38A1904
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x38A190C Offset: 0x38A190C VA: 0x38A190C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x38A1914 Offset: 0x38A1914 VA: 0x38A1914
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x38A191C Offset: 0x38A191C VA: 0x38A191C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21963
{

	// Fields
	public static readonly UIHudRouletteMedkitController.<>c <>9; // 0x0
	public static Action <>9__18_0; // 0x8
	public static Action <>9__18_1; // 0x10

	// Methods

	// RVA: 0x38A1924 Offset: 0x38A1924 VA: 0x38A1924
	private static void .cctor() { }

	// RVA: 0x38A1988 Offset: 0x38A1988 VA: 0x38A1988
	public void .ctor() { }

	// RVA: 0x38A1990 Offset: 0x38A1990 VA: 0x38A1990
	internal void <SetControllerCursorEvent>b__18_0() { }

	// RVA: 0x38A19E8 Offset: 0x38A19E8 VA: 0x38A19E8
	internal void <SetControllerCursorEvent>b__18_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DoShowHint>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21964
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudRouletteMedkitController <>4__this; // 0x20
	public Vector3 targetPos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x38A15E0 Offset: 0x38A15E0 VA: 0x38A15E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x38A1A40 Offset: 0x38A1A40 VA: 0x38A1A40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x38A1A44 Offset: 0x38A1A44 VA: 0x38A1A44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x38A1C2C Offset: 0x38A1C2C VA: 0x38A1C2C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x38A1C34 Offset: 0x38A1C34 VA: 0x38A1C34 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38A1C74 Offset: 0x38A1C74 VA: 0x38A1C74 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
