// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2SendGiftPopupWndController : UIPopupWindowController, IVoucher, IUIModelDataChangeObserver // TypeDefIndex: 17730
{

	// Fields
	private const string DEFAULT_MESSAGE_KEY = "T_28_L_E_THE_JAM_DESC";
	private UIMallV2SendGiftPopupWndView m_View; // 0xF0
	private UIModelGift m_ModelGift; // 0xF8
	private UIModelMall m_ModelMall; // 0x100
	private UIModelClan m_ModelClan; // 0x108
	private UIModelFriends m_ModelFriends; // 0x110
	private UIModelUser m_ModelUser; // 0x118
	private GiftItem m_SelectedGift; // 0x120
	private CSSharedItemData m_GiftItemData; // 0x128
	private EGiftSendSource m_GiftSource; // 0x130
	private FriendInfo m_SelectedFriend; // 0x138
	private UIMallV2IntimacyProfileInfoController m_IntimacyProfileController; // 0x140
	private UIStandardItemMAXBController m_StandardItemController; // 0x148
	private bool m_IsPrime; // 0x150
	private string m_CurrentString; // 0x158
	private bool m_IsMessageInputHidden; // 0x160
	private bool m_WaitingClanMembersForMessageInput; // 0x161
	private int m_Count; // 0x164
	private int m_MaxCount; // 0x168
	private int m_MaxStoreCount; // 0x16C
	private VoucherData m_VoucherData; // 0x170
	private UIMallVoucherV2Controller m_VoucherCtrl; // 0x178
	private uint m_CoinsPrice; // 0x180
	private uint m_GemsPrice; // 0x184
	private uint m_TrueShowPrice; // 0x188
	private bool m_InputExceedNotify; // 0x18C
	private bool m_CanShowModifyContainer; // 0x18D
	private bool m_CanOverflow; // 0x18E

	// Properties
	private int ItemCount { get; set; }

	// Methods

	// RVA: 0x2408D3C Offset: 0x2408D3C VA: 0x2408D3C
	private int get_ItemCount() { }

	// RVA: 0x2408D9C Offset: 0x2408D9C VA: 0x2408D9C
	private void set_ItemCount(int value) { }

	// RVA: 0x2409B34 Offset: 0x2409B34 VA: 0x2409B34
	public static ResourceID GetResourceID() { }

	// RVA: 0x2409BE8 Offset: 0x2409BE8 VA: 0x2409BE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x240A7B8 Offset: 0x240A7B8 VA: 0x240A7B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x240A820 Offset: 0x240A820 VA: 0x240A820
	public void SetData(GiftItem giftItem, FriendInfo friendInfo, bool isPrime, EGiftSendSource giftSource = 5) { }

	// RVA: 0x240BF18 Offset: 0x240BF18 VA: 0x240BF18
	private void OnInputChange() { }

	// RVA: 0x240BD80 Offset: 0x240BD80 VA: 0x240BD80
	private void RefreshMessageInputVisibility() { }

	// RVA: 0x240BFC8 Offset: 0x240BFC8 VA: 0x240BFC8
	private bool ShouldHideStrangerMessage() { }

	// RVA: 0x240C0D0 Offset: 0x240C0D0 VA: 0x240C0D0
	private void SetMessageInputVisible(bool visible) { }

	// RVA: 0x240C330 Offset: 0x240C330 VA: 0x240C330
	private void OnClanMemberListReadyForMessageInput() { }

	// RVA: 0x240C400 Offset: 0x240C400 VA: 0x240C400
	public void OnCloseBtnClick() { }

	// RVA: 0x240C550 Offset: 0x240C550 VA: 0x240C550
	private void OnGemsPurchaseBtnClick() { }

	// RVA: 0x240C9D0 Offset: 0x240C9D0 VA: 0x240C9D0
	private void OnGoldPurchaseBtnClick() { }

	// RVA: 0x240CAEC Offset: 0x240CAEC VA: 0x240CAEC
	private void OnPlusBtnClick() { }

	// RVA: 0x240CD28 Offset: 0x240CD28 VA: 0x240CD28
	private void OnMinsBtnClick() { }

	// RVA: 0x24096D4 Offset: 0x24096D4 VA: 0x24096D4
	private void SetPriceLabelText() { }

	// RVA: 0x24099A8 Offset: 0x24099A8 VA: 0x24099A8
	private void RefreshVoucherCtrlTotalPrice() { }

	// RVA: 0x240CE34 Offset: 0x240CE34 VA: 0x240CE34
	private uint GetVoucherID() { }

	// RVA: 0x240A4D8 Offset: 0x240A4D8 VA: 0x240A4D8
	private void SetMaxCount(int maxCount, int maxSotreCount = 0) { }

	// RVA: 0x240B5E4 Offset: 0x240B5E4 VA: 0x240B5E4
	private void SetMaxPurchaseCount(uint limited_purchase_times, uint purchase_times, int affordNum = -253045296) { }

	// RVA: 0x240B390 Offset: 0x240B390 VA: 0x240B390
	private void ShowLimitedPurchase(uint limited_purchase_times, uint purchase_times) { }

	// RVA: 0x240B810 Offset: 0x240B810 VA: 0x240B810
	private void ShowModifyCountContainer() { }

	// RVA: 0x240AFFC Offset: 0x240AFFC VA: 0x240AFFC
	private void ShowVoucherContainer() { }

	// RVA: 0x240CEAC Offset: 0x240CEAC VA: 0x240CEAC Slot: 78
	public UIVoucherController OpenVoucherController(Transform parent) { }

	// RVA: 0x240D01C Offset: 0x240D01C VA: 0x240D01C Slot: 80
	public UIVoucherItemController OpenVoucherItemController(Transform parent) { }

	// RVA: 0x240D0FC Offset: 0x240D0FC VA: 0x240D0FC Slot: 79
	public void OnVoucherItemClick(object[] data) { }

	// RVA: 0x2409198 Offset: 0x2409198 VA: 0x2409198
	private void SetBeforeVoucherLabel() { }

	// RVA: 0x240D2C8 Offset: 0x240D2C8 VA: 0x240D2C8
	private void ShowVoucherEffect() { }

	// RVA: 0x240B884 Offset: 0x240B884 VA: 0x240B884
	private void InitItemInfo(BaseItemInfo baseItemInfo) { }

	// RVA: 0x240B754 Offset: 0x240B754 VA: 0x240B754
	private bool CanShowModifyCountContainer(uint awardTime, uint limited_purchase_times) { }

	// RVA: 0x240BA90 Offset: 0x240BA90 VA: 0x240BA90
	private void EnableInput(bool enable) { }

	// RVA: 0x240D428 Offset: 0x240D428 VA: 0x240D428
	private void OnCountInputSubmit() { }

	// RVA: 0x240D664 Offset: 0x240D664 VA: 0x240D664
	private void RefreshCountInput() { }

	// RVA: 0x240D738 Offset: 0x240D738 VA: 0x240D738
	private void OnCountInputChanged() { }

	// RVA: 0x240C5B4 Offset: 0x240C5B4 VA: 0x240C5B4
	private void SendItem(EInventory.CurrencyType currency) { }

	// RVA: 0x240AD18 Offset: 0x240AD18 VA: 0x240AD18
	private void SetPriceData() { }

	// RVA: 0x240D968 Offset: 0x240D968 VA: 0x240D968 Slot: 82
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x240DA24 Offset: 0x240DA24 VA: 0x240DA24 Slot: 81
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x240DF48 Offset: 0x240DF48 VA: 0x240DF48
	public void .ctor() { }

	// RVA: 0x240DFC4 Offset: 0x240DFC4 VA: 0x240DFC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x240DFCC Offset: 0x240DFCC VA: 0x240DFCC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
