// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPaymentGrowthFundController : UIPaymentController.PaymentTabContentController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 22930
{

	// Fields
	private UIPaymentGrowthFundView m_View; // 0xB0
	private UIModelPayment m_Payment; // 0xB8
	private bool m_HasSetPrice; // 0xC0

	// Methods

	// RVA: 0x3D2E39C Offset: 0x3D2E39C VA: 0x3D2E39C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D2E448 Offset: 0x3D2E448 VA: 0x3D2E448 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D2E79C Offset: 0x3D2E79C VA: 0x3D2E79C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D2E814 Offset: 0x3D2E814 VA: 0x3D2E814 Slot: 39
	public override void Show() { }

	// RVA: 0x3D2E8B4 Offset: 0x3D2E8B4 VA: 0x3D2E8B4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3D2E960 Offset: 0x3D2E960 VA: 0x3D2E960
	private void OnClickHint() { }

	// RVA: 0x3D2EA8C Offset: 0x3D2EA8C VA: 0x3D2EA8C
	private void OnClickPurchase() { }

	// RVA: 0x3D2EB1C Offset: 0x3D2EB1C VA: 0x3D2EB1C Slot: 62
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D2EC00 Offset: 0x3D2EC00 VA: 0x3D2EC00 Slot: 61
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D2F218 Offset: 0x3D2F218 VA: 0x3D2F218 Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x3D2EE48 Offset: 0x3D2EE48 VA: 0x3D2EE48
	private void UpdatePrice() { }

	// RVA: 0x3D2EDB8 Offset: 0x3D2EDB8 VA: 0x3D2EDB8
	private void ShowEffect() { }

	// RVA: 0x3D2FEE4 Offset: 0x3D2FEE4 VA: 0x3D2FEE4
	private void ScrollToFirstNotClaimedItem() { }

	[IteratorStateMachine]
	// RVA: 0x3D2FE34 Offset: 0x3D2FE34 VA: 0x3D2FE34
	private IEnumerator OnEnableRoutine() { }

	// RVA: 0x3D30160 Offset: 0x3D30160 VA: 0x3D30160
	private void OnEnable() { }

	// RVA: 0x3D301D0 Offset: 0x3D301D0 VA: 0x3D301D0 Slot: 59
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3D302CC Offset: 0x3D302CC VA: 0x3D302CC Slot: 60
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3D303B8 Offset: 0x3D303B8 VA: 0x3D303B8
	public void .ctor() { }

	// RVA: 0x3D30440 Offset: 0x3D30440 VA: 0x3D30440
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D30448 Offset: 0x3D30448 VA: 0x3D30448
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D30450 Offset: 0x3D30450 VA: 0x3D30450
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3D30458 Offset: 0x3D30458 VA: 0x3D30458
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3D30460 Offset: 0x3D30460 VA: 0x3D30460
	public void <>iFixBaseProxy_RefreshContent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnEnableRoutine>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22929
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPaymentGrowthFundController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D30134 Offset: 0x3D30134 VA: 0x3D30134
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D304BC Offset: 0x3D304BC VA: 0x3D304BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D304C0 Offset: 0x3D304C0 VA: 0x3D304C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D30558 Offset: 0x3D30558 VA: 0x3D30558 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D30560 Offset: 0x3D30560 VA: 0x3D30560 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D305A0 Offset: 0x3D305A0 VA: 0x3D305A0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
