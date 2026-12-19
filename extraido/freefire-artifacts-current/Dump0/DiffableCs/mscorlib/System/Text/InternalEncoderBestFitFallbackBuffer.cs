// Dll : mscorlib.dll
// Namespace: System.Text
internal sealed class InternalEncoderBestFitFallbackBuffer : EncoderFallbackBuffer // TypeDefIndex: 40412
{

	// Fields
	private char _cBestFit; // 0x30
	private InternalEncoderBestFitFallback _oFallback; // 0x38
	private int _iCount; // 0x40
	private int _iSize; // 0x44
	private static object s_InternalSyncObject; // 0x0

	// Properties
	private static object InternalSyncObject { get; }
	public override int Remaining { get; }

	// Methods

	// RVA: 0x8C12458 Offset: 0x8C12458 VA: 0x8C12458
	private static object get_InternalSyncObject() { }

	// RVA: 0x8C12130 Offset: 0x8C12130 VA: 0x8C12130
	public void .ctor(InternalEncoderBestFitFallback fallback) { }

	// RVA: 0x8C12514 Offset: 0x8C12514 VA: 0x8C12514 Slot: 4
	public override bool Fallback(char charUnknown, int index) { }

	// RVA: 0x8C12640 Offset: 0x8C12640 VA: 0x8C12640 Slot: 5
	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	// RVA: 0x8C12840 Offset: 0x8C12840 VA: 0x8C12840 Slot: 6
	public override char GetNextChar() { }

	// RVA: 0x8C12874 Offset: 0x8C12874 VA: 0x8C12874 Slot: 7
	public override bool MovePrevious() { }

	// RVA: 0x8C128A0 Offset: 0x8C128A0 VA: 0x8C128A0 Slot: 8
	public override int get_Remaining() { }

	// RVA: 0x8C128AC Offset: 0x8C128AC VA: 0x8C128AC Slot: 9
	public override void Reset() { }

	// RVA: 0x8C12550 Offset: 0x8C12550 VA: 0x8C12550
	private char TryBestFit(char cUnknown) { }
}
