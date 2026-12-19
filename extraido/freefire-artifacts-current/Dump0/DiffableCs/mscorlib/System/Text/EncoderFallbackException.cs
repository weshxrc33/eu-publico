// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public sealed class EncoderFallbackException : ArgumentException // TypeDefIndex: 40415
{

	// Fields
	private char _charUnknown; // 0x98
	private char _charUnknownHigh; // 0x9A
	private char _charUnknownLow; // 0x9C
	private int _index; // 0xA0

	// Methods

	// RVA: 0x8C12F20 Offset: 0x8C12F20 VA: 0x8C12F20
	public void .ctor() { }

	// RVA: 0x8C12A50 Offset: 0x8C12A50 VA: 0x8C12A50
	internal void .ctor(string message, char charUnknown, int index) { }

	// RVA: 0x8C12CE4 Offset: 0x8C12CE4 VA: 0x8C12CE4
	internal void .ctor(string message, char charUnknownHigh, char charUnknownLow, int index) { }

	// RVA: 0x8C12F88 Offset: 0x8C12F88 VA: 0x8C12F88
	private void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }
}
