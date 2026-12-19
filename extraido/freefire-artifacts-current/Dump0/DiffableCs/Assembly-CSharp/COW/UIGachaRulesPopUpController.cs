// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaRulesPopUpController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20921
{

	// Fields
	protected UIGachaRulesPopUpView m_View; // 0xF0
	protected UIModelGacha m_ModelGacha; // 0xF8
	protected uint m_GachaID; // 0x100
	protected UIGachaRulesPopUpController.UIGachaRulesPopUpTab m_Tab; // 0x104
	protected bool m_NeedNavigateToPrice; // 0x108
	private const int HistoryRecordsPerPage = 10;
	private int m_HistoryPage; // 0x10C
	private uint m_HistoryChestId; // 0x110
	private uint m_HistoryChestSubId; // 0x114
	private bool m_HistoryListInitialized; // 0x118
	private ulong m_HistoryAvailabilityCheckTime; // 0x120
	protected List<UIGachaRulesPopUpGrandPrizeItemController> m_PrizeItemCtrlList; // 0x128
	private List<UIGachaRulesPopUpDropRateV1Controller> m_CommonDropRateV1CtrlList; // 0x130
	private List<UIGachaRulesPopUpDropRateV1Controller> m_DWGrandPrizeDropRateV1CtrlList; // 0x138
	private List<UIGachaRulesPopUpDropRateV1Controller> m_DWCommonRewardDropRateV1CtrlList; // 0x140
	protected List<UIGachaRulesPopUpDropRateV2ItemController> m_CommonDropRateV2ItemCtrlList; // 0x148
	private List<UIGachaRulesPopUpDropRateV2ItemController> m_DWGrandPrizeDropRateV2ItemCtrlList; // 0x150
	private List<UIGachaRulesPopUpDropRateV2ItemController> m_DWCommonRewardDropRateV2ItemCtrlList; // 0x158
	protected List<UILabel> m_GuaranteedDropLabelList; // 0x160
	protected const int MAXTOKENCOUNT = 5;
	private Coroutine m_DelayBuildTTAllDorpRateUITable2Coroutine; // 0x168

	// Methods

	// RVA: 0x32E4798 Offset: 0x32E4798 VA: 0x32E4798
	public static ResourceID GetResourceID() { }

	// RVA: 0x32E484C Offset: 0x32E484C VA: 0x32E484C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32E540C Offset: 0x32E540C VA: 0x32E540C
	private void ShowLimitedRareProbabilityTips(object[] param) { }

	// RVA: 0x32E91C4 Offset: 0x32E91C4 VA: 0x32E91C4 Slot: 80
	protected virtual void ShowRareProbabilityTips(UiGachaProbabilityGettedContext ctx) { }

	// RVA: 0x32E8240 Offset: 0x32E8240 VA: 0x32E8240
	private List<UIGachaRulesPopUpRateItemData> GetDropRateV1ItemList(List<GachaShowItem> showItemList, uint rare) { }

	// RVA: 0x32EC0FC Offset: 0x32EC0FC VA: 0x32EC0FC Slot: 81
	public virtual void SetViewData(uint chestID) { }

	// RVA: 0x32EC2AC Offset: 0x32EC2AC VA: 0x32EC2AC
	protected void LogRulesPopupTabClick(string tabName) { }

	// RVA: 0x32EC404 Offset: 0x32EC404 VA: 0x32EC404 Slot: 82
	protected virtual void SetDropRateTabActive() { }

	// RVA: 0x32EC600 Offset: 0x32EC600 VA: 0x32EC600
	public void NavigateToGuaranteedDrop() { }

	// RVA: 0x32EC6B8 Offset: 0x32EC6B8 VA: 0x32EC6B8
	public void NavigateToPrice() { }

	// RVA: 0x32E7A00 Offset: 0x32E7A00 VA: 0x32E7A00
	protected void TryNavigateToPriceAfterPopulated() { }

	// RVA: 0x32EC738 Offset: 0x32EC738 VA: 0x32EC738 Slot: 83
	protected virtual void OnRulesTabSelect(UIToggleButton btn) { }

	// RVA: 0x32EC9C0 Offset: 0x32EC9C0 VA: 0x32EC9C0 Slot: 84
	protected virtual void OnDropRateTabSelect(UIToggleButton btn) { }

	// RVA: 0x32E712C Offset: 0x32E712C VA: 0x32E712C
	private void SetGuaranteedDropLabel(UILabel label, uint chestID) { }

	// RVA: 0x32E69E8 Offset: 0x32E69E8 VA: 0x32E69E8
	private void SetTokenTowerAllCanGotGuaranteedDropLabel(uint chestID) { }

	// RVA: 0x32E5284 Offset: 0x32E5284 VA: 0x32E5284
	private void InitTTAllDorpRateItemTemplate() { }

	// RVA: 0x32E7AB8 Offset: 0x32E7AB8 VA: 0x32E7AB8
	private void CreateTTAllDorpRateUITable2RoundItem(uint round, LevelProbability pr, bool isUseV1) { }

	// RVA: 0x32E812C Offset: 0x32E812C VA: 0x32E812C
	private void BuildTTAllDorpRateUITable2() { }

	[IteratorStateMachine]
	// RVA: 0x32ED488 Offset: 0x32ED488 VA: 0x32ED488
	private IEnumerator SetTTAllDorpRateUITable2OffsetCoroutine() { }

	// RVA: 0x32ED564 Offset: 0x32ED564 VA: 0x32ED564
	private List<Transform> GetAllActiveTransformAboveTTAllDorpRateUITable2() { }

	// RVA: 0x32ED79C Offset: 0x32ED79C VA: 0x32ED79C
	private float GetAllAdditionalPaddingAboveTTAllDorpRateUITable2() { }

	// RVA: 0x32ED878 Offset: 0x32ED878 VA: 0x32ED878
	private void Update() { }

	// RVA: 0x32EC1A4 Offset: 0x32EC1A4 VA: 0x32EC1A4
	private void RefreshHistoryTab() { }

	// RVA: 0x32ED9A8 Offset: 0x32ED9A8 VA: 0x32ED9A8
	private void OnHistoryTabSelect(UIToggleButton btn) { }

	// RVA: 0x32EDA14 Offset: 0x32EDA14 VA: 0x32EDA14
	private void ShowHistory(bool logClick) { }

	// RVA: 0x32EDCF8 Offset: 0x32EDCF8 VA: 0x32EDCF8
	private void RefreshHistoryList() { }

	// RVA: 0x32EE0CC Offset: 0x32EE0CC VA: 0x32EE0CC
	private void PreviousHistoryPage(GameObject sender) { }

	// RVA: 0x32EE150 Offset: 0x32EE150 VA: 0x32EE150
	private void NextHistoryPage(GameObject sender) { }

	// RVA: 0x32EE1C4 Offset: 0x32EE1C4 VA: 0x32EE1C4 Slot: 85
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x32EE254 Offset: 0x32EE254 VA: 0x32EE254 Slot: 86
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x32EE4B0 Offset: 0x32EE4B0 VA: 0x32EE4B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x32EE6C8 Offset: 0x32EE6C8 VA: 0x32EE6C8
	private int <ShowLimitedRareProbabilityTips>b__24_0(LevelProbability a, LevelProbability b) { }

	[CompilerGenerated]
	// RVA: 0x32EE738 Offset: 0x32EE738 VA: 0x32EE738
	private int <ShowLimitedRareProbabilityTips>b__24_1(LevelProbability a, LevelProbability b) { }

	[CompilerGenerated]
	// RVA: 0x32EE7A8 Offset: 0x32EE7A8 VA: 0x32EE7A8
	private int <ShowRareProbabilityTips>b__25_2(LevelProbability a, LevelProbability b) { }

	[CompilerGenerated]
	// RVA: 0x32EE818 Offset: 0x32EE818 VA: 0x32EE818
	private int <ShowRareProbabilityTips>b__25_5(LevelProbability a, LevelProbability b) { }

	[CompilerGenerated]
	// RVA: 0x32EE888 Offset: 0x32EE888 VA: 0x32EE888
	private UITable2.IUITable2Item <InitTTAllDorpRateItemTemplate>b__37_0() { }

	[CompilerGenerated]
	// RVA: 0x32EE93C Offset: 0x32EE93C VA: 0x32EE93C
	private UITable2.IUITable2Item <InitTTAllDorpRateItemTemplate>b__37_1() { }

	[CompilerGenerated]
	// RVA: 0x32EE9F0 Offset: 0x32EE9F0 VA: 0x32EE9F0
	private UITable2.IUITable2Item <InitTTAllDorpRateItemTemplate>b__37_2() { }

	// RVA: 0x32EEAA4 Offset: 0x32EEAA4 VA: 0x32EEAA4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum UIGachaRulesPopUpTab // TypeDefIndex: 20911
{

	// Fields
	public int value__; // 0x0
	public const UIGachaRulesPopUpController.UIGachaRulesPopUpTab None = 0;
	public const UIGachaRulesPopUpController.UIGachaRulesPopUpTab Rule = 1;
	public const UIGachaRulesPopUpController.UIGachaRulesPopUpTab DropRate = 2;
	public const UIGachaRulesPopUpController.UIGachaRulesPopUpTab History = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TTAllDorpRateItemTemplateType // TypeDefIndex: 20912
{

	// Fields
	public int value__; // 0x0
	public const UIGachaRulesPopUpController.TTAllDorpRateItemTemplateType DescLabel = 0;
	public const UIGachaRulesPopUpController.TTAllDorpRateItemTemplateType DropRateV1 = 1;
	public const UIGachaRulesPopUpController.TTAllDorpRateItemTemplateType DropRateV2 = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class HistoryListCallbacks : IEasyList // TypeDefIndex: 20913
{

	// Fields
	private readonly UIGachaRulesPopUpController m_Owner; // 0x10

	// Methods

	// RVA: 0x32EDCC4 Offset: 0x32EDCC4 VA: 0x32EDCC4
	public void .ctor(UIGachaRulesPopUpController owner) { }

	// RVA: 0x32EEAAC Offset: 0x32EEAAC VA: 0x32EEAAC Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x32EEB94 Offset: 0x32EEB94 VA: 0x32EEB94 Slot: 5
	public void CloseItemController(UIEasyListItemController item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20914
{

	// Fields
	public static readonly UIGachaRulesPopUpController.<>c <>9; // 0x0
	public static Predicate<LevelProbability> <>9__25_0; // 0x8
	public static Predicate<LevelProbability> <>9__25_3; // 0x10
	public static Comparison<UIGachaRulesPopUpRateItemData> <>9__26_0; // 0x18

	// Methods

	// RVA: 0x32EEC80 Offset: 0x32EEC80 VA: 0x32EEC80
	private static void .cctor() { }

	// RVA: 0x32EECE4 Offset: 0x32EECE4 VA: 0x32EECE4
	public void .ctor() { }

	// RVA: 0x32EECEC Offset: 0x32EECEC VA: 0x32EECEC
	internal bool <ShowRareProbabilityTips>b__25_0(LevelProbability x) { }

	// RVA: 0x32EED0C Offset: 0x32EED0C VA: 0x32EED0C
	internal bool <ShowRareProbabilityTips>b__25_3(LevelProbability x) { }

	// RVA: 0x32EED2C Offset: 0x32EED2C VA: 0x32EED2C
	internal int <GetDropRateV1ItemList>b__26_0(UIGachaRulesPopUpRateItemData x, UIGachaRulesPopUpRateItemData y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 20915
{

	// Fields
	public uint currentRound; // 0x10

	// Methods

	// RVA: 0x32EC0EC Offset: 0x32EC0EC VA: 0x32EC0EC
	public void .ctor() { }

	// RVA: 0x32EED64 Offset: 0x32EED64 VA: 0x32EED64
	internal bool <ShowRareProbabilityTips>b__1(LevelProbability x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_1 // TypeDefIndex: 20916
{

	// Fields
	public uint currentRound; // 0x10

	// Methods

	// RVA: 0x32EC0F4 Offset: 0x32EC0F4 VA: 0x32EC0F4
	public void .ctor() { }

	// RVA: 0x32EED88 Offset: 0x32EED88 VA: 0x32EED88
	internal bool <ShowRareProbabilityTips>b__4(LevelProbability x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 20917
{

	// Fields
	public UILabel label; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x32ED430 Offset: 0x32ED430 VA: 0x32ED430
	public void .ctor() { }

	// RVA: 0x32EEDAC Offset: 0x32EEDAC VA: 0x32EEDAC
	internal void <SetGuaranteedDropLabel>b__0(bool downloadResult, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 20918
{

	// Fields
	public uint curGuaranteedDrop; // 0x10
	public int round; // 0x14

	// Methods

	// RVA: 0x32ED438 Offset: 0x32ED438 VA: 0x32ED438
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_1 // TypeDefIndex: 20919
{

	// Fields
	public UILabel label; // 0x10
	public UIGachaRulesPopUpController.<>c__DisplayClass36_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x32ED440 Offset: 0x32ED440 VA: 0x32ED440
	public void .ctor() { }

	// RVA: 0x32EF0B0 Offset: 0x32EF0B0 VA: 0x32EF0B0
	internal void <SetTokenTowerAllCanGotGuaranteedDropLabel>b__0(bool downloadResult, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetTTAllDorpRateUITable2OffsetCoroutine>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20920
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaRulesPopUpController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32ED538 Offset: 0x32ED538 VA: 0x32ED538
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32EF478 Offset: 0x32EF478 VA: 0x32EF478 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32EF47C Offset: 0x32EF47C VA: 0x32EF47C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32EF7C4 Offset: 0x32EF7C4 VA: 0x32EF7C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32EF7CC Offset: 0x32EF7CC VA: 0x32EF7CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32EF80C Offset: 0x32EF80C VA: 0x32EF80C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
