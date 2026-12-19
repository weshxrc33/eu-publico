// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResFileLoader // TypeDefIndex: 39163
{

	// Fields
	protected const long HTTP_OK = 200;
	protected const long HTTP_PartialOK = 206;
	public static readonly string ERR_OK; // 0x0
	public static readonly string ERR_SAVE_TEMP_FAILED; // 0x8
	public static readonly string ERR_TIME_OUT; // 0x10
	public static readonly string ERR_READ_FAILED; // 0x18
	public static readonly string ERR_UNZIP_FAILED; // 0x20
	public static readonly string ERR_INSUFFICIENT_STORAGE; // 0x28
	public static readonly string ERR_MULTIDOWNLOAD_NOTEMPFILECONFIG; // 0x30
	public static readonly string ERR_DOWNLOAD_ERROR; // 0x38
	private static readonly Dictionary<string, int> ErrorMapping; // 0x40
	public ResFileLoaderState State; // 0x10
	public string FullPath; // 0x18
	public string RelativePath; // 0x20
	public int RetryCount; // 0x28
	public long TotalSize; // 0x30
	public string RequestError; // 0x38
	public ResVersionInfo.FileInfo FileInfo; // 0x40
	public bool IsInBackGround; // 0x48
	protected float m_LastProgress; // 0x4C

	// Methods

	// RVA: 0x720B5C4 Offset: 0x720B5C4 VA: 0x720B5C4
	public static ResErrorCode MapToErrorCode(string error) { }

	// RVA: 0x72107C8 Offset: 0x72107C8 VA: 0x72107C8
	public static bool CheckHttpResposeCode(long response_code) { }

	// RVA: 0x72107DC Offset: 0x72107DC VA: 0x72107DC
	public static bool IsDiskFull(ResFileLoader loader) { }

	// RVA: 0x721086C Offset: 0x721086C VA: 0x721086C
	public void .ctor() { }

	// RVA: 0x7210894 Offset: 0x7210894 VA: 0x7210894
	public void Start(float time) { }

	// RVA: 0x721095C Offset: 0x721095C VA: 0x721095C
	public void Notify() { }

	// RVA: 0x721098C Offset: 0x721098C VA: 0x721098C
	public void Dispose() { }

	// RVA: 0x72109BC Offset: 0x72109BC VA: 0x72109BC
	public float UpdateProgress(float time) { }

	// RVA: 0x7210A3C Offset: 0x7210A3C VA: 0x7210A3C
	public float UpdateProgressInThread(float time) { }

	// RVA: 0x7210ABC Offset: 0x7210ABC VA: 0x7210ABC Slot: 4
	public virtual long GetDownloadingSize() { }

	// RVA: 0x7210AE8 Offset: 0x7210AE8 VA: 0x7210AE8
	protected void SetRequestError(string error) { }

	// RVA: 0x7210AF0 Offset: 0x7210AF0 VA: 0x7210AF0
	public bool HaveError() { }

	// RVA: 0x7210B10 Offset: 0x7210B10 VA: 0x7210B10 Slot: 5
	public virtual bool IsTimeout(float time) { }

	// RVA: 0x7210B18 Offset: 0x7210B18 VA: 0x7210B18 Slot: 6
	public virtual bool IsFinished() { }

	// RVA: 0x7210B20 Offset: 0x7210B20 VA: 0x7210B20 Slot: 7
	protected virtual void OnStart(float time) { }

	// RVA: 0x7210B24 Offset: 0x7210B24 VA: 0x7210B24 Slot: 8
	protected virtual void OnDispose() { }

	// RVA: 0x7210B28 Offset: 0x7210B28 VA: 0x7210B28 Slot: 9
	protected virtual void OnNotify() { }

	// RVA: 0x7210B2C Offset: 0x7210B2C VA: 0x7210B2C Slot: 10
	public virtual bool HasStarted() { }

	// RVA: 0x7210B34 Offset: 0x7210B34 VA: 0x7210B34 Slot: 11
	protected virtual void OnUpdate(float time) { }

	// RVA: 0x7210B38 Offset: 0x7210B38 VA: 0x7210B38 Slot: 12
	protected virtual void OnUpdateInThread(float time) { }

	// RVA: 0x7210B3C Offset: 0x7210B3C VA: 0x7210B3C Slot: 13
	public virtual void OnPause() { }

	// RVA: 0x7210B40 Offset: 0x7210B40 VA: 0x7210B40 Slot: 14
	public virtual long NeedDownloadSize() { }

	// RVA: 0x7210B48 Offset: 0x7210B48 VA: 0x7210B48 Slot: 15
	public virtual bool IsSupportBackground() { }

	// RVA: 0x7210B50 Offset: 0x7210B50 VA: 0x7210B50
	private static void .cctor() { }
}
