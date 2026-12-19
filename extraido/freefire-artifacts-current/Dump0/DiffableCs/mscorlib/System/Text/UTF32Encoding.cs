// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public sealed class UTF32Encoding : Encoding // TypeDefIndex: 40428
{

	// Fields
	internal static readonly UTF32Encoding s_default; // 0x0
	internal static readonly UTF32Encoding s_bigEndianDefault; // 0x8
	private static readonly byte[] s_bigEndianPreamble; // 0x10
	private static readonly byte[] s_littleEndianPreamble; // 0x18
	private bool _emitUTF32ByteOrderMark; // 0x38
	private bool _isThrowException; // 0x39
	private bool _bigEndian; // 0x3A

	// Properties
	public override ReadOnlySpan<byte> Preamble { get; }

	// Methods

	// RVA: 0x89B5628 Offset: 0x89B5628 VA: 0x89B5628
	public void .ctor() { }

	// RVA: 0x89B56D4 Offset: 0x89B56D4 VA: 0x89B56D4
	public void .ctor(bool bigEndian, bool byteOrderMark) { }

	// RVA: 0x89B565C Offset: 0x89B565C VA: 0x89B565C
	public void .ctor(bool bigEndian, bool byteOrderMark, bool throwOnInvalidCharacters) { }

	// RVA: 0x89B5720 Offset: 0x89B5720 VA: 0x89B5720 Slot: 5
	internal override void SetDefaultFallbacks() { }

	// RVA: 0x89B5814 Offset: 0x89B5814 VA: 0x89B5814 Slot: 13
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x89B59DC Offset: 0x89B59DC VA: 0x89B59DC Slot: 12
	public override int GetByteCount(string s) { }

	[CLSCompliant(false)]
	// RVA: 0x89B5A84 Offset: 0x89B5A84 VA: 0x89B5A84 Slot: 14
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x89B5B98 Offset: 0x89B5B98 VA: 0x89B5B98 Slot: 20
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x89B5E10 Offset: 0x89B5E10 VA: 0x89B5E10 Slot: 18
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x89B60AC Offset: 0x89B60AC VA: 0x89B60AC Slot: 22
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x89B6200 Offset: 0x89B6200 VA: 0x89B6200 Slot: 23
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliant(false)]
	// RVA: 0x89B63C8 Offset: 0x89B63C8 VA: 0x89B63C8 Slot: 24
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x89B64DC Offset: 0x89B64DC VA: 0x89B64DC Slot: 27
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x89B677C Offset: 0x89B677C VA: 0x89B677C Slot: 28
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x89B68D0 Offset: 0x89B68D0 VA: 0x89B68D0 Slot: 37
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x89B6AC0 Offset: 0x89B6AC0 VA: 0x89B6AC0 Slot: 15
	internal override int GetByteCount(char* chars, int count, EncoderNLS encoder) { }

	// RVA: 0x89B6DEC Offset: 0x89B6DEC VA: 0x89B6DEC Slot: 21
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	// RVA: 0x89B7250 Offset: 0x89B7250 VA: 0x89B7250 Slot: 25
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	// RVA: 0x89B75D4 Offset: 0x89B75D4 VA: 0x89B75D4 Slot: 29
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	// RVA: 0x89B723C Offset: 0x89B723C VA: 0x89B723C
	private uint GetSurrogate(char cHigh, char cLow) { }

	// RVA: 0x89B7A18 Offset: 0x89B7A18 VA: 0x89B7A18
	private char GetHighSurrogate(uint iChar) { }

	// RVA: 0x89B7A30 Offset: 0x89B7A30 VA: 0x89B7A30
	private char GetLowSurrogate(uint iChar) { }

	// RVA: 0x89B7A40 Offset: 0x89B7A40 VA: 0x89B7A40 Slot: 32
	public override Decoder GetDecoder() { }

	// RVA: 0x89B7AB0 Offset: 0x89B7AB0 VA: 0x89B7AB0 Slot: 33
	public override Encoder GetEncoder() { }

	// RVA: 0x89B7B18 Offset: 0x89B7B18 VA: 0x89B7B18 Slot: 34
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x89B7C34 Offset: 0x89B7C34 VA: 0x89B7C34 Slot: 35
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x89B7D1C Offset: 0x89B7D1C VA: 0x89B7D1C Slot: 6
	public override byte[] GetPreamble() { }

	// RVA: 0x89B7E08 Offset: 0x89B7E08 VA: 0x89B7E08 Slot: 7
	public override ReadOnlySpan<byte> get_Preamble() { }

	// RVA: 0x89B7F88 Offset: 0x89B7F88 VA: 0x89B7F88 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x89B8074 Offset: 0x89B8074 VA: 0x89B8074 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89B812C Offset: 0x89B812C VA: 0x89B812C
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class UTF32Decoder : DecoderNLS // TypeDefIndex: 40427
{

	// Fields
	internal int iChar; // 0x30
	internal int readByteCount; // 0x34

	// Properties
	internal override bool HasState { get; }

	// Methods

	// RVA: 0x89B7AA8 Offset: 0x89B7AA8 VA: 0x89B7AA8
	public void .ctor(UTF32Encoding encoding) { }

	// RVA: 0x89B8284 Offset: 0x89B8284 VA: 0x89B8284 Slot: 4
	public override void Reset() { }

	// RVA: 0x89B82C8 Offset: 0x89B82C8 VA: 0x89B82C8 Slot: 13
	internal override bool get_HasState() { }
}
