// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCInGameMatchMakingManager // TypeDefIndex: 33439
{

	// Fields
	private string m_MapCode; // 0x10
	private int m_RequestRetryCount; // 0x18
	private byte[] m_GameDataBytes; // 0x20
	private SceneEditSlotInfo m_Info; // 0x28
	private UGCSimpleDownloadTask m_ResDownloadTask; // 0x30
	private EventLogger.EventTypeUGCLoadingResDownload m_ResDownloadLogInfo; // 0x38
	private const int ServerMatchmakingPhase_Preparing = 0;
	private const int ServerMatchmakingPhase_Matchmaking = 1;
	private int m_playerNum; // 0x40
	private int m_lastMatchmakingPlayerNum; // 0x44
	private bool m_ResumeToMatchmaking; // 0x48
	private UIModelSceneEdit m_UIModelSceneEdit; // 0x50
	private UGCInGameMatchMakingManager.UGCInGameMatchMakingState m_State; // 0x58
	private uint m_WorkshopVersionCheckToken; // 0x5C
	private bool m_CheckingWorkshopVersionAfterCancel; // 0x60
	private long m_CompletedResourceVersion; // 0x68
	private const string ResourceContextKey = "UGCMatchmakingResourceContext";
	private const string ResourceVersionKey = "UGCMatchmakingResourceVersion";
	private UIHUDUGC_CrossMapMatchmakingController m_CrossMapMatchmakingController; // 0x70

	// Properties
	private string ResourceVersionContext { get; }
	public bool IsActive { get; }
	public bool IsInProgress { get; }
	private UIHUDUGC_CrossMapMatchmakingController CrossMapMatchmakingController { get; }
	public UGCInGameMatchMakingManager.UGCInGameMatchMakingState CurState { get; set; }

	// Methods

	// RVA: 0x594E0E8 Offset: 0x594E0E8 VA: 0x594E0E8
	private string get_ResourceVersionContext() { }

	// RVA: 0x594E2EC Offset: 0x594E2EC VA: 0x594E2EC
	private void SaveCompletedResourceVersion() { }

	// RVA: 0x594E448 Offset: 0x594E448 VA: 0x594E448
	private void ClearCompletedResourceVersion() { }

	// RVA: 0x594E528 Offset: 0x594E528 VA: 0x594E528
	public bool get_IsActive() { }

	// RVA: 0x594E5A4 Offset: 0x594E5A4 VA: 0x594E5A4
	public bool IsMatchingWorkshopCode(string workshopCode) { }

	// RVA: 0x594E718 Offset: 0x594E718 VA: 0x594E718
	public bool get_IsInProgress() { }

	// RVA: 0x594E77C Offset: 0x594E77C VA: 0x594E77C
	private UIHUDUGC_CrossMapMatchmakingController get_CrossMapMatchmakingController() { }

	// RVA: 0x594EA88 Offset: 0x594EA88 VA: 0x594EA88
	public UGCInGameMatchMakingManager.UGCInGameMatchMakingState get_CurState() { }

	// RVA: 0x594EAE8 Offset: 0x594EAE8 VA: 0x594EAE8
	public void set_CurState(UGCInGameMatchMakingManager.UGCInGameMatchMakingState value) { }

	// RVA: 0x594EC20 Offset: 0x594EC20 VA: 0x594EC20
	public void Init(string mapCode, int playerNum, int resumePhase = 0) { }

	// RVA: 0x594F2E0 Offset: 0x594F2E0 VA: 0x594F2E0
	public void OnDestroy() { }

	// RVA: 0x594F4A0 Offset: 0x594F4A0 VA: 0x594F4A0
	private void OnCtrlCancelClick() { }

	// RVA: 0x594EB4C Offset: 0x594EB4C VA: 0x594EB4C
	public void UpdateMatchMakingState() { }

	// RVA: 0x594F8F4 Offset: 0x594F8F4 VA: 0x594F8F4
	private void RequestMapDetailInfo() { }

	// RVA: 0x595060C Offset: 0x595060C VA: 0x595060C
	private void OnReceiveMapDetailInfo(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x5950AC8 Offset: 0x5950AC8 VA: 0x5950AC8
	private void NotifyGSExceedPlayerNum() { }

	// RVA: 0x594FA30 Offset: 0x594FA30 VA: 0x594FA30
	private void StartDownloading() { }

	// RVA: 0x5951098 Offset: 0x5951098 VA: 0x5951098
	private void NotifyFinishDownloadSuccess() { }

	// RVA: 0x5950BF0 Offset: 0x5950BF0 VA: 0x5950BF0
	private void RequestGameDataUrl() { }

	// RVA: 0x59511C0 Offset: 0x59511C0 VA: 0x59511C0
	private void HandleDownloadGameData(SceneEditSlotInfo info, byte[] gameData) { }

	// RVA: 0x59512C8 Offset: 0x59512C8 VA: 0x59512C8
	private void OnGameDataReady(SceneEditSlotInfo info, byte[] gameData) { }

	// RVA: 0x5950F84 Offset: 0x5950F84 VA: 0x5950F84
	private void DownloadResourceBySlotInfo() { }

	// RVA: 0x5951400 Offset: 0x5951400 VA: 0x5951400
	private void DownloadResourceInternal() { }

	// RVA: 0x5951F04 Offset: 0x5951F04 VA: 0x5951F04
	private void HandelDownloadConfirm(UiOptionaldownloadpopConfirmIngameContext ctx) { }

	// RVA: 0x5951AE8 Offset: 0x5951AE8 VA: 0x5951AE8
	private void HandleResDownloadRefresh(OptionalResourceFileDownloadRefreshContext ctx) { }

	// RVA: 0x5952020 Offset: 0x5952020 VA: 0x5952020
	private void HandleDownloadPopupCancel(UiOptionaldownloadpopCancelContext ctx) { }

	// RVA: 0x5952080 Offset: 0x5952080 VA: 0x5952080
	private void HandleResourceDownloadFailed(OptionalResourceFileDownloadFailedContext ctx) { }

	// RVA: 0x594F674 Offset: 0x594F674 VA: 0x594F674
	private void SendCancelResDownloadMessage() { }

	// RVA: 0x594FC3C Offset: 0x594FC3C VA: 0x594FC3C
	private void OnEnterStateDownloaded() { }

	// RVA: 0x594FDA4 Offset: 0x594FDA4 VA: 0x594FDA4
	private void OnEnterStateMatchmaking() { }

	// RVA: 0x594F7B4 Offset: 0x594F7B4 VA: 0x594F7B4
	public void HandleCancelMatchmaking() { }

	// RVA: 0x59521C8 Offset: 0x59521C8 VA: 0x59521C8
	public void CancelForWorkshopVersionUpdate() { }

	// RVA: 0x5950108 Offset: 0x5950108 VA: 0x5950108
	private void CleanProcess() { }

	// RVA: 0x59522D4 Offset: 0x59522D4 VA: 0x59522D4
	public void UpdateMatchMakingDownloadProgress(int ready, int total) { }

	// RVA: 0x59524A8 Offset: 0x59524A8 VA: 0x59524A8
	public void OnReceiveCancelMatchmaking() { }

	// RVA: 0x5952994 Offset: 0x5952994 VA: 0x5952994
	public void OnReceiveStartMatchmaking(int playerNum) { }

	// RVA: 0x5952BCC Offset: 0x5952BCC VA: 0x5952BCC
	public void OnReceiveResDownloadTimeout() { }

	// RVA: 0x5952CC4 Offset: 0x5952CC4 VA: 0x5952CC4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x5952D3C Offset: 0x5952D3C VA: 0x5952D3C
	private void <StartDownloading>b__41_0(byte[] gameDataBytes) { }

	[CompilerGenerated]
	// RVA: 0x5952D48 Offset: 0x5952D48 VA: 0x5952D48
	private void <RequestGameDataUrl>b__43_0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UGCInGameMatchMakingState // TypeDefIndex: 33436
{

	// Fields
	public int value__; // 0x0
	public const UGCInGameMatchMakingManager.UGCInGameMatchMakingState Start = 0;
	public const UGCInGameMatchMakingManager.UGCInGameMatchMakingState Downloading = 1;
	public const UGCInGameMatchMakingManager.UGCInGameMatchMakingState Downloaded = 2;
	public const UGCInGameMatchMakingManager.UGCInGameMatchMakingState Matchmaking = 3;
	public const UGCInGameMatchMakingManager.UGCInGameMatchMakingState End = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 33437
{

	// Fields
	public CSGetWorkshopExportSettingRes data; // 0x10
	public UGCInGameMatchMakingManager <>4__this; // 0x18

	// Methods

	// RVA: 0x59532C0 Offset: 0x59532C0 VA: 0x59532C0
	public void .ctor() { }

	// RVA: 0x59532C8 Offset: 0x59532C8 VA: 0x59532C8
	internal void <RequestGameDataUrl>b__1(byte[] gameDataBytes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 33438
{

	// Fields
	public uint token; // 0x10
	public UGCInGameMatchMakingManager <>4__this; // 0x18
	public BaseGame game; // 0x20
	public long version; // 0x28

	// Methods

	// RVA: 0x595298C Offset: 0x595298C VA: 0x595298C
	public void .ctor() { }

	// RVA: 0x5953324 Offset: 0x5953324 VA: 0x5953324
	internal void <OnReceiveCancelMatchmaking>b__0(WorkshopBasicInfo info) { }

	// RVA: 0x5953AC0 Offset: 0x5953AC0 VA: 0x5953AC0
	internal void <OnReceiveCancelMatchmaking>b__1(UIModelSceneEdit.EWorkshopDetailFetchFailReason reason) { }
}
