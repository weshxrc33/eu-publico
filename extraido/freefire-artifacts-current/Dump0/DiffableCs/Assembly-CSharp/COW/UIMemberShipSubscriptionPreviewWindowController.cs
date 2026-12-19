// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMemberShipSubscriptionPreviewWindowController : UIPopupWindowController // TypeDefIndex: 22757
{

	// Fields
	private UIModelMemberShip m_ModelMemberShip; // 0xF0
	private UIMemberShipSubscriptionPreviewWindowView m_View; // 0xF8
	private EVipCard.VipCardType m_MemberShipCardType; // 0x100

	// Methods

	// RVA: 0x3C4BD60 Offset: 0x3C4BD60 VA: 0x3C4BD60
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C4BE0C Offset: 0x3C4BE0C VA: 0x3C4BE0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C4C4E8 Offset: 0x3C4C4E8 VA: 0x3C4C4E8
	private void RefreshMemberShipCompliance() { }

	// RVA: 0x3C4C248 Offset: 0x3C4C248 VA: 0x3C4C248
	private void SetLegalTexts() { }

	// RVA: 0x3C49C40 Offset: 0x3C49C40 VA: 0x3C49C40
	public void SetViewData(EVipCard.VipCardType type) { }

	// RVA: 0x3C4C64C Offset: 0x3C4C64C VA: 0x3C4C64C
	private void UpdateBonus() { }

	// RVA: 0x3C4C9D8 Offset: 0x3C4C9D8 VA: 0x3C4C9D8
	private void UpdatePeriodLabel(PayItemData csv, PayItemData sdk) { }

	// RVA: 0x3C4C7CC Offset: 0x3C4C7CC VA: 0x3C4C7CC
	private void GetProduct(out PayItemData csv, out PayItemData sdk) { }

	// RVA: 0x3C4C8D4 Offset: 0x3C4C8D4 VA: 0x3C4C8D4
	private void UpdatePriceLabel(PayItemData csv, PayItemData sdk) { }

	// RVA: 0x3C4CBF0 Offset: 0x3C4CBF0 VA: 0x3C4CBF0
	private void OnBtnCloseClick() { }

	// RVA: 0x3C4CC54 Offset: 0x3C4CC54 VA: 0x3C4CC54
	private void OnBtnSubscribeClick() { }

	// RVA: 0x3C4D00C Offset: 0x3C4D00C VA: 0x3C4D00C
	private void OnBtnCancelClick() { }

	// RVA: 0x3C4D15C Offset: 0x3C4D15C VA: 0x3C4D15C
	private void OnBtnTermsOfServiceClick() { }

	// RVA: 0x3C4D204 Offset: 0x3C4D204 VA: 0x3C4D204
	private void OnBtnPrivacyPolicyClick() { }

	// RVA: 0x3C4D2AC Offset: 0x3C4D2AC VA: 0x3C4D2AC
	private void OnBtnManageSubscriptionClick() { }

	[IteratorStateMachine]
	// RVA: 0x3C4CB40 Offset: 0x3C4CB40 VA: 0x3C4CB40
	private IEnumerator InitHelper() { }

	// RVA: 0x3C4D380 Offset: 0x3C4D380 VA: 0x3C4D380
	public void .ctor() { }

	// RVA: 0x3C4D388 Offset: 0x3C4D388 VA: 0x3C4D388
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitHelper>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22756
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMemberShipSubscriptionPreviewWindowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C4D354 Offset: 0x3C4D354 VA: 0x3C4D354
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C4D390 Offset: 0x3C4D390 VA: 0x3C4D390 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C4D394 Offset: 0x3C4D394 VA: 0x3C4D394 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C4D424 Offset: 0x3C4D424 VA: 0x3C4D424 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C4D42C Offset: 0x3C4D42C VA: 0x3C4D42C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C4D46C Offset: 0x3C4D46C VA: 0x3C4D46C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
