// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameMissionController : UIBaseController // TypeDefIndex: 20951
{

	// Fields
	private bool m_HideAffixTab; // 0xAA
	private bool m_FirstInGame; // 0xAB
	private bool m_CacheFlag; // 0xAC
	private const int MISSION_WIDTH = 272;
	private const int MISSION_TOTAL_WIDTH = 326;
	private const int GAMEPLAY_AFFIX_TAB_BG_ANCHOR_BOTTOM_OFFSET = -10;
	private bool m_RoutePlanningLegendItemLoaded; // 0xAD
	private UIGameMissionView m_View; // 0xB0
	private UIGameMissionController.MissionDirection m_Direction; // 0xB8
	private Vector3 m_ArrowStartPos; // 0xBC
	private List<string> m_LegendDataList; // 0xC8
	private IGameMissionTopEventUI m_CurTopEventUI; // 0xD0
	private List<UIGameMissionBigMapInfoController> m_MissionCtrlList; // 0xD8
	private List<UIHudBigMapGameplayAffixDetailItemController> m_ItemCtrlList; // 0xE0
	private List<UIHudMapLegendItemController> m_LegendItemList; // 0xE8
	private readonly Dictionary<Transform, UIGameMissionController.MissionSortData> m_MissionSortDataMap; // 0xF0
	private long m_NextMissionSequence; // 0xF8
	private Coroutine m_RefreshMissionTabCoroutine; // 0x100
	public UIHudMapLegendItemController ShopLegendItemCtrl; // 0x108
	public UIHudMapLegendItemController AirLineLegendItemCtrl; // 0x110
	private UIFFWSFlameBigMapInfoController m_FFWSFlameBigMapInfoController; // 0x118
	private UIHudAdminAbuseGamePlayKillEventBigMapInfoController m_KillEventBigMapInfoCtrl; // 0x120
	private UIBaseController m_CurTopEventController; // 0x128

	// Methods

	// RVA: 0x32FF908 Offset: 0x32FF908 VA: 0x32FF908
	public static ResourceID GetResourceID() { }

	// RVA: 0x32FF9B4 Offset: 0x32FF9B4 VA: 0x32FF9B4 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x32FFA14 Offset: 0x32FFA14 VA: 0x32FFA14
	public static bool DontDestroy() { }

	// RVA: 0x32FFA60 Offset: 0x32FFA60 VA: 0x32FFA60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32FFBDC Offset: 0x32FFBDC VA: 0x32FFBDC Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3300AE0 Offset: 0x3300AE0 VA: 0x3300AE0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3300D24 Offset: 0x3300D24 VA: 0x3300D24
	private void OnEnable() { }

	// RVA: 0x3301C1C Offset: 0x3301C1C VA: 0x3301C1C
	private void LateUpdate() { }

	// RVA: 0x3301F90 Offset: 0x3301F90 VA: 0x3301F90
	private void OnDisable() { }

	// RVA: 0x3302018 Offset: 0x3302018 VA: 0x3302018 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x33020A4 Offset: 0x33020A4 VA: 0x33020A4
	private void OnGameMissionStart(UiGameMissionStartContext ctx) { }

	// RVA: 0x3302798 Offset: 0x3302798 VA: 0x3302798
	public void OnGameMissionClose(uint missionID) { }

	// RVA: 0x3302A64 Offset: 0x3302A64 VA: 0x3302A64
	private void OnGameMissionUIChanged(uint missionID, bool show) { }

	// RVA: 0x3302C18 Offset: 0x3302C18 VA: 0x3302C18
	private void OnGameGlobalMissionStart(JADJEHLMHDI ctx) { }

	// RVA: 0x3302C7C Offset: 0x3302C7C VA: 0x3302C7C
	private void OnGlobalMissionEnd() { }

	// RVA: 0x3302CD8 Offset: 0x3302CD8 VA: 0x3302CD8
	private void OnTutorialFinalAffix(uint affixID) { }

	// RVA: 0x3302D40 Offset: 0x3302D40 VA: 0x3302D40
	private int SortMission(Transform trans1, Transform trans2) { }

	// RVA: 0x3302F1C Offset: 0x3302F1C VA: 0x3302F1C
	private bool HasMissionCountdown(Transform trans) { }

	// RVA: 0x3301CD0 Offset: 0x3301CD0 VA: 0x3301CD0
	private bool RefreshMissionCountdownStates() { }

	// RVA: 0x330305C Offset: 0x330305C VA: 0x330305C
	private UIGameMissionController.MissionDisplayPriority GetMissionPriority(Transform trans) { }

	[IDTag(2)]
	// RVA: 0x3302410 Offset: 0x3302410 VA: 0x3302410
	private UIGameMissionController.MissionDisplayPriority GetMissionDisplayPriority(PBOCCFHCAPB mission) { }

	[IDTag(1)]
	// RVA: 0x3303370 Offset: 0x3303370 VA: 0x3303370
	private UIGameMissionController.MissionDisplayPriority GetMissionDisplayPriority(UIGameMissionBigMapInfoController controller) { }

	[IDTag(0)]
	// RVA: 0x33034D4 Offset: 0x33034D4 VA: 0x33034D4
	private UIGameMissionController.MissionDisplayPriority GetMissionDisplayPriority(UIHudAdminAbuseGamePlayKillEventBigMapInfoController controller) { }

	// RVA: 0x3303194 Offset: 0x3303194 VA: 0x3303194
	private long GetMissionSequence(Transform trans) { }

	// RVA: 0x33024C4 Offset: 0x33024C4 VA: 0x33024C4
	private void RegisterMissionContent(Transform trans, UIGameMissionController.MissionDisplayPriority priority) { }

	// RVA: 0x3302968 Offset: 0x3302968 VA: 0x3302968
	private void UnregisterMissionContent(Transform trans) { }

	// RVA: 0x3300C8C Offset: 0x3300C8C VA: 0x3300C8C
	private void ResetMissionSortData() { }

	// RVA: 0x32FFE8C Offset: 0x32FFE8C VA: 0x32FFE8C
	private void RebuildMissionSortData() { }

	// RVA: 0x33035CC Offset: 0x33035CC VA: 0x33035CC
	private static UIGameMissionController.Tab GetTargetTabWithCarouselState(UIHudGameplayModifierCarouselItemViewData.Source state) { }

	// RVA: -1 Offset: -1
	private T OpenTopEventUI<T>(object data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D8950 Offset: 0x79D8950 VA: 0x79D8950
	|-UIGameMissionController.OpenTopEventUI<object>
	*/

	// RVA: 0x3303740 Offset: 0x3303740 VA: 0x3303740
	private bool IsMapLegendOpen() { }

	// RVA: 0x33037EC Offset: 0x33037EC VA: 0x33037EC
	private bool HasMission() { }

	// RVA: 0x3303B08 Offset: 0x3303B08 VA: 0x3303B08
	public void RefreshAdminAbuseKillEventBigMapInfo(COGOBFBPKKN eventData) { }

	// RVA: 0x3303EFC Offset: 0x3303EFC VA: 0x3303EFC
	private bool HasVisibleLegendInformation() { }

	// RVA: 0x33016E8 Offset: 0x33016E8 VA: 0x33016E8
	private bool HasVisibleInformation() { }

	// RVA: 0x33010A0 Offset: 0x33010A0 VA: 0x33010A0
	private bool NeedShowFFWSFlagInfo() { }

	// RVA: 0x330406C Offset: 0x330406C VA: 0x330406C
	private UIGameMissionController.Tab GetDefaultTabWithStatus() { }

	// RVA: 0x330018C Offset: 0x330018C VA: 0x330018C
	private void SetupContentRootDefaultState() { }

	// RVA: 0x3300310 Offset: 0x3300310 VA: 0x3300310
	private void SetupMissionTabDefaultState() { }

	// RVA: 0x33044D4 Offset: 0x33044D4 VA: 0x33044D4
	private void CheckIsOpenUpgradeGemSrcUI() { }

	// RVA: 0x3304640 Offset: 0x3304640 VA: 0x3304640
	private void UpdateGameplayAffixTabIconState(bool defaultStyle) { }

	// RVA: 0x3304758 Offset: 0x3304758 VA: 0x3304758
	private void UpdateMissionTabIconState(bool defaultStyle) { }

	// RVA: 0x3304870 Offset: 0x3304870 VA: 0x3304870
	private void SetupCustomizedMissionTabIcon() { }

	// RVA: 0x33049C4 Offset: 0x33049C4 VA: 0x33049C4
	private ResourceID GetCustomizedMissionTabIcon() { }

	// RVA: 0x3304C68 Offset: 0x3304C68 VA: 0x3304C68
	private void ResetGameplayAffixContentAllRootY() { }

	// RVA: 0x33004D0 Offset: 0x33004D0 VA: 0x33004D0
	private void SetupGameplayAffixTabDefaultState() { }

	// RVA: 0x3305554 Offset: 0x3305554 VA: 0x3305554
	private void CheckTutorialOnMissionTabShown() { }

	// RVA: 0x33055A8 Offset: 0x33055A8 VA: 0x33055A8
	public void RefreshMissionCtrlList() { }

	// RVA: 0x3305744 Offset: 0x3305744 VA: 0x3305744
	private void RefreshMissionTabContent() { }

	[IteratorStateMachine]
	// RVA: 0x3305888 Offset: 0x3305888 VA: 0x3305888
	private IEnumerator CoRefreshMissionTabContent() { }

	// RVA: 0x33026F0 Offset: 0x33026F0 VA: 0x33026F0
	private void DelayRefreshMissionTabContent() { }

	// RVA: 0x3305934 Offset: 0x3305934 VA: 0x3305934
	private void TryInsertRoutePlanningLegendItemOnce(bool hasPreviousItems) { }

	// RVA: 0x3305B9C Offset: 0x3305B9C VA: 0x3305B9C
	public void SetLegendTabData(List<string> dataList) { }

	// RVA: 0x330605C Offset: 0x330605C VA: 0x330605C
	private void RefreshLegendTabContent() { }

	// RVA: 0x3304244 Offset: 0x3304244 VA: 0x3304244
	private void TryLoadMissionAffixesFromContext() { }

	// RVA: 0x33064A8 Offset: 0x33064A8 VA: 0x33064A8
	private void LoadAllMissionAffixesFromContext() { }

	// RVA: 0x3304D04 Offset: 0x3304D04 VA: 0x3304D04
	private void LoadAllGameplayAffixItems(uint[] pickedAffixes) { }

	[IteratorStateMachine]
	// RVA: 0x3306B58 Offset: 0x3306B58 VA: 0x3306B58
	private IEnumerator RefreshGameplayAffixTabContent() { }

	// RVA: 0x3306C04 Offset: 0x3306C04 VA: 0x3306C04
	private void DelayRefreshGameplayAffixTabContent() { }

	// RVA: 0x3301468 Offset: 0x3301468 VA: 0x3301468
	private void TryOpenTopEventOnGameplayAffixTab() { }

	// RVA: 0x3306C6C Offset: 0x3306C6C VA: 0x3306C6C
	private void SetTabSelectState(UIGameMissionController.Tab targetTab) { }

	// RVA: 0x3301978 Offset: 0x3301978 VA: 0x3301978
	private void SelectAndPopulateTab(UIGameMissionController.Tab targetTab = 0) { }

	// RVA: 0x3306F74 Offset: 0x3306F74 VA: 0x3306F74
	private void RefreshFFWSFlagContent() { }

	// RVA: 0x33017CC Offset: 0x33017CC VA: 0x33017CC
	private void ToggleDetailContent(bool expand) { }

	// RVA: 0x33071AC Offset: 0x33071AC VA: 0x33071AC
	private void OnDetailContentBtnClick(bool value) { }

	// RVA: 0x330722C Offset: 0x330722C VA: 0x330722C
	public void CloseSidebar() { }

	// RVA: 0x3307364 Offset: 0x3307364 VA: 0x3307364
	private void OnTabBtnClick(UIGameMissionController.Tab tabType) { }

	// RVA: 0x33006C0 Offset: 0x33006C0 VA: 0x33006C0
	private void AddEventDelegates() { }

	// RVA: 0x3307560 Offset: 0x3307560 VA: 0x3307560
	public void RepopulateContentWhenOpenMap() { }

	// RVA: 0x33076C0 Offset: 0x33076C0 VA: 0x33076C0
	public void SelectLegendTabWhenOpenMap() { }

	// RVA: 0x330779C Offset: 0x330779C VA: 0x330779C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3307904 Offset: 0x3307904 VA: 0x3307904
	private void <AddEventDelegates>b__94_0() { }

	[CompilerGenerated]
	// RVA: 0x3307964 Offset: 0x3307964 VA: 0x3307964
	private void <AddEventDelegates>b__94_1() { }

	[CompilerGenerated]
	// RVA: 0x33079D0 Offset: 0x33079D0 VA: 0x33079D0
	private void <AddEventDelegates>b__94_2() { }

	[CompilerGenerated]
	// RVA: 0x33079D8 Offset: 0x33079D8 VA: 0x33079D8
	private void <AddEventDelegates>b__94_3() { }

	[CompilerGenerated]
	// RVA: 0x33079E0 Offset: 0x33079E0 VA: 0x33079E0
	private void <AddEventDelegates>b__94_4() { }

	[CompilerGenerated]
	// RVA: 0x33079E8 Offset: 0x33079E8 VA: 0x33079E8
	private void <AddEventDelegates>b__94_5() { }

	// RVA: 0x33079F0 Offset: 0x33079F0 VA: 0x33079F0
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x33079F8 Offset: 0x33079F8 VA: 0x33079F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3307A00 Offset: 0x3307A00 VA: 0x3307A00
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3307A08 Offset: 0x3307A08 VA: 0x3307A08
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3307A10 Offset: 0x3307A10 VA: 0x3307A10
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum Tab // TypeDefIndex: 20943
{

	// Fields
	public int value__; // 0x0
	public const UIGameMissionController.Tab NotSpecific = 0;
	public const UIGameMissionController.Tab Mission = 1;
	public const UIGameMissionController.Tab GameplayAffix = 2;
	public const UIGameMissionController.Tab Legend = 3;
	public const UIGameMissionController.Tab FFWSFlagActivity = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MissionDirection // TypeDefIndex: 20944
{

	// Fields
	public int value__; // 0x0
	public const UIGameMissionController.MissionDirection Left = 0;
	public const UIGameMissionController.MissionDirection Right = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MissionDisplayPriority // TypeDefIndex: 20945
{

	// Fields
	public int value__; // 0x0
	public const UIGameMissionController.MissionDisplayPriority Bounty = 0;
	public const UIGameMissionController.MissionDisplayPriority RandomAffix = 1;
	public const UIGameMissionController.MissionDisplayPriority TopEvent = 2;
	public const UIGameMissionController.MissionDisplayPriority Other = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class MissionSortData // TypeDefIndex: 20946
{

	// Fields
	public UIGameMissionController.MissionDisplayPriority Priority; // 0x10
	public long Sequence; // 0x18
	public IGameMissionCountdownUI CountdownUI; // 0x20
	public bool HasCountdown; // 0x28

	// Methods

	// RVA: 0x3307A18 Offset: 0x3307A18 VA: 0x3307A18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 20947
{

	// Fields
	public uint missionID; // 0x10

	// Methods

	// RVA: 0x3307A20 Offset: 0x3307A20 VA: 0x3307A20
	public void .ctor() { }

	// RVA: 0x3307A28 Offset: 0x3307A28 VA: 0x3307A28
	internal bool <OnGameMissionClose>b__0(UIGameMissionBigMapInfoController x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 20948
{

	// Fields
	public uint missionID; // 0x10

	// Methods

	// RVA: 0x3307AE4 Offset: 0x3307AE4 VA: 0x3307AE4
	public void .ctor() { }

	// RVA: 0x3307AEC Offset: 0x3307AEC VA: 0x3307AEC
	internal bool <OnGameMissionUIChanged>b__0(UIGameMissionBigMapInfoController x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoRefreshMissionTabContent>d__76 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20949
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameMissionController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3307BB0 Offset: 0x3307BB0 VA: 0x3307BB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3307BDC Offset: 0x3307BDC VA: 0x3307BDC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3307BE0 Offset: 0x3307BE0 VA: 0x3307BE0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3307C74 Offset: 0x3307C74 VA: 0x3307C74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3307C7C Offset: 0x3307C7C VA: 0x3307C7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3307CBC Offset: 0x3307CBC VA: 0x3307CBC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshGameplayAffixTabContent>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20950
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameMissionController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3307CC4 Offset: 0x3307CC4 VA: 0x3307CC4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3307CF0 Offset: 0x3307CF0 VA: 0x3307CF0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3307CF4 Offset: 0x3307CF4 VA: 0x3307CF4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3307DD4 Offset: 0x3307DD4 VA: 0x3307DD4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3307DDC Offset: 0x3307DDC VA: 0x3307DDC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3307E1C Offset: 0x3307E1C VA: 0x3307E1C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
