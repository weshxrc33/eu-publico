// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelFlashStore : UIBaseModel // TypeDefIndex: 25868
{

	// Fields
	public const uint PropID_FlashStoreReady = 1;
	public const uint PropID_FlashStoreDescUpdate = 2;
	public const uint PropID_FlashStorePurchaseInfoUpdate = 4;
	public const uint PropID_FlashStoreItemPurchaseSuccess = 8;
	private const byte STEP1_READY = 1;
	private const byte STEP2_READY = 2;
	private const byte ALL_STEP_READY = 3;
	private byte m_ReadyFlag; // 0x1C
	private float m_FlashStoreDescRequestGameTime; // 0x20
	private FlashStoreDesc m_FlashStoreDesc; // 0x28
	private readonly List<FlashStoreGoodsDesc> m_FlashStoreGoodsDescList; // 0x30
	private readonly Dictionary<uint, List<FlashStoreGoodsDesc>> m_FlashStoreItemsDict; // 0x38
	private readonly Dictionary<uint, AccountFlashStorePurchase> m_FlashStorePurchaseInfoDict; // 0x40
	private readonly List<FlashStoreTabData> m_FlashStoreTabDataList; // 0x48

	// Properties
	private bool IsReady { get; }
	private byte ReadyFlag { get; set; }

	// Methods

	// RVA: 0x4800470 Offset: 0x4800470 VA: 0x4800470
	private bool get_IsReady() { }

	// RVA: 0x48004D0 Offset: 0x48004D0 VA: 0x48004D0
	private byte get_ReadyFlag() { }

	// RVA: 0x4800528 Offset: 0x4800528 VA: 0x4800528
	private void set_ReadyFlag(byte value) { }

	// RVA: 0x48006D8 Offset: 0x48006D8 VA: 0x48006D8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4800738 Offset: 0x4800738 VA: 0x4800738 Slot: 4
	public override void Init() { }

	// RVA: 0x480079C Offset: 0x480079C VA: 0x480079C Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4800800 Offset: 0x4800800 VA: 0x4800800 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x480097C Offset: 0x480097C VA: 0x480097C
	public void RequestFlashStoreDesc(bool silence = true, bool requestInfoAfter = false, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4800CD0 Offset: 0x4800CD0 VA: 0x4800CD0
	public void RequestFlashStoreDescAfterCertainTime(bool silence = true, bool forceReq = false, float cooldown = 0) { }

	// RVA: 0x4800DF8 Offset: 0x4800DF8 VA: 0x4800DF8
	private void OnRequestFlashStoreDescFinished(HttpErrorCode errorCode, object result, bool requestInfoAfter, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x48013D0 Offset: 0x48013D0 VA: 0x48013D0
	private void RequestFlashStoreInfo(bool silence = true, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4801648 Offset: 0x4801648 VA: 0x4801648
	private void OnRequestFlashStoreInfoFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x4801B50 Offset: 0x4801B50 VA: 0x4801B50
	public void RequestFlashStorePurchase(uint flashStoreActivityID, FlashStoreGoodsDesc flashStoreItem, uint count = 1, bool silence = true) { }

	// RVA: 0x4801EF8 Offset: 0x4801EF8 VA: 0x4801EF8
	public bool ResendRequestIfPreviousFailed(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x480206C Offset: 0x480206C VA: 0x480206C
	private bool IsFlashStoreActivityMatched(uint flashActivityID) { }

	// RVA: 0x48020EC Offset: 0x48020EC VA: 0x48020EC
	private bool IsGroupInFlashStoreActivityInternal(uint flashStoreActivityID, uint activityGroupID) { }

	// RVA: 0x48023B4 Offset: 0x48023B4 VA: 0x48023B4
	private bool IsActivityGroupOpenInternal(uint flashStoreActivityID, uint activityGroupID) { }

	// RVA: 0x48026A0 Offset: 0x48026A0 VA: 0x48026A0
	private UIModelFlashStore.FlashStoreState GetFlashStoreStateInternal(uint flashStoreActivityID) { }

	// RVA: 0x48027EC Offset: 0x48027EC VA: 0x48027EC
	private uint GetCurrentFlashStoreActivityIDInternal() { }

	// RVA: 0x480285C Offset: 0x480285C VA: 0x480285C
	private uint GetFlashGemIDInternal(uint flashStoreActivityID) { }

	// RVA: 0x4802924 Offset: 0x4802924 VA: 0x4802924
	private uint[] GetActivityGroupIDArrayInternal(uint flashStoreActivityID) { }

	// RVA: 0x4802AD0 Offset: 0x4802AD0 VA: 0x4802AD0
	private uint GetGroupTotalFlashGemAmountInternal(uint flashStoreActivityID, uint activityGroupID) { }

	// RVA: 0x4802CF8 Offset: 0x4802CF8 VA: 0x4802CF8
	public bool IsSystemAvailable() { }

	// RVA: 0x4802D78 Offset: 0x4802D78 VA: 0x4802D78
	public bool IsAnyActivityGroupOpen(uint flashStoreActivityID) { }

	// RVA: 0x4803048 Offset: 0x4803048 VA: 0x4803048
	public bool IsActivityGroupOpen(uint flashStoreActivityID, uint activityGroupID) { }

	// RVA: 0x48030CC Offset: 0x48030CC VA: 0x48030CC
	public ulong GetFlashStoreStartTime(uint flashStoreActivityID) { }

	// RVA: 0x4803194 Offset: 0x4803194 VA: 0x4803194
	public ulong GetFlashStoreEndTime(uint flashStoreActivityID) { }

	// RVA: 0x480325C Offset: 0x480325C VA: 0x480325C
	public static List<BaseItemInfo> AssembleAwardList(List<Item> add_list, List<Item> del_list) { }

	// RVA: 0x48034B8 Offset: 0x48034B8 VA: 0x48034B8
	public uint GetCurrentFlashGemsCnt(uint flashStoreActivityID) { }

	// RVA: 0x48035A8 Offset: 0x48035A8 VA: 0x48035A8
	public uint GetCurrentFlashStoreActivityID() { }

	// RVA: 0x4803638 Offset: 0x4803638 VA: 0x4803638
	public UIModelFlashStore.FlashStoreState GetFlashStoreState(uint flashStoreActivityID) { }

	// RVA: 0x480369C Offset: 0x480369C VA: 0x480369C
	public uint GetFlashGemID(uint flashStoreActivityID) { }

	// RVA: 0x4803708 Offset: 0x4803708 VA: 0x4803708
	public string GetActivityTitleTextureURL(uint flashStoreActivityID) { }

	// RVA: 0x48038A0 Offset: 0x48038A0 VA: 0x48038A0
	public string GetStoreTitleTextureURL(uint flashStoreActivityID) { }

	// RVA: 0x4803A38 Offset: 0x4803A38 VA: 0x4803A38
	public uint GetTotalFlashGemAmount(uint flashStoreActivityID) { }

	// RVA: 0x4803CBC Offset: 0x4803CBC VA: 0x4803CBC
	public uint GetFlashStoreCurrentActivityGroup(uint flashStoreActivityID) { }

	// RVA: 0x4801E58 Offset: 0x4801E58 VA: 0x4801E58
	public uint GetGemsReplenishNeedCnt(uint flashStoreActivityID, FlashStoreGoodsDesc flashStoreItem, uint count = 1) { }

	// RVA: 0x4804010 Offset: 0x4804010 VA: 0x4804010
	public uint GetGemsShortageCnt(uint flashStoreActivityid, FlashStoreGoodsDesc flashStoreItem, bool includeReplenishCnt = false, uint count = 1) { }

	// RVA: 0x4804224 Offset: 0x4804224 VA: 0x4804224
	public uint[] GetActivityGroupIDArray(uint flashStoreActivityID) { }

	// RVA: 0x480435C Offset: 0x480435C VA: 0x480435C
	public uint[] GetAllFinishedActivities(uint flashStoreActivityID) { }

	// RVA: 0x48048B8 Offset: 0x48048B8 VA: 0x48048B8
	public uint GetGroupFlashGemAmount(uint flashStoreActivityID, uint activityGroupID) { }

	// RVA: 0x4804A20 Offset: 0x4804A20 VA: 0x4804A20
	public ulong GetGroupStartTimestamp(uint flashStoreActivityID, uint activityGroupID) { }

	// RVA: 0x4804CB0 Offset: 0x4804CB0 VA: 0x4804CB0
	public ulong GetGroupEndTimestamp(uint flashStoreActivityID, uint activityGroupID) { }

	// RVA: 0x4804F40 Offset: 0x4804F40 VA: 0x4804F40
	public List<FlashStoreTabData> LoadFlashStoreTabCSV() { }

	[IDTag(1)]
	// RVA: 0x48051BC Offset: 0x48051BC VA: 0x48051BC
	public List<FlashStoreGoodsDesc> GetFlashStoreItemListByTabType(UIModelFlashStore.UILimitedStoreTabType tabType) { }

	[IDTag(0)]
	// RVA: 0x4805348 Offset: 0x4805348 VA: 0x4805348
	public List<FlashStoreGoodsDesc> GetFlashStoreItemListByTabType(uint mallTabType) { }

	// RVA: 0x48054D4 Offset: 0x48054D4 VA: 0x48054D4
	public FlashStoreGoodsDesc GetFlashStoreItemByItemID(uint flashStoreActivityID, uint itemID) { }

	// RVA: 0x48057D0 Offset: 0x48057D0 VA: 0x48057D0
	public bool IsFlashStoreItemsDictKeyValid(uint key) { }

	[IDTag(1)]
	// RVA: 0x48058AC Offset: 0x48058AC VA: 0x48058AC
	public static UIModelFlashStore.UILimitedStoreTabType GetItemtype2MallType(uint itemType, uint subType = 0) { }

	[IDTag(0)]
	// RVA: 0x4805984 Offset: 0x4805984 VA: 0x4805984
	public static UIModelFlashStore.UILimitedStoreTabType GetItemtype2MallType(CSSharedItemDataManager.ItemType itemType, CSSharedItemDataManager.CollectionSubType subType = 0) { }

	// RVA: 0x48011D8 Offset: 0x48011D8 VA: 0x48011D8
	public void ProcessTypeOverrideItemAndAddToDict(FlashStoreGoodsDesc item) { }

	// RVA: 0x4805C94 Offset: 0x4805C94 VA: 0x4805C94
	public uint GetItemCurrentPurchaseTime(FlashStoreGoodsDesc itemData) { }

	// RVA: 0x4805D80 Offset: 0x4805D80 VA: 0x4805D80
	public bool IsHavePurchaseTime(FlashStoreGoodsDesc itemData) { }

	// RVA: 0x4805E94 Offset: 0x4805E94 VA: 0x4805E94
	public UIModelFlashStore.ECurrentSelectItemAvailableState GetItemAvailableState(FlashStoreGoodsDesc desc, UIModelFlashStore.EFlashStoreItemPriceState priceState, int purchaseCnt = 1) { }

	// RVA: 0x480605C Offset: 0x480605C VA: 0x480605C
	public static UIModelFlashStore.EFlashStoreItemPriceState GetItemPriceState(FlashStoreGoodsDesc item) { }

	// RVA: 0x48060D4 Offset: 0x48060D4 VA: 0x48060D4
	public int SortLimitedStoreItem(FlashStoreGoodsDesc x, FlashStoreGoodsDesc y) { }

	// RVA: 0x4805A24 Offset: 0x4805A24 VA: 0x4805A24
	public void AddItemToDict(FlashStoreGoodsDesc item, UIModelFlashStore.UILimitedStoreTabType tabType) { }

	// RVA: 0x48062C8 Offset: 0x48062C8 VA: 0x48062C8
	public void .ctor() { }

	// RVA: 0x4806450 Offset: 0x4806450 VA: 0x4806450
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4806458 Offset: 0x4806458 VA: 0x4806458
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4806460 Offset: 0x4806460 VA: 0x4806460
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FlashStoreState // TypeDefIndex: 25861
{

	// Fields
	public int value__; // 0x0
	public const UIModelFlashStore.FlashStoreState Unknown = 0;
	public const UIModelFlashStore.FlashStoreState Pre = 1;
	public const UIModelFlashStore.FlashStoreState Open = 2;
	public const UIModelFlashStore.FlashStoreState Closed = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFlashStoreItemPriceState // TypeDefIndex: 25862
{

	// Fields
	public int value__; // 0x0
	public const UIModelFlashStore.EFlashStoreItemPriceState FLASH_GEMS_ONLY = 0;
	public const UIModelFlashStore.EFlashStoreItemPriceState FLASH_GEMS_AND_GEMS = 1;
	public const UIModelFlashStore.EFlashStoreItemPriceState GEMS_ONLY = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECurrentSelectItemAvailableState // TypeDefIndex: 25863
{

	// Fields
	public int value__; // 0x0
	public const UIModelFlashStore.ECurrentSelectItemAvailableState NO_FLASHGEMS_NO_GEMS = 0;
	public const UIModelFlashStore.ECurrentSelectItemAvailableState NO_FLASHGEMS_HAS_GEMS = 1;
	public const UIModelFlashStore.ECurrentSelectItemAvailableState HAS_FLASHGEMS_NO_GEMS = 2;
	public const UIModelFlashStore.ECurrentSelectItemAvailableState HAS_FLASHGEMS_HAS_GEMS = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UILimitedStoreTabType // TypeDefIndex: 25864
{

	// Fields
	public int value__; // 0x0
	public const UIModelFlashStore.UILimitedStoreTabType MallTabTypeRecommend = 0;
	public const UIModelFlashStore.UILimitedStoreTabType MallTabTypeFashion = 1;
	public const UIModelFlashStore.UILimitedStoreTabType MallTabTypeWeapon = 2;
	public const UIModelFlashStore.UILimitedStoreTabType MallTabTypeCharacter = 3;
	public const UIModelFlashStore.UILimitedStoreTabType MallTabTypePet = 4;
	public const UIModelFlashStore.UILimitedStoreTabType MallTabTypeCollection = 5;
	public const UIModelFlashStore.UILimitedStoreTabType MallTabTypeOther = 6;
	public const UIModelFlashStore.UILimitedStoreTabType Capacity = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25865
{

	// Fields
	public static readonly UIModelFlashStore.<>c <>9; // 0x0
	public static Converter<CSVBaseData, FlashStoreTabData> <>9__63_0; // 0x8

	// Methods

	// RVA: 0x482C7B0 Offset: 0x482C7B0 VA: 0x482C7B0
	private static void .cctor() { }

	// RVA: 0x482C814 Offset: 0x482C814 VA: 0x482C814
	public void .ctor() { }

	// RVA: 0x482C81C Offset: 0x482C81C VA: 0x482C81C
	internal FlashStoreTabData <LoadFlashStoreTabCSV>b__63_0(CSVBaseData input) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 25866
{

	// Fields
	public UIModelFlashStore <>4__this; // 0x10
	public bool requestInfoAfter; // 0x18
	public HttpManager.EHttpChannel channel; // 0x1C

	// Methods

	// RVA: 0x482C89C Offset: 0x482C89C VA: 0x482C89C
	public void .ctor() { }

	// RVA: 0x482C8A4 Offset: 0x482C8A4 VA: 0x482C8A4
	internal void <RequestFlashStoreDesc>b__0(HttpErrorCode errorCode, object result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 25867
{

	// Fields
	public FlashStoreGoodsDesc flashStoreItem; // 0x10
	public UIModelFlashStore <>4__this; // 0x18
	public uint count; // 0x20

	// Methods

	// RVA: 0x482C8CC Offset: 0x482C8CC VA: 0x482C8CC
	public void .ctor() { }

	// RVA: 0x482C8D4 Offset: 0x482C8D4 VA: 0x482C8D4
	internal void <RequestFlashStorePurchase>b__0(HttpErrorCode errorCode, object res) { }
}
