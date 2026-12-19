// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonDiamondPurchasePopupWndController : UIPopupWindowController // TypeDefIndex: 20179
{

	// Fields
	private bool m_ClosePopupAfterClick; // 0xF0
	private EventDelegate.Callback m_OnPurchaseBtnClick; // 0xF8
	private UICommonDiamondPurchasePopupWndView m_View; // 0x100
	private UIStandardItemMiniController m_StandardItemMiniCtrl; // 0x108
	private UIPrimePiggyBankNoticeController m_PiggyBankNotice; // 0x110

	// Methods

	// RVA: 0x2F81F8C Offset: 0x2F81F8C VA: 0x2F81F8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F82038 Offset: 0x2F82038 VA: 0x2F82038 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F82318 Offset: 0x2F82318 VA: 0x2F82318 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2F8238C Offset: 0x2F8238C VA: 0x2F8238C
	private void PrepareStandardItem() { }

	// RVA: 0x2F82480 Offset: 0x2F82480 VA: 0x2F82480
	private void SetupDefaultContent() { }

	// RVA: 0x2F825D4 Offset: 0x2F825D4 VA: 0x2F825D4
	private void RefreshItemPreviewGroup(string description, BaseItemInfo itemInfo) { }

	// RVA: 0x2F827D8 Offset: 0x2F827D8 VA: 0x2F827D8
	private void RefreshNoPreviewGroup(string description) { }

	// RVA: 0x2F828D4 Offset: 0x2F828D4 VA: 0x2F828D4
	private void RefreshPriceLabel(uint price) { }

	// RVA: 0x2F82BC0 Offset: 0x2F82BC0 VA: 0x2F82BC0
	private void RefreshPiggyBankNotice(bool showNotice) { }

	// RVA: 0x2F82DD0 Offset: 0x2F82DD0 VA: 0x2F82DD0
	private void BindPurchaseBtn(EventDelegate.Callback onPurchaseBtnClick) { }

	// RVA: 0x2F82EAC Offset: 0x2F82EAC VA: 0x2F82EAC
	private void RefreshPopupWndTitle(string titleKey) { }

	// RVA: 0x2F82F18 Offset: 0x2F82F18 VA: 0x2F82F18
	private void OnDiamondPurchaseBtnClick() { }

	// RVA: 0x2F821C8 Offset: 0x2F821C8 VA: 0x2F821C8
	private void AddEventDelegate() { }

	[IDTag(0)]
	// RVA: 0x2F82FAC Offset: 0x2F82FAC VA: 0x2F82FAC
	public void SetViewData(uint price, string description, string titleKey, EventDelegate.Callback onPurchaseBtnClick, bool closeAfterClick = true, bool showPiggyBankNotice = false) { }

	[IDTag(1)]
	// RVA: 0x2F830E0 Offset: 0x2F830E0 VA: 0x2F830E0
	public void SetViewData(uint price, string description, string titleKey, BaseItemInfo itemInfo, EventDelegate.Callback onPurchaseBtnClick, bool closeAfterClick = true, bool showPiggyBankNotice = false) { }

	// RVA: 0x2F83228 Offset: 0x2F83228 VA: 0x2F83228
	public void .ctor() { }

	// RVA: 0x2F83230 Offset: 0x2F83230 VA: 0x2F83230
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F83238 Offset: 0x2F83238 VA: 0x2F83238
	public void <>iFixBaseProxy_OnUIOpen() { }
}
