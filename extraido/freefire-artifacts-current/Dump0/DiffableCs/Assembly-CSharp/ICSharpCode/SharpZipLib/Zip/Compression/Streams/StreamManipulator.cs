// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression.Streams
public class StreamManipulator // TypeDefIndex: 1236
{

	// Fields
	private byte[] window_; // 0x10
	private int windowStart_; // 0x18
	private int windowEnd_; // 0x1C
	private uint buffer_; // 0x20
	private int bitsInBuffer_; // 0x24

	// Properties
	public int AvailableBits { get; }
	public int AvailableBytes { get; }
	public bool IsNeedingInput { get; }

	// Methods

	// RVA: 0x1CD7B4C Offset: 0x1CD7B4C VA: 0x1CD7B4C
	public void .ctor() { }

	// RVA: 0x1CD7DE0 Offset: 0x1CD7DE0 VA: 0x1CD7DE0
	public int PeekBits(int bitCount) { }

	// RVA: 0x1CD7E94 Offset: 0x1CD7E94 VA: 0x1CD7E94
	public void DropBits(int bitCount) { }

	// RVA: 0x1CDE388 Offset: 0x1CDE388 VA: 0x1CDE388
	public int GetBits(int bitCount) { }

	// RVA: 0x1CDE43C Offset: 0x1CDE43C VA: 0x1CDE43C
	public int get_AvailableBits() { }

	// RVA: 0x1CDA744 Offset: 0x1CDA744 VA: 0x1CDA744
	public int get_AvailableBytes() { }

	// RVA: 0x1CD9120 Offset: 0x1CD9120 VA: 0x1CD9120
	public void SkipToByteBoundary() { }

	// RVA: 0x1CD92A8 Offset: 0x1CD92A8 VA: 0x1CD92A8
	public bool get_IsNeedingInput() { }

	// RVA: 0x1CDE1BC Offset: 0x1CDE1BC VA: 0x1CDE1BC
	public int CopyBytes(byte[] output, int offset, int length) { }

	// RVA: 0x1CD7C58 Offset: 0x1CD7C58 VA: 0x1CD7C58
	public void Reset() { }

	// RVA: 0x1CDA0B0 Offset: 0x1CDA0B0 VA: 0x1CDA0B0
	public void SetInput(byte[] buffer, int offset, int count) { }
}
