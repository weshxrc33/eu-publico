// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentGrowthFundV2Controller : UIPaymentController.PaymentTabContentController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 17626
{

	// Fields
	private UIPaymentGrowthFundV2View m_View; // 0xB0
	private UIModelPayment m_ModelPayment; // 0xB8
	private int m_ScrollOffset; // 0xC0
	private bool m_NeedPlayVFX; // 0xC4
	private uint m_NeedPlayVFXId; // 0xC8
	private bool m_HasShowEnd; // 0xCC
	private uint m_PlayVFXDelayCall; // 0xD0

	// Properties
	public bool HasShowEnd { get; }
	public bool NeedPlayVFX { set; }
	public uint NeedPlayVFXId { set; }

	// Methods

	// RVA: 0x239323C Offset: 0x239323C VA: 0x239323C
	public bool get_HasShowEnd() { }

	// RVA: 0x239329C Offset: 0x239329C VA: 0x239329C
	public void set_NeedPlayVFX(bool value) { }

	// RVA: 0x2393304 Offset: 0x2393304 VA: 0x2393304
	public void set_NeedPlayVFXId(uint value) { }

	// RVA: 0x239336C Offset: 0x239336C VA: 0x239336C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2393418 Offset: 0x2393418 VA: 0x2393418 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2393A9C Offset: 0x2393A9C VA: 0x2393A9C Slot: 39
	public override void Show() { }

	// RVA: 0x2393B38 Offset: 0x2393B38 VA: 0x2393B38 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2393BE4 Offset: 0x2393BE4 VA: 0x2393BE4 Slot: 59
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2393CE0 Offset: 0x2393CE0 VA: 0x2393CE0 Slot: 60
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2393DCC Offset: 0x2393DCC VA: 0x2393DCC Slot: 62
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2393EB0 Offset: 0x2393EB0 VA: 0x2393EB0 Slot: 61
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x23940C8 Offset: 0x23940C8 VA: 0x23940C8
	private void OnEnable() { }

	// RVA: 0x23941E8 Offset: 0x23941E8 VA: 0x23941E8 Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x239454C Offset: 0x239454C VA: 0x239454C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2394614 Offset: 0x2394614 VA: 0x2394614
	public void PlayUnlockVFXByLevel(uint id) { }

	// RVA: 0x23947F4 Offset: 0x23947F4 VA: 0x23947F4
	private void OnClickHint() { }

	// RVA: 0x2394038 Offset: 0x2394038 VA: 0x2394038
	private void ShowEffect() { }

	[IteratorStateMachine]
	// RVA: 0x2394138 Offset: 0x2394138 VA: 0x2394138
	private IEnumerator OnEnableRoutine() { }

	// RVA: 0x239494C Offset: 0x239494C VA: 0x239494C
	private void ScrollToCertainLevelItem() { }

	// RVA: 0x2394300 Offset: 0x2394300 VA: 0x2394300
	private void RefreshRebateLabel(List<PayBundleWindowDesc> payBundleDescList) { }

	// RVA: 0x2393724 Offset: 0x2393724 VA: 0x2393724
	private void RefreshCDN() { }

	// RVA: 0x2393874 Offset: 0x2393874 VA: 0x2393874
	private void PlayAnimation() { }

	// RVA: 0x2394BE0 Offset: 0x2394BE0 VA: 0x2394BE0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2394BF0 Offset: 0x2394BF0 VA: 0x2394BF0
	private void <PlayAnimation>b__31_0() { }

	// RVA: 0x2394C10 Offset: 0x2394C10 VA: 0x2394C10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2394C18 Offset: 0x2394C18 VA: 0x2394C18
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x2394C20 Offset: 0x2394C20 VA: 0x2394C20
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2394C28 Offset: 0x2394C28 VA: 0x2394C28
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x2394C30 Offset: 0x2394C30 VA: 0x2394C30
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 17624
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x23947EC Offset: 0x23947EC VA: 0x23947EC
	public void .ctor() { }

	// RVA: 0x2394C38 Offset: 0x2394C38 VA: 0x2394C38
	internal bool <PlayUnlockVFXByLevel>b__0(PayBundleWindowDesc desc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnEnableRoutine>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17625
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPaymentGrowthFundV2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2394920 Offset: 0x2394920 VA: 0x2394920
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2394C5C Offset: 0x2394C5C VA: 0x2394C5C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2394C60 Offset: 0x2394C60 VA: 0x2394C60 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2394CF8 Offset: 0x2394CF8 VA: 0x2394CF8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2394D00 Offset: 0x2394D00 VA: 0x2394D00 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2394D40 Offset: 0x2394D40 VA: 0x2394D40 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
