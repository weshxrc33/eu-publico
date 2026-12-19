// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public class UTF8Encoding : Encoding // TypeDefIndex: 40437
{

	// Fields
	internal static readonly UTF8Encoding.UTF8EncodingSealed s_default; // 0x0
	internal static readonly byte[] s_preamble; // 0x8
	internal readonly bool _emitUTF8Identifier; // 0x38
	private bool _isThrowException; // 0x39

	// Properties
	public override ReadOnlySpan<byte> Preamble { get; }

	// Methods

	// RVA: 0x89BA774 Offset: 0x89BA774 VA: 0x89BA774
	public void .ctor() { }

	// RVA: 0x89BA7A0 Offset: 0x89BA7A0 VA: 0x89BA7A0
	public void .ctor(bool encoderShouldEmitUTF8Identifier) { }

	// RVA: 0x89BA7D4 Offset: 0x89BA7D4 VA: 0x89BA7D4
	public void .ctor(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes) { }

	// RVA: 0x89BA83C Offset: 0x89BA83C VA: 0x89BA83C Slot: 5
	internal override void SetDefaultFallbacks() { }

	// RVA: 0x89BA930 Offset: 0x89BA930 VA: 0x89BA930 Slot: 13
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x89BAAF8 Offset: 0x89BAAF8 VA: 0x89BAAF8 Slot: 12
	public override int GetByteCount(string chars) { }

	[CLSCompliant(false)]
	// RVA: 0x89BABA0 Offset: 0x89BABA0 VA: 0x89BABA0 Slot: 14
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x89BACB4 Offset: 0x89BACB4 VA: 0x89BACB4 Slot: 20
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x89BAF2C Offset: 0x89BAF2C VA: 0x89BAF2C Slot: 18
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x89BB1C8 Offset: 0x89BB1C8 VA: 0x89BB1C8 Slot: 22
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x89BB31C Offset: 0x89BB31C VA: 0x89BB31C Slot: 23
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliant(false)]
	// RVA: 0x89BB4E4 Offset: 0x89BB4E4 VA: 0x89BB4E4 Slot: 24
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x89BB5F8 Offset: 0x89BB5F8 VA: 0x89BB5F8 Slot: 27
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x89BB898 Offset: 0x89BB898 VA: 0x89BB898 Slot: 28
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x89BB9EC Offset: 0x89BB9EC VA: 0x89BB9EC Slot: 37
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x89BBBDC Offset: 0x89BBBDC VA: 0x89BBBDC Slot: 15
	internal override int GetByteCount(char* chars, int count, EncoderNLS baseEncoder) { }

	// RVA: 0x89BC22C Offset: 0x89BC22C VA: 0x89BC22C
	private static int PtrDiff(char* a, char* b) { }

	// RVA: 0x89BC238 Offset: 0x89BC238 VA: 0x89BC238
	private static int PtrDiff(byte* a, byte* b) { }

	// RVA: 0x89BC218 Offset: 0x89BC218 VA: 0x89BC218
	private static bool InRange(int ch, int start, int end) { }

	// RVA: 0x89BC240 Offset: 0x89BC240 VA: 0x89BC240 Slot: 21
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS baseEncoder) { }

	// RVA: 0x89BC9FC Offset: 0x89BC9FC VA: 0x89BC9FC Slot: 25
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	// RVA: 0x89BCF8C Offset: 0x89BCF8C VA: 0x89BCF8C Slot: 29
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	// RVA: 0x89BD6A0 Offset: 0x89BD6A0 VA: 0x89BD6A0
	private bool FallbackInvalidByteSequence(ref byte* pSrc, int ch, DecoderFallbackBuffer fallback, ref char* pTarget) { }

	// RVA: 0x89BCF28 Offset: 0x89BCF28 VA: 0x89BCF28
	private int FallbackInvalidByteSequence(byte* pSrc, int ch, DecoderFallbackBuffer fallback) { }

	// RVA: 0x89BD72C Offset: 0x89BD72C VA: 0x89BD72C
	private byte[] GetBytesUnknown(ref byte* pSrc, int ch) { }

	// RVA: 0x89BD97C Offset: 0x89BD97C VA: 0x89BD97C Slot: 32
	public override Decoder GetDecoder() { }

	// RVA: 0x89BD9EC Offset: 0x89BD9EC VA: 0x89BD9EC Slot: 33
	public override Encoder GetEncoder() { }

	// RVA: 0x89BDA5C Offset: 0x89BDA5C VA: 0x89BDA5C Slot: 34
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x89BDB78 Offset: 0x89BDB78 VA: 0x89BDB78 Slot: 35
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x89BDC94 Offset: 0x89BDC94 VA: 0x89BDC94 Slot: 6
	public override byte[] GetPreamble() { }

	// RVA: 0x89BDD3C Offset: 0x89BDD3C VA: 0x89BDD3C Slot: 7
	public override ReadOnlySpan<byte> get_Preamble() { }

	// RVA: 0x89BDE8C Offset: 0x89BDE8C VA: 0x89BDE8C Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x89BDF84 Offset: 0x89BDF84 VA: 0x89BDF84 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89BE008 Offset: 0x89BE008 VA: 0x89BE008
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class UTF8EncodingSealed : UTF8Encoding // TypeDefIndex: 40434
{

	// Properties
	public override ReadOnlySpan<byte> Preamble { get; }

	// Methods

	// RVA: 0x89BE120 Offset: 0x89BE120 VA: 0x89BE120
	public void .ctor(bool encoderShouldEmitUTF8Identifier) { }

	// RVA: 0x89BE198 Offset: 0x89BE198 VA: 0x89BE198 Slot: 7
	public override ReadOnlySpan<byte> get_Preamble() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class UTF8Encoder : EncoderNLS // TypeDefIndex: 40435
{

	// Fields
	internal int surrogateChar; // 0x38

	// Methods

	// RVA: 0x89BDA54 Offset: 0x89BDA54 VA: 0x89BDA54
	public void .ctor(UTF8Encoding encoding) { }

	// RVA: 0x89BE244 Offset: 0x89BE244 VA: 0x89BE244 Slot: 4
	public override void Reset() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class UTF8Decoder : DecoderNLS // TypeDefIndex: 40436
{

	// Fields
	internal int bits; // 0x30

	// Properties
	internal override bool HasState { get; }

	// Methods

	// RVA: 0x89BD9E4 Offset: 0x89BD9E4 VA: 0x89BD9E4
	public void .ctor(UTF8Encoding encoding) { }

	// RVA: 0x89BE288 Offset: 0x89BE288 VA: 0x89BE288 Slot: 4
	public override void Reset() { }

	// RVA: 0x89BE2CC Offset: 0x89BE2CC VA: 0x89BE2CC Slot: 13
	internal override bool get_HasState() { }
}
