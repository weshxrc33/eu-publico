// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanController : UINavigationController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 20056
{

	// Fields
	private AutoPopup m_AutoPopup; // 0x128
	private bool m_AutoPopupTasksAdded; // 0x130
	protected Color unselectIconColor; // 0x134
	protected Color selectIconColor; // 0x144
	private UIClanViewExt m_View; // 0x158
	private ClanLuckyBagConfigData m_ClanLuckyBagConfigData; // 0x160
	private UIClanMainPageController m_ClanMainPageController; // 0x168
	private UIClanMemberPageController m_ClanMemberPageController; // 0x170
	private UIClanActiveController m_ClanActiveController; // 0x178
	private UIClanWarV2MainController m_ClanWarMainController; // 0x180
	private UIClanWarChampionshipController m_ClanWarChampionship; // 0x188
	private UIClanWarV2RoundChangeController m_ClanWarRoundChangeController; // 0x190
	private UIClanTrendPageController m_ClanTrendController; // 0x198
	private UIWidget m_DetailBtnWidget; // 0x1A0
	private UICommonGuideController m_GuideCtrl; // 0x1A8
	private UIModelClan m_ModelClan; // 0x1B0
	private UIModelClanWarV2 m_ModelClanWarV2; // 0x1B8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0x1C0
	private UIModelUser m_ModelUser; // 0x1C8
	private List<UIClanController.ClanTabData> m_ClanTabDataList; // 0x1D0
	private UIClanDrawerTabController m_DrawerTabCtrl; // 0x1D8
	private List<StandardTabItemViewData> m_MainTabDataList; // 0x1E0
	private List<StandardSubTabItemViewData> m_SubTabDataList; // 0x1E8
	private UIClanController.ClanTab m_CurrentClanTab; // 0x1F0
	private UIClanController.ClanWarSubTab m_ClanWarSubTab; // 0x1F4
	private uint m_ClanWarStageDelayCall; // 0x1F8
	private ClanWarV2Stage m_ClanWarStage; // 0x200
	private const uint GotoLeaderBoardItemId = 0;
	private bool hasAddTopBarTokenAndJumpBtn; // 0x208
	private bool m_NeedShowGuideOnClanMainPage; // 0x209
	private const string BG_LAYER = "Layer_AvatarBG";
	private UIClanTopLeftController m_ClanTopLeftController; // 0x210

	// Properties
	public bool NeedShowGuideOnClanMainPage { get; }

	// Methods

	// RVA: 0x2ED4040 Offset: 0x2ED4040 VA: 0x2ED4040
	public bool get_NeedShowGuideOnClanMainPage() { }

	// RVA: 0x2ED40A0 Offset: 0x2ED40A0 VA: 0x2ED40A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2ED414C Offset: 0x2ED414C VA: 0x2ED414C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2ED5214 Offset: 0x2ED5214 VA: 0x2ED5214 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2ED536C Offset: 0x2ED536C VA: 0x2ED536C
	private void Update() { }

	// RVA: 0x2ED53EC Offset: 0x2ED53EC VA: 0x2ED53EC
	private void AddAutoPopupTasks() { }

	// RVA: 0x2ED5670 Offset: 0x2ED5670 VA: 0x2ED5670 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	[IteratorStateMachine]
	// RVA: 0x2ED59A4 Offset: 0x2ED59A4 VA: 0x2ED59A4
	private IEnumerator DelayInit(int targetTab, int targetWnd, int targetClanWarSubTab) { }

	// RVA: 0x2ED63A4 Offset: 0x2ED63A4 VA: 0x2ED63A4 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2ED62E0 Offset: 0x2ED62E0 VA: 0x2ED62E0
	private void RefreshClanPageTopBarShowState(bool showClanTopBar, EClanTopBarShowState showState = 0) { }

	// RVA: 0x2ED64E8 Offset: 0x2ED64E8 VA: 0x2ED64E8 Slot: 79
	private void COW.ITipsDelegate.OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2ED4A8C Offset: 0x2ED4A8C VA: 0x2ED4A8C
	private void InitClanTabData() { }

	// RVA: 0x2ED6568 Offset: 0x2ED6568 VA: 0x2ED6568
	private string SetClanWarTabTitle() { }

	// RVA: 0x2ED6720 Offset: 0x2ED6720 VA: 0x2ED6720
	public void CreateDrawerTab(int targetTab = 0, bool selectDeafultTab = true) { }

	[IDTag(0)]
	// RVA: 0x2ED7DF0 Offset: 0x2ED7DF0 VA: 0x2ED7DF0
	private void DoLog(UIClanController.ClanTab tabType) { }

	[IDTag(1)]
	// RVA: 0x2ED7FE4 Offset: 0x2ED7FE4 VA: 0x2ED7FE4
	private void DoLog(UIClanController.ClanWarSubTab tabType) { }

	// RVA: 0x2ED814C Offset: 0x2ED814C VA: 0x2ED814C
	private void ShowLeftTabs(bool show) { }

	// RVA: 0x2ED81D4 Offset: 0x2ED81D4 VA: 0x2ED81D4
	private void OnGroupJoin(UiLobbygroupJoinContext ctx) { }

	// RVA: 0x2ED8310 Offset: 0x2ED8310 VA: 0x2ED8310
	private void OnToggleMainPageTabChange() { }

	// RVA: 0x2ED848C Offset: 0x2ED848C VA: 0x2ED848C
	private void ChangeTopBar() { }

	// RVA: 0x2ED7B38 Offset: 0x2ED7B38 VA: 0x2ED7B38
	private void AddTopBarTokenAndJumpBtn() { }

	// RVA: 0x2ED85C0 Offset: 0x2ED85C0 VA: 0x2ED85C0
	private void GotoClanLeaderBoard() { }

	// RVA: 0x2ED8D48 Offset: 0x2ED8D48 VA: 0x2ED8D48
	private void GotoClanSearch() { }

	// RVA: 0x2ED84F4 Offset: 0x2ED84F4 VA: 0x2ED84F4
	private void SetJumpBtnState() { }

	// RVA: 0x2ED8E08 Offset: 0x2ED8E08 VA: 0x2ED8E08
	private void RefreshClanCurrencyCnt() { }

	// RVA: 0x2ED8E64 Offset: 0x2ED8E64 VA: 0x2ED8E64
	private void OnToggleActiveChange() { }

	// RVA: 0x2ED8FE4 Offset: 0x2ED8FE4 VA: 0x2ED8FE4
	private void OnToggleMemberListTabChange() { }

	// RVA: 0x2ED921C Offset: 0x2ED921C VA: 0x2ED921C
	private void OnTabClanWarSelect() { }

	// RVA: 0x2ED92AC Offset: 0x2ED92AC VA: 0x2ED92AC
	private void OnTabChampionshipSelect() { }

	// RVA: 0x2ED6274 Offset: 0x2ED6274 VA: 0x2ED6274
	private void RefreshChampionshipContent() { }

	// RVA: 0x2ED5E34 Offset: 0x2ED5E34 VA: 0x2ED5E34
	private void RefreshClanWarContent() { }

	// RVA: 0x2ED99B8 Offset: 0x2ED99B8 VA: 0x2ED99B8
	private void RecoverUIHiddenByPop() { }

	// RVA: 0x2ED9778 Offset: 0x2ED9778 VA: 0x2ED9778
	private void ShowClanWarMain() { }

	// RVA: 0x2ED9450 Offset: 0x2ED9450 VA: 0x2ED9450
	private void ShowClanWarChampionship() { }

	// RVA: 0x2ED5A8C Offset: 0x2ED5A8C VA: 0x2ED5A8C
	private void RefreshDisplayContent(bool needSendEvent = true) { }

	// RVA: 0x2ED9A54 Offset: 0x2ED9A54 VA: 0x2ED9A54
	private void RefreshBottomLeftBtn() { }

	// RVA: 0x2ED96F0 Offset: 0x2ED96F0 VA: 0x2ED96F0
	private void ShowBottomLeftTable(bool show) { }

	// RVA: 0x2ED9D08 Offset: 0x2ED9D08 VA: 0x2ED9D08 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2ED9E28 Offset: 0x2ED9E28 VA: 0x2ED9E28 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EDA554 Offset: 0x2EDA554 VA: 0x2EDA554 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x2EDA768 Offset: 0x2EDA768 VA: 0x2EDA768
	private void ShowClanMainPageProgressBarGuide() { }

	// RVA: 0x2EDA87C Offset: 0x2EDA87C VA: 0x2EDA87C
	private void OnClickToken() { }

	// RVA: 0x2EDAA48 Offset: 0x2EDAA48 VA: 0x2EDAA48
	private void OnClanCurrencyBtnClick(object[] data) { }

	// RVA: 0x2EDAC40 Offset: 0x2EDAC40 VA: 0x2EDAC40
	private void OnClanRoomClick() { }

	// RVA: 0x2EDB068 Offset: 0x2EDB068 VA: 0x2EDB068
	private void OnRedPacketClicked() { }

	// RVA: 0x2EDB200 Offset: 0x2EDB200 VA: 0x2EDB200
	private void TryEnableShowRoomListBtnPositively() { }

	// RVA: 0x2EDB3E4 Offset: 0x2EDB3E4 VA: 0x2EDB3E4
	private void TryEnableShowRoomListBtnNegatively() { }

	[IDTag(1)]
	// RVA: 0x2ED9CA4 Offset: 0x2ED9CA4 VA: 0x2ED9CA4
	private void TryEnableShowRoomListBtn() { }

	[IDTag(0)]
	// RVA: 0x2EDB264 Offset: 0x2EDB264 VA: 0x2EDB264
	private void TryEnableShowRoomListBtn(bool enableFromEvent) { }

	// RVA: 0x2EDB468 Offset: 0x2EDB468 VA: 0x2EDB468
	private void OnTrendPageShow() { }

	// RVA: 0x2EDB5F4 Offset: 0x2EDB5F4 VA: 0x2EDB5F4
	private void OnGotoClanTab(uint param) { }

	// RVA: 0x2EDB6C4 Offset: 0x2EDB6C4 VA: 0x2EDB6C4
	public void SelectTabByIndex(UIClanController.ClanTab tab) { }

	// RVA: 0x2ECB3D0 Offset: 0x2ECB3D0 VA: 0x2ECB3D0
	public void SelectTabByIndexAndSubIndex(int tab, int subTab) { }

	// RVA: 0x2ED4F14 Offset: 0x2ED4F14 VA: 0x2ED4F14
	private void RefreshClanWarStage() { }

	// RVA: 0x2EDB948 Offset: 0x2EDB948 VA: 0x2EDB948 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2EDBA58 Offset: 0x2EDBA58 VA: 0x2EDBA58 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2ED8A40 Offset: 0x2ED8A40 VA: 0x2ED8A40
	private void GotoLeaderBoard_ClanActive() { }

	// RVA: 0x2ED8798 Offset: 0x2ED8798 VA: 0x2ED8798
	private void GotoLeaderBoard_ClanWar() { }

	// RVA: 0x2ED8C18 Offset: 0x2ED8C18 VA: 0x2ED8C18
	private void GotoLeaderBoard_ClanWarChmapionship() { }

	// RVA: 0x2EDBB68 Offset: 0x2EDBB68 VA: 0x2EDBB68 Slot: 48
	public override void BeforeSharePreview() { }

	// RVA: 0x2EDBBCC Offset: 0x2EDBBCC VA: 0x2EDBBCC Slot: 49
	public override void AfterSharePreview() { }

	// RVA: 0x2EDBC30 Offset: 0x2EDBC30 VA: 0x2EDBC30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2EDBDE0 Offset: 0x2EDBDE0 VA: 0x2EDBDE0
	private void <RefreshClanWarContent>b__68_0() { }

	// RVA: 0x2EDBE10 Offset: 0x2EDBE10 VA: 0x2EDBE10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EDBE18 Offset: 0x2EDBE18 VA: 0x2EDBE18
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2EDBE20 Offset: 0x2EDBE20 VA: 0x2EDBE20
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2EDBE28 Offset: 0x2EDBE28 VA: 0x2EDBE28
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2EDBE30 Offset: 0x2EDBE30 VA: 0x2EDBE30
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x2EDBE38 Offset: 0x2EDBE38 VA: 0x2EDBE38
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2EDBE40 Offset: 0x2EDBE40 VA: 0x2EDBE40
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x2EDBE48 Offset: 0x2EDBE48 VA: 0x2EDBE48
	public void <>iFixBaseProxy_BeforeSharePreview() { }

	// RVA: 0x2EDBE50 Offset: 0x2EDBE50 VA: 0x2EDBE50
	public void <>iFixBaseProxy_AfterSharePreview() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ClanTab // TypeDefIndex: 20048
{

	// Fields
	public int value__; // 0x0
	public const UIClanController.ClanTab MainPage = 0;
	public const UIClanController.ClanTab Members = 1;
	public const UIClanController.ClanTab Active = 2;
	public const UIClanController.ClanTab ClanWarV2 = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ClanWarSubTab // TypeDefIndex: 20049
{

	// Fields
	public int value__; // 0x0
	public const UIClanController.ClanWarSubTab None = 0;
	public const UIClanController.ClanWarSubTab ClanWar = 1;
	public const UIClanController.ClanWarSubTab Championship = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ClanWnd // TypeDefIndex: 20050
{

	// Fields
	public int value__; // 0x0
	public const UIClanController.ClanWnd None = 0;
	public const UIClanController.ClanWnd RequestClanWnd = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ClanMemberWnd // TypeDefIndex: 20051
{

	// Fields
	public int value__; // 0x0
	public const UIClanController.ClanMemberWnd None = 0;
	public const UIClanController.ClanMemberWnd ApplyWnd = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClanTabData // TypeDefIndex: 20052
{

	// Fields
	public UIClanController.ClanTab m_ClanTab; // 0x10
	public string m_Title; // 0x18
	public ETipsType m_RedDot; // 0x20
	public Action m_OnSelectTab; // 0x28
	public List<int> m_SubTabs; // 0x30
	public bool hasRedDot; // 0x38

	// Methods

	// RVA: 0x2ED6560 Offset: 0x2ED6560 VA: 0x2ED6560
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 20053
{

	// Fields
	public StandardTabItemViewData mainTabData; // 0x10
	public UIClanController <>4__this; // 0x18

	// Methods

	// RVA: 0x2ED76F0 Offset: 0x2ED76F0 VA: 0x2ED76F0
	public void .ctor() { }

	// RVA: 0x2EDBE58 Offset: 0x2EDBE58 VA: 0x2EDBE58
	internal void <CreateDrawerTab>b__4() { }

	// RVA: 0x2EDBEE0 Offset: 0x2EDBEE0 VA: 0x2EDBEE0
	internal void <CreateDrawerTab>b__5() { }

	// RVA: 0x2EDBF68 Offset: 0x2EDBF68 VA: 0x2EDBF68
	internal bool <CreateDrawerTab>b__3() { }

	// RVA: 0x2EDC094 Offset: 0x2EDC094 VA: 0x2EDC094
	internal void <CreateDrawerTab>b__6() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_1 // TypeDefIndex: 20054
{

	// Fields
	public StandardSubTabItemViewData clanWar; // 0x10
	public StandardSubTabItemViewData clanWarChampionship; // 0x18
	public UIClanController.<>c__DisplayClass51_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x2ED76F8 Offset: 0x2ED76F8 VA: 0x2ED76F8
	public void .ctor() { }

	// RVA: 0x2EDC11C Offset: 0x2EDC11C VA: 0x2EDC11C
	internal bool <CreateDrawerTab>b__0(bool notify) { }

	// RVA: 0x2EDC29C Offset: 0x2EDC29C VA: 0x2EDC29C
	internal bool <CreateDrawerTab>b__1(bool notify) { }

	// RVA: 0x2EDC41C Offset: 0x2EDC41C VA: 0x2EDC41C
	internal bool <CreateDrawerTab>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayInit>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20055
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIClanController <>4__this; // 0x20
	public int targetTab; // 0x28
	public int targetClanWarSubTab; // 0x2C
	public int targetWnd; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2ED6378 Offset: 0x2ED6378 VA: 0x2ED6378
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2EDC584 Offset: 0x2EDC584 VA: 0x2EDC584 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2EDC588 Offset: 0x2EDC588 VA: 0x2EDC588 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2EDCAA0 Offset: 0x2EDCAA0 VA: 0x2EDCAA0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2EDCAA8 Offset: 0x2EDCAA8 VA: 0x2EDCAA8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2EDCAE8 Offset: 0x2EDCAE8 VA: 0x2EDCAE8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
