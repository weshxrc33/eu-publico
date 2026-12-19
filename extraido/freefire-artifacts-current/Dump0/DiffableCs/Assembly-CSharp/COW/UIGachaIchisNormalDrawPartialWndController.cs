// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNormalDrawPartialWndController : UIPopupWindowController // TypeDefIndex: 17123
{

	// Fields
	private UIGachaIchisNormalDrawPartialWndView m_View; // 0xF0
	private Action m_OnClose; // 0xF8
	private bool m_HasInvokedOnClose; // 0x100

	// Methods

	// RVA: 0x20C2704 Offset: 0x20C2704 VA: 0x20C2704
	public static ResourceID GetResourceID() { }

	// RVA: 0x20C27B8 Offset: 0x20C27B8 VA: 0x20C27B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20C2A48 Offset: 0x20C2A48 VA: 0x20C2A48
	private void RefreshContent() { }

	// RVA: 0x20C2C98 Offset: 0x20C2C98 VA: 0x20C2C98
	private void RefreshRefundState(UIModelIchis modelIchis) { }

	// RVA: 0x20C3948 Offset: 0x20C3948 VA: 0x20C3948
	private static uint SafeDelta(uint requested, uint actual) { }

	// RVA: 0x20C39B4 Offset: 0x20C39B4 VA: 0x20C39B4
	private static uint GetActualCouponConsumed(List<ExchangeItemNum> list, uint[] couponItemIds) { }

	// RVA: 0x20C3B10 Offset: 0x20C3B10 VA: 0x20C3B10
	private static void SetActiveSafe(GameObject go, bool active) { }

	// RVA: 0x20C3C18 Offset: 0x20C3C18 VA: 0x20C3C18 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20C3E90 Offset: 0x20C3E90 VA: 0x20C3E90
	public void SetCloseAction(Action onClose) { }

	// RVA: 0x20C3F08 Offset: 0x20C3F08 VA: 0x20C3F08
	private void OnClickMask() { }

	// RVA: 0x20C3E04 Offset: 0x20C3E04 VA: 0x20C3E04
	private void InvokeOnCloseOnce() { }

	// RVA: 0x20C3FDC Offset: 0x20C3FDC VA: 0x20C3FDC
	public void .ctor() { }

	// RVA: 0x20C3FE4 Offset: 0x20C3FE4 VA: 0x20C3FE4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20C3FEC Offset: 0x20C3FEC VA: 0x20C3FEC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
