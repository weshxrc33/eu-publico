// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyGroupV2InGameTeamInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17476
{

	// Fields
	private UILobbyGroupV2InGameTeamInfoView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private UILobbyV2TeamInfoController m_TeamInfoController; // 0xC0
	private readonly List<UILobbyGroupV2InGameTeamInfoItemController> m_ScrollViewItems; // 0xC8
	private readonly List<UILobbyGroupV2InGameTeamInfoItemController> m_CommonItems; // 0xD0
	private readonly List<ulong> m_MemberOrder; // 0xD8
	private readonly List<GroupMemberInfo> m_SortedMembers; // 0xE0
	private bool m_UseCommonGrid; // 0xE8
	private const int COMMON_GRID_MAX_COUNT = 4;

	// Methods

	// RVA: 0x22BFBBC Offset: 0x22BFBBC VA: 0x22BFBBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x22BFC70 Offset: 0x22BFC70 VA: 0x22BFC70 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x22C0900 Offset: 0x22C0900 VA: 0x22C0900
	private void OnAvatarUpdate(UiAvatarUpdateContext ctx) { }

	[IDTag(1)]
	// RVA: 0x22C0A4C Offset: 0x22C0A4C VA: 0x22C0A4C
	private void OnAvatarUpdate(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x22C0B1C Offset: 0x22C0B1C VA: 0x22C0B1C
	private void OnInteractMuteStateChange(ulong userId, bool isMute) { }

	// RVA: 0x22C0EC4 Offset: 0x22C0EC4 VA: 0x22C0EC4
	private void OnLeaveBtnClick() { }

	// RVA: 0x22C0F84 Offset: 0x22C0F84 VA: 0x22C0F84
	private void OnDragableClick() { }

	// RVA: 0x22C0130 Offset: 0x22C0130 VA: 0x22C0130
	public void RefreshGrid() { }

	// RVA: 0x22C1A18 Offset: 0x22C1A18 VA: 0x22C1A18
	private void SetItemsActiveRange(List<UILobbyGroupV2InGameTeamInfoItemController> items, int activeCount) { }

	// RVA: 0x22C1350 Offset: 0x22C1350 VA: 0x22C1350
	private void EnsureItemCount(List<UILobbyGroupV2InGameTeamInfoItemController> items, UIGrid targetGrid, int needed) { }

	// RVA: 0x22C1B90 Offset: 0x22C1B90 VA: 0x22C1B90
	public Vector3 GetBriefBoxCenterPos() { }

	// RVA: 0x22C1C00 Offset: 0x22C1C00 VA: 0x22C1C00 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x22C1EA0 Offset: 0x22C1EA0 VA: 0x22C1EA0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x22C09D0 Offset: 0x22C09D0 VA: 0x22C09D0
	private void RefreshAllItemsSetShare() { }

	// RVA: 0x22C1FE8 Offset: 0x22C1FE8 VA: 0x22C1FE8
	private void RefreshItemListSetShare(List<UILobbyGroupV2InGameTeamInfoItemController> items) { }

	// RVA: 0x22C23D4 Offset: 0x22C23D4 VA: 0x22C23D4
	public void .ctor() { }

	// RVA: 0x22C2558 Offset: 0x22C2558 VA: 0x22C2558
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 17473
{

	// Fields
	public List<GroupMemberInfo> members; // 0x10

	// Methods

	// RVA: 0x22C1340 Offset: 0x22C1340 VA: 0x22C1340
	public void .ctor() { }

	// RVA: 0x22C2560 Offset: 0x22C2560 VA: 0x22C2560
	internal bool <RefreshGrid>b__0(ulong accountID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_1 // TypeDefIndex: 17474
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x22C2648 Offset: 0x22C2648 VA: 0x22C2648
	public void .ctor() { }

	// RVA: 0x22C2650 Offset: 0x22C2650 VA: 0x22C2650
	internal bool <RefreshGrid>b__1(GroupMemberInfo member) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_2 // TypeDefIndex: 17475
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x22C1348 Offset: 0x22C1348 VA: 0x22C1348
	public void .ctor() { }

	// RVA: 0x22C2674 Offset: 0x22C2674 VA: 0x22C2674
	internal bool <RefreshGrid>b__2(GroupMemberInfo item) { }
}
