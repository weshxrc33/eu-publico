// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelWishList : UIBaseModel // TypeDefIndex: 27537
{

	// Fields
	private const string PlayerObtainTag = "PlayerObtain";
	public const uint PropID_WishListItemReady = 1;
	public const uint PropID_WishListChange = 2;
	public const uint PropID_GetAccountOutfit = 4;
	public const uint PropID_InventoryNewItemsNtf = 8;
	public const uint PropID_WishNumReady = 16;
	public const uint PropID_WishListLeaderboardReady = 32;
	private const string GetWishListLeaderboardCmd = "GetWishListLeaderboard";
	private const float WishListLeaderboardRequestCDTime = 30;
	private const bool UseWishListLeaderboardTestData = false;
	private static readonly uint[] WishListLeaderboardTestItemIds; // 0x0
	private Dictionary<ulong, List<WishListItem>> m_WishListItemListDic; // 0x20
	private Dictionary<uint, uint> m_ItemIdToBaseLevelItemIdCache; // 0x28
	private Dictionary<ulong, uint> m_WishListReuqestTimeStampDic; // 0x30
	private WishSettingDesc m_wishSettingDesc; // 0x38
	private Dictionary<ulong, List<uint>> m_WishListBriefDict; // 0x40
	private Dictionary<ulong, ulong> m_WishListBriefCoolDownDict; // 0x48
	private HashSet<uint> m_HotItemSet; // 0x50
	private Dictionary<int, List<WishListLeaderboardItem>> m_WishListLeaderboardItems; // 0x58
	private HashSet<uint> m_WishListLeaderboardHotItems; // 0x60
	private bool m_IsRequestingWishListLeaderboard; // 0x68
	private bool m_HasRequestedWishListLeaderboard; // 0x69
	private float m_WishListLeaderboardLastRequestTime; // 0x6C
	public Dictionary<int, string> m_DicBriefShowInfo; // 0x70
	public Dictionary<int, string> m_HudDicBriefShowInfo; // 0x78
	public Dictionary<int, uint> m_DicDefultBriefShowInfo; // 0x80
	public const string FIRSTBRIEFBOXOPENKEY = "FirstBriefBoxIOpenTip_Key";
	private bool m_IsFirstBriefBoxOpen; // 0x88
	private bool m_HasGetFirstBriefBoxOpenKey; // 0x89
	private bool m_IsFirstAddWishListAfterLogin; // 0x8A
	private UIModelMall m_ModelMall; // 0x90
	private UIModelUser m_ModelUser; // 0x98
	private UIModelInventory m_ModelInventory; // 0xA0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xA8
	private UIModelGroup m_ModelGroup; // 0xB0
	private UIModelNewVault m_ModelNewVault; // 0xB8
	private Dictionary<string, LanguageNumberData> m_LanguageNumberDataDic; // 0xC0
	private Dictionary<uint, uint> m_WishNumDic; // 0xC8
	private List<uint> m_NeedRequestWishNumIds; // 0xD0
	private List<uint> m_AlreadyWishNumIds; // 0xD8
	private uint[] m_ItemIdArrayTmp; // 0xE0
	private HashSet<uint> m_IsRequestingWishValueIdSet; // 0xE8
	private const uint GetItemsWishCntsMaxCnt = 50;
	private HashSet<ulong> AleadySendAccountId; // 0xF0
	private Dictionary<uint, UIModelWishList.WishListItemChangeInfo> AddWishListBackendItemCache; // 0xF8
	private Dictionary<uint, UIModelWishList.WishListItemChangeInfo> DeleteWishItemBackendItemCache; // 0x100
	private List<CSSharedItemData> m_NeedDeleteWishItems; // 0x108

	// Properties
	public bool IsFirstAddWishListAfterLogin { get; set; }
	public List<WishListItem> LocalUserWishListItemList { get; }
	private UIModelMall ModelMall { get; }
	private UIModelUser ModelUser { get; }
	private UIModelInventory ModelInventory { get; }
	private UIModelWeaponSkinUpgrader ModelWeaponSkinUpgrader { get; }
	private UIModelGroup ModelGroup { get; }
	private UIModelNewVault ModelNewVault { get; }
	public uint WishListItemsNumLimit { get; }
	public uint WishListEndTimeLimit { get; }
	private Dictionary<string, LanguageNumberData> LanguageNumberDataDic { get; }

	// Methods

	// RVA: 0x4E3B4F8 Offset: 0x4E3B4F8 VA: 0x4E3B4F8
	public bool get_IsFirstAddWishListAfterLogin() { }

	// RVA: 0x4E3B558 Offset: 0x4E3B558 VA: 0x4E3B558
	public void set_IsFirstAddWishListAfterLogin(bool value) { }

	// RVA: 0x4E3B5C0 Offset: 0x4E3B5C0 VA: 0x4E3B5C0
	public List<WishListItem> get_LocalUserWishListItemList() { }

	// RVA: 0x4E3B744 Offset: 0x4E3B744 VA: 0x4E3B744
	private UIModelMall get_ModelMall() { }

	// RVA: 0x4E3B678 Offset: 0x4E3B678 VA: 0x4E3B678
	private UIModelUser get_ModelUser() { }

	// RVA: 0x4E3B810 Offset: 0x4E3B810 VA: 0x4E3B810
	private UIModelInventory get_ModelInventory() { }

	// RVA: 0x4E3B8DC Offset: 0x4E3B8DC VA: 0x4E3B8DC
	private UIModelWeaponSkinUpgrader get_ModelWeaponSkinUpgrader() { }

	// RVA: 0x4E3B9A8 Offset: 0x4E3B9A8 VA: 0x4E3B9A8
	private UIModelGroup get_ModelGroup() { }

	// RVA: 0x4E3BA74 Offset: 0x4E3BA74 VA: 0x4E3BA74
	private UIModelNewVault get_ModelNewVault() { }

	// RVA: 0x4E3BB40 Offset: 0x4E3BB40 VA: 0x4E3BB40
	public uint get_WishListItemsNumLimit() { }

	// RVA: 0x4E3BBB0 Offset: 0x4E3BBB0 VA: 0x4E3BBB0
	public uint get_WishListEndTimeLimit() { }

	// RVA: 0x4E3BC28 Offset: 0x4E3BC28 VA: 0x4E3BC28
	private Dictionary<string, LanguageNumberData> get_LanguageNumberDataDic() { }

	// RVA: 0x4E3BF34 Offset: 0x4E3BF34 VA: 0x4E3BF34
	public void RequestWishValue(uint itemId) { }

	// RVA: 0x4E3C12C Offset: 0x4E3C12C VA: 0x4E3C12C
	public void RequestWishNum(uint[] itemIds) { }

	// RVA: 0x4E3C8C4 Offset: 0x4E3C8C4 VA: 0x4E3C8C4
	private void BatchRequestWishNumCache() { }

	// RVA: 0x4E3C67C Offset: 0x4E3C67C VA: 0x4E3C67C
	private void RequestWishNumInternal(uint[] itemIds) { }

	// RVA: 0x4E3BFC8 Offset: 0x4E3BFC8 VA: 0x4E3BFC8
	public bool CheckIsHasWishNumById(uint itemId) { }

	// RVA: 0x4E3CBF4 Offset: 0x4E3CBF4 VA: 0x4E3CBF4
	public uint GetWishNum(uint itemId) { }

	// RVA: 0x4E3CCC0 Offset: 0x4E3CCC0 VA: 0x4E3CCC0
	public LanguageNumberData GetLanguageNumberData(LocLang lang) { }

	// RVA: 0x4E3CEF0 Offset: 0x4E3CEF0 VA: 0x4E3CEF0
	public uint RefreshWishNumView(uint itemId, UILabel wishNum, GameObject hotGo, bool needSimplify = true) { }

	// RVA: 0x4E3D1D0 Offset: 0x4E3D1D0 VA: 0x4E3D1D0
	public string GetLanguageNumberStrByNum(uint num, bool needSimplify = true) { }

	// RVA: 0x4E3D4DC Offset: 0x4E3D4DC VA: 0x4E3D4DC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4E3D53C Offset: 0x4E3D53C VA: 0x4E3D53C
	public List<WishListItem> GetWishListByAccoundId(ulong accountId) { }

	// RVA: 0x4E3D820 Offset: 0x4E3D820 VA: 0x4E3D820
	public void RequestWishListItemData(ulong accoundId, HttpManager.EHttpChannel channel = 0) { }

	[IDTag(0)]
	// RVA: 0x4E3DCE0 Offset: 0x4E3DCE0 VA: 0x4E3DCE0
	public ItemStateInWishList CheckOneItemExistInLocalUserWishList(CSSharedItemData itemdata) { }

	// RVA: 0x4E3E4CC Offset: 0x4E3E4CC VA: 0x4E3E4CC
	private ItemStateInWishList CheckNotBundleOneItemExistInLocalUserWishList(CSSharedItemData itemdata) { }

	// RVA: 0x4E3EF50 Offset: 0x4E3EF50 VA: 0x4E3EF50
	private bool CheckOwnedBaseLevelItem(CSSharedItemData itemdata) { }

	// RVA: 0x4E3E8C8 Offset: 0x4E3E8C8 VA: 0x4E3E8C8
	private ItemStateInWishList CheckBundleExistInLocalUserWishList(CSSharedItemData itemdata) { }

	// RVA: 0x4E3F0D0 Offset: 0x4E3F0D0 VA: 0x4E3F0D0
	private bool IsBundlingTypeItem(CSSharedItemData itemdata) { }

	[IDTag(1)]
	// RVA: 0x4E3F160 Offset: 0x4E3F160 VA: 0x4E3F160
	public ItemStateInWishList CheckOneItemExistInLocalUserWishList(uint itemId) { }

	// RVA: 0x4E3F210 Offset: 0x4E3F210 VA: 0x4E3F210
	private WishListItem CheckItemIsExistInWishList(CSSharedItemData itemData) { }

	// RVA: 0x4E3E724 Offset: 0x4E3E724 VA: 0x4E3E724
	public bool CheckCanAddToWishList(CSSharedItemData itemdata) { }

	// RVA: 0x4E3F388 Offset: 0x4E3F388 VA: 0x4E3F388
	private bool CheckBundleCanAddToWishList(CSSharedItemData itemdata) { }

	[IDTag(1)]
	// RVA: 0x4E3C5CC Offset: 0x4E3C5CC VA: 0x4E3C5CC
	public uint GetBaseLevelItemIdByItemData(uint itemId) { }

	[IDTag(0)]
	// RVA: 0x4E3ECAC Offset: 0x4E3ECAC VA: 0x4E3ECAC
	public uint GetBaseLevelItemIdByItemData(CSSharedItemData itemdata) { }

	// RVA: 0x4E3F6A4 Offset: 0x4E3F6A4 VA: 0x4E3F6A4
	public AddItemToWishListReturnState AddItemToWishListLocalCache(uint itemId, string source) { }

	[IDTag(1)]
	// RVA: 0x4E3FEC8 Offset: 0x4E3FEC8 VA: 0x4E3FEC8
	public DeleteItemToWishListReturnState DeleteItemToWishListLocalCache(uint itemId, string source) { }

	[IDTag(0)]
	// RVA: 0x4E3FF84 Offset: 0x4E3FF84 VA: 0x4E3FF84
	public DeleteItemToWishListReturnState DeleteItemToWishListLocalCache(CSSharedItemData itemdata, string source) { }

	// RVA: 0x4E3DF68 Offset: 0x4E3DF68 VA: 0x4E3DF68
	private HashSet<uint> UnBoxedBundleOrBoxToList(CSSharedItemData itemData) { }

	[IDTag(1)]
	// RVA: 0x4E3FE04 Offset: 0x4E3FE04 VA: 0x4E3FE04
	private uint IsContainItemIdConsiderDerivedItems(Dictionary<uint, UIModelWishList.WishListItemChangeInfo> dic, uint itemId) { }

	[IDTag(0)]
	// RVA: 0x4E405E4 Offset: 0x4E405E4 VA: 0x4E405E4
	private uint IsContainItemIdConsiderDerivedItems(Dictionary<uint, UIModelWishList.WishListItemChangeInfo> dic, CSSharedItemData itemData) { }

	// RVA: 0x4E407F8 Offset: 0x4E407F8 VA: 0x4E407F8
	public string RequestBGIconInfo(int Type) { }

	// RVA: 0x4E408DC Offset: 0x4E408DC VA: 0x4E408DC
	public string GetHudItemIconName(int Type) { }

	// RVA: 0x4E409B8 Offset: 0x4E409B8 VA: 0x4E409B8
	public uint GetDefaultItemIDByPreviewType(int Type) { }

	// RVA: 0x4E40A7C Offset: 0x4E40A7C VA: 0x4E40A7C
	public List<uint> GetWishListBriefByAccountID(ulong Id) { }

	// RVA: 0x4E40B40 Offset: 0x4E40B40 VA: 0x4E40B40
	public void AddWishListBriefByAccountID(ulong id, CSGetAccountOutfitRes Data) { }

	// RVA: 0x4E410DC Offset: 0x4E410DC VA: 0x4E410DC
	public void OnInventoryNewItemsNtf(InventoryChangeMessage message) { }

	// RVA: 0x4E4138C Offset: 0x4E4138C VA: 0x4E4138C
	public void UpdateBundelStateInWishList() { }

	// RVA: 0x4E419F4 Offset: 0x4E419F4 VA: 0x4E419F4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4E41CD8 Offset: 0x4E41CD8 VA: 0x4E41CD8
	public void InitWishListSetting(LoginDescRes loginDescRes) { }

	// RVA: 0x4E3CB2C Offset: 0x4E3CB2C VA: 0x4E3CB2C
	public bool IsWishListOpen() { }

	// RVA: 0x4E3CB90 Offset: 0x4E3CB90 VA: 0x4E3CB90
	public bool IsWishListValueOpen() { }

	// RVA: 0x4E3405C Offset: 0x4E3405C VA: 0x4E3405C
	public bool IsWishListRankingOpen() { }

	// RVA: 0x4E41DC8 Offset: 0x4E41DC8 VA: 0x4E41DC8
	public uint GetWishListRankingNumber() { }

	// RVA: 0x4E3D420 Offset: 0x4E3D420 VA: 0x4E3D420
	public bool IsWishListLeaderboardHotItem(uint itemId) { }

	// RVA: 0x4E41E38 Offset: 0x4E41E38 VA: 0x4E41E38
	public List<WishListLeaderboardItem> GetWishListLeaderboardItems(WishListLeaderboardPeriod period) { }

	// RVA: 0x4E420EC Offset: 0x4E420EC VA: 0x4E420EC
	public void RequestWishListLeaderboard(bool force = false) { }

	// RVA: 0x4E42364 Offset: 0x4E42364 VA: 0x4E42364
	private bool IsWishListLeaderboardRequestInCD() { }

	// RVA: 0x4E42484 Offset: 0x4E42484 VA: 0x4E42484
	public void RefreshWishListLeaderboardChannelInfo() { }

	// RVA: 0x4E3D14C Offset: 0x4E3D14C VA: 0x4E3D14C
	private void TryRequestWishListLeaderboardForHotItem() { }

	[IDTag(1)]
	// RVA: 0x4E42644 Offset: 0x4E42644 VA: 0x4E42644
	private void SetWishListLeaderboardData(CSGetWishListLeaderboardRes data) { }

	// RVA: 0x4E42EE8 Offset: 0x4E42EE8 VA: 0x4E42EE8
	private CSGetWishListLeaderboardRes CreateWishListLeaderboardTestData() { }

	// RVA: 0x4E42FB0 Offset: 0x4E42FB0 VA: 0x4E42FB0
	private void AddWishListLeaderboardTestItems(List<CSWishListLeaderboardItem> result, uint baseChangeCnt, bool reverse) { }

	[IDTag(0)]
	// RVA: 0x4E426DC Offset: 0x4E426DC VA: 0x4E426DC
	private void SetWishListLeaderboardData(WishListLeaderboardPeriod period, List<CSWishListLeaderboardItem> data) { }

	// RVA: 0x4E42A24 Offset: 0x4E42A24 VA: 0x4E42A24
	private void RequestWishListLeaderboardChannelInfo() { }

	[IDTag(1)]
	// RVA: 0x4E41F68 Offset: 0x4E41F68 VA: 0x4E41F68
	private void RefreshWishListLeaderboardObtainState(List<WishListLeaderboardItem> items) { }

	[IDTag(0)]
	// RVA: 0x4E4323C Offset: 0x4E4323C VA: 0x4E4323C
	private void RefreshWishListLeaderboardObtainState(WishListLeaderboardItem item) { }

	// RVA: 0x4E41C2C Offset: 0x4E41C2C VA: 0x4E41C2C
	private void ClearWishListLeaderboardData() { }

	// RVA: 0x4E43364 Offset: 0x4E43364 VA: 0x4E43364
	public bool IsShowRemoveCountDown(long end_timestamp) { }

	// RVA: 0x4E434E8 Offset: 0x4E434E8 VA: 0x4E434E8
	public void RequestAccountOutFit(ulong account_id = 0, bool silence = false) { }

	// RVA: 0x4E43C38 Offset: 0x4E43C38 VA: 0x4E43C38
	public void RefreshWishListToBackend() { }

	// RVA: 0x4E44324 Offset: 0x4E44324 VA: 0x4E44324
	public void NavigateToWishList(UINavigationUtil.UINavigationFrom from = 0) { }

	// RVA: 0x4E44474 Offset: 0x4E44474 VA: 0x4E44474
	public void .ctor() { }

	// RVA: 0x4E44DA4 Offset: 0x4E44DA4 VA: 0x4E44DA4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4E44E40 Offset: 0x4E44E40 VA: 0x4E44E40
	private void <RequestWishListLeaderboard>b__115_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4E44F1C Offset: 0x4E44F1C VA: 0x4E44F1C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class WishListItemChangeInfo // TypeDefIndex: 27527
{

	// Fields
	public int timeStamp; // 0x10
	public string source; // 0x18

	// Methods

	// RVA: 0x4E3FEC0 Offset: 0x4E3FEC0 VA: 0x4E3FEC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass128_0 // TypeDefIndex: 27528
{

	// Fields
	public UIModelWishList <>4__this; // 0x10
	public ulong account_id; // 0x18

	// Methods

	// RVA: 0x4E43C30 Offset: 0x4E43C30 VA: 0x4E43C30
	public void .ctor() { }

	// RVA: 0x4E44F24 Offset: 0x4E44F24 VA: 0x4E44F24
	internal void <RequestAccountOutFit>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 27529
{

	// Fields
	public UIModelWishList <>4__this; // 0x10
	public CSChangeWishListItemReq req; // 0x18

	// Methods

	// RVA: 0x4E4431C Offset: 0x4E4431C VA: 0x4E4431C
	public void .ctor() { }

	// RVA: 0x4E4510C Offset: 0x4E4510C VA: 0x4E4510C
	internal void <RefreshWishListToBackend>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_1 // TypeDefIndex: 27530
{

	// Fields
	public KeyValuePair<uint, UIModelWishList.WishListItemChangeInfo> keyValue; // 0x10

	// Methods

	// RVA: 0x4E45C64 Offset: 0x4E45C64 VA: 0x4E45C64
	public void .ctor() { }

	// RVA: 0x4E45C74 Offset: 0x4E45C74 VA: 0x4E45C74
	internal bool <RefreshWishListToBackend>b__1(WishListItem o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_2 // TypeDefIndex: 27531
{

	// Fields
	public KeyValuePair<uint, UIModelWishList.WishListItemChangeInfo> keyValuePair; // 0x10

	// Methods

	// RVA: 0x4E45C6C Offset: 0x4E45C6C VA: 0x4E45C6C
	public void .ctor() { }

	// RVA: 0x4E45CDC Offset: 0x4E45CDC VA: 0x4E45CDC
	internal bool <RefreshWishListToBackend>b__2(WishListItem o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 27532
{

	// Fields
	public CSGetItemsWishCntsReq req; // 0x10
	public UIModelWishList <>4__this; // 0x18

	// Methods

	// RVA: 0x4E3CB24 Offset: 0x4E3CB24 VA: 0x4E3CB24
	public void .ctor() { }

	// RVA: 0x4E45D44 Offset: 0x4E45D44 VA: 0x4E45D44
	internal void <RequestWishNumInternal>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 27533
{

	// Fields
	public UIModelWishList <>4__this; // 0x10
	public ulong accoundId; // 0x18

	// Methods

	// RVA: 0x4E3DCD8 Offset: 0x4E3DCD8 VA: 0x4E3DCD8
	public void .ctor() { }

	// RVA: 0x4E46140 Offset: 0x4E46140 VA: 0x4E46140
	internal void <RequestWishListItemData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass80_0 // TypeDefIndex: 27534
{

	// Fields
	public UIModelWishList <>4__this; // 0x10
	public uint baseLevelItemId; // 0x18

	// Methods

	// RVA: 0x4E3E71C Offset: 0x4E3E71C VA: 0x4E3E71C
	public void .ctor() { }

	// RVA: 0x4E46678 Offset: 0x4E46678 VA: 0x4E46678
	internal bool <CheckNotBundleOneItemExistInLocalUserWishList>b__0(WishListItem o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 27535
{

	// Fields
	public CSSharedItemData itemdata; // 0x10

	// Methods

	// RVA: 0x4E3F0C8 Offset: 0x4E3F0C8 VA: 0x4E3F0C8
	public void .ctor() { }

	// RVA: 0x4E466B8 Offset: 0x4E466B8 VA: 0x4E466B8
	internal bool <CheckBundleExistInLocalUserWishList>b__0(WishListItem o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 27536
{

	// Fields
	public UIModelWishList <>4__this; // 0x10
	public uint baseLevelItemId; // 0x18

	// Methods

	// RVA: 0x4E3F380 Offset: 0x4E3F380 VA: 0x4E3F380
	public void .ctor() { }

	// RVA: 0x4E466FC Offset: 0x4E466FC VA: 0x4E466FC
	internal bool <CheckItemIsExistInWishList>b__0(WishListItem o) { }
}
