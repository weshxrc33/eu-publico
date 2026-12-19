// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public sealed class BitSource // TypeDefIndex: 43063
{

	// Fields
	private readonly byte[] bytes; // 0x10
	private int byteOffset; // 0x18
	private int bitOffset; // 0x1C

	// Properties
	public int BitOffset { get; }
	public int ByteOffset { get; }

	// Methods

	// RVA: 0x8ED6420 Offset: 0x8ED6420 VA: 0x8ED6420
	public void .ctor(byte[] bytes) { }

	// RVA: 0x8EDF8DC Offset: 0x8EDF8DC VA: 0x8EDF8DC
	public int get_BitOffset() { }

	// RVA: 0x8EDF8E4 Offset: 0x8EDF8E4 VA: 0x8EDF8E4
	public int get_ByteOffset() { }

	// RVA: 0x8ED7E94 Offset: 0x8ED7E94 VA: 0x8ED7E94
	public int readBits(int numBits) { }

	// RVA: 0x8ED7D94 Offset: 0x8ED7D94 VA: 0x8ED7D94
	public int available() { }
}
