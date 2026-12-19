// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
public sealed class DownloadMgr : OpSysExt, PlatformUtility.INetworkCallback // TypeDefIndex: 32363
{

	// Fields
	private const string TEMP_FOLDER_NAME = "DownloadMgr";
	private const int CELLULAR_PAUSE_REASON = 2;
	private const string CELLULAR_POLICY_PREF_KEY = "DownloadMgr.AllowCellularDownloads";
	private static DownloadMgr _I; // 0x0
	private static DownloadMgr.DownloadRunner _Runner; // 0x8
	private readonly Dictionary<string, DownloadMgr.TaskRecord> _Tasks; // 0x20
	private readonly Dictionary<string, bool> _CancelRequested; // 0x28
	private readonly HashSet<string> _ActiveTasks; // 0x30
	private readonly HashSet<string> _RunningTasks; // 0x38
	private readonly Dictionary<string, HashSet<UnityWebRequest>> _ActiveChunkRequests; // 0x40
	private readonly List<DownloadMgr.IObserver> _Observers; // 0x48
	private readonly HashSet<int> _globalPauseReasons; // 0x50
	private readonly Dictionary<string, long> _StorageReservations; // 0x58
	private string _RootPath; // 0x60
	private bool _Loaded; // 0x68
	private bool _MonitoringNetworks; // 0x69
	private bool _AllowCellularDownloads; // 0x6A
	private long _ExtraFreeStorageSpaceBytes; // 0x70
	private long _NextInitiateOrder; // 0x78

	// Properties
	public static DownloadMgr I { get; }
	private DownloadMgr.DownloadRunner Runner { get; }
	private string RootPath { get; }

	// Methods

	// RVA: 0x55D801C Offset: 0x55D801C VA: 0x55D801C
	public static DownloadMgr get_I() { }

	// RVA: 0x55D80E0 Offset: 0x55D80E0 VA: 0x55D80E0
	private void .ctor() { }

	// RVA: 0x55D8378 Offset: 0x55D8378 VA: 0x55D8378
	public string Initiate(string source, string targetDirectory, Nullable<bool> enableChunked, Nullable<int> chunkSize) { }

	// RVA: 0x55D9B64 Offset: 0x55D9B64 VA: 0x55D9B64
	public bool Cancel(string taskId) { }

	// RVA: 0x55DA2A4 Offset: 0x55DA2A4 VA: 0x55DA2A4
	public bool Pause(string taskId) { }

	// RVA: 0x55DA4F8 Offset: 0x55DA4F8 VA: 0x55DA4F8
	public bool Resume(string taskId) { }

	// RVA: 0x55DA740 Offset: 0x55DA740 VA: 0x55DA740
	public bool SetDownloadWithCellular(bool allow) { }

	// RVA: 0x55DA938 Offset: 0x55DA938 VA: 0x55DA938
	public void PauseAll(PauseReason reason) { }

	// RVA: 0x55DABB0 Offset: 0x55DABB0 VA: 0x55DABB0
	public void ResumeAll(PauseReason reason) { }

	// RVA: 0x55DADD8 Offset: 0x55DADD8 VA: 0x55DADD8
	public void SetExtraFreeStorageSpaceMB(long extraFreeStorageSpaceMB) { }

	// RVA: 0x55DAF64 Offset: 0x55DAF64 VA: 0x55DAF64
	private DownloadMgr.TaskStatus GetTaskStatus(string taskId) { }

	// RVA: 0x55DB250 Offset: 0x55DB250 VA: 0x55DB250
	public void Query(string taskId, Action<DownloadMgr.TaskStatus> callback) { }

	// RVA: 0x55DB2F8 Offset: 0x55DB2F8 VA: 0x55DB2F8
	public void QueryAll(Action<List<DownloadMgr.TaskStatus>> callback) { }

	// RVA: 0x55DB658 Offset: 0x55DB658 VA: 0x55DB658
	public DownloadMgr.GlobalStatus QueryGlobalStatus() { }

	// RVA: 0x55DBA2C Offset: 0x55DBA2C VA: 0x55DBA2C
	public bool Acknowledge(string taskId) { }

