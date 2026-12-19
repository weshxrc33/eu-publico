// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGrowthFundAnnounceController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 17620
{

	// Fields
	private UIGrowthFundAnnounceView m_View; // 0xF0
	private UIModelPayment m_ModelPayment; // 0xF8
	private UIModelUser m_ModelUser; // 0x100
	private PayBundleWindowDesc m_Data; // 0x108
	private Action m_CloseAction; // 0x110

	// Properties
	public Action ClosAction { set; }

	// Methods

	// RVA: 0x238CD1C Offset: 0x238CD1C VA: 0x238CD1C
	public void set_ClosAction(Action value) { }

	// RVA: 0x238CD84 Offset: 0x238CD84 VA: 0x238CD84
	public static ResourceID GetResourceID() { }

	// RVA: 0x238CE30 Offset: 0x238CE30 VA: 0x238CE30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x238D370 Offset: 0x238D370 VA: 0x238D370 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x238D584 Offset: 0x238D584 VA: 0x238D584 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x238D7D4 Offset: 0x238D7D4 VA: 0x238D7D4 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x238D8C0 Offset: 0x238D8C0 VA: 0x238D8C0 Slot: 79
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x238D9A4 Offset: 0x238D9A4 VA: 0x238D9A4 Slot: 78
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x238DE1C Offset: 0x238DE1C VA: 0x238DE1C
	public void SetViewData(bool hasLevelUpReward, bool isEveryWeekPopup) { }

	// RVA: 0x238DB70 Offset: 0x238DB70 VA: 0x238DB70
	private void RefreshContent() { }

	// RVA: 0x238E180 Offset: 0x238E180 VA: 0x238E180
	private void RefreshInfo() { }

	// RVA: 0x238E6B4 Offset: 0x238E6B4 VA: 0x238E6B4
	private void RefreshBundleList() { }

	// RVA: 0x238D528 Offset: 0x238D528 VA: 0x238D528
	private void CheckPlayCloseAnimation() { }

	// RVA: 0x238E00C Offset: 0x238E00C VA: 0x238E00C
	public void PlayAnimationWithoutLevelUp() { }

	[IteratorStateMachine]
	// RVA: 0x238E0D8 Offset: 0x238E0D8 VA: 0x238E0D8
	public IEnumerator PlayAnimationWithLevelUp() { }

	// RVA: 0x238EA50 Offset: 0x238EA50 VA: 0x238EA50
	private void OnCloseBtnClick() { }

	// RVA: 0x238EAB4 Offset: 0x238EAB4 VA: 0x238EAB4
	private void OnGoBtnClick() { }

	// RVA: 0x238EC4C Offset: 0x238EC4C VA: 0x238EC4C
	private void OnPurchaseBtnClick() { }

	// RVA: 0x238DCE4 Offset: 0x238DCE4 VA: 0x238DCE4
	private void TryHandleOfflineTransaction() { }

	// RVA: 0x238D220 Offset: 0x238D220 VA: 0x238D220
	private void RefreshCDN() { }

	// RVA: 0x238EDB8 Offset: 0x238EDB8 VA: 0x238EDB8
	public void .ctor() { }

	// RVA: 0x238EDC0 Offset: 0x238EDC0 VA: 0x238EDC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x238EDC8 Offset: 0x238EDC8 VA: 0x238EDC8
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnimationWithLevelUp>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17619
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGrowthFundAnnounceController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x238EA24 Offset: 0x238EA24 VA: 0x238EA24
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x238EDD0 Offset: 0x238EDD0 VA: 0x238EDD0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x238EDD4 Offset: 0x238EDD4 VA: 0x238EDD4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x238F0A4 Offset: 0x238F0A4 VA: 0x238F0A4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x238F0AC Offset: 0x238F0AC VA: 0x238F0AC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x238F0EC Offset: 0x238F0EC VA: 0x238F0EC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
