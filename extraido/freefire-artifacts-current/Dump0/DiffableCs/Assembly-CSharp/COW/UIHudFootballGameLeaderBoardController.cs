// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFootballGameLeaderBoardController : UIHUDFootballGameLeaderBoardBaseController<UIHudFootballGameLeaderBoardItemController> // TypeDefIndex: 14502
{

	// Fields
	private bool m_IsChildOfMatchResult; // 0xE9
	private Queue<UIHudFootballGameLeaderBoardController.PlayerHandleInfo> m_PlayerHandleInfos; // 0xF0

	// Methods

	// RVA: 0x163B764 Offset: 0x163B764 VA: 0x163B764
	public static ResourceID GetResourceID() { }

	// RVA: 0x163B808 Offset: 0x163B808 VA: 0x163B808 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x163B8B4 Offset: 0x163B8B4 VA: 0x163B8B4 Slot: 59
	public override void SetInfoTitlesByInfoType() { }

	// RVA: 0x163B9B4 Offset: 0x163B9B4 VA: 0x163B9B4 Slot: 58
	protected override void SetInfoTypeList() { }

	// RVA: 0x163BB24 Offset: 0x163BB24 VA: 0x163BB24 Slot: 60
	protected override void SetSortingTypes() { }

	// RVA: 0x163BBC4 Offset: 0x163BBC4 VA: 0x163BBC4 Slot: 56
	public override void RegisterUIEvent() { }

	// RVA: 0x163BE48 Offset: 0x163BE48 VA: 0x163BE48 Slot: 62
	protected override bool IsPlayerExist(HMGPJFPFGNN playerID) { }

	// RVA: 0x163C038 Offset: 0x163C038 VA: 0x163C038 Slot: 63
	public override void OnAddPlayer(GEvent param) { }

	// RVA: 0x163C1FC Offset: 0x163C1FC VA: 0x163C1FC Slot: 64
	protected override void OnPlayerAdded(UIHudFootballGameLeaderBoardItemController itemCtrl) { }

	// RVA: 0x163C380 Offset: 0x163C380 VA: 0x163C380
	private void OnPlayerTeamChange(uint id, int value1) { }

	// RVA: 0x163C94C Offset: 0x163C94C VA: 0x163C94C
	private void ShowLeaderBoard() { }

	// RVA: 0x163C9D0 Offset: 0x163C9D0 VA: 0x163C9D0
	public void SetChildOfMatchResult() { }

	// RVA: 0x163C6FC Offset: 0x163C6FC VA: 0x163C6FC
	private bool IsFightingPhase() { }

	// RVA: 0x163CB58 Offset: 0x163CB58 VA: 0x163CB58
	private void HandleDelayedPlayerAddQuit() { }

	// RVA: 0x163CD1C Offset: 0x163CD1C VA: 0x163CD1C
	private void RemoveDeletedPlayers() { }

	// RVA: 0x163D58C Offset: 0x163D58C VA: 0x163D58C
	private void OnPhaseChange(UihudFootballgamePhasechangeContext ctx) { }

	// RVA: 0x163D638 Offset: 0x163D638 VA: 0x163D638
	public void .ctor() { }

	// RVA: 0x163D6E0 Offset: 0x163D6E0 VA: 0x163D6E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x163D6E4 Offset: 0x163D6E4 VA: 0x163D6E4
	public void <>iFixBaseProxy_SetInfoTitlesByInfoType() { }

	// RVA: 0x163D6E8 Offset: 0x163D6E8 VA: 0x163D6E8
	public void <>iFixBaseProxy_SetInfoTypeList() { }

	// RVA: 0x163D6EC Offset: 0x163D6EC VA: 0x163D6EC
	public void <>iFixBaseProxy_SetSortingTypes() { }

	// RVA: 0x163D6F0 Offset: 0x163D6F0 VA: 0x163D6F0
	public void <>iFixBaseProxy_RegisterUIEvent() { }

	// RVA: 0x163D6F4 Offset: 0x163D6F4 VA: 0x163D6F4
	public bool <>iFixBaseProxy_IsPlayerExist(HMGPJFPFGNN P0) { }

	// RVA: 0x163D724 Offset: 0x163D724 VA: 0x163D724
	public void <>iFixBaseProxy_OnAddPlayer(GEvent P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPlayerHandleType // TypeDefIndex: 14499
{

	// Fields
	public int value__; // 0x0
	public const UIHudFootballGameLeaderBoardController.EPlayerHandleType Add = 0;
	public const UIHudFootballGameLeaderBoardController.EPlayerHandleType Quit = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PlayerHandleInfo // TypeDefIndex: 14500
{

	// Fields
	public HMGPJFPFGNN PID; // 0x10
	public UIHudFootballGameLeaderBoardController.EPlayerHandleType HandleType; // 0x28

	// Methods

	// RVA: 0x163C944 Offset: 0x163C944 VA: 0x163C944
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14501
{

	// Fields
	public static readonly UIHudFootballGameLeaderBoardController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__15_0; // 0x8

	// Methods

	// RVA: 0x163D728 Offset: 0x163D728 VA: 0x163D728
	private static void .cctor() { }

	// RVA: 0x163D78C Offset: 0x163D78C VA: 0x163D78C
	public void .ctor() { }

	// RVA: 0x163D794 Offset: 0x163D794 VA: 0x163D794
	internal void <SetChildOfMatchResult>b__15_0() { }
}
