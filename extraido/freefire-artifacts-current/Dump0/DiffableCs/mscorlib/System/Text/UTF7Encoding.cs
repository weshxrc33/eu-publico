// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public class UTF7Encoding : Encoding // TypeDefIndex: 40433
{

	// Fields
	internal static readonly UTF7Encoding s_default; // 0x0
	private byte[] _base64Bytes; // 0x38
	private sbyte[] _base64Values; // 0x40
	private bool[] _directEncode; // 0x48
	private bool _allowOptionals; // 0x50

	// Methods

	// RVA: 0x89B82D8 Offset: 0x89B82D8 VA: 0x89B82D8
	public void .ctor() { }

	// RVA: 0x89B8308 Offset: 0x89B8308 VA: 0x89B8308
	public void .ctor(bool allowOptionals) { }

	// RVA: 0x89B833C Offset: 0x89B833C VA: 0x89B833C
	private void MakeTables() { }

	// RVA: 0x89B85D8 Offset: 0x89B85D8 VA: 0x89B85D8 Slot: 5
	internal override void SetDefaultFallbacks() { }

	// RVA: 0x89B86B0 Offset: 0x89B86B0 VA: 0x89B86B0 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x89B87A8 Offset: 0x89B87A8 VA: 0x89B87A8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89B883C Offset: 0x89B883C VA: 0x89B883C Slot: 13
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x89B8A04 Offset: 0x89B8A04 VA: 0x89B8A04 Slot: 12
	public override int GetByteCount(string s) { }

	[CLSCompliant(false)]
	// RVA: 0x89B8AAC Offset: 0x89B8AAC VA: 0x89B8AAC Slot: 14
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x89B8BC0 Offset: 0x89B8BC0 VA: 0x89B8BC0 Slot: 20
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x89B8E38 Offset: 0x89B8E38 VA: 0x89B8E38 Slot: 18
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x89B90D4 Offset: 0x89B90D4 VA: 0x89B90D4 Slot: 22
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x89B9228 Offset: 0x89B9228 VA: 0x89B9228 Slot: 23
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliant(false)]
	// RVA: 0x89B93F0 Offset: 0x89B93F0 VA: 0x89B93F0 Slot: 24
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x89B9504 Offset: 0x89B9504 VA: 0x89B9504 Slot: 27
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x89B97A4 Offset: 0x89B97A4 VA: 0x89B97A4 Slot: 28
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x89B98F8 Offset: 0x89B98F8 VA: 0x89B98F8 Slot: 37
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x89B9AE8 Offset: 0x89B9AE8 VA: 0x89B9AE8 Slot: 15
	internal override int GetByteCount(char* chars, int count, EncoderNLS baseEncoder) { }

	// RVA: 0x89B9B44 Offset: 0x89B9B44 VA: 0x89B9B44 Slot: 21
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS baseEncoder) { }

	// RVA: 0x89B9F38 Offset: 0x89B9F38 VA: 0x89B9F38 Slot: 25
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	// RVA: 0x89B9F94 Offset: 0x89B9F94 VA: 0x89B9F94 Slot: 29
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	// RVA: 0x89BA260 Offset: 0x89BA260 VA: 0x89BA260 Slot: 32
	public override Decoder GetDecoder() { }

	// RVA: 0x89BA2D0 Offset: 0x89BA2D0 VA: 0x89BA2D0 Slot: 33
	public override Encoder GetEncoder() { }

	// RVA: 0x89BA340 Offset: 0x89BA340 VA: 0x89BA340 Slot: 34
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x89BA400 Offset: 0x89BA400 VA: 0x89BA400 Slot: 35
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x89BA478 Offset: 0x89BA478 VA: 0x89BA478
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class Decoder : DecoderNLS // TypeDefIndex: 40429
{

	// Fields
	internal int bits; // 0x30
	internal int bitCount; // 0x34
	internal bool firstByte; // 0x38

	// Properties
	internal override bool HasState { get; }

	// Methods

	// RVA: 0x89BA2C8 Offset: 0x89BA2C8 VA: 0x89BA2C8
	public void .ctor(UTF7Encoding encoding) { }

	// RVA: 0x89BA4EC Offset: 0x89BA4EC VA: 0x89BA4EC Slot: 4
	public override void Reset() { }

	// RVA: 0x89BA538 Offset: 0x89BA538 VA: 0x89BA538 Slot: 13
	internal override bool get_HasState() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class Encoder : EncoderNLS // TypeDefIndex: 40430
{

	// Fields
	internal int bits; // 0x38
	internal int bitCount; // 0x3C

	// Methods

	// RVA: 0x89BA338 Offset: 0x89BA338 VA: 0x89BA338
	public void .ctor(UTF7Encoding encoding) { }

	// RVA: 0x89BA548 Offset: 0x89BA548 VA: 0x89BA548 Slot: 4
	public override void Reset() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class DecoderUTF7Fallback : DecoderFallback // TypeDefIndex: 40431
{

	// Properties
	public override int MaxCharCount { get; }

	// Methods

	// RVA: 0x89B86A8 Offset: 0x89B86A8 VA: 0x89B86A8
	public void .ctor() { }

	// RVA: 0x89BA590 Offset: 0x89BA590 VA: 0x89BA590 Slot: 4
	public override DecoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x89BA600 Offset: 0x89BA600 VA: 0x89BA600 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x89BA608 Offset: 0x89BA608 VA: 0x89BA608 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x89BA670 Offset: 0x89BA670 VA: 0x89BA670 Slot: 2
	public override int GetHashCode() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class DecoderUTF7FallbackBuffer : DecoderFallbackBuffer // TypeDefIndex: 40432
{

	// Fields
	private char cFallback; // 0x20
	private int iCount; // 0x24
	private int iSize; // 0x28

	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x89BA5F0 Offset: 0x89BA5F0 VA: 0x89BA5F0
	public void .ctor(UTF7Encoding.DecoderUTF7Fallback fallback) { }

	// RVA: 0x89BA678 Offset: 0x89BA678 VA: 0x89BA678 Slot: 4
	public override bool Fallback(byte[] bytesUnknown, int index) { }

	// RVA: 0x89BA6B8 Offset: 0x89BA6B8 VA: 0x89BA6B8 Slot: 5
	public override char GetNextChar() { }

	// RVA: 0x89BA6D8 Offset: 0x89BA6D8 VA: 0x89BA6D8 Slot: 6
	public override int get_Remaining() { }

	// RVA: 0x89BA6E4 Offset: 0x89BA6E4 VA: 0x89BA6E4 Slot: 7
	public override void Reset() { }

	// RVA: 0x89BA6F4 Offset: 0x89BA6F4 VA: 0x89BA6F4 Slot: 9
	internal override int InternalFallback(byte[] bytes, byte* pBytes) { }
}
