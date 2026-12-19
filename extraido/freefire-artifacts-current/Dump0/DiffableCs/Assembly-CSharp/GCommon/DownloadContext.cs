// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class DownloadContext // TypeDefIndex: 39184
{

	// Fields
	public ResDownloadType DownloadType; // 0x10
	public Action<ResErrorCode, ResDownloadType> FinishedCallBack; // 0x18
	public ResUpdaterProgressMonitor UpdateProgressMonitor; // 0x20
	public ResFileLoaderController LoaderController; // 0x28
	public ResErrorCode LastError; // 0x30
	[CompilerGenerated]
	private EDownloadContextState <State>k__BackingField; // 0x34
	public long TotalNeedDownloadSize; // 0x38
	public long TotalRequireSize; // 0x40

	// Properties
	public EDownloadContextState State { get; set; }
	public bool IsPaused { get; }
	public bool IsFinished { get; }
	public bool IsStarted { get; }
	public bool IsLoaderControllerFinished { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x721C81C Offset: 0x721C81C VA: 0x721C81C
	public EDownloadContextState get_State() { }

	[CompilerGenerated]
	// RVA: 0x721C824 Offset: 0x721C824 VA: 0x721C824
	protected void set_State(EDownloadContextState value) { }

	// RVA: 0x721C82C Offset: 0x721C82C VA: 0x721C82C
	public bool get_IsPaused() { }

	// RVA: 0x721C83C Offset: 0x721C83C VA: 0x721C83C
	public bool get_IsFinished() { }

	// RVA: 0x721C84C Offset: 0x721C84C VA: 0x721C84C
	public bool get_IsStarted() { }

	// RVA: 0x721C85C Offset: 0x721C85C VA: 0x721C85C
	public bool get_IsLoaderControllerFinished() { }

	// RVA: 0x721C914 Offset: 0x721C914 VA: 0x721C914
	public void .ctor(ResDownloadType type, int maxLoaderCountSimultaneously) { }

	// RVA: 0x721C9E4 Offset: 0x721C9E4 VA: 0x721C9E4 Slot: 4
	public virtual void Clear() { }

	// RVA: 0x721CA28 Offset: 0x721CA28 VA: 0x721CA28
	public void InitContext() { }

	// RVA: 0x721CA58 Offset: 0x721CA58 VA: 0x721CA58
	public void AddLoader(ResFileLoader load, bool is_Retry = false, long progress_size = -1, bool needMultiThread = false) { }

	// RVA: 0x721CB00 Offset: 0x721CB00 VA: 0x721CB00 Slot: 5
	public virtual void PauseDownload(bool isPause, bool is_auto_pause = false) { }

	// RVA: 0x721CB68 Offset: 0x721CB68 VA: 0x721CB68 Slot: 6
	public virtual void StartDownload(Action<ResErrorCode, ResDownloadType> callback) { }

	// RVA: 0x721CCF4 Offset: 0x721CCF4 VA: 0x721CCF4 Slot: 7
	public virtual void InvokeFinishCallBack() { }

	// RVA: 0x721CEE4 Offset: 0x721CEE4 VA: 0x721CEE4
	public void Update(float time) { }

	// RVA: 0x721D008 Offset: 0x721D008 VA: 0x721D008
	public bool HaveEnoughStorage() { }
}
