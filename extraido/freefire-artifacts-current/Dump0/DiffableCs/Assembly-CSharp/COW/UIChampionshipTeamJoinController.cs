// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamJoinController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 16175
{

	// Fields
	private UIChampionshipTeamJoinView m_View; // 0xF0
	private UIModelChampionship m_ModelChampionship; // 0xF8
	private UIModelFriends m_ModelFriends; // 0x100
	private Dictionary<ulong, int> m_ApplyStates; // 0x108
	private uint m_ChampionshipType; // 0x110

	// Methods

	// RVA: 0x1C701C4 Offset: 0x1C701C4 VA: 0x1C701C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C70268 Offset: 0x1C70268 VA: 0x1C70268 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C705C0 Offset: 0x1C705C0 VA: 0x1C705C0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C70630 Offset: 0x1C70630 VA: 0x1C70630 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1C70698 Offset: 0x1C70698 VA: 0x1C70698 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1C7082C Offset: 0x1C7082C VA: 0x1C7082C
	public void SetChampionshipType(uint championshipType) { }

	// RVA: 0x1C7088C Offset: 0x1C7088C VA: 0x1C7088C
	public UIChampionshipTeamJoinController.ApplyState GetApplyState(ulong id) { }

	// RVA: 0x1C70950 Offset: 0x1C70950 VA: 0x1C70950
	public void SetApplyState(ulong id, UIChampionshipTeamJoinController.ApplyState state) { }

	// RVA: 0x1C709FC Offset: 0x1C709FC VA: 0x1C709FC
	private void Search() { }

	// RVA: 0x1C70CFC Offset: 0x1C70CFC VA: 0x1C70CFC
	public void ShowSearchResultView() { }

	// RVA: 0x1C71078 Offset: 0x1C71078 VA: 0x1C71078
	private int FriendSort(FriendAccountInfo a, FriendAccountInfo b) { }

	// RVA: 0x1C7118C Offset: 0x1C7118C VA: 0x1C7118C Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C70F20 Offset: 0x1C70F20 VA: 0x1C70F20
	public void RefreshEasyListView(List<FriendAccountInfo> data) { }

	// RVA: 0x1C71314 Offset: 0x1C71314 VA: 0x1C71314 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C71398 Offset: 0x1C71398 VA: 0x1C71398
	public void .ctor() { }

	// RVA: 0x1C71424 Offset: 0x1C71424 VA: 0x1C71424
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C7142C Offset: 0x1C7142C VA: 0x1C7142C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ApplyState // TypeDefIndex: 16173
{

	// Fields
	public int value__; // 0x0
	public const UIChampionshipTeamJoinController.ApplyState Normal = 0;
	public const UIChampionshipTeamJoinController.ApplyState Applying = 1;
	public const UIChampionshipTeamJoinController.ApplyState ApplySuccess = 2;
	public const UIChampionshipTeamJoinController.ApplyState CantApplyTeamFull = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16174
{

	// Fields
	public static readonly UIChampionshipTeamJoinController.<>c <>9; // 0x0
	public static Predicate<FriendAccountInfo> <>9__15_0; // 0x8

	// Methods

	// RVA: 0x1C71434 Offset: 0x1C71434 VA: 0x1C71434
	private static void .cctor() { }

	// RVA: 0x1C71498 Offset: 0x1C71498 VA: 0x1C71498
	public void .ctor() { }

	// RVA: 0x1C714A0 Offset: 0x1C714A0 VA: 0x1C714A0
	internal bool <ShowSearchResultView>b__15_0(FriendAccountInfo e) { }
}
