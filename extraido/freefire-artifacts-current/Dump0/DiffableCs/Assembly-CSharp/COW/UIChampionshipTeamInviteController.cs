// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamInviteController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 16171
{

	// Fields
	private UIChampionshipTeamInviteView m_View; // 0xF0
	private UIModelFriends m_ModelFriends; // 0xF8
	private Dictionary<ulong, int> m_InviteStates; // 0x100
	private UIModelChampionship m_ModelChampionship; // 0x108
	private bool m_GettedFriendsData; // 0x110
	private bool m_GettedInvitedListData; // 0x111

	// Methods

	// RVA: 0x1C6E4EC Offset: 0x1C6E4EC VA: 0x1C6E4EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C6E590 Offset: 0x1C6E590 VA: 0x1C6E590 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1C6E5F8 Offset: 0x1C6E5F8 VA: 0x1C6E5F8 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1C6E6D0 Offset: 0x1C6E6D0 VA: 0x1C6E6D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C6EA44 Offset: 0x1C6EA44 VA: 0x1C6EA44 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C6EAC8 Offset: 0x1C6EAC8 VA: 0x1C6EAC8
	public UIChampionshipTeamInviteController.InviteState GetInviteState(ulong id) { }

	// RVA: 0x1C6EB8C Offset: 0x1C6EB8C VA: 0x1C6EB8C
	public void SetInviteState(ulong id, UIChampionshipTeamInviteController.InviteState state) { }

	// RVA: 0x1C6EC38 Offset: 0x1C6EC38 VA: 0x1C6EC38
	private void Search() { }

	// RVA: 0x1C6EE24 Offset: 0x1C6EE24 VA: 0x1C6EE24
	public void ShowSearchResultView() { }

	// RVA: 0x1C6EFF8 Offset: 0x1C6EFF8 VA: 0x1C6EFF8
	private void UpdateFriendListView() { }

	// RVA: 0x1C6EEDC Offset: 0x1C6EEDC VA: 0x1C6EEDC
	private void RefreshEasyListView(List<FriendAccountInfo> data) { }

	// RVA: 0x1C6F24C Offset: 0x1C6F24C VA: 0x1C6F24C Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C6F2E8 Offset: 0x1C6F2E8 VA: 0x1C6F2E8 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C6F408 Offset: 0x1C6F408 VA: 0x1C6F408
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C6F494 Offset: 0x1C6F494 VA: 0x1C6F494
	private bool <UpdateFriendListView>b__16_0(FriendAccountInfo e) { }

	// RVA: 0x1C6F4BC Offset: 0x1C6F4BC VA: 0x1C6F4BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C6F4C4 Offset: 0x1C6F4C4 VA: 0x1C6F4C4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InviteState // TypeDefIndex: 16169
{

	// Fields
	public int value__; // 0x0
	public const UIChampionshipTeamInviteController.InviteState Normal = 0;
	public const UIChampionshipTeamInviteController.InviteState Inviting = 1;
	public const UIChampionshipTeamInviteController.InviteState Invited = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16170
{

	// Fields
	public static readonly UIChampionshipTeamInviteController.<>c <>9; // 0x0
	public static Comparison<FriendAccountInfo> <>9__16_1; // 0x8

	// Methods

	// RVA: 0x1C6F4CC Offset: 0x1C6F4CC VA: 0x1C6F4CC
	private static void .cctor() { }

	// RVA: 0x1C6F530 Offset: 0x1C6F530 VA: 0x1C6F530
	public void .ctor() { }

	// RVA: 0x1C6F538 Offset: 0x1C6F538 VA: 0x1C6F538
	internal int <UpdateFriendListView>b__16_1(FriendAccountInfo e, FriendAccountInfo o) { }
}
