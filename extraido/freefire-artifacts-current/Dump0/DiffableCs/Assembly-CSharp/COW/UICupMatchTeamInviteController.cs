// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamInviteController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 16375
{

	// Fields
	private UICupMatchTeamInviteView m_View; // 0xF0
	private UIModelFriends m_ModelFriends; // 0xF8
	private Dictionary<ulong, int> m_InviteStates; // 0x100
	private UIModelCupMatch m_ModelCupMatch; // 0x108
	private bool m_GettedFriendsData; // 0x110
	private bool m_GettedInvitedListData; // 0x111
	private int m_CupMatchKey; // 0x114
	private bool m_HasSearch; // 0x118

	// Methods

	// RVA: 0x1D6877C Offset: 0x1D6877C VA: 0x1D6877C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D68820 Offset: 0x1D68820 VA: 0x1D68820 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1D68888 Offset: 0x1D68888 VA: 0x1D68888 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1D68A1C Offset: 0x1D68A1C VA: 0x1D68A1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D68E44 Offset: 0x1D68E44 VA: 0x1D68E44 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D68EC8 Offset: 0x1D68EC8 VA: 0x1D68EC8
	public void SetCupMatchKey(int key) { }

	// RVA: 0x1D68F38 Offset: 0x1D68F38 VA: 0x1D68F38
	public UICupMatchTeamInviteController.InviteState GetInviteState(ulong id) { }

	// RVA: 0x1D68FFC Offset: 0x1D68FFC VA: 0x1D68FFC
	public void SetInviteState(ulong id, UICupMatchTeamInviteController.InviteState state) { }

	// RVA: 0x1D690A8 Offset: 0x1D690A8 VA: 0x1D690A8
	private void Search() { }

	// RVA: 0x1D693E4 Offset: 0x1D693E4 VA: 0x1D693E4
	private void ResetSearch() { }

	// RVA: 0x1D69730 Offset: 0x1D69730 VA: 0x1D69730
	private void OnSearchInputGetFocus() { }

	// RVA: 0x1D697EC Offset: 0x1D697EC VA: 0x1D697EC
	public void ShowSearchResultView() { }

	// RVA: 0x1D694DC Offset: 0x1D694DC VA: 0x1D694DC
	private void UpdateFriendListView() { }

	// RVA: 0x1D6999C Offset: 0x1D6999C VA: 0x1D6999C
	private void RefreshEasyListView(List<FriendAccountInfo> data) { }

	// RVA: 0x1D69AB8 Offset: 0x1D69AB8 VA: 0x1D69AB8 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D69B54 Offset: 0x1D69B54 VA: 0x1D69B54 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D69D08 Offset: 0x1D69D08 VA: 0x1D69D08
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D69D94 Offset: 0x1D69D94 VA: 0x1D69D94
	private bool <UpdateFriendListView>b__21_0(FriendAccountInfo e) { }

	// RVA: 0x1D69DC8 Offset: 0x1D69DC8 VA: 0x1D69DC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D69DD0 Offset: 0x1D69DD0 VA: 0x1D69DD0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InviteState // TypeDefIndex: 16373
{

	// Fields
	public int value__; // 0x0
	public const UICupMatchTeamInviteController.InviteState Normal = 0;
	public const UICupMatchTeamInviteController.InviteState Inviting = 1;
	public const UICupMatchTeamInviteController.InviteState Invited = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16374
{

	// Fields
	public static readonly UICupMatchTeamInviteController.<>c <>9; // 0x0
	public static Comparison<FriendAccountInfo> <>9__20_0; // 0x8
	public static Comparison<FriendAccountInfo> <>9__21_1; // 0x10

	// Methods

	// RVA: 0x1D69DD8 Offset: 0x1D69DD8 VA: 0x1D69DD8
	private static void .cctor() { }

	// RVA: 0x1D69E3C Offset: 0x1D69E3C VA: 0x1D69E3C
	public void .ctor() { }

	// RVA: 0x1D69E44 Offset: 0x1D69E44 VA: 0x1D69E44
	internal int <ShowSearchResultView>b__20_0(FriendAccountInfo e, FriendAccountInfo o) { }

	// RVA: 0x1D69E68 Offset: 0x1D69E68 VA: 0x1D69E68
	internal int <UpdateFriendListView>b__21_1(FriendAccountInfo e, FriendAccountInfo o) { }
}
