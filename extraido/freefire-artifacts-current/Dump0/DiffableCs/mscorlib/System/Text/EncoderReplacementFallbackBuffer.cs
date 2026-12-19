// Dll : mscorlib.dll
// Namespace: System.Text
public sealed class EncoderReplacementFallbackBuffer : EncoderFallbackBuffer // TypeDefIndex: 40420
{

	// Fields
	private string _strDefault; // 0x30
	private int _fallbackCount; // 0x38
	private int _fallbackIndex; // 0x3C

	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x8C13FE4 Offset: 0x8C13FE4 VA: 0x8C13FE4
	public void .ctor(EncoderReplacementFallback fallback) { }

	// RVA: 0x8C14110 Offset: 0x8C14110 VA: 0x8C14110 Slot: 4
	public override bool Fallback(char charUnknown, int index) { }

	// RVA: 0x8C142DC Offset: 0x8C142DC VA: 0x8C142DC Slot: 5
	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	// RVA: 0x8C14598 Offset: 0x8C14598 VA: 0x8C14598 Slot: 6
	public override char GetNextChar() { }

	// RVA: 0x8C145F0 Offset: 0x8C145F0 VA: 0x8C145F0 Slot: 7
	public override bool MovePrevious() { }

	// RVA: 0x8C14620 Offset: 0x8C14620 VA: 0x8C14620 Slot: 8
	public override int get_Remaining() { }

	// RVA: 0x8C1462C Offset: 0x8C1462C VA: 0x8C1462C Slot: 9
	public override void Reset() { }
}
