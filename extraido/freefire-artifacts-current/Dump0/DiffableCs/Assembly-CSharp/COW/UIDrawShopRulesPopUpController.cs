// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopRulesPopUpController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20382
{

	// Fields
	private UIGachaRulesPopUpView m_View; // 0xF0
	private UIModelDrawShop m_ModelDrawShop; // 0xF8
	private uint m_ChestID; // 0x100
	private UIDrawShopRulesPopUpController.UIDrawShopRulesPopUpTab m_Tab; // 0x104
	private bool m_NeedNavigateToPrice; // 0x108
	private List<UIDrawShopPreviewPopWndItemController> m_PrizeItemCtrlList; // 0x110
	private List<UIGachaRulesPopUpDropRateV1Controller> m_CommonDropRateV1CtrlList; // 0x118
	private List<UIGachaRulesPopUpDropRateV1Controller> m_DWGrandPrizeDropRateV1CtrlList; // 0x120
	private List<UIGachaRulesPopUpDropRateV1Controller> m_DWCommonRewardDropRateV1CtrlList; // 0x128
	private List<UIDrawShopRulesPopUpDropRateV2ItemController> m_CommonDropRateV2ItemCtrlList; // 0x130
	private List<UIDrawShopRulesPopUpDropRateV2ItemController> m_DWGrandPrizeDropRateV2ItemCtrlList; // 0x138
	private List<UIDrawShopRulesPopUpDropRateV2ItemController> m_DWCommonRewardDropRateV2ItemCtrlList; // 0x140
	private List<UIDrawShopLimitedDropRateItemController> m_LimitedDropRateItemCtrlList; // 0x148
	private List<UILabel> m_GuaranteedDropLabelList; // 0x150
	private const int MAX_TOKEN_COUNT = 5;
	private int m_ProbabilityPrecision; // 0x158
	private string m_GotoTutorialUrl; // 0x160
	private string m_GotoTutorialTitleKey; // 0x168
	private Coroutine m_DelayBuildTTAllDorpRateUITable2Coroutine; // 0x170

	// Methods

	// RVA: 0x3051B40 Offset: 0x3051B40 VA: 0x3051B40
	private bool IsProbabilityEnabled(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x3051EC8 Offset: 0x3051EC8 VA: 0x3051EC8
	private bool ShouldShowTowerAllProbability() { }

	// RVA: 0x3051F84 Offset: 0x3051F84 VA: 0x3051F84
	private string GetMinProbabilityDisplay() { }

	// RVA: 0x3052078 Offset: 0x3052078 VA: 0x3052078
	public static ResourceID GetResourceID() { }

	// RVA: 0x305212C Offset: 0x305212C VA: 0x305212C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30529FC Offset: 0x30529FC VA: 0x30529FC
	public void SetViewData(uint chestID) { }

	// RVA: 0x3052CD8 Offset: 0x3052CD8 VA: 0x3052CD8
	public void NavigateToGuaranteedDrop() { }

	// RVA: 0x3052D90 Offset: 0x3052D90 VA: 0x3052D90
	public void NavigateToPrice() { }

	// RVA: 0x3052A7C Offset: 0x3052A7C VA: 0x3052A7C
	private void SetDropRateTabActive() { }

	// RVA: 0x3052E10 Offset: 0x3052E10 VA: 0x3052E10
	private bool CheckWheelDropRateTabVisible(UIModelDrawShop.DrawShopWheelContentData wheelData) { }

	// RVA: 0x3052EBC Offset: 0x3052EBC VA: 0x3052EBC
	private bool CheckTowerDropRateTabVisible(UIModelDrawShop.DrawShopTowerContentData towerData) { }

	// RVA: 0x3052FE0 Offset: 0x3052FE0 VA: 0x3052FE0
	private bool CheckLimitedPoolDropRateTabVisible(UIModelDrawShop.DrawShopLimitedPoolContentData limitedData) { }

	// RVA: 0x30530A8 Offset: 0x30530A8 VA: 0x30530A8
	private void OnRulesTabSelect(UIToggleButton btn) { }

	// RVA: 0x30534D4 Offset: 0x30534D4 VA: 0x30534D4
	private void OnGotoTutorialBtnClick() { }

	// RVA: 0x305359C Offset: 0x305359C VA: 0x305359C
	private void OnDropRateTabSelect(UIToggleButton btn) { }

	// RVA: 0x3053698 Offset: 0x3053698 VA: 0x3053698
	private void ShowEmptyDropRateContent() { }

	// RVA: 0x3051C9C Offset: 0x3051C9C VA: 0x3051C9C
	private bool GetChestDropProbabilitySwitch(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x305380C Offset: 0x305380C VA: 0x305380C
	private void RequestProbabilityData(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x3053918 Offset: 0x3053918 VA: 0x3053918
	private void ShowDropRateContentWithoutProbability(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x3053AF4 Offset: 0x3053AF4 VA: 0x3053AF4
	private void ShowGuaranteedInfo(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x3053D90 Offset: 0x3053D90 VA: 0x3053D90
	private void ShowGrandPrizeList(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x305456C Offset: 0x305456C VA: 0x305456C
	private void ShowPriceInfo(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x3055198 Offset: 0x3055198 VA: 0x3055198
	private string GetPriceString(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x30552C8 Offset: 0x30552C8 VA: 0x30552C8
	private string GetLimitedPoolPriceString(UIModelDrawShop.DrawShopLimitedPoolContentData limitedData) { }

	// RVA: 0x30558D8 Offset: 0x30558D8 VA: 0x30558D8
	private string GetCurrencyIcon(UIModelDrawShop.EDrawShopCoinType coinType) { }

	// RVA: 0x3054640 Offset: 0x3054640 VA: 0x3054640
	private void TryNavigateToPriceAfterPopulated() { }

	// RVA: 0x30546F8 Offset: 0x30546F8 VA: 0x30546F8
	private void SetGuaranteedDropLabel(UILabel label, UIModelDrawShop.DrawShopWheelContentData wheelData, UIModelDrawShop.DrawShopInfoData chestInfo) { }

	// RVA: 0x3054E14 Offset: 0x3054E14 VA: 0x3054E14
	private void SetTowerGuaranteedDropLabel(UILabel label, UIModelDrawShop.DrawShopTowerContentData towerData, UIModelDrawShop.DrawShopInfoData chestInfo) { }

	// RVA: 0x3054BB8 Offset: 0x3054BB8 VA: 0x3054BB8
	private void SetTokenTowerAllCanGotGuaranteedDropLabel(UIModelDrawShop.DrawShopTowerContentData towerData, UIModelDrawShop.DrawShopInfoData chestInfo) { }

	// RVA: 0x3055DC0 Offset: 0x3055DC0 VA: 0x3055DC0
	private void SetLabelTextWithIcon(UILabel label, uint tierThreshold, int round, uint item_id) { }

	// RVA: 0x30559D4 Offset: 0x30559D4 VA: 0x30559D4
	private bool CheckAllGrandPrizesRemoved(UIModelDrawShop.DrawShopWheelContentData wheelData, UIModelDrawShop.DrawShopInfoData chestInfo) { }

	// RVA: 0x3055BEC Offset: 0x3055BEC VA: 0x3055BEC
	private bool CheckAllGrandPrizesRemovable(UIModelDrawShop.DrawShopWheelContentData wheelData) { }

	// RVA: 0x3056244 Offset: 0x3056244 VA: 0x3056244
	private void ShowLimitedPoolProbability(object probabilityData) { }

	// RVA: 0x3056540 Offset: 0x3056540 VA: 0x3056540
	private void ShowLimitedPoolProbabilityItems(CSDrawShopGetLimitedPoolProbabilityRes res) { }

	// RVA: 0x3056D1C Offset: 0x3056D1C VA: 0x3056D1C
	private void ShowWheelProbability(object probabilityData) { }

	// RVA: 0x3057034 Offset: 0x3057034 VA: 0x3057034
	private void ShowWheelProbabilityItems(UIModelDrawShop.DrawShopContentDataBase contentData, CSDrawShopGetWheelProbabilityRes res) { }

	// RVA: 0x305785C Offset: 0x305785C VA: 0x305785C
	private UIGachaRulesPopUpRateItemData CreateWheelItemData(ClientDrawShopWheelGoodsDesc goods, uint probability) { }

	// RVA: 0x3057B78 Offset: 0x3057B78 VA: 0x3057B78
	private void ShowTowerProbability(object probabilityData) { }

	// RVA: 0x3058220 Offset: 0x3058220 VA: 0x3058220
	private void ShowTowerProbabilityCurrentRound(UIModelDrawShop.DrawShopContentDataBase contentData, CSDrawShopGetTowerProbabilityRes res) { }

	// RVA: 0x3057F04 Offset: 0x3057F04 VA: 0x3057F04
	private void ShowTowerProbabilityAllRounds(UIModelDrawShop.DrawShopContentDataBase contentData, CSDrawShopGetTowerProbabilityRes res) { }

	// RVA: 0x3058F40 Offset: 0x3058F40 VA: 0x3058F40
	private void AddTowerProbabilityRoundToTable(int tokenCount, int tierIndex, CSDrawShopGetTowerProbabilityRes res, Dictionary<uint, ClientDrawShopTowerGoodsDesc> goodsDict) { }

	// RVA: 0x3058C24 Offset: 0x3058C24 VA: 0x3058C24
	private UIGachaRulesPopUpRateItemData CreateTowerItemData(ClientDrawShopTowerGoodsDesc goods, uint probability) { }

	// RVA: 0x3058B44 Offset: 0x3058B44 VA: 0x3058B44
	private int GetCurrentTokenTier(UIModelDrawShop.DrawShopTowerContentData towerData, uint tokenProgress) { }

	// RVA: 0x3056B08 Offset: 0x3056B08 VA: 0x3056B08
	private string FormatProbabilityText(uint probability) { }

	// RVA: 0x30594C4 Offset: 0x30594C4 VA: 0x30594C4
	private void ShowRareProbabilityTips(UiGachaProbabilityGettedContext ctx) { }

	// RVA: 0x305979C Offset: 0x305979C VA: 0x305979C
	private List<UIDrawShopRulesPopUpRateItemData> GetDropRateV1ItemList(List<GachaShowItem> showItemList, uint rare) { }

	// RVA: 0x3052874 Offset: 0x3052874 VA: 0x3052874
	private void InitTTAllDorpRateItemTemplate() { }

	// RVA: 0x305A360 Offset: 0x305A360 VA: 0x305A360
	private void CreateTTAllDorpRateUITable2RoundItem(uint round, LevelProbability pr, bool isUseV1) { }

	// RVA: 0x3059430 Offset: 0x3059430 VA: 0x3059430
	private void BuildTTAllDorpRateUITable2() { }

	[IteratorStateMachine]
	// RVA: 0x305A5C0 Offset: 0x305A5C0 VA: 0x305A5C0
	private IEnumerator SetTTAllDorpRateUITable2OffsetCoroutine() { }

	// RVA: 0x305A674 Offset: 0x305A674 VA: 0x305A674
	private List<Transform> GetAllActiveTransformAboveTTAllDorpRateUITable2() { }

	// RVA: 0x305A8AC Offset: 0x305A8AC VA: 0x305A8AC
	private float GetAllAdditionalPaddingAboveTTAllDorpRateUITable2() { }

	// RVA: 0x305A988 Offset: 0x305A988 VA: 0x305A988 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x305AA54 Offset: 0x305AA54 VA: 0x305AA54 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x305ACF4 Offset: 0x305ACF4 VA: 0x305ACF4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x305AF60 Offset: 0x305AF60 VA: 0x305AF60
	private UITable2.IUITable2Item <InitTTAllDorpRateItemTemplate>b__66_0() { }

	[CompilerGenerated]
	// RVA: 0x305B014 Offset: 0x305B014 VA: 0x305B014
	private UITable2.IUITable2Item <InitTTAllDorpRateItemTemplate>b__66_1() { }

	[CompilerGenerated]
	// RVA: 0x305B0C8 Offset: 0x305B0C8 VA: 0x305B0C8
	private UITable2.IUITable2Item <InitTTAllDorpRateItemTemplate>b__66_2() { }

	// RVA: 0x305B17C Offset: 0x305B17C VA: 0x305B17C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UIDrawShopRulesPopUpTab // TypeDefIndex: 20377
{

	// Fields
	public int value__; // 0x0
	public const UIDrawShopRulesPopUpController.UIDrawShopRulesPopUpTab None = 0;
	public const UIDrawShopRulesPopUpController.UIDrawShopRulesPopUpTab Rule = 1;
	public const UIDrawShopRulesPopUpController.UIDrawShopRulesPopUpTab DropRate = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TTAllDorpRateItemTemplateType // TypeDefIndex: 20378
{

	// Fields
	public int value__; // 0x0
	public const UIDrawShopRulesPopUpController.TTAllDorpRateItemTemplateType DescLabel = 0;
	public const UIDrawShopRulesPopUpController.TTAllDorpRateItemTemplateType DropRateV1 = 1;
	public const UIDrawShopRulesPopUpController.TTAllDorpRateItemTemplateType DropRateV2 = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20379
{

	// Fields
	public static readonly UIDrawShopRulesPopUpController.<>c <>9; // 0x0
	public static Comparison<UIDrawShopRulesPopUpRateItemData> <>9__65_0; // 0x8

	// Methods

	// RVA: 0x305B184 Offset: 0x305B184 VA: 0x305B184
	private static void .cctor() { }

	// RVA: 0x305B1E8 Offset: 0x305B1E8 VA: 0x305B1E8
	public void .ctor() { }

	// RVA: 0x305B1F0 Offset: 0x305B1F0 VA: 0x305B1F0
	internal int <GetDropRateV1ItemList>b__65_0(UIDrawShopRulesPopUpRateItemData x, UIDrawShopRulesPopUpRateItemData y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 20380
{

	// Fields
	public UILabel label; // 0x10
	public uint tierThreshold; // 0x18
	public int round; // 0x1C

	// Methods

	// RVA: 0x305B228 Offset: 0x305B228 VA: 0x305B228
	public void .ctor() { }

	// RVA: 0x305B230 Offset: 0x305B230 VA: 0x305B230
	internal void <SetLabelTextWithIcon>b__0(bool downloadResult, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetTTAllDorpRateUITable2OffsetCoroutine>d__70 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20381
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDrawShopRulesPopUpController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x305B5A4 Offset: 0x305B5A4 VA: 0x305B5A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x305B5D0 Offset: 0x305B5D0 VA: 0x305B5D0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x305B5D4 Offset: 0x305B5D4 VA: 0x305B5D4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x305B924 Offset: 0x305B924 VA: 0x305B924 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x305B92C Offset: 0x305B92C VA: 0x305B92C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x305B96C Offset: 0x305B96C VA: 0x305B96C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
