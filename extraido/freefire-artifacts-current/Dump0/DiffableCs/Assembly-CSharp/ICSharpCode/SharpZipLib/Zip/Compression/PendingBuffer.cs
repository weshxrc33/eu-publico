// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression
public class PendingBuffer // TypeDefIndex: 1231
{

	// Fields
	private byte[] buffer_; // 0x10
	private int start; // 0x18
	private int end; // 0x1C
	private uint bits; // 0x20
	private int bitCount; // 0x24

	// Properties
	public int BitCount { get; }
	public bool IsFlushed { get; }

	// Methods

	// RVA: 0x1CDBFE0 Offset: 0x1CDBFE0 VA: 0x1CDBFE0
	public void .ctor() { }

	// RVA: 0x1CD7974 Offset: 0x1CD7974 VA: 0x1CD7974
	public void .ctor(int bufferSize) { }

	// RVA: 0x1CD2668 Offset: 0x1CD2668 VA: 0x1CD2668
	public void Reset() { }

	// RVA: 0x1CDC050 Offset: 0x1CDC050 VA: 0x1CDC050
	public void WriteByte(int value) { }

	// RVA: 0x1CD68F0 Offset: 0x1CD68F0 VA: 0x1CD68F0
	public void WriteShort(int value) { }

	// RVA: 0x1CDC090 Offset: 0x1CDC090 VA: 0x1CDC090
	public void WriteInt(int value) { }

	// RVA: 0x1CD695C Offset: 0x1CD695C VA: 0x1CD695C
	public void WriteBlock(byte[] block, int offset, int length) { }

	// RVA: 0x1CDC154 Offset: 0x1CDC154 VA: 0x1CDC154
	public int get_BitCount() { }

	// RVA: 0x1CD35B4 Offset: 0x1CD35B4 VA: 0x1CD35B4
	public void AlignToByte() { }

	// RVA: 0x1CD3510 Offset: 0x1CD3510 VA: 0x1CD3510
	public void WriteBits(int b, int count) { }

	// RVA: 0x1CD3240 Offset: 0x1CD3240 VA: 0x1CD3240
	public void WriteShortMSB(int s) { }

	// RVA: 0x1CD2884 Offset: 0x1CD2884 VA: 0x1CD2884
	public bool get_IsFlushed() { }

	// RVA: 0x1CD32C8 Offset: 0x1CD32C8 VA: 0x1CD32C8
	public int Flush(byte[] output, int offset, int length) { }

	// RVA: 0x1CDC15C Offset: 0x1CDC15C VA: 0x1CDC15C
	public byte[] ToByteArray() { }
}
