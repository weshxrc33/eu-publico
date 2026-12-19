// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class ItemUtil // TypeDefIndex: 24435
{

	// Fields
	public const int INVALID = 0;
	public const uint UNLIMITED = 522209635;
	public const string GOLDRES = "Icon_Signin_Gold";
	public const string GOLDBIGRES = "Icon_Signin_Gold_big";
	public const string DIAMOND_RES = "Icon_Signin_Diamond";
	public const string DIAMOND_BIGRES = "Icon_Signin_Diamond_big";
	public const string SPECIAL_RES = "Icon_Signin_CBelite";
	public const string SPECIAL_BIGRES = "Icon_Signin_CBelite_big";
	public const string EXP_RES = "Icon_Exp";
	public const string EXP_BIGRES = "Icon_Exp_big";
	public const string GOLD_NAME = "TXT_CURRENCY_GOLD_TITLE";
	public const string DIAMOND_NAME = "TXT_CURRENCY_DIAMOND_TITLE";
	public const string SPECIAL_NAME = "TXT_ANNOUCEMENT_REWARD_SPECIAL";
	public const string EXP_NAME = "TXT_EXP_TITLE";
	public const string DIAMOND_DESC = "TXT_OB7_GXQ_CURRENCY_DIAMOND_DESC";
	public const string GOLD_DESC = "TXT_OB7_GXQ_CURRENCY_GOLD_DESC";
	public const string EXP_DESC = "TXT_OB7_GXQ_EXP_DESC";
	public const string BP_EMOTE_RES = "UI_BP_New_Icon01";
	public const string BP_EMOTE_NAME = "T_43_C_BP_EMOTE";
	public const string BP_EMOTE_DESC = "T_43_C_BP_EMOTE_TEXT";
	public const string BP_REPURCHASE_RES = "UI_BP_New_Icon02";
	public const string BP_REPURCHASE_NAME = "T_43_C_BP_REPURCHASE";
	public const string BP_REPURCHASE_DESC = "T_43_C_BP_REPURCHASE_TEXT";
	public const string BP_KILL_RES = "UI_BP_New_Icon03";
	public const string BP_KILL_NAME = "T_43_C_BP_ELIMINATION";
	public const string BP_KILL_DESC = "T_37_FH_BP_PREMIUM_RULE2";
	public const string BP_COLLECTION_NAME = "T_43_C_BP_BADGE";
	public const string BP_COLLECTION_DESC = "T_37_FH_BP_PREMIUM_RULE1";
	public const string RANK_YEAR_CHEST_RES = "FF_UI_Rank_new01_128Box";
	public const string RANK_YEAR_CHEST_NAME = "T_55_LYF_RANKYEAR_SUPPLY_NAME";
	public const string RANK_YEAR_CHEST_DESC = "T_56_LYF_RANKYEAR_SUPPLY_INTRO";
	public const int SIGHT_HOLOGRAPHIC_ID = 533;
	public const int SIGHT_RED_DOT_ID = 532;
	public const int SIGHT_2_ID = 534;
	public const int SIGHT_4_ID = 535;
	public const int SIGHT_8_ID = 536;

	// Methods

	[IDTag(1)]
	// RVA: 0x43A3190 Offset: 0x43A3190 VA: 0x43A3190
	public static void SetQuantityString(UILabel m_Label, BaseItemInfo data, bool ShowExpireDayOnly = false, bool IsShowExpireTime = true, bool isCheckBundleTimeExternal = false) { }

	[IDTag(0)]
	// RVA: 0x43A2B2C Offset: 0x43A2B2C VA: 0x43A2B2C
	public static void SetQuantityString(UILabel time, UILabel num, BaseItemInfo data, bool ignoreOne = true, bool forceShowtime = false) { }

	// RVA: 0x43A355C Offset: 0x43A355C VA: 0x43A355C
	public static void SetQuantityLimitString(UILabel time, BaseItemInfo data, bool isCheckBundleTimeExternal = false) { }

	// RVA: 0x43A6B8C Offset: 0x43A6B8C VA: 0x43A6B8C
	public static string GetLimitStringByTime(uint deltaTime) { }

	// RVA: 0x43A659C Offset: 0x43A659C VA: 0x43A659C
	public static string GetExpireTimeString(uint expireTime, bool showExpireDayOnly = true, bool needAddOneDay = false) { }

	// RVA: 0x43A6DC0 Offset: 0x43A6DC0 VA: 0x43A6DC0
	public static string GetItemAvalibleTime(uint expireTime) { }

	// RVA: 0x43A71AC Offset: 0x43A71AC VA: 0x43A71AC
	public static List<BaseItemInfo> GetBaseItemInfoListByTcpAward(AwardDataTCP award) { }

	// RVA: 0x43A87C8 Offset: 0x43A87C8 VA: 0x43A87C8
	public static bool CheckHasAward(AwardData a) { }

	// RVA: 0x43A8928 Offset: 0x43A8928 VA: 0x43A8928
	public static List<BaseItemInfo> GetBaseItemInfoListByAward(AwardData a) { }

	[IDTag(2)]
	// RVA: 0x43A9498 Offset: 0x43A9498 VA: 0x43A9498
	public static List<BooyahPassBaseItemData> MergeSameItemInfo(List<BooyahPassBaseItemData> list) { }

	[IDTag(1)]
	// RVA: 0x43A9F38 Offset: 0x43A9F38 VA: 0x43A9F38
	public static List<BaseItemInfo> MergeSameItemInfo(List<BaseItemInfo> list) { }

	// RVA: 0x43AA5E0 Offset: 0x43AA5E0 VA: 0x43AA5E0
	public static bool IsBigAwardshow(uint itemid, bool isBundleItem = false, bool isAutoOpenBundle = false) { }

	// RVA: 0x43AABD0 Offset: 0x43AABD0 VA: 0x43AABD0
	public static bool IsCommonFeatureShowItem(uint itemid) { }

	[IDTag(3)]
	// RVA: 0x43AADD4 Offset: 0x43AADD4 VA: 0x43AADD4
	public static List<AwardDesc> MergeSameItemInfo(List<AwardDesc> list) { }

	// RVA: 0x43AB244 Offset: 0x43AB244 VA: 0x43AB244
	public static List<CommonRewardItemInfo> MergeOptionalBundle(List<CommonRewardItemInfo> list) { }

	// RVA: 0x43AB754 Offset: 0x43AB754 VA: 0x43AB754
	public static void SetItemDataForRewardList(List<CommonRewardItemInfo> list) { }

	[IDTag(0)]
	// RVA: 0x43AB8C8 Offset: 0x43AB8C8 VA: 0x43AB8C8
	public static List<CommonRewardItemInfo> MergeSameItemInfo(List<CommonRewardItemInfo> list, bool needMergeWeaponSkin = false) { }

	// RVA: 0x43AC1F0 Offset: 0x43AC1F0 VA: 0x43AC1F0
	private static void MergeSameSourceItemNew(Dictionary<ulong, CommonRewardItemInfo> mergeInfoIDIdToRewardInfo, CommonRewardItemInfo item) { }

	// RVA: 0x43AC408 Offset: 0x43AC408 VA: 0x43AC408
	public static ulong GetOptionalTaskExchangePrizeItemID(AwardDesc award, uint rowID) { }

	// RVA: 0x43AC4DC Offset: 0x43AC4DC VA: 0x43AC4DC
	public static ulong ProcessOptionalTaskExchangePrizeItemID(uint itemID, uint rowID) { }

	// RVA: 0x43AC5D8 Offset: 0x43AC5D8 VA: 0x43AC5D8
	public static void ProcessCommonRewardItemID(CommonRewardItemInfo info) { }

	// RVA: 0x43AC814 Offset: 0x43AC814 VA: 0x43AC814
	public static string GetLabelColor(int type) { }

	// RVA: 0x43A383C Offset: 0x43A383C VA: 0x43A383C
	public static Color GetColorByQuality(int q) { }

	// RVA: 0x43AC9C8 Offset: 0x43AC9C8 VA: 0x43AC9C8
	public static bool IsSightingTelescope(int itemID) { }

	// RVA: 0x43ACA30 Offset: 0x43ACA30 VA: 0x43ACA30
	public static string SightScopeDisplayName(int itemID) { }

	// RVA: 0x43A692C Offset: 0x43A692C VA: 0x43A692C
	public static bool IsStackItem(BaseItemInfo data) { }

	// RVA: 0x43A6168 Offset: 0x43A6168 VA: 0x43A6168
	public static bool IsOnlyShowNumItem(uint itemID) { }

	// RVA: 0x43A62EC Offset: 0x43A62EC VA: 0x43A62EC
	public static bool IsShowNumAndHideTimeItem(uint itemID) { }

	// RVA: 0x43ACBD4 Offset: 0x43ACBD4 VA: 0x43ACBD4
	public static bool IsShowItemEndTimeWithDesc(byte itemSubType) { }

	// RVA: 0x43A9DD0 Offset: 0x43A9DD0 VA: 0x43A9DD0
	public static BaseItemInfo GetDiffInfoByType(ESpecialItemWithoutDataType type, uint count) { }

	// RVA: 0x43ACC4C Offset: 0x43ACC4C VA: 0x43ACC4C
	public static bool CheckShowCdnBySpecialType(ESpecialItemWithoutDataType type) { }

	// RVA: 0x43AD3DC Offset: 0x43AD3DC VA: 0x43AD3DC
	public static Color GetInGameShopItemRareColor(uint rare) { }

	// RVA: 0x43AD490 Offset: 0x43AD490 VA: 0x43AD490
	public static string GetRareTypeLabelColor(EInventory.RareType rare) { }

	[IDTag(0)]
	// RVA: 0x43AD610 Offset: 0x43AD610 VA: 0x43AD610
	public static List<CommonRewardItemInfo> GetItemListFromExchangeAwardData(ExchangeChangeData exchangeChangeData, out AutoOpenBoxBundleData autoOpenBoxBundleData, out string transferHint, bool protectBPCards = false) { }

	[IDTag(1)]
	// RVA: 0x43AF210 Offset: 0x43AF210 VA: 0x43AF210
	public static List<CommonRewardItemInfo> GetItemListFromExchangeAwardData(List<ExchangedAward> exchangeAwardList, AwardData awardData, out AutoOpenBoxBundleData autoOpenBoxBundleData, out string transferHint) { }

	// RVA: 0x43AE090 Offset: 0x43AE090 VA: 0x43AE090
	private static void GetResFromExchangeAwardData(List<ExchangedAward> exchangeAwardList, AutoOpenBoxBundleData autoOpenBoxBundleData, List<CommonRewardItemInfo> originAwardList, List<CommonRewardItemInfo> fromBoxAwardList, List<CommonRewardItemInfo> fromBundleAwardList, Dictionary<uint, int> dicReturnIDToReturnNum, out int bundleBoxCoinNum, out int bundleBoxGemNum) { }

	// RVA: 0x43AEE68 Offset: 0x43AEE68 VA: 0x43AEE68
	public static List<CommonRewardItemInfo> FilterRwardList(List<CommonRewardItemInfo> originRewardList, List<Item> delAwardsList, bool protectBPCards = false) { }

	// RVA: 0x43AF97C Offset: 0x43AF97C VA: 0x43AF97C
	public static List<CommonRewardItemInfo> CommonRewardItemInfosDeepCopy(List<CommonRewardItemInfo> commonRewardItemInfoList) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ItemShareType // TypeDefIndex: 24433
{

	// Fields
	public int value__; // 0x0
	public const ItemUtil.ItemShareType None = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ItemQualityType // TypeDefIndex: 24434
{

	// Fields
	public int value__; // 0x0
	public const ItemUtil.ItemQualityType Grey = 1;
	public const ItemUtil.ItemQualityType Green = 2;
	public const ItemUtil.ItemQualityType Blue = 3;
	public const ItemUtil.ItemQualityType Purple = 4;
	public const ItemUtil.ItemQualityType Orange = 5;
	public const ItemUtil.ItemQualityType Red = 7;
	public const ItemUtil.ItemQualityType PurplePlus = 8;
	public const ItemUtil.ItemQualityType OrangePlus = 9;
}
