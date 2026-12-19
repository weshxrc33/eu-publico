// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
internal abstract class EncodingNLS : Encoding // TypeDefIndex: 40421
{

	// Methods

	// RVA: 0x89AE314 Offset: 0x89AE314 VA: 0x89AE314
	protected void .ctor(int codePage) { }

	// RVA: 0x89AE31C Offset: 0x89AE31C VA: 0x89AE31C Slot: 13
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x89AE4E4 Offset: 0x89AE4E4 VA: 0x89AE4E4 Slot: 12
	public override int GetByteCount(string s) { }

	// RVA: 0x89AE58C Offset: 0x89AE58C VA: 0x89AE58C Slot: 14
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x89AE6A0 Offset: 0x89AE6A0 VA: 0x89AE6A0 Slot: 20
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x89AE918 Offset: 0x89AE918 VA: 0x89AE918 Slot: 18
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x89AEBB4 Offset: 0x89AEBB4 VA: 0x89AEBB4 Slot: 22
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x89AED08 Offset: 0x89AED08 VA: 0x89AED08 Slot: 23
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	// RVA: 0x89AEED0 Offset: 0x89AEED0 VA: 0x89AEED0 Slot: 24
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x89AEFE4 Offset: 0x89AEFE4 VA: 0x89AEFE4 Slot: 27
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	// RVA: 0x89AF284 Offset: 0x89AF284 VA: 0x89AF284 Slot: 28
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x89AF3D8 Offset: 0x89AF3D8 VA: 0x89AF3D8 Slot: 37
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x89AF5C8 Offset: 0x89AF5C8 VA: 0x89AF5C8 Slot: 32
	public override Decoder GetDecoder() { }

	// RVA: 0x89AF630 Offset: 0x89AF630 VA: 0x89AF630 Slot: 33
	public override Encoder GetEncoder() { }
}
