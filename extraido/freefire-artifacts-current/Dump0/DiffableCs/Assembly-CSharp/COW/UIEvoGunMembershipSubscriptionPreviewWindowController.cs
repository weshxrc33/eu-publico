// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvoGunMembershipSubscriptionPreviewWindowController : UIPopupWindowController // TypeDefIndex: 20451
{

	// Fields
	private UIModelEvoPass m_ModelEvoPass; // 0xF0
	private UIEvoGunMembershipSubscriptionPreviewWindowView m_View; // 0xF8
	private EVipCard.MembershipRebateType m_EvoPassType; // 0x100
	private UIStandardItemMAXBController m_EvoAccessItemCtrl; // 0x108
	private Vector3 m_SubscribeBtnOriginalPosition; // 0x110
	private Vector3 m_DiamondPurchaseBtnOriginalPosition; // 0x11C

	// Methods

	// RVA: 0x30A0AB0 Offset: 0x30A0AB0 VA: 0x30A0AB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x30A0B5C Offset: 0x30A0B5C VA: 0x30A0B5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30A0FA8 Offset: 0x30A0FA8 VA: 0x30A0FA8
	private void SetLegalTexts() { }

	// RVA: 0x30A1248 Offset: 0x30A1248 VA: 0x30A1248
	private void UpdateFirstSubscribeBonus() { }

	// RVA: 0x30A1370 Offset: 0x30A1370 VA: 0x30A1370
	private void UpdatePeriodLabel(PayItemData sdk) { }

	// RVA: 0x30A14C4 Offset: 0x30A14C4 VA: 0x30A14C4
	private void UpdateDiamondPriceLabel() { }

	// RVA: 0x30A15A0 Offset: 0x30A15A0 VA: 0x30A15A0
	private PayItemData GetProduct() { }

	// RVA: 0x30A1624 Offset: 0x30A1624 VA: 0x30A1624
	private void UpdatePriceLabel(PayItemData sdk) { }

	// RVA: 0x30A173C Offset: 0x30A173C VA: 0x30A173C
	private void OnBtnSubscribeClick() { }

	// RVA: 0x30A18B8 Offset: 0x30A18B8 VA: 0x30A18B8
	private void OnBtnTermsOfServiceClick() { }

	// RVA: 0x30A1960 Offset: 0x30A1960 VA: 0x30A1960
	private void OnBtnPrivacyPolicyClick() { }

	// RVA: 0x30A1A08 Offset: 0x30A1A08 VA: 0x30A1A08
	private void OnBtnManageSubscriptionClick() { }

	[IteratorStateMachine]
	// RVA: 0x30A1AB0 Offset: 0x30A1AB0 VA: 0x30A1AB0
	private IEnumerator InitHelper() { }

	// RVA: 0x30A1B64 Offset: 0x30A1B64 VA: 0x30A1B64
	private void OnDiamondPurchaseBtnClick() { }

	// RVA: 0x30A1CE4 Offset: 0x30A1CE4 VA: 0x30A1CE4
	private void UpdateEvoAccessItem() { }

	// RVA: 0x30A1FA0 Offset: 0x30A1FA0 VA: 0x30A1FA0
	private void RefreshContent() { }

	// RVA: 0x309C8D4 Offset: 0x309C8D4 VA: 0x309C8D4
	public void SetViewData(EVipCard.MembershipRebateType evoPassType) { }

	// RVA: 0x30A2104 Offset: 0x30A2104 VA: 0x30A2104
	public void .ctor() { }

	// RVA: 0x30A2124 Offset: 0x30A2124 VA: 0x30A2124
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitHelper>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20450
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIEvoGunMembershipSubscriptionPreviewWindowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x30A212C Offset: 0x30A212C VA: 0x30A212C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x30A2158 Offset: 0x30A2158 VA: 0x30A2158 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x30A215C Offset: 0x30A215C VA: 0x30A215C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x30A21EC Offset: 0x30A21EC VA: 0x30A21EC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x30A21F4 Offset: 0x30A21F4 VA: 0x30A21F4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x30A2234 Offset: 0x30A2234 VA: 0x30A2234 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
