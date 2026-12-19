// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCRoomListController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 18937
{

	// Fields
	private CountDownConfig config; // 0x128
	private CountDownConfig configQuickJoin; // 0x130
	private UIModelMall m_ModelMall; // 0x138
	private UIModelCustomRoom m_ModelCustomRoom; // 0x140
	private UIUGCRoomListView m_View; // 0x148
	private ERoom.TabType m_RoomTabType; // 0x150
	private UIModelSceneEdit m_ModelSceneEdit; // 0x158
	private UIModelUGCModeEdit m_ModelUGCModeEdit; // 0x160
	private bool m_IsRefreshCountDown; // 0x168
	private bool m_PlayedItemTweenAnim; // 0x169
	private bool m_IsQuickJoinCountDown; // 0x16A
	private uint m_MaxRefreshTime; // 0x16C
	private uint m_CurrentRefreshTime; // 0x170
	private UIPopMenuSmallControler m_GroupPopMenuCtrl; // 0x178
	private UIPopMenuSmallControler m_ModePopMenuCtrl; // 0x180
	protected List<PopMenuData> m_PopMenuDataList; // 0x188
	private RoomBasicInfo m_CurrentQuickJoinRoomInfo; // 0x190
	protected UIUGCHotIndicatorController m_HotCtrl; // 0x198
	protected UIUGCLikeIndicatorController m_LikeCtrl; // 0x1A0
	private UIWorkShopMapInfoDetailController m_WorkshopMapInfoCtrl; // 0x1A8
	private List<UIWorkshopModeTagController> m_Tags; // 0x1B0
	private SceneEditSlotInfo m_Info; // 0x1B8
	private string m_WorkshopCode; // 0x1C0
	private EUGCScene m_Scene; // 0x1C8
	private EOpenWorkshopDetailFrom m_From; // 0x1CC
	private ESceneEditUGCCenterTabIndex m_SourceTabIndex; // 0x1D0
	private EUGCWndFrom m_WndFrom; // 0x1D4
	private bool m_OpenQuickJoin; // 0x1D8
	private UICommonGuideController m_CommonGuideCtrl; // 0x1E0
	private int m_Index; // 0x1E8
	private SceneEditSlotInfo m_RoomDetailInfo; // 0x1F0
	private RoomBasicInfo m_RoomInfo; // 0x1F8
	private string m_SharedCode; // 0x200
	private uint m_HideVFXDelayCall; // 0x208
	private ECustomRoomJoinScene m_CustomRoomJoinScene; // 0x20C
	private EUGCScene m_CustomRoomMapScene; // 0x210
	private bool needRefreshRoomInfo; // 0x214

	// Properties
	private uint COOLDOWN_SECONDS { get; }

	// Methods

	// RVA: 0x295B398 Offset: 0x295B398 VA: 0x295B398
	private uint get_COOLDOWN_SECONDS() { }

	// RVA: 0x295B44C Offset: 0x295B44C VA: 0x295B44C
	public static ResourceID GetResourceID() { }

	// RVA: 0x295B4F8 Offset: 0x295B4F8 VA: 0x295B4F8
	public int GetModeFilter() { }

	// RVA: 0x295B560 Offset: 0x295B560 VA: 0x295B560
	public int GetGroupFilter() { }

	// RVA: 0x295B5C8 Offset: 0x295B5C8 VA: 0x295B5C8
	public string GetSearchFilter() { }

	// RVA: 0x295B630 Offset: 0x295B630 VA: 0x295B630
	public string GetWorkShopCode() { }

	// RVA: 0x295B690 Offset: 0x295B690 VA: 0x295B690 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x295C724 Offset: 0x295C724 VA: 0x295C724 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x295C860 Offset: 0x295C860 VA: 0x295C860 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x295C8C4 Offset: 0x295C8C4 VA: 0x295C8C4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x295C958 Offset: 0x295C958 VA: 0x295C958 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x295CED0 Offset: 0x295CED0 VA: 0x295CED0
	public void OnRoomCtrlShow(bool resetRefreshCountDown = true) { }

	// RVA: 0x295DAAC Offset: 0x295DAAC VA: 0x295DAAC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x295D9E4 Offset: 0x295D9E4 VA: 0x295D9E4
	public void RefreshPasteRoomIDBtn() { }

	// RVA: 0x295DF48 Offset: 0x295DF48 VA: 0x295DF48
	private void OnPasteEnableBtnClick() { }

	// RVA: 0x295E694 Offset: 0x295E694 VA: 0x295E694
	private void OnBtnDetailsClick() { }

	// RVA: 0x295E908 Offset: 0x295E908 VA: 0x295E908
	private void OnInputChanged() { }

	// RVA: 0x295E9BC Offset: 0x295E9BC VA: 0x295E9BC
	private void OnInputSubmit() { }

	// RVA: 0x295EA1C Offset: 0x295EA1C VA: 0x295EA1C
	private void OnBtnInputClear() { }

	// RVA: 0x295C3D4 Offset: 0x295C3D4 VA: 0x295C3D4
	private void UpdatePopMenu() { }

	// RVA: 0x295EAB8 Offset: 0x295EAB8 VA: 0x295EAB8
	private void GenerateGameModeMenuData() { }

	// RVA: 0x295F318 Offset: 0x295F318 VA: 0x295F318
	private void GenerateGroupMenuData() { }

	// RVA: 0x295FAB8 Offset: 0x295FAB8 VA: 0x295FAB8
	private void OnModeSelected(object obj) { }

	// RVA: 0x29601DC Offset: 0x29601DC VA: 0x29601DC
	private void OnGroupSelected(object obj) { }

	// RVA: 0x295FEF0 Offset: 0x295FEF0 VA: 0x295FEF0
	private void RefreshRoomListByModeAndGroup() { }

	// RVA: 0x2960A9C Offset: 0x2960A9C VA: 0x2960A9C
	private void OnQuickJoinCountDownStarted() { }

	// RVA: 0x2960B78 Offset: 0x2960B78 VA: 0x2960B78
	private void OnQuickJoinCountDownEnded() { }

	// RVA: 0x2960C50 Offset: 0x2960C50 VA: 0x2960C50
	private bool HaveSameTag(int targetTag, uint[] workshopTags) { }

	// RVA: 0x2960D0C Offset: 0x2960D0C VA: 0x2960D0C
	private void QuickJoinRoom() { }

	// RVA: 0x2961D14 Offset: 0x2961D14 VA: 0x2961D14
	private void OnBtnQuickJoin() { }

	// RVA: 0x296202C Offset: 0x296202C VA: 0x296202C
	private void OnBtnBack() { }

	// RVA: 0x296234C Offset: 0x296234C VA: 0x296234C
	public void ResetQuickJoinData() { }

	// RVA: 0x2962410 Offset: 0x2962410 VA: 0x2962410
	private void RecordJoinFailRoom() { }

	// RVA: 0x295E24C Offset: 0x295E24C VA: 0x295E24C
	private void OnBtnRoomSearch() { }

	// RVA: 0x295DD50 Offset: 0x295DD50 VA: 0x295DD50
	public void SetQuickJoinData(string ShareCode, EUGCScene scene, EOpenWorkshopDetailFrom from, ESceneEditUGCCenterTabIndex sourceTabIndex, EUGCWndFrom wndFrom) { }

	// RVA: 0x29624F0 Offset: 0x29624F0 VA: 0x29624F0
	private void OnBtnRoomRefresh() { }

	// RVA: 0x2962A6C Offset: 0x2962A6C VA: 0x2962A6C
	private void OnBtnRoomCreate() { }

	// RVA: 0x2960614 Offset: 0x2960614 VA: 0x2960614
	private void RefreshRoomList(List<RoomBasicInfo> roomList) { }

	// RVA: 0x2963228 Offset: 0x2963228 VA: 0x2963228
	private void OnCountDownStarted() { }

	// RVA: 0x295D918 Offset: 0x295D918 VA: 0x295D918
	private void OnCountDownFinished() { }

	// RVA: 0x2961A08 Offset: 0x2961A08 VA: 0x2961A08
	private void CheckBackGuide() { }

	// RVA: 0x29632AC Offset: 0x29632AC VA: 0x29632AC Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2963910 Offset: 0x2963910 VA: 0x2963910 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x29635C0 Offset: 0x29635C0 VA: 0x29635C0
	private void RefreshRoomTemplateID(List<RoomBasicInfo> roomList) { }

	// RVA: 0x29639FC Offset: 0x29639FC VA: 0x29639FC Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2963B08 Offset: 0x2963B08 VA: 0x2963B08 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2963B78 Offset: 0x2963B78 VA: 0x2963B78
	public void SelectRoomByIndex(int index) { }

	// RVA: 0x295D178 Offset: 0x295D178 VA: 0x295D178
	private void RefreshRoomDetailInfo() { }

	// RVA: 0x29636D4 Offset: 0x29636D4 VA: 0x29636D4
	private void RefreshRoomCDNMap(string workshopcode, SceneEditSlotInfo roomDetailInfo) { }

	[IteratorStateMachine]
	// RVA: 0x2964074 Offset: 0x2964074 VA: 0x2964074
	private IEnumerator InfoTableReposition() { }

	[IteratorStateMachine]
	// RVA: 0x2963F84 Offset: 0x2963F84 VA: 0x2963F84
	private IEnumerator RefreshTags(uint[] tagsInfo, uint[] limitTagsInfo) { }

	// RVA: 0x2964128 Offset: 0x2964128 VA: 0x2964128
	private void OnFullScreenClick() { }

	// RVA: 0x29643CC Offset: 0x29643CC VA: 0x29643CC
	private void OnJoinRoom() { }

	// RVA: 0x296445C Offset: 0x296445C VA: 0x296445C
	private void OnJoinSpectate() { }

	// RVA: 0x2961488 Offset: 0x2961488 VA: 0x2961488
	public void JoinRoom(ECustomRoomJoinType joinType = 1) { }

	// RVA: 0x2964BFC Offset: 0x2964BFC VA: 0x2964BFC
	private void JoinProcess(bool solo = true, ECustomRoomJoinType joinType = 1) { }

	// RVA: 0x29644D0 Offset: 0x29644D0 VA: 0x29644D0
	public void JoinSpectate() { }

	// RVA: 0x2965118 Offset: 0x2965118 VA: 0x2965118
	private void SpectateProcess(bool solo = true) { }

	// RVA: 0x29654DC Offset: 0x29654DC VA: 0x29654DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2965610 Offset: 0x2965610 VA: 0x2965610
	private void <JoinSpectate>b__94_0() { }

	[CompilerGenerated]
	// RVA: 0x2965618 Offset: 0x2965618 VA: 0x2965618
	private void <JoinSpectate>b__94_1() { }

	// RVA: 0x2965620 Offset: 0x2965620 VA: 0x2965620
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2965628 Offset: 0x2965628 VA: 0x2965628
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2965630 Offset: 0x2965630 VA: 0x2965630
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2965638 Offset: 0x2965638 VA: 0x2965638
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2965640 Offset: 0x2965640 VA: 0x2965640
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x2965648 Offset: 0x2965648 VA: 0x2965648
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18932
{

	// Fields
	public static readonly UIUGCRoomListController.<>c <>9; // 0x0
	public static Predicate<RoomBasicInfo> <>9__75_0; // 0x8

	// Methods

	// RVA: 0x2965650 Offset: 0x2965650 VA: 0x2965650
	private static void .cctor() { }

	// RVA: 0x29656B4 Offset: 0x29656B4 VA: 0x29656B4
	public void .ctor() { }

	// RVA: 0x29656BC Offset: 0x29656BC VA: 0x29656BC
	internal bool <RefreshRoomList>b__75_0(RoomBasicInfo roomInfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 18933
{

	// Fields
	public UIUGCRoomListController <>4__this; // 0x10
	public bool solo; // 0x18
	public ECustomRoomJoinType joinType; // 0x1C

	// Methods

	// RVA: 0x2965708 Offset: 0x2965708 VA: 0x2965708
	public void .ctor() { }

	// RVA: 0x2965710 Offset: 0x2965710 VA: 0x2965710
	internal void <JoinProcess>b__0(string code, string group, string groupAbbr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass95_0 // TypeDefIndex: 18934
{

	// Fields
	public UIUGCRoomListController <>4__this; // 0x10
	public bool solo; // 0x18

	// Methods

	// RVA: 0x2965B9C Offset: 0x2965B9C VA: 0x2965B9C
	public void .ctor() { }

	// RVA: 0x2965BA4 Offset: 0x2965BA4 VA: 0x2965BA4
	internal void <SpectateProcess>b__0(string code, string group, string groupAbbr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InfoTableReposition>d__87 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18935
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCRoomListController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2965BE8 Offset: 0x2965BE8 VA: 0x2965BE8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2965C14 Offset: 0x2965C14 VA: 0x2965C14 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2965C18 Offset: 0x2965C18 VA: 0x2965C18 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2965D04 Offset: 0x2965D04 VA: 0x2965D04 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2965D0C Offset: 0x2965D0C VA: 0x2965D0C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2965D4C Offset: 0x2965D4C VA: 0x2965D4C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshTags>d__88 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18936
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCRoomListController <>4__this; // 0x20
	public uint[] limitTagsInfo; // 0x28
	public uint[] tagsInfo; // 0x30
	private int <MaxTagNum>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2965D54 Offset: 0x2965D54 VA: 0x2965D54
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2965D80 Offset: 0x2965D80 VA: 0x2965D80 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2965D84 Offset: 0x2965D84 VA: 0x2965D84 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x29664B4 Offset: 0x29664B4 VA: 0x29664B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x29664BC Offset: 0x29664BC VA: 0x29664BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x29664FC Offset: 0x29664FC VA: 0x29664FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
