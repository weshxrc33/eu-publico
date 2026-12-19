// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisDrawPartialWndController : UIPopupWindowController // TypeDefIndex: 17117
{

	// Fields
	private UIGachaIchisDrawPartialWndView m_View; // 0xF0
	private Action m_OnClose; // 0xF8
	private bool m_HasInvokedOnClose; // 0x100

	// Methods

	// RVA: 0x20B54FC Offset: 0x20B54FC VA: 0x20B54FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x20B55B0 Offset: 0x20B55B0 VA: 0x20B55B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20B5840 Offset: 0x20B5840 VA: 0x20B5840
	private void RefreshContent() { }

	// RVA: 0x20B5ACC Offset: 0x20B5ACC VA: 0x20B5ACC
	private void RefreshRefundState(UIModelIchis modelIchis) { }

	// RVA: 0x20B62FC Offset: 0x20B62FC VA: 0x20B62FC
	private static uint SafeDelta(uint requested, uint actual) { }

	// RVA: 0x20B6368 Offset: 0x20B6368 VA: 0x20B6368
	private static uint GetActualCouponConsumed(List<ExchangeItemNum> list, uint[] couponItemIds) { }

	// RVA: 0x20B64C4 Offset: 0x20B64C4 VA: 0x20B64C4
	private static void SetActiveSafe(GameObject go, bool active) { }

	// RVA: 0x20B65CC Offset: 0x20B65CC VA: 0x20B65CC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20B6844 Offset: 0x20B6844 VA: 0x20B6844
	public void SetCloseCallback(Action onClose) { }

	// RVA: 0x20B68BC Offset: 0x20B68BC VA: 0x20B68BC
	private void OnConfirmClick() { }

	// RVA: 0x20B67B8 Offset: 0x20B67B8 VA: 0x20B67B8
	private void InvokeOnCloseOnce() { }

	// RVA: 0x20B6990 Offset: 0x20B6990 VA: 0x20B6990
	public void .ctor() { }

	// RVA: 0x20B6998 Offset: 0x20B6998 VA: 0x20B6998
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20B69A0 Offset: 0x20B69A0 VA: 0x20B69A0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
