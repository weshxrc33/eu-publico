// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public struct PackedStringsSettings // TypeDefIndex: 39222
{

	// Fields
	public byte SuffixBits; // 0x0
	public byte SuffixAlign; // 0x1
	public byte StrLenBytes; // 0x2
	public uint PrefixMask; // 0x4
	public uint SuffixMask; // 0x8
	public int MaxPrefixIndex; // 0xC
	public int MaxSuffixOffset; // 0x10
	public int MaxSuffixLength; // 0x14
	public int MaxPrefixLength; // 0x18
	public static readonly PackedStringsSettings Default; // 0x0

	// Methods

	// RVA: 0x728CEAC Offset: 0x728CEAC VA: 0x728CEAC
	public void .ctor(byte suffixBits, byte suffixAlign = 1, byte strLenBytes = 1) { }

	// RVA: 0x728CF2C Offset: 0x728CF2C VA: 0x728CF2C
	private static void .cctor() { }
}
