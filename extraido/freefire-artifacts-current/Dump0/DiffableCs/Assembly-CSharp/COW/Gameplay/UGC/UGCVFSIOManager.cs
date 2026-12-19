// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCVFSIOManager : IDisposable // TypeDefIndex: 33415
{

	// Fields
	private static UGCVFSIOManager _instance; // 0x0
	private static GameObject _fileMono; // 0x8
	private readonly Dictionary<string, UGCVFSIOManager.FileStreamInfo> _fileStreams; // 0x10
	private readonly Queue<string> _fileStreamQueue; // 0x18
	private readonly object _lockObject; // 0x20
	private readonly int _maxOpenStreams; // 0x28
	private readonly int _maxCacheSize; // 0x2C
	private long _currentCacheSize; // 0x30
	private bool _disposed; // 0x38
	private readonly Dictionary<long, UGCVFSIOManager.AsyncRequestInfo> _asyncRequests; // 0x40
	private readonly object _asyncRequestLock; // 0x48
	private long _nextRequestId; // 0x50
	private List<UGCVFSIOManager.AsyncRequestInfo> _completedRequestsList; // 0x58
	private List<UGCVFSIOManager.AsyncRequestInfo> _swapBufferList; // 0x60
	private readonly object _completedRequestsLock; // 0x68
	public bool IsAsyncRead; // 0x70

	// Properties
	public static UGCVFSIOManager Instance { get; }
	public bool IsDisposed { get; }

	// Methods

	// RVA: 0x5935654 Offset: 0x5935654 VA: 0x5935654
	public static UGCVFSIOManager get_Instance() { }

	// RVA: 0x5935B98 Offset: 0x5935B98 VA: 0x5935B98
	public static void Clean() { }

	// RVA: 0x5935D44 Offset: 0x5935D44 VA: 0x5935D44
	public static void Initialize(int maxOpenStreams = 10, int maxCacheSizeMB = 100, bool isAsyncRead = true) { }

	// RVA: 0x5935E7C Offset: 0x5935E7C VA: 0x5935E7C
	public static void Release() { }

	// RVA: 0x5935948 Offset: 0x5935948 VA: 0x5935948
	private void .ctor(int maxOpenStreams = 10, int maxCacheSizeMB = 100, bool isAsyncRead = true) { }

	// RVA: 0x593516C Offset: 0x593516C VA: 0x593516C
	public void Update() { }

	[IDTag(0)]
	// RVA: 0x5935F68 Offset: 0x5935F68 VA: 0x5935F68
	public void ReadResourceAsync(string filePath, long position, int length, byte[] buffer, int bufferOffset, Action<byte[], int, int, Exception> callback) { }

	[IDTag(1)]
	// RVA: 0x593753C Offset: 0x593753C VA: 0x593753C
	public void ReadResourceAsync(string filePath, long position, int length, Action<byte[], int, int, Exception> callback) { }

	// RVA: 0x5936830 Offset: 0x5936830 VA: 0x5936830
	public byte[] ReadResource(string filePath, long position, int length, out int offset) { }

	// RVA: 0x5937620 Offset: 0x5937620 VA: 0x5937620
	public bool WriteResource(string filePath, long position, byte[] data, int offsetData = 0, int lengthData = -1) { }

	// RVA: 0x5936C1C Offset: 0x5936C1C VA: 0x5936C1C
	private FileStream GetOrCreateFileStream(string filePath, bool needWrite = false) { }

	// RVA: 0x593794C Offset: 0x593794C VA: 0x593794C
	private void CloseFileStream(string filePath) { }

	// RVA: 0x593833C Offset: 0x593833C VA: 0x593833C
	public void CloseFile(string filePath) { }

	// RVA: 0x59383A8 Offset: 0x59383A8 VA: 0x59383A8
	public bool CloseAndOverwriteFile(string srcFilePath, string overwriteFilePath) { }

	// RVA: 0x5936AE8 Offset: 0x5936AE8 VA: 0x5936AE8
	private long GenerateRequestId() { }

	// RVA: 0x59372BC Offset: 0x59372BC VA: 0x59372BC
	private void StartAsyncRead(UGCVFSIOManager.AsyncRequestInfo requestInfo) { }

	// RVA: 0x59385AC Offset: 0x59385AC VA: 0x59385AC
	private void HandleAsyncReadError(UGCVFSIOManager.AsyncRequestInfo requestInfo, Exception ex) { }

	// RVA: 0x59388EC Offset: 0x59388EC VA: 0x59388EC
	private void ProcessNextRequestInQueue(string filePath) { }

	// RVA: 0x5938BA8 Offset: 0x5938BA8 VA: 0x5938BA8
	private void HandleAsyncReadComplete(long requestId, IAsyncResult asyncResult) { }

	// RVA: 0x59342EC Offset: 0x59342EC VA: 0x59342EC Slot: 4
	public void Dispose() { }

	// RVA: 0x593946C Offset: 0x593946C VA: 0x593946C
	public bool get_IsDisposed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AsyncRequestInfo // TypeDefIndex: 33411
{

	// Fields
	[CompilerGenerated]
	private long <RequestId>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <FilePath>k__BackingField; // 0x18
	[CompilerGenerated]
	private long <Position>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <Length>k__BackingField; // 0x28
	[CompilerGenerated]
	private Action<byte[], int, int, Exception> <Callback>k__BackingField; // 0x30
	[CompilerGenerated]
	private DateTime <CreateTime>k__BackingField; // 0x38
	[CompilerGenerated]
	private byte[] <Buffer>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <BufferOffset>k__BackingField; // 0x48
	[CompilerGenerated]
	private FileStream <FileStream>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <IsCompleted>k__BackingField; // 0x58
	[CompilerGenerated]
	private byte[] <ResultData>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <ResultOffset>k__BackingField; // 0x68
	[CompilerGenerated]
	private Exception <Exception>k__BackingField; // 0x70

	// Properties
	public long RequestId { get; set; }
	public string FilePath { get; set; }
	public long Position { get; set; }
	public int Length { get; set; }
	public Action<byte[], int, int, Exception> Callback { get; set; }
	public DateTime CreateTime { get; set; }
	public byte[] Buffer { get; set; }
	public int BufferOffset { get; set; }
	public FileStream FileStream { get; set; }
	public bool IsCompleted { get; set; }
	public byte[] ResultData { get; set; }
	public int ResultOffset { get; set; }
	public Exception Exception { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x59394CC Offset: 0x59394CC VA: 0x59394CC
	public long get_RequestId() { }

	[CompilerGenerated]
	// RVA: 0x59394D4 Offset: 0x59394D4 VA: 0x59394D4
	public void set_RequestId(long value) { }

	[CompilerGenerated]
	// RVA: 0x59394DC Offset: 0x59394DC VA: 0x59394DC
	public string get_FilePath() { }

	[CompilerGenerated]
	// RVA: 0x59394E4 Offset: 0x59394E4 VA: 0x59394E4
	public void set_FilePath(string value) { }

	[CompilerGenerated]
	// RVA: 0x59394EC Offset: 0x59394EC VA: 0x59394EC
	public long get_Position() { }

	[CompilerGenerated]
	// RVA: 0x59394F4 Offset: 0x59394F4 VA: 0x59394F4
	public void set_Position(long value) { }

	[CompilerGenerated]
	// RVA: 0x59394FC Offset: 0x59394FC VA: 0x59394FC
	public int get_Length() { }

	[CompilerGenerated]
	// RVA: 0x5939504 Offset: 0x5939504 VA: 0x5939504
	public void set_Length(int value) { }

	[CompilerGenerated]
	// RVA: 0x593950C Offset: 0x593950C VA: 0x593950C
	public Action<byte[], int, int, Exception> get_Callback() { }

	[CompilerGenerated]
	// RVA: 0x5939514 Offset: 0x5939514 VA: 0x5939514
	public void set_Callback(Action<byte[], int, int, Exception> value) { }

	[CompilerGenerated]
	// RVA: 0x593951C Offset: 0x593951C VA: 0x593951C
	public DateTime get_CreateTime() { }

	[CompilerGenerated]
	// RVA: 0x5939524 Offset: 0x5939524 VA: 0x5939524
	public void set_CreateTime(DateTime value) { }

	[CompilerGenerated]
	// RVA: 0x593952C Offset: 0x593952C VA: 0x593952C
	public byte[] get_Buffer() { }

	[CompilerGenerated]
	// RVA: 0x5939534 Offset: 0x5939534 VA: 0x5939534
	public void set_Buffer(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x593953C Offset: 0x593953C VA: 0x593953C
	public int get_BufferOffset() { }

	[CompilerGenerated]
	// RVA: 0x5939544 Offset: 0x5939544 VA: 0x5939544
	public void set_BufferOffset(int value) { }

	[CompilerGenerated]
	// RVA: 0x593954C Offset: 0x593954C VA: 0x593954C
	public FileStream get_FileStream() { }

	[CompilerGenerated]
	// RVA: 0x5939554 Offset: 0x5939554 VA: 0x5939554
	public void set_FileStream(FileStream value) { }

	[CompilerGenerated]
	// RVA: 0x593955C Offset: 0x593955C VA: 0x593955C
	public bool get_IsCompleted() { }

	[CompilerGenerated]
	// RVA: 0x5939564 Offset: 0x5939564 VA: 0x5939564
	public void set_IsCompleted(bool value) { }

	[CompilerGenerated]
	// RVA: 0x593956C Offset: 0x593956C VA: 0x593956C
	public byte[] get_ResultData() { }

	[CompilerGenerated]
	// RVA: 0x5939574 Offset: 0x5939574 VA: 0x5939574
	public void set_ResultData(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x593957C Offset: 0x593957C VA: 0x593957C
	public int get_ResultOffset() { }

	[CompilerGenerated]
	// RVA: 0x5939584 Offset: 0x5939584 VA: 0x5939584
	public void set_ResultOffset(int value) { }

	[CompilerGenerated]
	// RVA: 0x593958C Offset: 0x593958C VA: 0x593958C
	public Exception get_Exception() { }

	[CompilerGenerated]
	// RVA: 0x5939594 Offset: 0x5939594 VA: 0x5939594
	public void set_Exception(Exception value) { }

	// RVA: 0x5936C14 Offset: 0x5936C14 VA: 0x5936C14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FileStreamInfo // TypeDefIndex: 33412
{

	// Fields
	[CompilerGenerated]
	private FileStream <Stream>k__BackingField; // 0x10
	[CompilerGenerated]
	private DateTime <LastAccessTime>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <AccessCount>k__BackingField; // 0x20
	[CompilerGenerated]
	private FileAccess <AccessMode>k__BackingField; // 0x24
	public Queue<UGCVFSIOManager.AsyncRequestInfo> PendingRequests; // 0x28
	[CompilerGenerated]
	private bool <IsReading>k__BackingField; // 0x30
	public readonly object QueueLock; // 0x38

	// Properties
	public FileStream Stream { get; set; }
	public DateTime LastAccessTime { get; set; }
	public int AccessCount { get; set; }
	public FileAccess AccessMode { get; set; }
	public bool IsReading { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x593959C Offset: 0x593959C VA: 0x593959C
	public FileStream get_Stream() { }

	[CompilerGenerated]
	// RVA: 0x59395A4 Offset: 0x59395A4 VA: 0x59395A4
	public void set_Stream(FileStream value) { }

	[CompilerGenerated]
	// RVA: 0x59395AC Offset: 0x59395AC VA: 0x59395AC
	public DateTime get_LastAccessTime() { }

	[CompilerGenerated]
	// RVA: 0x59395B4 Offset: 0x59395B4 VA: 0x59395B4
	public void set_LastAccessTime(DateTime value) { }

	[CompilerGenerated]
	// RVA: 0x59395BC Offset: 0x59395BC VA: 0x59395BC
	public int get_AccessCount() { }

	[CompilerGenerated]
	// RVA: 0x59395C4 Offset: 0x59395C4 VA: 0x59395C4
	public void set_AccessCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x59395CC Offset: 0x59395CC VA: 0x59395CC
	public FileAccess get_AccessMode() { }

	[CompilerGenerated]
	// RVA: 0x59395D4 Offset: 0x59395D4 VA: 0x59395D4
	public void set_AccessMode(FileAccess value) { }

	[CompilerGenerated]
	// RVA: 0x59395DC Offset: 0x59395DC VA: 0x59395DC
	public bool get_IsReading() { }

	[CompilerGenerated]
	// RVA: 0x59395E4 Offset: 0x59395E4 VA: 0x59395E4
	public void set_IsReading(bool value) { }

	// RVA: 0x5938218 Offset: 0x5938218 VA: 0x5938218
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VFSIOManagerStats // TypeDefIndex: 33413
{

	// Fields
	[CompilerGenerated]
	private int <OpenStreamCount>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <MaxOpenStreams>k__BackingField; // 0x14
	[CompilerGenerated]
	private long <CacheSize>k__BackingField; // 0x18
	[CompilerGenerated]
	private long <MaxCacheSize>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <CachedItemsCount>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <AsyncRequestCount>k__BackingField; // 0x2C
	[CompilerGenerated]
	private int <PendingCallbackCount>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <PendingQueueRequests>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <ActiveReadingStreams>k__BackingField; // 0x38

	// Properties
	public int OpenStreamCount { get; set; }
	public int MaxOpenStreams { get; set; }
	public long CacheSize { get; set; }
	public long MaxCacheSize { get; set; }
	public int CachedItemsCount { get; set; }
	public int AsyncRequestCount { get; set; }
	public int PendingCallbackCount { get; set; }
	public int PendingQueueRequests { get; set; }
	public int ActiveReadingStreams { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x59395EC Offset: 0x59395EC VA: 0x59395EC
	public int get_OpenStreamCount() { }

	[CompilerGenerated]
	// RVA: 0x59395F4 Offset: 0x59395F4 VA: 0x59395F4
	public void set_OpenStreamCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x59395FC Offset: 0x59395FC VA: 0x59395FC
	public int get_MaxOpenStreams() { }

	[CompilerGenerated]
	// RVA: 0x5939604 Offset: 0x5939604 VA: 0x5939604
	public void set_MaxOpenStreams(int value) { }

	[CompilerGenerated]
	// RVA: 0x593960C Offset: 0x593960C VA: 0x593960C
	public long get_CacheSize() { }

	[CompilerGenerated]
	// RVA: 0x5939614 Offset: 0x5939614 VA: 0x5939614
	public void set_CacheSize(long value) { }

	[CompilerGenerated]
	// RVA: 0x593961C Offset: 0x593961C VA: 0x593961C
	public long get_MaxCacheSize() { }

	[CompilerGenerated]
	// RVA: 0x5939624 Offset: 0x5939624 VA: 0x5939624
	public void set_MaxCacheSize(long value) { }

	[CompilerGenerated]
	// RVA: 0x593962C Offset: 0x593962C VA: 0x593962C
	public int get_CachedItemsCount() { }

	[CompilerGenerated]
	// RVA: 0x5939634 Offset: 0x5939634 VA: 0x5939634
	public void set_CachedItemsCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x593963C Offset: 0x593963C VA: 0x593963C
	public int get_AsyncRequestCount() { }

	[CompilerGenerated]
	// RVA: 0x5939644 Offset: 0x5939644 VA: 0x5939644
	public void set_AsyncRequestCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x593964C Offset: 0x593964C VA: 0x593964C
	public int get_PendingCallbackCount() { }

	[CompilerGenerated]
	// RVA: 0x5939654 Offset: 0x5939654 VA: 0x5939654
	public void set_PendingCallbackCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x593965C Offset: 0x593965C VA: 0x593965C
	public int get_PendingQueueRequests() { }

	[CompilerGenerated]
	// RVA: 0x5939664 Offset: 0x5939664 VA: 0x5939664
	public void set_PendingQueueRequests(int value) { }

	[CompilerGenerated]
	// RVA: 0x593966C Offset: 0x593966C VA: 0x593966C
	public int get_ActiveReadingStreams() { }

	[CompilerGenerated]
	// RVA: 0x5939674 Offset: 0x5939674 VA: 0x5939674
	public void set_ActiveReadingStreams(int value) { }

	// RVA: 0x593967C Offset: 0x593967C VA: 0x593967C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 33414
{

	// Fields
	public UGCVFSIOManager <>4__this; // 0x10
	public UGCVFSIOManager.AsyncRequestInfo requestInfo; // 0x18

	// Methods

	// RVA: 0x59385A4 Offset: 0x59385A4 VA: 0x59385A4
	public void .ctor() { }

	// RVA: 0x5939684 Offset: 0x5939684 VA: 0x5939684
	internal void <StartAsyncRead>b__0(IAsyncResult asyncResult) { }
}
