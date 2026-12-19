// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2GameAssistWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22610
{

	// Fields
	protected UILobbyV2GameAssistWndView m_View; // 0xF0
	private List<UILobbyV2GameAssistTabItemController> m_TabItemList; // 0xF8
	private List<int> m_FirstTabTiltePosList; // 0x100
	private UIModelGameAssistantIntroduction m_ModelGameAssist; // 0x108
	private UIModelRankingTips m_ModelRankingTips; // 0x110
	private UIModelSparkPet m_ModelSparkPet; // 0x118
	private const uint TITLE_POS_OFFSET = 5;
	private ELobbyAssistWndTab m_CurSelectTab; // 0x120
	private ELobbyAssistDataType m_CurBubbleType; // 0x124
	private Vector3 m_LastScrollViewPos; // 0x128
	private Vector2 m_LastScrollViewOffset; // 0x134
	private int m_ScrollToIndex; // 0x13C
	private int m_LastSyncedTabScrollIndex; // 0x140
	private float m_ScrollPercent; // 0x144
	private List<bool> m_HasDataToGetList; // 0x148
	private List<ulong> m_ReadMailInfoList; // 0x150
	private bool m_CanUpdateChanegTab; // 0x158
	private bool m_HasEnteredTipsTab; // 0x159
	private Vector2 TITLE_SIZE; // 0x15C
	private Vector2 REWARD_SIZE; // 0x164
	private Vector2 CLANINVITE_SIZE; // 0x16C
	private Vector2 REQUEST_SIZE; // 0x174
	private Vector2 TIPS_SIZE; // 0x17C
	private Vector2 WISH_SIZE; // 0x184
	private Vector2 CDN_BIG_SIZE; // 0x18C
	private Vector2 CDN_SMALL_SIZE; // 0x194
	private Vector2 SQUADTREASURE_SIZE; // 0x19C
	private Vector2 RELAYMART_SIZE; // 0x1A4
	private Vector2 HIGHLIGHTMOMENT_SIZE; // 0x1AC
	private Vector2 REPORTFEEDBACK_SIZE; // 0x1B4
	private const int TODAY_BATTLE_REPORT_WIDTH = 627;

	// Methods

	// RVA: 0x3B928B0 Offset: 0x3B928B0 VA: 0x3B928B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B8362C Offset: 0x3B8362C VA: 0x3B8362C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B887D0 Offset: 0x3B887D0 VA: 0x3B887D0
	public void StoreClanInviteData() { }

	// RVA: 0x3B93038 Offset: 0x3B93038 VA: 0x3B93038
	private void InitDictStatePullAgreement() { }

	// RVA: 0x3B8393C Offset: 0x3B8393C VA: 0x3B8393C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3B83A00 Offset: 0x3B83A00 VA: 0x3B83A00 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B83D08 Offset: 0x3B83D08 VA: 0x3B83D08 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B93198 Offset: 0x3B93198 VA: 0x3B93198
	private void SetMailRead() { }

	// RVA: 0x3B935D4 Offset: 0x3B935D4 VA: 0x3B935D4
	private bool CheckAllAssistDataReady() { }

	// RVA: 0x3B93780 Offset: 0x3B93780 VA: 0x3B93780
	public void AddMailIdRead(ulong id) { }

	// RVA: 0x3B938B8 Offset: 0x3B938B8 VA: 0x3B938B8
	public void SetViewData(ELobbyAssistDataType curBubbleType) { }

	// RVA: 0x3B9391C Offset: 0x3B9391C VA: 0x3B9391C
	public void ReadyRefreshView() { }

	// RVA: 0x3B7F0C8 Offset: 0x3B7F0C8 VA: 0x3B7F0C8
	public UITable2 GetAssistTable2() { }

	// RVA: 0x3B85720 Offset: 0x3B85720 VA: 0x3B85720
	public void ShowTabInfoByIndex(int index) { }

	// RVA: 0x3B949F0 Offset: 0x3B949F0 VA: 0x3B949F0
	private void ClearAntiHackReportFeedbackRedDots() { }

	// RVA: 0x3B948C4 Offset: 0x3B948C4 VA: 0x3B948C4
	private void RequestCheckAvailableDiscountCodes(int index) { }

	// RVA: 0x3B84FB8 Offset: 0x3B84FB8 VA: 0x3B84FB8
	public List<UITable2.Item> GetAssistItemList() { }

	// RVA: 0x3B94A9C Offset: 0x3B94A9C VA: 0x3B94A9C
	private void Update() { }

	// RVA: 0x3B94B44 Offset: 0x3B94B44 VA: 0x3B94B44
	private void UpdateChangeTab() { }

	// RVA: 0x3B9295C Offset: 0x3B9295C VA: 0x3B9295C
	private void InitTableItemTemplate() { }

	// RVA: 0x3B9485C Offset: 0x3B9485C VA: 0x3B9485C
	private void RefreshContentByIndex(int index) { }

	// RVA: 0x3B9510C Offset: 0x3B9510C VA: 0x3B9510C
	private int GetFirstFitTypeItemToScroll(List<int> typeList) { }

	// RVA: 0x3B95268 Offset: 0x3B95268 VA: 0x3B95268
	private bool CheckTitleChileTypeIsFit(AssistTitleInfo titleInfo, List<int> typeList) { }

	// RVA: 0x3B942C4 Offset: 0x3B942C4 VA: 0x3B942C4
	private void SyncTabScrollViewByTabIndex(int index) { }

	// RVA: 0x3B9543C Offset: 0x3B9543C VA: 0x3B9543C
	private int GetTabItemIndex(ELobbyAssistWndTab tabType) { }

	[IDTag(0)]
	// RVA: 0x3B94604 Offset: 0x3B94604 VA: 0x3B94604
	private void RefreshTabHighLight(int index) { }

	// RVA: 0x3B95554 Offset: 0x3B95554 VA: 0x3B95554
	private int GetTitleIndexByTableIndex(int curShowIndex) { }

	// RVA: 0x3B88734 Offset: 0x3B88734 VA: 0x3B88734
	public void ShowRuleCdn(int curShowIndex) { }

	// RVA: 0x3B956C8 Offset: 0x3B956C8 VA: 0x3B956C8
	private int GetTableIndexByTitleIndex(int titleIndex) { }

	// RVA: 0x3B93B78 Offset: 0x3B93B78 VA: 0x3B93B78
	private void RefreshView(bool needRebuild = false, bool firstBuild = false) { }

	// RVA: 0x3B96CA8 Offset: 0x3B96CA8 VA: 0x3B96CA8
	private void SetEmptyContainerState(bool show) { }

	// RVA: 0x3B96DA4 Offset: 0x3B96DA4 VA: 0x3B96DA4
	private int GetInitialTodayBattleReportHeight() { }

	// RVA: 0x3B9583C Offset: 0x3B9583C VA: 0x3B9583C
	private void RefreshTableView(List<IGameAssistItemData> dataList, bool needRebuild = false) { }

	// RVA: 0x3B96F30 Offset: 0x3B96F30 VA: 0x3B96F30
	private bool CheckNeedHideLine(ELobbyAssistDataType curType, ELobbyAssistDataType nextType) { }

	// RVA: 0x3B96FB0 Offset: 0x3B96FB0 VA: 0x3B96FB0
	private bool CheckUseSmallCdnSize(IGameAssistItemData assistData) { }

	// RVA: 0x3B95000 Offset: 0x3B95000 VA: 0x3B95000
	private void Scroll(UILobbyV2GameAssistWndController.EScrollType type) { }

	// RVA: 0x3B9712C Offset: 0x3B9712C VA: 0x3B9712C Slot: 80
	protected virtual UILobbyV2GameAssistTabItemController OpenTabItem() { }

	[IDTag(1)]
	// RVA: 0x3B93EF8 Offset: 0x3B93EF8 VA: 0x3B93EF8
	private void RefreshTabHighLight(bool isFirstBuild) { }

	// RVA: 0x3B9665C Offset: 0x3B9665C VA: 0x3B9665C
	private void RefreshTabView(List<IGameAssistItemData> dataList, bool firstBuild) { }

	// RVA: 0x3B97258 Offset: 0x3B97258 VA: 0x3B97258 Slot: 39
	public override void Show() { }

	// RVA: 0x3B972D0 Offset: 0x3B972D0 VA: 0x3B972D0 Slot: 40
	public override void Hide() { }

	// RVA: 0x3B97348 Offset: 0x3B97348 VA: 0x3B97348 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B97580 Offset: 0x3B97580 VA: 0x3B97580 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B96A3C Offset: 0x3B96A3C VA: 0x3B96A3C
	private void RefreshSquadTreasureView(List<IGameAssistItemData> dataList) { }

	// RVA: 0x3B83DCC Offset: 0x3B83DCC VA: 0x3B83DCC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B9760C Offset: 0x3B9760C VA: 0x3B9760C
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_0() { }

	[CompilerGenerated]
	// RVA: 0x3B976C0 Offset: 0x3B976C0 VA: 0x3B976C0
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_1() { }

	[CompilerGenerated]
	// RVA: 0x3B97774 Offset: 0x3B97774 VA: 0x3B97774
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_2() { }

	[CompilerGenerated]
	// RVA: 0x3B97828 Offset: 0x3B97828 VA: 0x3B97828
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_3() { }

	[CompilerGenerated]
	// RVA: 0x3B978DC Offset: 0x3B978DC VA: 0x3B978DC
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_4() { }

	[CompilerGenerated]
	// RVA: 0x3B97990 Offset: 0x3B97990 VA: 0x3B97990
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_5() { }

	[CompilerGenerated]
	// RVA: 0x3B97A44 Offset: 0x3B97A44 VA: 0x3B97A44
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_6() { }

	[CompilerGenerated]
	// RVA: 0x3B97AF8 Offset: 0x3B97AF8 VA: 0x3B97AF8
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_7() { }

	[CompilerGenerated]
	// RVA: 0x3B97BAC Offset: 0x3B97BAC VA: 0x3B97BAC
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_8() { }

	[CompilerGenerated]
	// RVA: 0x3B97C60 Offset: 0x3B97C60 VA: 0x3B97C60
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_9() { }

	[CompilerGenerated]
	// RVA: 0x3B97D14 Offset: 0x3B97D14 VA: 0x3B97D14
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_10() { }

	[CompilerGenerated]
	// RVA: 0x3B97DC8 Offset: 0x3B97DC8 VA: 0x3B97DC8
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_11() { }

	[CompilerGenerated]
	// RVA: 0x3B97E7C Offset: 0x3B97E7C VA: 0x3B97E7C
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_12() { }

	[CompilerGenerated]
	// RVA: 0x3B97F30 Offset: 0x3B97F30 VA: 0x3B97F30
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_13() { }

	[CompilerGenerated]
	// RVA: 0x3B97FE4 Offset: 0x3B97FE4 VA: 0x3B97FE4
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_14() { }

	[CompilerGenerated]
	// RVA: 0x3B98098 Offset: 0x3B98098 VA: 0x3B98098
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_15() { }

	[CompilerGenerated]
	// RVA: 0x3B9814C Offset: 0x3B9814C VA: 0x3B9814C
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_16() { }

	[CompilerGenerated]
	// RVA: 0x3B98200 Offset: 0x3B98200 VA: 0x3B98200
	private UITable2.IUITable2Item <InitTableItemTemplate>b__51_17() { }

	// RVA: 0x3B982B4 Offset: 0x3B982B4 VA: 0x3B982B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B982BC Offset: 0x3B982BC VA: 0x3B982BC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3B982C4 Offset: 0x3B982C4 VA: 0x3B982C4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3B982CC Offset: 0x3B982CC VA: 0x3B982CC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3B982D4 Offset: 0x3B982D4 VA: 0x3B982D4
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3B982DC Offset: 0x3B982DC VA: 0x3B982DC
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EScrollType // TypeDefIndex: 22607
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2GameAssistWndController.EScrollType TabBtnClick = 0;
	public const UILobbyV2GameAssistWndController.EScrollType PosUnChange = 1;
	public const UILobbyV2GameAssistWndController.EScrollType ScrollToItem = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 22608
{

	// Fields
	public UILobbyV2GameAssistWndController <>4__this; // 0x10
	public int i; // 0x18
	public Predicate<IGameAssistItemData> <>9__0; // 0x20

	// Methods

	// RVA: 0x3BBF38C Offset: 0x3BBF38C VA: 0x3BBF38C
	public void .ctor() { }

	// RVA: 0x3BBF394 Offset: 0x3BBF394 VA: 0x3BBF394
	internal bool <SetMailRead>b__0(IGameAssistItemData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 22609
{

	// Fields
	public ELobbyAssistWndTab tabType; // 0x10

	// Methods

	// RVA: 0x3BBF4A0 Offset: 0x3BBF4A0 VA: 0x3BBF4A0
	public void .ctor() { }

	// RVA: 0x3BBF4A8 Offset: 0x3BBF4A8 VA: 0x3BBF4A8
	internal bool <GetTabItemIndex>b__0(UILobbyV2GameAssistTabItemController tabItem) { }
}
