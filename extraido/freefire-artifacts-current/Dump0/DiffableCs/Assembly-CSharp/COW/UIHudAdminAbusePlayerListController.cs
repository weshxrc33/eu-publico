// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbusePlayerListController : UIHudAdminAbuseSubPanelBase, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 15806
{

	// Fields
	private UIHudAdminAbusePlayerListView m_View; // 0xB0
	private UIModelAdminAbuse m_Model; // 0xB8
	private UIDetailTipsInGameController m_StatesTips; // 0xC0
	private UIHudAdminAbusePanelBuffPopOverController m_BuffPopOver; // 0xC8
	private uint m_TargetBuffRequestID; // 0xD0
	private Coroutine m_TargetBuffRequestCoroutine; // 0xD8
	private float m_TargetBuffRequestDeadline; // 0xE0
	private readonly List<PlayerListPlayerData> m_AllPlayers; // 0xE8
	private readonly List<PlayerListTeamData> m_AllTeams; // 0xF0
	private readonly List<UIHudAdminAbusePlayerListGroupController> m_GroupItems; // 0xF8
	private readonly List<UIWidget> m_GroupPaddings; // 0x100
	private const float RefreshCoolDownSeconds = 30;
	private const float AutoRefreshCoolDownSeconds = 10;
	private const string StatesTipsLocKey = "T_56_D_ADMINABUSE_TIP27";
	private Coroutine m_GroupLayoutCoroutine; // 0x108
	private Coroutine m_RefreshCoolDownCoroutine; // 0x110
	private bool m_UseGroupList; // 0x118
	private bool m_PlayerDataBuilt; // 0x119
	private float m_AutoRefreshCoolDownEndTime; // 0x11C

	// Properties
	public HMGPJFPFGNN SelectedPlayerID { get; }

	// Methods

	// RVA: 0x1AE7920 Offset: 0x1AE7920 VA: 0x1AE7920
	public HMGPJFPFGNN get_SelectedPlayerID() { }

	// RVA: 0x1AE7A2C Offset: 0x1AE7A2C VA: 0x1AE7A2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AE7AD8 Offset: 0x1AE7AD8 VA: 0x1AE7AD8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AE8000 Offset: 0x1AE8000 VA: 0x1AE8000
	private void OnObserveTargetChanged(StartObserveTargetContext ctx) { }

	// RVA: 0x1AE8628 Offset: 0x1AE8628 VA: 0x1AE8628 Slot: 56
	protected override void OnPanelShow() { }

	// RVA: 0x1AE8A9C Offset: 0x1AE8A9C VA: 0x1AE8A9C Slot: 57
	protected override void OnPanelHide() { }

	// RVA: 0x1AE8D90 Offset: 0x1AE8D90 VA: 0x1AE8D90 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1AE8F90 Offset: 0x1AE8F90 VA: 0x1AE8F90 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1AE908C Offset: 0x1AE908C VA: 0x1AE908C Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1AE88A0 Offset: 0x1AE88A0 VA: 0x1AE88A0
	private void RefreshListView() { }

	// RVA: 0x1AE9994 Offset: 0x1AE9994 VA: 0x1AE9994
	private void RebuildPlayerData() { }

	// RVA: 0x1AE9ACC Offset: 0x1AE9ACC VA: 0x1AE9ACC
	private void RequestPlayerListBuffs() { }

	[IteratorStateMachine]
	// RVA: 0x1AE891C Offset: 0x1AE891C VA: 0x1AE891C
	private IEnumerator PlayerListBuffRequestTimeout() { }

	// RVA: 0x1AE9BD0 Offset: 0x1AE9BD0 VA: 0x1AE9BD0 Slot: 60
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1AE9F44 Offset: 0x1AE9F44 VA: 0x1AE9F44 Slot: 61
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1AE97B8 Offset: 0x1AE97B8 VA: 0x1AE97B8
	public void RefreshSingleList(List<PlayerListPlayerData> players) { }

	// RVA: 0x1AE9170 Offset: 0x1AE9170 VA: 0x1AE9170
	public void RefreshGroupList(List<PlayerListTeamData> teams) { }

	[IteratorStateMachine]
	// RVA: 0x1AEA44C Offset: 0x1AEA44C VA: 0x1AEA44C
	private IEnumerator RefreshGroupLayoutNextFrame() { }

	// RVA: 0x1AE8D10 Offset: 0x1AE8D10 VA: 0x1AE8D10
	private void CancelGroupLayoutRefresh() { }

	// RVA: 0x1AE9FA4 Offset: 0x1AE9FA4 VA: 0x1AE9FA4
	private UIHudAdminAbusePlayerListGroupController GetOrCreateGroupItem(int index) { }

	// RVA: 0x1AEA520 Offset: 0x1AEA520 VA: 0x1AEA520
	public void SelectPlayer(UIHudAdminAbusePlayerListItemController item) { }

	// RVA: 0x1AE8068 Offset: 0x1AE8068 VA: 0x1AE8068
	private void SyncSelectionHighlight() { }

	// RVA: 0x1AE876C Offset: 0x1AE876C VA: 0x1AE876C
	private void RefreshPlayerListData() { }

	// RVA: 0x1AEAC48 Offset: 0x1AEAC48 VA: 0x1AEAC48
	private void OnRefreshBtnClick() { }

	// RVA: 0x1AE89C4 Offset: 0x1AE89C4 VA: 0x1AE89C4
	private void RestartRefreshCoolDown() { }

	[IteratorStateMachine]
	// RVA: 0x1AEAE00 Offset: 0x1AEAE00 VA: 0x1AEAE00
	private IEnumerator RefreshCoolDownRoutine() { }

	// RVA: 0x1AEAD70 Offset: 0x1AEAD70 VA: 0x1AEAD70
	private void UpdateRefreshState(bool inCD) { }

	// RVA: 0x1AEAED4 Offset: 0x1AEAED4 VA: 0x1AEAED4
	private void OnNormalOBBtnClick() { }

	// RVA: 0x1AEB1EC Offset: 0x1AEB1EC VA: 0x1AEB1EC
	private void OnFreeOBBtnClick() { }

	// RVA: 0x1AEAF30 Offset: 0x1AEAF30 VA: 0x1AEAF30
	private void SwitchObserverCamMode(GDKBIHNOKBH.PJCJHAFNOIP mode) { }

	// RVA: 0x1AEB248 Offset: 0x1AEB248 VA: 0x1AEB248
	private void OnObserverCamModeChanged(bool isFree) { }

	// RVA: 0x1AE83C0 Offset: 0x1AE83C0 VA: 0x1AE83C0
	private void RefreshPerspectiveSwitch() { }

	// RVA: 0x1AEB2A8 Offset: 0x1AEB2A8 VA: 0x1AEB2A8
	public void ShowBuffTips(HMGPJFPFGNN playerID, Vector3 position) { }

	// RVA: 0x1AEB5F0 Offset: 0x1AEB5F0 VA: 0x1AEB5F0
	private void OnStatesTipsBtnClick() { }

	// RVA: 0x1AE8BA0 Offset: 0x1AE8BA0 VA: 0x1AE8BA0
	private void CloseStatesTips() { }

	// RVA: 0x1AEB9B4 Offset: 0x1AEB9B4 VA: 0x1AEB9B4
	public void .ctor() { }

	// RVA: 0x1AEBB3C Offset: 0x1AEBB3C VA: 0x1AEBB3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AEBB44 Offset: 0x1AEBB44 VA: 0x1AEBB44
	public void <>iFixBaseProxy_OnPanelShow() { }

	// RVA: 0x1AEBB4C Offset: 0x1AEBB4C VA: 0x1AEBB4C
	public void <>iFixBaseProxy_OnPanelHide() { }

	// RVA: 0x1AEBB54 Offset: 0x1AEBB54 VA: 0x1AEBB54
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayerListBuffRequestTimeout>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15803
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbusePlayerListController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1AE9BA4 Offset: 0x1AE9BA4 VA: 0x1AE9BA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AEBB5C Offset: 0x1AEBB5C VA: 0x1AEBB5C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AEBB60 Offset: 0x1AEBB60 VA: 0x1AEBB60 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1AEBC9C Offset: 0x1AEBC9C VA: 0x1AEBC9C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AEBCA4 Offset: 0x1AEBCA4 VA: 0x1AEBCA4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AEBCE4 Offset: 0x1AEBCE4 VA: 0x1AEBCE4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshCoolDownRoutine>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15804
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbusePlayerListController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1AEAEA8 Offset: 0x1AEAEA8 VA: 0x1AEAEA8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AEBCEC Offset: 0x1AEBCEC VA: 0x1AEBCEC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AEBCF0 Offset: 0x1AEBCF0 VA: 0x1AEBCF0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1AEBEA4 Offset: 0x1AEBEA4 VA: 0x1AEBEA4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AEBEAC Offset: 0x1AEBEAC VA: 0x1AEBEAC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AEBEEC Offset: 0x1AEBEEC VA: 0x1AEBEEC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshGroupLayoutNextFrame>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15805
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbusePlayerListController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1AEA4F4 Offset: 0x1AEA4F4 VA: 0x1AEA4F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AEBEF4 Offset: 0x1AEBEF4 VA: 0x1AEBEF4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AEBEF8 Offset: 0x1AEBEF8 VA: 0x1AEBEF8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1AEC098 Offset: 0x1AEC098 VA: 0x1AEC098 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AEC0A0 Offset: 0x1AEC0A0 VA: 0x1AEC0A0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AEC0E0 Offset: 0x1AEC0E0 VA: 0x1AEC0E0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
