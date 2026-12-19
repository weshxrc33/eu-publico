// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFriendController : UINavigationController, IUIModelDataChangeObserver, IEasyList, ITipsDelegate // TypeDefIndex: 20488
{

	// Fields
	private UIFriendView m_View; // 0x128
	private UIRelationshipController m_RelationShipController; // 0x130
	private UIModelShare m_ModelShare; // 0x138
	private UIModelFriends m_ModelFriends; // 0x140
	private UIModelEvoPass m_ModelEvoPass; // 0x148
	private UIModelLocation m_ModelLocalization; // 0x150
	private List<StandardTabItemViewData> m_TabDataList; // 0x158
	private UIStandardTabController m_TabCtrl; // 0x160
	private UIAddFriendController m_AddFriendController; // 0x168
	private const int TopAnchor_FriendList = -7;
	private const int TopAnchor_RecommandList = -75;
	private uint m_DelayCallClanIcon; // 0x170
	private bool m_IsFirstOpen; // 0x174
	private string m_PreNavigation; // 0x178
	private int m_scrollWidth; // 0x180
	private bool m_IsNotifiedWhileInactive; // 0x184
	private bool m_IsShowClanIcon; // 0x185
	private EFriendTabType m_CurrentType; // 0x188
	private UIFriendController.ESearchBtnState m_SearchBtnState; // 0x18C
	private UIFriendController.EFriendSearchType m_SearchType; // 0x190
	private bool m_IsSearchingStranger; // 0x194
	private string m_PendingSearchText; // 0x198
	private List<FriendAccountInfo> m_ExactSearchResults; // 0x1A0
	private List<FriendAccountInfo> m_FuzzySearchResults; // 0x1A8
	private List<FriendAccountInfo> m_MergedSearchResults; // 0x1B0
	private bool m_ExactSearchCompleted; // 0x1B8
	private bool m_FuzzySearchCompleted; // 0x1B9

	// Properties
	private bool IsNotifiedWhileInactive { get; set; }
	public UIFriendController.EFriendSearchType SearchType { get; }
	public EFriendTabType CurrentTabType { get; set; }

	// Methods

	// RVA: 0x30BBAB8 Offset: 0x30BBAB8 VA: 0x30BBAB8
	private bool get_IsNotifiedWhileInactive() { }

	// RVA: 0x30BBB38 Offset: 0x30BBB38 VA: 0x30BBB38
	private void set_IsNotifiedWhileInactive(bool value) { }

	// RVA: 0x30BBBA0 Offset: 0x30BBBA0 VA: 0x30BBBA0
	public UIFriendController.EFriendSearchType get_SearchType() { }

	// RVA: 0x30BBC00 Offset: 0x30BBC00 VA: 0x30BBC00
	public EFriendTabType get_CurrentTabType() { }

	// RVA: 0x30BBC60 Offset: 0x30BBC60 VA: 0x30BBC60
	private void set_CurrentTabType(EFriendTabType value) { }

	// RVA: 0x30BC234 Offset: 0x30BC234 VA: 0x30BC234
	public static ResourceID GetResourceID() { }

	// RVA: 0x30BC2E0 Offset: 0x30BC2E0 VA: 0x30BC2E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30BD7F0 Offset: 0x30BD7F0 VA: 0x30BD7F0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x30BD904 Offset: 0x30BD904 VA: 0x30BD904 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x30BD734 Offset: 0x30BD734 VA: 0x30BD734
	private void RefreshHint() { }

	// RVA: 0x30BD9D0 Offset: 0x30BD9D0 VA: 0x30BD9D0 Slot: 81
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x30BDA4C Offset: 0x30BDA4C VA: 0x30BDA4C
	private bool CanTabClick() { }

	// RVA: 0x30BCDB0 Offset: 0x30BCDB0 VA: 0x30BCDB0
	private void InitToggles() { }

	// RVA: 0x30BDBFC Offset: 0x30BDBFC VA: 0x30BDBFC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x30BEAB0 Offset: 0x30BEAB0 VA: 0x30BEAB0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x30BE088 Offset: 0x30BE088 VA: 0x30BE088
	private void OpenWndByFriendWndType(uint friendWnd) { }

	// RVA: 0x30BD470 Offset: 0x30BD470 VA: 0x30BD470
	private void RefreshPlatformIcon() { }

	// RVA: 0x30BD570 Offset: 0x30BD570 VA: 0x30BD570
	private void RefreshInviteBtnGroup() { }

	// RVA: 0x30BBE2C Offset: 0x30BBE2C VA: 0x30BBE2C
	private void UpdateShareUI() { }

	// RVA: 0x30BECF8 Offset: 0x30BECF8 VA: 0x30BECF8
	private void OnSelectFriend() { }

	// RVA: 0x30BFCAC Offset: 0x30BFCAC VA: 0x30BFCAC
	private void OnSelectShowRelationship() { }

	// RVA: 0x30BFF94 Offset: 0x30BFF94 VA: 0x30BFF94
	private void OnSelectPlatformFriend() { }

	// RVA: 0x30C01F8 Offset: 0x30C01F8 VA: 0x30C01F8
	private void OnSelectAddFriend() { }

	// RVA: 0x30BDF38 Offset: 0x30BDF38 VA: 0x30BDF38
	private void SelectTab(EFriendTabType type) { }

	// RVA: 0x30BEF68 Offset: 0x30BEF68 VA: 0x30BEF68
	private void RefreshList(List<FriendAccountInfo> accountList, bool keep_page = false) { }

	// RVA: 0x30BF2A4 Offset: 0x30BF2A4 VA: 0x30BF2A4
	private void RefreshViewInfo() { }

	// RVA: 0x30C0D8C Offset: 0x30C0D8C VA: 0x30C0D8C
	private void RefreshFriendListEmptyAction(int totalCnt, EFriendTabType tabType) { }

	// RVA: 0x30C1478 Offset: 0x30C1478 VA: 0x30C1478 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30C1530 Offset: 0x30C1530 VA: 0x30C1530 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30C23D8 Offset: 0x30C23D8 VA: 0x30C23D8
	private void OnRemoveFriendsBtnClick() { }

	// RVA: 0x30C2570 Offset: 0x30C2570 VA: 0x30C2570
	private void OnOtherClick() { }

	// RVA: 0x30C2880 Offset: 0x30C2880 VA: 0x30C2880
	private void OnCopyLink() { }

	// RVA: 0x30C2B10 Offset: 0x30C2B10 VA: 0x30C2B10
	private void OnInviteClick() { }

	// RVA: 0x30C2C08 Offset: 0x30C2C08 VA: 0x30C2C08
	private void OnLineClick() { }

	// RVA: 0x30C2F8C Offset: 0x30C2F8C VA: 0x30C2F8C
	private void OnWhatsAppClick() { }

	// RVA: 0x30C3310 Offset: 0x30C3310 VA: 0x30C3310
	private void OnInstagramClick() { }

	// RVA: 0x30C3694 Offset: 0x30C3694 VA: 0x30C3694 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x30C383C Offset: 0x30C383C VA: 0x30C383C Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x30C38AC Offset: 0x30C38AC VA: 0x30C38AC
	private void OnAddFriendsBtnClicked() { }

	// RVA: 0x30C3AE4 Offset: 0x30C3AE4 VA: 0x30C3AE4
	private void OnBlackListBtnClicked() { }

	// RVA: 0x30C3C7C Offset: 0x30C3C7C VA: 0x30C3C7C
	private void OnNearbySearchBtnClick() { }

	// RVA: 0x30C3E90 Offset: 0x30C3E90 VA: 0x30C3E90
	private void HandleFirstTimeNearbySearch(string guideKey) { }

	// RVA: 0x30C4144 Offset: 0x30C4144 VA: 0x30C4144
	private void HandleNonFirstTimeNearbySearch() { }

	// RVA: 0x30C4244 Offset: 0x30C4244 VA: 0x30C4244
	private void RequestGPSPermissionFromOS() { }

	// RVA: 0x30C4344 Offset: 0x30C4344 VA: 0x30C4344
	private void OpenNearbySearchWindow() { }

	// RVA: 0x30C448C Offset: 0x30C448C VA: 0x30C448C
	private void OnSearchFriendBtnClicked() { }

	// RVA: 0x30C4E84 Offset: 0x30C4E84 VA: 0x30C4E84
	private void OnSearchInputGetFocus() { }

	// RVA: 0x30C4F38 Offset: 0x30C4F38 VA: 0x30C4F38
	public bool IsShowRecommandList() { }

	// RVA: 0x30C4B14 Offset: 0x30C4B14 VA: 0x30C4B14
	private void SearchPlayer() { }

	// RVA: 0x30C1C98 Offset: 0x30C1C98 VA: 0x30C1C98
	private void ShowStrangerSearchResult() { }

	// RVA: 0x30C4FA8 Offset: 0x30C4FA8 VA: 0x30C4FA8
	private void RefreshStrangerSearchResultPresence() { }

	// RVA: 0x30C4A0C Offset: 0x30C4A0C VA: 0x30C4A0C
	private void ClearStrangerSearchState() { }

	// RVA: 0x30BE2F8 Offset: 0x30BE2F8 VA: 0x30BE2F8
	private void SetClanIconCarousel() { }

	// RVA: 0x30C09BC Offset: 0x30C09BC VA: 0x30C09BC
	private List<FriendAccountInfoData> GetFriendAccountInfoData(List<FriendAccountInfo> list) { }

	// RVA: 0x30C5080 Offset: 0x30C5080 VA: 0x30C5080
	private int CompareFriendForDisplay(FriendAccountInfoData a, FriendAccountInfoData b) { }

	// RVA: 0x30C538C Offset: 0x30C538C VA: 0x30C538C
	public EBriefBoxDetail_FriendTab GetBriefBoxDetail() { }

	// RVA: 0x30BE4EC Offset: 0x30BE4EC VA: 0x30BE4EC
	private void CheckAndShowNearbySearchGuide1() { }

	// RVA: 0x30C04F8 Offset: 0x30C04F8 VA: 0x30C04F8
	private void CheckAndShowNearbySearchGuide2() { }

	// RVA: 0x30C541C Offset: 0x30C541C VA: 0x30C541C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x30C557C Offset: 0x30C557C VA: 0x30C557C
	private void <RefreshFriendListEmptyAction>b__58_0() { }

	[CompilerGenerated]
	// RVA: 0x30C56C8 Offset: 0x30C56C8 VA: 0x30C56C8
	private void <HandleFirstTimeNearbySearch>b__73_0() { }

	[CompilerGenerated]
	// RVA: 0x30C59B0 Offset: 0x30C59B0 VA: 0x30C59B0
	private void <HandleFirstTimeNearbySearch>b__73_1() { }

	[CompilerGenerated]
	// RVA: 0x30C5A54 Offset: 0x30C5A54 VA: 0x30C5A54
	private void <HandleNonFirstTimeNearbySearch>b__74_0(GPSManager.LocationServiceStatus result) { }

	[CompilerGenerated]
	// RVA: 0x30C5B44 Offset: 0x30C5B44 VA: 0x30C5B44
	private void <RequestGPSPermissionFromOS>b__75_0(GPSManager.LocationServiceStatus result) { }

	[CompilerGenerated]
	// RVA: 0x30C5C94 Offset: 0x30C5C94 VA: 0x30C5C94
	private void <SetClanIconCarousel>b__84_0() { }

	// RVA: 0x30C5ED8 Offset: 0x30C5ED8 VA: 0x30C5ED8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30C5EE0 Offset: 0x30C5EE0 VA: 0x30C5EE0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x30C5EE8 Offset: 0x30C5EE8 VA: 0x30C5EE8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x30C5EF0 Offset: 0x30C5EF0 VA: 0x30C5EF0
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x30C5EF8 Offset: 0x30C5EF8 VA: 0x30C5EF8
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESearchBtnState // TypeDefIndex: 20483
{

	// Fields
	public int value__; // 0x0
	public const UIFriendController.ESearchBtnState Search = 0;
	public const UIFriendController.ESearchBtnState Clear = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFriendSearchType // TypeDefIndex: 20484
{

	// Fields
	public int value__; // 0x0
	public const UIFriendController.EFriendSearchType FuzzySearch = 0;
	public const UIFriendController.EFriendSearchType PrecisiousSearch = 1;
	public const UIFriendController.EFriendSearchType Recommand = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20485
{

	// Fields
	public static readonly UIFriendController.<>c <>9; // 0x0
	public static Predicate<FriendAccountInfo> <>9__57_0; // 0x8
	public static Predicate<FriendAccountInfo> <>9__57_1; // 0x10
	public static Predicate<StandardTabItemViewData> <>9__58_2; // 0x18
	public static EventDelegate.Callback <>9__58_1; // 0x20
	public static Predicate<StandardTabItemViewData> <>9__88_0; // 0x28

	// Methods

	// RVA: 0x30C5F00 Offset: 0x30C5F00 VA: 0x30C5F00
	private static void .cctor() { }

	// RVA: 0x30C5F64 Offset: 0x30C5F64 VA: 0x30C5F64
	public void .ctor() { }

	// RVA: 0x30C5F6C Offset: 0x30C5F6C VA: 0x30C5F6C
	internal bool <RefreshViewInfo>b__57_0(FriendAccountInfo x) { }

	// RVA: 0x30C5F8C Offset: 0x30C5F8C VA: 0x30C5F8C
	internal bool <RefreshViewInfo>b__57_1(FriendAccountInfo x) { }

	// RVA: 0x30C5FAC Offset: 0x30C5FAC VA: 0x30C5FAC
	internal bool <RefreshFriendListEmptyAction>b__58_2(StandardTabItemViewData x) { }

	// RVA: 0x30C602C Offset: 0x30C602C VA: 0x30C602C
	internal void <RefreshFriendListEmptyAction>b__58_1() { }

	// RVA: 0x30C61CC Offset: 0x30C61CC VA: 0x30C61CC
	internal bool <CheckAndShowNearbySearchGuide1>b__88_0(StandardTabItemViewData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 20486
{

	// Fields
	public EFriendTabType type; // 0x10

	// Methods

	// RVA: 0x30C09B4 Offset: 0x30C09B4 VA: 0x30C09B4
	public void .ctor() { }

	// RVA: 0x30C624C Offset: 0x30C624C VA: 0x30C624C
	internal bool <SelectTab>b__0(StandardTabItemViewData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 20487
{

	// Fields
	public FriendAccountInfo x; // 0x10
	public FriendAccountInfo y; // 0x18

	// Methods

	// RVA: 0x30C5384 Offset: 0x30C5384 VA: 0x30C5384
	public void .ctor() { }

	// RVA: 0x30C62DC Offset: 0x30C62DC VA: 0x30C62DC
	internal bool <CompareFriendForDisplay>b__0(TeamMemberWithAccountInfo e) { }

	// RVA: 0x30C6314 Offset: 0x30C6314 VA: 0x30C6314
	internal bool <CompareFriendForDisplay>b__1(TeamMemberWithAccountInfo e) { }
}
