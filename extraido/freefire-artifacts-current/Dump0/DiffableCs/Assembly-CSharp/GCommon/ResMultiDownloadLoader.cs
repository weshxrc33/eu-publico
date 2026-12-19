// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResMultiDownloadLoader : ResWithTempFileLoader, ICopyToBackground // TypeDefIndex: 39172
{

	// Fields
	public ResDownloadType DownloadType; // 0x70
	public Action<UnityWebRequest, ResWithTempFileLoader> OnLoaded; // 0x78
	public bool NeedInitFileLength; // 0x80
	public static readonly string ERR_CELL_DOWNLOAD_FAILED; // 0x0
	protected FileStream m_TempFileStream; // 0x88
	protected readonly object m_TempFileLock; // 0x90
	protected long m_TempFileLength; // 0x98
	protected long m_DownloadingSize; // 0xA0
	protected long m_LastDownloadedSize; // 0xA8
	protected SHA1CryptoServiceProvider m_HashWorker; // 0xB0
	protected byte[] m_HashBuffer; // 0xB8
	protected bool m_NeedHashTemp; // 0xC0
	protected FileStream m_FlagStream; // 0xC8
	protected BitArrayRich m_TempFlag; // 0xD0
	protected BitArrayRich m_RunningFlag; // 0xD8
	protected int m_MaxReqCount; // 0xE0
	protected uint m_CellCount; // 0xE4
	protected int m_CellDownloadRetryCount; // 0xE8
	private List<UnityWebRequest> m_RunningReq; // 0xF0
	private List<UnityWebRequest> m_FinishedReq; // 0xF8
	protected uint m_NextDownloadIndex; // 0x100
	protected bool m_Started; // 0x104
	protected const float REQ_TIMEOUT_SECOUNDS = 60;
	protected const float TIMEOUT_SECOUNDS = 90;
	protected float m_GCIndex; // 0x108
	public static int Loader_Count; // 0x8
	protected bool m_ShouldReuseMemory; // 0x10C
	protected bool m_ShouldOverrideWithFull; // 0x10D
	protected bool m_ShouldReuseMap; // 0x10E

	// Properties
	public override long CELL_SIZE { get; }

	// Methods

	// RVA: 0x7214A60 Offset: 0x7214A60 VA: 0x7214A60 Slot: 16
	public override long get_CELL_SIZE() { }

	// RVA: 0x7214A68 Offset: 0x7214A68 VA: 0x7214A68
	public void .ctor(int mex_req_count, bool should_reuse_mem = false, bool should_override_with_full = false, int gc_index = 0, bool reuse_map = true) { }

	// RVA: 0x7214BA8 Offset: 0x7214BA8 VA: 0x7214BA8 Slot: 7
	protected override void OnStart(float time) { }

	// RVA: 0x72156A0 Offset: 0x72156A0 VA: 0x72156A0 Slot: 18
	protected virtual void GetFileWithIndex(float time, uint cell_index) { }

	// RVA: 0x7215AA8 Offset: 0x7215AA8 VA: 0x7215AA8
	protected void PrepareHashAndTempIndex() { }

	// RVA: 0x7215D0C Offset: 0x7215D0C VA: 0x7215D0C Slot: 10
	public override bool HasStarted() { }

	// RVA: 0x7215D14 Offset: 0x7215D14 VA: 0x7215D14 Slot: 6
	public override bool IsFinished() { }

	// RVA: 0x7215D3C Offset: 0x7215D3C VA: 0x7215D3C Slot: 4
	public override long GetDownloadingSize() { }

	// RVA: 0x7215D48 Offset: 0x7215D48 VA: 0x7215D48 Slot: 8
	protected override void OnDispose() { }

	// RVA: 0x721618C Offset: 0x721618C VA: 0x721618C Slot: 11
	protected override void OnUpdate(float time) { }

	// RVA: 0x72169B8 Offset: 0x72169B8 VA: 0x72169B8
	protected void SaveFlagFile() { }

	// RVA: 0x7216B0C Offset: 0x7216B0C VA: 0x7216B0C Slot: 19
	protected virtual void OnRequestComplete(byte[] buffer, uint index, int download_size) { }

	// RVA: 0x721728C Offset: 0x721728C VA: 0x721728C
	protected void CollectDataAndClearFileStream() { }

	// RVA: 0x72175F0 Offset: 0x72175F0 VA: 0x72175F0 Slot: 20
	protected virtual void ClearFileStream() { }

	// RVA: 0x7216108 Offset: 0x7216108 VA: 0x7216108
	protected void ClearHashWorker() { }

	// RVA: 0x7217908 Offset: 0x7217908 VA: 0x7217908
	protected void ClearFlagFile() { }

	// RVA: 0x7217A14 Offset: 0x7217A14 VA: 0x7217A14 Slot: 9
	protected override void OnNotify() { }

	// RVA: 0x7217AE4 Offset: 0x7217AE4 VA: 0x7217AE4 Slot: 14
	public override long NeedDownloadSize() { }

	// RVA: 0x7217AEC Offset: 0x7217AEC VA: 0x7217AEC Slot: 13
	public override void OnPause() { }

	// RVA: 0x7217B48 Offset: 0x7217B48 VA: 0x7217B48 Slot: 17
	public ResFileLoader CopyToBackGroundLoader() { }

	// RVA: 0x7217E44 Offset: 0x7217E44 VA: 0x7217E44
	private static void .cctor() { }
}
