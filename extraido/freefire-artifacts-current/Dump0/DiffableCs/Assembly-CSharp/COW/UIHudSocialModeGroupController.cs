// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSocialModeGroupController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22060
{

	// Fields
	private const uint VISIBILITY_STATE_CAMERAMODE = 268435456;
	private UIHudSocialModeGroupView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private List<UIHudSocialModeGroupItemController> m_MemberControllerList; // 0xC0
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xC8
	private UIHudSwitchLobbyContainerController m_UIHudSwitchLobbyContainerController; // 0xD0
	private bool m_IsShowLobbyContainer; // 0xD8
	private List<UIHudSocialModeGroupController.SocialModeGroupItemData> m_DataList; // 0xE0
	private float SwitchLobbyContainerPosY; // 0xE8
	private uint MaxScrollVisableCnt; // 0xEC
	private HashSet<ulong> m_CacheGroupMemberSet; // 0xF0
	private bool m_IsMoving; // 0xF8
	private bool m_IsFold; // 0xF9
	private uint m_VisibleItemCnt; // 0xFC

	// Methods

	// RVA: 0x38F30B0 Offset: 0x38F30B0 VA: 0x38F30B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x38F315C Offset: 0x38F315C VA: 0x38F315C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38F3894 Offset: 0x38F3894 VA: 0x38F3894
	private void OnCameraModeChanged(bool isOpen) { }

	// RVA: 0x38F3908 Offset: 0x38F3908 VA: 0x38F3908
	private void SwitchLobbyContainer() { }

	// RVA: 0x38F3B54 Offset: 0x38F3B54 VA: 0x38F3B54
	private void OnSyncOptionalMapResNtf(GroupSyncOptionalMapResStateNtfContext ctx) { }

	// RVA: 0x38F4050 Offset: 0x38F4050 VA: 0x38F4050
	private void ShowTeamInfo() { }

	// RVA: 0x38F4150 Offset: 0x38F4150 VA: 0x38F4150
	private void Update() { }

	// RVA: 0x38F45B0 Offset: 0x38F45B0 VA: 0x38F45B0
	public int SortMembers(UIHudSocialModeGroupController.SocialModeGroupItemData a, UIHudSocialModeGroupController.SocialModeGroupItemData b) { }

	// RVA: 0x38F4354 Offset: 0x38F4354 VA: 0x38F4354
	private void OnFoldBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x38F4830 Offset: 0x38F4830 VA: 0x38F4830
	private IEnumerator ShowItem() { }

	// RVA: 0x38F490C Offset: 0x38F490C VA: 0x38F490C
	public void FoldFromExternal() { }

	// RVA: 0x38F4980 Offset: 0x38F4980 VA: 0x38F4980
	private void SetState(bool state) { }

	// RVA: 0x38F49E8 Offset: 0x38F49E8 VA: 0x38F49E8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x38F4A54 Offset: 0x38F4A54 VA: 0x38F4A54
	private void RefreshView() { }

	// RVA: 0x38F4710 Offset: 0x38F4710 VA: 0x38F4710
	private void RefreshSwitchLobbyContainerPos(uint count) { }

	// RVA: 0x38F6328 Offset: 0x38F6328 VA: 0x38F6328
	private void RefreshTeamInfo() { }

	// RVA: 0x38F6424 Offset: 0x38F6424 VA: 0x38F6424
	private void UpdateCacheMembers() { }

	// RVA: 0x38F6780 Offset: 0x38F6780 VA: 0x38F6780 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x38F69C8 Offset: 0x38F69C8 VA: 0x38F69C8
	private void RefreshMemberReadyState(object[] param) { }

	// RVA: 0x38F6C3C Offset: 0x38F6C3C VA: 0x38F6C3C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x38F6D28 Offset: 0x38F6D28 VA: 0x38F6D28
	public void .ctor() { }

	// RVA: 0x38F6E90 Offset: 0x38F6E90 VA: 0x38F6E90
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38F6E98 Offset: 0x38F6E98 VA: 0x38F6E98
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SocialModeGroupItemState // TypeDefIndex: 22055
{

	// Fields
	public int value__; // 0x0
	public const UIHudSocialModeGroupController.SocialModeGroupItemState InSameGame = 1;
	public const UIHudSocialModeGroupController.SocialModeGroupItemState InSocial = 2;
	public const UIHudSocialModeGroupController.SocialModeGroupItemState InTrain = 3;
	public const UIHudSocialModeGroupController.SocialModeGroupItemState InLobby = 4;
	public const UIHudSocialModeGroupController.SocialModeGroupItemState InSocialLobby = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SocialModeGroupItemData // TypeDefIndex: 22056
{

	// Fields
	public bool isLeader; // 0x10
	public GroupMemberInfo info; // 0x18
	public UIHudSocialModeGroupController.SocialModeGroupItemState state; // 0x20

	// Methods

	// RVA: 0x38F5DAC Offset: 0x38F5DAC VA: 0x38F5DAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 22057
{

	// Fields
	public GroupInfo groupInfo; // 0x10

	// Methods

	// RVA: 0x38F5DA4 Offset: 0x38F5DA4 VA: 0x38F5DA4
	public void .ctor() { }

	// RVA: 0x38F6EA0 Offset: 0x38F6EA0 VA: 0x38F6EA0
	internal bool <RefreshView>b__0(UIHudSocialModeGroupController.SocialModeGroupItemData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 22058
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x38F6C34 Offset: 0x38F6C34 VA: 0x38F6C34
	public void .ctor() { }

	// RVA: 0x38F6ED8 Offset: 0x38F6ED8 VA: 0x38F6ED8
	internal bool <RefreshMemberReadyState>b__0(UIHudSocialModeGroupController.SocialModeGroupItemData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowItem>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22059
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSocialModeGroupController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x38F48E0 Offset: 0x38F48E0 VA: 0x38F48E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x38F6F00 Offset: 0x38F6F00 VA: 0x38F6F00 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x38F6F04 Offset: 0x38F6F04 VA: 0x38F6F04 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x38F7050 Offset: 0x38F7050 VA: 0x38F7050 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x38F7058 Offset: 0x38F7058 VA: 0x38F7058 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38F7098 Offset: 0x38F7098 VA: 0x38F7098 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
