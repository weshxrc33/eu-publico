// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCMatchMakingManager : SingletonModule<UGCMatchMakingManager> // TypeDefIndex: 33444
{

	// Fields
	private UGCMatchMakingManager.UGCMatchMakingState m_State; // 0x14
	private UGCMatchMakingManager.UGCMatchMakingResult m_Result; // 0x18
	private bool m_IsInGameMatchMaking; // 0x1C
	private bool m_LeaveGroupFailed; // 0x1D
	private UIHUDUGC_MatchMakingWaitingController m_MatchMakingHud; // 0x20
	private UIInGameScene m_InGameScene; // 0x28
	private int m_PanelDepth; // 0x30
	private SceneEditSlotInfo m_CurrentSlotInfo; // 0x38
	private string m_CurrentWorkshopCode; // 0x40
	private WeakReference m_WorkshopUpdateReturnGame; // 0x48
	private bool m_WorkshopMatchmakingCancelled; // 0x50
	private ulong m_WorkshopCancellationAccountId; // 0x58
	private Action m_PlayerQuitCallback; // 0x60
	private bool m_ShowMsgWhenCancel; // 0x68
	private bool m_RestartMsgActivated; // 0x69
	public string LastGameShareCode; // 0x70
	public ulong LastGameMatchId; // 0x78
	private Dictionary<ulong, Player> m_CachedDeadPlayer; // 0x80

	// Properties
	private bool IsMatchMaking { get; }
	public bool IsInGameMatchMaking { get; }
	public bool IsReturningToLobbyForWorkshopUpdate { get; }
	private bool HasWorkshopMatchmakingCancellation { get; }
	public bool ShowMsgWhenCancel { get; }

	// Methods

	// RVA: 0x5953AEC Offset: 0x5953AEC VA: 0x5953AEC
	private bool NextState(UGCMatchMakingManager.UGCMatchMakingState nextState) { }

	// RVA: 0x5953B6C Offset: 0x5953B6C VA: 0x5953B6C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x5953BC8 Offset: 0x5953BC8 VA: 0x5953BC8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x5953C34 Offset: 0x5953C34 VA: 0x5953C34
	private bool get_IsMatchMaking() { }

	// RVA: 0x5953518 Offset: 0x5953518 VA: 0x5953518
	public bool get_IsInGameMatchMaking() { }

	// RVA: 0x594F184 Offset: 0x594F184 VA: 0x594F184
	public bool get_IsReturningToLobbyForWorkshopUpdate() { }

	// RVA: 0x594E658 Offset: 0x594E658 VA: 0x594E658
	internal static bool IsSameWorkshopCode(string first, string second) { }

	// RVA: 0x5953D00 Offset: 0x5953D00 VA: 0x5953D00
	private bool get_HasWorkshopMatchmakingCancellation() { }

	// RVA: 0x5953DD4 Offset: 0x5953DD4 VA: 0x5953DD4
	public bool ShouldIgnoreWorkshopMatchSuccess(bool isReconnection) { }

	// RVA: 0x594F27C Offset: 0x594F27C VA: 0x594F27C
	public void BeginNewInGameMatchmaking() { }

	// RVA: 0x5953E48 Offset: 0x5953E48 VA: 0x5953E48
	public void OnLobbyRequestSent(EProtocol.Proto channel, uint command, object request) { }

	// RVA: 0x5954120 Offset: 0x5954120 VA: 0x5954120
	public bool TryHandleWorkshopVersionUpdate(string workshopCode) { }

	// RVA: 0x595361C Offset: 0x595361C VA: 0x595361C
	public void ReturnToLobbyForWorkshopUpdate() { }

	// RVA: 0x5954A0C Offset: 0x5954A0C VA: 0x5954A0C
	public bool CanMatchmaking(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x5954B7C Offset: 0x5954B7C VA: 0x5954B7C
	public bool get_ShowMsgWhenCancel() { }

	// RVA: 0x5954BD4 Offset: 0x5954BD4 VA: 0x5954BD4
	private void RequestSlotInfo(Action<SceneEditSlotInfo> callback) { }

	// RVA: 0x5954FC8 Offset: 0x5954FC8 VA: 0x5954FC8
	private void OnSlotInfoReady(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x59552DC Offset: 0x59552DC VA: 0x59552DC
	public void RequestStartInGameMatchMaking(string workshopCode, bool showMsgWhenCancel) { }

	// RVA: 0x5955A3C Offset: 0x5955A3C VA: 0x5955A3C
	public void RequestRestartInGameMatchMaking(bool changeTarget = false, string workshopCode = "") { }

	// RVA: 0x5955670 Offset: 0x5955670 VA: 0x5955670
	private void RequestLeaveGroup() { }

	[IDTag(1)]
	// RVA: 0x5955ED0 Offset: 0x5955ED0 VA: 0x5955ED0
	private void OnLeaveGroup(GroupDismissNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x5955F94 Offset: 0x5955F94 VA: 0x5955F94
	private void OnLeaveGroup(GroupLeaveNtfContext ctx) { }

	// RVA: 0x595609C Offset: 0x595609C VA: 0x595609C
	public void OnLeaveGroupFailed() { }

	// RVA: 0x5956104 Offset: 0x5956104 VA: 0x5956104
	private void OnGroupError() { }

	// RVA: 0x5955CE0 Offset: 0x5955CE0 VA: 0x5955CE0
	private void RequestLeaveRoom() { }

	// RVA: 0x5956190 Offset: 0x5956190 VA: 0x5956190
	public void OnLeaveRoom() { }

	// RVA: 0x5956268 Offset: 0x5956268 VA: 0x5956268
	public void OnStartInGameMatchMaking() { }

	// RVA: 0x5956594 Offset: 0x5956594 VA: 0x5956594
	public void OnEndInGameMatchMaking() { }

	// RVA: 0x59568A4 Offset: 0x59568A4 VA: 0x59568A4
	public void HandleInGameMatchMakingFailed(bool showOptionMsg) { }

	// RVA: 0x595697C Offset: 0x595697C VA: 0x595697C
	public void SetMatchMakingResult(bool isSucceed) { }

	// RVA: 0x595667C Offset: 0x595667C VA: 0x595667C
	public void ShowMsgOrEndMatchMaking() { }

	// RVA: 0x59544B8 Offset: 0x59544B8 VA: 0x59544B8
	public void StopInGameMatchMaking(bool returnToLobby = true) { }

	// RVA: 0x59569F8 Offset: 0x59569F8 VA: 0x59569F8
	public void CacheDeadPlayer(object player) { }

	// RVA: 0x5956C10 Offset: 0x5956C10 VA: 0x5956C10
	public void ClearCachedDeadPlayer() { }

	// RVA: 0x5956CA0 Offset: 0x5956CA0 VA: 0x5956CA0
	public void Hide3PForInGameMatchMaking(uint playerId) { }

	// RVA: 0x59543AC Offset: 0x59543AC VA: 0x59543AC
	public void NotifyGSMatchmakingFinished() { }

	// RVA: 0x5956E00 Offset: 0x5956E00 VA: 0x5956E00
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x5956EB0 Offset: 0x5956EB0 VA: 0x5956EB0
	private void <ShowMsgOrEndMatchMaking>b__54_0() { }

	[CompilerGenerated]
	// RVA: 0x5956F24 Offset: 0x5956F24 VA: 0x5956F24
	private void <ShowMsgOrEndMatchMaking>b__54_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UGCMatchMakingState // TypeDefIndex: 33440
{

	// Fields
	public int value__; // 0x0
	public const UGCMatchMakingManager.UGCMatchMakingState NotReady = 0;
	public const UGCMatchMakingManager.UGCMatchMakingState LeaveGroup = 1;
	public const UGCMatchMakingManager.UGCMatchMakingState LeaveRoom = 2;
	public const UGCMatchMakingManager.UGCMatchMakingState RequestSlotInfo = 3;
	public const UGCMatchMakingManager.UGCMatchMakingState Matchmaking = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UGCMatchMakingResult // TypeDefIndex: 33441
{

	// Fields
	public int value__; // 0x0
	public const UGCMatchMakingManager.UGCMatchMakingResult NotFinished = 0;
	public const UGCMatchMakingManager.UGCMatchMakingResult Succeed = 1;
	public const UGCMatchMakingManager.UGCMatchMakingResult Failed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33442
{

	// Fields
	public static readonly UGCMatchMakingManager.<>c <>9; // 0x0
	public static Func<uint, bool> <>9__36_0; // 0x8

	// Methods

	// RVA: 0x5956F30 Offset: 0x5956F30 VA: 0x5956F30
	private static void .cctor() { }

	// RVA: 0x5956F94 Offset: 0x5956F94 VA: 0x5956F94
	public void .ctor() { }

	// RVA: 0x5956F9C Offset: 0x5956F9C VA: 0x5956F9C
	internal bool <CanMatchmaking>b__36_0(uint ruleTag) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 33443
{

	// Fields
	public UGCMatchMakingManager <>4__this; // 0x10
	public Action<SceneEditSlotInfo> callback; // 0x18

	// Methods

	// RVA: 0x5954FC0 Offset: 0x5954FC0 VA: 0x5954FC0
	public void .ctor() { }

	// RVA: 0x5956FA8 Offset: 0x5956FA8 VA: 0x5956FA8
	internal void <RequestSlotInfo>b__0(HttpErrorCode errorCode, object res) { }
}
