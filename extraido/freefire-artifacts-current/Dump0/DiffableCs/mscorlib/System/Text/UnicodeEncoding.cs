// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public class UnicodeEncoding : Encoding // TypeDefIndex: 40439
{

	// Fields
	internal static readonly UnicodeEncoding s_bigEndianDefault; // 0x0
	internal static readonly UnicodeEncoding s_littleEndianDefault; // 0x8
	private static readonly byte[] s_bigEndianPreamble; // 0x10
	private static readonly byte[] s_littleEndianPreamble; // 0x18
	internal bool isThrowException; // 0x38
	internal bool bigEndian; // 0x39
	internal bool byteOrderMark; // 0x3A
	private static readonly ulong highLowPatternMask; // 0x20

	// Properties
	public override ReadOnlySpan<byte> Preamble { get; }

	// Methods

	// RVA: 0x89BE2DC Offset: 0x89BE2DC VA: 0x89BE2DC
	public void .ctor() { }

	// RVA: 0x89BE314 Offset: 0x89BE314 VA: 0x89BE314
	public void .ctor(bool bigEndian, bool byteOrderMark) { }

	// RVA: 0x89BE368 Offset: 0x89BE368 VA: 0x89BE368
	public void .ctor(bool bigEndian, bool byteOrderMark, bool throwOnInvalidBytes) { }

	// RVA: 0x89BE3E8 Offset: 0x89BE3E8 VA: 0x89BE3E8 Slot: 5
	internal override void SetDefaultFallbacks() { }

	// RVA: 0x89BE4DC Offset: 0x89BE4DC VA: 0x89BE4DC Slot: 13
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x89BE6A4 Offset: 0x89BE6A4 VA: 0x89BE6A4 Slot: 12
	public override int GetByteCount(string s) { }

	[CLSCompliant(false)]
	// RVA: 0x89BE74C Offset: 0x89BE74C VA: 0x89BE74C Slot: 14
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x89BE860 Offset: 0x89BE860 VA: 0x89BE860 Slot: 20
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x89BEAD8 Offset: 0x89BEAD8 VA: 0x89BEAD8 Slot: 18
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x89BED74 Offset: 0x89BED74 VA: 0x89BED74 Slot: 22
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x89BEEC8 Offset: 0x89BEEC8 VA: 0x89BEEC8 Slot: 23
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliant(false)]
	// RVA: 0x89BF090 Offset: 0x89BF090 VA: 0x89BF090 Slot: 24
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x89BF1A4 Offset: 0x89BF1A4 VA: 0x89BF1A4 Slot: 27
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x89BF444 Offset: 0x89BF444 VA: 0x89BF444 Slot: 28
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x89BF598 Offset: 0x89BF598 VA: 0x89BF598 Slot: 37
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x89BF788 Offset: 0x89BF788 VA: 0x89BF788 Slot: 15
	internal override int GetByteCount(char* chars, int count, EncoderNLS encoder) { }

	// RVA: 0x89BFD34 Offset: 0x89BFD34 VA: 0x89BFD34 Slot: 21
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	// RVA: 0x89C04A4 Offset: 0x89C04A4 VA: 0x89C04A4 Slot: 25
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	// RVA: 0x89C0C00 Offset: 0x89C0C00 VA: 0x89C0C00 Slot: 29
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	// RVA: 0x89C15B4 Offset: 0x89C15B4 VA: 0x89C15B4 Slot: 33
	public override Encoder GetEncoder() { }

	// RVA: 0x89C161C Offset: 0x89C161C VA: 0x89C161C Slot: 32
	public override Decoder GetDecoder() { }

	// RVA: 0x89C1684 Offset: 0x89C1684 VA: 0x89C1684 Slot: 6
	public override byte[] GetPreamble() { }

	// RVA: 0x89C176C Offset: 0x89C176C VA: 0x89C176C Slot: 7
	public override ReadOnlySpan<byte> get_Preamble() { }

	// RVA: 0x89C18EC Offset: 0x89C18EC VA: 0x89C18EC Slot: 34
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x89C1A08 Offset: 0x89C1A08 VA: 0x89C1A08 Slot: 35
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x89C1B2C Offset: 0x89C1B2C VA: 0x89C1B2C Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x89C1C78 Offset: 0x89C1C78 VA: 0x89C1C78 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89C1D30 Offset: 0x89C1D30 VA: 0x89C1D30
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class Decoder : DecoderNLS // TypeDefIndex: 40438
{

	// Fields
	internal int lastByte; // 0x30
	internal char lastChar; // 0x34

	// Properties
	internal override bool HasState { get; }

	// Methods

	// RVA: 0x89C1EAC Offset: 0x89C1EAC VA: 0x89C1EAC
	public void .ctor(UnicodeEncoding encoding) { }

	// RVA: 0x89C1EBC Offset: 0x89C1EBC VA: 0x89C1EBC Slot: 4
	public override void Reset() { }

	// RVA: 0x89C1F08 Offset: 0x89C1F08 VA: 0x89C1F08 Slot: 13
	internal override bool get_HasState() { }
}
