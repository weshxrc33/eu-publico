// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public sealed class DecoderFallbackException : ArgumentException // TypeDefIndex: 40404
{

	// Fields
	private byte[] _bytesUnknown; // 0x98
	private int _index; // 0xA0

	// Methods

	// RVA: 0x8C10364 Offset: 0x8C10364 VA: 0x8C10364
	public void .ctor() { }

	// RVA: 0x8C1031C Offset: 0x8C1031C VA: 0x8C1031C
	public void .ctor(string message, byte[] bytesUnknown, int index) { }

	// RVA: 0x8C103CC Offset: 0x8C103CC VA: 0x8C103CC
	private void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }
}
