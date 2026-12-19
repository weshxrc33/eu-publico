// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGachaLimitContent : UIGachaContentBase, IUIModelDataChangeObserver, ILuckySpinContent // TypeDefIndex: 20720
{

	// Fields
	private const int LIMIT_POOL_DISPLAY_ITEM_COUNT = 10;
	private bool isInPreview; // 0x138
	private UIGachaLimitContentView m_View; // 0x140
	private List<GameObject> m_ItemPosList; // 0x148
	private List<GachaShowItem> m_ItemList; // 0x150
	private List<UIGachaLimitItemController> m_ItemCtrlList; // 0x158
	private List<UIGachaExtraListItemController> m_ExtraList; // 0x160
	private GachaLimitInfoData m_GachaInfo; // 0x168
	private uint m_AutoSelectRemoveItemsGachaID; // 0x170
	private bool m_HasAutoSelectRemoveItems; // 0x174
	private UIGachaLimitContent.RateCurve m_Curve; // 0x178
	private List<UIGachaLimitContent.RewardIdx> m_RewardIdxList; // 0x180
	private int m_CurRewardIdx; // 0x188
	private int m_IterationCounter; // 0x18C
	private uint m_CircleDC; // 0x190
	private bool m_IsSingleCircle; // 0x194
	private bool m_IsSkip; // 0x195
	private const int FAKE_CIRCLE_CNT = 2;
	private const int TURNTABLE_REWARD_CNT = 10;
	private const float GET_REWARD_SHOW_SECOND = 1;
	private const float FAST_ROUND_CD_SECOND = 0.05;

	// Methods

	// RVA: 0x31F3C74 Offset: 0x31F3C74 VA: 0x31F3C74
	public static ResourceID GetResourceID() { }

	// RVA: 0x31F3D20 Offset: 0x31F3D20 VA: 0x31F3D20 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x31F3D90 Offset: 0x31F3D90 VA: 0x31F3D90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31F4954 Offset: 0x31F4954 VA: 0x31F4954 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31F4A0C Offset: 0x31F4A0C VA: 0x31F4A0C Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x31F4CBC Offset: 0x31F4CBC VA: 0x31F4CBC Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x31F4DC0 Offset: 0x31F4DC0 VA: 0x31F4DC0
	private void ShowExtraPreviewWnd(UiGachaOpenextrapreviewwndContext ctx) { }

	// RVA: 0x31F4FB4 Offset: 0x31F4FB4 VA: 0x31F4FB4
	public void RefreshExtraRewardList() { }

	// RVA: 0x31F5380 Offset: 0x31F5380 VA: 0x31F5380
	private void ShowRareProbabilityTips(object[] param) { }

	// RVA: 0x31F4254 Offset: 0x31F4254 VA: 0x31F4254
	private void AssembleTurntable() { }

	// RVA: 0x31F5864 Offset: 0x31F5864 VA: 0x31F5864
	private void RefreshAllBtnState(bool finishRemove) { }

	// RVA: 0x31F5C1C Offset: 0x31F5C1C VA: 0x31F5C1C Slot: 80
	protected override void OnPreviewSceneShowTypeChange() { }

	// RVA: 0x31F5CBC Offset: 0x31F5CBC VA: 0x31F5CBC Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x31F5EEC Offset: 0x31F5EEC VA: 0x31F5EEC Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x31F6DB0 Offset: 0x31F6DB0 VA: 0x31F6DB0
	private void CheckShowPrimeAccess() { }

	// RVA: 0x31F6EBC Offset: 0x31F6EBC VA: 0x31F6EBC Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x31F6F24 Offset: 0x31F6F24 VA: 0x31F6F24 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x31F67F8 Offset: 0x31F67F8 VA: 0x31F67F8
	private void RefreshPrimeShowState() { }

	// RVA: 0x31F6000 Offset: 0x31F6000 VA: 0x31F6000
	private void SetCDNTitle() { }

	// RVA: 0x31F616C Offset: 0x31F616C VA: 0x31F616C
	private void SetCDNBg() { }

	// RVA: 0x31F6338 Offset: 0x31F6338 VA: 0x31F6338
	private void RefreshRewardPool(bool needResetState = true) { }

	// RVA: 0x31F6F8C Offset: 0x31F6F8C VA: 0x31F6F8C
	private List<GachaShowItem> GetLimitPoolDisplayItemList() { }

	// RVA: 0x31F71B8 Offset: 0x31F71B8 VA: 0x31F71B8
	private void TryAutoSelectRemoveItems(bool curRemoveState) { }

	// RVA: 0x31F72E8 Offset: 0x31F72E8 VA: 0x31F72E8
	private List<uint> GetDefaultRemoveItemIds() { }

	// RVA: 0x31F7664 Offset: 0x31F7664 VA: 0x31F7664
	private bool IsDefaultRemoveCandidate(GachaShowItem item) { }

	// RVA: 0x31F7778 Offset: 0x31F7778 VA: 0x31F7778
	private int CompareDefaultRemoveItem(GachaShowItem itemA, GachaShowItem itemB) { }

	// RVA: 0x31F7960 Offset: 0x31F7960 VA: 0x31F7960
	private int GetDefaultRemoveOwnedPriority(GachaShowItem item) { }

	// RVA: 0x31F79E0 Offset: 0x31F79E0 VA: 0x31F79E0
	private UIGachaLimitContent.AutoRemoveCategory GetDefaultRemoveCategory(GachaShowItem item) { }

	// RVA: 0x31F7CF4 Offset: 0x31F7CF4 VA: 0x31F7CF4
	private bool IsDefaultRemoveGachaTicket(EInventory.ItemSubType itemSubType) { }

	// RVA: 0x31F7D74 Offset: 0x31F7D74 VA: 0x31F7D74
	private bool IsDefaultRemoveToken(EInventory.ItemSubType itemSubType) { }

	// RVA: 0x31F7BC4 Offset: 0x31F7BC4 VA: 0x31F7BC4
	private uint GetDefaultRemoveQuality(GachaShowItem item) { }

	// RVA: 0x31F66F0 Offset: 0x31F66F0 VA: 0x31F66F0
	private void RefreshCountDownLabel() { }

	// RVA: 0x31F7DF0 Offset: 0x31F7DF0 VA: 0x31F7DF0 Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x31F7ED4 Offset: 0x31F7ED4 VA: 0x31F7ED4 Slot: 71
	public override void OnPurchaseResult(bool isSuccess) { }

	// RVA: 0x31F8194 Offset: 0x31F8194 VA: 0x31F8194
	private void OnRemoveClick() { }

	// RVA: 0x31F84D8 Offset: 0x31F84D8 VA: 0x31F84D8
	private bool IsSameRemoveItems(List<uint> itemListA, List<uint> itemListB) { }

	// RVA: 0x31F86A0 Offset: 0x31F86A0 VA: 0x31F86A0
	private void OnRareProbabilityClick() { }

	// RVA: 0x31F8008 Offset: 0x31F8008 VA: 0x31F8008
	public void Circle(GachaResultInfo info) { }

	// RVA: 0x31F9024 Offset: 0x31F9024 VA: 0x31F9024 Slot: 67
	public override void OnHideContent() { }

	// RVA: 0x31F8CFC Offset: 0x31F8CFC VA: 0x31F8CFC
	private void DoCircle() { }

	// RVA: 0x31F9290 Offset: 0x31F9290 VA: 0x31F9290
	private void SetOutstand(int idx, UIGachaLimitItemController.ViewStage stage) { }

	// RVA: 0x31F94F0 Offset: 0x31F94F0 VA: 0x31F94F0
	private void ShowResultView() { }

	// RVA: 0x31F4AE8 Offset: 0x31F4AE8 VA: 0x31F4AE8
	private void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x31F90A4 Offset: 0x31F90A4 VA: 0x31F90A4
	private UIGachaLimitContent.CircleStage GetCircleStage(int curIterationCounter) { }

	// RVA: 0x31F9648 Offset: 0x31F9648 VA: 0x31F9648
	private int RandomFindIdx(ExchangedAward award) { }

	// RVA: 0x31F86FC Offset: 0x31F86FC VA: 0x31F86FC
	private void Reset() { }

	// RVA: 0x31F8904 Offset: 0x31F8904 VA: 0x31F8904
	private void GenRewardIndexList(GachaResultInfo info) { }

	// RVA: 0x31F8C08 Offset: 0x31F8C08 VA: 0x31F8C08
	private void BuildFirstLapRateCurve() { }

	[IDTag(1)]
	// RVA: 0x31F5D64 Offset: 0x31F5D64 VA: 0x31F5D64
	private void SetItemPreviewState(uint itemId) { }

	[IDTag(0)]
	// RVA: 0x31F9A2C Offset: 0x31F9A2C VA: 0x31F9A2C
	public void SetItemPreviewState(BaseItemInfo info, int index = 0) { }

	// RVA: 0x31F9D14 Offset: 0x31F9D14 VA: 0x31F9D14
	private void OnRewardPoolOpen() { }

	// RVA: 0x31FA1E4 Offset: 0x31FA1E4 VA: 0x31FA1E4 Slot: 84
	public override void CloseRewardPool() { }

	// RVA: 0x31F9F20 Offset: 0x31F9F20 VA: 0x31F9F20
	private void RefreshCountDownShowState(bool show) { }

	// RVA: 0x31FA2F8 Offset: 0x31FA2F8 VA: 0x31FA2F8
	private void OnPreviewItemBtnClick() { }

	[IDTag(1)]
	// RVA: 0x31FA244 Offset: 0x31FA244 VA: 0x31FA244
	private void OnRewardPoolClose() { }

	[IDTag(0)]
	// RVA: 0x31FA358 Offset: 0x31FA358 VA: 0x31FA358
	private void OnRewardPoolClose(UiGachaCloseRewardpoolContext ctx) { }

	// RVA: 0x31F93C4 Offset: 0x31F93C4 VA: 0x31F93C4
	private float RateSample(int curIterationCounter) { }

	// RVA: 0x31FA6E4 Offset: 0x31FA6E4 VA: 0x31FA6E4
	private bool IsInFirstCircle(int curIdx) { }

	// RVA: 0x31FA7D0 Offset: 0x31FA7D0 VA: 0x31FA7D0
	private float RateCelling(float rate) { }

	// RVA: 0x31FA858 Offset: 0x31FA858 VA: 0x31FA858 Slot: 90
	public void RefreshLuckySpinBtn() { }

	// RVA: 0x31FA98C Offset: 0x31FA98C VA: 0x31FA98C Slot: 91
	public void OpenRewardWnd() { }

	// RVA: 0x31FAA64 Offset: 0x31FAA64 VA: 0x31FAA64 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x31FAAF0 Offset: 0x31FAAF0 VA: 0x31FAAF0 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x31FABE8 Offset: 0x31FABE8 VA: 0x31FABE8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x31FAD5C Offset: 0x31FAD5C VA: 0x31FAD5C
	private void <SetCDNBg>b__30_0() { }

	[CompilerGenerated]
	// RVA: 0x31FAD94 Offset: 0x31FAD94 VA: 0x31FAD94
	private void <ShowResultView>b__66_0() { }

	// RVA: 0x31FADAC Offset: 0x31FADAC VA: 0x31FADAC
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x31FADB4 Offset: 0x31FADB4 VA: 0x31FADB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31FADBC Offset: 0x31FADBC VA: 0x31FADBC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x31FADC4 Offset: 0x31FADC4 VA: 0x31FADC4
	public void <>iFixBaseProxy_OnSkipAnim() { }

	// RVA: 0x31FADCC Offset: 0x31FADCC VA: 0x31FADCC
	public void <>iFixBaseProxy_OnPreviewSceneShowTypeChange() { }

	// RVA: 0x31FADD4 Offset: 0x31FADD4 VA: 0x31FADD4
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x31FADDC Offset: 0x31FADDC VA: 0x31FADDC
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x31FADE4 Offset: 0x31FADE4 VA: 0x31FADE4
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x31FADEC Offset: 0x31FADEC VA: 0x31FADEC
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x31FADF4 Offset: 0x31FADF4 VA: 0x31FADF4
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0) { }

	// RVA: 0x31FADFC Offset: 0x31FADFC VA: 0x31FADFC
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x31FAE04 Offset: 0x31FAE04 VA: 0x31FAE04
	public void <>iFixBaseProxy_CloseRewardPool() { }

	// RVA: 0x31FAE0C Offset: 0x31FAE0C VA: 0x31FAE0C
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x31FAE14 Offset: 0x31FAE14 VA: 0x31FAE14
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum AutoRemoveCategory // TypeDefIndex: 20716
{

	// Fields
	public int value__; // 0x0
	public const UIGachaLimitContent.AutoRemoveCategory Other = 0;
	public const UIGachaLimitContent.AutoRemoveCategory GachaTicket = 1;
	public const UIGachaLimitContent.AutoRemoveCategory Token = 2;
	public const UIGachaLimitContent.AutoRemoveCategory Unique = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum CircleStage // TypeDefIndex: 20717
{

	// Fields
	public int value__; // 0x0
	public const UIGachaLimitContent.CircleStage NORMAL_RUNNING = 0;
	public const UIGachaLimitContent.CircleStage GET_REWARD = 1;
	public const UIGachaLimitContent.CircleStage END = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RewardIdx // TypeDefIndex: 20718
{

	// Fields
	public int idx; // 0x10
	public int iterationIdx; // 0x14

	// Methods

	// RVA: 0x31FAE1C Offset: 0x31FAE1C VA: 0x31FAE1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RateCurve // TypeDefIndex: 20719
{

	// Fields
	public float a; // 0x10
	public int powers; // 0x14
	public float endY; // 0x18

	// Methods

	// RVA: 0x31FAE24 Offset: 0x31FAE24 VA: 0x31FAE24
	public void .ctor() { }
}
