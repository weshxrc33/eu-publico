// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudRoomOBInfoListController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21950
{

	// Fields
	private const float CELL_WIDTH = 420;
	private const float CELL_HEIGHT = 50;
	private UIHudRoomOBInfoListView m_View; // 0xB0
	private UITable2 m_PlayerTable2; // 0xB8
	private MHDHIJFMCHE m_GroupMode; // 0xC0
	private bool m_ShowList; // 0xC4
	private ERoomOBInfoTab m_CurrentTab; // 0xC8
	private float m_NearbyListRefreshTimer; // 0xCC

	// Methods

	// RVA: 0x3893668 Offset: 0x3893668 VA: 0x3893668
	private static float GetMultiTeamCellHeightForMemberCount(int memberCount) { }

	// RVA: 0x38936D4 Offset: 0x38936D4 VA: 0x38936D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3893788 Offset: 0x3893788 VA: 0x3893788 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3893C88 Offset: 0x3893C88 VA: 0x3893C88
	private void InitAllPlayerTable2() { }

	// RVA: 0x3893FD8 Offset: 0x3893FD8 VA: 0x3893FD8
	private void InitNearbyTable2() { }

	// RVA: 0x3893F6C Offset: 0x3893F6C VA: 0x3893F6C
	private static int GetMaxSquadMembersForGroupMode(MHDHIJFMCHE mode) { }

	// RVA: 0x3894124 Offset: 0x3894124 VA: 0x3894124
	private UITable2.IUITable2Item OpenMultiTeamRowController() { }

	// RVA: 0x3894210 Offset: 0x3894210 VA: 0x3894210 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x389435C Offset: 0x389435C VA: 0x389435C
	private void Update() { }

	// RVA: 0x3894668 Offset: 0x3894668 VA: 0x3894668 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3894C98 Offset: 0x3894C98 VA: 0x3894C98 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3893BBC Offset: 0x3893BBC VA: 0x3893BBC
	private void UpdateGroupModeAndLayout() { }

	// RVA: 0x38942D8 Offset: 0x38942D8 VA: 0x38942D8
	private void RefreshCurrentTabContent(bool scrollAllPlayersToSelected = false) { }

	// RVA: 0x3894768 Offset: 0x3894768 VA: 0x3894768
	private void RefreshAllPlayerTable(bool scrollToSelected = false) { }

	// RVA: 0x3894D24 Offset: 0x3894D24 VA: 0x3894D24
	private bool IsSelectedAllPlayerItemVisible() { }

	// RVA: 0x38951B0 Offset: 0x38951B0 VA: 0x38951B0
	private void ScrollAllPlayerTableToSelected() { }

	// RVA: 0x3895290 Offset: 0x3895290 VA: 0x3895290
	private bool TryGetSelectedAllPlayerItem(out UITable2.Item item) { }

	// RVA: 0x3893EAC Offset: 0x3893EAC VA: 0x3893EAC
	private bool ShouldUseSinglePlayerItem() { }

	// RVA: 0x3894DB8 Offset: 0x3894DB8 VA: 0x3894DB8
	private List<TeamData> BuildAllPlayerList() { }

	// RVA: 0x3894464 Offset: 0x3894464 VA: 0x3894464
	private void RefreshNearbyGrid() { }

	// RVA: 0x389581C Offset: 0x389581C VA: 0x389581C
	private List<PlayerData> BuildNearbyPlayerList() { }

	// RVA: 0x3895E98 Offset: 0x3895E98 VA: 0x3895E98
	private int GetNearbyObserverReferenceScTeamId() { }

	// RVA: 0x3895D2C Offset: 0x3895D2C VA: 0x3895D2C
	private Vector3 GetNearbyReferencePosition() { }

	// RVA: 0x389607C Offset: 0x389607C VA: 0x389607C
	private void ShowInfoList(bool show) { }

	// RVA: 0x3896220 Offset: 0x3896220 VA: 0x3896220
	private void OnPivotFinished() { }

	// RVA: 0x389630C Offset: 0x389630C VA: 0x389630C
	private void OnShowBtnClick() { }

	// RVA: 0x3896384 Offset: 0x3896384 VA: 0x3896384
	private void OnClosePanelClick() { }

	// RVA: 0x3896400 Offset: 0x3896400 VA: 0x3896400
	private void OnAllTabClick() { }

	// RVA: 0x3896508 Offset: 0x3896508 VA: 0x3896508
	private void OnNearTabClick() { }

	// RVA: 0x3896610 Offset: 0x3896610 VA: 0x3896610
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3896698 Offset: 0x3896698 VA: 0x3896698
	private UITable2.IUITable2Item <InitAllPlayerTable2>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x3896744 Offset: 0x3896744 VA: 0x3896744
	private UITable2.IUITable2Item <InitAllPlayerTable2>b__11_1() { }

	// RVA: 0x3896748 Offset: 0x3896748 VA: 0x3896748
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3896750 Offset: 0x3896750 VA: 0x3896750
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21947
{

	// Fields
	public static readonly UIHudRoomOBInfoListController.<>c <>9; // 0x0
	public static Comparison<PlayerData> <>9__26_0; // 0x8

	// Methods

	// RVA: 0x3896758 Offset: 0x3896758 VA: 0x3896758
	private static void .cctor() { }

	// RVA: 0x38967BC Offset: 0x38967BC VA: 0x38967BC
	public void .ctor() { }

	// RVA: 0x38967C4 Offset: 0x38967C4 VA: 0x38967C4
	internal int <BuildAllPlayerList>b__26_0(PlayerData a, PlayerData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 21948
{

	// Fields
	public UIHudRoomOBInfoListController <>4__this; // 0x10
	public UITable2 nearby; // 0x18

	// Methods

	// RVA: 0x389411C Offset: 0x389411C VA: 0x389411C
	public void .ctor() { }

	// RVA: 0x3896834 Offset: 0x3896834 VA: 0x3896834
	internal UITable2.IUITable2Item <InitNearbyTable2>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 21949
{

	// Fields
	public int refTeamScId; // 0x10

	// Methods

	// RVA: 0x3895D24 Offset: 0x3895D24 VA: 0x3895D24
	public void .ctor() { }

	// RVA: 0x38968E8 Offset: 0x38968E8 VA: 0x38968E8
	internal int <BuildNearbyPlayerList>b__0(PlayerData a, PlayerData b) { }
}
