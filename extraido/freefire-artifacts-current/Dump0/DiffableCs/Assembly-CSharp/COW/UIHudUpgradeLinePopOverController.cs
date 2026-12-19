// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudUpgradeLinePopOverController : UIBaseController // TypeDefIndex: 17415
{

	// Fields
	private UIHudUpgradeLinePopOverView m_View; // 0xB0
	private List<UIHudUpgradeLineDescItem> m_UpgradeLineDataList; // 0xB8
	private UIWidget m_ClickExtraMaskRegion; // 0xC0
	private UIClickMask m_ClickMask; // 0xC8

	// Methods

	// RVA: 0x2243838 Offset: 0x2243838 VA: 0x2243838
	public static ResourceID GetResourceID() { }

	// RVA: 0x22438EC Offset: 0x22438EC VA: 0x22438EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2243BF8 Offset: 0x2243BF8 VA: 0x2243BF8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2243D34 Offset: 0x2243D34 VA: 0x2243D34
	public void SetClickExtraMaskRegion(UIWidget region) { }

	// RVA: 0x2243DA4 Offset: 0x2243DA4 VA: 0x2243DA4
	public void SetViewData() { }

	// RVA: 0x2243E1C Offset: 0x2243E1C VA: 0x2243E1C
	private void RefreshUpgradeUI() { }

	// RVA: 0x224456C Offset: 0x224456C VA: 0x224456C
	private void OpenInventoryUpgradePanel() { }

	// RVA: 0x2244640 Offset: 0x2244640 VA: 0x2244640
	private void OnUpgradeLevelChanged(int level) { }

	// RVA: 0x22446A8 Offset: 0x22446A8 VA: 0x22446A8
	private void OnUpgradeCurLevelGenChanged(int gen) { }

	[IteratorStateMachine]
	// RVA: 0x22444BC Offset: 0x22444BC VA: 0x22444BC
	private IEnumerator TryAddClickMaskCoroutine() { }

	// RVA: 0x224473C Offset: 0x224473C VA: 0x224473C
	private void TryAddClickMask() { }

	// RVA: 0x2243CB0 Offset: 0x2243CB0 VA: 0x2243CB0
	private void TryRemoveClickMask() { }

	// RVA: 0x22448F8 Offset: 0x22448F8 VA: 0x22448F8
	public void .ctor() { }

	// RVA: 0x22449B0 Offset: 0x22449B0 VA: 0x22449B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22449B8 Offset: 0x22449B8 VA: 0x22449B8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TryAddClickMaskCoroutine>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17414
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUpgradeLinePopOverController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2244710 Offset: 0x2244710 VA: 0x2244710
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22449C0 Offset: 0x22449C0 VA: 0x22449C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22449C4 Offset: 0x22449C4 VA: 0x22449C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2244A44 Offset: 0x2244A44 VA: 0x2244A44 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2244A4C Offset: 0x2244A4C VA: 0x2244A4C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2244A8C Offset: 0x2244A8C VA: 0x2244A8C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
