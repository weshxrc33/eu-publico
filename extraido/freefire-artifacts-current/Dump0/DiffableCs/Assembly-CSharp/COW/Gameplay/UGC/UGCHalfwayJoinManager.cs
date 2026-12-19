// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHalfwayJoinManager : SingletonModule<UGCHalfwayJoinManager> // TypeDefIndex: 33433
{

	// Fields
	private UGCHalfwayJoinManager.UGCHalfwayJoinState m_State; // 0x14
	private UGCHalfwayJoinManager.HalfwayJoinArgs m_PendingArgs; // 0x18
	private bool m_NeedSecondCheckLeave; // 0x20
	private bool m_NeedCode; // 0x21
	private UIModelSceneEdit m_SceneEditModel; // 0x28
	private SceneEditSlotInfo m_SlotInfo; // 0x30
	private UGCSimpleDownloadTask m_ResDownloadTask; // 0x38
	private float m_Needdownloadsize; // 0x40
	private Action m_OnLeaveChainComplete; // 0x48
	private int m_GameDataUrlRetryCount; // 0x50
	private uint m_RoomCheckTimeout; // 0x54

	// Properties
	public bool IsInHalfwayJoin { get; }
	public bool IsCurrentRoomHalfwayJoinEnabled { get; }
	public bool IsCurrentRoomFull { get; }

	// Methods

	// RVA: 0x594711C Offset: 0x594711C VA: 0x594711C
	public bool get_IsInHalfwayJoin() { }

	// RVA: 0x5947184 Offset: 0x5947184 VA: 0x5947184
	public bool get_IsCurrentRoomHalfwayJoinEnabled() { }

	// RVA: 0x59473E0 Offset: 0x59473E0 VA: 0x59473E0
	public bool get_IsCurrentRoomFull() { }

	// RVA: 0x5947678 Offset: 0x5947678 VA: 0x5947678 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x59476D4 Offset: 0x59476D4 VA: 0x59476D4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x5947988 Offset: 0x5947988 VA: 0x5947988
	private bool CanStart() { }

	// RVA: 0x5947A90 Offset: 0x5947A90 VA: 0x5947A90
	public void RequestInvite(ulong inviteeAccountId) { }

	// RVA: 0x5947F78 Offset: 0x5947F78 VA: 0x5947F78
	public void StartJoinFromLobby(FriendAccountInfo friend) { }

	// RVA: 0x5948510 Offset: 0x5948510 VA: 0x5948510
	public void StartJoinFromInvite(RoomWorkshopFriendGameInviteNtf ntf) { }

	// RVA: 0x59481F8 Offset: 0x59481F8 VA: 0x59481F8
	private void RequestRoomCheck() { }

	// RVA: 0x59486FC Offset: 0x59486FC VA: 0x59486FC
	private void CancelRoomCheckTimeout() { }

	// RVA: 0x59487B0 Offset: 0x59487B0 VA: 0x59487B0
	public void OnCheckNtf(RoomWorkshopFriendGameJoinCheckNtf ntf) { }

	// RVA: 0x59488A4 Offset: 0x59488A4 VA: 0x59488A4
	private void RequestSlotInfoThenProceed() { }

	// RVA: 0x5948A44 Offset: 0x5948A44 VA: 0x5948A44
	private void OnSlotInfoReady(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x5948B58 Offset: 0x5948B58 VA: 0x5948B58
	private void PrepareMultiMapResInfo() { }

	// RVA: 0x59492BC Offset: 0x59492BC VA: 0x59492BC
	private void RequestGameDataUrl() { }

	// RVA: 0x5948D18 Offset: 0x5948D18 VA: 0x5948D18
	private void ProceedAfterResInfoReady() { }

	// RVA: 0x594A280 Offset: 0x594A280 VA: 0x594A280
	public bool TryHandleWorkshopVersionError(uint errCode) { }

	// RVA: 0x594A59C Offset: 0x594A59C VA: 0x594A59C
	public void OnHalfwayJoinError(uint errCode) { }

	// RVA: 0x594A7E4 Offset: 0x594A7E4 VA: 0x594A7E4
	private string GetErrCodeLocKey(uint errCode) { }

	// RVA: 0x594A904 Offset: 0x594A904 VA: 0x594A904
	private void StartLeave() { }

	// RVA: 0x594A9D8 Offset: 0x594A9D8 VA: 0x594A9D8
	private void RunLeaveChain() { }

	// RVA: 0x594AE64 Offset: 0x594AE64 VA: 0x594AE64
	private void OnLeaveGroupFinished(GroupLeaveNtfContext ctx) { }

	// RVA: 0x594AC90 Offset: 0x594AC90 VA: 0x594AC90
	private void LeaveRoomIfNeeded() { }

	// RVA: 0x594B0B4 Offset: 0x594B0B4 VA: 0x594B0B4
	private void OnLeaveGroupError() { }

	// RVA: 0x594B2CC Offset: 0x594B2CC VA: 0x594B2CC
	private void OnLeavePhaseComplete() { }

	// RVA: 0x594B39C Offset: 0x594B39C VA: 0x594B39C
	private void StartDownload() { }

	// RVA: 0x594BAA4 Offset: 0x594BAA4 VA: 0x594BAA4
	private void OnDownloadRefresh(OptionalResourceFileDownloadRefreshContext ctx) { }

	// RVA: 0x594BDA4 Offset: 0x594BDA4 VA: 0x594BDA4
	private void OnDownloadFailed(OptionalResourceFileDownloadFailedContext ctx) { }

	// RVA: 0x594BBC8 Offset: 0x594BBC8 VA: 0x594BBC8
	private void UnRegisterDownloadEvents() { }

	// RVA: 0x594B700 Offset: 0x594B700 VA: 0x594B700
	private void OnDownloadPhaseComplete() { }

	// RVA: 0x594BF98 Offset: 0x594BF98 VA: 0x594BF98
	private void StartPostDownloadLeave() { }

	// RVA: 0x594BEAC Offset: 0x594BEAC VA: 0x594BEAC
	private void OnAllPhasesComplete() { }

	// RVA: 0x594C0B0 Offset: 0x594C0B0 VA: 0x594C0B0
	private void OnFinalConfirmOK() { }

	// RVA: 0x5949C60 Offset: 0x5949C60 VA: 0x5949C60
	private void SendHalfwayJoinReq() { }

	// RVA: 0x594C378 Offset: 0x594C378 VA: 0x594C378
	private RoomWorkshopFriendGameJoinReq BuildHalfwayJoinReq() { }

	// RVA: 0x5949EE8 Offset: 0x5949EE8 VA: 0x5949EE8
	private void ShowPreConfirmDialog(string content, bool needLeave) { }

	// RVA: 0x59497A8 Offset: 0x59497A8 VA: 0x59497A8
	private string BuildPreConfirmContent(bool needDownload, bool needLeaveGroup, bool needLeaveRoom) { }

	// RVA: 0x5949A24 Offset: 0x5949A24 VA: 0x5949A24
	private void ApplyMapDataToLobbyUI() { }

	// RVA: 0x5949628 Offset: 0x5949628 VA: 0x5949628
	private bool NeedDownloadForWorkshop() { }

	// RVA: 0x5947E20 Offset: 0x5947E20 VA: 0x5947E20
	private void ShowTips(string locKey) { }

	// RVA: 0x5947734 Offset: 0x5947734 VA: 0x5947734
	public void ResetFlow() { }

	// RVA: 0x594C6D8 Offset: 0x594C6D8 VA: 0x594C6D8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x594C730 Offset: 0x594C730 VA: 0x594C730
	private void <PrepareMultiMapResInfo>b__30_0(bool success) { }

	[CompilerGenerated]
	// RVA: 0x594C948 Offset: 0x594C948 VA: 0x594C948
	private void <RequestGameDataUrl>b__31_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x594CD58 Offset: 0x594CD58 VA: 0x594CD58
	private void <RequestGameDataUrl>b__31_1(byte[] gameDataBytes) { }

	[CompilerGenerated]
	// RVA: 0x594CE64 Offset: 0x594CE64 VA: 0x594CE64
	private void <ProceedAfterResInfoReady>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x594CE68 Offset: 0x594CE68 VA: 0x594CE68
	private void <OnFinalConfirmOK>b__49_0(string code, string group, string groupAbbr) { }

	[CompilerGenerated]
	// RVA: 0x594CEC4 Offset: 0x594CEC4 VA: 0x594CEC4
	private void <ShowPreConfirmDialog>b__52_0() { }

	[CompilerGenerated]
	// RVA: 0x594CEC8 Offset: 0x594CEC8 VA: 0x594CEC8
	private void <ShowPreConfirmDialog>b__52_1() { }

	[CompilerGenerated]
	// RVA: 0x594CECC Offset: 0x594CECC VA: 0x594CECC
	private void <ShowPreConfirmDialog>b__52_2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UGCHalfwayJoinState // TypeDefIndex: 33428
{

	// Fields
	public int value__; // 0x0
	public const UGCHalfwayJoinManager.UGCHalfwayJoinState Idle = 0;
	public const UGCHalfwayJoinManager.UGCHalfwayJoinState WaitingCheck = 1;
	public const UGCHalfwayJoinManager.UGCHalfwayJoinState WaitingSlotInfo = 2;
	public const UGCHalfwayJoinManager.UGCHalfwayJoinState WaitingPreConfirm = 3;
	public const UGCHalfwayJoinManager.UGCHalfwayJoinState WaitingLeave = 4;
	public const UGCHalfwayJoinManager.UGCHalfwayJoinState WaitingDownload = 5;
	public const UGCHalfwayJoinManager.UGCHalfwayJoinState Prepared = 6;
	public const UGCHalfwayJoinManager.UGCHalfwayJoinState WaitingPassword = 7;
	public const UGCHalfwayJoinManager.UGCHalfwayJoinState WaitingJoinResp = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HalfwayJoinArgs // TypeDefIndex: 33429
{

	// Fields
	public ulong target_room_id; // 0x10
	public ulong target_account_id; // 0x18
	public string code; // 0x20
	public bool from_invite; // 0x28
	public ulong inviter_account_id; // 0x30
	public string workshop_code; // 0x38
	public string workshop_name; // 0x40
	public uint map_id; // 0x48
	public uint game_mode; // 0x4C

	// Methods

	// RVA: 0x594CED0 Offset: 0x594CED0 VA: 0x594CED0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 33430
{

	// Fields
	public UGCHalfwayJoinManager.HalfwayJoinArgs args; // 0x10
	public UGCHalfwayJoinManager <>4__this; // 0x18
	public UGCHalfwayJoinManager.UGCHalfwayJoinState state; // 0x20

	// Methods

	// RVA: 0x594CED8 Offset: 0x594CED8 VA: 0x594CED8
	public void .ctor() { }

	// RVA: 0x594CEE0 Offset: 0x594CEE0 VA: 0x594CEE0
	internal void <RequestRoomCheck>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 33431
{

	// Fields
	public UGCHalfwayJoinManager <>4__this; // 0x10
	public UIModelSceneEdit modelSceneEdit; // 0x18

	// Methods

	// RVA: 0x594D024 Offset: 0x594D024 VA: 0x594D024
	public void .ctor() { }

	// RVA: 0x594D02C Offset: 0x594D02C VA: 0x594D02C
	internal void <RequestSlotInfoThenProceed>b__0(bool success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 33432
{

	// Fields
	public UGCHalfwayJoinManager <>4__this; // 0x10
	public UICommonCountDownBoxController ctrl; // 0x18

	// Methods

	// RVA: 0x594D11C Offset: 0x594D11C VA: 0x594D11C
	public void .ctor() { }

	// RVA: 0x594D124 Offset: 0x594D124 VA: 0x594D124
	internal void <OnDownloadPhaseComplete>b__0() { }

	// RVA: 0x594D178 Offset: 0x594D178 VA: 0x594D178
	internal void <OnDownloadPhaseComplete>b__1() { }
}
