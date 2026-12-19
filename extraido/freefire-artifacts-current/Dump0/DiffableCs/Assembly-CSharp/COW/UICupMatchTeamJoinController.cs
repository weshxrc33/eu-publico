// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamJoinController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 16381
{

	// Fields
	private UICupMatchTeamJoinView m_View; // 0xF0
	private UIModelCupMatch m_ModelCupMatch; // 0xF8
	private UIModelFriends m_ModelFriends; // 0x100
	private Dictionary<ulong, int> m_ApplyStates; // 0x108
	private int m_CupMatchKey; // 0x110
	private bool m_HasSearch; // 0x114
	private List<FriendAccountInfo> m_AllOnlineFriend; // 0x118
	private List<FriendAccountInfoWithCupTeamInfo> m_FriendsAccountInfoWitchCupTeamInfoList; // 0x120

	// Methods

	// RVA: 0x1D6AE14 Offset: 0x1D6AE14 VA: 0x1D6AE14
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D6AEB8 Offset: 0x1D6AEB8 VA: 0x1D6AEB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D6B51C Offset: 0x1D6B51C VA: 0x1D6B51C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D6B5A0 Offset: 0x1D6B5A0 VA: 0x1D6B5A0 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1D6B608 Offset: 0x1D6B608 VA: 0x1D6B608 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1D6B79C Offset: 0x1D6B79C VA: 0x1D6B79C
	public void SetCupMatchType(int cupMatchKey) { }

	// RVA: 0x1D6B844 Offset: 0x1D6B844 VA: 0x1D6B844
	private void InitApplyState() { }

	// RVA: 0x1D6BA6C Offset: 0x1D6BA6C VA: 0x1D6BA6C
	public UICupMatchTeamJoinController.ApplyState GetApplyState(ulong id) { }

	// RVA: 0x1D6B9C0 Offset: 0x1D6B9C0 VA: 0x1D6B9C0
	public void SetApplyState(ulong id, UICupMatchTeamJoinController.ApplyState state) { }

	// RVA: 0x1D6BB30 Offset: 0x1D6BB30 VA: 0x1D6BB30
	private void Search() { }

	// RVA: 0x1D6BE6C Offset: 0x1D6BE6C VA: 0x1D6BE6C
	private void ResetSearch() { }

	// RVA: 0x1D6C0C0 Offset: 0x1D6C0C0 VA: 0x1D6C0C0
	private int FriendSort(FriendAccountInfoWithCupTeamInfo a, FriendAccountInfoWithCupTeamInfo b) { }

	// RVA: 0x1D6C200 Offset: 0x1D6C200 VA: 0x1D6C200 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D6CC8C Offset: 0x1D6CC8C VA: 0x1D6CC8C
	private void RefreshFriendCupInfo(bool isSearch) { }

	// RVA: 0x1D6BF68 Offset: 0x1D6BF68 VA: 0x1D6BF68
	public void RefreshEasyListView(List<FriendAccountInfoWithCupTeamInfo> data) { }

	// RVA: 0x1D6D560 Offset: 0x1D6D560 VA: 0x1D6D560 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D6D5FC Offset: 0x1D6D5FC VA: 0x1D6D5FC
	private void OnSearchInputGetFocus() { }

	// RVA: 0x1D6D6B8 Offset: 0x1D6D6B8 VA: 0x1D6D6B8
	private void OnRefreshBtnClick() { }

	// RVA: 0x1D6B300 Offset: 0x1D6B300 VA: 0x1D6B300
	private void SetRefreshBtnState() { }

	// RVA: 0x1D6D95C Offset: 0x1D6D95C VA: 0x1D6D95C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D6DA90 Offset: 0x1D6DA90 VA: 0x1D6DA90
	private void <SetRefreshBtnState>b__27_0() { }

	// RVA: 0x1D6DB0C Offset: 0x1D6DB0C VA: 0x1D6DB0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D6DB14 Offset: 0x1D6DB14 VA: 0x1D6DB14
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ApplyState // TypeDefIndex: 16378
{

	// Fields
	public int value__; // 0x0
	public const UICupMatchTeamJoinController.ApplyState Normal = 0;
	public const UICupMatchTeamJoinController.ApplyState Applying = 1;
	public const UICupMatchTeamJoinController.ApplyState ApplySuccess = 2;
	public const UICupMatchTeamJoinController.ApplyState CantApplyTeamFull = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16379
{

	// Fields
	public static readonly UICupMatchTeamJoinController.<>c <>9; // 0x0
	public static Converter<FriendAccountInfo, ulong> <>9__21_0; // 0x8

	// Methods

	// RVA: 0x1D6DB1C Offset: 0x1D6DB1C VA: 0x1D6DB1C
	private static void .cctor() { }

	// RVA: 0x1D6DB80 Offset: 0x1D6DB80 VA: 0x1D6DB80
	public void .ctor() { }

	// RVA: 0x1D6DB88 Offset: 0x1D6DB88 VA: 0x1D6DB88
	internal ulong <OnDataChanged>b__21_0(FriendAccountInfo f) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 16380
{

	// Fields
	public FriendAccountInfo friendAccountInfo; // 0x10

	// Methods

	// RVA: 0x1D6D518 Offset: 0x1D6D518 VA: 0x1D6D518
	public void .ctor() { }

	// RVA: 0x1D6DBA0 Offset: 0x1D6DBA0 VA: 0x1D6DBA0
	internal bool <RefreshFriendCupInfo>b__0(FriendAccountInfoWithCupTeamInfo f) { }

	// RVA: 0x1D6DBD8 Offset: 0x1D6DBD8 VA: 0x1D6DBD8
	internal bool <RefreshFriendCupInfo>b__1(CSAccountCupInfoRes info) { }
}
