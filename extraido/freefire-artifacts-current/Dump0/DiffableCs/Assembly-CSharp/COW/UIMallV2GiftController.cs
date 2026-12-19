// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2GiftController : UIPreviewNavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 17703
{

	// Fields
	private UIMallV2GiftView m_View; // 0x150
	private UIModelClan m_ModelClan; // 0x158
	private UIModelFriends m_ModelFriends; // 0x160
	private UIModelGift m_ModelGift; // 0x168
	private UIModelUser m_ModelUser; // 0x170
	private List<FriendInfo> m_FriendsList; // 0x178
	private List<FriendInfo> m_ClanFriendsList; // 0x180
	private EGiftStore_BuddyType m_FriendType; // 0x188
	private EGiftSendSource m_GiftSource; // 0x18C
	private Dictionary<uint, bool> m_AllSelectStateDict; // 0x190
	private GiftItem m_SelectedGift; // 0x198
	private UINavigationData m_LastNavigationData; // 0x1A0
	private bool m_IsSelectMax; // 0x1A8
	private string m_ReceiversName; // 0x1B0
	private int m_GetFriendNtfState; // 0x1B8
	private int m_GetClanFriendNtfState; // 0x1BC
	private const int GETFRIENDSLIST = 1;
	private const int GETFRIENDSPRESENCE = 2;
	private EGiftStore_BuddyType m_LobbySelectFriendType; // 0x1C0
	private bool m_Prime; // 0x1C4
	private bool m_lastPrimeState; // 0x1C5
	protected int m_Count; // 0x1C8
	protected int m_MaxCount; // 0x1CC

	// Properties
	protected int ItemCount { get; set; }

	// Methods

	// RVA: 0x23E1DD0 Offset: 0x23E1DD0 VA: 0x23E1DD0
	protected int get_ItemCount() { }

	// RVA: 0x23E1E30 Offset: 0x23E1E30 VA: 0x23E1E30
	protected void set_ItemCount(int value) { }

	// RVA: 0x23E25A4 Offset: 0x23E25A4 VA: 0x23E25A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x23E2650 Offset: 0x23E2650 VA: 0x23E2650 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23E2D74 Offset: 0x23E2D74 VA: 0x23E2D74
	private void OnUpdateBuyVoucher() { }

	// RVA: 0x23E2E34 Offset: 0x23E2E34 VA: 0x23E2E34
	private void InitNavigationData(UINavigationData navigationData) { }

	// RVA: 0x23E3450 Offset: 0x23E3450 VA: 0x23E3450 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x23E3174 Offset: 0x23E3174 VA: 0x23E3174
	public void SetGiftViewData() { }

	// RVA: 0x23E3754 Offset: 0x23E3754 VA: 0x23E3754
	private void OnFriendSelected(FriendInfo ctx) { }

	// RVA: 0x23E37D0 Offset: 0x23E37D0 VA: 0x23E37D0
	private void RefreshFriendList(FriendInfo info, bool isSelected) { }

	// RVA: 0x23E369C Offset: 0x23E369C VA: 0x23E369C
	private void GetFriendDataList() { }

	// RVA: 0x23E3C88 Offset: 0x23E3C88 VA: 0x23E3C88
	private int GetSelectNum() { }

	// RVA: 0x23E3D88 Offset: 0x23E3D88 VA: 0x23E3D88 Slot: 119
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x23E3E68 Offset: 0x23E3E68 VA: 0x23E3E68 Slot: 120
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x23E3ED8 Offset: 0x23E3ED8 VA: 0x23E3ED8
	private void OnFriendBtnClick() { }

	// RVA: 0x23E4100 Offset: 0x23E4100 VA: 0x23E4100
	private void OnClanFriendBtnClick() { }

	// RVA: 0x23E3F40 Offset: 0x23E3F40 VA: 0x23E3F40
	private void RefreshFriendListView() { }

	// RVA: 0x23E4168 Offset: 0x23E4168 VA: 0x23E4168
	private void RefreshViewData(List<FriendInfo> dataList, bool needResort = true) { }

	// RVA: 0x23E42CC Offset: 0x23E42CC VA: 0x23E42CC
	private int SortFriendsAfterSelected(FriendInfo a, FriendInfo b) { }

	// RVA: 0x23E4380 Offset: 0x23E4380 VA: 0x23E4380
	private void OnNextBtnClick() { }

	// RVA: 0x23E47E8 Offset: 0x23E47E8 VA: 0x23E47E8 Slot: 122
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x23E48D4 Offset: 0x23E48D4 VA: 0x23E48D4 Slot: 121
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x23E4EE4 Offset: 0x23E4EE4 VA: 0x23E4EE4
	private void CreateFriendInfo(FriendInfo friendInfo, EGiftStore_BuddyType buddyType, List<FriendInfo> list, bool isPrime = false) { }

	// RVA: 0x23E52A4 Offset: 0x23E52A4 VA: 0x23E52A4
	private void OnCancelSearchBtnClick() { }

	// RVA: 0x23E5350 Offset: 0x23E5350 VA: 0x23E5350
	private void OnSearchBtnClick() { }

	// RVA: 0x23E5448 Offset: 0x23E5448 VA: 0x23E5448
	private void OnRuleBtnClick() { }

	// RVA: 0x23E34E4 Offset: 0x23E34E4 VA: 0x23E34E4
	protected void CanShowModifyCountContainer() { }

	// RVA: 0x23E6084 Offset: 0x23E6084 VA: 0x23E6084
	protected void EnableInput(bool enable) { }

	// RVA: 0x23E6378 Offset: 0x23E6378 VA: 0x23E6378
	private void RefreshCountInput() { }

	// RVA: 0x23E644C Offset: 0x23E644C VA: 0x23E644C
	private void OnCountInputSubmit() { }

	// RVA: 0x23E666C Offset: 0x23E666C VA: 0x23E666C
	private void OnCountInputChanged() { }

	// RVA: 0x23E6774 Offset: 0x23E6774 VA: 0x23E6774
	protected void OnPlusBtnClick() { }

	// RVA: 0x23E698C Offset: 0x23E698C VA: 0x23E698C
	protected void OnMinsBtnClick() { }

	// RVA: 0x23E6A88 Offset: 0x23E6A88 VA: 0x23E6A88
	private void OnAddTenBtnClick() { }

	// RVA: 0x23E2020 Offset: 0x23E2020 VA: 0x23E2020
	private void RefreshSelectNum() { }

	// RVA: 0x23E6C68 Offset: 0x23E6C68 VA: 0x23E6C68
	private void SetVoucherVisual() { }

	// RVA: 0x23E7458 Offset: 0x23E7458 VA: 0x23E7458 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x23E74BC Offset: 0x23E74BC VA: 0x23E74BC Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x23E7524 Offset: 0x23E7524 VA: 0x23E7524 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x23E7584 Offset: 0x23E7584 VA: 0x23E7584
	public GiftItem GetSelectedItem() { }

	// RVA: 0x23E75E4 Offset: 0x23E75E4 VA: 0x23E75E4
	public uint GetSelectedItemCount() { }

	// RVA: 0x23E1ED0 Offset: 0x23E1ED0 VA: 0x23E1ED0
	private void UpdateSelectedItemCount() { }

	// RVA: 0x23E7680 Offset: 0x23E7680 VA: 0x23E7680
	public void .ctor() { }

	// RVA: 0x23E776C Offset: 0x23E776C VA: 0x23E776C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23E7774 Offset: 0x23E7774 VA: 0x23E7774
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x23E777C Offset: 0x23E777C VA: 0x23E777C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 17702
{

	// Fields
	public EGiftStore_BuddyType buddyType; // 0x10
	public FriendInfo friendInfo; // 0x18

	// Methods

	// RVA: 0x23E529C Offset: 0x23E529C VA: 0x23E529C
	public void .ctor() { }

	// RVA: 0x23E7784 Offset: 0x23E7784 VA: 0x23E7784
	internal bool <CreateFriendInfo>b__0(FriendInfo temp) { }
}
