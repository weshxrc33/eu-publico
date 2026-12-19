// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFastSendGiftController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 20460
{

	// Fields
	private UIFastSendGiftView m_View; // 0xF0
	private BaseItemInfo m_BaseItemInfo; // 0xF8
	private UIModelGift m_ModelGift; // 0x100
	private UIModelUser m_ModelUser; // 0x108
	private UIModelFriends m_ModelFriends; // 0x110
	private UIModelWishList m_ModelWishList; // 0x118
	private UIModelPrime m_ModelPrime; // 0x120
	private UIModelMall m_ModelMall; // 0x128
	private uint m_SelectedItemId; // 0x130
	private FriendInfo m_SelectFriendInfo; // 0x138
	private List<FriendInfo> m_TeamMatesList; // 0x140
	private bool m_IsIngame; // 0x148
	private EGiftSendSource m_GiftSource; // 0x14C
	private bool m_IsPrimeGiftSelected; // 0x150
	private List<UIFastSendGiftFriendItemController> m_FriendItemCtrlList; // 0x158
	private int m_CurSelectedFriendIndex; // 0x160
	private bool m_IsFirstSelectGiftForFriend; // 0x164
	private bool m_IsPrimeShopOpen; // 0x165
	private bool m_IsNormalGiftStoreDataReady; // 0x166
	private bool m_IsPrimeGiftStoreDataReady; // 0x167
	private bool m_IsStoreDataReady; // 0x168
	private bool m_IsWishListDataReady; // 0x169
	private bool m_IsOwnedDataReady; // 0x16A
	private bool m_IsPrimeOwnedDataReady; // 0x16B

	// Properties
	public bool IsPrimeGiftSelected { get; }

	// Methods

	// RVA: 0x30A4CF4 Offset: 0x30A4CF4 VA: 0x30A4CF4
	public bool get_IsPrimeGiftSelected() { }

	// RVA: 0x30A4D54 Offset: 0x30A4D54 VA: 0x30A4D54
	public static ResourceID GetResourceID() { }

	// RVA: 0x30A4E00 Offset: 0x30A4E00 VA: 0x30A4E00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30A54B4 Offset: 0x30A54B4 VA: 0x30A54B4
	private void OnSendBtnClick() { }

	// RVA: 0x30A5B2C Offset: 0x30A5B2C VA: 0x30A5B2C
	private void OnGiftItemSelected(uint id, int value1) { }

	// RVA: 0x30A5FAC Offset: 0x30A5FAC VA: 0x30A5FAC
	private void OnGiftFriendSelected(FriendInfo ctx) { }

	// RVA: 0x30A6090 Offset: 0x30A6090 VA: 0x30A6090
	private void RefreshFriendList(FriendInfo info) { }

	// RVA: 0x30A5D38 Offset: 0x30A5D38 VA: 0x30A5D38
	private void RefreshFriendInfoIsPrimeGift() { }

	// RVA: 0x30A6548 Offset: 0x30A6548 VA: 0x30A6548
	private void RefreshSendBtnView() { }

	// RVA: 0x30A62E0 Offset: 0x30A62E0 VA: 0x30A62E0
	private void RequestWishListAndOwnedData() { }

	// RVA: 0x30A67D4 Offset: 0x30A67D4 VA: 0x30A67D4
	private void RefreshAllItemIntimacyVaule() { }

	// RVA: 0x30A6898 Offset: 0x30A6898 VA: 0x30A6898
	public GiftItem GetSelectedItem() { }

	// RVA: 0x30A5BE8 Offset: 0x30A5BE8 VA: 0x30A5BE8
	private void RefreshItemView(uint commodityID) { }

	// RVA: 0x30A69B0 Offset: 0x30A69B0 VA: 0x30A69B0
	private void OnCloseBtnClick() { }

	// RVA: 0x30A6A14 Offset: 0x30A6A14 VA: 0x30A6A14 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30A6BFC Offset: 0x30A6BFC VA: 0x30A6BFC
	private void RefreshAllGiftItem() { }

	// RVA: 0x30A6D78 Offset: 0x30A6D78 VA: 0x30A6D78
	private void RefreshDataListView(List<GiftItem> giftItemList, List<PrimeStoreItemDesc> primeGiftItemList) { }

	// RVA: 0x30A75E4 Offset: 0x30A75E4 VA: 0x30A75E4
	private void RemoveOwnedGiftItem(List<GiftItem> giftItemList) { }

	// RVA: 0x30A771C Offset: 0x30A771C VA: 0x30A771C
	private void RemoveOwnedOrSoldOutPrimeGiftItem(List<PrimeStoreItemDesc> primeGiftItemList) { }

	// RVA: 0x30A78A0 Offset: 0x30A78A0 VA: 0x30A78A0
	private int SortPrimeStoreItem(PrimeStoreItemDesc x, PrimeStoreItemDesc y) { }

	// RVA: 0x30A79D0 Offset: 0x30A79D0 VA: 0x30A79D0
	private int SortWishListItemData(UIFastSendGiftItemData x, UIFastSendGiftItemData y) { }

	// RVA: 0x30A7B30 Offset: 0x30A7B30 VA: 0x30A7B30
	private void RefreshTeamMateInfo() { }

	// RVA: 0x30A80A4 Offset: 0x30A80A4 VA: 0x30A80A4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30A8190 Offset: 0x30A8190 VA: 0x30A8190 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30A8784 Offset: 0x30A8784 VA: 0x30A8784 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x30A8930 Offset: 0x30A8930 VA: 0x30A8930 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x30A89A0 Offset: 0x30A89A0 VA: 0x30A89A0
	public void SetTeamMatesData(List<FriendInfo> teamMatesList) { }

	// RVA: 0x30A8A7C Offset: 0x30A8A7C VA: 0x30A8A7C
	public void SetGiftSendSouce(EGiftSendSource source) { }

	// RVA: 0x30A8AE4 Offset: 0x30A8AE4 VA: 0x30A8AE4
	public void IsIngame(bool isInGame = false) { }

	// RVA: 0x30A8B4C Offset: 0x30A8B4C VA: 0x30A8B4C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x30A83E8 Offset: 0x30A83E8 VA: 0x30A83E8
	private void CheckIsGiftStoreDataReady() { }

	// RVA: 0x30A8C1C Offset: 0x30A8C1C VA: 0x30A8C1C
	private void OnGiftStoreDataReady() { }

	// RVA: 0x30A8644 Offset: 0x30A8644 VA: 0x30A8644
	private void OnWishListReady(ulong accountID) { }

	// RVA: 0x30A84F4 Offset: 0x30A84F4 VA: 0x30A84F4
	private void OnOwnedGiftListReady(bool isPrime, ulong accountID) { }

	// RVA: 0x30A8CD0 Offset: 0x30A8CD0 VA: 0x30A8CD0
	private void CheckIsWishListDataAndOwnedDataReady() { }

	// RVA: 0x30A6718 Offset: 0x30A6718 VA: 0x30A6718
	private void OnWishListDataAndOwnedDataReady() { }

	// RVA: 0x30A8D88 Offset: 0x30A8D88 VA: 0x30A8D88
	public void .ctor() { }

	// RVA: 0x30A8E78 Offset: 0x30A8E78 VA: 0x30A8E78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30A8E80 Offset: 0x30A8E80 VA: 0x30A8E80
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x30A8E88 Offset: 0x30A8E88 VA: 0x30A8E88
	public void <>iFixBaseProxy_OnUIClose() { }
}
