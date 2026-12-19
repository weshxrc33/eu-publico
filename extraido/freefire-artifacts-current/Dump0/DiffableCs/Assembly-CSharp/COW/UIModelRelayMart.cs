// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRelayMart : UIBaseModel // TypeDefIndex: 26936
{

	// Fields
	public const int MAX_SHOPPING_CART_COUNT = 3;
	private const uint FIRST_LEVEL = 1;
	private const uint SECOND_LEVEL = 2;
	private const uint FINAL_LEVEL = 3;
	public const uint MAX_REWARD_POOL_COUNT = 40;
	private const ulong REQUEST_GET_ACCOUNT_RELAY_MART_INFO_INTERVAL = 300;
	private const ulong REQUEST_CHECK_AVAILABLE_DISCOUNT_CODES_INTERVAL = 20;
	private const uint BACK_UP_CODE_LENGTH = 9;
	private const string RELAY_MART_FIRST_SHOW_KEY = "RELAY_MART_FIRST_SHOW_KEY_{0}";
	public const uint PURCHASE_PRICE_FONT_SIZE = 34;
	public const uint PURCHASE_PRICE_PERCENT_SIZE = 20;
	public const uint MAIN_PAGE_DISCOUNT_FONT_SIZE = 34;
	public const uint MAIN_PAGE_DISCOUNT_PERCENT_SIZE = 20;
	public const uint PROGRESS_BAR_DISCOUNT_FONT_SIZE_UNACTIVE = 22;
	public const uint PROGRESS_BAR_DISCOUNT_PERCENT_SIZE_UNACTIVE = 16;
	public const uint PROGRESS_BAR_DISCOUNT_FONT_SIZE_ACTIVE = 28;
	public const uint PROGRESS_BAR_DISCOUNT_PERCENT_SIZE_ACTIVE = 20;
	public const float FLOAT_PRECISION_OFFSET = 0.0001;
	public const float PERCENT_DIVISOR = 100;
	public const uint MAX_DISCOUNT_VALUE = 99;
	public const int MIN_DISCOUNTED_PRICE = 1;
	public const int LOCK_FAILED_TIMES_POP_OFFICIAL_CODE = 2;
	public const string DEFAULT_FALLBACK_LANGUAGE = "EN";
	public const uint PropID_ShoppingCartItemChanged = 1;
	public const uint PropID_GetAccountRelayMartInfo = 2;
	public const uint PropID_LockRelayMartDiscountCode = 4;
	public const uint PropID_UnlockRelayMartDiscountCode = 8;
	public const uint PropID_ShareRelayMartDiscountCode = 16;
	public const uint PropID_ClaimRelayMartRebate = 32;
	public const uint PropID_GetRelayMartSharedDiscountCodes = 64;
	public const uint PropID_BuyRelayMartGoods = 128;
	public const uint PropID_UpdateRelayMartRebateInfo = 256;
	public const uint PropID_CheckAvailableDiscountCodes = 512;
	private RelayMartSettingDesc m_RelayMartSettingDesc; // 0x20
	private List<RelayMartShopDesc> m_RelayMartShopDescList; // 0x28
	private Dictionary<uint, RelayMartShopDesc> m_DictMartGoodsIdToRelayMartShopDesc; // 0x30
	private List<uint> m_ShoppingCartMartGoodsIdList; // 0x38
	private Dictionary<string, Dictionary<ulong, float>> m_DictAccountIdToRelayMartDiscountCodeShareTime; // 0x40
	private List<RelayMartSharedDiscountCode> m_SharedDiscountCodeList; // 0x48
	private CSGetAccountRelayMartInfoRes m_MyAccountRelayMartInfo; // 0x50
	private List<string> m_OffcialAvailableCodes; // 0x58
	private List<RelayMartSharedDiscountCode> m_AllReceivedDiscountCodes; // 0x60
	private RelayMartSharedDiscountCode m_CurrentLockedDiscountCode; // 0x68
	private ulong m_CurrentLockedDiscountCodeExpireTime; // 0x70
	private ERelayMartDiscountCodeAddFrom m_CurrentLockedDiscountCodeAddFrom; // 0x78
	private uint m_MyRebateDiamonds; // 0x7C
	private bool m_HasRebateWndAutoOpened; // 0x80
	private bool m_IsLobbyEntranceShowed; // 0x81
	private bool m_HasRebateBubbleShowed; // 0x82
	private bool m_HasReuqestGetAccountRelayMartInfo; // 0x83
	private uint m_SelectedMartGoodsId; // 0x84
	private int m_LockDiscountCodeFailedTimes; // 0x88
	private bool m_IsRequestingGetAccountRelayMartInfo; // 0x8C
	private bool m_IsRequestingLockRelayMartDiscountCode; // 0x8D
	private bool m_IsRequestingUnlockRelayMartDiscountCode; // 0x8E
	private bool m_IsRequestingShareRelayMartDiscountCode; // 0x8F
	private bool m_IsRequestingClaimRelayMartRebate; // 0x90
	private bool m_IsRequestingGetRelayMartSharedDiscountCodes; // 0x91
	private bool m_IsRequestingBuyRelayMartGoods; // 0x92
	private bool m_IsRequestingShareFriendRelayMartDiscountCode; // 0x93
	private bool m_IsRequestingCheckAvailableDiscountCodes; // 0x94
	private ulong m_LastRequestGetAccountRelayMartInfoTimeStamp; // 0x98
	private ulong m_LastRequestGetRelayMartSharedDiscountCodesTimeStamp; // 0xA0
	private ulong m_LastRequestCheckAvailableDiscountCodesTimeStamp; // 0xA8
	private RelayMartDiscountCodeInfo m_CurrentGenerateDiscountCodeItemData; // 0xB0
	private string m_DeepLinkDiscountCode; // 0xB8
	private bool m_ShouldAutoTriggerPurchaseAfterCodeVerify; // 0xC0
	private const string RELAY_MART_DIAMOND_POPUP_SHOWN_KEY = "RELAY_MART_DIAMOND_POPUP_SHOWN_{0}_{1}";

	// Properties
	public RelayMartDiscountCodeInfo CurrentGenerateDiscountCodeItemData { get; set; }
	public RelayMartSettingDesc RelayMartSettingDesc { get; set; }
	public List<RelayMartShopDesc> RelayMartShopDescList { get; }
	public bool HasRebateWndAutoOpened { get; set; }
	public bool HasRebateBubbleShowed { get; set; }
	public uint SelectedMartGoodsId { get; set; }
	public string DeepLinkDiscountCode { get; set; }
	public bool IsLobbyEntranceShowed { get; set; }
	public List<RelayMartSharedDiscountCode> SharedDiscountCodeList { get; }
	public bool HasReuqestGetAccountRelayMartInfo { get; set; }
	public ERelayMartDiscountCodeAddFrom CurrentLockedDiscountCodeAddFrom { get; }
	public bool ShouldAutoTriggerPurchaseAfterCodeVerify { get; set; }
	public CSGetAccountRelayMartInfoRes MyAccountRelayMartInfo { get; set; }

	// Methods

	// RVA: 0x4C44BC4 Offset: 0x4C44BC4 VA: 0x4C44BC4
	public RelayMartDiscountCodeInfo get_CurrentGenerateDiscountCodeItemData() { }

	// RVA: 0x4C44C24 Offset: 0x4C44C24 VA: 0x4C44C24
	public void set_CurrentGenerateDiscountCodeItemData(RelayMartDiscountCodeInfo value) { }

	// RVA: 0x4C44C94 Offset: 0x4C44C94 VA: 0x4C44C94
	public RelayMartSettingDesc get_RelayMartSettingDesc() { }

	// RVA: 0x4C44CF4 Offset: 0x4C44CF4 VA: 0x4C44CF4
	public void set_RelayMartSettingDesc(RelayMartSettingDesc value) { }

	// RVA: 0x4C44D64 Offset: 0x4C44D64 VA: 0x4C44D64
	public List<RelayMartShopDesc> get_RelayMartShopDescList() { }

	// RVA: 0x4C44DC4 Offset: 0x4C44DC4 VA: 0x4C44DC4
	public bool get_HasRebateWndAutoOpened() { }

	// RVA: 0x4C44E24 Offset: 0x4C44E24 VA: 0x4C44E24
	public void set_HasRebateWndAutoOpened(bool value) { }

	// RVA: 0x4C44E8C Offset: 0x4C44E8C VA: 0x4C44E8C
	public bool get_HasRebateBubbleShowed() { }

	// RVA: 0x4C44EEC Offset: 0x4C44EEC VA: 0x4C44EEC
	public void set_HasRebateBubbleShowed(bool value) { }

	// RVA: 0x4C44F54 Offset: 0x4C44F54 VA: 0x4C44F54
	public uint get_SelectedMartGoodsId() { }

	// RVA: 0x4C44FB4 Offset: 0x4C44FB4 VA: 0x4C44FB4
	public void set_SelectedMartGoodsId(uint value) { }

	// RVA: 0x4C4501C Offset: 0x4C4501C VA: 0x4C4501C
	public string get_DeepLinkDiscountCode() { }

	// RVA: 0x4C4507C Offset: 0x4C4507C VA: 0x4C4507C
	public void set_DeepLinkDiscountCode(string value) { }

	// RVA: 0x4C450E4 Offset: 0x4C450E4 VA: 0x4C450E4
	public string ConsumeDeepLinkDiscountCode() { }

	// RVA: 0x4C45188 Offset: 0x4C45188 VA: 0x4C45188
	public bool get_IsLobbyEntranceShowed() { }

	// RVA: 0x4C451E8 Offset: 0x4C451E8 VA: 0x4C451E8
	public void set_IsLobbyEntranceShowed(bool value) { }

	// RVA: 0x4C45250 Offset: 0x4C45250 VA: 0x4C45250
	public List<RelayMartSharedDiscountCode> get_SharedDiscountCodeList() { }

	// RVA: 0x4C452B0 Offset: 0x4C452B0 VA: 0x4C452B0
	public bool get_HasReuqestGetAccountRelayMartInfo() { }

	// RVA: 0x4C45310 Offset: 0x4C45310 VA: 0x4C45310
	public void set_HasReuqestGetAccountRelayMartInfo(bool value) { }

	// RVA: 0x4C45378 Offset: 0x4C45378 VA: 0x4C45378
	public ERelayMartDiscountCodeAddFrom get_CurrentLockedDiscountCodeAddFrom() { }

	// RVA: 0x4C453D8 Offset: 0x4C453D8 VA: 0x4C453D8
	public bool get_ShouldAutoTriggerPurchaseAfterCodeVerify() { }

	// RVA: 0x4C45438 Offset: 0x4C45438 VA: 0x4C45438
	public void set_ShouldAutoTriggerPurchaseAfterCodeVerify(bool value) { }

	// RVA: 0x4C454A0 Offset: 0x4C454A0 VA: 0x4C454A0
	public CSGetAccountRelayMartInfoRes get_MyAccountRelayMartInfo() { }

	// RVA: 0x4C45500 Offset: 0x4C45500 VA: 0x4C45500
	public void set_MyAccountRelayMartInfo(CSGetAccountRelayMartInfoRes value) { }

	// RVA: 0x4C45570 Offset: 0x4C45570 VA: 0x4C45570 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C455D0 Offset: 0x4C455D0 VA: 0x4C455D0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C45814 Offset: 0x4C45814 VA: 0x4C45814 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4C45884 Offset: 0x4C45884 VA: 0x4C45884
	public uint GetDiscountByLevel(uint level) { }

	// RVA: 0x4C4593C Offset: 0x4C4593C VA: 0x4C4593C
	public ulong GetRelayMartStartTime() { }

	// RVA: 0x4C459B4 Offset: 0x4C459B4 VA: 0x4C459B4
	public ulong GetRelayMartEndTime() { }

	// RVA: 0x4C45A2C Offset: 0x4C45A2C VA: 0x4C45A2C
	public bool IsRelayMartValidTime() { }

	// RVA: 0x4C45B30 Offset: 0x4C45B30 VA: 0x4C45B30
	public bool IsRelayMartEnabledForCurrentVersion() { }

	// RVA: 0x4C45BE0 Offset: 0x4C45BE0 VA: 0x4C45BE0
	public string GetSpecialBgCDN() { }

	// RVA: 0x4C45C88 Offset: 0x4C45C88 VA: 0x4C45C88
	public uint GetDiscountCodeDiscountValue() { }

	// RVA: 0x4C45D00 Offset: 0x4C45D00 VA: 0x4C45D00
	public uint GetDiamondReturnRatio() { }

	// RVA: 0x4C45D78 Offset: 0x4C45D78 VA: 0x4C45D78
	public string GetTitleCDN() { }

	// RVA: 0x4C45FB8 Offset: 0x4C45FB8 VA: 0x4C45FB8
	public string GetDefaultLanguageTitleCDN() { }

	// RVA: 0x4C46088 Offset: 0x4C46088 VA: 0x4C46088
	private string GetDefaultLanguage() { }

	// RVA: 0x4C45E28 Offset: 0x4C45E28 VA: 0x4C45E28
	private string GetLocalizedCDNUrl(string cdnUrl, string overrideLanguage) { }

	// RVA: 0x4C461B8 Offset: 0x4C461B8 VA: 0x4C461B8
	public RelayMartSharedDiscountCode GetCurrentDiscountCodeInfo() { }

	// RVA: 0x4C46218 Offset: 0x4C46218 VA: 0x4C46218
	public bool ShouldShowExtraOfficialCode() { }

	// RVA: 0x4C462C0 Offset: 0x4C462C0 VA: 0x4C462C0
	public void ResetLockDiscountCodeFailedTimes() { }

	// RVA: 0x4C46320 Offset: 0x4C46320 VA: 0x4C46320
	public void LockOfficialDiscountCode(string discountCode) { }

	// RVA: 0x4C464FC Offset: 0x4C464FC VA: 0x4C464FC
	public void UnlockOfficialDiscountCode() { }

	// RVA: 0x4C46744 Offset: 0x4C46744 VA: 0x4C46744
	public int GetCurrentShoppingCartCount() { }

	// RVA: 0x4C467DC Offset: 0x4C467DC VA: 0x4C467DC
	public List<uint> GetShoppingCartMartGoodsIdList() { }

	// RVA: 0x4C4683C Offset: 0x4C4683C VA: 0x4C4683C
	public List<RelayMartShopDesc> GetRelayMartShopDescList() { }

	// RVA: 0x4C4689C Offset: 0x4C4689C VA: 0x4C4689C
	public List<RelayMartShopDesc> GetShoppingCartItemList() { }

	// RVA: 0x4C46BE8 Offset: 0x4C46BE8 VA: 0x4C46BE8
	public List<RelayMartDiscountCodeInfo> GetDiscountCodeList() { }

	// RVA: 0x4C46C60 Offset: 0x4C46C60 VA: 0x4C46C60
	public List<RelayMartSharedDiscountCode> GetReceivedDiscountCodes() { }

	// RVA: 0x4C46CD8 Offset: 0x4C46CD8 VA: 0x4C46CD8
	public bool IsUsedOfficialDiscountCode() { }

	// RVA: 0x4C46D68 Offset: 0x4C46D68 VA: 0x4C46D68
	public uint GetClaimedDiamondSum() { }

	// RVA: 0x4C46DE0 Offset: 0x4C46DE0 VA: 0x4C46DE0
	public ERelayMartRewardPoolItemState GetRelayMartRewardPoolItemState(uint martGoodsId) { }

	// RVA: 0x4C470B8 Offset: 0x4C470B8 VA: 0x4C470B8
	public bool AddToShoppingCart(uint martGoodsId) { }

	// RVA: 0x4C47258 Offset: 0x4C47258 VA: 0x4C47258
	public bool RemoveFromShoppingCart(uint martGoodsId) { }

	// RVA: 0x4C47374 Offset: 0x4C47374 VA: 0x4C47374
	public int GetMaxShoppingCartCount() { }

	// RVA: 0x4C473D4 Offset: 0x4C473D4 VA: 0x4C473D4
	public float GetAccountRelayMartDiscountCodeShareTime(string discountCode, ulong accountID) { }

	// RVA: 0x4C47558 Offset: 0x4C47558 VA: 0x4C47558
	public void SetAccountRelayMartDiscountCodeShareTime(string dicountCode, ulong accountID, float time) { }

	// RVA: 0x4C476E8 Offset: 0x4C476E8 VA: 0x4C476E8
	public int GetShoppingCartPrice(bool withDiscount = false) { }

	// RVA: 0x4C477A4 Offset: 0x4C477A4 VA: 0x4C477A4
	public int GetShoppingCartPriceWithCurrentCount(int count, bool withDiscount = false) { }

	// RVA: 0x4C47C8C Offset: 0x4C47C8C VA: 0x4C47C8C
	public uint GetCurrentDiscountValue() { }

	// RVA: 0x4C47E3C Offset: 0x4C47E3C VA: 0x4C47E3C
	public uint GetCurrentDiscountValueWithCount(int count) { }

	// RVA: 0x4C47FC8 Offset: 0x4C47FC8 VA: 0x4C47FC8
	public int GetNextLevelSavingAmount() { }

	// RVA: 0x4C48234 Offset: 0x4C48234 VA: 0x4C48234
	public int GetCurrentTotalSavingAmount() { }

	// RVA: 0x4C483F8 Offset: 0x4C483F8 VA: 0x4C483F8
	public bool IsCurrentLockedDiscountCode(string discountCode) { }

	// RVA: 0x4C47BBC Offset: 0x4C47BBC VA: 0x4C47BBC
	public bool IsLockedDiscountCodeValid() { }

	// RVA: 0x4C48480 Offset: 0x4C48480 VA: 0x4C48480
	public bool CheckItemCanPurchase(uint martGoodsId) { }

	// RVA: 0x4C466C8 Offset: 0x4C466C8 VA: 0x4C466C8
	public bool CheckIsBackUpDiscountCode(string discountCode) { }

	// RVA: 0x4C48544 Offset: 0x4C48544 VA: 0x4C48544
	public string GetBackUpDiscountCodePrefix(string discountCode) { }

	// RVA: 0x4C48754 Offset: 0x4C48754 VA: 0x4C48754
	public uint GetCurrentUnuseRebateCount() { }

	// RVA: 0x4C48910 Offset: 0x4C48910 VA: 0x4C48910
	public bool CheckHasUnclaimedRebate() { }

	// RVA: 0x4C48AC8 Offset: 0x4C48AC8 VA: 0x4C48AC8
	public bool HasRelayMartActivity() { }

	// RVA: 0x4C48B38 Offset: 0x4C48B38 VA: 0x4C48B38
	public uint GetRelayMartSettingDescID() { }

	// RVA: 0x4C48BB0 Offset: 0x4C48BB0 VA: 0x4C48BB0
	public void CheckFirstShowRelayMartTips() { }

	// RVA: 0x4C48D28 Offset: 0x4C48D28 VA: 0x4C48D28
	public void SetFirstShowRelayMartTips() { }

	// RVA: 0x4C48EA0 Offset: 0x4C48EA0 VA: 0x4C48EA0
	public bool ShouldShowFreeDiamondPopup() { }

	// RVA: 0x4C48F38 Offset: 0x4C48F38 VA: 0x4C48F38
	private bool HasShownFreeDiamondPopup() { }

	// RVA: 0x4C490F8 Offset: 0x4C490F8 VA: 0x4C490F8
	public void SetFreeDiamondPopupShown() { }

	// RVA: 0x4C492BC Offset: 0x4C492BC VA: 0x4C492BC
	public void UpdateCanClaimRebateTips() { }

	// RVA: 0x4C49360 Offset: 0x4C49360 VA: 0x4C49360
	public bool CheckActivityEnded() { }

	// RVA: 0x4C494F4 Offset: 0x4C494F4 VA: 0x4C494F4
	public void ProcessRelayMartDesc(CSGetRelayMartDescRes relayMartDesc) { }

	// RVA: 0x4C4992C Offset: 0x4C4992C VA: 0x4C4992C
	public void RequestGetAccountRelayMartInfo(bool isForce = false) { }

	// RVA: 0x4C49C20 Offset: 0x4C49C20 VA: 0x4C49C20
	public void RequestLockRelayMartDiscountCode(string discountCode, bool showTips = false, ERelayMartDiscountCodeAddFrom addFrom = 0) { }

	// RVA: 0x4C49ECC Offset: 0x4C49ECC VA: 0x4C49ECC
	public void RequestUnlockRelayMartDiscountCode() { }

	// RVA: 0x4C4A108 Offset: 0x4C4A108 VA: 0x4C4A108
	public void RequestShareRelayMartDiscountCode(List<DiscountCodeShareSetting> discountCodeShareSettingList) { }

	// RVA: 0x4C4A398 Offset: 0x4C4A398 VA: 0x4C4A398
	public void RequestClaimRelayMartRebate(List<RelayMartDiscountCodeInfo> discountCodeInfoList) { }

	// RVA: 0x4C4A7E4 Offset: 0x4C4A7E4 VA: 0x4C4A7E4
	public void RequestGetRelayMartSharedDiscountCodes(bool isForce = false) { }

	// RVA: 0x4C4AB00 Offset: 0x4C4AB00 VA: 0x4C4AB00
	public void RequestBuyRelayMartGoods(List<uint> martGoodsIdList, string discountCode, bool useBackUpCode, bool isSendFriendAdd) { }

	// RVA: 0x4C4AE10 Offset: 0x4C4AE10 VA: 0x4C4AE10
	public RelayMartSharedDiscountCode GetOfficialDiscountCode() { }

	// RVA: 0x4C4B118 Offset: 0x4C4B118 VA: 0x4C4B118
	public void RequestShareFriendRelayMartDiscountCode(ulong friendAccountId, string discountCode) { }

	// RVA: 0x4C4B358 Offset: 0x4C4B358 VA: 0x4C4B358
	public void RequestCheckAvailableDiscountCodes(bool isForce = false) { }

	// RVA: 0x4C4B80C Offset: 0x4C4B80C VA: 0x4C4B80C
	public void UpdateFriendDiscountCodeShare(FriendRelayMartDiscountCodeShareNtf friendDiscountCodeShareNtf) { }

	// RVA: 0x4C4C308 Offset: 0x4C4C308 VA: 0x4C4C308
	public void UpdateDiscountCodeUsed(RelayMartDiscountCodeUsedNtf discountCodeUsedNtf) { }

	// RVA: 0x4C4C9A4 Offset: 0x4C4C9A4 VA: 0x4C4C9A4
	private void UpdateAllReceivedDiscountCodes() { }

	// RVA: 0x4C4BBA0 Offset: 0x4C4BBA0 VA: 0x4C4BBA0
	private void AddToAllReceivedDiscountCodes(FriendRelayMartDiscountCodeShareNtf friendDiscountCodeShareNtf) { }

	// RVA: 0x4C4CCEC Offset: 0x4C4CCEC VA: 0x4C4CCEC
	private void UpdateReceivedDiscountCodesByAvailableCodes(List<string> availableCodes) { }

	// RVA: 0x4C46F04 Offset: 0x4C46F04 VA: 0x4C46F04
	private bool CheckItemIsOwnedOrSoldOut(uint martGoodsId) { }

	// RVA: 0x4C4D06C Offset: 0x4C4D06C VA: 0x4C4D06C
	private void ProcessAccountRelayMartInfo() { }

	// RVA: 0x4C4D28C Offset: 0x4C4D28C VA: 0x4C4D28C
	private void UpdateOffcialAvailableCodes() { }

	// RVA: 0x4C4D520 Offset: 0x4C4D520 VA: 0x4C4D520
	private void UpdateMyAccountRelayMartInfo(CSBuyRelayMartGoodsRes buyRelayMartGoodsRes) { }

	// RVA: 0x4C4D8D8 Offset: 0x4C4D8D8 VA: 0x4C4D8D8
	private void TryRemoveDiscountShare(string discountCode) { }

	// RVA: 0x4C4DC10 Offset: 0x4C4DC10 VA: 0x4C4DC10
	private void ShowReward(List<ExchangedAward> awardlist, List<uint> martGoodsIdList) { }

	// RVA: 0x4C4BDEC Offset: 0x4C4BDEC VA: 0x4C4BDEC
	private void UpdateGameAssistantCodeData() { }

	// RVA: 0x4C4C558 Offset: 0x4C4C558 VA: 0x4C4C558
	private void UpdateGameAssistantRebateData() { }

	// RVA: 0x4C4B884 Offset: 0x4C4B884 VA: 0x4C4B884
	private void UpdateMyReceiveDiscountCode(FriendRelayMartDiscountCodeShareNtf friendDiscountCodeShareNtf) { }

	// RVA: 0x4C4C380 Offset: 0x4C4C380 VA: 0x4C4C380
	private void UpdateMyAccountRelayMartInfoRebate(RelayMartDiscountCodeUsedNtf discountCodeUsedNtf) { }

	// RVA: 0x4C4E264 Offset: 0x4C4E264 VA: 0x4C4E264
	private void CheckSendAddFriendRequest(bool isSendFriendAdd) { }

	// RVA: 0x4C4E4AC Offset: 0x4C4E4AC VA: 0x4C4E4AC
	private void UpdateMyAccountRelayMartDiscountCodeShareStatus(List<DiscountCodeShareSetting> discountCodeShareSettingList) { }

	// RVA: 0x4C4E8DC Offset: 0x4C4E8DC VA: 0x4C4E8DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4C4EB84 Offset: 0x4C4EB84 VA: 0x4C4EB84
	private void <RequestUnlockRelayMartDiscountCode>b__164_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4C4EDBC Offset: 0x4C4EDBC VA: 0x4C4EDBC
	private void <RequestShareFriendRelayMartDiscountCode>b__170_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4C4EF2C Offset: 0x4C4EF2C VA: 0x4C4EF2C
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4C4EF34 Offset: 0x4C4EF34 VA: 0x4C4EF34
	public void <>iFixBaseProxy_Login(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass162_0 // TypeDefIndex: 26922
{

	// Fields
	public UIModelRelayMart <>4__this; // 0x10
	public ulong currentTimeStamp; // 0x18

	// Methods

	// RVA: 0x4CBDAB8 Offset: 0x4CBDAB8 VA: 0x4CBDAB8
	public void .ctor() { }

	// RVA: 0x4CBDAC0 Offset: 0x4CBDAC0 VA: 0x4CBDAC0
	internal void <RequestGetAccountRelayMartInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass163_0 // TypeDefIndex: 26923
{

	// Fields
	public UIModelRelayMart <>4__this; // 0x10
	public string discountCode; // 0x18
	public ERelayMartDiscountCodeAddFrom addFrom; // 0x20
	public bool showTips; // 0x24

	// Methods

	// RVA: 0x4CBDD54 Offset: 0x4CBDD54 VA: 0x4CBDD54
	public void .ctor() { }

	// RVA: 0x4CBDD5C Offset: 0x4CBDD5C VA: 0x4CBDD5C
	internal void <RequestLockRelayMartDiscountCode>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass165_0 // TypeDefIndex: 26924
{

	// Fields
	public UIModelRelayMart <>4__this; // 0x10
	public List<DiscountCodeShareSetting> discountCodeShareSettingList; // 0x18

	// Methods

	// RVA: 0x4CBE37C Offset: 0x4CBE37C VA: 0x4CBE37C
	public void .ctor() { }

	// RVA: 0x4CBE384 Offset: 0x4CBE384 VA: 0x4CBE384
	internal void <RequestShareRelayMartDiscountCode>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass166_0 // TypeDefIndex: 26925
{

	// Fields
	public UIModelRelayMart <>4__this; // 0x10
	public List<RelayMartDiscountCodeInfo> discountCodeInfoList; // 0x18

	// Methods

	// RVA: 0x4CBE560 Offset: 0x4CBE560 VA: 0x4CBE560
	public void .ctor() { }

	// RVA: 0x4CBE568 Offset: 0x4CBE568 VA: 0x4CBE568
	internal void <RequestClaimRelayMartRebate>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass167_0 // TypeDefIndex: 26926
{

	// Fields
	public UIModelRelayMart <>4__this; // 0x10
	public ulong currentTimeStamp; // 0x18

	// Methods

	// RVA: 0x4CBE8D8 Offset: 0x4CBE8D8 VA: 0x4CBE8D8
	public void .ctor() { }

	// RVA: 0x4CBE8E0 Offset: 0x4CBE8E0 VA: 0x4CBE8E0
	internal void <RequestGetRelayMartSharedDiscountCodes>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass168_0 // TypeDefIndex: 26927
{

	// Fields
	public UIModelRelayMart <>4__this; // 0x10
	public string discountCode; // 0x18
	public bool isSendFriendAdd; // 0x20
	public List<uint> martGoodsIdList; // 0x28

	// Methods

	// RVA: 0x4CBEB0C Offset: 0x4CBEB0C VA: 0x4CBEB0C
	public void .ctor() { }

	// RVA: 0x4CBEB14 Offset: 0x4CBEB14 VA: 0x4CBEB14
	internal void <RequestBuyRelayMartGoods>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass171_0 // TypeDefIndex: 26928
{

	// Fields
	public UIModelRelayMart <>4__this; // 0x10
	public ulong currentTimeStamp; // 0x18

	// Methods

	// RVA: 0x4CBEE44 Offset: 0x4CBEE44 VA: 0x4CBEE44
	public void .ctor() { }

	// RVA: 0x4CBEE4C Offset: 0x4CBEE4C VA: 0x4CBEE4C
	internal void <RequestCheckAvailableDiscountCodes>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass174_0 // TypeDefIndex: 26929
{

	// Fields
	public RelayMartSharedDiscountCode receivedCode; // 0x10

	// Methods

	// RVA: 0x4CBF0B8 Offset: 0x4CBF0B8 VA: 0x4CBF0B8
	public void .ctor() { }

	// RVA: 0x4CBF0C0 Offset: 0x4CBF0C0 VA: 0x4CBF0C0
	internal bool <UpdateAllReceivedDiscountCodes>b__0(RelayMartSharedDiscountCode code) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass175_0 // TypeDefIndex: 26930
{

	// Fields
	public FriendRelayMartDiscountCodeShareNtf friendDiscountCodeShareNtf; // 0x10

	// Methods

	// RVA: 0x4CBF0EC Offset: 0x4CBF0EC VA: 0x4CBF0EC
	public void .ctor() { }

	// RVA: 0x4CBF0F4 Offset: 0x4CBF0F4 VA: 0x4CBF0F4
	internal bool <AddToAllReceivedDiscountCodes>b__0(RelayMartSharedDiscountCode code) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass181_0 // TypeDefIndex: 26931
{

	// Fields
	public string discountCode; // 0x10

	// Methods

	// RVA: 0x4CBF120 Offset: 0x4CBF120 VA: 0x4CBF120
	public void .ctor() { }

	// RVA: 0x4CBF128 Offset: 0x4CBF128 VA: 0x4CBF128
	internal bool <TryRemoveDiscountShare>b__0(RelayMartSharedDiscountCode code) { }

	// RVA: 0x4CBF14C Offset: 0x4CBF14C VA: 0x4CBF14C
	internal bool <TryRemoveDiscountShare>b__1(RelayMartSharedDiscountCode code) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass182_0 // TypeDefIndex: 26932
{

	// Fields
	public bool closeActionInvoked; // 0x10

	// Methods

	// RVA: 0x4CBF170 Offset: 0x4CBF170 VA: 0x4CBF170
	public void .ctor() { }

	// RVA: 0x4CBF178 Offset: 0x4CBF178 VA: 0x4CBF178
	internal void <ShowReward>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass185_0 // TypeDefIndex: 26933
{

	// Fields
	public FriendRelayMartDiscountCodeShareNtf friendDiscountCodeShareNtf; // 0x10

	// Methods

	// RVA: 0x4CBF218 Offset: 0x4CBF218 VA: 0x4CBF218
	public void .ctor() { }

	// RVA: 0x4CBF220 Offset: 0x4CBF220 VA: 0x4CBF220
	internal bool <UpdateMyReceiveDiscountCode>b__0(RelayMartSharedDiscountCode code) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass186_0 // TypeDefIndex: 26934
{

	// Fields
	public RelayMartDiscountCodeUsedNtf discountCodeUsedNtf; // 0x10

	// Methods

	// RVA: 0x4CBF24C Offset: 0x4CBF24C VA: 0x4CBF24C
	public void .ctor() { }

	// RVA: 0x4CBF254 Offset: 0x4CBF254 VA: 0x4CBF254
	internal bool <UpdateMyAccountRelayMartInfoRebate>b__0(RelayMartDiscountCodeInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass188_0 // TypeDefIndex: 26935
{

	// Fields
	public DiscountCodeShareSetting shareSetting; // 0x10

	// Methods

	// RVA: 0x4CBF280 Offset: 0x4CBF280 VA: 0x4CBF280
	public void .ctor() { }

	// RVA: 0x4CBF288 Offset: 0x4CBF288 VA: 0x4CBF288
	internal bool <UpdateMyAccountRelayMartDiscountCodeShareStatus>b__0(RelayMartDiscountCodeInfo info) { }
}
