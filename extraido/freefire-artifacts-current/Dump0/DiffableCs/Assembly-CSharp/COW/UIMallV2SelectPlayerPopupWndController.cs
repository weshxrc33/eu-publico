// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2SelectPlayerPopupWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 17729
{

	// Fields
	private const int GETFRIENDSLIST = 1;
	private const int GETFRIENDSPRESENCE = 2;
	private UIMallV2SelectPlayerPopupWndView m_View; // 0xF0
	private UIModelClan m_ModelClan; // 0xF8
	private UIModelFriends m_ModelFriends; // 0x100
	private UIModelGift m_ModelGift; // 0x108
	private List<FriendInfo> m_FriendsList; // 0x110
	private List<FriendInfo> m_ClanFriendsList; // 0x118
	private EGiftStore_BuddyType m_FriendType; // 0x120
	private FriendInfo m_SelectFriendInfo; // 0x128
	private int m_GetClanFriendNtfState; // 0x130
	private EGiftStore_BuddyType m_LobbySelectFriendType; // 0x134
	private bool m_Prime; // 0x138

	// Methods

	// RVA: 0x24068F8 Offset: 0x24068F8 VA: 0x24068F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x24069AC Offset: 0x24069AC VA: 0x24069AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2407024 Offset: 0x2407024 VA: 0x2407024 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2407238 Offset: 0x2407238 VA: 0x2407238 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2407090 Offset: 0x2407090 VA: 0x2407090
	private void RefreshScrollViewSize() { }

	// RVA: 0x2407298 Offset: 0x2407298 VA: 0x2407298
	public void SetSelectFriendInfo(FriendInfo info, bool isPrimeGift) { }

	// RVA: 0x2407514 Offset: 0x2407514 VA: 0x2407514
	private void OnFriendSelected(FriendInfo ctx) { }

	// RVA: 0x240733C Offset: 0x240733C VA: 0x240733C
	private void RefreshFriendList(FriendInfo info, bool isSelected) { }

	// RVA: 0x2406F6C Offset: 0x2406F6C VA: 0x2406F6C
	private void GetFriendDataList() { }

	// RVA: 0x24076D4 Offset: 0x24076D4 VA: 0x24076D4 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x24077B4 Offset: 0x24077B4 VA: 0x24077B4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x24075C4 Offset: 0x24075C4 VA: 0x24075C4
	private void OnCloseSelectFriendPanelBtnClick() { }

	// RVA: 0x2407824 Offset: 0x2407824 VA: 0x2407824
	private void OnFriendBtnClick() { }

	// RVA: 0x2407A84 Offset: 0x2407A84 VA: 0x2407A84
	private void OnClanFriendBtnClick() { }

	// RVA: 0x24078C4 Offset: 0x24078C4 VA: 0x24078C4
	private void RefreshFriendListView() { }

	// RVA: 0x2407B24 Offset: 0x2407B24 VA: 0x2407B24
	private void RefreshViewData(List<FriendInfo> dataList, bool needResort = true) { }

	// RVA: 0x2407CA4 Offset: 0x2407CA4 VA: 0x2407CA4
	private int SortFriendsBySelected(FriendInfo a, FriendInfo b) { }

	// RVA: 0x2407D6C Offset: 0x2407D6C VA: 0x2407D6C
	private int SortFriendsByIntimacyValue(FriendInfo a, FriendInfo b) { }

	// RVA: 0x2407E6C Offset: 0x2407E6C VA: 0x2407E6C Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2407F28 Offset: 0x2407F28 VA: 0x2407F28 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2408420 Offset: 0x2408420 VA: 0x2408420
	private void CreateFriendInfo(FriendInfo friendInfo, EGiftStore_BuddyType buddyType, List<FriendInfo> list, bool isPrime = false) { }

	// RVA: 0x2408830 Offset: 0x2408830 VA: 0x2408830
	private void OnSearchBtnClick() { }

	// RVA: 0x24089D8 Offset: 0x24089D8 VA: 0x24089D8
	private void OnCancelSearchBtnClick() { }

	// RVA: 0x24088E0 Offset: 0x24088E0 VA: 0x24088E0
	private void OnSearch() { }

	// RVA: 0x2408AD4 Offset: 0x2408AD4 VA: 0x2408AD4
	private void OnRefreshBtnClick() { }

	// RVA: 0x2408BF8 Offset: 0x2408BF8 VA: 0x2408BF8
	public void .ctor() { }

	// RVA: 0x2408CA8 Offset: 0x2408CA8 VA: 0x2408CA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2408CB0 Offset: 0x2408CB0 VA: 0x2408CB0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2408CB8 Offset: 0x2408CB8 VA: 0x2408CB8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 17728
{

	// Fields
	public FriendInfo friendInfo; // 0x10
	public EGiftStore_BuddyType buddyType; // 0x18

	// Methods

	// RVA: 0x2408828 Offset: 0x2408828 VA: 0x2408828
	public void .ctor() { }

	// RVA: 0x2408CC0 Offset: 0x2408CC0 VA: 0x2408CC0
	internal bool <CreateFriendInfo>b__0(FriendInfo temp) { }

	// RVA: 0x2408CF0 Offset: 0x2408CF0 VA: 0x2408CF0
	internal bool <CreateFriendInfo>b__1(FriendInfo temp) { }
}
