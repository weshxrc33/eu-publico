// Dll : mscorlib.dll
// Namespace: System.Text
public sealed class DecoderExceptionFallbackBuffer : DecoderFallbackBuffer // TypeDefIndex: 40403
{

	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x8C1012C Offset: 0x8C1012C VA: 0x8C1012C Slot: 4
	public override bool Fallback(byte[] bytesUnknown, int index) { }

	// RVA: 0x8C1030C Offset: 0x8C1030C VA: 0x8C1030C Slot: 5
	public override char GetNextChar() { }

	// RVA: 0x8C10314 Offset: 0x8C10314 VA: 0x8C10314 Slot: 6
	public override int get_Remaining() { }

	// RVA: 0x8C10138 Offset: 0x8C10138 VA: 0x8C10138
	private void Throw(byte[] bytesUnknown, int index) { }

	// RVA: 0x8C100AC Offset: 0x8C100AC VA: 0x8C100AC
	public void .ctor() { }
}
