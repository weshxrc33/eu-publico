// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResDownloadFileLoader : ResWithTempFileLoader // TypeDefIndex: 39168
{

	// Fields
	public UnityWebRequest HttpReq; // 0x70
	public ResDownloadType DownloadType; // 0x78
	public Action<UnityWebRequest, ResWithTempFileLoader> OnLoaded; // 0x80
	private long m_DataIndex; // 0x88
	protected FileStream m_TempFileStream; // 0x90
	protected readonly object m_TempFileLock; // 0x98
	protected long m_TempFileLength; // 0xA0
	protected SHA1CryptoServiceProvider m_HashWorker; // 0xA8
	protected byte[] m_HashBuffer; // 0xB0
	protected bool m_NeedHashTemp; // 0xB8
	protected const int GETDATA_TIKECOUNT = 5;
	private int m_curTick; // 0xBC

	// Properties
	public override long CELL_SIZE { get; }

	// Methods

	// RVA: 0x7211454 Offset: 0x7211454 VA: 0x7211454 Slot: 16
	public override long get_CELL_SIZE() { }

	// RVA: 0x721145C Offset: 0x721145C VA: 0x721145C Slot: 7
	protected override void OnStart(float time) { }

	// RVA: 0x7211A24 Offset: 0x7211A24 VA: 0x7211A24 Slot: 10
	public override bool HasStarted() { }

	// RVA: 0x7211A44 Offset: 0x7211A44 VA: 0x7211A44 Slot: 6
	public override bool IsFinished() { }

	// RVA: 0x7211A58 Offset: 0x7211A58 VA: 0x7211A58 Slot: 4
	public override long GetDownloadingSize() { }

	// RVA: 0x7211A60 Offset: 0x7211A60 VA: 0x7211A60 Slot: 8
	protected override void OnDispose() { }

	// RVA: 0x7211BE0 Offset: 0x7211BE0 VA: 0x7211BE0 Slot: 9
	protected override void OnNotify() { }

	// RVA: 0x7211DD0 Offset: 0x7211DD0 VA: 0x7211DD0 Slot: 11
	protected override void OnUpdate(float time) { }

	// RVA: 0x7211908 Offset: 0x7211908 VA: 0x7211908
	private void GetFileByReq() { }

	// RVA: 0x72124F0 Offset: 0x72124F0 VA: 0x72124F0 Slot: 17
	protected virtual void ClearFileStream() { }

	// RVA: 0x7211B34 Offset: 0x7211B34 VA: 0x7211B34
	protected void ClearHashWorker() { }

	// RVA: 0x7212648 Offset: 0x7212648 VA: 0x7212648 Slot: 18
	protected virtual void CollectDataAndClearFileStream() { }

	// RVA: 0x7212A80 Offset: 0x7212A80 VA: 0x7212A80 Slot: 13
	public override void OnPause() { }

	// RVA: 0x7212ADC Offset: 0x7212ADC VA: 0x7212ADC Slot: 14
	public override long NeedDownloadSize() { }

	// RVA: 0x7212AE4 Offset: 0x7212AE4 VA: 0x7212AE4
	public void .ctor() { }
}
