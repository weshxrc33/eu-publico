// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAdminAbuseGamePlayTargetSelectionController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 15777
{

	// Fields
	private UIHudAdminAbuseGamePlayTargetSelectionView m_View; // 0xF0
	private UIModelAdminAbuse m_Model; // 0xF8
	private UIDetailTipsInGameController m_StatesTips; // 0x100
	private UIHudAdminAbusePanelBuffPopOverController m_BuffPopOver; // 0x108
	private uint m_TargetBuffRequestID; // 0x110
	private Coroutine m_TargetBuffRequestCoroutine; // 0x118
	private readonly List<TargetSelectionPlayerData> m_AllPlayers; // 0x120
	private readonly List<TargetSelectionPlayerData> m_FilteredPlayers; // 0x128
	private readonly List<TargetSelectionTeamData> m_AllTeams; // 0x130
	private readonly List<UIHudAdminAbuseGamePlayTargetSelectionGroupController> m_GroupItems; // 0x138
	private const float RefreshCoolDownSeconds = 30;
	private const string StatesTipsLocKey = "T_56_D_ADMINABUSE_TIP27";
	private Action<TargetSelectionPlayerData> m_OnConfirm; // 0x140
	private TargetSelectionPlayerData m_SelectedPlayer; // 0x148
	private HMGPJFPFGNN m_PreselectPlayerID; // 0x150
	private bool m_UseGroupList; // 0x168
	private bool m_ExcludeAdmin; // 0x169
	private bool m_ExcludeKnockDown; // 0x16A
	private UIHudAdminAbuseGamePlayTargetSelectionController.ESearchBtnState m_SearchBtnState; // 0x16C
	private Coroutine m_GroupLayoutCoroutine; // 0x170
	private Coroutine m_RefreshCoolDownCoroutine; // 0x178

	// Properties
	internal HMGPJFPFGNN SelectedPlayerID { get; }

	// Methods

	// RVA: 0x1ACF0C8 Offset: 0x1ACF0C8 VA: 0x1ACF0C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1ACF174 Offset: 0x1ACF174 VA: 0x1ACF174 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1ACF854 Offset: 0x1ACF854 VA: 0x1ACF854 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1ACFB54 Offset: 0x1ACFB54 VA: 0x1ACFB54
	public void SetViewData(Action<TargetSelectionPlayerData> onConfirm, HMGPJFPFGNN preselectPlayerID, bool excludeAdmin = false, bool excludeKnockDown = false) { }

	// RVA: 0x1AD06E8 Offset: 0x1AD06E8 VA: 0x1AD06E8
	public void BoostDepthAboveAdminAbusePanel() { }

	// RVA: 0x1AD0748 Offset: 0x1AD0748 VA: 0x1AD0748
	public void RefreshSingleList(List<TargetSelectionPlayerData> players) { }

	// RVA: 0x1AD0924 Offset: 0x1AD0924 VA: 0x1AD0924
	public void RefreshGroupList(List<TargetSelectionTeamData> teams) { }

	[IteratorStateMachine]
	// RVA: 0x1AD1420 Offset: 0x1AD1420 VA: 0x1AD1420
	private IEnumerator RefreshGroupLayoutNextFrame() { }

	// RVA: 0x1ACFAD4 Offset: 0x1ACFAD4 VA: 0x1ACFAD4
	private void CancelGroupLayoutRefresh() { }

	// RVA: 0x1AD0CC4 Offset: 0x1AD0CC4 VA: 0x1AD0CC4
	private UIHudAdminAbuseGamePlayTargetSelectionGroupController GetOrCreateGroupItem(int index) { }

	// RVA: 0x1AD14F4 Offset: 0x1AD14F4 VA: 0x1AD14F4 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1AD1708 Offset: 0x1AD1708 VA: 0x1AD1708 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1ACFEF8 Offset: 0x1ACFEF8 VA: 0x1ACFEF8
	private void RebuildPlayerData() { }

	// RVA: 0x1ACFE38 Offset: 0x1ACFE38 VA: 0x1ACFE38
	private void RequestTargetSelectionBuffs() { }

	[IteratorStateMachine]
	// RVA: 0x1AD17EC Offset: 0x1AD17EC VA: 0x1AD17EC
	private IEnumerator TargetBuffRequestTimeout() { }

	// RVA: 0x1AD18C0 Offset: 0x1AD18C0 VA: 0x1AD18C0 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1AD1C28 Offset: 0x1AD1C28 VA: 0x1AD1C28 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1AD0094 Offset: 0x1AD0094 VA: 0x1AD0094
	private void RefreshListView() { }

	// RVA: 0x1AD1EA8 Offset: 0x1AD1EA8 VA: 0x1AD1EA8
	private void ValidateOrClearSelectedPlayer() { }

	// RVA: 0x1AD2A60 Offset: 0x1AD2A60 VA: 0x1AD2A60
	private void SyncSelectionHighlight() { }

	// RVA: 0x1AD2CE8 Offset: 0x1AD2CE8 VA: 0x1AD2CE8
	internal HMGPJFPFGNN get_SelectedPlayerID() { }

	// RVA: 0x1AD2D4C Offset: 0x1AD2D4C VA: 0x1AD2D4C
	private HMGPJFPFGNN GetSelectedPlayerID() { }

	// RVA: 0x1AD28D8 Offset: 0x1AD28D8 VA: 0x1AD28D8
	private void SyncGroupSelectionHighlight() { }

	// RVA: 0x1AD1C88 Offset: 0x1AD1C88 VA: 0x1AD1C88
	private void ApplyFilter(string keyword) { }

	// RVA: 0x1AD30E8 Offset: 0x1AD30E8 VA: 0x1AD30E8
	private bool IsPlayerMatchKeyword(TargetSelectionPlayerData player, string key) { }

	// RVA: 0x1AD23D0 Offset: 0x1AD23D0 VA: 0x1AD23D0
	private List<TargetSelectionTeamData> FilterTeamsByPlayers(List<TargetSelectionPlayerData> players) { }

	// RVA: 0x1AD0340 Offset: 0x1AD0340 VA: 0x1AD0340
	private void TryPreselectPlayer() { }

	// RVA: 0x1AD3250 Offset: 0x1AD3250 VA: 0x1AD3250
	private void OnSinglePlayerClicked(UIHudAdminAbuseGamePlayTargetSelectionItemController item) { }

	// RVA: 0x1AD36EC Offset: 0x1AD36EC VA: 0x1AD36EC
	private void OnGroupPlayerClicked(UIHudAdminAbuseGamePlayTargetSelectionItemController item) { }

	// RVA: 0x1AD3944 Offset: 0x1AD3944 VA: 0x1AD3944
	private void OnSinglePlayerUnselected(UIHudAdminAbuseGamePlayTargetSelectionItemController item) { }

	// RVA: 0x1AD3AF0 Offset: 0x1AD3AF0 VA: 0x1AD3AF0
	private void OnGroupPlayerUnselected(UIHudAdminAbuseGamePlayTargetSelectionItemController item) { }

	// RVA: 0x1AD34F8 Offset: 0x1AD34F8 VA: 0x1AD34F8
	private bool IsSelectedPlayer(UIHudAdminAbuseGamePlayTargetSelectionItemController item) { }

	// RVA: 0x1ACF774 Offset: 0x1ACF774 VA: 0x1ACF774
	private void UpdateConfirmState() { }

	// RVA: 0x1AD3C24 Offset: 0x1AD3C24 VA: 0x1AD3C24
	private void OnConfirmBtnClick() { }

	// RVA: 0x1AD3E80 Offset: 0x1AD3E80 VA: 0x1AD3E80
	private void OnRefreshBtnClick() { }

	// RVA: 0x1AD0610 Offset: 0x1AD0610 VA: 0x1AD0610
	private void RestartRefreshCoolDown() { }

	[IteratorStateMachine]
	// RVA: 0x1AD407C Offset: 0x1AD407C VA: 0x1AD407C
	private IEnumerator RefreshCoolDownRoutine() { }

	// RVA: 0x1AD3FEC Offset: 0x1AD3FEC VA: 0x1AD3FEC
	private void UpdateRefreshState(bool inCD) { }

	// RVA: 0x1AD4150 Offset: 0x1AD4150 VA: 0x1AD4150
	private void OnSearchBtnClick() { }

	// RVA: 0x1AD447C Offset: 0x1AD447C VA: 0x1AD447C
	private void OnSearchInputGetFocus() { }

	// RVA: 0x1AD44F0 Offset: 0x1AD44F0 VA: 0x1AD44F0
	private void OnRandomToggleChanged() { }

	// RVA: 0x1AD208C Offset: 0x1AD208C VA: 0x1AD208C
	private void PickRandomFromFiltered() { }

	// RVA: 0x1AD4730 Offset: 0x1AD4730 VA: 0x1AD4730
	public void ShowBuffTips(HMGPJFPFGNN playerID, Vector3 position) { }

	// RVA: 0x1AD547C Offset: 0x1AD547C VA: 0x1AD547C
	private void OnStatesTipsBtnClick() { }

	// RVA: 0x1ACFD24 Offset: 0x1ACFD24 VA: 0x1ACFD24
	private void ResetSearchBtnState() { }

	// RVA: 0x1AD42B4 Offset: 0x1AD42B4 VA: 0x1AD42B4
	private void SetSearchBtnState(UIHudAdminAbuseGamePlayTargetSelectionController.ESearchBtnState state) { }

	// RVA: 0x1AD57B8 Offset: 0x1AD57B8 VA: 0x1AD57B8
	public void .ctor() { }

	// RVA: 0x1AD5954 Offset: 0x1AD5954 VA: 0x1AD5954
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AD595C Offset: 0x1AD595C VA: 0x1AD595C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESearchBtnState // TypeDefIndex: 15773
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbuseGamePlayTargetSelectionController.ESearchBtnState Search = 0;
	public const UIHudAdminAbuseGamePlayTargetSelectionController.ESearchBtnState Clear = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshCoolDownRoutine>d__59 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15774
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbuseGamePlayTargetSelectionController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1AD4124 Offset: 0x1AD4124 VA: 0x1AD4124
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AD5964 Offset: 0x1AD5964 VA: 0x1AD5964 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AD5968 Offset: 0x1AD5968 VA: 0x1AD5968 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1AD5B1C Offset: 0x1AD5B1C VA: 0x1AD5B1C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AD5B24 Offset: 0x1AD5B24 VA: 0x1AD5B24 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AD5B64 Offset: 0x1AD5B64 VA: 0x1AD5B64 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshGroupLayoutNextFrame>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15775
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbuseGamePlayTargetSelectionController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1AD14C8 Offset: 0x1AD14C8 VA: 0x1AD14C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AD5B6C Offset: 0x1AD5B6C VA: 0x1AD5B6C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AD5B70 Offset: 0x1AD5B70 VA: 0x1AD5B70 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1AD5D38 Offset: 0x1AD5D38 VA: 0x1AD5D38 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AD5D40 Offset: 0x1AD5D40 VA: 0x1AD5D40 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AD5D80 Offset: 0x1AD5D80 VA: 0x1AD5D80 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TargetBuffRequestTimeout>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15776
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbuseGamePlayTargetSelectionController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1AD1894 Offset: 0x1AD1894 VA: 0x1AD1894
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AD5D88 Offset: 0x1AD5D88 VA: 0x1AD5D88 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AD5D8C Offset: 0x1AD5D8C VA: 0x1AD5D8C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1AD5EB4 Offset: 0x1AD5EB4 VA: 0x1AD5EB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AD5EBC Offset: 0x1AD5EBC VA: 0x1AD5EBC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AD5EFC Offset: 0x1AD5EFC VA: 0x1AD5EFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
