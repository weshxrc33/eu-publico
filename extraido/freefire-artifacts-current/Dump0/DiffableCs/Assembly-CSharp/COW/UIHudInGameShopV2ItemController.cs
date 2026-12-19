// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudInGameShopV2ItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 17190
{

	// Fields
	private static readonly Color32 m_PurchaseLimitedTextColor; // 0x0
	private static readonly Color32 m_PurchaseNotLimitedTextColor; // 0x4
	private static readonly Color32 m_PurchaseLimitedBgColor; // 0x8
	private static readonly Color32 m_PurchaseNotLimitedBgColor; // 0xC
	private static readonly Color32 m_ContrastItemNameColor; // 0x10
	private static readonly Color32 m_RareItemNameColor; // 0x14
	private static readonly Color32 m_DefaultItemNameColor; // 0x18
	public static readonly Color DiscountPriceColor; // 0x1C
	private const float m_UnderMaskGroupActiveMaskAlpha = 0.7;
	private const float m_UnderMaskGroupNoMaskAlpha = 1;
	private const string m_NIP26ReviveCardBgResName = "FF_UI_NIP26_GP_Fuhuokabg";
	private JNGDAKAEFCJ m_ParentShopType; // 0xAC
	private UIHudInGameShopV2ItemView m_View; // 0xB0
	private HPNFKCFLLDJ m_ItemInfo; // 0xB8
	private UITimeLabelHelper m_LimitTimer; // 0xC0
	private Action<bool> m_OnGrayMaskActiveStateChanged; // 0xC8
	private readonly BitArrayBoolean m_GrayMaskVisibility; // 0xD0
	private bool m_HasDiscount; // 0xD8
	private UITimeLabelHelper m_StartSaleLimitTimer; // 0xE0
	private uint m_POIMissionTagEffectID; // 0xE8
	private UIHudShopV2ItemPOIMissionTag m_POIMissionTag; // 0xF0
	private Vector3 m_ItemSpriteScale; // 0xF8
	private Quaternion m_ItemSpriteRotation; // 0x104

	// Methods

	// RVA: 0x2129F90 Offset: 0x2129F90 VA: 0x2129F90
	public static ResourceID GetResourceID() { }

	// RVA: 0x212A03C Offset: 0x212A03C VA: 0x212A03C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x212A6BC Offset: 0x212A6BC VA: 0x212A6BC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x212A8D0 Offset: 0x212A8D0 VA: 0x212A8D0
	private void Update() { }

	// RVA: 0x212A9E4 Offset: 0x212A9E4 VA: 0x212A9E4 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x212AED4 Offset: 0x212AED4 VA: 0x212AED4 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x212AF6C Offset: 0x212AF6C VA: 0x212AF6C Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x212A5B8 Offset: 0x212A5B8 VA: 0x212A5B8
	private void AddEventDelegates() { }

	// RVA: 0x212AFDC Offset: 0x212AFDC VA: 0x212AFDC
	private void OnItemBtnClicked() { }

	// RVA: 0x212B17C Offset: 0x212B17C VA: 0x212B17C
	private static string GetDisplayedPriceContent(int priceForDisplay) { }

	// RVA: 0x212B260 Offset: 0x212B260 VA: 0x212B260
	private bool IsCustomizedStyle() { }

	// RVA: 0x212B384 Offset: 0x212B384 VA: 0x212B384
	private void OnLimitTimerFinish() { }

	// RVA: 0x212B508 Offset: 0x212B508 VA: 0x212B508
	private UITimeLabelHelper EnsureLimitTimerCreated() { }

	// RVA: 0x212B654 Offset: 0x212B654 VA: 0x212B654
	private void OnStartSaleLimitTimerFinish() { }

	// RVA: 0x212B768 Offset: 0x212B768 VA: 0x212B768
	private UITimeLabelHelper EnsureStartSaleLimitTimerCreated() { }

	// RVA: 0x212AB80 Offset: 0x212AB80 VA: 0x212AB80
	private void ResetMembersBeforePopulate() { }

	// RVA: 0x212A28C Offset: 0x212A28C VA: 0x212A28C
	private void SetupDefaultState() { }

	// RVA: 0x212B8AC Offset: 0x212B8AC VA: 0x212B8AC
	private void SetTopRightContentActive(UIHudInGameShopV2ItemController.TopRightContent content) { }

	// RVA: 0x212B9D4 Offset: 0x212B9D4 VA: 0x212B9D4
	private UIHudInGameShopV2ItemController.TopRightContent GetTargetTopRightContent() { }

	// RVA: 0x212BD58 Offset: 0x212BD58 VA: 0x212BD58
	private UIHudInGameShopV2ItemController.BackgroundStyle GetBackgroundStyle(CHJDJHMPOJG itemData) { }

	// RVA: 0x212BF68 Offset: 0x212BF68 VA: 0x212BF68
	private Color GetItemNameColor(CHJDJHMPOJG itemData) { }

	// RVA: 0x212C0D4 Offset: 0x212C0D4 VA: 0x212C0D4
	private void CheckTokenLackGrayCondition() { }

	// RVA: 0x212C19C Offset: 0x212C19C VA: 0x212C19C
	private void CheckTimeLimitGrayCondition() { }

	// RVA: 0x212C24C Offset: 0x212C24C VA: 0x212C24C
	private void CheckStartSaleTimeLimitGrayCondition() { }

	// RVA: 0x212C2FC Offset: 0x212C2FC VA: 0x212C2FC
	private void CheckLimitLackGrayCondition() { }

	// RVA: 0x212C3F4 Offset: 0x212C3F4 VA: 0x212C3F4
	private void CheckCapacityLackGrayCondition() { }

	// RVA: 0x212C4D4 Offset: 0x212C4D4 VA: 0x212C4D4
	private void CheckGameMissionLockGrayCondition() { }

	// RVA: 0x212CAD0 Offset: 0x212CAD0 VA: 0x212CAD0
	private void CheckBattleStyleAbilityGrayCondition() { }

	// RVA: 0x212CD34 Offset: 0x212CD34 VA: 0x212CD34
	private void CheckOldFFLimitedGrayCondition() { }

	// RVA: 0x212B3EC Offset: 0x212B3EC VA: 0x212B3EC
	private void UpdateGrayCondition(uint condType, bool condValue) { }

	// RVA: 0x212CF9C Offset: 0x212CF9C VA: 0x212CF9C
	private void OnGrayMaskActiveStateChanged(bool active) { }

	// RVA: 0x212CECC Offset: 0x212CECC VA: 0x212CECC
	private void OnGrayConditionValueUpdated(uint condType, bool condValue) { }

	// RVA: 0x212D8D4 Offset: 0x212D8D4 VA: 0x212D8D4
	private void UpdateItemName(CHJDJHMPOJG itemData) { }

	// RVA: 0x212D9CC Offset: 0x212D9CC VA: 0x212D9CC
	private void UpdateItemCount() { }

	// RVA: 0x212DB24 Offset: 0x212DB24 VA: 0x212DB24
	private void UpdateIcon(CHJDJHMPOJG itemData) { }

	// RVA: 0x212E16C Offset: 0x212E16C VA: 0x212E16C
	private void OnItemSpriteSetSpriteNameAsyncSuccess() { }

	// RVA: 0x212E230 Offset: 0x212E230 VA: 0x212E230
	private void UpdateCustomizedBackground(CHJDJHMPOJG itemData) { }

	// RVA: 0x212EBA4 Offset: 0x212EBA4 VA: 0x212EBA4
	private void UpdatePriceContent() { }

	// RVA: 0x212D04C Offset: 0x212D04C VA: 0x212D04C
	private void UpdatePriceContentColor(bool shortCoin) { }

	// RVA: 0x212EE60 Offset: 0x212EE60 VA: 0x212EE60
	private void UpdateConflictedTopRightContent() { }

	// RVA: 0x212F144 Offset: 0x212F144 VA: 0x212F144
	private void UpdateLimitations() { }

	// RVA: 0x212D238 Offset: 0x212D238 VA: 0x212D238
	private void UpdateLimitationsColor(bool isLimited) { }

	// RVA: 0x212D5D8 Offset: 0x212D5D8 VA: 0x212D5D8
	private void UpdateBattleStyleLimitationContent(bool limited) { }

	// RVA: 0x212F5B0 Offset: 0x212F5B0 VA: 0x212F5B0
	private void CheckAllGrayConditions() { }

	// RVA: 0x212AC50 Offset: 0x212AC50 VA: 0x212AC50
	private void PopulateShopItem(UIHudInGameShopV2ItemController.ViewState viewState) { }

	// RVA: 0x212FDD4 Offset: 0x212FDD4 VA: 0x212FDD4
	public void ToggleSelect(bool selected) { }

	// RVA: 0x212FE90 Offset: 0x212FE90 VA: 0x212FE90
	private void SetSkinElement(UISprite sprite, string name) { }

	// RVA: 0x2130004 Offset: 0x2130004 VA: 0x2130004
	public void CheckGrayConditionExternal(uint conditionType) { }

	// RVA: 0x2130118 Offset: 0x2130118 VA: 0x2130118
	public void UpdateLimitationsExternal() { }

	// RVA: 0x2130170 Offset: 0x2130170 VA: 0x2130170
	public void UpdateConflictedTopRightContentExternal() { }

	// RVA: 0x212F648 Offset: 0x212F648 VA: 0x212F648
	private void UpdateActivityItemIconShowState() { }

	// RVA: 0x212FB1C Offset: 0x212FB1C VA: 0x212FB1C
	private void UpdateWeaponMountGrenade() { }

	// RVA: 0x212FBCC Offset: 0x212FBCC VA: 0x212FBCC
	private void UpdatePOIMissionCardState() { }

	// RVA: 0x212A7E4 Offset: 0x212A7E4 VA: 0x212A7E4
	private void DetachPOIMissionTagEffect() { }

	// RVA: 0x21301D0 Offset: 0x21301D0 VA: 0x21301D0
	private void OnPOIMissionTagLoaded(uint uniqueID, ResourceID vfxResID, GameObject instance) { }

	// RVA: 0x212C740 Offset: 0x212C740 VA: 0x212C740
	private void RefreshPOIMissionTagState() { }

	// RVA: 0x2130314 Offset: 0x2130314 VA: 0x2130314
	private void OnReviveCardDiscountChanged() { }

	// RVA: 0x21303EC Offset: 0x21303EC VA: 0x21303EC
	public void .ctor() { }

	// RVA: 0x2130524 Offset: 0x2130524 VA: 0x2130524
	private static void .cctor() { }

	// RVA: 0x21305F0 Offset: 0x21305F0 VA: 0x21305F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21305F8 Offset: 0x21305F8 VA: 0x21305F8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TopRightContent // TypeDefIndex: 17187
{

	// Fields
	public int value__; // 0x0
	public const UIHudInGameShopV2ItemController.TopRightContent None = 0;
	public const UIHudInGameShopV2ItemController.TopRightContent TimeLimit = 1;
	public const UIHudInGameShopV2ItemController.TopRightContent HotTag = 2;
	public const UIHudInGameShopV2ItemController.TopRightContent NewTag = 3;
	public const UIHudInGameShopV2ItemController.TopRightContent StartSaleTimeLimit = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BackgroundStyle // TypeDefIndex: 17188
{

	// Fields
	public int value__; // 0x0
	public const UIHudInGameShopV2ItemController.BackgroundStyle Default = 0;
	public const UIHudInGameShopV2ItemController.BackgroundStyle Customized = 1;
	public const UIHudInGameShopV2ItemController.BackgroundStyle Highlight = 2;
	public const UIHudInGameShopV2ItemController.BackgroundStyle TreasureHunt = 3;
	public const UIHudInGameShopV2ItemController.BackgroundStyle Carni25 = 4;
	public const UIHudInGameShopV2ItemController.BackgroundStyle Ninth = 5;
	public const UIHudInGameShopV2ItemController.BackgroundStyle JS_GP = 6;
	public const UIHudInGameShopV2ItemController.BackgroundStyle NIP26 = 7;
	public const UIHudInGameShopV2ItemController.BackgroundStyle ItemUISkin = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ViewState // TypeDefIndex: 17189
{

	// Fields
	public bool Selected; // 0x10
	public JNGDAKAEFCJ ShopType; // 0x14

	// Methods

	// RVA: 0x2130600 Offset: 0x2130600 VA: 0x2130600
	public void .ctor() { }
}
