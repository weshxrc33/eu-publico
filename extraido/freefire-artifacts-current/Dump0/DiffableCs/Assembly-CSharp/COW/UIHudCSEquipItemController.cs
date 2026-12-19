// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSEquipItemController : UIBaseController // TypeDefIndex: 16256
{

	// Fields
	protected UIHudInGameShopItemViewExt m_View; // 0xB0
	protected CSShopItemData m_Data; // 0xB8
	protected bool m_Selected; // 0xC0
	private bool m_IsCSAbilityPointChoosed; // 0xC1
	private uint m_CurSelectedCSAbilityPointLevel; // 0xC4
	private const uint SHOULDSHOW_BASE = 1;
	private const uint SHOULDSHOW_CSABILITY_POINT = 2;
	private BitArrayBoolean m_ShouldShow; // 0xC8
	private uint m_PurchaseCnt; // 0xD0
	private uint m_LimitCnt; // 0xD4
	protected uint m_Quality; // 0xD8
	private uint m_Price; // 0xDC
	private bool m_NeedRecommend; // 0xE0
	private List<CSShopRecommendSetData> m_RecommendDatas; // 0xE8
	private UIHudCSShopReplacerController m_ReplacerEffect; // 0xF0
	private GameObject[] m_LevelTips; // 0xF8
	private uint m_RecommendTutorialDelayCall; // 0x100
	private float m_StartPressTime; // 0x104
	private float m_LastClickTime; // 0x108
	private GameObject[] m_BuffTips; // 0x110
	private uint m_BuffId; // 0x118
	private GameObject m_PressedBtn; // 0x120
	private VisualInstanceHolder m_VfxSingleEffectHolder; // 0x128
	private VisualInstanceHolder m_AdditionalUIHolder; // 0x130
	private string m_TechPointIconDefault; // 0x138
	private int m_TechPointIconHeightDefault; // 0x140
	private Color m_TechPointIconColorDefault; // 0x144
	private ResourceID m_PowerUpAbilityPointFXDefault; // 0x154
	private ResourceID m_PowerUpShelterFXDefault; // 0x158
	private int m_ItemSpriteWidthDefault; // 0x15C
	private int m_ItemSpriteHeightDefault; // 0x160
	private int m_ItemSprite1WidthDefault; // 0x164
	private int m_ItemSprite1HeightDefault; // 0x168
	private int m_ItemSprite2WidthDefault; // 0x16C
	private int m_ItemSprite2HeightDefault; // 0x170
	private uint m_FinishReinforceVFXDelayCall; // 0x174
	private const string TOKENFORMAT = "{0}/{1}";
	private const string TOKENNOTENOUGHFORMAT = "[ED1C24]{0}[-][D1D1D1]/{1}[-]";
	private Color m_TokenEnoughLabelColor; // 0x178
	private VisualInstanceHolder m_UIFXSurpriseItemPuschasedHolder; // 0x188
	private bool m_ReinforceBtnRegisteredForBotAgent; // 0x190
	private uint m_ShowNewbieCSShopPurchaseGuideDelaCallId; // 0x194
	private bool m_ShowNewbieCSShopPurchaseGuide; // 0x198
	private bool m_NewbieCSShopPurchaseGuide; // 0x199

	// Methods

	// RVA: 0x1CAAC50 Offset: 0x1CAAC50 VA: 0x1CAAC50
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CAACF4 Offset: 0x1CAACF4 VA: 0x1CAACF4
	public static bool KillCamDontDestroy() { }

	// RVA: 0x1CAAD38 Offset: 0x1CAAD38 VA: 0x1CAAD38 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x1CAAD90 Offset: 0x1CAAD90 VA: 0x1CAAD90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CAB060 Offset: 0x1CAB060 VA: 0x1CAB060 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x1CAC62C Offset: 0x1CAC62C VA: 0x1CAC62C
	private void RefreshBooyahBountyCoin(uint data0, uint data1) { }

	// RVA: 0x1CAC7A0 Offset: 0x1CAC7A0 VA: 0x1CAC7A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1CAD0A0 Offset: 0x1CAD0A0 VA: 0x1CAD0A0
	private void Update() { }

	// RVA: 0x1CAD390 Offset: 0x1CAD390 VA: 0x1CAD390
	private void OnItemBtnClick() { }

	// RVA: 0x1CAD628 Offset: 0x1CAD628 VA: 0x1CAD628
	private void TryTriggerReinforceRecommendation() { }

	// RVA: 0x1CAD8B8 Offset: 0x1CAD8B8 VA: 0x1CAD8B8
	public UIButton GetTutorialBindingBtn() { }

	// RVA: 0x1CAD978 Offset: 0x1CAD978 VA: 0x1CAD978
	public UIWidget GetTutorialBindingWidget() { }

	// RVA: 0x1CADA38 Offset: 0x1CADA38 VA: 0x1CADA38
	private void RefreshGradeLevelTips(CSShopItemData data, bool battleLevelOpen, BJEJIPHIAKJ battleLevelModule, KEDKIJEOFDE battleStyleModule) { }

	// RVA: 0x1CAE0F4 Offset: 0x1CAE0F4 VA: 0x1CAE0F4
	private void RefreshBattleLevelPurchaseLimitation(CSShopItemData data, BJEJIPHIAKJ battleLevelModule) { }

	// RVA: 0x1CAE1FC Offset: 0x1CAE1FC VA: 0x1CAE1FC
	private void RefreshBattleStyleAbilityPurchaseLimitation(CSShopItemData data, KEDKIJEOFDE battleStyleModule) { }

	// RVA: 0x1CA6A60 Offset: 0x1CA6A60 VA: 0x1CA6A60
	public void SetUIData(CSShopItemData data, uint quality = 0, bool isPurchaseRefresh = false, bool forceInit = false) { }

	// RVA: 0x1CABDE0 Offset: 0x1CABDE0 VA: 0x1CABDE0
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x1CAAF0C Offset: 0x1CAAF0C VA: 0x1CAAF0C
	private void RecordDefaultSkin() { }

	// RVA: 0x1CABCE8 Offset: 0x1CABCE8 VA: 0x1CABCE8
	private void RestoreDefaultItemSpriteSize() { }

	// RVA: 0x1CB10B0 Offset: 0x1CB10B0 VA: 0x1CB10B0
	private static ResourceID GetVFXHelperDefaultResId(VFXCreateHelper vfxHelper) { }

	// RVA: 0x1CAF78C Offset: 0x1CAF78C VA: 0x1CAF78C
	private void UpdateActivityItemIconShowState() { }

	// RVA: 0x1CA9584 Offset: 0x1CA9584 VA: 0x1CA9584
	public void SetRecommend(bool flag, List<CSShopRecommendSetData> data) { }

	// RVA: 0x1CA9F80 Offset: 0x1CA9F80 VA: 0x1CA9F80
	public UIToggleButton GetToggleButton() { }

	// RVA: 0x1CB1264 Offset: 0x1CB1264 VA: 0x1CB1264
	private void RefreshPrice(int playerCoin) { }

	// RVA: 0x1CAF634 Offset: 0x1CAF634 VA: 0x1CAF634
	private void RefreshPoint(uint teamId) { }

	// RVA: 0x1CAE6B8 Offset: 0x1CAE6B8 VA: 0x1CAE6B8
	private void CheckItemsValid() { }

	// RVA: 0x1CAE890 Offset: 0x1CAE890 VA: 0x1CAE890
	private void CheckLimitation() { }

	// RVA: 0x1CAE470 Offset: 0x1CAE470 VA: 0x1CAE470
	private uint GetTeamLimitCount() { }

	// RVA: 0x1CAE3A0 Offset: 0x1CAE3A0 VA: 0x1CAE3A0
	private uint GetLimitCount() { }

	// RVA: 0x1CB12E0 Offset: 0x1CB12E0 VA: 0x1CB12E0
	private void OnItemPurchased(UiHudCsshopItemPurchasedContext ctx) { }

	// RVA: 0x1CAE4E0 Offset: 0x1CAE4E0 VA: 0x1CAE4E0
	private bool CheckPriceValid() { }

	// RVA: 0x1CAF0E4 Offset: 0x1CAF0E4 VA: 0x1CAF0E4
	private void CheckRecommendNeedShow() { }

	// RVA: 0x1CB1428 Offset: 0x1CB1428 VA: 0x1CB1428
	private void OnItemSelected(uint selectedItemId, uint selectedPurchaseCnt) { }

	// RVA: 0x1CAD580 Offset: 0x1CAD580 VA: 0x1CAD580
	private void SetSelected(bool v) { }

	// RVA: 0x1CB19B8 Offset: 0x1CB19B8 VA: 0x1CB19B8
	private void ResetSelectedState() { }

	// RVA: 0x1CA9090 Offset: 0x1CA9090 VA: 0x1CA9090
	public void ResetForRecycle() { }

	// RVA: 0x1CB1A2C Offset: 0x1CB1A2C VA: 0x1CB1A2C
	private void RefreshHighlightCSAbilityPoint() { }

	// RVA: 0x1CB1AC4 Offset: 0x1CB1AC4 VA: 0x1CB1AC4
	private void OnCoinChanged(int data) { }

	// RVA: 0x1CB1B34 Offset: 0x1CB1B34 VA: 0x1CB1B34
	private void OnShow() { }

	// RVA: 0x1CB1B8C Offset: 0x1CB1B8C VA: 0x1CB1B8C
	private void RefreshLimitation(UiCspurhaseLimitationContext data) { }

	// RVA: 0x1CB1C9C Offset: 0x1CB1C9C VA: 0x1CB1C9C
	private void OnFreeCardCountChanged() { }

	// RVA: 0x1CB1E1C Offset: 0x1CB1E1C VA: 0x1CB1E1C
	public void ShowTutorial(TutorialEventEnum eTutorialEvent) { }

	// RVA: 0x1CB1F44 Offset: 0x1CB1F44 VA: 0x1CB1F44
	private void OnODFactionChange(int value) { }

	// RVA: 0x1CB1FA4 Offset: 0x1CB1FA4 VA: 0x1CB1FA4
	private void OnItemAccountChanged(uint itemID) { }

	// RVA: 0x1CB2024 Offset: 0x1CB2024 VA: 0x1CB2024
	private void OnRefreshNewTag(uint itemID) { }

	// RVA: 0x1CB2090 Offset: 0x1CB2090 VA: 0x1CB2090
	private void OnBattleLevelModuleLevelChange(uint playerID) { }

	// RVA: 0x1CB2200 Offset: 0x1CB2200 VA: 0x1CB2200
	private void OnBattleStyleModuleLevelChange(uint playerID) { }

	// RVA: 0x1CA9020 Offset: 0x1CA9020 VA: 0x1CA9020
	public uint GetDataItemId() { }

	// RVA: 0x1CA9374 Offset: 0x1CA9374 VA: 0x1CA9374
	public void SetBuffData(uint buffId) { }

	// RVA: 0x1CB2404 Offset: 0x1CB2404 VA: 0x1CB2404
	private void OnItemPress(GameObject go, bool pressed) { }

	// RVA: 0x1CB25DC Offset: 0x1CB25DC VA: 0x1CB25DC
	private void OnItemClick(GameObject go) { }

	// RVA: 0x1CB264C Offset: 0x1CB264C VA: 0x1CB264C
	private void ShowDetail() { }

	// RVA: 0x1CB24B0 Offset: 0x1CB24B0 VA: 0x1CB24B0
	private void HideDetail() { }

	// RVA: 0x1CB27B8 Offset: 0x1CB27B8 VA: 0x1CB27B8
	public UIWidget GetItemWidget() { }

	// RVA: 0x1CB2818 Offset: 0x1CB2818 VA: 0x1CB2818 Slot: 56
	protected virtual bool OnCheckItemCanShow(CSShopItemData data) { }

	// RVA: 0x1CB2878 Offset: 0x1CB2878 VA: 0x1CB2878 Slot: 57
	protected virtual void OnAfterSetShopItemData(CSShopItemData data) { }

	// RVA: 0x1CA74D8 Offset: 0x1CA74D8 VA: 0x1CA74D8
	public void ShowRefreshVFX() { }

	// RVA: 0x1CA7570 Offset: 0x1CA7570 VA: 0x1CA7570
	public void ReSyncSelectedInfo() { }

	// RVA: 0x1CB28D4 Offset: 0x1CB28D4 VA: 0x1CB28D4
	private void OnEPChanged(GEvent data) { }

	// RVA: 0x1CB2AB4 Offset: 0x1CB2AB4 VA: 0x1CB2AB4
	private void OnFilterSingleEffectChanged(int filterID, int itemID) { }

	// RVA: 0x1CB0ADC Offset: 0x1CB0ADC VA: 0x1CB0ADC
	private void SetSingleEffect(bool showSingleEffect) { }

	// RVA: 0x1CB2B58 Offset: 0x1CB2B58 VA: 0x1CB2B58
	private void OnSyncReinforceItems() { }

	// RVA: 0x1CB2BD4 Offset: 0x1CB2BD4 VA: 0x1CB2BD4
	private void OnReinforceItemChanged(uint itemId) { }

	// RVA: 0x1CB2EE0 Offset: 0x1CB2EE0 VA: 0x1CB2EE0
	private void OnReinforceTokenChanged(int newTokenCount, int oldTokenCount) { }

	// RVA: 0x1CB2C9C Offset: 0x1CB2C9C VA: 0x1CB2C9C
	private void ShowReinforceVFX() { }

	// RVA: 0x1CACFEC Offset: 0x1CACFEC VA: 0x1CACFEC
	private void CancelReinforceVFXDelayCall() { }

	// RVA: 0x1CB0D28 Offset: 0x1CB0D28 VA: 0x1CB0D28
	private void RefreshReinforcedBG() { }

	// RVA: 0x1CB14F8 Offset: 0x1CB14F8 VA: 0x1CB14F8
	private void RefreshLoadoutReinforceBtn(bool isSelected) { }

	// RVA: 0x1CB2F74 Offset: 0x1CB2F74 VA: 0x1CB2F74
	private void OnLoadoutReinforceBtnClick() { }

	// RVA: 0x1CA5C74 Offset: 0x1CA5C74 VA: 0x1CA5C74
	public void SetCurSelectedCSAbilityPointLevel(uint level) { }

	// RVA: 0x1CB0404 Offset: 0x1CB0404 VA: 0x1CB0404
	private bool CalcShouldShowBase(CSShopItemData data, bool isPurchaseRefresh, bool battleLevelOpen, BJEJIPHIAKJ battleLevelModule, KEDKIJEOFDE styleModule) { }

	// RVA: 0x1CB09F4 Offset: 0x1CB09F4 VA: 0x1CB09F4
	private bool IsCurrentlyProvidedByCSAbilityPoint() { }

	// RVA: 0x1CB1018 Offset: 0x1CB1018 VA: 0x1CB1018
	private void RefreshShowOrHide() { }

	// RVA: 0x1CB0E00 Offset: 0x1CB0E00 VA: 0x1CB0E00
	private void RefreshCSAbilityPointItemState() { }

	// RVA: 0x1CB3038 Offset: 0x1CB3038 VA: 0x1CB3038
	private void OnReplaceShopItem(uint itemId) { }

	// RVA: 0x1CB316C Offset: 0x1CB316C VA: 0x1CB316C
	private void OnPurchaseSuccess(UiCspurchaseSuccessContext data) { }

	// RVA: 0x1CB32C8 Offset: 0x1CB32C8 VA: 0x1CB32C8
	private void PlayEffectSurpriseItemPuschased() { }

	// RVA: 0x1CB3480 Offset: 0x1CB3480 VA: 0x1CB3480
	private void OnShowCSAgentRecommendGuide(uint itemID) { }

	// RVA: 0x1CB35DC Offset: 0x1CB35DC VA: 0x1CB35DC
	public void RegisterReinforceBtnForBotAgent() { }

	// RVA: 0x1CACF30 Offset: 0x1CACF30 VA: 0x1CACF30
	public void UnRegisterReinforceBtnForBotAgent() { }

	// RVA: 0x1CB369C Offset: 0x1CB369C VA: 0x1CB369C
	public void TryShowNewbieCSShopPurchaseGuide() { }

	// RVA: 0x1CACE7C Offset: 0x1CACE7C VA: 0x1CACE7C
	private void ClearShowNewbieCSShopPurchaseGuideDelaCallId() { }

	// RVA: 0x1CB3844 Offset: 0x1CB3844 VA: 0x1CB3844
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1CB393C Offset: 0x1CB393C VA: 0x1CB393C
	private void <CheckRecommendNeedShow>b__66_0() { }

	[CompilerGenerated]
	// RVA: 0x1CB39EC Offset: 0x1CB39EC VA: 0x1CB39EC
	private bool <RefreshLimitation>b__74_0(FKMPJFFMIFD i) { }

	[CompilerGenerated]
	// RVA: 0x1CB3A1C Offset: 0x1CB3A1C VA: 0x1CB3A1C
	private void <ShowReinforceVFX>b__100_0() { }

	[CompilerGenerated]
	// RVA: 0x1CB3A64 Offset: 0x1CB3A64 VA: 0x1CB3A64
	private void <TryShowNewbieCSShopPurchaseGuide>b__124_0() { }

	// RVA: 0x1CB3B0C Offset: 0x1CB3B0C VA: 0x1CB3B0C
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x1CB3B14 Offset: 0x1CB3B14 VA: 0x1CB3B14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CB3B1C Offset: 0x1CB3B1C VA: 0x1CB3B1C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x1CB3B24 Offset: 0x1CB3B24 VA: 0x1CB3B24
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 16255
{

	// Fields
	public bool hasWeapon; // 0x10

	// Methods

	// RVA: 0x1CB3B2C Offset: 0x1CB3B2C VA: 0x1CB3B2C
	public void .ctor() { }

	// RVA: 0x1CB3B34 Offset: 0x1CB3B34 VA: 0x1CB3B34
	internal bool <CheckRecommendNeedShow>b__1(CSShopRecommendSetData x) { }
}
