// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
internal class Latin1Encoding : EncodingNLS, ISerializable // TypeDefIndex: 40423
{

	// Fields
	internal static readonly Latin1Encoding s_default; // 0x0
	private static readonly char[] arrayCharBestFit; // 0x8

	// Methods

	// RVA: 0x89AFBA0 Offset: 0x89AFBA0 VA: 0x89AFBA0
	public void .ctor() { }

	// RVA: 0x89AFBAC Offset: 0x89AFBAC VA: 0x89AFBAC
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89AFBFC Offset: 0x89AFBFC VA: 0x89AFBFC Slot: 41
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89AFCF8 Offset: 0x89AFCF8 VA: 0x89AFCF8 Slot: 15
	internal override int GetByteCount(char* chars, int charCount, EncoderNLS encoder) { }

	// RVA: 0x89AFF64 Offset: 0x89AFF64 VA: 0x89AFF64 Slot: 21
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	// RVA: 0x89B0394 Offset: 0x89B0394 VA: 0x89B0394 Slot: 25
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS decoder) { }

	// RVA: 0x89B039C Offset: 0x89B039C VA: 0x89B039C Slot: 29
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder) { }

	// RVA: 0x89B0424 Offset: 0x89B0424 VA: 0x89B0424 Slot: 34
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x89B0540 Offset: 0x89B0540 VA: 0x89B0540 Slot: 35
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x89B065C Offset: 0x89B065C VA: 0x89B065C Slot: 38
	internal override char[] GetBestFitUnicodeToBytesData() { }

	// RVA: 0x89B06D8 Offset: 0x89B06D8 VA: 0x89B06D8
	private static void .cctor() { }
}
