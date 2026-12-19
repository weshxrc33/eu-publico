// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCAskPurchaseListController : UIBaseController, IEasyList // TypeDefIndex: 22190
{

	// Fields
	private UIHudAskPurchaseListView m_View; // 0xB0
	private List<UGCAskPurchaseInfo> m_PurchaseInfoList; // 0xB8
	private string m_WalletID; // 0xC0

	// Methods

	// RVA: 0x39A240C Offset: 0x39A240C VA: 0x39A240C
	public static ResourceID GetResourceID() { }

	// RVA: 0x39A24B8 Offset: 0x39A24B8 VA: 0x39A24B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39A268C Offset: 0x39A268C VA: 0x39A268C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39A26F0 Offset: 0x39A26F0 VA: 0x39A26F0
	public void SetWallet(string walletID) { }

	// RVA: 0x39A2A60 Offset: 0x39A2A60 VA: 0x39A2A60
	public void SetListInfo(List<object> askedList) { }

	// RVA: 0x39A2908 Offset: 0x39A2908 VA: 0x39A2908
	private void RefreshUI() { }

	// RVA: 0x39A2E30 Offset: 0x39A2E30 VA: 0x39A2E30 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x39A2F10 Offset: 0x39A2F10 VA: 0x39A2F10 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x39A2F80 Offset: 0x39A2F80 VA: 0x39A2F80
	public void .ctor() { }

	// RVA: 0x39A3038 Offset: 0x39A3038 VA: 0x39A3038
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39A3040 Offset: 0x39A3040 VA: 0x39A3040
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
