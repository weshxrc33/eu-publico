// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class MultiThreadDownloadHanlder : DownloadHandlerScript // TypeDefIndex: 39171
{

	// Fields
	private Action<byte[], uint, int> m_OnComplete; // 0x18
	public uint DataIndex; // 0x20
	public static Dictionary<int, MemoryStream> REUSED_MEM_MAP; // 0x0
	public static MemoryStream REUSED_MEM; // 0x8
	private MemoryStream reused_download_data; // 0x28
	private MemoryStream download_data; // 0x30
	private int download_size; // 0x38
	private bool should_reused_mem; // 0x3C
	private bool m_ReuseUseMap; // 0x3D
	private long m_CellSize; // 0x40

	// Methods

	// RVA: 0x7214034 Offset: 0x7214034 VA: 0x7214034
	public void .ctor(Action<byte[], uint, int> complete_callback, int download_type, uint index, bool should_reusememorydata, long cell_size, bool useMap = true) { }

	// RVA: 0x721437C Offset: 0x721437C VA: 0x721437C
	private MemoryStream GetMemoryData() { }

	// RVA: 0x7214398 Offset: 0x7214398 VA: 0x7214398
	private bool IsMemoryStreamValid() { }

	// RVA: 0x7214418 Offset: 0x7214418 VA: 0x7214418
	private void ClearMemoryData() { }

	// RVA: 0x72145B4 Offset: 0x72145B4 VA: 0x72145B4 Slot: 7
	protected override byte[] GetData() { }

	// RVA: 0x7214604 Offset: 0x7214604 VA: 0x7214604 Slot: 9
	protected override bool ReceiveData(byte[] remote_data, int dataLength) { }

	// RVA: 0x72147CC Offset: 0x72147CC VA: 0x72147CC Slot: 12
	protected override void CompleteContent() { }

	// RVA: 0x72149CC Offset: 0x72149CC VA: 0x72149CC
	private static void .cctor() { }
}
