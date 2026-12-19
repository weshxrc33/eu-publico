// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomListController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 23317
{

	// Fields
	private CountDownConfig config; // 0x128
	private CountDownConfig configQuickJoin; // 0x130
	private UIModelMall m_ModelMall; // 0x138
	private UIModelCustomRoom m_ModelCustomRoom; // 0x140
	private UIModelQRCode m_ModelQRCode; // 0x148
	private UIModelUser m_ModelUser; // 0x150
	private UIRoomListView m_View; // 0x158
	private ERoom.TabType m_RoomTabType; // 0x160
	private bool m_HasLeagueRequested; // 0x164
	private bool m_HasWorkshopRequested; // 0x165
	private bool m_OpenQuickJoin; // 0x166
	private Coroutine m_GameModeGuideCoroutine; // 0x168
	private uint m_MaxRefreshTime; // 0x170
	private uint m_CurrentRefreshTime; // 0x174
	private UIRoomModeSelectPopupWindowController m_RoomModeSelectPopupWindowController; // 0x178
	private UIRoomCardListController m_RoomCardCtrl; // 0x180
	private bool m_IsRefreshCountDown; // 0x188
	private bool m_IsQuickJoinCountDown; // 0x189
	private bool m_PlayedItemTweenAnim; // 0x18A
	private UIPopMenuSmallControler m_GroupPopMenuCtrl; // 0x190
	private UIPopMenuSmallControler m_ModePopMenuCtrl; // 0x198
	protected List<PopMenuData> m_PopMenuDataList; // 0x1A0
	private RoomBasicInfo m_CurrentQuickJoinRoomInfo; // 0x1A8
	private List<FRoomModeSelectData> m_RoomModeSelectDatas; // 0x1B0
	private UIStandardDrawerTabController m_DrawerTabCtrl; // 0x1B8
	private List<UIRoomListController.RoomTabInfo> m_RoomTabInfoList; // 0x1C0
	private List<StandardTabItemViewData> m_StandatdTabDataList; // 0x1C8
	private UIRoomListSettingPreviewController m_RoomListSettingPreviewCtrl; // 0x1D0
	private UIRoomListSettingPreviewMinController m_RoomListSettingPreviewMinCtrl; // 0x1D8
	private UIModelOptionalDownload m_ModelDownload; // 0x1E0

	// Properties
	private uint COOLDOWN_SECONDS { get; }
	private List<FRoomModeSelectData> RoomModeSelectDatas { get; }

	// Methods

	// RVA: 0x3F0BA1C Offset: 0x3F0BA1C VA: 0x3F0BA1C
	private uint get_COOLDOWN_SECONDS() { }

	// RVA: 0x3F0BAD0 Offset: 0x3F0BAD0 VA: 0x3F0BAD0
	private List<FRoomModeSelectData> get_RoomModeSelectDatas() { }

	// RVA: 0x3F0BBA4 Offset: 0x3F0BBA4 VA: 0x3F0BBA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F0BC50 Offset: 0x3F0BC50 VA: 0x3F0BC50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F0CD74 Offset: 0x3F0CD74 VA: 0x3F0CD74 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3F0DA20 Offset: 0x3F0DA20 VA: 0x3F0DA20 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F0DBB0 Offset: 0x3F0DBB0 VA: 0x3F0DBB0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3F0E29C Offset: 0x3F0E29C VA: 0x3F0E29C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3F0E498 Offset: 0x3F0E498 VA: 0x3F0E498 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3F0E0BC Offset: 0x3F0E0BC VA: 0x3F0E0BC
	public void RefreshPasteRoomIDBtn() { }

	// RVA: 0x3F0E644 Offset: 0x3F0E644 VA: 0x3F0E644
	private void OnPasteEnableBtnClick() { }

	// RVA: 0x3F0EB34 Offset: 0x3F0EB34 VA: 0x3F0EB34
	private void OnQRScanBtnClick() { }

	// RVA: 0x3F0C9DC Offset: 0x3F0C9DC VA: 0x3F0C9DC
	private void InitUGCRoomListStyle() { }

	// RVA: 0x3F0EC58 Offset: 0x3F0EC58 VA: 0x3F0EC58
	private ERoom.TabType ChangeRoomType2TabType(ERoom.Type roomType) { }

	// RVA: 0x3F0CDE8 Offset: 0x3F0CDE8 VA: 0x3F0CDE8
	private void InitTabInfo() { }

	// RVA: 0x3F0D428 Offset: 0x3F0D428 VA: 0x3F0D428
	private void CreateTabs() { }

	[IteratorStateMachine]
	// RVA: 0x3F0C92C Offset: 0x3F0C92C VA: 0x3F0C92C
	private IEnumerator GameModeGuideCoroutine() { }

	// RVA: 0x3F0E348 Offset: 0x3F0E348 VA: 0x3F0E348
	private void HideGameModeGuide() { }

	// RVA: 0x3F0ED8C Offset: 0x3F0ED8C VA: 0x3F0ED8C
	private void OnInputChanged() { }

	// RVA: 0x3F0EE38 Offset: 0x3F0EE38 VA: 0x3F0EE38
	private void OnInputSubmit() { }

	// RVA: 0x3F0EE98 Offset: 0x3F0EE98 VA: 0x3F0EE98
	private void OnBtnInputClear() { }

	// RVA: 0x3F0EF34 Offset: 0x3F0EF34 VA: 0x3F0EF34
	private uint GetFirstValidMapConfigByMode(uint modeId) { }

	// RVA: 0x3F0F084 Offset: 0x3F0F084 VA: 0x3F0F084
	private void GenerateGameModeMenuData() { }

	// RVA: 0x3F0FBC8 Offset: 0x3F0FBC8 VA: 0x3F0FBC8
	private void GenerateGroupMenuData() { }

	// RVA: 0x3F10C18 Offset: 0x3F10C18 VA: 0x3F10C18
	private void OnModeSelected(object obj) { }

	// RVA: 0x3F10FE0 Offset: 0x3F10FE0 VA: 0x3F10FE0
	private void OnGroupSelected(object obj) { }

	// RVA: 0x3F110BC Offset: 0x3F110BC VA: 0x3F110BC
	private void QuickJoinRoom() { }

	// RVA: 0x3F11FBC Offset: 0x3F11FBC VA: 0x3F11FBC
	private void OnQuickJoinCountDownStarted() { }

	// RVA: 0x3F12110 Offset: 0x3F12110 VA: 0x3F12110
	private void OnQuickJoinCountDownEnded() { }

	// RVA: 0x3F12260 Offset: 0x3F12260 VA: 0x3F12260
	private void OnQuickJoinCountDownUpdate() { }

	// RVA: 0x3F11DBC Offset: 0x3F11DBC VA: 0x3F11DBC
	private List<int> GetCurrentModes() { }

	// RVA: 0x3F1234C Offset: 0x3F1234C VA: 0x3F1234C
	private void OnBtnQuickJoin() { }

	// RVA: 0x3F126C8 Offset: 0x3F126C8 VA: 0x3F126C8
	public void SearchRoomById(ERoom.Type roomType, string roomId) { }

	// RVA: 0x3F12854 Offset: 0x3F12854 VA: 0x3F12854
	private void OnShowRoomListSettingPreview(UiShowRoomListSettingPreviewContext ctx) { }

	// RVA: 0x3F12C8C Offset: 0x3F12C8C VA: 0x3F12C8C
	private bool IsSocialPreviewMode(uint gameMode) { }

	// RVA: 0x3F13244 Offset: 0x3F13244 VA: 0x3F13244
	private int GetTabIndexByTabType(ERoom.TabType tabType) { }

	// RVA: 0x3F127D0 Offset: 0x3F127D0 VA: 0x3F127D0
	private void SelectTabByRoomTabType(ERoom.TabType tabType) { }

	// RVA: 0x3F13364 Offset: 0x3F13364 VA: 0x3F13364
	private void SelectCasual() { }

	// RVA: 0x3F137F4 Offset: 0x3F137F4 VA: 0x3F137F4
	private void SelectLeagueNormal() { }

	// RVA: 0x3F13890 Offset: 0x3F13890 VA: 0x3F13890
	private void SelectMyRoom() { }

	// RVA: 0x3F138F4 Offset: 0x3F138F4 VA: 0x3F138F4
	private void OnBtnUGCRoomList() { }

	// RVA: 0x3F0E948 Offset: 0x3F0E948 VA: 0x3F0E948
	private void OnBtnRoomSearch() { }

	// RVA: 0x3F133C8 Offset: 0x3F133C8 VA: 0x3F133C8
	private void OnRoomToggleSelect(ERoom.TabType roomType) { }

	// RVA: 0x3F14100 Offset: 0x3F14100 VA: 0x3F14100
	private void UpdatePopMenu() { }

	// RVA: 0x3F10CF4 Offset: 0x3F10CF4 VA: 0x3F10CF4
	private void RefreshRoomListByFilters() { }

	// RVA: 0x3F14608 Offset: 0x3F14608 VA: 0x3F14608
	private void ShowFreeRoomCardGuide() { }

	// RVA: 0x3F149AC Offset: 0x3F149AC VA: 0x3F149AC
	private void ShowFreeRoomCardRefreshTips() { }

	// RVA: 0x3F14A10 Offset: 0x3F14A10 VA: 0x3F14A10
	private void OnBtnRoomRefresh() { }

	// RVA: 0x3F14CE4 Offset: 0x3F14CE4 VA: 0x3F14CE4
	private void OnBtnRoomCreate() { }

	// RVA: 0x3F15354 Offset: 0x3F15354 VA: 0x3F15354
	private void OnBtnBatchRoomCreate() { }

	// RVA: 0x3F156D0 Offset: 0x3F156D0 VA: 0x3F156D0
	private void RecordJoinFailRoom() { }

	// RVA: 0x3F157CC Offset: 0x3F157CC VA: 0x3F157CC
	private void UpdateBatchRoom() { }

	// RVA: 0x3F0DE74 Offset: 0x3F0DE74 VA: 0x3F0DE74
	private void UpdateRoomCard() { }

	// RVA: 0x3F14014 Offset: 0x3F14014 VA: 0x3F14014
	private void UpdateCreateRoomBtn() { }

	// RVA: 0x3F13CA4 Offset: 0x3F13CA4 VA: 0x3F13CA4
	private void RefreshRoomList(List<RoomBasicInfo> roomList) { }

	// RVA: 0x3F15BC0 Offset: 0x3F15BC0 VA: 0x3F15BC0
	private void OnCountDownStarted() { }

	// RVA: 0x3F15CBC Offset: 0x3F15CBC VA: 0x3F15CBC
	private void OnCountDownUpdate() { }

	// RVA: 0x3F0DF78 Offset: 0x3F0DF78 VA: 0x3F0DF78
	private void OnCountDownFinished() { }

	// RVA: 0x3F0E184 Offset: 0x3F0E184 VA: 0x3F0E184
	private void RefreshMyRoomTab() { }

	// RVA: 0x3F0CBC0 Offset: 0x3F0CBC0 VA: 0x3F0CBC0
	private void SetLockState() { }

	// RVA: 0x3F15DA8 Offset: 0x3F15DA8 VA: 0x3F15DA8 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F15F80 Offset: 0x3F15F80 VA: 0x3F15F80 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F1606C Offset: 0x3F1606C VA: 0x3F1606C Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3F162B0 Offset: 0x3F162B0 VA: 0x3F162B0 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3F16320 Offset: 0x3F16320 VA: 0x3F16320
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F164EC Offset: 0x3F164EC VA: 0x3F164EC
	private bool <InitTabInfo>b__47_2() { }

	[CompilerGenerated]
	// RVA: 0x3F16508 Offset: 0x3F16508 VA: 0x3F16508
	private bool <RefreshRoomList>b__87_0(RoomBasicInfo room) { }

	// RVA: 0x3F16620 Offset: 0x3F16620 VA: 0x3F16620
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F16628 Offset: 0x3F16628 VA: 0x3F16628
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3F16630 Offset: 0x3F16630 VA: 0x3F16630
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3F16638 Offset: 0x3F16638 VA: 0x3F16638
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3F16640 Offset: 0x3F16640 VA: 0x3F16640
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3F16648 Offset: 0x3F16648 VA: 0x3F16648
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RoomTabInfo // TypeDefIndex: 23312
{

	// Fields
	public string Key; // 0x10
	public Action CB; // 0x18
	public Func<bool> ShowCondition; // 0x20
	public ERoom.TabType TabType; // 0x28

	// Methods

	// RVA: 0x3F0ECD8 Offset: 0x3F0ECD8 VA: 0x3F0ECD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23313
{

	// Fields
	public static readonly UIRoomListController.<>c <>9; // 0x0
	public static Func<bool> <>9__47_0; // 0x8
	public static Func<bool> <>9__47_1; // 0x10

	// Methods

	// RVA: 0x3F16650 Offset: 0x3F16650 VA: 0x3F16650
	private static void .cctor() { }

	// RVA: 0x3F166B4 Offset: 0x3F166B4 VA: 0x3F166B4
	public void .ctor() { }

	// RVA: 0x3F166BC Offset: 0x3F166BC VA: 0x3F166BC
	internal bool <InitTabInfo>b__47_0() { }

	// RVA: 0x3F166C4 Offset: 0x3F166C4 VA: 0x3F166C4
	internal bool <InitTabInfo>b__47_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 23314
{

	// Fields
	public ERoom.TabType tabType; // 0x10

	// Methods

	// RVA: 0x3F1335C Offset: 0x3F1335C VA: 0x3F1335C
	public void .ctor() { }

	// RVA: 0x3F166CC Offset: 0x3F166CC VA: 0x3F166CC
	internal bool <GetTabIndexByTabType>b__0(StandardTabItemViewData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 23315
{

	// Fields
	public string guideKey; // 0x10

	// Methods

	// RVA: 0x3F14A08 Offset: 0x3F14A08 VA: 0x3F14A08
	public void .ctor() { }

	// RVA: 0x3F1675C Offset: 0x3F1675C VA: 0x3F1675C
	internal void <ShowFreeRoomCardGuide>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GameModeGuideCoroutine>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23316
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRoomListController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F0ED60 Offset: 0x3F0ED60 VA: 0x3F0ED60
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F16848 Offset: 0x3F16848 VA: 0x3F16848 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F1684C Offset: 0x3F1684C VA: 0x3F1684C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F16950 Offset: 0x3F16950 VA: 0x3F16950 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F16958 Offset: 0x3F16958 VA: 0x3F16958 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F16998 Offset: 0x3F16998 VA: 0x3F16998 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
