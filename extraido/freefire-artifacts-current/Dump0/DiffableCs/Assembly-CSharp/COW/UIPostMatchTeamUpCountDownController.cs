// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPostMatchTeamUpCountDownController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23015
{

	// Fields
	private UIPostMatchTeamUpCountDownView m_View; // 0xB0
	private GameObject m_CountDownUIFXPrefab; // 0xB8
	private List<UIPostMatchTeamUpCountDownController.PlayerData> m_SortedAllPlayers; // 0xC0
	private UIGroupWaitingDropItem m_DragDropItem; // 0xC8
	private UIModelGroup m_groupModel; // 0xD0
	private ulong m_CurrentPlayerId; // 0xD8
	private Coroutine m_CountDownCoroutine; // 0xE0
	private bool m_HasOpenDetail; // 0xE8
	private UIPostMatchTeammatePanelController m_PostMatchTeammatePanelController; // 0xF0
	private List<UIPostMatchTeammateItemController> m_UIPostMatchTeammateItemCtrls; // 0xF8
	private List<GameObject> m_CopySilders; // 0x100
	private float m_EmergencyEffect; // 0x108

	// Methods

	// RVA: 0x3D7226C Offset: 0x3D7226C VA: 0x3D7226C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D72320 Offset: 0x3D72320 VA: 0x3D72320 Slot: 26
	protected override void OnUIInit() { }

	[IteratorStateMachine]
	// RVA: 0x3D728A4 Offset: 0x3D728A4 VA: 0x3D728A4
	private IEnumerator DelayInitTeammateItemsAndCountDown() { }

	// RVA: 0x3D72980 Offset: 0x3D72980 VA: 0x3D72980
	public void ShowReturnBtn() { }

	// RVA: 0x3D72A54 Offset: 0x3D72A54 VA: 0x3D72A54 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3D73244 Offset: 0x3D73244 VA: 0x3D73244
	public void InitCountDown() { }

	// RVA: 0x3D73078 Offset: 0x3D73078 VA: 0x3D73078
	public void UpdateCountDown() { }

	// RVA: 0x3D73330 Offset: 0x3D73330 VA: 0x3D73330
	private void StartCountDownUpdate() { }

	// RVA: 0x3D73410 Offset: 0x3D73410 VA: 0x3D73410
	private void StopCountDownUpdate() { }

	[IteratorStateMachine]
	// RVA: 0x3D7349C Offset: 0x3D7349C VA: 0x3D7349C
	private IEnumerator CountDownUpdateCoroutine() { }

	// RVA: 0x3D72AFC Offset: 0x3D72AFC VA: 0x3D72AFC
	public void UpdateTeammateItems() { }

	// RVA: 0x3D737C4 Offset: 0x3D737C4 VA: 0x3D737C4
	public void InitDrag() { }

	// RVA: 0x3D73980 Offset: 0x3D73980 VA: 0x3D73980
	public bool IsDragging() { }

	// RVA: 0x3D738F4 Offset: 0x3D738F4 VA: 0x3D738F4
	private Vector2 GetBound() { }

	// RVA: 0x3D73A58 Offset: 0x3D73A58 VA: 0x3D73A58
	public void SelectTeammateItem(int index) { }

	// RVA: 0x3D73ABC Offset: 0x3D73ABC VA: 0x3D73ABC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D73B20 Offset: 0x3D73B20 VA: 0x3D73B20 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D73B84 Offset: 0x3D73B84 VA: 0x3D73B84 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D73C58 Offset: 0x3D73C58 VA: 0x3D73C58
	public void SetViewData() { }

	// RVA: 0x3D727D8 Offset: 0x3D727D8 VA: 0x3D727D8
	private void RefreshDetailUI() { }

	// RVA: 0x3D73CB4 Offset: 0x3D73CB4 VA: 0x3D73CB4
	private void OnOtherCancelBtnClick() { }

	// RVA: 0x3D73D74 Offset: 0x3D73D74 VA: 0x3D73D74
	private void OnSwitchToQuickMatchMode() { }

	// RVA: 0x3D73DD8 Offset: 0x3D73DD8 VA: 0x3D73DD8
	private void OnOpenDetailButtonClick() { }

	// RVA: 0x3D74150 Offset: 0x3D74150 VA: 0x3D74150
	private void OnReturnBtnClick() { }

	// RVA: 0x3D7316C Offset: 0x3D7316C VA: 0x3D7316C
	private void UpdatePostMatchTeammatePanel() { }

	// RVA: 0x3D74270 Offset: 0x3D74270 VA: 0x3D74270
	public void HideDetailButton() { }

	// RVA: 0x3D74384 Offset: 0x3D74384 VA: 0x3D74384 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D74464 Offset: 0x3D74464 VA: 0x3D74464 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D73578 Offset: 0x3D73578 VA: 0x3D73578
	private List<int> GetGroupChangeIndices(List<UIPostMatchTeamUpCountDownController.PlayerData> playerDatas) { }

	// RVA: 0x3D74598 Offset: 0x3D74598 VA: 0x3D74598
	public void RefreshUI() { }

	// RVA: 0x3D745F4 Offset: 0x3D745F4 VA: 0x3D745F4
	public void .ctor() { }

	// RVA: 0x3D74760 Offset: 0x3D74760 VA: 0x3D74760
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D74768 Offset: 0x3D74768 VA: 0x3D74768
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3D74770 Offset: 0x3D74770 VA: 0x3D74770
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D74778 Offset: 0x3D74778 VA: 0x3D74778
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D74780 Offset: 0x3D74780 VA: 0x3D74780
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlayerData // TypeDefIndex: 23012
{

	// Fields
	public ulong uid; // 0x10
	public TeammateState state; // 0x18
	public ulong groupId; // 0x20

	// Methods

	// RVA: 0x3D74788 Offset: 0x3D74788 VA: 0x3D74788
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CountDownUpdateCoroutine>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23013
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPostMatchTeamUpCountDownController <>4__this; // 0x20
	private float <elapsedTime>5__2; // 0x28
	private float <totalTime>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D7354C Offset: 0x3D7354C VA: 0x3D7354C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D74790 Offset: 0x3D74790 VA: 0x3D74790 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D74794 Offset: 0x3D74794 VA: 0x3D74794 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D74A9C Offset: 0x3D74A9C VA: 0x3D74A9C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D74AA4 Offset: 0x3D74AA4 VA: 0x3D74AA4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D74AE4 Offset: 0x3D74AE4 VA: 0x3D74AE4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayInitTeammateItemsAndCountDown>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23014
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPostMatchTeamUpCountDownController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D72954 Offset: 0x3D72954 VA: 0x3D72954
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D74AEC Offset: 0x3D74AEC VA: 0x3D74AEC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D74AF0 Offset: 0x3D74AF0 VA: 0x3D74AF0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D74B78 Offset: 0x3D74B78 VA: 0x3D74B78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D74B80 Offset: 0x3D74B80 VA: 0x3D74B80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D74BC0 Offset: 0x3D74BC0 VA: 0x3D74BC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
