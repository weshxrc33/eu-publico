// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITournamentListController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 23609
{

	// Fields
	private CountDownConfig config; // 0x128
	private UIModelMall m_ModelMall; // 0x130
	private UIModelCustomRoom m_ModelCustomRoom; // 0x138
	private UIModelQRCode m_ModelQRCode; // 0x140
	private UITournamentListView m_View; // 0x148
	private ERoom.TabType m_RoomTabType; // 0x150
	private ulong m_EsportsId; // 0x158
	private bool m_HasTournamentRequested; // 0x160
	private UIPopMenuSmallControler m_StatePopMenuCtrl; // 0x168
	protected List<PopMenuData> m_PopMenuDataList; // 0x170
	private UIStandardDrawerTabController m_DrawerTabCtrl; // 0x178
	private List<UITournamentListController.RoomTabInfo> m_RoomTabInfoList; // 0x180
	private List<StandardTabItemViewData> m_StandatdTabDataList; // 0x188
	private UIRoomListSettingPreviewController m_RoomListSettingPreviewCtrl; // 0x190

	// Properties
	private uint COOLDOWN_SECONDS { get; }

	// Methods

	// RVA: 0x404FECC Offset: 0x404FECC VA: 0x404FECC
	private uint get_COOLDOWN_SECONDS() { }

	// RVA: 0x404FF80 Offset: 0x404FF80 VA: 0x404FF80
	public static ResourceID GetResourceID() { }

	// RVA: 0x4050034 Offset: 0x4050034 VA: 0x4050034 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40507B0 Offset: 0x40507B0 VA: 0x40507B0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x40510A0 Offset: 0x40510A0 VA: 0x40510A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4051118 Offset: 0x4051118 VA: 0x4051118 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x40514A8 Offset: 0x40514A8 VA: 0x40514A8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x405151C Offset: 0x405151C VA: 0x405151C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x40513E0 Offset: 0x40513E0 VA: 0x40513E0
	public void RefreshPasteRoomIDBtn() { }

	// RVA: 0x4051634 Offset: 0x4051634 VA: 0x4051634
	private void OnPasteEnableBtnClick() { }

	// RVA: 0x4051B2C Offset: 0x4051B2C VA: 0x4051B2C
	private void OnQRScanBtnClick() { }

	// RVA: 0x4051C50 Offset: 0x4051C50 VA: 0x4051C50
	private ERoom.TabType ChangeRoomType2TabType(ERoom.Type roomType) { }

	// RVA: 0x4050824 Offset: 0x4050824 VA: 0x4050824
	private void InitTabInfo() { }

	// RVA: 0x4050AB0 Offset: 0x4050AB0 VA: 0x4050AB0
	private void CreateTabs() { }

	// RVA: 0x4051D48 Offset: 0x4051D48 VA: 0x4051D48
	private void OnInputChanged() { }

	// RVA: 0x4051DFC Offset: 0x4051DFC VA: 0x4051DFC
	private void OnInputSubmit() { }

	// RVA: 0x4051E5C Offset: 0x4051E5C VA: 0x4051E5C
	private void OnBtnInputClear() { }

	// RVA: 0x4051EF8 Offset: 0x4051EF8 VA: 0x4051EF8
	private void GenerateGameModeMenuData() { }

	// RVA: 0x40522EC Offset: 0x40522EC VA: 0x40522EC
	private void OnStateSelected(object obj) { }

	// RVA: 0x405254C Offset: 0x405254C VA: 0x405254C
	public void SearchRoomById(ERoom.Type roomType, string roomId) { }

	// RVA: 0x405273C Offset: 0x405273C VA: 0x405273C
	private void OnShowRoomListSettingPreview(UiShowRoomListSettingPreviewContext ctx) { }

	// RVA: 0x40529D0 Offset: 0x40529D0 VA: 0x40529D0
	private int GetTabIndexByTabType(ERoom.TabType tabType) { }

	// RVA: 0x40526B0 Offset: 0x40526B0 VA: 0x40526B0
	private void SelectTabByRoomTabType(ERoom.TabType tabType) { }

	// RVA: 0x4052AF8 Offset: 0x4052AF8 VA: 0x4052AF8
	private void SelectTournament() { }

	// RVA: 0x4051938 Offset: 0x4051938 VA: 0x4051938
	private void OnBtnRoomSearch() { }

	// RVA: 0x4052B94 Offset: 0x4052B94 VA: 0x4052B94
	private void OnRoomToggleSelect(ERoom.TabType roomType) { }

	// RVA: 0x4052E68 Offset: 0x4052E68 VA: 0x4052E68
	private void UpdatePopMenu() { }

	// RVA: 0x40523C8 Offset: 0x40523C8 VA: 0x40523C8
	private void RefreshRoomListByFilters() { }

	// RVA: 0x405307C Offset: 0x405307C VA: 0x405307C
	private void OnBtnRoomRefresh() { }

	// RVA: 0x4052C20 Offset: 0x4052C20 VA: 0x4052C20
	private void RefreshRoomList(List<RoomBasicInfo> tournamentList) { }

	// RVA: 0x405348C Offset: 0x405348C VA: 0x405348C
	private void OnCountDownStarted() { }

	// RVA: 0x4051318 Offset: 0x4051318 VA: 0x4051318
	private void OnCountDownFinished() { }

	// RVA: 0x4053510 Offset: 0x4053510 VA: 0x4053510 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40535E0 Offset: 0x40535E0 VA: 0x40535E0 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x405366C Offset: 0x405366C VA: 0x405366C Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x40538B0 Offset: 0x40538B0 VA: 0x40538B0 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4053920 Offset: 0x4053920 VA: 0x4053920
	public void .ctor() { }

	// RVA: 0x4053AC0 Offset: 0x4053AC0 VA: 0x4053AC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4053AC8 Offset: 0x4053AC8 VA: 0x4053AC8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4053AD0 Offset: 0x4053AD0 VA: 0x4053AD0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4053AD8 Offset: 0x4053AD8 VA: 0x4053AD8
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x4053AE0 Offset: 0x4053AE0 VA: 0x4053AE0
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x4053AE8 Offset: 0x4053AE8 VA: 0x4053AE8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RoomTabInfo // TypeDefIndex: 23606
{

	// Fields
	public string Key; // 0x10
	public Action CB; // 0x18
	public Func<bool> ShowCondition; // 0x20
	public ERoom.TabType TabType; // 0x28

	// Methods

	// RVA: 0x4051D00 Offset: 0x4051D00 VA: 0x4051D00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23607
{

	// Fields
	public static readonly UITournamentListController.<>c <>9; // 0x0
	public static Func<bool> <>9__28_0; // 0x8

	// Methods

	// RVA: 0x4053AF0 Offset: 0x4053AF0 VA: 0x4053AF0
	private static void .cctor() { }

	// RVA: 0x4053B54 Offset: 0x4053B54 VA: 0x4053B54
	public void .ctor() { }

	// RVA: 0x4053B5C Offset: 0x4053B5C VA: 0x4053B5C
	internal bool <InitTabInfo>b__28_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 23608
{

	// Fields
	public ERoom.TabType tabType; // 0x10

	// Methods

	// RVA: 0x4052AF0 Offset: 0x4052AF0 VA: 0x4052AF0
	public void .ctor() { }

	// RVA: 0x4053B64 Offset: 0x4053B64 VA: 0x4053B64
	internal bool <GetTabIndexByTabType>b__0(StandardTabItemViewData x) { }
}
