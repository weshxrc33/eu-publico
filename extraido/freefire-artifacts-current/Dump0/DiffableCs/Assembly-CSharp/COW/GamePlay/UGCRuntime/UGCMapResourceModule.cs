// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCMapResourceModule : IUGCModule // TypeDefIndex: 38421
{

	// Fields
	public const int DownloadStateNotDownloaded = 0;
	public const int DownloadStateDownloading = 1;
	public const int DownloadStateSuccess = 2;
	public const int DownloadStateFailed = 3;
	public const int StatusCodeNoError = 0;
	public const int StatusCodeParamError = 110;
	public const int StatusCodeMapResourceNotFound = 1012;
	public const int StatusCodeMapResourceTargetUnavailable = 1006;
	public const int StatusCodeMapResourceAccessDenied = 1007;
	public const int StatusCodeMapResourceBusy = 1008;
	public const int StatusCodeMapResourceDownloadFailed = 1009;
	public const int StatusCodeMapResourceVerifyFailed = 1010;
	public const int StatusCodeMapResourceNetworkRestricted = 1011;
	private const float CheckProgressCacheDuration = 0.25;
	private const string DownloadPurpose = "UGCMapResourceAPI";
	private UGCRuntime m_UGCRuntime; // 0x10
	private readonly Dictionary<string, UGCMapResourceModule.MapResourceExportUrlCache> m_ExportUrlCachesByMapCode; // 0x18
	private readonly Dictionary<string, List<UGCMapResourceModule.GameDataResolveWaiter>> m_GameDataWaitersByExportUrl; // 0x20
	private readonly Dictionary<string, UGCMapResourceModule.MapResourceDownloadSession> m_DownloadSessionsByExportUrl; // 0x28
	private readonly Dictionary<string, UGCMapResourceModule.MapResourceDownloadSession> m_ActiveDownloadSessionsByMapCode; // 0x30
	private readonly Dictionary<string, UGCMapResourceModule.MapResourceCheckProbe> m_CheckProbesByExportUrl; // 0x38
	private EventDispatcher m_RegisteredDispatcher; // 0x40
	private bool m_Destroyed; // 0x48

	// Methods

	// RVA: 0x6FD26AC Offset: 0x6FD26AC VA: 0x6FD26AC
	public UGCMapResourceModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6FD2774 Offset: 0x6FD2774 VA: 0x6FD2774 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6FD27D8 Offset: 0x6FD27D8 VA: 0x6FD27D8 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6FD283C Offset: 0x6FD283C VA: 0x6FD283C Slot: 6
	public void Destroy() { }

	// RVA: 0x6FD2CEC Offset: 0x6FD2CEC VA: 0x6FD2CEC
	private bool HasDownloadingInGameSession() { }

	// RVA: 0x6FD3220 Offset: 0x6FD3220 VA: 0x6FD3220
	public int DownloadMapResource(string mapCode) { }

	// RVA: 0x6FD4694 Offset: 0x6FD4694 VA: 0x6FD4694
	public void CheckMapResourceDownloaded(string mapCode, Action<int, int, int> callback) { }

	// RVA: 0x6FD4134 Offset: 0x6FD4134 VA: 0x6FD4134
	private void ResolveExportUrl(string mapCode, Action<UGCMapResourceModule.MapResourceExportUrlResult> callback) { }

	// RVA: 0x6FD4D50 Offset: 0x6FD4D50 VA: 0x6FD4D50
	private void RequestExportDataUrl(string mapCode) { }

	// RVA: 0x6FD5068 Offset: 0x6FD5068 VA: 0x6FD5068
	private void FinishResolveExportUrl(string mapCode, UGCMapResourceModule.MapResourceExportUrlResult result) { }

	// RVA: 0x6FD55F8 Offset: 0x6FD55F8 VA: 0x6FD55F8
	private void ResolveResourceInfo(string mapCode, string exportUrl, Action<UGCMapResourceModule.MapResourceResolveResult> callback) { }

	// RVA: 0x6FD5800 Offset: 0x6FD5800 VA: 0x6FD5800
	private void RequestSlotInfoForResource(string mapCode, string exportUrl, Action<UGCMapResourceModule.MapResourceResolveResult> callback) { }

	// RVA: 0x6FD5BF8 Offset: 0x6FD5BF8 VA: 0x6FD5BF8
	private void ResolveGameDataWithExportUrl(string mapCode, SceneEditSlotInfo slotInfo, Action<UGCMapResourceModule.MapResourceResolveResult> callback) { }

	// RVA: 0x6FD6234 Offset: 0x6FD6234 VA: 0x6FD6234
	private UGCMapResourceModule.MapResourceResolveResult BuildSuccessResolveResult(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x6FD56D0 Offset: 0x6FD56D0 VA: 0x6FD56D0
	private UGCMapResourceModule.MapResourceResolveResult BuildErrorResolveResult(int errorCode, SceneEditSlotInfo slotInfo, string exportUrl) { }

	// RVA: 0x6FD6344 Offset: 0x6FD6344 VA: 0x6FD6344
	private void OnDownloadExportUrlResolved(string mapCode, UGCMapResourceModule.MapResourceDownloadSession pendingSession, UGCMapResourceModule.MapResourceExportUrlResult result) { }

	// RVA: 0x6FD6424 Offset: 0x6FD6424 VA: 0x6FD6424
	private void ContinueDownloadWithExportUrl(string mapCode, UGCMapResourceModule.MapResourceDownloadSession pendingSession, string exportUrl) { }

	// RVA: 0x6FD7280 Offset: 0x6FD7280 VA: 0x6FD7280
	private void OnDownloadResourceInfoResolved(string mapCode, UGCMapResourceModule.MapResourceDownloadSession session, UGCMapResourceModule.MapResourceResolveResult result) { }

	// RVA: 0x6FD75C0 Offset: 0x6FD75C0 VA: 0x6FD75C0
	private bool BuildDownloadSessionTask(UGCMapResourceModule.MapResourceDownloadSession session) { }

	// RVA: 0x6FD80BC Offset: 0x6FD80BC VA: 0x6FD80BC
	private UGCSimpleDownloadTask BuildProbeDownloadTask(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x6FD7EA8 Offset: 0x6FD7EA8 VA: 0x6FD7EA8
	private void StartDownloadTask(UGCMapResourceModule.MapResourceDownloadSession session) { }

	// RVA: 0x6FD7BA4 Offset: 0x6FD7BA4 VA: 0x6FD7BA4
	private void ShowDownloadPopup(UGCMapResourceModule.MapResourceDownloadSession session) { }

	// RVA: 0x6FD8534 Offset: 0x6FD8534 VA: 0x6FD8534
	private void OnCheckExportUrlResolved(string mapCode, UGCMapResourceModule.MapResourceExportUrlResult result, Action<int, int, int> callback) { }

	// RVA: 0x6FD8DE0 Offset: 0x6FD8DE0 VA: 0x6FD8DE0
	private void OnCheckResourceInfoResolved(UGCMapResourceModule.MapResourceResolveResult result, Action<int, int, int> callback) { }

	// RVA: 0x6FD8BAC Offset: 0x6FD8BAC VA: 0x6FD8BAC
	private void ReplyCheckWithDownloadSession(UGCMapResourceModule.MapResourceDownloadSession session, Action<int, int, int> callback) { }

	// RVA: 0x6FD8850 Offset: 0x6FD8850 VA: 0x6FD8850
	private bool TryReplyActiveDownloadSessionCheck(string mapCode, string exportUrl, Action<int, int, int> callback) { }

	// RVA: 0x6FD9018 Offset: 0x6FD9018 VA: 0x6FD9018
	private UGCMapResourceModule.MapResourceCheckProbe GetOrCreateCheckProbe(string exportUrl, SceneEditSlotInfo slotInfo) { }

	// RVA: 0x6FD921C Offset: 0x6FD921C VA: 0x6FD921C
	private int RefreshCheckSessionProgress(UGCMapResourceModule.MapResourceDownloadSession session, int state) { }

	// RVA: 0x6FD8CBC Offset: 0x6FD8CBC VA: 0x6FD8CBC
	private void EvaluateCheckProbe(UGCMapResourceModule.MapResourceCheckProbe probe, UGCSimpleDownloadTask downloadTask, out int state, out int progress) { }

	// RVA: 0x6FD92F0 Offset: 0x6FD92F0 VA: 0x6FD92F0
	private int RefreshCheckProgressWithKnownState(UGCMapResourceModule.MapResourceCheckProbe probe, UGCSimpleDownloadTask downloadTask, int state) { }

	// RVA: 0x6FD93DC Offset: 0x6FD93DC VA: 0x6FD93DC
	private int EvaluateProbeTaskState(UGCSimpleDownloadTask probeTask) { }

	// RVA: 0x6FD6D08 Offset: 0x6FD6D08 VA: 0x6FD6D08
	private bool EnsureDownloadEventsRegistered() { }

	// RVA: 0x6FD2EC4 Offset: 0x6FD2EC4 VA: 0x6FD2EC4
	private void UnregisterDownloadEvents() { }

	// RVA: 0x6FD971C Offset: 0x6FD971C VA: 0x6FD971C
	private void OnOptionalResourceDownloadRefresh(OptionalResourceFileDownloadRefreshContext ctx) { }

	// RVA: 0x6FD9A74 Offset: 0x6FD9A74 VA: 0x6FD9A74
	private void OnOptionalResourceDownloadFailed(OptionalResourceFileDownloadFailedContext ctx) { }

	// RVA: 0x6FDA1F8 Offset: 0x6FDA1F8 VA: 0x6FDA1F8
	private void OnDownloadPopupCancel(UiOptionaldownloadpopCancelContext ctx) { }

	// RVA: 0x6FDA578 Offset: 0x6FDA578 VA: 0x6FDA578
	private void OnDownloadPopupConfirm(UiOptionaldownloadpopConfirmIngameContext ctx) { }

	// RVA: 0x6FD3DF0 Offset: 0x6FD3DF0 VA: 0x6FD3DF0
	private void SetDownloadSessionState(UGCMapResourceModule.MapResourceDownloadSession session, int state, int errorCode, bool forceEvent) { }

	// RVA: 0x6FD69B8 Offset: 0x6FD69B8 VA: 0x6FD69B8
	private void DispatchDownloadSessionEvent(int state, int errorCode, IEnumerable<string> mapCodes) { }

	// RVA: 0x6FD83C0 Offset: 0x6FD83C0 VA: 0x6FD83C0
	private int RefreshDownloadSessionProgress(UGCMapResourceModule.MapResourceDownloadSession session, bool force = false) { }

	// RVA: 0x6FDA8CC Offset: 0x6FDA8CC VA: 0x6FDA8CC
	private int RefreshTaskProgress(UGCSimpleDownloadTask downloadTask, int state, ref int progress, ref float progressCacheTime, bool force) { }

	// RVA: 0x6FD94DC Offset: 0x6FD94DC VA: 0x6FD94DC
	private int CalculateTaskProgress(UGCSimpleDownloadTask downloadTask, int state) { }

	// RVA: 0x6FDA6F8 Offset: 0x6FDA6F8 VA: 0x6FDA6F8
	private void DispatchMapResourceDownloadEvent(string mapCode, int state, int errorCode) { }

	// RVA: 0x6FD3834 Offset: 0x6FD3834 VA: 0x6FD3834
	private bool TryNormalizeMapCode(string mapCode, out string normalizedMapCode) { }

	// RVA: 0x6FD3968 Offset: 0x6FD3968 VA: 0x6FD3968
	private int CheckClientReady() { }

	// RVA: 0x6FD8454 Offset: 0x6FD8454 VA: 0x6FD8454
	private EventDispatcher GetCurrentDispatcher() { }

	// RVA: 0x6FDAB9C Offset: 0x6FDAB9C VA: 0x6FDAB9C
	private bool IsCallbackStale(string source, string mapCode, string exportUrl) { }

	// RVA: 0x6FD3B94 Offset: 0x6FD3B94 VA: 0x6FD3B94
	private UGCMapResourceModule.MapResourceDownloadSession CreateDownloadSession() { }

	// RVA: 0x6FD3CA8 Offset: 0x6FD3CA8 VA: 0x6FD3CA8
	private void BindMapCodeToDownloadSession(UGCMapResourceModule.MapResourceDownloadSession session, string mapCode) { }

	// RVA: 0x6FDAE80 Offset: 0x6FDAE80 VA: 0x6FDAE80
	private void DetachMapCodeFromDownloadSession(UGCMapResourceModule.MapResourceDownloadSession session, string mapCode) { }

	// RVA: 0x6FDAFAC Offset: 0x6FDAFAC VA: 0x6FDAFAC
	private void AbandonDownloadSessionIfUnused(UGCMapResourceModule.MapResourceDownloadSession session) { }

	// RVA: 0x6FD712C Offset: 0x6FD712C VA: 0x6FD712C
	private void UpdateDownloadSessionResourceInfo(UGCMapResourceModule.MapResourceDownloadSession session, string exportUrl, SceneEditSlotInfo slotInfo, bool indexByExportUrl) { }

	// RVA: 0x6FD701C Offset: 0x6FD701C VA: 0x6FD701C
	private void RemoveDownloadSessionExportIndex(UGCMapResourceModule.MapResourceDownloadSession session, string exportUrl) { }

	// RVA: 0x6FDA388 Offset: 0x6FDA388 VA: 0x6FDA388
	private UGCMapResourceModule.MapResourceDownloadSession FindPopupSession(UGCSimpleDownloadTask task) { }

	// RVA: 0x6FD8204 Offset: 0x6FD8204 VA: 0x6FD8204
	private bool IsDownloadInGame() { }

	// RVA: 0x6FD82E4 Offset: 0x6FD82E4 VA: 0x6FD82E4
	private void AddFileInfosForPausingInGame(UGCMapResourceModule.MapResourceDownloadSession session) { }

	// RVA: 0x6FD7908 Offset: 0x6FD7908 VA: 0x6FD7908
	private bool NeedConfirmForNetwork() { }

	// RVA: 0x6FD9640 Offset: 0x6FD9640 VA: 0x6FD9640
	private bool IsTaskDownloading(UGCSimpleDownloadTask downloadTask) { }

	// RVA: 0x6FD9FC8 Offset: 0x6FD9FC8 VA: 0x6FD9FC8
	private bool TaskContainsFileInfo(UGCSimpleDownloadTask downloadTask, object fileInfoObject) { }

	// RVA: 0x6FDB080 Offset: 0x6FDB080 VA: 0x6FDB080
	private int MapHttpErrorToStatusCode(HttpErrorCode errorCode) { }

	// RVA: 0x6FD9E88 Offset: 0x6FD9E88 VA: 0x6FD9E88
	private int MapResErrorToStatusCode(object error) { }

	// RVA: 0x6FD4C00 Offset: 0x6FD4C00 VA: 0x6FD4C00
	private void SafeInvokeCheckCallback(Action<int, int, int> callback, int state, int progress, int statusCode) { }

	// RVA: 0x6FDB270 Offset: 0x6FDB270 VA: 0x6FDB270
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MapResourceExportUrlCache // TypeDefIndex: 38408
{

	// Fields
	public bool Requesting; // 0x10
	public float ExpireTime; // 0x14
	public UGCMapResourceModule.MapResourceExportUrlResult Result; // 0x18
	public readonly List<Action<UGCMapResourceModule.MapResourceExportUrlResult>> Callbacks; // 0x20

	// Methods

	// RVA: 0x6FD4CC4 Offset: 0x6FD4CC4 VA: 0x6FD4CC4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GameDataResolveWaiter // TypeDefIndex: 38409
{

	// Fields
	public string MapCode; // 0x10
	public SceneEditSlotInfo SlotInfo; // 0x18
	public Action<UGCMapResourceModule.MapResourceResolveResult> Callback; // 0x20

	// Methods

	// RVA: 0x6FD6334 Offset: 0x6FD6334 VA: 0x6FD6334
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MapResourceExportUrlResult // TypeDefIndex: 38410
{

	// Fields
	public string ExportUrl; // 0x10
	public int ErrorCode; // 0x18

	// Methods

	// RVA: 0x6FDB41C Offset: 0x6FDB41C VA: 0x6FDB41C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MapResourceResolveResult // TypeDefIndex: 38411
{

	// Fields
	public SceneEditSlotInfo SlotInfo; // 0x10
	public string ExportUrl; // 0x18
	public int ErrorCode; // 0x20

	// Methods

	// RVA: 0x6FD633C Offset: 0x6FD633C VA: 0x6FD633C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MapResourceDownloadSession // TypeDefIndex: 38412
{

	// Fields
	public readonly HashSet<string> MapCodes; // 0x10
	public string ExportUrl; // 0x18
	public SceneEditSlotInfo SlotInfo; // 0x20
	public UGCSimpleDownloadTask DownloadTask; // 0x28
	public int State; // 0x30
	public int ErrorCode; // 0x34
	public int Progress; // 0x38
	public float ProgressCacheTime; // 0x3C
	public bool PopupPending; // 0x40

	// Methods

	// RVA: 0x6FDADEC Offset: 0x6FDADEC VA: 0x6FDADEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MapResourceCheckProbe // TypeDefIndex: 38413
{

	// Fields
	public UGCSimpleDownloadTask ProbeTask; // 0x10
	public int State; // 0x18
	public int Progress; // 0x1C
	public float EvaluateCacheTime; // 0x20

	// Methods

	// RVA: 0x6FD92E0 Offset: 0x6FD92E0 VA: 0x6FD92E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 38414
{

	// Fields
	public UGCMapResourceModule <>4__this; // 0x10
	public string normalizedMapCode; // 0x18
	public UGCMapResourceModule.MapResourceDownloadSession session; // 0x20

	// Methods

	// RVA: 0x6FD382C Offset: 0x6FD382C VA: 0x6FD382C
	public void .ctor() { }

	// RVA: 0x6FDB424 Offset: 0x6FDB424 VA: 0x6FDB424
	internal void <DownloadMapResource>b__0(UGCMapResourceModule.MapResourceExportUrlResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 38415
{

	// Fields
	public UGCMapResourceModule <>4__this; // 0x10
	public string normalizedMapCode; // 0x18
	public Action<int, int, int> callback; // 0x20

	// Methods

	// RVA: 0x6FD4BF8 Offset: 0x6FD4BF8 VA: 0x6FD4BF8
	public void .ctor() { }

	// RVA: 0x6FDB4B4 Offset: 0x6FDB4B4 VA: 0x6FDB4B4
	internal void <CheckMapResourceDownloaded>b__0(UGCMapResourceModule.MapResourceExportUrlResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 38416
{

	// Fields
	public UGCMapResourceModule <>4__this; // 0x10
	public string mapCode; // 0x18

	// Methods

	// RVA: 0x6FD5060 Offset: 0x6FD5060 VA: 0x6FD5060
	public void .ctor() { }

	// RVA: 0x6FDB544 Offset: 0x6FDB544 VA: 0x6FDB544
	internal void <RequestExportDataUrl>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 38417
{

	// Fields
	public UGCMapResourceModule <>4__this; // 0x10
	public string mapCode; // 0x18
	public string exportUrl; // 0x20
	public Action<UGCMapResourceModule.MapResourceResolveResult> callback; // 0x28

	// Methods

	// RVA: 0x6FD5BF0 Offset: 0x6FD5BF0 VA: 0x6FD5BF0
	public void .ctor() { }

	// RVA: 0x6FDB834 Offset: 0x6FDB834 VA: 0x6FDB834
	internal void <RequestSlotInfoForResource>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 38418
{

	// Fields
	public SceneEditSlotInfo slotInfo; // 0x10
	public UGCMapResourceModule <>4__this; // 0x18
	public string mapCode; // 0x20

	// Methods

	// RVA: 0x6FD622C Offset: 0x6FD622C VA: 0x6FD622C
	public void .ctor() { }

	// RVA: 0x6FDBB68 Offset: 0x6FDBB68 VA: 0x6FDBB68
	internal void <ResolveGameDataWithExportUrl>b__0(byte[] gameDataBytes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 38419
{

	// Fields
	public UGCMapResourceModule <>4__this; // 0x10
	public string mapCode; // 0x18
	public string exportUrl; // 0x20
	public UGCMapResourceModule.MapResourceDownloadSession session; // 0x28

	// Methods

	// RVA: 0x6FD69B0 Offset: 0x6FD69B0 VA: 0x6FD69B0
	public void .ctor() { }

	// RVA: 0x6FDC1E0 Offset: 0x6FDC1E0 VA: 0x6FDC1E0
	internal void <ContinueDownloadWithExportUrl>b__0(UGCMapResourceModule.MapResourceResolveResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 38420
{

	// Fields
	public UGCMapResourceModule <>4__this; // 0x10
	public string mapCode; // 0x18
	public string exportUrl; // 0x20
	public Action<int, int, int> callback; // 0x28

	// Methods

	// RVA: 0x6FD8848 Offset: 0x6FD8848 VA: 0x6FD8848
	public void .ctor() { }

	// RVA: 0x6FDC270 Offset: 0x6FDC270 VA: 0x6FDC270
	internal void <OnCheckExportUrlResolved>b__0(UGCMapResourceModule.MapResourceResolveResult resourceResult) { }
}
