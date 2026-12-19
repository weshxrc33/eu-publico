// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRelayMartPurchaseController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18426
{

	// Fields
	private UIRelayMartPurchaseView m_View; // 0xF0
	private List<RelayMartShopDesc> m_ShopDescList; // 0xF8
	private UIModelRelayMart m_ModelRelayMart; // 0x100
	private UIModelFriends m_ModelFriends; // 0x108
	private bool m_IsSendFrinedAdd; // 0x110
	private string m_DiscountCode; // 0x118
	private bool m_HasDiscountCode; // 0x120

	// Methods

	// RVA: 0x276E3D4 Offset: 0x276E3D4 VA: 0x276E3D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x276E488 Offset: 0x276E488 VA: 0x276E488 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x276E960 Offset: 0x276E960 VA: 0x276E960 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x276EF7C Offset: 0x276EF7C VA: 0x276EF7C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x276EFF0 Offset: 0x276EFF0 VA: 0x276EFF0
	public void RefreshData(List<RelayMartShopDesc> shopDescList, string discountCode) { }

	// RVA: 0x276E868 Offset: 0x276E868 VA: 0x276E868
	private void InitView() { }

	// RVA: 0x276F0EC Offset: 0x276F0EC VA: 0x276F0EC
	private void RefreshItemList() { }

	// RVA: 0x276F4A0 Offset: 0x276F4A0 VA: 0x276F4A0
	private void CheckDiscountCode() { }

	// RVA: 0x276EB80 Offset: 0x276EB80 VA: 0x276EB80
	private void RefreshDiscountCodeView(bool hasDiscountCode) { }

	// RVA: 0x276FC0C Offset: 0x276FC0C VA: 0x276FC0C
	private void OnConfirmPurchaseClick() { }

	// RVA: 0x276FF44 Offset: 0x276FF44 VA: 0x276FF44
	private void OnSendFrinedInviteCheckBoxClick() { }

	// RVA: 0x276F584 Offset: 0x276F584 VA: 0x276F584
	private void RefreshDiamondPrice() { }

	// RVA: 0x276F864 Offset: 0x276F864 VA: 0x276F864
	private void RefreshBGCDN() { }

	// RVA: 0x276F9E0 Offset: 0x276F9E0 VA: 0x276F9E0
	private void PreloadRelayMartDiscountCodeBGCDN() { }

	// RVA: 0x276FFC8 Offset: 0x276FFC8 VA: 0x276FFC8
	private void OnGetMoreCouponsClick() { }

	// RVA: 0x2770134 Offset: 0x2770134 VA: 0x2770134
	public void .ctor() { }

	// RVA: 0x2770144 Offset: 0x2770144 VA: 0x2770144
	public void <>iFixBaseProxy_OnUIInit() { }
}
