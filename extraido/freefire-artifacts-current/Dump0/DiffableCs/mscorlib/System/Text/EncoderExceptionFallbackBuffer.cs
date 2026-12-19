// Dll : mscorlib.dll
// Namespace: System.Text
public sealed class EncoderExceptionFallbackBuffer : EncoderFallbackBuffer // TypeDefIndex: 40414
{

	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x8C12920 Offset: 0x8C12920 VA: 0x8C12920
	public void .ctor() { }

	// RVA: 0x8C129A0 Offset: 0x8C129A0 VA: 0x8C129A0 Slot: 4
	public override bool Fallback(char charUnknown, int index) { }

	// RVA: 0x8C12A8C Offset: 0x8C12A8C VA: 0x8C12A8C Slot: 5
	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	// RVA: 0x8C12F08 Offset: 0x8C12F08 VA: 0x8C12F08 Slot: 6
	public override char GetNextChar() { }

	// RVA: 0x8C12F10 Offset: 0x8C12F10 VA: 0x8C12F10 Slot: 7
	public override bool MovePrevious() { }

	// RVA: 0x8C12F18 Offset: 0x8C12F18 VA: 0x8C12F18 Slot: 8
	public override int get_Remaining() { }
}
