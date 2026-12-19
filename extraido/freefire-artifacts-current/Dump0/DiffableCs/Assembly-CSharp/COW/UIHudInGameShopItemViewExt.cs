// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudInGameShopItemViewExt : UIHudInGameShopItemView // TypeDefIndex: 31954
{

	// Fields
	public static readonly Color LimitColor; // 0x0
	public static readonly Color RareItemNameColor; // 0x10
	public static readonly Color DiscountPriceColor; // 0x20
	private BitArrayBoolean m_ShowGraySprite; // 0x358
	public const uint ISUNLOCK = 1;
	public const uint TOKEN_LACK = 2;
	public const uint CAPACITY_LACK = 4;
	public const uint LIMIT_LACK = 8;
	public const uint PLIERS_NOTOK = 16;
	public const uint IN_CD = 32;
	public const uint NOT_MY_TURN = 64;
	public const uint POINT_LACK = 128;
	public const uint GAMEMISSION_LOCK = 256;
	public const uint TIME_LIMIT = 512;
	public const uint BATTLE_LEVEL_LIMIT = 1024;
	public const uint BATTLE_STYLE_ABILITY_LIMIT = 2048;
	public const uint BOOYAH_BOUNTY_LIMIT = 4096;
	public const uint EP_FULL = 8192;
	public const uint TEAM_LIMIT_LACK = 16384;
	public const uint CS_ABILITY_POINT_SINGLE_PURCHASE_LIMIT = 32768;
	public const uint START_SALE_TIME_LIMIT = 65536;
	public const uint OLD_FF_LIMIT = 131072;
	public UITimeLabelHelper m_TimeHelper; // 0x360
	public UITimeLabelHelper m_LimitTimer; // 0x368
	private bool m_StaticInited; // 0x370
	public uint m_CSMysteryBoxVFXHolder; // 0x374
	private bool m_HasDiscountPrice; // 0x378
	private Vector3 m_ItemSpriteScale; // 0x37C
	private Quaternion m_ItemSpriteRotation; // 0x388

	// Methods

	// RVA: 0x548D27C Offset: 0x548D27C VA: 0x548D27C
	public void OnInit() { }

	// RVA: 0x548D730 Offset: 0x548D730 VA: 0x548D730
	public void ResetForRecycle() { }

	// RVA: 0x548DB64 Offset: 0x548DB64 VA: 0x548DB64
	public void SetUIData(CHJDJHMPOJG itemData1, uint count1, bool showSkin = false, CHJDJHMPOJG itemData2, uint price = 0, uint quality = 0, bool hasBonus = false, bool isLimited = false, bool showNewTag = false, bool showCoin = true, UIHudInGameShopItemViewExt.CoinIconType coinType = 1, bool forceInit = false, bool showNewbieRecommendIcon = false, bool hidePrice = false, bool showNewTagIcon = false, bool isTeamLimited = false, bool isSurpriseItem = false, uint originalPrice = 0, bool useResShowImage = false) { }

	// RVA: 0x548F304 Offset: 0x548F304 VA: 0x548F304
	private void OnItemSpriteSetSpriteNameAsyncSuccess() { }

	// RVA: 0x548F274 Offset: 0x548F274 VA: 0x548F274
	private void ForceUpdateAnchorsWhenItemChange() { }

	// RVA: 0x548F418 Offset: 0x548F418 VA: 0x548F418
	public void RefreshPriceAndLimit(uint price, bool isLimited) { }

	// RVA: 0x548EEA0 Offset: 0x548EEA0 VA: 0x548EEA0
	private void SetImageInOtherAtlas(bool hasBonus, bool showNewTag) { }

	// RVA: 0x548F544 Offset: 0x548F544 VA: 0x548F544
	public void UpdateGrayCondition(uint condType, bool condValue, bool playFadeOut = false) { }

	// RVA: 0x548F7D4 Offset: 0x548F7D4 VA: 0x548F7D4
	private void SetBooyahBountyIcon() { }

	// RVA: 0x548F9CC Offset: 0x548F9CC VA: 0x548F9CC
	public bool IsAvailable() { }

	// RVA: 0x548D850 Offset: 0x548D850 VA: 0x548D850
	public void RefreshShortCoinStatus(bool shortCoin) { }

	// RVA: 0x548D9AC Offset: 0x548D9AC VA: 0x548D9AC
	public void RefreshLimiteStatus(bool isLimited) { }

	// RVA: 0x548DA88 Offset: 0x548DA88 VA: 0x548DA88
	public void RefreshTeamLimiteStatus(bool isLimited) { }

	// RVA: 0x548EDC8 Offset: 0x548EDC8 VA: 0x548EDC8
	public static string GetCoinIconByType(UIHudInGameShopItemViewExt.CoinIconType iconType) { }

	// RVA: 0x548FA34 Offset: 0x548FA34 VA: 0x548FA34
	public static bool ShouldUseStoreShowImage(CHJDJHMPOJG itemData) { }

	// RVA: 0x548EC0C Offset: 0x548EC0C VA: 0x548EC0C
	public static Vector3 GetStoreShowImageItemSpriteScale() { }

	// RVA: 0x548ED1C Offset: 0x548ED1C VA: 0x548ED1C
	public static Quaternion GetStoreShowImageItemSpriteRotation() { }

	// RVA: 0x548FC04 Offset: 0x548FC04 VA: 0x548FC04
	private static bool IsWeaponUpgradeInfoItem(uint itemId) { }

	// RVA: 0x548FD38 Offset: 0x548FD38 VA: 0x548FD38
	private static bool IsWeaponPreviewReplacerItem(CHJDJHMPOJG itemData) { }

	// RVA: 0x548FEC8 Offset: 0x548FEC8 VA: 0x548FEC8
	private static bool IsWeaponReplacerItem(uint itemId) { }

	// RVA: 0x548FE20 Offset: 0x548FE20 VA: 0x548FE20
	private static bool IsWeaponItem(uint itemId) { }

	// RVA: 0x548EFF8 Offset: 0x548EFF8 VA: 0x548EFF8
	public void RefreshNewTag(uint itemID) { }

	// RVA: 0x549014C Offset: 0x549014C VA: 0x549014C
	public void Update() { }

	// RVA: 0x5490248 Offset: 0x5490248 VA: 0x5490248
	public void .ctor() { }

	// RVA: 0x549034C Offset: 0x549034C VA: 0x549034C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x54903C8 Offset: 0x54903C8 VA: 0x54903C8
	private void <UpdateGrayCondition>b__37_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CoinIconType // TypeDefIndex: 31953
{

	// Fields
	public int value__; // 0x0
	public const UIHudInGameShopItemViewExt.CoinIconType ExchangeToken = 0;
	public const UIHudInGameShopItemViewExt.CoinIconType ShopCoin = 1;
	public const UIHudInGameShopItemViewExt.CoinIconType TrainingToken = 2;
	public const UIHudInGameShopItemViewExt.CoinIconType PVEToken = 3;
}
