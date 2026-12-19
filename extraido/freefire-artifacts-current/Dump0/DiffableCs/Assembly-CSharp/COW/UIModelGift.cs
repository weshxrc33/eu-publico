// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelGift : UIBaseModel // TypeDefIndex: 26071
{

	// Fields
	public const uint PropID_UpdateGiftStore = 2;
	public const uint PropID_UpdateGiftStoreDetails = 4;
	public const uint PropID_SendGift = 8;
	public const uint PropID_GetGiftRankDesc = 16;
	public const uint PropID_GetGiftRankRewardInfo = 32;
	public const uint PropID_GetGiftRankRewardSuccess = 64;
	public const uint PropID_SendPrimeGift = 128;
	public const uint PropID_OwnedGiftListReady = 256;
	private uint m_SendGiftTimeToday; // 0x1C
	private uint m_SendPrimeTimeToday; // 0x20
	private List<FriendInfo> m_AllSelectedList; // 0x28
	private UIModelUser m_ModelUser; // 0x30
	[CompilerGenerated]
	private GiftStoreInfo <GiftStore>k__BackingField; // 0x38
	[CompilerGenerated]
	private CSGetGiftStoreDetailsRes <GiftStoreDetails>k__BackingField; // 0x40
	private static uint PrimeStoreMaxSendFriendNum; // 0x0
	private List<GiftItem> m_GiftItemsList; // 0x48
	private Dictionary<uint, List<GiftRewardDesc>> m_GiftRewardsList; // 0x50
	private ClientGiftRankDesc m_GiftRankDesc; // 0x58
	private CSGetGiftRankRewardInfoRes m_GiftRankRewardInfoRes; // 0x60
	private float m_LastUpdateGiftStoreResTime; // 0x68
	private float m_LastUpdateGiftStoreDetailResTime; // 0x6C
	private float m_LastUpdateGiftRankResTime; // 0x70
	private float m_GetGiftStoreResCoolDown; // 0x74
	private List<uint> m_sortFirstTabList; // 0x78
	private IntimacyPointsData m_IntimacyPointData; // 0x80
	private Dictionary<uint, List<uint>> m_dicFirstTabData; // 0x88
	private Dictionary<uint, List<GiftItem>> m_dicSecondTabData; // 0x90
	private UIModelMall m_ModelMall; // 0x98
	private UIModelStoreBox m_ModelStoreBox; // 0xA0
	private Dictionary<uint, uint> m_dicIntimacyOverrideDataDic; // 0xA8
	private List<ReceiveGiftNTF> m_CacheReceiveGiftNtf; // 0xB0
	private List<GiftItem> m_WishListGiftItems; // 0xB8
	private HashSet<uint> m_WishListItemID; // 0xC0
	private HashSet<uint> m_OwnedItemID; // 0xC8
	private HashSet<uint> m_OwnedPrimeItemID; // 0xD0
	private Dictionary<ulong, uint> m_AccountIDToOwnedItemTimeStampDic; // 0xD8
	private HashSet<ulong> m_RequestingOwnedDataAccountIDSet; // 0xE0
	private Dictionary<ulong, uint> m_AccountIDToOwnedPrimeItemTimeStampDic; // 0xE8
	private HashSet<ulong> m_RequestingPrimeOwnedDataAccountIDSet; // 0xF0
	private Dictionary<ulong, List<GiftItem>> m_AccountIDToWishListGiftItemListDic; // 0xF8
	private Dictionary<ulong, HashSet<uint>> m_AccountIDToWishListItemIDDic; // 0x100
	private Dictionary<ulong, HashSet<uint>> m_AccountIDToOwnedItemIDSetDic; // 0x108
	private Dictionary<ulong, HashSet<uint>> m_AccountIDToOwnedPrimeItemIDSetDic; // 0x110
	private Dictionary<uint, string> m_DicGiftStoreCDNNameToUrl; // 0x118

	// Properties
	public uint SendGiftTimeToday { get; }
	public uint SendPrimeGiftTimeToday { get; }
	public List<FriendInfo> AllSelectedList { get; set; }
	private UIModelUser ModelUser { get; }
	public GiftStoreInfo GiftStore { get; set; }
	public CSGetGiftStoreDetailsRes GiftStoreDetails { get; set; }
	public List<GiftItem> GiftItemsList { get; }
	public Dictionary<uint, List<GiftRewardDesc>> GiftRewardsList { get; }
	public ClientGiftRankDesc GiftRankDesc { get; }
	public CSGetGiftRankRewardInfoRes GiftRankRewardInfoRes { get; }
	public List<uint> SortFirstTabList { get; }
	public Dictionary<uint, List<uint>> FirstTabDataDic { get; }
	public Dictionary<uint, List<GiftItem>> SecondTabDataDic { get; }
	public UIModelMall ModelMall { get; }
	private UIModelStoreBox ModelStoreBox { get; }
	public IntimacyPointsData IntimacyPointsData { get; }
	public List<GiftItem> WishListGiftItems { get; }

	// Methods

	// RVA: 0x48E8EBC Offset: 0x48E8EBC VA: 0x48E8EBC
	public uint get_SendGiftTimeToday() { }

	// RVA: 0x48E8F1C Offset: 0x48E8F1C VA: 0x48E8F1C
	public uint get_SendPrimeGiftTimeToday() { }

	// RVA: 0x48E8F7C Offset: 0x48E8F7C VA: 0x48E8F7C
	public List<FriendInfo> get_AllSelectedList() { }

	// RVA: 0x48E8FDC Offset: 0x48E8FDC VA: 0x48E8FDC
	public void set_AllSelectedList(List<FriendInfo> value) { }

	// RVA: 0x48E904C Offset: 0x48E904C VA: 0x48E904C
	private UIModelUser get_ModelUser() { }

	// RVA: 0x48E9120 Offset: 0x48E9120 VA: 0x48E9120 Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x48E9180 Offset: 0x48E9180 VA: 0x48E9180
	private void set_GiftStore(GiftStoreInfo value) { }

	[CompilerGenerated]
	// RVA: 0x48E9188 Offset: 0x48E9188 VA: 0x48E9188
	public GiftStoreInfo get_GiftStore() { }

	[CompilerGenerated]
	// RVA: 0x48E9190 Offset: 0x48E9190 VA: 0x48E9190
	private void set_GiftStoreDetails(CSGetGiftStoreDetailsRes value) { }

	[CompilerGenerated]
	// RVA: 0x48E9198 Offset: 0x48E9198 VA: 0x48E9198
	public CSGetGiftStoreDetailsRes get_GiftStoreDetails() { }

	// RVA: 0x48E91A0 Offset: 0x48E91A0 VA: 0x48E91A0
	public List<GiftItem> get_GiftItemsList() { }

	// RVA: 0x48E9200 Offset: 0x48E9200 VA: 0x48E9200
	public Dictionary<uint, List<GiftRewardDesc>> get_GiftRewardsList() { }

	// RVA: 0x48E9260 Offset: 0x48E9260 VA: 0x48E9260
	public ClientGiftRankDesc get_GiftRankDesc() { }

	// RVA: 0x48E92C0 Offset: 0x48E92C0 VA: 0x48E92C0
	public CSGetGiftRankRewardInfoRes get_GiftRankRewardInfoRes() { }

	// RVA: 0x48E9320 Offset: 0x48E9320 VA: 0x48E9320
	public void GetGiftStore(bool force = false, LoadingType loadingType = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1) { }

	// RVA: 0x48E9628 Offset: 0x48E9628 VA: 0x48E9628
	public void ProcessGiftStore(CSGetGiftStoreRes giftStoreRes, bool notify = true) { }

	// RVA: 0x48E99B8 Offset: 0x48E99B8 VA: 0x48E99B8
	public void GetGiftStoreDetails(bool force = false, LoadingType loadingType = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1) { }

	// RVA: 0x48E9D0C Offset: 0x48E9D0C VA: 0x48E9D0C
	public void ProcessGiftStoreDetail(CSGetGiftStoreDetailsRes res, bool force) { }

	// RVA: 0x48EA0F0 Offset: 0x48EA0F0 VA: 0x48EA0F0
	public bool IsGiftStoreShow() { }

	// RVA: 0x48EA184 Offset: 0x48EA184 VA: 0x48EA184
	public void SendGift(FriendInfo receiverInfo, EGiftStore_BuddyType buddyType, string message, uint commodityID, EInventory.CurrencyType currencyType = 1, uint count = 1, uint voucherID = 0, EGiftSendSource source = 0, uint price = 0) { }

	// RVA: 0x48EB154 Offset: 0x48EB154 VA: 0x48EB154
	public void SendPrimeGift(FriendInfo receiverInfo, EGiftStore_BuddyType buddyType, string message, uint commodityID, uint count = 1, EGiftSendSource source = 0, uint price = 0, uint voucher_id = 0) { }

	// RVA: 0x48EB9D0 Offset: 0x48EB9D0 VA: 0x48EB9D0
	private void RefreshGiftRes() { }

	[IDTag(1)]
	// RVA: 0x48EA8A8 Offset: 0x48EA8A8 VA: 0x48EA8A8
	public bool CheckCurrencyStock(GiftItem item, uint itemCount, EInventory.CurrencyType currencyType, uint voucherID) { }

	[IDTag(0)]
	// RVA: 0x48EB808 Offset: 0x48EB808 VA: 0x48EB808
	public bool CheckCurrencyStock(PrimeStoreItemDesc item, uint itemCount, uint voucher_id) { }

	// RVA: 0x48EBB98 Offset: 0x48EBB98 VA: 0x48EBB98 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x48EBE08 Offset: 0x48EBE08 VA: 0x48EBE08
	public GiftItem FindGiftItemByBaseItemIdExculdeBundleAndBox(uint itemID) { }

	// RVA: 0x48EBA58 Offset: 0x48EBA58 VA: 0x48EBA58
	public bool IsShowDiscountTag(GiftItem desc) { }

	// RVA: 0x48EA7A0 Offset: 0x48EA7A0 VA: 0x48EA7A0
	public GiftItem FindGiftItemByCommodityID(uint commodityID) { }

	// RVA: 0x48EC694 Offset: 0x48EC694 VA: 0x48EC694
	public int SortGiftItem(GiftItem a, GiftItem b) { }

	// RVA: 0x48EC89C Offset: 0x48EC89C VA: 0x48EC89C
	public void CheckSendGiftCondition(FriendInfo info) { }

	// RVA: 0x48ECFCC Offset: 0x48ECFCC VA: 0x48ECFCC
	public List<uint> get_SortFirstTabList() { }

	// RVA: 0x48ED02C Offset: 0x48ED02C VA: 0x48ED02C
	public Dictionary<uint, List<uint>> get_FirstTabDataDic() { }

	// RVA: 0x48ED08C Offset: 0x48ED08C VA: 0x48ED08C
	public Dictionary<uint, List<GiftItem>> get_SecondTabDataDic() { }

	// RVA: 0x48ED0EC Offset: 0x48ED0EC VA: 0x48ED0EC
	public UIModelMall get_ModelMall() { }

	// RVA: 0x48ED1B8 Offset: 0x48ED1B8 VA: 0x48ED1B8
	private UIModelStoreBox get_ModelStoreBox() { }

	// RVA: 0x48ED284 Offset: 0x48ED284 VA: 0x48ED284
	public IntimacyPointsData get_IntimacyPointsData() { }

	// RVA: 0x48ED2E4 Offset: 0x48ED2E4 VA: 0x48ED2E4
	public List<GiftItem> get_WishListGiftItems() { }

	// RVA: 0x48ED344 Offset: 0x48ED344 VA: 0x48ED344
	public uint GetIntimacyOverrideValue(uint id) { }

	// RVA: 0x48EAD00 Offset: 0x48EAD00 VA: 0x48EAD00
	public uint GetIntimacyValue(GiftItem giftItem, uint count = 1, bool isPrime = false) { }

	// RVA: 0x48ED750 Offset: 0x48ED750 VA: 0x48ED750
	public List<uint> GetSecondTabListByTabId(uint tabId) { }

	// RVA: 0x48E9D88 Offset: 0x48E9D88 VA: 0x48E9D88
	public void OnGetStoreResV2(CSGetGiftStoreDetailsRes res, bool force) { }

	// RVA: 0x48ED814 Offset: 0x48ED814 VA: 0x48ED814
	private void UpdateItemsDictV2(GiftItem item) { }

	// RVA: 0x48EE5F0 Offset: 0x48EE5F0 VA: 0x48EE5F0
	private void AddItemToDictV2(uint mallSubType, GiftItem item) { }

	// RVA: 0x48EE974 Offset: 0x48EE974 VA: 0x48EE974
	public uint GetSecondTabIdByItemId(ref uint itemId) { }

	[IDTag(0)]
	// RVA: 0x48EEA4C Offset: 0x48EEA4C VA: 0x48EEA4C
	public GiftItem FindGiftItemByCommodityOrItemID(ref uint id) { }

	[IDTag(1)]
	// RVA: 0x48EEBA0 Offset: 0x48EEBA0 VA: 0x48EEBA0
	public GiftItem FindGiftItemByCommodityOrItemID(uint secondTabId, ref uint id) { }

	// RVA: 0x48EDD44 Offset: 0x48EDD44 VA: 0x48EDD44
	private UINavigationUtil.UINavigationMallV2SubTabType GetSecondTabByItem(CSSharedItemData itemData) { }

	// RVA: 0x48ED910 Offset: 0x48ED910 VA: 0x48ED910
	public void ReloadGiftFirstTabList() { }

	// RVA: 0x48ED410 Offset: 0x48ED410 VA: 0x48ED410
	public void LoadIntimacyPointData() { }

	// RVA: 0x48EEDA8 Offset: 0x48EEDA8 VA: 0x48EEDA8
	public void ProcessIntimacyOverride(CSGetAllFriendDescRes desc) { }

	// RVA: 0x48EEFA8 Offset: 0x48EEFA8 VA: 0x48EEFA8
	public void RequestOwnedGiftList(ulong accountID, bool isPrime) { }

	// RVA: 0x48EF504 Offset: 0x48EF504 VA: 0x48EF504
	public void RequestGiftSenderInfo(ulong senderAccountID) { }

	// RVA: 0x48EBCA4 Offset: 0x48EBCA4 VA: 0x48EBCA4
	public void ClearSelectedAccountID() { }

	// RVA: 0x48EF764 Offset: 0x48EF764 VA: 0x48EF764
	public void SetSelectedAccountID(ulong accountID) { }

	// RVA: 0x48EFAA4 Offset: 0x48EFAA4 VA: 0x48EFAA4
	public void SetWishListGiftItems(ulong accountID) { }

	// RVA: 0x48EFF34 Offset: 0x48EFF34 VA: 0x48EFF34
	public void SetGiftItemOwnedAfterSendSuccess(ulong[] receivers, ulong[] failedReceivers, uint commodityID, bool isPrime) { }

	[IDTag(1)]
	// RVA: 0x48F02D0 Offset: 0x48F02D0 VA: 0x48F02D0
	public bool IsGiftItemInWishList(GiftItem item) { }

	[IDTag(2)]
	// RVA: 0x48F0444 Offset: 0x48F0444 VA: 0x48F0444
	public bool IsGiftItemInWishList(PrimeStoreItemDesc item) { }

	[IDTag(0)]
	// RVA: 0x48F0350 Offset: 0x48F0350 VA: 0x48F0350
	public bool IsGiftItemInWishList(uint itemId) { }

	[IDTag(2)]
	// RVA: 0x48F04C4 Offset: 0x48F04C4 VA: 0x48F04C4
	public bool IsGiftItemOwned(GiftItem item) { }

	[IDTag(1)]
	// RVA: 0x48F06EC Offset: 0x48F06EC VA: 0x48F06EC
	public bool IsGiftItemOwned(PrimeStoreItemDesc item) { }

	[IDTag(0)]
	// RVA: 0x48F0548 Offset: 0x48F0548 VA: 0x48F0548
	public bool IsGiftItemOwned(uint itemId, bool isPrime = false) { }

	// RVA: 0x48F0770 Offset: 0x48F0770 VA: 0x48F0770
	private bool CheckIsOwnedInvisbleSkill(uint itemId, bool isPrime) { }

	// RVA: 0x48F086C Offset: 0x48F086C VA: 0x48F086C
	public bool HasCacheReceiveGiftNtf() { }

	// RVA: 0x48F0904 Offset: 0x48F0904 VA: 0x48F0904
	public void AddCacheRecieveGiftNtf(ReceiveGiftNTF ntf) { }

	// RVA: 0x48F0A0C Offset: 0x48F0A0C VA: 0x48F0A0C
	public List<ReceiveGiftNTF> GetCacheReceiveGiftNtf() { }

	// RVA: 0x48F0B38 Offset: 0x48F0B38 VA: 0x48F0B38
	public void ConvertGiftCDNToDictionary(GiftStoreCDNDesc desc) { }

	// RVA: 0x48F0CF8 Offset: 0x48F0CF8 VA: 0x48F0CF8
	public string GetGiftCDNUrl(GiftCDNKey key) { }

	// RVA: 0x48F0DBC Offset: 0x48F0DBC VA: 0x48F0DBC
	public void .ctor() { }

	// RVA: 0x48F1340 Offset: 0x48F1340 VA: 0x48F1340
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x48F1390 Offset: 0x48F1390 VA: 0x48F1390
	private void <GetGiftStore>b__47_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x48F1440 Offset: 0x48F1440 VA: 0x48F1440
	private int <ReloadGiftFirstTabList>b__108_0(uint x, uint y) { }

	[CompilerGenerated]
	// RVA: 0x48F14B8 Offset: 0x48F14B8 VA: 0x48F14B8
	private int <ReloadGiftFirstTabList>b__108_1(uint x, uint y) { }

	// RVA: 0x48F1530 Offset: 0x48F1530 VA: 0x48F1530
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass111_0 // TypeDefIndex: 26065
{

	// Fields
	public HashSet<ulong> requestSet; // 0x10
	public ulong accountID; // 0x18
	public HashSet<uint> itemSet; // 0x20
	public bool isPrime; // 0x28
	public UIModelGift <>4__this; // 0x30

	// Methods

	// RVA: 0x48EF4FC Offset: 0x48EF4FC VA: 0x48EF4FC
	public void .ctor() { }

	// RVA: 0x48F1538 Offset: 0x48F1538 VA: 0x48F1538
	internal void <RequestOwnedGiftList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_0 // TypeDefIndex: 26066
{

	// Fields
	public HashSet<ulong> failedReceiversSet; // 0x10

	// Methods

	// RVA: 0x48F02C8 Offset: 0x48F02C8 VA: 0x48F02C8
	public void .ctor() { }

	// RVA: 0x48F19DC Offset: 0x48F19DC VA: 0x48F19DC
	internal bool <SetGiftItemOwnedAfterSendSuccess>b__0(ulong x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 26067
{

	// Fields
	public UIModelGift <>4__this; // 0x10
	public bool force; // 0x18

	// Methods

	// RVA: 0x48E9D04 Offset: 0x48E9D04 VA: 0x48E9D04
	public void .ctor() { }

	// RVA: 0x48F1A48 Offset: 0x48F1A48 VA: 0x48F1A48
	internal void <GetGiftStoreDetails>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 26068
{

	// Fields
	public UIModelGift <>4__this; // 0x10
	public FriendInfo receiverInfo; // 0x18
	public GiftItem item; // 0x20

	// Methods

	// RVA: 0x48EA798 Offset: 0x48EA798 VA: 0x48EA798
	public void .ctor() { }

	// RVA: 0x48F1B44 Offset: 0x48F1B44 VA: 0x48F1B44
	internal void <SendGift>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 26069
{

	// Fields
	public UIModelGift <>4__this; // 0x10
	public PrimeStoreItemDesc item; // 0x18
	public FriendInfo receiverInfo; // 0x20

	// Methods

	// RVA: 0x48EB800 Offset: 0x48EB800 VA: 0x48EB800
	public void .ctor() { }

	// RVA: 0x48F2004 Offset: 0x48F2004 VA: 0x48F2004
	internal void <SendPrimeGift>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 26070
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x48EC68C Offset: 0x48EC68C VA: 0x48EC68C
	public void .ctor() { }

	// RVA: 0x48F25B4 Offset: 0x48F25B4 VA: 0x48F25B4
	internal bool <FindGiftItemByBaseItemIdExculdeBundleAndBox>b__0(GiftItem o) { }
}
