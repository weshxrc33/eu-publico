// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2ResidentFriendListController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 17555
{

	// Fields
	private UILobbyV2ResidentFriendListView m_View; // 0xB0
	private UIModelFriends m_ModelFriends; // 0xB8
	private UIModelRelationShip m_ModelRelationShip; // 0xC0
	private UIModelGroup m_ModelGroup; // 0xC8
	private string INVITE_FILTER; // 0xD0
	private float m_LastRefreshTime; // 0xD8
	private uint m_ItemCountInScrollView; // 0xDC
	private float m_Timer; // 0xE0
	private bool m_ForceSample; // 0xE4
	private uint m_CSPeakNotifyDelayCall; // 0xE8

	// Methods

	// RVA: 0x2353D20 Offset: 0x2353D20 VA: 0x2353D20
	public static ResourceID GetResourceID() { }

	// RVA: 0x2353DCC Offset: 0x2353DCC VA: 0x2353DCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2354368 Offset: 0x2354368 VA: 0x2354368
	private void Update() { }

	// RVA: 0x23545A0 Offset: 0x23545A0 VA: 0x23545A0
	private void OnEnable() { }

	// RVA: 0x23548B8 Offset: 0x23548B8 VA: 0x23548B8
	private void OnDisable() { }

	// RVA: 0x2354920 Offset: 0x2354920 VA: 0x2354920
	public void OnReturnFromInGame() { }

	// RVA: 0x2354978 Offset: 0x2354978 VA: 0x2354978 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2354B40 Offset: 0x2354B40 VA: 0x2354B40
	private void InitItemCountData() { }

	// RVA: 0x2354ECC Offset: 0x2354ECC VA: 0x2354ECC
	private bool IsVisibleAndActive() { }

	// RVA: 0x2354BF0 Offset: 0x2354BF0 VA: 0x2354BF0
	private void RefreshFriendState() { }

	// RVA: 0x2354C78 Offset: 0x2354C78 VA: 0x2354C78
	private void RefreshCSPeakNotify() { }

	// RVA: 0x2354774 Offset: 0x2354774 VA: 0x2354774
	private void RefreshFriendList() { }

	// RVA: 0x2354F68 Offset: 0x2354F68 VA: 0x2354F68
	private void OnAddFriendBtnClick() { }

	// RVA: 0x23550D4 Offset: 0x23550D4 VA: 0x23550D4
	private void OnGroupCreate() { }

	// RVA: 0x2355134 Offset: 0x2355134 VA: 0x2355134
	private void OnGroupJoin(GroupJoinNtfContext ctx) { }

	// RVA: 0x2355334 Offset: 0x2355334 VA: 0x2355334
	private void OnLeaveGroup(GroupLeaveNtfContext ctx) { }

	// RVA: 0x2355420 Offset: 0x2355420 VA: 0x2355420
	private void OnDismissGroup(GroupDismissNtfContext ctx) { }

	// RVA: 0x2355488 Offset: 0x2355488 VA: 0x2355488
	private void OnSelectGameMode(MapModeData ctx) { }

	[IteratorStateMachine]
	// RVA: 0x2354808 Offset: 0x2354808 VA: 0x2354808
	private IEnumerator Refresh() { }

	// RVA: 0x235554C Offset: 0x235554C VA: 0x235554C
	private int CompareFriendListInfo(FriendAccountInfo curInfo, FriendAccountInfo nextInfo) { }

	// RVA: 0x2355720 Offset: 0x2355720 VA: 0x2355720
	private void SetFriendUIData() { }

	// RVA: 0x2355A34 Offset: 0x2355A34 VA: 0x2355A34
	public Vector3 GetBriefBoxPos() { }

	// RVA: 0x2355AA4 Offset: 0x2355AA4 VA: 0x2355AA4 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2355B84 Offset: 0x2355B84 VA: 0x2355B84 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2355BF4 Offset: 0x2355BF4 VA: 0x2355BF4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2355C80 Offset: 0x2355C80 VA: 0x2355C80 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2355D6C Offset: 0x2355D6C VA: 0x2355D6C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2355E34 Offset: 0x2355E34 VA: 0x2355E34
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2355EE0 Offset: 0x2355EE0 VA: 0x2355EE0
	private void <RefreshCSPeakNotify>b__20_0() { }

	// RVA: 0x2355F2C Offset: 0x2355F2C VA: 0x2355F2C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2355F34 Offset: 0x2355F34 VA: 0x2355F34
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2355F3C Offset: 0x2355F3C VA: 0x2355F3C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Refresh>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17554
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2ResidentFriendListController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2355520 Offset: 0x2355520 VA: 0x2355520
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2355F44 Offset: 0x2355F44 VA: 0x2355F44 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2355F48 Offset: 0x2355F48 VA: 0x2355F48 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2356010 Offset: 0x2356010 VA: 0x2356010 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2356018 Offset: 0x2356018 VA: 0x2356018 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2356058 Offset: 0x2356058 VA: 0x2356058 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