	// RVA: 0x55DC330 Offset: 0x55DC330 VA: 0x55DC330
	public void RegisterObserver(DownloadMgr.IObserver observer) { }

	// RVA: 0x55DCA3C Offset: 0x55DCA3C VA: 0x55DCA3C
	public void UnregisterObserver(DownloadMgr.IObserver observer) { }

	// RVA: 0x55DB09C Offset: 0x55DB09C VA: 0x55DB09C
	private DownloadMgr.TaskStatus ToStatus(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DCB00 Offset: 0x55DCB00 VA: 0x55DCB00
	private string GetVisibleStatus(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DCDE4 Offset: 0x55DCDE4 VA: 0x55DCDE4
	private DownloadMgr.DownloadRunner get_Runner() { }

	// RVA: 0x55D8A8C Offset: 0x55D8A8C VA: 0x55D8A8C
	private void EnsureLoaded() { }

	// RVA: 0x55D8AF8 Offset: 0x55D8AF8 VA: 0x55D8AF8
	private string get_RootPath() { }

	// RVA: 0x55DBF40 Offset: 0x55DBF40 VA: 0x55DBF40
	private string RecordPath(string taskId) { }

	// RVA: 0x55D8C7C Offset: 0x55D8C7C VA: 0x55D8C7C
	private long NextInitiateOrder() { }

	// RVA: 0x55DD46C Offset: 0x55DD46C VA: 0x55DD46C
	private string FinalPath(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DD550 Offset: 0x55DD550 VA: 0x55DD550
	private string ChunkPath(DownloadMgr.TaskRecord record, int index) { }

	// RVA: 0x55DCF68 Offset: 0x55DCF68 VA: 0x55DCF68
	private void LoadTasks() { }

	// RVA: 0x55DD67C Offset: 0x55DD67C VA: 0x55DD67C
	private void RecoverRecordFiles() { }

	// RVA: 0x55DDFD4 Offset: 0x55DDFD4 VA: 0x55DDFD4
	private static bool IsValidPersistedRecord(string path) { }

	// RVA: 0x55D8D44 Offset: 0x55D8D44 VA: 0x55D8D44
	private void SaveRecord(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DE2EC Offset: 0x55DE2EC VA: 0x55DE2EC
	private static void ReplaceRecordFile(string tempPath, string path) { }

	// RVA: 0x55DE5CC Offset: 0x55DE5CC VA: 0x55DE5CC
	private void StartTask(DownloadMgr.TaskRecord record) { }

	[IteratorStateMachine]
	// RVA: 0x55DEA9C Offset: 0x55DEA9C VA: 0x55DEA9C
	private IEnumerator RunTask(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55D96B0 Offset: 0x55D96B0 VA: 0x55D96B0
	private void StartRunnableTasks() { }

	// RVA: 0x55DE9F4 Offset: 0x55DE9F4 VA: 0x55DE9F4
	private static int GetMaxActiveTasks() { }

	// RVA: 0x55DF244 Offset: 0x55DF244 VA: 0x55DF244
	private static bool TryMoveNext(IEnumerator iterator, out object current, out Exception exception) { }

	// RVA: 0x55DF4E0 Offset: 0x55DF4E0 VA: 0x55DF4E0
	private static void DisposeEnumerator(DownloadMgr.TaskRecord record, IEnumerator iterator) { }

	// RVA: 0x55DF6F4 Offset: 0x55DF6F4 VA: 0x55DF6F4
	private void TrackChunkRequest(string taskId, UnityWebRequest request) { }

	// RVA: 0x55DF84C Offset: 0x55DF84C VA: 0x55DF84C
	private void ReleaseChunkRequest(string taskId, UnityWebRequest request, bool abort) { }

	// RVA: 0x55DFBDC Offset: 0x55DFBDC VA: 0x55DFBDC
	private void AbortChunkRequests(string taskId) { }

	// RVA: 0x55DE968 Offset: 0x55DE968 VA: 0x55DE968
	private bool IsTaskPaused(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DCD30 Offset: 0x55DCD30 VA: 0x55DCD30
	private bool HasExternalGlobalPauseReason() { }

	// RVA: 0x55DCC70 Offset: 0x55DCC70 VA: 0x55DCC70
	private bool IsCellularBlocked(DownloadMgr.TaskRecord record) { }

	[IteratorStateMachine]
	// RVA: 0x55E00BC Offset: 0x55E00BC VA: 0x55E00BC
	private IEnumerator WaitUntilRunnable(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DAB54 Offset: 0x55DAB54 VA: 0x55DAB54
	private static bool IsExternalPauseReason(PauseReason reason) { }

	// RVA: 0x55E01B4 Offset: 0x55E01B4 VA: 0x55E01B4 Slot: 4
	public void OnNetworkCallback(PlatformUtility.NetworkCallbackStatus before, PlatformUtility.NetworkCallbackStatus after) { }

	// RVA: 0x55D9194 Offset: 0x55D9194 VA: 0x55D9194
	private void UpdateNetworkMonitoring() { }

	// RVA: 0x55D940C Offset: 0x55D940C VA: 0x55D940C
	private void UpdateCellularPauseReason() { }

	// RVA: 0x55E0230 Offset: 0x55E0230 VA: 0x55E0230
	private static bool IsCellularNetwork(string networkType) { }

	// RVA: 0x55D8FF8 Offset: 0x55D8FF8 VA: 0x55D8FF8
	private static void LogTaskStatus(DownloadMgr.TaskRecord record, string detail) { }

	// RVA: 0x55D9EB8 Offset: 0x55D9EB8 VA: 0x55D9EB8
	private static void SetTaskStatus(DownloadMgr.TaskRecord record, string status, string detail) { }

	// RVA: 0x55E0320 Offset: 0x55E0320 VA: 0x55E0320
	private static void VerboseLog(string format, object[] args) { }

	// RVA: 0x55E040C Offset: 0x55E040C VA: 0x55E040C
	private long GetAvailableStorageBytes() { }

	// RVA: 0x55E04AC Offset: 0x55E04AC VA: 0x55E04AC
	private long EstimateAdditionalStorageBytes(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55E05B4 Offset: 0x55E05B4 VA: 0x55E05B4
	private bool HasEnoughStorage(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DEFC0 Offset: 0x55DEFC0 VA: 0x55DEFC0
	private void RefreshStorageReservations() { }

	// RVA: 0x55E0C58 Offset: 0x55E0C58 VA: 0x55E0C58
	private bool IsStorageReserveExhausted() { }

	// RVA: 0x55E0CC0 Offset: 0x55E0CC0 VA: 0x55E0CC0
	private bool IsStorageWriteFailure(long receivedBytes, string filePath) { }

	[IteratorStateMachine]
	// RVA: 0x55E0E14 Offset: 0x55E0E14 VA: 0x55E0E14
	private IEnumerator Download(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55E0F0C Offset: 0x55E0F0C VA: 0x55E0F0C
	private static string GetOutputExtension(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55E1174 Offset: 0x55E1174 VA: 0x55E1174
	private void FinalizeDownloadedFile(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DA0D8 Offset: 0x55DA0D8 VA: 0x55DA0D8
	private void CompleteCancellation(DownloadMgr.TaskRecord record) { }

	[IteratorStateMachine]
	// RVA: 0x55E1C00 Offset: 0x55E1C00 VA: 0x55E1C00
	private IEnumerator DownloadChunks(DownloadMgr.TaskRecord record) { }

	[AsyncStateMachine]
	// RVA: 0x55E1CF8 Offset: 0x55E1CF8 VA: 0x55E1CF8
	private static Task<int> MergeChunksAsync(string rootPath, string taskId, long totalBytes, int chunkCount, CancellationToken cancellationToken) { }

	// RVA: 0x55E1A1C Offset: 0x55E1A1C VA: 0x55E1A1C
	private void DeleteTemporaryTaskFiles(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55E1EC4 Offset: 0x55E1EC4 VA: 0x55E1EC4
	private static int DeleteChunkFilesOnWorker(string rootPath, string taskId) { }

	[IteratorStateMachine]
	// RVA: 0x55E20FC Offset: 0x55E20FC VA: 0x55E20FC
	private IEnumerator DownloadWholeFile(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DE100 Offset: 0x55DE100 VA: 0x55DE100
	private static DownloadMgr.PersistedTaskRecord ToPersistedRecord(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DDB70 Offset: 0x55DDB70 VA: 0x55DDB70
	private static DownloadMgr.TaskRecord FromPersistedRecord(DownloadMgr.PersistedTaskRecord persisted) { }

	// RVA: 0x55E21FC Offset: 0x55E21FC VA: 0x55E21FC
	private static void EnsureChunkBitmap(DownloadMgr.TaskRecord record, int chunkCount) { }

	// RVA: 0x55E2334 Offset: 0x55E2334 VA: 0x55E2334
	private static bool IsChunkComplete(DownloadMgr.TaskRecord record, int index) { }

	// RVA: 0x55E23D4 Offset: 0x55E23D4 VA: 0x55E23D4
	private static void SetChunkComplete(DownloadMgr.TaskRecord record, int index, bool complete) { }

	// RVA: 0x55E24BC Offset: 0x55E24BC VA: 0x55E24BC
	private static long ParseTotalLength(string contentRange, long fallback) { }

	// RVA: 0x55E257C Offset: 0x55E257C VA: 0x55E257C
	private static bool HasSameEntityValidator(string previousEtag, string previousLastModified, string currentEtag, string currentLastModified) { }

	// RVA: 0x55E2658 Offset: 0x55E2658 VA: 0x55E2658
	private static int GetRequestTimeoutSeconds() { }

	// RVA: 0x55E26F8 Offset: 0x55E26F8 VA: 0x55E26F8
	private static long ClampDownloadedBytes(ulong value) { }

	// RVA: 0x55E0BA0 Offset: 0x55E0BA0 VA: 0x55E0BA0
	private static long SaturatingAdd(long value, long increment) { }

	// RVA: 0x55E2758 Offset: 0x55E2758 VA: 0x55E2758
	private static bool IsExpectedContentRange(string value, long start, long end, long total) { }

	// RVA: 0x55DEB68 Offset: 0x55DEB68 VA: 0x55DEB68
	private void SetError(DownloadMgr.TaskRecord record, string type, string code, string message, bool notifyObserver = true) { }

	// RVA: 0x55D9DD0 Offset: 0x55D9DD0 VA: 0x55D9DD0
	private static bool IsTerminal(string status) { }

	// RVA: 0x55DC020 Offset: 0x55DC020 VA: 0x55DC020
	private void DeleteTaskFiles(DownloadMgr.TaskRecord record, bool deleteFinal) { }

	// RVA: 0x55E28C4 Offset: 0x55E28C4 VA: 0x55E28C4
	private static void TryDeleteTaskFile(DownloadMgr.TaskRecord record, string path) { }

	// RVA: 0x55DDDE0 Offset: 0x55DDDE0 VA: 0x55DDDE0
	private void DeleteLegacyTaskFiles(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DEEAC Offset: 0x55DEEAC VA: 0x55DEEAC
	private void NotifyObservers(DownloadMgr.TaskRecord record) { }

	// RVA: 0x55DC598 Offset: 0x55DC598 VA: 0x55DC598
	private static void NotifyObserver(DownloadMgr.IObserver observer, DownloadMgr.TaskRecord record) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IObserver // TypeDefIndex: 32345
{

	// Methods

	//  Slot: 0
	public abstract void OnDownloadCompleted(DownloadMgr.TaskStatus status);

	//  Slot: 1
	public abstract void OnDownloadFailed(DownloadMgr.TaskStatus status);

	//  Slot: 2
	public abstract void OnDownloadCancelled(DownloadMgr.TaskStatus status);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class TaskStatus // TypeDefIndex: 32346
{

	// Fields
	public string taskId; // 0x10
	public string source; // 0x18
	public string outputPath; // 0x20
	public string status; // 0x28
	public long totalBytes; // 0x30
	public long downloadedBytes; // 0x38
	public int chunkSize; // 0x40
	public string chunkStatusBitmap; // 0x48
	public string errorType; // 0x50
	public string errorCode; // 0x58
	public string errorMsg; // 0x60

	// Methods

	// RVA: 0x55DCAF8 Offset: 0x55DCAF8 VA: 0x55DCAF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class GlobalStatus // TypeDefIndex: 32347
{

	// Fields
	public string status; // 0x10
	public string[] pausedReasons; // 0x18
	public bool downloadWithCellular; // 0x20

	// Methods

	// RVA: 0x55DBA24 Offset: 0x55DBA24 VA: 0x55DBA24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class TaskRecord // TypeDefIndex: 32348
{

	// Fields
	public string taskId; // 0x10
	public long initiateOrder; // 0x18
	public string source; // 0x20
	public string status; // 0x28
	public long totalBytes; // 0x30
	public long downloadedBytes; // 0x38
	public int chunkSize; // 0x40
	public bool chunked; // 0x44
	public byte[] chunks; // 0x48
	public string etag; // 0x50
	public string lastModified; // 0x58
	public string fileName; // 0x60
	public string targetDirectory; // 0x68
	public string outputPath; // 0x70
	public string errorType; // 0x78
	public string errorCode; // 0x80
	public string errorMsg; // 0x88
	public bool taskPaused; // 0x90

	// Methods

	// RVA: 0x55D8C74 Offset: 0x55D8C74 VA: 0x55D8C74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class PersistedTaskRecord // TypeDefIndex: 32349
{

	// Fields
	public string taskId; // 0x10
	public long initiateOrder; // 0x18
	public string source; // 0x20
	public string status; // 0x28
	public long totalBytes; // 0x30
	public long downloadedBytes; // 0x38
	public int chunkSize; // 0x40
	public bool chunked; // 0x44
	public string chunkStatusBitmap; // 0x48
	public string etag; // 0x50
	public string lastModified; // 0x58
	public string fileName; // 0x60
	public string targetDirectory; // 0x68
	public string outputPath; // 0x70
	public string errorType; // 0x78
	public string errorCode; // 0x80
	public string errorMsg; // 0x88
	public bool taskPaused; // 0x90

	// Methods

	// RVA: 0x55E21F4 Offset: 0x55E21F4 VA: 0x55E21F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ChunkRequest // TypeDefIndex: 32350
{

	// Fields
	public int index; // 0x10
	public string tempPath; // 0x18
	public UnityWebRequest request; // 0x20

	// Methods

	// RVA: 0x55E2A88 Offset: 0x55E2A88 VA: 0x55E2A88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DownloadRunner : MonoBehaviour // TypeDefIndex: 32351
{

	// Methods

	// RVA: 0x55E2A90 Offset: 0x55E2A90 VA: 0x55E2A90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32352
{

	// Fields
	public static readonly DownloadMgr.<>c <>9; // 0x0
	public static Comparison<DownloadMgr.TaskRecord> <>9__61_0; // 0x8

	// Methods

	// RVA: 0x55E2A98 Offset: 0x55E2A98 VA: 0x55E2A98
	private static void .cctor() { }

	// RVA: 0x55E2AFC Offset: 0x55E2AFC VA: 0x55E2AFC
	public void .ctor() { }

	// RVA: 0x55E2B04 Offset: 0x55E2B04 VA: 0x55E2B04
	internal int <StartRunnableTasks>b__61_0(DownloadMgr.TaskRecord left, DownloadMgr.TaskRecord right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 32353
{

	// Fields
	public List<DownloadMgr.TaskStatus> statuses; // 0x10
	public int remaining; // 0x18
	public Action<List<DownloadMgr.TaskStatus>> callback; // 0x20
	public Action<DownloadMgr.TaskStatus> <>9__0; // 0x28

	// Methods

	// RVA: 0x55DB650 Offset: 0x55DB650 VA: 0x55DB650
	public void .ctor() { }

	// RVA: 0x55E2B5C Offset: 0x55E2B5C VA: 0x55E2B5C
	internal void <QueryAll>b__0(DownloadMgr.TaskStatus status) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 32354
{

	// Fields
	public string rootPath; // 0x10
	public string taskId; // 0x18

	// Methods

	// RVA: 0x55E2C70 Offset: 0x55E2C70 VA: 0x55E2C70
	public void .ctor() { }

	// RVA: 0x55E2C78 Offset: 0x55E2C78 VA: 0x55E2C78
	internal int <Download>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_0 // TypeDefIndex: 32355
{

	// Fields
	public string rootPath; // 0x10
	public string taskId; // 0x18
	public long mergeTotalBytes; // 0x20
	public int chunkCount; // 0x28
	public CancellationTokenSource mergeCancellation; // 0x30

	// Methods

	// RVA: 0x55E2C84 Offset: 0x55E2C84 VA: 0x55E2C84
	public void .ctor() { }

	// RVA: 0x55E2C8C Offset: 0x55E2C8C VA: 0x55E2C8C
	internal Task<int> <DownloadChunks>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_1 // TypeDefIndex: 32356
{

	// Fields
	public string fallbackRootPath; // 0x10
	public string fallbackTaskId; // 0x18

	// Methods

	// RVA: 0x55E2CE4 Offset: 0x55E2CE4 VA: 0x55E2CE4
	public void .ctor() { }

	// RVA: 0x55E2CEC Offset: 0x55E2CEC VA: 0x55E2CEC
	internal int <DownloadChunks>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Download>d__86 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32357
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DownloadMgr <>4__this; // 0x20
	public DownloadMgr.TaskRecord record; // 0x28
	private string <previousEtag>5__2; // 0x30
	private string <previousLastModified>5__3; // 0x38
	private bool <hasPersistedChunks>5__4; // 0x40
	private bool <canRange>5__5; // 0x41
	private UnityWebRequest <head>5__6; // 0x48
	private string <currentEtag>5__7; // 0x50
	private string <currentLastModified>5__8; // 0x58
	private Task<int> <cleanupTask>5__9; // 0x60

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x55E0EE0 Offset: 0x55E0EE0 VA: 0x55E0EE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55E2CF8 Offset: 0x55E2CF8 VA: 0x55E2CF8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55E2E94 Offset: 0x55E2E94 VA: 0x55E2E94 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x55E4734 Offset: 0x55E4734 VA: 0x55E4734
	private void <>m__Finally1() { }

	// RVA: 0x55E4814 Offset: 0x55E4814 VA: 0x55E4814
	private void <>m__Finally2() { }

	[DebuggerHidden]
	// RVA: 0x55E4928 Offset: 0x55E4928 VA: 0x55E4928 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55E4930 Offset: 0x55E4930 VA: 0x55E4930 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55E4970 Offset: 0x55E4970 VA: 0x55E4970 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DownloadChunks>d__90 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32358
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DownloadMgr.TaskRecord record; // 0x20
	public DownloadMgr <>4__this; // 0x28
	private DownloadMgr.<>c__DisplayClass90_0 <>8__1; // 0x30
	private Queue<int> <pending>5__2; // 0x38
	private int[] <retries>5__3; // 0x40
	private long <confirmedBytes>5__4; // 0x48
	private List<DownloadMgr.ChunkRequest> <active>5__5; // 0x50
	private int <maxConcurrent>5__6; // 0x58
	private int <maxRetries>5__7; // 0x5C
	private bool <rangeIgnored>5__8; // 0x60
	private bool <failed>5__9; // 0x61
	private bool <storageFailure>5__10; // 0x62
	private string <chunkFailure>5__11; // 0x68
	private string <finalPath>5__12; // 0x70
	private Task<int> <mergeTask>5__13; // 0x78
	private Exception <mergeException>5__14; // 0x80
	private int <mergeCleanupFailures>5__15; // 0x88
	private Task<int> <chunkCleanupTask>5__16; // 0x90

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x55E1CCC Offset: 0x55E1CCC VA: 0x55E1CCC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55E4978 Offset: 0x55E4978 VA: 0x55E4978 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55E4990 Offset: 0x55E4990 VA: 0x55E4990 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x55E725C Offset: 0x55E725C VA: 0x55E725C
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x55E72F8 Offset: 0x55E72F8 VA: 0x55E72F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55E7300 Offset: 0x55E7300 VA: 0x55E7300 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55E7340 Offset: 0x55E7340 VA: 0x55E7340 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DownloadWholeFile>d__94 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32359
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DownloadMgr <>4__this; // 0x20
	public DownloadMgr.TaskRecord record; // 0x28
	private string <finalPath>5__2; // 0x30
	private string <tempPath>5__3; // 0x38
	private bool <succeeded>5__4; // 0x40
	private string <lastError>5__5; // 0x48
	private int <maxRetries>5__6; // 0x50
	private int <attempt>5__7; // 0x54
	private UnityWebRequest <request>5__8; // 0x58
	private UnityWebRequestAsyncOperation <operation>5__9; // 0x60
	private float <nextPersistTime>5__10; // 0x68
	private bool <pausedRequest>5__11; // 0x6C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x55E21C8 Offset: 0x55E21C8 VA: 0x55E21C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55E7348 Offset: 0x55E7348 VA: 0x55E7348 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55E744C Offset: 0x55E744C VA: 0x55E744C Slot: 6
	private bool MoveNext() { }

	// RVA: 0x55E8894 Offset: 0x55E8894 VA: 0x55E8894
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x55E89A8 Offset: 0x55E89A8 VA: 0x55E89A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55E89B0 Offset: 0x55E89B0 VA: 0x55E89B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55E89F0 Offset: 0x55E89F0 VA: 0x55E89F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private struct <MergeChunksAsync>d__91 : IAsyncStateMachine // TypeDefIndex: 32360
{

	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<int> <>t__builder; // 0x8
	public string rootPath; // 0x20
	public string taskId; // 0x28
	public CancellationToken cancellationToken; // 0x30
	public int chunkCount; // 0x38
	public long totalBytes; // 0x40
	private string <finalPath>5__2; // 0x48
	private string <tempPath>5__3; // 0x50
	private FileStream <output>5__4; // 0x58
	private byte[] <buffer>5__5; // 0x60
	private int <i>5__6; // 0x68
	private FileStream <input>5__7; // 0x70
	private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__1; // 0x78
	private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int> <>u__2; // 0x88

	// Methods

	// RVA: 0x55E89F8 Offset: 0x55E89F8 VA: 0x55E89F8 Slot: 4
	private void MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x55E9A14 Offset: 0x55E9A14 VA: 0x55E9A14 Slot: 5
	private void SetStateMachine(IAsyncStateMachine stateMachine) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RunTask>d__60 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32361
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DownloadMgr <>4__this; // 0x20
	public DownloadMgr.TaskRecord record; // 0x28
	private Exception <failure>5__2; // 0x30
	private Stack<IEnumerator> <iterators>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x55DEF94 Offset: 0x55DEF94 VA: 0x55DEF94
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55E9B14 Offset: 0x55E9B14 VA: 0x55E9B14 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55E9B2C Offset: 0x55E9B2C VA: 0x55E9B2C Slot: 6
	private bool MoveNext() { }

	// RVA: 0x55EA0E0 Offset: 0x55EA0E0 VA: 0x55EA0E0
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x55EA214 Offset: 0x55EA214 VA: 0x55EA214 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55EA21C Offset: 0x55EA21C VA: 0x55EA21C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55EA25C Offset: 0x55EA25C VA: 0x55EA25C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitUntilRunnable>d__71 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32362
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DownloadMgr <>4__this; // 0x20
	public DownloadMgr.TaskRecord record; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x55E0188 Offset: 0x55E0188 VA: 0x55E0188
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55EA264 Offset: 0x55EA264 VA: 0x55EA264 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55EA268 Offset: 0x55EA268 VA: 0x55EA268 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x55EA41C Offset: 0x55EA41C VA: 0x55EA41C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55EA424 Offset: 0x55EA424 VA: 0x55EA424 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55EA464 Offset: 0x55EA464 VA: 0x55EA464 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
