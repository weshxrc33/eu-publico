// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class StreamingDownloadHandler : DownloadHandlerScript // TypeDefIndex: 39049
{

	// Fields
	private const int MEM_POOL_MAX_SIZE = 1;
	private static Queue<byte[]> m_BufferPool; // 0x0
	private byte[] m_DataBuffer; // 0x18
	private int m_UnreadDataLength; // 0x20
	private bool m_HasUnReadData; // 0x24

	// Properties
	public int DownloadedSize { get; }
	public byte[] AllDownloadData { get; }

	// Methods

	// RVA: 0x71BF8F4 Offset: 0x71BF8F4 VA: 0x71BF8F4
	public int get_DownloadedSize() { }

	// RVA: 0x71BF8FC Offset: 0x71BF8FC VA: 0x71BF8FC
	public byte[] get_AllDownloadData() { }

	// RVA: 0x71BE9DC Offset: 0x71BE9DC VA: 0x71BE9DC
	public void .ctor() { }

	// RVA: 0x71BF904 Offset: 0x71BF904 VA: 0x71BF904
	public static void ClearPool() { }

	// RVA: 0x71BF1A8 Offset: 0x71BF1A8 VA: 0x71BF1A8
	public void ClearDownloadedData() { }

	// RVA: 0x71BF998 Offset: 0x71BF998 VA: 0x71BF998 Slot: 7
	protected override byte[] GetData() { }

	// RVA: 0x71BF9A0 Offset: 0x71BF9A0 VA: 0x71BF9A0
	public byte[] GetUnreadData(out int size) { }

	// RVA: 0x71BF9CC Offset: 0x71BF9CC VA: 0x71BF9CC Slot: 9
	protected override bool ReceiveData(byte[] incomingDataSegment, int incomingDataLength) { }

	// RVA: 0x71BFB3C Offset: 0x71BFB3C VA: 0x71BFB3C
	private void EnsureCapacity(int size) { }

	// RVA: 0x71BFBF4 Offset: 0x71BFBF4 VA: 0x71BFBF4
	private static void .cctor() { }
}
